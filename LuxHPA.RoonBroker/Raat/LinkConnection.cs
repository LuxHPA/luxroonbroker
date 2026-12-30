// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Buffers.Binary;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Channels;

namespace LuxHPA.RoonBroker.Raat;

/// <summary>
/// One connection of the Core to a server of the endpoint. A frame is its length, its type and its body: a JSON request,
/// a response, a keepalive or a message of the scripts.
/// </summary>
/// <param name="socket">The accepted connection, owned by this object</param>
/// <param name="request">Takes the requests: the id and the fields</param>
/// <param name="message">Takes the messages of the scripts: the type and the body</param>
internal sealed class LinkConnection(Socket socket, Action<uint, JsonObject> request, Action<uint, byte[]> message)
{
    #region Constants

    /// <summary>
    /// The longest body
    /// </summary>
    private const int MaxBodyLength = 4 * 1024 * 1024;

    /// <summary>
    /// The most frames waiting to be sent. A Core that reads nothing for that long is gone.
    /// </summary>
    private const int MaxPendingFrames = 1024;

    /// <summary>
    /// The bytes before the body
    /// </summary>
    private const int HeaderLength = 8;

    /// <summary>
    /// The first type of the frames of the connection; the lower ones are messages of the scripts
    /// </summary>
    private const uint FirstLinkType = 0x80000000;

    /// <summary>
    /// A request: its id and JSON
    /// </summary>
    private const uint RequestType = 0x80000001;

    /// <summary>
    /// A response: the id of the request, 1 for the final one, JSON
    /// </summary>
    private const uint ResponseType = 0x80000002;

    /// <summary>
    /// A keepalive, without body
    /// </summary>
    private const uint KeepaliveType = 0x80000003;

    /// <summary>
    /// Starts the keepalives: their interval and the silence after which the connection is lost, in milliseconds
    /// </summary>
    private const uint BeginKeepaliveType = 0x80000004;

    /// <summary>
    /// Ends the keepalives
    /// </summary>
    private const uint EndKeepaliveType = 0x80000005;

    /// <summary>
    /// The id of a request that wants no response
    /// </summary>
    private const uint NoResponse = 0xFFFFFFFF;

    #endregion

    #region Fields

    /// <summary>
    /// The frames waiting to be sent
    /// </summary>
    private readonly Channel<byte[]> _pending = Channel.CreateBounded<byte[]>(MaxPendingFrames);

    /// <summary>
    /// Stops the connection
    /// </summary>
    private readonly CancellationTokenSource _stop = new CancellationTokenSource();

    /// <summary>
    /// The longest silence of the Core, infinite without keepalives
    /// </summary>
    private TimeSpan _timeout = Timeout.InfiniteTimeSpan;

    #endregion

    #region Internal methods

    /// <summary>
    /// Reads and writes until either side closes
    /// </summary>
    /// <returns>The task that completes when the connection is closed</returns>
    internal async Task RunAsync()
    {
        Task send = this.SendAsync();
        using Timer keepalive = new Timer(_ => this.Send(KeepaliveType, []));
        try
        {
            await this.ReceiveAsync(keepalive);
        }
        catch (Exception exception) when (exception is IOException or SocketException or OperationCanceledException or InvalidDataException)
        {
        }
        this.Close();
        await send;
        socket.Dispose();
    }

    /// <summary>
    /// Closes the connection, from any thread. What waits on it goes on elsewhere, so that the caller may hold a lock.
    /// </summary>
    internal void Close() => _ = this._stop.CancelAsync();

    /// <summary>
    /// Sends a message of the scripts
    /// </summary>
    /// <param name="type">Its type</param>
    /// <param name="body">Its body</param>
    /// <exception cref="ArgumentException">The type is not one of the scripts, or the body is too long</exception>
    internal void SendMessage(long type, ReadOnlySpan<byte> body)
    {
        if (type is < 0 or >= FirstLinkType || body.Length > MaxBodyLength)
            throw new ArgumentException("Invalid message");
        this.Send((uint)type, body);
    }

    /// <summary>
    /// Sends a response
    /// </summary>
    /// <param name="id">The id of the request</param>
    /// <param name="isFinal">False when others will follow</param>
    /// <param name="status">The status</param>
    /// <param name="fields">The other fields, null for none</param>
    internal void Respond(uint id, bool isFinal, string status, JsonObject? fields = null)
    {
        if (id == NoResponse)
            return;
        fields ??= new JsonObject();
        fields["status"] = status;
        byte[] json = JsonSerializer.SerializeToUtf8Bytes(fields);
        byte[] body = new byte[5 + json.Length];
        BinaryPrimitives.WriteUInt32BigEndian(body, id);
        body[4] = isFinal ? (byte)1 : (byte)0;
        json.CopyTo(body, 5);
        this.Send(ResponseType, body);
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Reads frames until the connection fails or the Core closes it
    /// </summary>
    /// <param name="keepalive">Sends the keepalives</param>
    /// <returns>The task of the loop</returns>
    private async Task ReceiveAsync(Timer keepalive)
    {
        await using NetworkStream stream = new NetworkStream(socket, false);
        byte[] header = new byte[HeaderLength];
        while (true)
        {
            using CancellationTokenSource silence = CancellationTokenSource.CreateLinkedTokenSource(this._stop.Token);
            silence.CancelAfter(this._timeout);
            await stream.ReadExactlyAsync(header, silence.Token);
            uint length = BinaryPrimitives.ReadUInt32BigEndian(header) - HeaderLength;
            uint type = BinaryPrimitives.ReadUInt32BigEndian(header.AsSpan(4));
            if (length > MaxBodyLength)
                throw new InvalidDataException("The length of the frame is not valid");
            byte[] body = new byte[length];
            await stream.ReadExactlyAsync(body, silence.Token);
            switch (type)
            {
                case RequestType:
                    this.OnRequest(body);
                    break;
                case BeginKeepaliveType:
                    if (length != 8)
                        throw new InvalidDataException("The keepalive request is not valid");
                    TimeSpan interval = TimeSpan.FromMilliseconds(Math.Max(1, BinaryPrimitives.ReadUInt32BigEndian(body)));
                    this._timeout = TimeSpan.FromMilliseconds(Math.Clamp(BinaryPrimitives.ReadUInt32BigEndian(body.AsSpan(4)), 1, int.MaxValue));
                    keepalive.Change(TimeSpan.Zero, interval);
                    break;
                case EndKeepaliveType:
                    this._timeout = Timeout.InfiniteTimeSpan;
                    keepalive.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
                    break;
                case < FirstLinkType:
                    message(type, body);
                    break;
            }
        }
    }

    /// <summary>
    /// Decodes a request and passes it on
    /// </summary>
    /// <param name="body">The id and the JSON</param>
    private void OnRequest(byte[] body)
    {
        if (body.Length < 4)
            throw new InvalidDataException("The request has no id");
        uint id = BinaryPrimitives.ReadUInt32BigEndian(body);
        JsonObject? fields = null;
        try
        {
            fields = JsonNode.Parse(body.AsSpan(4)) as JsonObject;
        }
        catch (JsonException)
        {
        }
        if (fields == null)
            this.Respond(id, true, "InvalidJson", new JsonObject { ["text"] = "invalid JSON" });
        else
            request(id, fields);
    }

    /// <summary>
    /// Queues a frame. When the queue is full the connection closes.
    /// </summary>
    /// <param name="type">The type</param>
    /// <param name="body">The body</param>
    private void Send(uint type, ReadOnlySpan<byte> body)
    {
        byte[] frame = new byte[HeaderLength + body.Length];
        BinaryPrimitives.WriteInt32BigEndian(frame, frame.Length);
        BinaryPrimitives.WriteUInt32BigEndian(frame.AsSpan(4), type);
        body.CopyTo(frame.AsSpan(HeaderLength));
        if (!this._pending.Writer.TryWrite(frame))
            this.Close();
    }

    /// <summary>
    /// Sends the queued frames until the connection closes
    /// </summary>
    /// <returns>The task of the loop</returns>
    private async Task SendAsync()
    {
        try
        {
            await foreach (byte[] frame in this._pending.Reader.ReadAllAsync(this._stop.Token))
                for (int sent = 0; sent < frame.Length;)
                    sent += await socket.SendAsync(frame.AsMemory(sent), this._stop.Token);
        }
        catch (Exception exception) when (exception is SocketException or OperationCanceledException)
        {
            this.Close();
        }
    }

    #endregion
}
