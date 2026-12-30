// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Diagnostics.Tracing;
using System.Net;
using System.Net.Sockets;
using System.Text.Json.Nodes;

namespace LuxHPA.RoonBroker.Raat;

/// <summary>
/// The server the Core finds through the discovery: it lists the devices, follows their changes and enables them
/// </summary>
internal sealed class RaatManager : IDisposable
{
    #region Constants

    /// <summary>
    /// The first TCP port tried
    /// </summary>
    private const int FirstPort = 9200;

    /// <summary>
    /// The number of ports tried
    /// </summary>
    private const int PortCount = 51;

    #endregion

    #region Fields

    /// <summary>
    /// The settings of the endpoint
    /// </summary>
    private readonly RaatEndpointSettings _settings;

    /// <summary>
    /// Called with true when the first connection of the Core opens and with false when the last one closes
    /// </summary>
    private readonly Action<bool> _connected;

    /// <summary>
    /// The server
    /// </summary>
    private readonly Socket _listener;

    /// <summary>
    /// Guards the fields below
    /// </summary>
    private readonly object _sync = new object();

    /// <summary>
    /// The devices, by id
    /// </summary>
    private readonly Dictionary<string, RaatDevice> _devices = new Dictionary<string, RaatDevice>(StringComparer.Ordinal);

    /// <summary>
    /// The open connections
    /// </summary>
    private readonly HashSet<LinkConnection> _links = new HashSet<LinkConnection>();

    /// <summary>
    /// The Core's subscriptions to the list of the devices, by id
    /// </summary>
    private readonly Dictionary<string, Subscription> _lists = new Dictionary<string, Subscription>(StringComparer.Ordinal);

    /// <summary>
    /// The Core's requests that keep a device enabled, by id. They outlive the connection that made them.
    /// </summary>
    private readonly Dictionary<string, Subscription> _enables = new Dictionary<string, Subscription>(StringComparer.Ordinal);

    #endregion

    #region Constructor

    /// <summary>
    /// Opens the server
    /// </summary>
    /// <param name="settings">The settings of the endpoint</param>
    /// <param name="connected">Called with true when the first connection of the Core opens and with false when the last
    /// one closes</param>
    /// <exception cref="SocketException">No port is free</exception>
    internal RaatManager(RaatEndpointSettings settings, Action<bool> connected)
    {
        this._settings = settings;
        this._connected = connected;
        this._listener = CoreListener.Open(settings.Address, Enumerable.Range(FirstPort, PortCount));
        this.Port = ((IPEndPoint)this._listener.LocalEndPoint!).Port;
        _ = CoreListener.RunAsync(this._listener, settings.IsCore, this.AcceptAsync);
    }

    #endregion

    #region Public methods

    /// <summary>
    /// Closes the server, its connections and the devices
    /// </summary>
    public void Dispose()
    {
        this._listener.Dispose();
        lock (this._sync)
        {
            foreach (LinkConnection link in this._links)
                link.Close();
            foreach (RaatDevice device in this._devices.Values)
                device.Close();
            this._devices.Clear();
        }
    }

    #endregion

    #region Internal methods

    /// <summary>
    /// Shows a player to the Core
    /// </summary>
    /// <param name="player">The player</param>
    /// <exception cref="ArgumentException">A player with this id is already there</exception>
    internal void Add(IRaatPlayer player)
    {
        lock (this._sync)
        {
            RaatDevice device = new RaatDevice(player, this._settings);
            this._devices.Add(device.Id, device);
            this.Notify("DeviceAdded", device);
        }
    }

    /// <summary>
    /// Takes a player away from the Core, with its sessions
    /// </summary>
    /// <param name="player">The player</param>
    internal void Remove(IRaatPlayer player)
    {
        lock (this._sync)
        {
            if (!this._devices.Remove(player.Id.ToString(), out RaatDevice? device))
                return;
            device.Close();
            foreach (string id in this._enables.Where(o => o.Value.Device == device).Select(o => o.Key).ToArray())
                this._enables.Remove(id);
            this.Notify("DeviceRemoved", device);
        }
    }

    /// <summary>
    /// Reads whether the zone of a player is private
    /// </summary>
    /// <param name="player">The player</param>
    /// <returns>Null when the player is not there</returns>
    internal bool? IsPrivate(IRaatPlayer player)
    {
        lock (this._sync)
            return this._devices.GetValueOrDefault(player.Id.ToString())?.IsPrivate;
    }

    /// <summary>
    /// Makes the zone of a player private or not
    /// </summary>
    /// <param name="player">The player</param>
    /// <param name="isPrivate">True to make it private</param>
    /// <returns>False when the player is not there</returns>
    internal bool SetPrivate(IRaatPlayer player, bool isPrivate)
    {
        lock (this._sync)
        {
            if (!this._devices.TryGetValue(player.Id.ToString(), out RaatDevice? device))
                return false;
            if (device.IsPrivate != isPrivate)
                this.Configure(device, () => device.SetPrivate(isPrivate));
            return true;
        }
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Serves a connection until it closes, without holding the listener
    /// </summary>
    /// <param name="socket">The connection of the Core</param>
    /// <returns>A completed task</returns>
    private Task AcceptAsync(Socket socket)
    {
        LinkConnection? link = null;
        link = new LinkConnection(socket, (id, request) => this.OnRequest(link!, id, request), (_, _) => { });
        _ = this.RunLinkAsync(link);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Serves a connection until it closes
    /// </summary>
    /// <param name="link">The connection</param>
    /// <returns>The task of the connection</returns>
    private async Task RunLinkAsync(LinkConnection link)
    {
        lock (this._sync)
        {
            this._links.Add(link);
            if (this._links.Count == 1)
                this._connected(true);
        }
        await link.RunAsync();
        lock (this._sync)
        {
            this._links.Remove(link);
            foreach (string id in this._lists.Where(o => o.Value.Link == link).Select(o => o.Key).ToArray())
                this._lists.Remove(id);
            if (this._links.Count == 0)
                this._connected(false);
        }
    }

    /// <summary>
    /// Tells the Core about a change of a device
    /// </summary>
    /// <param name="status">What changed</param>
    /// <param name="device">The device</param>
    private void Notify(string status, RaatDevice device)
    {
        foreach (Subscription list in this._lists.Values)
            list.Link.Respond(list.Request, false, status, new JsonObject { ["device"] = device.Describe() });
    }

    /// <summary>
    /// Serves a request of the Core
    /// </summary>
    /// <param name="link">The connection</param>
    /// <param name="id">The id of the request</param>
    /// <param name="request">The fields</param>
    private void OnRequest(LinkConnection link, uint id, JsonObject request)
    {
        string? subscription = request.Text("subscription_id");
        string? deviceId = request.Text("device_id");
        lock (this._sync)
        {
            RaatDevice? device = deviceId == null ? null : this._devices.GetValueOrDefault(deviceId);
            switch (request.Text("request"))
            {
                case "enumerate_devices" when subscription != null:
                    this._lists[subscription] = new Subscription(link, id, null);
                    link.Respond(id, false, "Success", new JsonObject { ["devices"] = new JsonArray(this._devices.Values.Select(o => (JsonNode)o.Describe()).ToArray()) });
                    break;
                case "cancel_enumerate_devices" when subscription != null:
                    this.Cancel(this._lists, link, id, subscription);
                    break;
                case "enable_device" when subscription != null && device != null:
                    this.Enable(link, id, subscription, device);
                    break;
                case "disable_device" when subscription != null:
                    this.Cancel(this._enables, link, id, subscription);
                    break;
                case "retry_device" when device != null:
                    link.Respond(id, true, this.TryEnable(device) ? "Success" : "DeviceEnableFailed");
                    break;
                case "refresh":
                    link.Respond(id, true, "Success");
                    break;
                case "get_device_config" when device != null:
                    link.Respond(id, true, "Success", new JsonObject
                    {
                        ["config"] = device.Configuration(),
                        ["device_info"] = device.Describe(),
                        ["config_info"] = new JsonObject { ["supported_formats"] = new JsonArray(device.Player.Formats.Select(o => (JsonNode)Describe(o)).ToArray()) }
                    });
                    break;
                case "set_device_config" when device != null && request.ContainsKey("config"):
                    this.Configure(device, () => device.Player.Configuration = request["config"]?.DeepClone() as JsonObject);
                    link.Respond(id, true, "Success");
                    break;
                case "enable_device" or "retry_device" or "get_device_config" or "set_device_config" when deviceId != null && device == null:
                    link.Respond(id, true, "NotFound");
                    break;
                case null or "enumerate_devices" or "cancel_enumerate_devices" or "enable_device" or "disable_device" or "retry_device" or "get_device_config" or "set_device_config":
                    link.Respond(id, true, "InvalidRequest");
                    break;
                default:
                    link.Respond(id, true, "NotSupported");
                    break;
            }
        }
    }

    /// <summary>
    /// Changes the configuration of a device and tells the Core
    /// </summary>
    /// <param name="device">The device</param>
    /// <param name="change">The change</param>
    private void Configure(RaatDevice device, Action change)
    {
        bool wasPrivate = device.IsPrivate;
        change();
        if (device.IsEnabled && device.IsPrivate != wasPrivate)
        {
            // The Core reads the privacy only when it creates the zone
            this.Remove(device.Player);
            this.Add(device.Player);
        }
        else
        {
            this.Notify("DeviceChanged", device);
        }
    }

    /// <summary>
    /// Enables a device until the subscription ends
    /// </summary>
    /// <param name="link">The connection</param>
    /// <param name="id">The id of the request</param>
    /// <param name="subscription">The id of the subscription</param>
    /// <param name="device">The device</param>
    private void Enable(LinkConnection link, uint id, string subscription, RaatDevice device)
    {
        this._enables[subscription] = new Subscription(link, id, device);
        // The Core connects when the list tells it the port, so the change comes first
        link.Respond(id, false, this.TryEnable(device) ? "Success" : "DeviceInitFailed");
    }

    /// <summary>
    /// Opens the server of a device and tells the Core its port
    /// </summary>
    /// <param name="device">The device</param>
    /// <returns>True when the server listens</returns>
    private bool TryEnable(RaatDevice device)
    {
        try
        {
            device.Enable();
            this.Notify("DeviceChanged", device);
            return true;
        }
        catch (SocketException exception)
        {
            this._settings.Log(EventLevel.Error, $"{device.Player.Name}: the device server did not open: {exception.Message}");
            return false;
        }
    }

    /// <summary>
    /// Ends a subscription, and the device it kept enabled when no other one does
    /// </summary>
    /// <param name="subscriptions">The subscriptions of its kind</param>
    /// <param name="link">The connection</param>
    /// <param name="id">The id of the request</param>
    /// <param name="subscription">The id of the subscription</param>
    private void Cancel(Dictionary<string, Subscription> subscriptions, LinkConnection link, uint id, string subscription)
    {
        if (!subscriptions.Remove(subscription, out Subscription? ended))
        {
            link.Respond(id, true, "NotFound");
            return;
        }
        ended.Link.Respond(ended.Request, true, "Canceled");
        if (ended.Device != null && subscriptions.Values.All(o => o.Device != ended.Device))
        {
            ended.Device.Disable();
            this.Notify("DeviceChanged", ended.Device);
        }
        link.Respond(id, true, "Success");
    }

    /// <summary>
    /// A format as the configuration of a device lists it
    /// </summary>
    /// <param name="format">The format</param>
    /// <returns>The format object</returns>
    private static JsonObject Describe(RaatFormat format) => new JsonObject
    {
        ["sample_type"] = format.SampleType,
        ["sample_rate"] = format.SampleRate,
        ["bits_per_sample"] = format.BitsPerSample,
        ["channels"] = format.Channels
    };

    #endregion

    #region Properties

    /// <summary>
    /// The TCP port
    /// </summary>
    internal int Port { get; }

    #endregion

    #region Nested types

    /// <summary>
    /// A request of the Core that stays open
    /// </summary>
    /// <param name="Link">The connection that made it</param>
    /// <param name="Request">The id of the request</param>
    /// <param name="Device">The device it keeps enabled, null for the list of the devices</param>
    private sealed record Subscription(LinkConnection Link, uint Request, RaatDevice? Device);

    #endregion
}
