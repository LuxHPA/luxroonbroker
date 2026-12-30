// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json.Nodes;

namespace LuxHPA.RoonBroker.Tests;

/// <summary>
/// The Core's side of a connection to a server of a RAAT endpoint
/// </summary>
internal sealed class FakeCoreConnection : IDisposable
{
    #region Fields

    /// <summary>
    /// The connection
    /// </summary>
    private readonly TcpClient _client = new TcpClient();

    /// <summary>
    /// The id of the last request
    /// </summary>
    private uint _lastId;

    #endregion

    #region Public methods

    /// <summary>
    /// Closes the connection
    /// </summary>
    public void Dispose() => this._client.Dispose();

    #endregion

    #region Internal methods

    /// <summary>
    /// Connects to a server on this machine
    /// </summary>
    /// <param name="port">The port</param>
    /// <returns>The connection</returns>
    internal static async Task<FakeCoreConnection> ConnectAsync(int port)
    {
        FakeCoreConnection connection = new FakeCoreConnection();
        await connection._client.ConnectAsync(IPAddress.Loopback, port);
        return connection;
    }

    /// <summary>
    /// Sends a frame
    /// </summary>
    /// <param name="type">The type</param>
    /// <param name="body">The body</param>
    /// <returns>The task of the send</returns>
    internal async Task SendAsync(uint type, byte[] body)
    {
        byte[] frame = new byte[8 + body.Length];
        BinaryPrimitives.WriteInt32BigEndian(frame, frame.Length);
        BinaryPrimitives.WriteUInt32BigEndian(frame.AsSpan(4), type);
        body.CopyTo(frame, 8);
        await this._client.GetStream().WriteAsync(frame);
    }

    /// <summary>
    /// Sends a command to the script of the tests
    /// </summary>
    /// <param name="command">The command</param>
    /// <returns>The task of the send</returns>
    internal Task CommandAsync(string command) => this.SendAsync(1, Encoding.UTF8.GetBytes(command));

    /// <summary>
    /// Sends a request
    /// </summary>
    /// <param name="request">The fields</param>
    /// <returns>The id of the request</returns>
    internal async Task<uint> RequestAsync(JsonObject request)
    {
        byte[] json = Encoding.UTF8.GetBytes(request.ToJsonString());
        byte[] body = new byte[4 + json.Length];
        BinaryPrimitives.WriteUInt32BigEndian(body, ++this._lastId);
        json.CopyTo(body, 4);
        await this.SendAsync(0x80000001, body);
        return this._lastId;
    }

    /// <summary>
    /// Loads a script and reads the response
    /// </summary>
    /// <param name="script">The script</param>
    /// <param name="module">The name of the module it is, null to run it</param>
    /// <returns>The response</returns>
    internal async Task<JsonObject> LoadAsync(string script, string? module = null)
    {
        await this.RequestAsync(new JsonObject { ["request"] = "load_script", ["script"] = script, ["name"] = module ?? "test", ["module"] = module });
        return (await this.ResponseAsync()).Fields;
    }

    /// <summary>
    /// Reads the next frame
    /// </summary>
    /// <returns>The type and the body, null when the endpoint closed the connection</returns>
    internal async Task<(uint Type, byte[] Body)?> ReceiveAsync()
    {
        using CancellationTokenSource timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        byte[] header = new byte[8];
        try
        {
            await this._client.GetStream().ReadExactlyAsync(header, timeout.Token);
            byte[] body = new byte[BinaryPrimitives.ReadInt32BigEndian(header) - 8];
            await this._client.GetStream().ReadExactlyAsync(body, timeout.Token);
            return (BinaryPrimitives.ReadUInt32BigEndian(header.AsSpan(4)), body);
        }
        catch (IOException)
        {
            return null;
        }
    }

    /// <summary>
    /// Reads a response
    /// </summary>
    /// <returns>The id of the request, true for the final response, the fields</returns>
    internal async Task<(uint Id, bool IsFinal, JsonObject Fields)> ResponseAsync()
    {
        (uint type, byte[] body) = (await this.ReceiveAsync())!.Value;
        Assert.Equal(0x80000002u, type);
        return (BinaryPrimitives.ReadUInt32BigEndian(body), body[4] == 1, JsonNode.Parse(body.AsSpan(5))!.AsObject());
    }

    /// <summary>
    /// Reads an answer of the script of the tests
    /// </summary>
    /// <returns>The words</returns>
    internal async Task<string> AnswerAsync()
    {
        (uint type, byte[] body) = (await this.ReceiveAsync())!.Value;
        Assert.Equal(2u, type);
        return Encoding.UTF8.GetString(body);
    }

    #endregion
}
