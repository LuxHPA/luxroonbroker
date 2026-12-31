// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Protocol;
using System.Net.Sockets;

namespace LuxHPA.RoonBroker;

/// <summary>
/// One internal-protocol session. Object and method ids belong only to this connection.
/// Dispose the session to close the socket and fail outstanding requests immediately.
/// </summary>
public sealed partial class RoonSession : IAsyncDisposable
{
    #region Constants

    /// <summary>
    /// The TCP port of the remoting protocol of the Core
    /// </summary>
    private const int CorePort = 9332;

    /// <summary>
    /// The longest response or pushed frame accepted, in bytes
    /// </summary>
    private const int MaxReceiveLength = 64 * 1024 * 1024;

    #endregion

    #region Static fields

    /// <summary>
    /// Deadline of the release of objects and of the disposal of a remote query
    /// </summary>
    internal static readonly TimeSpan ReleaseDeadline = TimeSpan.FromSeconds(10);

    /// <summary>
    /// Deadline of the answer of the Core to a call it was sent, and of the pushes that complete the answer
    /// </summary>
    internal static readonly TimeSpan AnswerDeadline = TimeSpan.FromSeconds(60);

    #endregion

    #region Fields

    /// <summary>
    /// The connection to the Core
    /// </summary>
    private readonly Stream _stream;

    /// <summary>
    /// Stops the receive loop when the session closes
    /// </summary>
    private readonly CancellationTokenSource _stop = new CancellationTokenSource();

    /// <summary>
    /// Serializes the frames written, so that a method declaration precedes its first call
    /// </summary>
    private readonly SemaphoreSlim _send = new SemaphoreSlim(1);

    /// <summary>
    /// Serializes the claims of call results and pages with the collection of objects
    /// </summary>
    private readonly SemaphoreSlim _lifetime = new SemaphoreSlim(1);

    /// <summary>
    /// Guards the object graph, the pending requests and the retained roots
    /// </summary>
    private readonly object _sync = new object();

    /// <summary>
    /// The requests waiting for their response, by request id
    /// </summary>
    private readonly Dictionary<uint, PendingRequest> _pending = new Dictionary<uint, PendingRequest>();

    /// <summary>
    /// The ids of the declared method signatures
    /// </summary>
    private readonly Dictionary<string, uint> _methods = new Dictionary<string, uint>(StringComparer.Ordinal);

    /// <summary>
    /// The types defined for outbound values, by name
    /// </summary>
    private readonly Dictionary<string, TypeDefinition> _outboundTypes = new Dictionary<string, TypeDefinition>(StringComparer.Ordinal);

    /// <summary>
    /// How many handles retain each root object
    /// </summary>
    private readonly Dictionary<ulong, int> _retained = new Dictionary<ulong, int>();

    /// <summary>
    /// The state pushed by the Core
    /// </summary>
    private readonly ObjectGraph _graph = new ObjectGraph();

    /// <summary>
    /// The frames of the change batch not yet complete
    /// </summary>
    private readonly List<Frame> _batch = new List<Frame>();

    /// <summary>
    /// Completes with the new version when the next change batch is applied
    /// </summary>
    private TaskCompletionSource<long> _changed = new TaskCompletionSource<long>(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>
    /// The receive loop
    /// </summary>
    private Task _receive = Task.CompletedTask;

    /// <summary>
    /// The error that closed the session
    /// </summary>
    private Exception? _failure;

    /// <summary>
    /// The last request id used
    /// </summary>
    private uint _nextRequest = 1;

    /// <summary>
    /// The number of change batches applied
    /// </summary>
    private long _version;

    /// <summary>
    /// 1 once disposed
    /// </summary>
    private int _disposed;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates a session over an open connection
    /// </summary>
    /// <param name="stream">The connection to the Core</param>
    /// <param name="brokerId">The identity of the Core</param>
    private RoonSession(Stream stream, Guid brokerId)
    {
        this._stream = stream;
        this.BrokerId = brokerId;
    }

    #endregion

    #region Public methods

    /// <summary>
    /// Returns currently loaded objects of a generated catalog type. These are borrowed from the
    /// root graph; the objects a call returns are used through the result handle of that call.
    /// </summary>
    /// <typeparam name="T">Generated catalog object type</typeparam>
    /// <returns>Current objects of that type</returns>
    public IReadOnlyList<T> FindAll<T>() where T : RoonObject
    {
        string name = Api.CatalogFactory.WireName(typeof(T));
        ObjectState[] states;
        lock (this._sync)
        {
            this.ThrowIfClosed();
            states = this._graph.Objects.Values.Where(o => o.Value.TypeName == name).ToArray();
        }
        return states.Select(o => (T)Api.CatalogFactory.Create(typeof(T), this, new ObjectReference(o.Id))).ToArray();
    }

    /// <summary>
    /// Returns the single loaded service of a generated type
    /// </summary>
    /// <typeparam name="T">Generated service type, such as Transport or Library</typeparam>
    /// <returns>The borrowed service</returns>
    public T Service<T>() where T : RoonObject => this.FindAll<T>().Single();

    /// <summary>
    /// Opens a connection to a known Core over its internal protocol and loads its root service
    /// </summary>
    /// <param name="core">Core discovered by a unicast query</param>
    /// <param name="cancellationToken">Deadline for connection, handshake and root acquisition</param>
    /// <returns>The initialized session</returns>
    public static async Task<RoonSession> ConnectAsync(RoonCoreInfo core, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(core);
        TcpClient tcp = new TcpClient(core.Address.AddressFamily) { NoDelay = true };
        try
        {
            await tcp.ConnectAsync(core.Address, CorePort, cancellationToken);
            return await ConnectAsync(tcp.GetStream(), core.BrokerId, cancellationToken);
        }
        catch
        {
            tcp.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Waits for a complete change batch newer than the supplied version. Several batches may coalesce.
    /// </summary>
    /// <param name="version">Last version observed by the consumer</param>
    /// <param name="cancellationToken">Cancels only this wait</param>
    /// <returns>The newest version</returns>
    public Task<long> WaitForChangeAsync(long version, CancellationToken cancellationToken)
    {
        lock (this._sync)
        {
            if (this._failure != null)
                return Task.FromException<long>(this._failure);
            if (this._version != version)
                return Task.FromResult(this._version);
            return this._changed.Task.WaitAsync(cancellationToken);
        }
    }

    /// <summary>
    /// Sends a ping and verifies that the Core echoes the payload
    /// </summary>
    /// <param name="cancellationToken">Deadline for the ping</param>
    public async Task PingAsync(CancellationToken cancellationToken)
    {
        byte[] challenge = Guid.NewGuid().ToByteArray();
        byte[] response = await this.RequestAsync(1, challenge, cancellationToken);
        if (!response.AsSpan().SequenceEqual(challenge))
            throw new InvalidDataException("Invalid remoting ping response");
    }

    /// <summary>
    /// Releases unreferenced remote objects, including children of disposed results, and waits for
    /// the Core's GCOBJS acknowledgement. Active call results and the root service remain retained.
    /// </summary>
    /// <param name="cancellationToken">Deadline for collection; a failed collection closes the session</param>
    public async Task CollectAsync(CancellationToken cancellationToken)
    {
        await this._lifetime.WaitAsync(cancellationToken);
        try
        {
            // The objects are released only between change batches
            Dictionary<ulong, ObjectState> garbage;
            while (true)
            {
                long version;
                lock (this._sync)
                {
                    if (this._failure != null)
                        return;
                    if (this._batch.Count == 0)
                    {
                        HashSet<ulong> reachable = this.Reachable();
                        garbage = this._graph.Objects.Where(o => !reachable.Contains(o.Key)).ToDictionary();
                        break;
                    }
                    version = this._version;
                }
                await this.WaitForChangeAsync(version, cancellationToken);
            }
            if (garbage.Count == 0)
                return;
            WireWriter writer = new WireWriter().Int32(garbage.Count);
            foreach (ulong id in garbage.Keys)
                writer.UInt64(id);
            byte[] acknowledgement = await this.RequestAsync(4, writer.ToArray(), cancellationToken);
            if (acknowledgement.Length != 0)
                throw new InvalidDataException("Unexpected GCOBJS acknowledgement");
            lock (this._sync)
            {
                if (this.Reachable().Overlaps(garbage.Keys))
                    throw new InvalidDataException("Remote state changed while releasing objects; reconnect required");
                foreach (KeyValuePair<ulong, ObjectState> released in garbage)
                {
                    if (this._graph.Objects.TryGetValue(released.Key, out ObjectState? current) && ReferenceEquals(current, released.Value))
                        this._graph.Objects.Remove(released.Key);
                }
            }
        }
        catch
        {
            this.Close(new IOException("Object collection did not complete"));
            throw;
        }
        finally
        {
            this._lifetime.Release();
        }
    }

    /// <summary>
    /// Closes the connection, releasing every object still bound by the Core
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref this._disposed, 1) != 0)
            return;
        this.Close(new ObjectDisposedException(nameof(RoonSession)));
        await this._receive;
        this._stop.Dispose();
        lock (this._sync)
        {
            this._batch.Clear();
            this._graph.Objects.Clear();
            this._graph.Types.Clear();
            this._graph.Pages.Clear();
            this._retained.Clear();
        }
    }

    #endregion

    #region Internal methods

    /// <summary>
    /// Runs the handshake over an open connection and loads the root service
    /// </summary>
    /// <param name="stream">The connection to the Core</param>
    /// <param name="brokerId">The identity of the Core</param>
    /// <param name="cancellationToken">Deadline for handshake and root acquisition</param>
    /// <returns>The initialized session; the connection is closed when the handshake fails</returns>
    internal static async Task<RoonSession> ConnectAsync(Stream stream, Guid brokerId, CancellationToken cancellationToken)
    {
        RoonSession session = new RoonSession(stream, brokerId);
        try
        {
            Guid clientId = Guid.NewGuid();
            await session._stream.WriteAsync(new WireWriter().Bytes("ROON\x01\x04"u8).Guid(brokerId).Guid(clientId).ToArray(), cancellationToken);
            byte[] reply = new byte[22];
            await session._stream.ReadExactlyAsync(reply.AsMemory(0, 6), cancellationToken);
            if (!reply.AsSpan(0, 5).SequenceEqual("ROON\x01"u8) || reply[5] != 0x80)
                throw new InvalidDataException("Core rejected the broker hello");
            await session._stream.WriteAsync("ROON\x01\x02"u8.ToArray(), cancellationToken);
            await session._stream.ReadExactlyAsync(reply, cancellationToken);
            if (!reply.AsSpan(0, 5).SequenceEqual("ROON\x01"u8) || reply[5] != 0x82)
                throw new InvalidDataException("Core rejected session creation");
            await session._stream.WriteAsync(ConnectRequest(clientId), cancellationToken);
            session._receive = session.ReceiveAsync();
            byte[] root = await session.RequestAsync(2, Convert.FromHexString("bcd36e8478a3e111b2725b4a6188709b"), cancellationToken);
            WireReader reader = new WireReader(root);
            CheckStatus(reader.String());
            session.RootId = reader.UInt64();
            reader.Finish();
            lock (session._sync)
                session._retained.Add(session.RootId, 1);
            return session;
        }
        catch
        {
            await session.DisposeAsync();
            throw;
        }
    }

    /// <summary>
    /// The current state of an object of the session
    /// </summary>
    /// <param name="id">The id of the object</param>
    /// <returns>The state</returns>
    /// <exception cref="InvalidOperationException">The session does not hold the object</exception>
    internal ObjectState GetState(ulong id)
    {
        lock (this._sync)
        {
            this.ThrowIfClosed();
            if (!this._graph.Objects.TryGetValue(id, out ObjectState? state))
                throw new InvalidOperationException("Object is not held by this session");
            return state;
        }
    }

    /// <summary>
    /// Calls a method of a remote object, declaring its signature on first use. A call once sent is waited for until
    /// the Core answers, since what the Core creates for it stays bound until the session claims it: only a call without
    /// an answer within <see cref="AnswerDeadline"/> closes the session.
    /// </summary>
    /// <param name="objectId">The id of the target object</param>
    /// <param name="signature">The full signature of the method</param>
    /// <param name="arguments">The encoded arguments</param>
    /// <param name="expectsResponse">Whether the call carries a request id and waits for the reply</param>
    /// <param name="cancellationToken">Deadline for sending the call</param>
    /// <param name="validate">Checks the target again right before the call is written</param>
    /// <returns>The reply after its success status; empty for a call without response</returns>
    /// <exception cref="RoonCallException">The Core answered with a failure status</exception>
    internal async Task<byte[]> CallAsync(ulong objectId, string signature, byte[] arguments, bool expectsResponse, CancellationToken cancellationToken, Action? validate = null)
    {
        // Declarations and their first call are sent under the same gate, including concurrent callers
        await this._send.WaitAsync(cancellationToken);
        uint methodId;
        try
        {
            if (!this._methods.TryGetValue(signature, out methodId))
            {
                methodId = checked((uint)this._methods.Count + 1);
                await this.WriteAsync(new Frame(6, null, new WireWriter().UInt32(methodId).String(signature).ToArray()), cancellationToken);
                this._methods.Add(signature, methodId);
            }
            if (!expectsResponse)
            {
                validate?.Invoke();
                await this.WriteAsync(new Frame(3, null, new WireWriter().UInt64(objectId).UInt32(methodId).Bytes(arguments).ToArray()), cancellationToken);
                return [];
            }
        }
        finally
        {
            this._send.Release();
        }

        cancellationToken.ThrowIfCancellationRequested();
        using CancellationTokenSource answer = new CancellationTokenSource(AnswerDeadline);
        byte[] body = await this.RequestAsync(
            3, new WireWriter().UInt64(objectId).UInt32(methodId).Bytes(arguments).ToArray(), answer.Token, validate);
        WireReader reader = new WireReader(body);
        CheckStatus(reader.String());
        return reader.Bytes(reader.Remaining).ToArray();
    }

    /// <summary>
    /// Defines an outbound type once per session
    /// </summary>
    /// <param name="name">The full name of the type</param>
    /// <param name="members">Its members, in the order of their indexes</param>
    /// <param name="cancellationToken">Deadline for the definition</param>
    /// <returns>The id of the type</returns>
    /// <exception cref="ArgumentException">The type is already defined with other members</exception>
    internal async Task<uint> DefineTypeAsync(string name, TypeMember[] members, CancellationToken cancellationToken)
    {
        await this._send.WaitAsync(cancellationToken);
        try
        {
            if (this._outboundTypes.TryGetValue(name, out TypeDefinition? existing))
            {
                if (!existing.Members.SequenceEqual(members))
                    throw new ArgumentException("Incompatible outbound type schema");
                return existing.Id;
            }
            uint id = checked((uint)this._outboundTypes.Count + 1);
            WireWriter writer = new WireWriter().UInt32(id).String(name).Int32(members.Length);
            foreach (TypeMember member in members)
                writer.String(member.Name).Int32((int)member.Type);
            await this.WriteAsync(new Frame(5, null, writer.ToArray()), cancellationToken);
            this._outboundTypes.Add(name, new TypeDefinition(id, name, members));
            return id;
        }
        finally
        {
            this._send.Release();
        }
    }

    /// <summary>
    /// Decodes the contents of a length-prefixed list: the count, then one value per element
    /// </summary>
    /// <param name="body">The contents of the list, without its length prefix</param>
    /// <param name="element">The encoding of the elements</param>
    /// <returns>The elements, as the object graph decodes them</returns>
    /// <exception cref="InvalidDataException">The contents are not a list of <paramref name="element"/> values</exception>
    internal object?[] DecodeList(byte[] body, PropertyType element)
    {
        lock (this._sync)
        {
            WireReader list = new WireReader(body);
            int count = list.Int32();
            if (count < 0 || count > list.Remaining)
                throw new InvalidDataException("Invalid list count");
            object?[] items = new object?[count];
            for (int i = 0; i < count; i++)
                items[i] = this._graph.ReadValue(ref list, element);
            list.Finish();
            return items;
        }
    }

    /// <summary>
    /// Calls a catalog method and retains the objects of its result once they are loaded
    /// </summary>
    /// <typeparam name="T">The catalog type of the result</typeparam>
    /// <param name="target">The target object, of this session</param>
    /// <param name="signature">The full signature of the method</param>
    /// <param name="arguments">The arguments</param>
    /// <param name="returnType">The encoding of the result</param>
    /// <param name="cancellationToken">
    /// Deadline for sending the call, whose result is then waited for within <see cref="AnswerDeadline"/>; a failure
    /// after the reply closes the session
    /// </param>
    /// <param name="validate">Checks the target again right before the call is written</param>
    /// <returns>The retained result</returns>
    /// <exception cref="ArgumentException">The target does not belong to this session</exception>
    internal async Task<RoonResult<T>> InvokeAsync<T>(RoonObject target, string signature, ArgumentValue[] arguments,
        PropertyType returnType, CancellationToken cancellationToken, Action? validate = null)
    {
        if (!ReferenceEquals(target.Session, this) || !target.ObjectId.HasValue)
            throw new ArgumentException("The method target must belong to this session");
        await this._lifetime.WaitAsync(cancellationToken);
        try
        {
            this.GetState(target.ObjectId.Value);
            byte[] encoded = await ValueCodec.ArgumentsAsync(this, arguments, cancellationToken);
            // A call refused before or by the Core leaves no result graph, so the session stays usable
            byte[] payload = await this.CallAsync(target.ObjectId.Value, signature, encoded, true, cancellationToken, validate);
            try
            {
                using CancellationTokenSource pushes = new CancellationTokenSource(AnswerDeadline);
                object? value = await this.DecodeResultAsync(payload, returnType, pushes.Token);
                ulong[] roots = ValueCodec.References(value).Distinct().ToArray();
                await this.WaitUntilLoadedAsync(roots, pushes.Token);
                lock (this._sync)
                {
                    foreach (ulong root in roots)
                        this._retained[root] = this._retained.GetValueOrDefault(root) + 1;
                }
                T? converted = (T?)ValueCodec.ConvertValue(this, typeof(T), value);
                return new RoonResult<T>(this, converted, roots);
            }
            catch
            {
                // A failed conversion leaves the Core holding a result graph nobody claims; closing releases it
                this.Close(new IOException("Catalog call did not produce a usable result"));
                throw;
            }
        }
        finally
        {
            this._lifetime.Release();
        }
    }

    /// <summary>
    /// Invokes a paged list method of a streaming service, <c>(int offset, int count[, IList&lt;string&gt; genreIds])</c>
    /// returning a <c>PartialList</c>
    /// </summary>
    /// <typeparam name="T">The catalog type of the items</typeparam>
    /// <param name="service">The streaming service</param>
    /// <param name="method">The name of the method</param>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="genreIds">The genres, for a method that takes them; null for the others</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    internal Task<RoonResult<Api.PartialList<T>>> InvokePartialListAsync<T>(RoonObject service, string method, int offset, int count,
        IReadOnlyList<string>? genreIds, CancellationToken cancellationToken) where T : RoonObject
    {
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        string genres;
        ArgumentValue[] arguments;
        if (genreIds is null)
        {
            genres = "";
            arguments = [new ArgumentValue(PropertyType.Int, offset, "int"), new ArgumentValue(PropertyType.Int, count, "int")];
        }
        else
        {
            genres = ", System.Collections.Generic.IList<string>";
            arguments =
            [
                new ArgumentValue(PropertyType.Int, offset, "int"), new ArgumentValue(PropertyType.Int, count, "int"),
                new ArgumentValue(PropertyType.LengthPrefixed, genreIds, "System.Collections.Generic.IList<string>"),
            ];
        }
        return this.InvokeAsync<Api.PartialList<T>>(service,
            $"{service.WireName}::{method}(int, int{genres}, Base.ResultCallback<Sooloos.Broker.Api.PartialList<{Api.CatalogFactory.WireName(typeof(T))}>>)",
            arguments, PropertyType.Object, cancellationToken);
    }

    /// <summary>
    /// Releases the roots of a disposed result and collects the objects nothing else reaches
    /// </summary>
    /// <param name="roots">The roots of the result</param>
    internal async Task ReleaseAsync(ulong[] roots)
    {
        lock (this._sync)
        {
            if (this._failure != null)
                return;
            foreach (ulong root in roots)
            {
                int count = this._retained[root];
                if (count == 1)
                    this._retained.Remove(root);
                else
                    this._retained[root] = count - 1;
            }
        }
        using CancellationTokenSource deadline = new CancellationTokenSource(ReleaseDeadline);
        await this.CollectAsync(deadline.Token);
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Decodes the result of a call, waiting for the change batches that define the types of its inline values
    /// </summary>
    /// <param name="payload">The reply after its status</param>
    /// <param name="returnType">The encoding of the result</param>
    /// <param name="cancellationToken">Deadline for the wait</param>
    /// <returns>The decoded result</returns>
    private async Task<object?> DecodeResultAsync(byte[] payload, PropertyType returnType, CancellationToken cancellationToken)
    {
        while (true)
        {
            long version = this.Version;
            try
            {
                lock (this._sync)
                {
                    WireReader reader = new WireReader(payload);
                    object? value = this._graph.ReadValue(ref reader, returnType);
                    reader.Finish();
                    // A list result is length-prefixed, then counted, then one object value per element
                    if (returnType == PropertyType.LengthPrefixed)
                        return this.DecodeList((byte[])value!, PropertyType.Object);
                    return value;
                }
            }
            catch (RemoteTypeNotDefinedException)
            {
                await this.WaitForChangeAsync(version, cancellationToken);
            }
        }
    }

    /// <summary>
    /// Waits until every root of a result is loaded in the graph
    /// </summary>
    /// <param name="roots">The ids of the roots</param>
    /// <param name="cancellationToken">Deadline for the wait</param>
    private async Task WaitUntilLoadedAsync(ulong[] roots, CancellationToken cancellationToken)
    {
        while (true)
        {
            long version;
            lock (this._sync)
            {
                this.ThrowIfClosed();
                version = this._version;
                bool loaded = true;
                foreach (ulong id in roots)
                {
                    if (!this._graph.Objects.TryGetValue(id, out ObjectState? state) || !state.IsLoaded)
                    {
                        loaded = false;
                        break;
                    }
                }
                if (loaded)
                    return;
            }
            await this.WaitForChangeAsync(version, cancellationToken);
        }
    }

    /// <summary>
    /// The objects reachable from the retained roots and from the retained pages
    /// </summary>
    /// <returns>The ids of the reachable objects</returns>
    private HashSet<ulong> Reachable()
    {
        HashSet<ulong> reachable = new HashSet<ulong>();
        Stack<ulong> pending = new Stack<ulong>(this._retained.Keys.Concat(this._graph.Pages.Values.SelectMany(page => page)));
        while (pending.TryPop(out ulong id))
        {
            if (!reachable.Add(id) || !this._graph.Objects.TryGetValue(id, out ObjectState? state))
                continue;
            foreach (ulong child in ValueCodec.References(state.Value))
                pending.Push(child);
        }
        return reachable;
    }

    /// <summary>
    /// Sends a request and waits for its complete response; a request that does not complete closes the session
    /// </summary>
    /// <param name="command">The command of the request</param>
    /// <param name="body">The body</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <param name="validate">Checks the target again right before the request is written</param>
    /// <returns>The body of the response</returns>
    private async Task<byte[]> RequestAsync(byte command, byte[] body, CancellationToken cancellationToken, Action? validate = null)
    {
        PendingRequest request = new PendingRequest();
        uint id;
        lock (this._sync)
        {
            if (this._failure != null)
                throw new IOException("Remoting session is closed", this._failure);
            id = checked(++this._nextRequest);
            this._pending.Add(id, request);
        }
        try
        {
            await this._send.WaitAsync(cancellationToken);
            try
            {
                validate?.Invoke();
                await this.WriteAsync(new Frame((byte)(command | 0x40), id, body), cancellationToken);
            }
            finally
            {
                this._send.Release();
            }
            return await request.Completion.Task.WaitAsync(cancellationToken);
        }
        catch
        {
            // A cancelled or timed-out CALL may still create remote objects; closing the session releases them
            this.Close(new IOException("Remoting request did not complete"));
            throw;
        }
        finally
        {
            lock (this._sync)
                this._pending.Remove(id);
        }
    }

    /// <summary>
    /// Writes a frame; a failed write closes the session
    /// </summary>
    /// <param name="frame">The frame</param>
    /// <param name="cancellationToken">Deadline for the write</param>
    private async Task WriteAsync(Frame frame, CancellationToken cancellationToken)
    {
        try
        {
            await this._stream.WriteAsync(frame.Encode(), cancellationToken);
        }
        catch
        {
            // A partial write invalidates the stream, for methods with and without a response
            this.Close(new IOException("Remoting write failed"));
            throw;
        }
    }

    /// <summary>
    /// Receives the frames of the Core until the session closes: responses complete their requests, pushed changes
    /// gather in a batch applied at its flush, pings and flushes are acknowledged
    /// </summary>
    private async Task ReceiveAsync()
    {
        try
        {
            while (!this._stop.IsCancellationRequested)
            {
                Frame frame = await Frame.ReadAsync(this._stream, MaxReceiveLength, this._stop.Token);
                if (frame.IsResponse)
                {
                    this.CompleteRequest(frame);
                    continue;
                }
                switch (frame.Command)
                {
                    case 1:
                        break;
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                    case 7:
                    case 8:
                        lock (this._sync)
                            this._batch.Add(frame);
                        continue;
                    case 6:
                    case 9:
                        this.ApplyBatch();
                        break;
                    default:
                        throw new InvalidDataException("Unknown Core command");
                }

                if (frame.RequestId.HasValue)
                {
                    await this._send.WaitAsync(this._stop.Token);
                    try
                    {
                        byte[] echo;
                        if (frame.Command == 1)
                            echo = frame.Body;
                        else
                            echo = [];
                        await this.WriteAsync(new Frame(0xc0, frame.RequestId, echo), this._stop.Token);
                    }
                    finally
                    {
                        this._send.Release();
                    }
                }
            }
        }
        catch (Exception error)
        {
            this.Close(error);
        }
    }

    /// <summary>
    /// Appends a part of a response to its pending request, completing it on the final part
    /// </summary>
    /// <param name="frame">The response frame</param>
    /// <exception cref="InvalidDataException">The response exceeds the receive limit</exception>
    private void CompleteRequest(Frame frame)
    {
        lock (this._sync)
        {
            if (!this._pending.TryGetValue(frame.RequestId!.Value, out PendingRequest? request))
                return;
            if (request.Body.Length + frame.Body.Length > MaxReceiveLength)
                throw new InvalidDataException("Remoting response exceeds the receive limit");
            request.Body.Write(frame.Body);
            if (frame.IsFinal)
                request.Completion.TrySetResult(request.Body.ToArray());
        }
    }

    /// <summary>
    /// Applies the frames of the complete change batch and publishes the new version
    /// </summary>
    private void ApplyBatch()
    {
        lock (this._sync)
        {
            foreach (Frame update in this._batch)
                this._graph.Ingest(update);
            this._batch.Clear();
            this._version++;
            TaskCompletionSource<long> changed = this._changed;
            this._changed = new TaskCompletionSource<long>(TaskCreationOptions.RunContinuationsAsynchronously);
            changed.TrySetResult(this._version);
        }
    }

    /// <summary>
    /// Closes the session once: fails the pending requests and the waits for changes, stops receiving and closes the
    /// connection
    /// </summary>
    /// <param name="error">The cause, reported to every later operation</param>
    private void Close(Exception error)
    {
        lock (this._sync)
        {
            if (this._failure != null)
                return;
            this._failure = error;
            foreach (PendingRequest request in this._pending.Values)
                request.Completion.TrySetException(error);
            this._pending.Clear();
            this._changed.TrySetResult(this._version);
        }
        this._stop.Cancel();
        this._stream.Dispose();
    }

    /// <summary>
    /// Throws when the session is disposed or closed
    /// </summary>
    private void ThrowIfClosed()
    {
        ObjectDisposedException.ThrowIf(this._disposed != 0, this);
        if (this._failure != null)
            throw new IOException("Remoting session is closed", this._failure);
    }

    /// <summary>
    /// Throws for a failure status of the Core; null, empty and Success are success
    /// </summary>
    /// <param name="status">The status of a reply</param>
    /// <exception cref="RoonCallException">The status is a failure</exception>
    private static void CheckStatus(string? status)
    {
        if (!string.IsNullOrEmpty(status) && status != "Success")
            throw new RoonCallException(status);
    }

    /// <summary>
    /// The connect request the installed Roon client sends, with its client broker id replaced
    /// </summary>
    /// <param name="clientId">The client broker id of the session</param>
    /// <returns>The encoded request</returns>
    private static byte[] ConnectRequest(Guid clientId)
    {
        const string template = "470181670000000100012c536f6f6c6f6f732e4d73672e446973747269627574656442726f6b65722e436f6e6e6563745265717565737424840e436c69656e7442726f6b6572496400000000000000000000000000000000228110436c69656e7442726f6b65724e616d650000000848512d30303435321b810f50726f746f636f6c56657273696f6e0000000232383e810c50726f746f636f6c48617368000000286161656464323265326536653435323233316537346464333039666662396432376139373531656420810c436c69656e744272616e63680000000a70726f64756374696f6e05030503";
        byte[] request = Convert.FromHexString(template);
        clientId.TryWriteBytes(request.AsSpan(72, 16));
        return request;
    }

    #endregion

    #region Properties

    /// <summary>
    /// The identity of the Core of the session
    /// </summary>
    public Guid BrokerId { get; }

    /// <summary>
    /// Version of the last complete group of pushed changes. Read fresh snapshots after it changes.
    /// </summary>
    public long Version { get { lock (this._sync) return this._version; } }

    /// <summary>
    /// Root service object id, pinned for the lifetime of the session
    /// </summary>
    public ulong RootId { get; private set; }

    #endregion

    #region Nested types

    /// <summary>
    /// A request waiting for its response, which may arrive in several parts
    /// </summary>
    private sealed class PendingRequest
    {
        /// <summary>
        /// The parts of the response received so far
        /// </summary>
        internal MemoryStream Body { get; } = new MemoryStream();

        /// <summary>
        /// Completes with the complete response, or fails when the session closes
        /// </summary>
        internal TaskCompletionSource<byte[]> Completion { get; } = new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    #endregion
}
