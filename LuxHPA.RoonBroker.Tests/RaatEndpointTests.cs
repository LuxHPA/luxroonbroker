// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Protocol;
using LuxHPA.RoonBroker.Raat;
using System.Buffers.Binary;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text.Json.Nodes;

namespace LuxHPA.RoonBroker.Tests;

/// <summary>
/// An endpoint against a fake Core on the loopback address, with a script of ours in place of the Core's
/// </summary>
public sealed class RaatEndpointTests : IDisposable
{
    #region Fields

    /// <summary>
    /// The discovery socket of the fake Core
    /// </summary>
    private readonly UdpClient _core = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));

    /// <summary>
    /// The player
    /// </summary>
    private readonly FakePlayer _player = new FakePlayer();

    /// <summary>
    /// The endpoint
    /// </summary>
    private RaatEndpoint? _endpoint;

    #endregion

    #region Public methods

    /// <summary>
    /// Closes the endpoint
    /// </summary>
    public void Dispose()
    {
        this._endpoint?.Dispose();
        this._core.Dispose();
    }

    /// <summary>
    /// The Core finds the endpoint, enables the player, sets it up and plays: the samples arrive whole at their
    /// position, and what the player changes comes back
    /// </summary>
    [Fact]
    public async Task CorePlaysThroughItsScriptAsync()
    {
        using FakeCoreConnection manager = await FakeCoreConnection.ConnectAsync(await this.DiscoverAsync(IPAddress.Loopback));
        using FakeCoreConnection device = await FakeCoreConnection.ConnectAsync(await this.EnableAsync(manager));
        await LoadEndpointScriptAsync(device);

        await device.CommandAsync("info");
        Assert.Equal($"info {this._player.Id} pcm 44100 16 2 true", await device.AnswerAsync());
        await device.CommandAsync("tick");
        Assert.Equal("tick 3", await device.AnswerAsync());

        await device.CommandAsync("setup pcm 44100 16 2");
        Assert.Equal("path {\"signal_path\":[{\"type\":\"output\"}]}", await device.AnswerAsync());
        string[] ready = (await device.AnswerAsync()).Split(' ');
        Assert.Equal("ready", ready[0]);
        Assert.Equal(this._player.Formats[0], this._player.Setup);

        byte[] query = [.. "RAATCLKQ"u8, 0, 0, 0, 9];
        await this._core.SendAsync(query, new IPEndPoint(IPAddress.Loopback, int.Parse(ready[1])));
        byte[] clock = await this.ReceiveClockAsync();
        Assert.Equal(9, BinaryPrimitives.ReadInt32BigEndian(clock.AsSpan(8)));
        Assert.InRange(BinaryPrimitives.ReadInt64BigEndian(clock.AsSpan(12)), 0, 10_000_000_000);
        Assert.Equal(250_000_000, BinaryPrimitives.ReadInt64BigEndian(clock.AsSpan(20)));
        Assert.Equal("clock nil", await device.AnswerAsync());

        // 100 frames without channels, then 300 whole frames in pieces that ignore the commands
        byte[] samples = new byte[1200];
        new Random(1).NextBytes(samples);
        byte[] audio = [3, .. new byte[8], 1, .. new byte[4], 0, 0, 0, 0, 100, .. new byte[4], 1, 255, 255, 255, 255, 0, 0, 0, 1, 44, 0, 0, 4, 176, .. samples];
        using TcpClient sender = new TcpClient();
        await sender.ConnectAsync(IPAddress.Loopback, int.Parse(ready[2]));
        await device.CommandAsync("start 50");
        Assert.Equal("started", await device.AnswerAsync());
        foreach (byte[] piece in audio.Chunk(500))
        {
            await sender.GetStream().WriteAsync(piece);
            await Task.Delay(5);
        }
        (RaatStream stream, long sample, _) = this._player.Playing!.Value;
        Assert.Equal(50, sample);
        byte[] played = new byte[1400];
        using CancellationTokenSource timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        for (int length = 0; length < played.Length;)
            length += await stream.ReadAsync(sample + length / 4, played.AsMemory(length), timeout.Token);
        Assert.Equal([.. new byte[200], .. samples], played);

        await device.CommandAsync("stop");
        Assert.Equal("stopped 7", await device.AnswerAsync());

        // Two seconds before the first sample
        long asked = Stopwatch.GetTimestamp();
        await device.CommandAsync("start -88200");
        Assert.Equal("started", await device.AnswerAsync());
        (_, sample, long timestamp) = this._player.Playing!.Value;
        Assert.Equal(0, sample);
        Assert.InRange(Stopwatch.GetElapsedTime(asked, timestamp).TotalSeconds, 2, 12);
        sender.Close();
        Assert.Equal("closed", await device.AnswerAsync());

        await device.CommandAsync("volume 12.0");
        Assert.Equal("volume 12", await device.AnswerAsync());

        device.Dispose();
        Assert.True(await this._player.TornDown.WaitAsync(TimeSpan.FromSeconds(10)));
        Assert.Null(this._player.Setup);
    }

    /// <summary>
    /// A setup that fails names its reason, and a second session takes the output from the first one
    /// </summary>
    [Fact]
    public async Task SetupReportsFailuresAndLossAsync()
    {
        using FakeCoreConnection manager = await FakeCoreConnection.ConnectAsync(await this.DiscoverAsync(IPAddress.Loopback));
        int port = await this.EnableAsync(manager);
        using FakeCoreConnection first = await FakeCoreConnection.ConnectAsync(port);
        await LoadEndpointScriptAsync(first);
        await first.CommandAsync("setup pcm 96000 24 2");
        Assert.Equal("failed RAAT__OUTPUT_PLUGIN_STATUS_FORMAT_NOT_SUPPORTED", await first.AnswerAsync());
        this._player.Failure = new RaatSetupException(RaatSetupFailure.DeviceInUse, "test");
        await first.CommandAsync("setup dsd 2822400 1 2");
        Assert.Equal("failed RAAT__OUTPUT_PLUGIN_STATUS_DEVICE_IN_USE", await first.AnswerAsync());
        this._player.Failure = null;
        await SetUpAsync(first, "pcm 44100 16 2");

        using FakeCoreConnection second = await FakeCoreConnection.ConnectAsync(port);
        await LoadEndpointScriptAsync(second);
        await SetUpAsync(second, "pcm 44100 16 2");
        Assert.Equal("lost", await first.AnswerAsync());
        this._player.LoseOutput();
        Assert.Equal("lost", await second.AnswerAsync());
    }

    /// <summary>
    /// The Core resumes DSD from the sample heard at the stop, which can be inside a byte: the player starts from the byte
    /// </summary>
    [Fact]
    public async Task DsdStartsFromWholeBytesAsync()
    {
        using FakeCoreConnection manager = await FakeCoreConnection.ConnectAsync(await this.DiscoverAsync(IPAddress.Loopback));
        using FakeCoreConnection device = await FakeCoreConnection.ConnectAsync(await this.EnableAsync(manager));
        await LoadEndpointScriptAsync(device);
        await SetUpAsync(device, "dsd 2822400 1 2");
        await device.CommandAsync("start 18173708");
        Assert.Equal("started", await device.AnswerAsync());
        Assert.Equal(18173704, this._player.Playing!.Value.Sample);
    }

    /// <summary>
    /// The manager lists the formats, stores the configuration of the Core, and closes a device no one keeps enabled
    /// </summary>
    [Fact]
    public async Task ManagerConfiguresAndDisablesAsync()
    {
        using FakeCoreConnection manager = await FakeCoreConnection.ConnectAsync(await this.DiscoverAsync(IPAddress.Loopback));
        using FakeCoreConnection device = await FakeCoreConnection.ConnectAsync(await this.EnableAsync(manager));
        await manager.RequestAsync(new JsonObject { ["request"] = "set_device_config", ["device_id"] = this._player.Id.ToString(), ["config"] = new JsonObject { ["a"] = 1 } });
        Assert.Equal("DeviceChanged", (string?)(await manager.ResponseAsync()).Fields["status"]);
        Assert.True((await manager.ResponseAsync()).IsFinal);
        await manager.RequestAsync(new JsonObject { ["request"] = "get_device_config", ["device_id"] = this._player.Id.ToString() });
        JsonObject configuration = (await manager.ResponseAsync()).Fields;
        Assert.Equal(1, (int?)configuration["config"]!["a"]);
        Assert.Equal(this._player.Id.ToString(), (string?)configuration["config"]!["unique_id"]);
        Assert.Equal("dsd", (string?)configuration["config_info"]!["supported_formats"]![1]!["sample_type"]);

        uint disable = await manager.RequestAsync(new JsonObject { ["request"] = "disable_device", ["subscription_id"] = "enable" });
        Assert.Equal((2u, true, "Canceled"), Summary(await manager.ResponseAsync()));
        JsonObject changed = (await manager.ResponseAsync()).Fields;
        Assert.Null(changed["device"]!["discovery_data"]);
        Assert.Equal((disable, true, "Success"), Summary(await manager.ResponseAsync()));
        Assert.Null(await device.ReceiveAsync());

        uint unknown = await manager.RequestAsync(new JsonObject { ["request"] = "other" });
        Assert.Equal((unknown, true, "NotSupported"), Summary(await manager.ResponseAsync()));

        // Keepalives of 20 ms, and a silence of 200 ms after which the endpoint gives the connection up
        await manager.SendAsync(0x80000004, [0, 0, 0, 20, 0, 0, 0, 200]);
        int keepalives = 0;
        while (await manager.ReceiveAsync() is (0x80000003, _))
            keepalives++;
        Assert.InRange(keepalives, 2, 12);
    }

    /// <summary>
    /// The privacy of the zone stays in the configuration: a disabled player tells the Core in place, an enabled one
    /// goes away and comes back with it
    /// </summary>
    [Fact]
    public async Task PrivateZoneReachesTheCoreAsync()
    {
        using FakeCoreConnection manager = await FakeCoreConnection.ConnectAsync(await this.DiscoverAsync(IPAddress.Loopback));
        await this.EnableAsync(manager);
        Assert.False(this._endpoint!.IsPrivate(this._player));
        Assert.True(this._endpoint.SetPrivate(this._player, true));
        Assert.Equal("DeviceRemoved", (string?)(await manager.ResponseAsync()).Fields["status"]);
        JsonObject added = (await manager.ResponseAsync()).Fields;
        Assert.Equal("DeviceAdded", (string?)added["status"]);
        Assert.True((bool?)added["device"]!["config"]!["external_config"]!["is_private"]);
        Assert.True(this._endpoint.IsPrivate(this._player));

        await manager.RequestAsync(new JsonObject { ["request"] = "enable_device", ["subscription_id"] = "again", ["device_id"] = this._player.Id.ToString() });
        Assert.Equal("DeviceChanged", (string?)(await manager.ResponseAsync()).Fields["status"]);
        Assert.Equal("Success", (string?)(await manager.ResponseAsync()).Fields["status"]);
        await manager.RequestAsync(new JsonObject { ["request"] = "set_device_config", ["device_id"] = this._player.Id.ToString(), ["config"] = new JsonObject { ["external_config"] = new JsonObject { ["is_private"] = false } } });
        Assert.Equal("DeviceRemoved", (string?)(await manager.ResponseAsync()).Fields["status"]);
        Assert.Equal("DeviceAdded", (string?)(await manager.ResponseAsync()).Fields["status"]);
        Assert.True((await manager.ResponseAsync()).IsFinal);
        Assert.False(this._endpoint.IsPrivate(this._player));

        Assert.True(this._endpoint.SetPrivate(this._player, true));
        Assert.Equal("DeviceChanged", (string?)(await manager.ResponseAsync()).Fields["status"]);
        Assert.True(this._endpoint.SetPrivate(this._player, true));
        Assert.True(this._endpoint.SetPrivate(this._player, false));
        JsonObject changed = (await manager.ResponseAsync()).Fields;
        Assert.Equal("DeviceChanged", (string?)changed["status"]);
        Assert.False((bool?)changed["device"]!["config"]!["external_config"]!["is_private"]);

        this._endpoint.Remove(this._player);
        Assert.Null(this._endpoint.IsPrivate(this._player));
        Assert.False(this._endpoint.SetPrivate(this._player, true));
    }

    /// <summary>
    /// A Core on this machine is known by any address of the machine, not only by the one the settings give
    /// </summary>
    [Fact]
    public async Task CoreOfThisMachineUsesAnyAddressAsync()
    {
        IPAddress network = NetworkInterface.GetAllNetworkInterfaces()
            .Where(o => o.OperationalStatus == OperationalStatus.Up)
            .SelectMany(o => o.GetIPProperties().UnicastAddresses)
            .Select(o => o.Address)
            .First(o => o.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(o));
        using FakeCoreConnection manager = await FakeCoreConnection.ConnectAsync(await this.DiscoverAsync(network));
        using FakeCoreConnection device = await FakeCoreConnection.ConnectAsync(await this.EnableAsync(manager));
        await LoadEndpointScriptAsync(device);
    }

    /// <summary>
    /// The servers close the connections of anyone but the Core
    /// </summary>
    [Fact]
    public async Task OthersAreRefusedAsync()
    {
        this.StartEndpoint(IPAddress.Parse("192.0.2.1"));
        UdpReceiveResult announce = await this._core.ReceiveAsync().WaitAsync(TimeSpan.FromSeconds(10));
        Dictionary<string, string?> properties = SoodMessage.Decode(SoodMessage.Query, announce.Buffer)!;
        using FakeCoreConnection other = await FakeCoreConnection.ConnectAsync(int.Parse(properties["tcp_port"]!));
        Assert.Null(await other.ReceiveAsync());
    }

    /// <summary>
    /// A script reaches no address but the Core's, and one that exits or runs for too long loses its session alone
    /// </summary>
    [Fact]
    public async Task HostileScriptsLoseTheirSessionAloneAsync()
    {
        using FakeCoreConnection manager = await FakeCoreConnection.ConnectAsync(await this.DiscoverAsync(IPAddress.Loopback));
        int port = await this.EnableAsync(manager);
        using FakeCoreConnection device = await FakeCoreConnection.ConnectAsync(port);
        JsonObject response = await device.LoadAsync("""
            local uv = require("luv")
            local socket = uv.new_udp()
            assert(socket:bind("0.0.0.0", 9003) == nil)
            assert(socket:bind("0.0.0.0", 0) == 0)
            local result, _, name = uv.udp_send(socket, "x", "192.0.2.1", 9)
            assert(result == nil and name == "AccessDenied")
            assert(not pcall(function() for _ = 1, 100 do uv.new_tcp() end end))
            assert(not pcall(stream.new, { sample_type = "pcm", sample_rate = 44100, bits_per_sample = 32, channels = 32 }, 1e8))
            """);
        Assert.Equal("Success", (string?)response["status"]);
        foreach (string script in (string[])["os.exit(1)", "while true do end"])
        {
            using FakeCoreConnection hostile = await FakeCoreConnection.ConnectAsync(port);
            await hostile.RequestAsync(new JsonObject { ["request"] = "load_script", ["script"] = script });
            await hostile.RequestAsync(new JsonObject { ["request"] = "load_script", ["script"] = "" });
            while (await hostile.ReceiveAsync() is (_, byte[] body))
                Assert.Contains("ScriptError", System.Text.Encoding.UTF8.GetString(body));
        }
        Assert.Equal("Success", (string?)(await device.LoadAsync(""))["status"]);
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Sets up the output of the player
    /// </summary>
    /// <param name="device">The session that asks for it</param>
    /// <param name="format">The format, in the words of the endpoint script</param>
    private static async Task SetUpAsync(FakeCoreConnection device, string format)
    {
        await device.CommandAsync("setup " + format);
        Assert.StartsWith("path", await device.AnswerAsync());
        Assert.StartsWith("ready", await device.AnswerAsync());
    }

    /// <summary>
    /// Starts the endpoint with the player
    /// </summary>
    /// <param name="core">The address of the Core</param>
    private void StartEndpoint(IPAddress core)
    {
        this._endpoint = new RaatEndpoint(new RaatEndpointSettings
        {
            Core = core,
            Id = Guid.NewGuid(),
            MachineId = Guid.NewGuid(),
            MachineName = "test",
            Vendor = "Lux",
            Model = "Test",
            Version = "1",
            Log = (_, _) => { },
            Address = IPAddress.Loopback,
            Discovery = (new IPEndPoint(IPAddress.Loopback, 0), (IPEndPoint)this._core.Client.LocalEndPoint!)
        });
        this._endpoint.Add(this._player);
    }

    /// <summary>
    /// Starts the endpoint, hears its announce and queries it as the Core does
    /// </summary>
    /// <param name="core">The address of the Core</param>
    /// <returns>The port of the manager</returns>
    private async Task<int> DiscoverAsync(IPAddress core)
    {
        this.StartEndpoint(core);
        UdpReceiveResult announce = await this._core.ReceiveAsync().WaitAsync(TimeSpan.FromSeconds(10));
        Dictionary<string, string?> announced = SoodMessage.Decode(SoodMessage.Query, announce.Buffer)!;
        byte[] query = SoodMessage.Encode(SoodMessage.Query, new Dictionary<string, string?> { ["service_id"] = announced["service_id"], ["_tid"] = "t" });
        await this._core.SendAsync(query, announce.RemoteEndPoint);
        UdpReceiveResult answer = await this._core.ReceiveAsync().WaitAsync(TimeSpan.FromSeconds(10));
        Dictionary<string, string?> properties = SoodMessage.Decode(SoodMessage.Answer, answer.Buffer)!;
        Assert.Equal("t", properties["_tid"]);
        Assert.Equal(announced["unique_id"], properties["unique_id"]);
        return int.Parse(properties["tcp_port"]!);
    }

    /// <summary>
    /// Lists the devices and enables the player with the subscription <c>enable</c>, request 2
    /// </summary>
    /// <param name="manager">The connection to the manager</param>
    /// <returns>The port of the device</returns>
    private async Task<int> EnableAsync(FakeCoreConnection manager)
    {
        await manager.RequestAsync(new JsonObject { ["request"] = "enumerate_devices", ["subscription_id"] = "list" });
        (uint id, bool isFinal, JsonObject list) = await manager.ResponseAsync();
        Assert.Equal((1u, false), (id, isFinal));
        JsonNode device = Assert.Single(list["devices"]!.AsArray())!;
        Assert.Equal(this._player.Name, (string?)device["name"]);
        await manager.RequestAsync(new JsonObject { ["request"] = "enable_device", ["subscription_id"] = "enable", ["device_id"] = device["device_id"]!.DeepClone() });
        (uint Id, bool IsFinal, JsonObject Fields) changed = await manager.ResponseAsync();
        Assert.Equal((1u, false, "DeviceChanged"), Summary(changed));
        Assert.Equal((2u, false, "Success"), Summary(await manager.ResponseAsync()));
        return (int)changed.Fields["device"]!["discovery_data"]!["tcp_port"]!;
    }

    /// <summary>
    /// The parts of a response every request has
    /// </summary>
    /// <param name="response">The response</param>
    /// <returns>The id of the request, true for the final response, the status</returns>
    private static (uint, bool, string?) Summary((uint Id, bool IsFinal, JsonObject Fields) response) => (response.Id, response.IsFinal, (string?)response.Fields["status"]);

    /// <summary>
    /// Loads the script of the tests with its module
    /// </summary>
    /// <param name="device">The connection to the device</param>
    /// <returns>The task of the load</returns>
    private static async Task LoadEndpointScriptAsync(FakeCoreConnection device)
    {
        string module = "return { split = function(text) local list = {} for word in text:gmatch('%S+') do list[#list + 1] = word end return list end }";
        Assert.Equal("Success", (string?)(await device.LoadAsync(module, "words"))["status"]);
        JsonObject response = await device.LoadAsync(await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Fixtures", "endpoint.lua")));
        Assert.Equal("{\"status\":\"Success\"}", response.ToJsonString());
    }

    /// <summary>
    /// Reads the answer of the clock, past the announces
    /// </summary>
    /// <returns>The datagram</returns>
    private async Task<byte[]> ReceiveClockAsync()
    {
        while (true)
        {
            UdpReceiveResult result = await this._core.ReceiveAsync().WaitAsync(TimeSpan.FromSeconds(10));
            if (result.Buffer.AsSpan().StartsWith("RAATCLKR"u8))
                return result.Buffer;
        }
    }

    #endregion
}
