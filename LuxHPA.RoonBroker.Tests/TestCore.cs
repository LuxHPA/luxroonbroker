// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Protocol;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;

namespace LuxHPA.RoonBroker.Tests;

/// <summary>
/// A loopback broker fixture: it plays the Core for one session over a local socket
/// </summary>
internal sealed partial class TestCore : IAsyncDisposable
{
    #region Fields

    /// <summary>
    /// Deadline of the whole test, which also stops the reader
    /// </summary>
    private readonly CancellationTokenSource _stop = new CancellationTokenSource(TimeSpan.FromSeconds(10));

    /// <summary>
    /// Serializes the frames the fixture writes
    /// </summary>
    private readonly SemaphoreSlim _write = new SemaphoreSlim(1);

    /// <summary>
    /// The flushes waiting for the acknowledgement of the session, by request id
    /// </summary>
    private readonly ConcurrentDictionary<uint, TaskCompletionSource> _flushes = new ConcurrentDictionary<uint, TaskCompletionSource>();

    /// <summary>
    /// The method signatures the session declared, by method id
    /// </summary>
    private readonly Dictionary<uint, string> _methods = new Dictionary<uint, string>();

    /// <summary>
    /// The types the session defined for its outbound values
    /// </summary>
    private readonly ObjectGraph _clientSchemas = new ObjectGraph();

    /// <summary>
    /// The client end of the loopback connection
    /// </summary>
    private readonly TcpClient _client;

    /// <summary>
    /// The end of the loopback connection the fixture answers on
    /// </summary>
    private readonly TcpClient _server;

    /// <summary>
    /// The stream of the fixture end
    /// </summary>
    private readonly NetworkStream _stream;

    /// <summary>
    /// The loop that reads and answers the frames of the session
    /// </summary>
    private Task _reader = Task.CompletedTask;

    /// <summary>
    /// The id of the last FLUSH the fixture sent
    /// </summary>
    private int _flushId = 100;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates the fixture over the two ends of a loopback connection
    /// </summary>
    /// <param name="client">The end the session uses</param>
    /// <param name="server">The end the fixture uses</param>
    private TestCore(TcpClient client, TcpClient server)
    {
        this._client = client;
        this._server = server;
        this._stream = server.GetStream();
    }

    #endregion

    #region Public methods

    /// <summary>
    /// Closes the session, then the fixture
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (this.Session != null)
            await this.Session.DisposeAsync();
        this._stop.Cancel();
        this._client.Dispose();
        this._server.Dispose();
        await this._reader;
        this._stop.Dispose();
    }

    #endregion

    #region Internal methods

    /// <summary>
    /// Connects a session to a new fixture and publishes the initial state of the Core
    /// </summary>
    /// <param name="ownMac">The MAC address of the Squeezebox device 10, as the Core writes it</param>
    /// <param name="configuration">Whether the device carries the settings of <see cref="DeviceConfigurationFixture"/></param>
    /// <param name="enabled">Whether the configured device starts enabled</param>
    /// <param name="supportsDop">Whether the configured device offers DoP among its DSD strategies</param>
    /// <param name="raat">Whether the configured device is <see cref="RaatKey"/> of a RAAT endpoint, and no Squeezebox</param>
    /// <returns>The fixture with its connected session</returns>
    internal static async Task<TestCore> ConnectAsync(string ownMac, bool configuration = false, bool enabled = false, bool supportsDop = true, bool raat = false)
    {
        using TcpListener listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        TcpClient client = new TcpClient();
        await client.ConnectAsync(IPAddress.Loopback, ((IPEndPoint)listener.LocalEndpoint).Port);
        TcpClient server = await listener.AcceptTcpClientAsync();
        TestCore core = new TestCore(client, server);
        if (configuration)
            core.Configuration = new DeviceConfigurationFixture(ownMac, enabled, supportsDop, raat);
        Task initialize = core.InitializeAsync(ownMac);
        try
        {
            core.Session = await RoonSession.ConnectAsync(client.GetStream(), Guid.Parse("b64b4a90-209e-4768-a86d-fd9228db3996"), core.Token);
            await initialize;
            return core;
        }
        catch
        {
            await core.DisposeAsync();
            throw;
        }
    }

    /// <summary>
    /// Ends the connection at the end of the Core
    /// </summary>
    internal void Disconnect() => this._server.Dispose();

    /// <summary>
    /// Writes frames followed by a flush, and waits until the session acknowledges the flush
    /// </summary>
    /// <param name="frames">The frames of the change batch</param>
    internal async Task PublishAsync(params Frame[] frames)
    {
        uint id = checked((uint)Interlocked.Increment(ref this._flushId));
        TaskCompletionSource complete = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        this._flushes[id] = complete;
        await this._write.WaitAsync(this.Token);
        try
        {
            foreach (Frame frame in frames)
                await this._stream.WriteAsync(frame.Encode(), this.Token);
            await this._stream.WriteAsync(new Frame(0x46, id, []).Encode(), this.Token);
        }
        finally
        {
            this._write.Release();
        }
        await complete.Task.WaitAsync(this.Token);
    }

    /// <summary>
    /// Writes one frame, without a flush
    /// </summary>
    /// <param name="frame">The frame</param>
    internal async Task SendAsync(Frame frame)
    {
        await this._write.WaitAsync(this.Token);
        try
        {
            await this._stream.WriteAsync(frame.Encode(), this.Token);
        }
        finally
        {
            this._write.Release();
        }
    }

    /// <summary>
    /// An UPDATEOBJ frame of an object
    /// </summary>
    /// <param name="id">The id of the object</param>
    /// <param name="type">The id of its remote type</param>
    /// <param name="fields">Its encoded fields</param>
    /// <returns>The frame; a copy with header 3 makes it a new object</returns>
    internal static Frame Push(ulong id, uint type, WireWriter fields)
    {
        return new Frame(5, null, new WireWriter().UInt64(id).UInt32(type).Bytes(fields.ToArray()).ToArray());
    }

    /// <summary>
    /// A Page event of a virtual query, which the fixture defines as the event 232
    /// </summary>
    /// <param name="query">The id of the query</param>
    /// <param name="page">The number of the page</param>
    /// <param name="elements">The ids of the elements of the page</param>
    /// <returns>The event frame</returns>
    internal static Frame PageEvent(ulong query, int page, params ulong[] elements)
    {
        WireWriter list = new WireWriter().Int32(elements.Length);
        foreach (ulong element in elements)
            list.UInt64(element);
        byte[] bytes = list.ToArray();
        WireWriter body = new WireWriter().UInt64(query).UInt32(232).Int32(page).Int32(bytes.Length).Bytes(bytes);
        return new Frame(2, null, body.ToArray());
    }

    /// <summary>
    /// A DEFTYPE frame of a type of the catalog
    /// </summary>
    /// <param name="id">The id of the remote type</param>
    /// <param name="name">The name of the type, without its namespace</param>
    /// <param name="members">The members, in the order of their indexes</param>
    /// <returns>The frame</returns>
    internal static Frame Define(uint id, string name, params MemberDefinition[] members)
    {
        string fullName = "Sooloos.Broker.Api." + name;
        WireWriter writer = new WireWriter().UInt32(id).String(fullName).Int32(members.Length);
        foreach (MemberDefinition member in members)
            writer.String("fixture " + fullName + "::" + member.Name).Int32(member.Type);
        return new Frame(7, null, writer.ToArray());
    }

    /// <summary>
    /// Makes objects reachable from the root service, so that a collection keeps them
    /// </summary>
    /// <param name="ids">The ids of the objects</param>
    internal Task HoldAsync(params ulong[] ids)
    {
        WireWriter held = new WireWriter().Int32(ids.Length);
        foreach (ulong id in ids)
            held.UInt64(id);
        return this.PublishAsync(
            Define(19, "DataList<Sooloos.Broker.Api.Held>"),
            Push(90, 19, held) with { Header = 3 },
            Push(5, 1, new WireWriter().Int32(1).UInt64(6).Int32(2).UInt64(50).Int32(3).UInt64(90).Int32(0)));
    }

    /// <summary>
    /// Publishes the playlist service of <see cref="PlaylistFixture"/> and lets it answer the calls on the service
    /// </summary>
    internal async Task PublishPlaylistsAsync()
    {
        this.Playlists = new PlaylistFixture();
        await this.PublishAsync(PlaylistFixture.Frames());
    }

    /// <summary>
    /// Publishes the objects of the album the fixture answers
    /// </summary>
    internal Task PublishAlbumAsync()
    {
        return this.PublishAsync(
            Define(10, "Album", new MemberDefinition("MainPerformers", 23)),
            Define(11, "DataList<Sooloos.Broker.Api.PerformerLite>"),
            Define(12, "PerformerLite", new MemberDefinition("Name", 20)),
            Push(100, 10, new WireWriter().Int32(1).UInt64(101).Int32(0)) with { Header = 3 },
            Push(101, 11, new WireWriter().Int32(1).UInt64(102)) with { Header = 3 },
            Push(102, 12, new WireWriter().Int32(1).String("Miles Davis").Int32(0)) with { Header = 3 });
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Plays the handshake of the Core, checks the connect request and publishes the initial state
    /// </summary>
    /// <param name="ownMac">The MAC address of the Squeezebox device 10</param>
    private async Task InitializeAsync(string ownMac)
    {
        byte[] hello = new byte[38];
        await this._stream.ReadExactlyAsync(hello, this.Token);
        Assert.Equal(Convert.FromHexString("524F4F4E0104904A4BB69E206847A86DFD9228DB3996"), hello.AsSpan(0, 22).ToArray());
        foreach (byte value in Convert.FromHexString("524F4F4E0180"))
            await this._stream.WriteAsync(new byte[] { value }, this.Token);
        byte[] sessionRequest = new byte[6];
        await this._stream.ReadExactlyAsync(sessionRequest, this.Token);
        Assert.Equal(Convert.FromHexString("524F4F4E0102"), sessionRequest);
        await this._stream.WriteAsync(Convert.FromHexString("524F4F4E018200000000000000000000000000000000"), this.Token);
        byte[] connect = new byte[235];
        await this._stream.ReadExactlyAsync(connect, this.Token);
        string template = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Fixtures/connect-request.hex"), this.Token);
        byte[] expected = Convert.FromHexString(template.Trim());
        hello.AsSpan(22, 16).CopyTo(expected.AsSpan(72, 16));
        Assert.Equal(expected, connect);
        Frame root = await Frame.ReadAsync(this._stream, 65536, this.Token);
        Assert.Equal(2, root.Command);
        Assert.Equal(Convert.FromHexString("bcd36e8478a3e111b2725b4a6188709b"), root.Body);
        this._reader = this.ReadAsync();
        Frame[] initial = InitialState(ownMac);
        if (this.Configuration != null)
        {
            // The frames of the configured device replace the ones of the same type or object; definitions go first
            Frame[] configured = this.Configuration.InitialFrames();
            HashSet<(bool, ulong)> replaced = [.. configured.Select(TargetOf)];
            Frame[] frames = [.. initial.Where(frame => !replaced.Contains(TargetOf(frame))), .. configured];
            initial = [.. frames.Where(frame => frame.Command == 7), .. frames.Where(frame => frame.Command != 7)];
        }
        await this.PublishAsync(initial);
        await this.SendAsync(new Frame(0xc0, root.RequestId, new WireWriter().String("Success").UInt64(5).ToArray()));
    }

    /// <summary>
    /// What a frame of the initial state describes
    /// </summary>
    /// <param name="frame">The frame</param>
    /// <returns>Whether it is a type, and the id of the type or of the object</returns>
    private static (bool IsType, ulong Id) TargetOf(Frame frame)
    {
        WireReader reader = new WireReader(frame.Body);
        return frame.Command == 7 ? (true, reader.UInt32()) : (false, reader.UInt64());
    }

    /// <summary>
    /// Answers the frames of the session until the connection closes
    /// </summary>
    private async Task ReadAsync()
    {
        try
        {
            while (!this.Token.IsCancellationRequested)
            {
                Frame frame = await Frame.ReadAsync(this._stream, 65536, this.Token);
                if (frame.IsResponse)
                {
                    if (this._flushes.TryRemove(frame.RequestId!.Value, out TaskCompletionSource? complete))
                        complete.TrySetResult();
                    continue;
                }
                switch (frame.Command)
                {
                    case 1:
                        await this.SendAsync(new Frame(0xc0, frame.RequestId, frame.Body));
                        break;
                    case 3:
                        await this.AnswerCallAsync(frame);
                        break;
                    case 4:
                        await this.AcknowledgeReleaseAsync(frame);
                        break;
                    case 5:
                        this._clientSchemas.Ingest(new Frame(7, null, frame.Body));
                        break;
                    case 6:
                        WireReader reader = new WireReader(frame.Body);
                        uint id = reader.UInt32();
                        this._methods[id] = reader.String()!;
                        break;
                    default:
                        throw new InvalidDataException("Unexpected test-client command");
                }
            }
        }
        catch (Exception error)
        {
            if (!(error is IOException || error is OperationCanceledException || error is ObjectDisposedException))
                throw;
            foreach (TaskCompletionSource complete in this._flushes.Values)
                complete.TrySetException(error);
        }
    }

    /// <summary>
    /// Logs a method call and answers it with the first fixture that handles it
    /// </summary>
    /// <param name="frame">The CALL frame</param>
    private async Task AnswerCallAsync(Frame frame)
    {
        WireReader reader = new WireReader(frame.Body);
        ulong target = reader.UInt64();
        string signature = this._methods[reader.UInt32()];
        byte[] arguments = reader.Bytes(reader.Remaining).ToArray();
        this.CallLog.Enqueue(new MethodCall(target, signature, arguments, frame.RequestId.HasValue));
        if (this.Configuration != null && await this.Configuration.HandleAsync(this, target, signature, arguments, frame.RequestId))
            return;
        if (this.Playlists != null && await this.Playlists.HandleAsync(this, target, signature, frame.RequestId))
            return;
        if (!frame.RequestId.HasValue)
            return;
        byte[]? reply = this.Responder?.Invoke(target, signature);
        if (reply != null)
        {
            await this.SendAsync(new Frame(0xc0, frame.RequestId, reply));
            return;
        }
        // A page the test does not answer: it only watches when it is asked for
        if (signature.Contains("::RetainPage(", StringComparison.Ordinal))
            return;
        Assert.Equal(50ul, target);
        Assert.Contains("::GetAlbum(", signature);
        await this.SendAsync(new Frame(0xc0, frame.RequestId, new WireWriter().String("Success").UInt64(100).ToArray()));
        this.AlbumRequested.TrySetResult();
    }

    /// <summary>
    /// Records the objects a GCOBJS frame releases and acknowledges it, once <see cref="HeldRelease"/> completes when set
    /// </summary>
    /// <param name="frame">The GCOBJS frame</param>
    private async Task AcknowledgeReleaseAsync(Frame frame)
    {
        WireReader reader = new WireReader(frame.Body);
        int count = reader.Int32();
        for (int i = 0; i < count; i++)
            this.ReleasedIds.Add(reader.UInt64());
        reader.Finish();
        Frame acknowledgement = new Frame(0xc0, frame.RequestId, []);
        TaskCompletionSource? held = this.HeldRelease;
        if (held == null)
            await this.SendAsync(acknowledgement);
        else
        {
            // The reader keeps answering the other frames while the release is held
            _ = Task.Run(async () =>
            {
                await held.Task.WaitAsync(this.Token);
                await this.SendAsync(acknowledgement);
            });
        }
    }

    /// <summary>
    /// The initial state: broker 5, transport 6 with the Squeezebox devices 10 and 11, their endpoints 20 and 21, the
    /// zones 30 and 31 with one endpoint each, and the library 50
    /// </summary>
    /// <param name="ownMac">The MAC address of the device 10</param>
    /// <returns>The definitions, then the new objects</returns>
    private static Frame[] InitialState(string ownMac)
    {
        Frame[] definitions =
        [
            Define(1, "Broker", new MemberDefinition("Transport", 23), new MemberDefinition("Library", 23),
                new MemberDefinition("Held", 23)),
            Define(2, "Transport", new MemberDefinition("SqueezeboxAudioDevices", 23), new MemberDefinition("Endpoints", 23), new MemberDefinition("Zones", 23), new MemberDefinition("RaatServers", 23)),
            Define(3, "DataList<Sooloos.Broker.Api.SqueezeboxAudioDevice>"),
            Define(4, "SqueezeboxAudioDevice", new MemberDefinition("MacAddress", 20), new MemberDefinition("IsEnabled", 2), new MemberDefinition("Endpoint", 23), new MemberDefinition("Name", 20)),
            Define(5, "Endpoint", new MemberDefinition("EndpointId", 4), new MemberDefinition("Zone", 23), new MemberDefinition("Name", 20), new MemberDefinition("Device", 23)),
            Define(6, "Zone", new MemberDefinition("ZoneId", 4), new MemberDefinition("Endpoints", 23), new MemberDefinition("Name", 20)),
            Define(7, "DataList<Sooloos.Broker.Api.Endpoint>"),
            Define(8, "DataList<Sooloos.Broker.Api.Zone>"),
            Define(9, "Library", new MemberDefinition("AlbumCount", 0), new MemberDefinition("TrackCount", 0)),
        ];
        Frame[] objects =
        [
            Push(5, 1, new WireWriter().Int32(1).UInt64(6).Int32(2).UInt64(50).Int32(0)),
            Push(6, 2, new WireWriter().Int32(1).UInt64(7).Int32(2).UInt64(8).Int32(3).UInt64(9).Int32(0)),
            Push(7, 3, new WireWriter().Int32(2).UInt64(10).UInt64(11)),
            Push(8, 7, new WireWriter().Int32(2).UInt64(20).UInt64(21)),
            Push(9, 8, new WireWriter().Int32(2).UInt64(30).UInt64(31)),
            Push(10, 4, new WireWriter().Int32(1).String(ownMac).Int32(2).Boolean(true).Int32(3).UInt64(20).Int32(4).String("aa").Int32(0)),
            Push(11, 4, new WireWriter().Int32(1).String("02:00:00:00:00:01").Int32(2).Boolean(true).Int32(3).UInt64(21).Int32(4).String("aa").Int32(0)),
            Push(20, 5, new WireWriter().Int32(1).ByteArray([20]).Int32(2).UInt64(30).Int32(3).String("aa").Int32(0)),
            Push(21, 5, new WireWriter().Int32(1).ByteArray([21]).Int32(2).UInt64(31).Int32(3).String("aa").Int32(0)),
            Push(30, 6, new WireWriter().Int32(1).ByteArray([30]).Int32(2).UInt64(40).Int32(3).String("aa").Int32(0)),
            Push(31, 6, new WireWriter().Int32(1).ByteArray([31]).Int32(2).UInt64(41).Int32(3).String("aa").Int32(0)),
            Push(40, 7, new WireWriter().Int32(1).UInt64(20)),
            Push(41, 7, new WireWriter().Int32(1).UInt64(21)),
            Push(50, 9, new WireWriter().Int32(1).Int32(1).Int32(2).Int32(2).Int32(0)),
        ];
        Frame[] frames = new Frame[definitions.Length + objects.Length];
        definitions.CopyTo(frames, 0);
        for (int i = 0; i < objects.Length; i++)
            frames[definitions.Length + i] = objects[i] with { Header = 3 };
        return frames;
    }

    #endregion

    #region Properties

    /// <summary>
    /// The key of the configured device when it is one of a RAAT endpoint
    /// </summary>
    internal static RoonRaatKey RaatKey { get; } = new RoonRaatKey(Guid.Parse("7a4c1f52-3f0e-4a6b-8f64-1f1f0c7e2d11"), Guid.Parse("00000000-0000-0000-0000-021122334455"));

    /// <summary>
    /// The session connected to the fixture
    /// </summary>
    internal RoonSession Session { get; private set; } = null!;

    /// <summary>
    /// The deadline of the test
    /// </summary>
    internal CancellationToken Token => this._stop.Token;

    /// <summary>
    /// The configurable Squeezebox device, when the fixture was connected with one
    /// </summary>
    internal DeviceConfigurationFixture? Configuration { get; private set; }

    /// <summary>
    /// The playlist service, once published
    /// </summary>
    internal PlaylistFixture? Playlists { get; private set; }

    /// <summary>
    /// The method calls of the session, in the order they arrived
    /// </summary>
    internal ConcurrentQueue<MethodCall> CallLog { get; } = new ConcurrentQueue<MethodCall>();

    /// <summary>
    /// The object ids the session released
    /// </summary>
    internal ConcurrentBag<ulong> ReleasedIds { get; } = new ConcurrentBag<ulong>();

    /// <summary>
    /// Completes when the session asks for the album the fixture answers
    /// </summary>
    internal TaskCompletionSource AlbumRequested { get; } = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>
    /// While set, the acknowledgement of a release of objects waits until it completes
    /// </summary>
    internal TaskCompletionSource? HeldRelease { get; set; }

    /// <summary>
    /// Answers a call that expects a reply, by target and signature: the body of the reply, or null to leave the call to
    /// the search the fixture answers
    /// </summary>
    internal Func<ulong, string, byte[]?>? Responder { get; set; }

    #endregion

    #region Nested types

    /// <summary>
    /// A member of a type the fixture defines
    /// </summary>
    /// <param name="Name">The name of the member</param>
    /// <param name="Type">Its property encoding</param>
    internal sealed record MemberDefinition(string Name, int Type);

    /// <summary>
    /// A method call the session sent
    /// </summary>
    /// <param name="Target">The id of the target object</param>
    /// <param name="Signature">The signature of the method</param>
    /// <param name="Arguments">The encoded arguments</param>
    /// <param name="ExpectsResponse">Whether the call carries a request id</param>
    internal sealed record MethodCall(ulong Target, string Signature, byte[] Arguments, bool ExpectsResponse);

    #endregion
}
