// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Collections.Concurrent;
using System.Diagnostics.Tracing;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text.Json.Nodes;

namespace LuxHPA.RoonBroker.Raat;

/// <summary>
/// A session of the Core with a device: it loads its scripts into a Lua state of its own, which then speak with it over
/// this connection and over the sockets they open
/// </summary>
/// <remarks>The scripts run on a thread of the session, one event at a time. Whatever they do ends with the
/// session.</remarks>
internal sealed class RaatSession
{
    #region Constants

    /// <summary>
    /// The most memory of the streams of a session, which hold 20 seconds each: two of 768 kHz at 32 bits, or one of
    /// DSD1024. The scripts give a stream back before they open the next one.
    /// </summary>
    private const long MaxStreamBytes = 256 * 1024 * 1024;

    #endregion

    #region Fields

    /// <summary>
    /// The device
    /// </summary>
    private readonly RaatDevice _device;

    /// <summary>
    /// The settings of the endpoint
    /// </summary>
    private readonly RaatEndpointSettings _settings;

    /// <summary>
    /// The connection to the Core
    /// </summary>
    private readonly LinkConnection _link;

    /// <summary>
    /// The events waiting for the thread
    /// </summary>
    private readonly BlockingCollection<Action<LuaState>> _events = new BlockingCollection<Action<LuaState>>();

    /// <summary>
    /// The sockets and the timers of the scripts
    /// </summary>
    private readonly ScriptHandles _handles;

    /// <summary>
    /// The streams of the scripts
    /// </summary>
    private readonly Dictionary<long, RaatStream> _streams = new Dictionary<long, RaatStream>();

    /// <summary>
    /// The id of the last stream
    /// </summary>
    private long _lastStream;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates a session over an accepted connection
    /// </summary>
    /// <param name="socket">The connection, owned by the session</param>
    /// <param name="device">The device</param>
    /// <param name="settings">The settings of the endpoint</param>
    internal RaatSession(Socket socket, RaatDevice device, RaatEndpointSettings settings)
    {
        this._device = device;
        this._settings = settings;
        this._link = new LinkConnection(socket, (id, request) => this.Post(o => this.OnRequest(o, id, request)), (type, body) => this.Post(o => this.Dispatch(o, "message", (long)type, body)));
        this._handles = new ScriptHandles(settings.Address, settings.IsCore, this.DispatchAsync);
    }

    #endregion

    #region Internal methods

    /// <summary>
    /// Runs the session until either side closes it
    /// </summary>
    internal void Start()
    {
        Thread thread = new Thread(this.Run, LuaState.StackSize) { IsBackground = true, Name = "RAAT session" };
        thread.Start();
        _ = this.RunLinkAsync();
    }

    /// <summary>
    /// Closes the session, from any thread
    /// </summary>
    internal void Close()
    {
        this._events.CompleteAdding();
        this._link.Close();
    }

    /// <summary>
    /// Tells the scripts how a setup ended
    /// </summary>
    /// <param name="token">The token of the setup</param>
    /// <param name="failure">The reason of the failure, null for a success</param>
    /// <param name="message">The message of the output that precedes a success, null for a failure</param>
    internal void OnSetUp(long token, string? failure, string? message) => this.Post(o => this.Dispatch(o, "setup", token, failure, message));

    /// <summary>
    /// Tells the scripts that their setup is gone
    /// </summary>
    /// <param name="token">The token of the setup</param>
    internal void OnOutputLost(long token) => this.Post(o => this.Dispatch(o, "lost", token));

    /// <summary>
    /// Tells the scripts that the volume changed
    /// </summary>
    internal void OnVolumeChanged() => this.Post(o =>
    {
        if (this._device.Player.Volume != null)
            this.Dispatch(o, "volume");
    });

    #endregion

    #region Private methods

    /// <summary>
    /// Serves the connection until it closes, and the session with it
    /// </summary>
    /// <returns>The task of the connection</returns>
    private async Task RunLinkAsync()
    {
        await this._link.RunAsync();
        this.Close();
    }

    /// <summary>
    /// The thread of the session
    /// </summary>
    private void Run()
    {
        try
        {
            using LuaState lua = new LuaState(this.OnCall);
            foreach (Action<LuaState> action in this._events.GetConsumingEnumerable())
            {
                action(lua);
                if (this._events.IsAddingCompleted)
                    break;
            }
            lua.Call("shutdown");
        }
        catch (Exception exception)
        {
            this._settings.Log(EventLevel.Error, $"{this._device.Player.Name}: the session failed: {exception.Message}");
        }
        this.Close();
        this._handles.Dispose();
        this._device.OnSessionClosed(this);
    }

    /// <summary>
    /// Queues work for the thread; nothing happens once the session is closed
    /// </summary>
    /// <param name="action">The work</param>
    private void Post(Action<LuaState> action)
    {
        try
        {
            this._events.Add(action);
        }
        catch (InvalidOperationException)
        {
        }
    }

    /// <summary>
    /// Delivers an event to the scripts. An error in them closes the session.
    /// </summary>
    /// <param name="lua">The state</param>
    /// <param name="arguments">The name of the event and its values</param>
    private void Dispatch(LuaState lua, params object?[] arguments)
    {
        try
        {
            lua.Call(arguments);
        }
        catch (LuaException exception)
        {
            this._settings.Log(EventLevel.Error, $"{this._device.Player.Name}: a script failed: {exception.Message}");
            this.Close();
        }
    }

    /// <summary>
    /// Delivers an event to the scripts from another thread
    /// </summary>
    /// <param name="arguments">The name of the event and its values</param>
    /// <returns>Completes with true when the scripts have handled it; with false when the session is over</returns>
    private Task<bool> DispatchAsync(object?[] arguments)
    {
        TaskCompletionSource<bool> handled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        this.Post(o =>
        {
            this.Dispatch(o, arguments);
            handled.TrySetResult(!this._events.IsAddingCompleted);
        });
        if (this._events.IsAddingCompleted)
            handled.TrySetResult(false);
        return handled.Task;
    }

    /// <summary>
    /// Serves a request of the Core
    /// </summary>
    /// <param name="lua">The state</param>
    /// <param name="id">The id of the request</param>
    /// <param name="request">The fields</param>
    private void OnRequest(LuaState lua, uint id, JsonObject request)
    {
        switch (request.Text("request"))
        {
            case null:
                this._link.Respond(id, true, "InvalidRequest");
                break;
            case "get_info":
                this._link.Respond(id, true, "Success", new JsonObject { ["info"] = this._device.DescribeIdentity() });
                break;
            case "load_script" when request.Text("script") is string script:
                try
                {
                    lua.Call("script", script, request.Text("name") ?? "script", request.Text("module"));
                    this._link.Respond(id, true, "Success");
                }
                catch (LuaException exception)
                {
                    this._settings.Log(EventLevel.Error, $"{this._device.Player.Name}: a script did not load: {exception.Message}");
                    this._link.Respond(id, true, "ScriptError", new JsonObject { ["message"] = exception.Message });
                    if (exception.IsExhausted)
                        this.Close();
                }
                break;
            case "load_script":
                this._link.Respond(id, true, "NotFound");
                break;
            default:
                this._link.Respond(id, true, "NotImplemented");
                break;
        }
    }

    /// <summary>
    /// Serves a call of the scripts
    /// </summary>
    /// <param name="arguments">The arguments, the name of the function first</param>
    /// <returns>The results</returns>
    private object?[] OnCall(LuaArguments arguments)
    {
        string function = arguments.String(0);
        switch (function)
        {
            case "defer":
                this.Post(o => this.Dispatch(o, "deferred"));
                return [];
            case "exit":
                this.Close();
                throw new InvalidOperationException("The script closed the session");
            case "log":
                this._settings.Log(Level(arguments.String(1)), $"{this._device.Player.Name}: {arguments.String(2)}");
                return [];
            case "identity":
                return this.Identity();
            case "send_message":
                this._link.SendMessage(arguments.Integer(1), arguments.Bytes(2));
                return [];
            case "format_count":
                return [this._device.Player.Formats.Count];
            case "format":
                RaatFormat format = this._device.Player.Formats[arguments.Int32(1) - 1];
                return [format.SampleType, format.SampleRate, format.BitsPerSample, format.Channels];
            case "output_setup":
                // MQA is PCM that the DAC recognizes by itself
                bool isKnown = arguments.OptionalString(2) is null or "none" or "mqa" or "mqa_core";
                return [this._device.BeginSetup(this, isKnown ? ParseFormat(arguments, 1, 3) : null)];
            case "output_teardown":
                this._device.TearDown(arguments.Integer(1));
                return [];
            case "output_start":
                this._device.Start(arguments.Integer(1), arguments.Integer(2), arguments.Integer(3), this.Stream(arguments.Integer(4)));
                return [];
            case "output_stop":
                this._device.Stop(arguments.Integer(1));
                return [];
            case "output_time":
                return [this._device.Time(arguments.Integer(1))];
            case "output_delay":
                return [this._device.Delay(arguments.Integer(1))];
            case "volume":
                RaatVolume? volume = this._device.Player.Volume;
                return [volume?.Value, volume?.IsMuted];
            case "set_volume":
                this._device.Player.SetVolume(Math.Clamp(arguments.Int32(1), 0, 100));
                return [];
            case "set_mute":
                this._device.Player.SetMute(arguments.Boolean(1));
                return [];
            case "stream_new":
                return [this.OpenStream(ParseFormat(arguments, 1, 2), arguments.Integer(5))];
            case "stream_free":
                this._streams.Remove(arguments.Integer(1));
                return [];
            case "stream_write":
                long lost = this.Stream(arguments.Integer(1)).Write(arguments.Integer(2), arguments.Bytes(3), arguments.Integer(4), arguments.Int32(5));
                if (lost > 0)
                    this._settings.Log(EventLevel.Warning, $"{this._device.Player.Name}: the stream is full, {lost} samples lost");
                return [];
            case "stream_clear":
                this.Stream(arguments.Integer(1)).Clear();
                return [];
            case "stream_dropped":
                return [this.Stream(arguments.Integer(1)).Dropped];
            default:
                return this._handles.Call(function, arguments) ?? throw new InvalidOperationException($"Unknown function {function}");
        }
    }

    /// <summary>
    /// The level of a log function of the scripts
    /// </summary>
    /// <param name="name">The name of the function</param>
    /// <returns>The level</returns>
    private static EventLevel Level(string name) => name switch
    {
        "critical" => EventLevel.Critical,
        "error" => EventLevel.Error,
        "warning" => EventLevel.Warning,
        "info" => EventLevel.Informational,
        _ => EventLevel.Verbose
    };

    /// <summary>
    /// Reads a format from the arguments of a call
    /// </summary>
    /// <param name="arguments">The arguments</param>
    /// <param name="type">The position of the sample type</param>
    /// <param name="rate">The position of the sample rate, before the bits and the channels</param>
    /// <returns>The format, null when no output takes it</returns>
    private static RaatFormat? ParseFormat(LuaArguments arguments, int type, int rate) =>
        RaatFormat.Parse(arguments.String(type), arguments.Int32(rate), arguments.Int32(rate + 1), arguments.Int32(rate + 2));

    /// <summary>
    /// Who and where the scripts run: the identity of the device and the system
    /// </summary>
    /// <returns>The identity, the name of the system for the protocol, then the fields of <c>uname</c></returns>
    private object?[] Identity()
    {
        string system = OperatingSystem.IsWindows() ? "windows" : OperatingSystem.IsMacOS() ? "macos" : OperatingSystem.IsFreeBSD() ? "freebsd" : "linux";
        return [this._device.Id, system, Environment.OSVersion.Platform.ToString(), this._settings.MachineName, Environment.OSVersion.Version.ToString(), RuntimeInformation.OSDescription, RuntimeInformation.OSArchitecture.ToString()];
    }

    /// <summary>
    /// Creates a stream
    /// </summary>
    /// <param name="format">The format, null for one no output takes</param>
    /// <param name="capacity">The number of samples it holds</param>
    /// <returns>Its id</returns>
    private long OpenStream(RaatFormat? format, long capacity)
    {
        if (format == null)
            throw new ArgumentException("The format of the stream is not supported");
        long size = checked(capacity * format.FrameBytes / format.FrameSamples);
        if (size + this._streams.Values.Sum(o => o.Size) > MaxStreamBytes)
            throw new InvalidOperationException("The streams of the session are too large");
        this._streams[++this._lastStream] = new RaatStream(format, capacity);
        return this._lastStream;
    }

    /// <summary>
    /// Finds a stream
    /// </summary>
    /// <param name="id">Its id</param>
    /// <returns>The stream</returns>
    private RaatStream Stream(long id) => this._streams.GetValueOrDefault(id) ?? throw new ArgumentException("The stream is not valid");

    #endregion
}
