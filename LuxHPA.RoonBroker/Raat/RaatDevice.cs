// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace LuxHPA.RoonBroker.Raat;

/// <summary>
/// A player as a device of the endpoint: the server the Core's sessions connect to, and the output, which one session
/// at a time sets up
/// </summary>
internal sealed class RaatDevice
{
    #region Constants

    /// <summary>
    /// The error of a call with a setup that is no longer the current one
    /// </summary>
    private const string InvalidToken = "RAAT__OUTPUT_PLUGIN_STATUS_INVALID_TOKEN";

    #endregion

    #region Fields

    /// <summary>
    /// The settings of the endpoint
    /// </summary>
    private readonly RaatEndpointSettings _settings;

    /// <summary>
    /// Guards the fields below
    /// </summary>
    private readonly object _sync = new object();

    /// <summary>
    /// Serializes the setups and the releases of the player
    /// </summary>
    private readonly SemaphoreSlim _player = new SemaphoreSlim(1);

    /// <summary>
    /// The clock of the output. It runs while the output is set up and goes on from there at the next setup.
    /// </summary>
    private readonly Stopwatch _clock = new Stopwatch();

    /// <summary>
    /// The open sessions
    /// </summary>
    private readonly HashSet<RaatSession> _sessions = new HashSet<RaatSession>();

    /// <summary>
    /// The server of the sessions, null while the Core has not enabled the device
    /// </summary>
    private Socket? _listener;

    /// <summary>
    /// The current setup of the output
    /// </summary>
    private Setup? _setup;

    /// <summary>
    /// The token of the last setup
    /// </summary>
    private long _lastToken;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates a device that is not enabled
    /// </summary>
    /// <param name="player">The player</param>
    /// <param name="settings">The settings of the endpoint</param>
    internal RaatDevice(IRaatPlayer player, RaatEndpointSettings settings)
    {
        this.Player = player;
        this._settings = settings;
        player.OutputLost += this.OnOutputLost;
        player.VolumeChanged += this.OnVolumeChanged;
    }

    #endregion

    #region Internal methods

    /// <summary>
    /// Opens the server of the sessions, unless it is open
    /// </summary>
    /// <exception cref="SocketException">The server cannot listen</exception>
    internal void Enable()
    {
        lock (this._sync)
        {
            if (this._listener != null)
                return;
            this._listener = CoreListener.Open(this._settings.Address, [0]);
            _ = CoreListener.RunAsync(this._listener, this._settings.IsCore, this.AcceptAsync);
        }
    }

    /// <summary>
    /// Closes the server and its sessions
    /// </summary>
    internal void Disable()
    {
        RaatSession[] sessions;
        lock (this._sync)
        {
            this._listener?.Dispose();
            this._listener = null;
            sessions = this._sessions.ToArray();
        }
        foreach (RaatSession session in sessions)
            session.Close();
    }

    /// <summary>
    /// Closes the device for good
    /// </summary>
    internal void Close()
    {
        this.Player.OutputLost -= this.OnOutputLost;
        this.Player.VolumeChanged -= this.OnVolumeChanged;
        this.Disable();
    }

    /// <summary>
    /// The device as the manager describes it to the Core
    /// </summary>
    /// <returns>The device object</returns>
    internal JsonObject Describe()
    {
        JsonObject device = new JsonObject
        {
            ["device_id"] = this.Id,
            ["type"] = "alsa",
            ["name"] = this.Player.Name,
            ["vendor"] = this._settings.Vendor,
            ["config"] = this.Configuration()
        };
        lock (this._sync)
            if (this._listener != null)
            {
                JsonObject discovery = this.DescribeIdentity();
                discovery["tcp_port"] = ((IPEndPoint)this._listener.LocalEndPoint!).Port;
                device["discovery_data"] = discovery;
            }
        return device;
    }

    /// <summary>
    /// The identity of the device
    /// </summary>
    /// <returns>The identity object</returns>
    internal JsonObject DescribeIdentity() => new JsonObject
    {
        ["unique_id"] = this.Id,
        ["raat_version"] = RaatEndpoint.RaatVersion,
        ["protocol_version"] = "3",
        ["vendor"] = this._settings.Vendor,
        ["model"] = this._settings.Model,
        ["version"] = this._settings.Version
    };

    /// <summary>
    /// The configuration the Core stored, or the initial one
    /// </summary>
    /// <returns>A copy of the configuration</returns>
    internal JsonObject Configuration()
    {
        JsonObject configuration = this.Player.Configuration?.DeepClone().AsObject() ?? new JsonObject
        {
            ["external_config"] = new JsonObject(),
            ["output"] = new JsonObject
            {
                ["type"] = "alsa",
                ["device"] = this.Id,
                ["name"] = this.Player.Name,
                ["dsd_mode"] = this.Player.Formats.Any(o => o.IsDsd) ? "native" : "none"
            },
            ["volume"] = new JsonObject { ["type"] = "alsa", ["device"] = this.Id }
        };
        configuration["unique_id"] = this.Id;
        return configuration;
    }

    /// <summary>
    /// Makes the zone private or not in the configuration
    /// </summary>
    /// <param name="isPrivate">True to make it private</param>
    internal void SetPrivate(bool isPrivate)
    {
        JsonObject configuration = this.Configuration();
        if (configuration["external_config"] is not JsonObject external)
            configuration["external_config"] = external = new JsonObject();
        external["is_private"] = isPrivate;
        this.Player.Configuration = configuration;
    }

    /// <summary>
    /// Sets the output up for a session. A setup of another session is lost. The session gets the result as an event.
    /// </summary>
    /// <param name="session">The session</param>
    /// <param name="format">The format, null for one no output takes</param>
    /// <returns>The token of the setup</returns>
    internal long BeginSetup(RaatSession session, RaatFormat? format)
    {
        Setup setup;
        lock (this._sync)
        {
            Setup? previous = this._setup;
            this.ReleaseSetup();
            if (previous != null && previous.Session != session)
                previous.Session.OnOutputLost(previous.Token);
            setup = this._setup = new Setup(session, ++this._lastToken);
        }
        _ = this.RunSetupAsync(setup, format);
        return setup.Token;
    }

    /// <summary>
    /// Releases a setup of the output
    /// </summary>
    /// <param name="token">Its token</param>
    internal void TearDown(long token)
    {
        lock (this._sync)
        {
            this.Require(token);
            this.ReleaseSetup();
        }
    }

    /// <summary>
    /// Forgets a session that is over, with its setup
    /// </summary>
    /// <param name="session">The session</param>
    internal void OnSessionClosed(RaatSession session)
    {
        lock (this._sync)
        {
            this._sessions.Remove(session);
            if (this._setup?.Session == session)
                this.ReleaseSetup();
        }
    }

    /// <summary>
    /// Starts playing
    /// </summary>
    /// <param name="token">The token of the setup</param>
    /// <param name="time">When the first sample must be heard, on the clock of the output</param>
    /// <param name="sample">The first sample; a negative one is an instant before the beginning of the stream, and one
    /// of DSD can be inside a byte</param>
    /// <param name="stream">The stream</param>
    internal void Start(long token, long time, long sample, RaatStream stream)
    {
        lock (this._sync)
        {
            this.Require(token);
            long ahead = time - ToNanoseconds(this._clock.Elapsed);
            // The Core resumes from the sample heard at the stop: before the beginning of the stream if nothing was heard
            // yet, inside a byte if the format is DSD. The player starts from a frame, which has an instant of its own.
            long first = Math.Max(0, sample - sample % stream.Format.FrameSamples);
            ahead += (long)((first - sample) * (1e9 / stream.Format.SampleRate));
            this.Player.Start(stream, first, Stopwatch.GetTimestamp() + (long)(ahead * (Stopwatch.Frequency / 1e9)));
        }
    }

    /// <summary>
    /// Stops playing
    /// </summary>
    /// <param name="token">The token of the setup</param>
    internal void Stop(long token)
    {
        lock (this._sync)
        {
            this.Require(token);
            this.Player.Stop();
        }
    }

    /// <summary>
    /// Reads the clock of the output
    /// </summary>
    /// <param name="token">The token of the setup</param>
    /// <returns>The nanoseconds the output has been set up</returns>
    internal long Time(long token)
    {
        lock (this._sync)
        {
            this.Require(token);
            return ToNanoseconds(this._clock.Elapsed);
        }
    }

    /// <summary>
    /// Reads the delay of the output
    /// </summary>
    /// <param name="token">The token of the setup</param>
    /// <returns>The delay in nanoseconds</returns>
    internal long Delay(long token)
    {
        lock (this._sync)
        {
            this.Require(token);
            return ToNanoseconds(this.Player.OutputDelay);
        }
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Converts a duration to the unit of the protocol
    /// </summary>
    /// <param name="duration">The duration</param>
    /// <returns>The nanoseconds</returns>
    private static long ToNanoseconds(TimeSpan duration) => duration.Ticks * TimeSpan.NanosecondsPerTick;

    /// <summary>
    /// Runs a session until it ends, without holding the listener
    /// </summary>
    /// <param name="socket">The connection of the Core</param>
    /// <returns>A completed task</returns>
    private Task AcceptAsync(Socket socket)
    {
        RaatSession session = new RaatSession(socket, this, this._settings);
        lock (this._sync)
        {
            // Disabled while the connection was arriving
            if (this._listener == null)
            {
                socket.Dispose();
                return Task.CompletedTask;
            }
            this._sessions.Add(session);
        }
        session.Start();
        return Task.CompletedTask;
    }

    /// <summary>
    /// Checks that a setup is the current one and has completed
    /// </summary>
    /// <param name="token">The token of the setup</param>
    /// <exception cref="InvalidOperationException">It is not</exception>
    private void Require(long token)
    {
        if (this._setup?.Token != token || !this._setup.IsReady)
            throw new InvalidOperationException(InvalidToken);
    }

    /// <summary>
    /// Ends the current setup, if any, and releases the player
    /// </summary>
    private void ReleaseSetup()
    {
        if (this._setup == null)
            return;
        _ = this._setup.Cancellation.CancelAsync();
        this._setup = null;
        this._clock.Stop();
        _ = this.TearDownPlayerAsync();
    }

    /// <summary>
    /// Prepares the player and tells the session
    /// </summary>
    /// <param name="setup">The setup</param>
    /// <param name="format">The format, null for one no output takes</param>
    /// <returns>The task of the setup</returns>
    private async Task RunSetupAsync(Setup setup, RaatFormat? format)
    {
        await this._player.WaitAsync();
        try
        {
            setup.Cancellation.Token.ThrowIfCancellationRequested();
            if (format == null || !this.Player.Formats.Contains(format))
                throw new RaatSetupException(RaatSetupFailure.FormatNotSupported, $"The format {format} is not among those of the player");
            await this.Player.SetUpAsync(format, setup.Cancellation.Token);
            lock (this._sync)
            {
                if (this._setup != setup)
                    return;
                setup.IsReady = true;
                this._clock.Start();
            }
            setup.Session.OnSetUp(setup.Token, null, new JsonObject { ["signal_path"] = this.Player.SignalPath.DeepClone() }.ToJsonString());
        }
        catch (OperationCanceledException) when (setup.Cancellation.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            this._settings.Log(EventLevel.Warning, $"{this.Player.Name}: the setup failed: {exception.Message}");
            lock (this._sync)
                if (this._setup == setup)
                    this.ReleaseSetup();
            RaatSetupException failure = exception as RaatSetupException ?? new RaatSetupException(RaatSetupFailure.DeviceInitFailed, exception.Message);
            setup.Session.OnSetUp(setup.Token, failure.Status, null);
        }
        finally
        {
            this._player.Release();
        }
    }

    /// <summary>
    /// Releases the player after the setup in progress
    /// </summary>
    /// <returns>The task of the release</returns>
    private async Task TearDownPlayerAsync()
    {
        await this._player.WaitAsync();
        try
        {
            await this.Player.TearDownAsync();
        }
        catch (Exception exception)
        {
            this._settings.Log(EventLevel.Warning, $"{this.Player.Name}: the release failed: {exception.Message}");
        }
        finally
        {
            this._player.Release();
        }
    }

    /// <summary>
    /// Ends the setup of an output that is gone
    /// </summary>
    private void OnOutputLost()
    {
        lock (this._sync)
        {
            if (this._setup == null)
                return;
            this._setup.Session.OnOutputLost(this._setup.Token);
            this.ReleaseSetup();
        }
    }

    /// <summary>
    /// Passes a change of the volume to the sessions
    /// </summary>
    private void OnVolumeChanged()
    {
        lock (this._sync)
            foreach (RaatSession session in this._sessions)
                session.OnVolumeChanged();
    }

    #endregion

    #region Properties

    /// <summary>
    /// The player
    /// </summary>
    internal IRaatPlayer Player { get; }

    /// <summary>
    /// True while the Core keeps the device enabled
    /// </summary>
    internal bool IsEnabled
    {
        get
        {
            lock (this._sync)
                return this._listener != null;
        }
    }

    /// <summary>
    /// True when the configuration makes the zone private
    /// </summary>
    internal bool IsPrivate => (this.Player.Configuration?["external_config"] as JsonObject)?["is_private"]?.GetValueKind() == JsonValueKind.True;

    /// <summary>
    /// The identity of the device
    /// </summary>
    internal string Id => this.Player.Id.ToString();

    #endregion

    #region Nested types

    /// <summary>
    /// A setup of the output
    /// </summary>
    /// <param name="Session">The session that asked for it</param>
    /// <param name="Token">Its token</param>
    private sealed record Setup(RaatSession Session, long Token)
    {
        #region Properties

        /// <summary>
        /// Cancelled when the setup ends
        /// </summary>
        internal CancellationTokenSource Cancellation { get; } = new CancellationTokenSource();

        /// <summary>
        /// True once the player is ready
        /// </summary>
        internal bool IsReady { get; set; }

        #endregion
    }

    #endregion
}
