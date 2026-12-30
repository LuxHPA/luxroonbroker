// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Protocol;
using System.Diagnostics.Tracing;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace LuxHPA.RoonBroker.Raat;

/// <summary>
/// Makes the endpoint known to the Core through SOOD: it answers the queries of the Core and announces itself while the
/// Core is not connected
/// </summary>
/// <remarks>A Core asks twice when it starts and then stays silent, so an endpoint whose answers got lost is found only
/// through its announces</remarks>
internal sealed class RaatDiscovery : IDisposable
{
    #region Constants

    /// <summary>
    /// The SOOD service id of the RAAT endpoints
    /// </summary>
    private const string ServiceId = "d7634b85-8190-470f-aa51-6cb5538dc1b9";

    #endregion

    #region Static fields

    /// <summary>
    /// The multicast group of SOOD
    /// </summary>
    private static readonly IPAddress s_group = IPAddress.Parse("239.255.90.90");

    /// <summary>
    /// The time from an event that calls for announces to the first one
    /// </summary>
    private static readonly TimeSpan s_firstDelay = TimeSpan.FromSeconds(1);

    /// <summary>
    /// The longest time between two announces; it doubles from the first
    /// </summary>
    private static readonly TimeSpan s_longestDelay = TimeSpan.FromMinutes(15);

    #endregion

    #region Fields

    /// <summary>
    /// The settings of the endpoint
    /// </summary>
    private readonly RaatEndpointSettings _settings;

    /// <summary>
    /// The socket, shared with the other programs of the machine that use SOOD
    /// </summary>
    private readonly Socket _socket;

    /// <summary>
    /// Released when the announces must begin again or end
    /// </summary>
    private readonly SemaphoreSlim _changed = new SemaphoreSlim(0);

    /// <summary>
    /// Stops the announces
    /// </summary>
    private readonly CancellationTokenSource _stop = new CancellationTokenSource();

    /// <summary>
    /// True while the Core is connected
    /// </summary>
    private volatile bool _isConnected;

    #endregion

    #region Constructor

    /// <summary>
    /// Opens the socket
    /// </summary>
    /// <param name="settings">The settings of the endpoint</param>
    /// <exception cref="SocketException">The port is not available</exception>
    internal RaatDiscovery(RaatEndpointSettings settings)
    {
        this._settings = settings;
        this._socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp) { EnableBroadcast = true };
        try
        {
            this._socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            this._socket.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.MulticastTimeToLive, 2);
            this._socket.Bind(settings.Discovery?.Local ?? new IPEndPoint(IPAddress.Any, SoodMessage.Port));
        }
        catch
        {
            this._socket.Dispose();
            throw;
        }
    }

    #endregion

    #region Public methods

    /// <summary>
    /// Stops answering and announcing
    /// </summary>
    public void Dispose()
    {
        NetworkChange.NetworkAddressChanged -= this.OnNetworkChanged;
        this._stop.Cancel();
        this._socket.Dispose();
    }

    #endregion

    #region Internal methods

    /// <summary>
    /// Begins to answer and to announce
    /// </summary>
    /// <param name="port">The TCP port of the manager</param>
    internal void Start(int port)
    {
        Dictionary<string, string?> identity = new Dictionary<string, string?>
        {
            ["service_id"] = ServiceId,
            ["unique_id"] = this._settings.Id.ToString(),
            ["machine_id"] = this._settings.MachineId.ToString(),
            ["machine_name"] = this._settings.MachineName,
            ["os_version"] = Environment.OSVersion.VersionString,
            ["vendor"] = this._settings.Vendor,
            ["model"] = this._settings.Model,
            ["tcp_port"] = port.ToString(),
            ["raat_version"] = RaatEndpoint.RaatVersion,
            ["protocol_version"] = "1",
            ["config_version"] = "1",
            ["is_dev"] = "0"
        };
        this.JoinGroup();
        NetworkChange.NetworkAddressChanged += this.OnNetworkChanged;
        _ = this.AnswerAsync(identity);
        _ = this.AnnounceAsync(identity);
    }

    /// <summary>
    /// Ends the announces when the Core connects and begins them again when it is gone
    /// </summary>
    /// <param name="isConnected">True when the Core is connected</param>
    internal void OnConnected(bool isConnected)
    {
        this._isConnected = isConnected;
        this._changed.Release();
    }

    #endregion

    #region Private methods

    /// <summary>
    /// The networks the group is used on
    /// </summary>
    /// <returns>The IPv4 addresses of the active interfaces, with their masks</returns>
    private static IEnumerable<UnicastIPAddressInformation> Networks() => NetworkInterface.GetAllNetworkInterfaces()
        .Where(o => o.OperationalStatus == OperationalStatus.Up && o.SupportsMulticast && o.NetworkInterfaceType != NetworkInterfaceType.Loopback)
        .SelectMany(o => o.GetIPProperties().UnicastAddresses)
        .Where(o => o.Address.AddressFamily == AddressFamily.InterNetwork);

    /// <summary>
    /// Joins the group on every network
    /// </summary>
    private void JoinGroup()
    {
        if (this._settings.Discovery != null)
            return;
        foreach (UnicastIPAddressInformation network in Networks())
            try
            {
                this._socket.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.AddMembership, new MulticastOption(s_group, network.Address));
            }
            catch (SocketException)
            {
                // Already a member, or the interface is just gone
            }
    }

    /// <summary>
    /// Joins the group on the new networks and announces the endpoint there
    /// </summary>
    /// <param name="sender">Not used</param>
    /// <param name="arguments">Not used</param>
    private void OnNetworkChanged(object? sender, EventArgs arguments)
    {
        try
        {
            this.JoinGroup();
            this._changed.Release();
        }
        catch (ObjectDisposedException)
        {
        }
    }

    /// <summary>
    /// Answers the queries of the Core until the socket closes
    /// </summary>
    /// <param name="identity">The properties of the endpoint</param>
    /// <returns>The task of the loop</returns>
    private async Task AnswerAsync(IReadOnlyDictionary<string, string?> identity)
    {
        byte[] buffer = new byte[SoodMessage.MaxLength];
        while (true)
            try
            {
                SocketReceiveFromResult result = await this._socket.ReceiveFromAsync(buffer, new IPEndPoint(IPAddress.Any, 0));
                IPEndPoint source = (IPEndPoint)result.RemoteEndPoint;
                Dictionary<string, string?>? query = SoodMessage.Decode(SoodMessage.Query, buffer.AsSpan(0, result.ReceivedBytes));
                // The announces of the endpoints are queries too, with their port
                if (query == null || query.ContainsKey("tcp_port") || !ServiceId.Equals(query.GetValueOrDefault("service_id"), StringComparison.OrdinalIgnoreCase))
                    continue;
                // A Core that passes a query on names who asked
                if (IPAddress.TryParse(query.GetValueOrDefault("_replyaddr"), out IPAddress? replyAddress))
                    source.Address = replyAddress;
                if (ushort.TryParse(query.GetValueOrDefault("_replyport"), out ushort replyPort))
                    source.Port = replyPort;
                if (!source.Address.Equals(this._settings.Core))
                    continue;
                Dictionary<string, string?> answer = new Dictionary<string, string?>(identity);
                if (query.TryGetValue("_tid", out string? transactionId))
                    answer["_tid"] = transactionId;
                await this._socket.SendToAsync(SoodMessage.Encode(SoodMessage.Answer, answer), source);
                if (!this._isConnected)
                    this._changed.Release();
            }
            catch (ObjectDisposedException)
            {
                return;
            }
            catch (SocketException) when (!this._stop.IsCancellationRequested)
            {
                // An answer that cannot leave, or the news of one that found no one listening
            }
            catch (SocketException)
            {
                return;
            }
    }

    /// <summary>
    /// Announces the endpoint while the Core is not connected, at intervals that double
    /// </summary>
    /// <param name="identity">The properties of the endpoint</param>
    /// <returns>The task of the loop</returns>
    private async Task AnnounceAsync(IReadOnlyDictionary<string, string?> identity)
    {
        TimeSpan delay = TimeSpan.Zero;
        try
        {
            while (true)
            {
                if (await this._changed.WaitAsync(this._isConnected ? Timeout.InfiniteTimeSpan : delay, this._stop.Token))
                {
                    delay = s_firstDelay;
                    continue;
                }
                this.Announce(SoodMessage.Encode(SoodMessage.Query, new Dictionary<string, string?>(identity) { ["_tid"] = Guid.NewGuid().ToString() }));
                delay = delay == TimeSpan.Zero ? s_firstDelay : delay * 2 < s_longestDelay ? delay * 2 : s_longestDelay;
            }
        }
        catch (Exception exception) when (exception is OperationCanceledException or ObjectDisposedException)
        {
        }
    }

    /// <summary>
    /// Sends an announce to the group and to the broadcast address of every network
    /// </summary>
    /// <param name="announce">The datagram</param>
    private void Announce(byte[] announce)
    {
        if (this._settings.Discovery != null)
        {
            this._socket.SendTo(announce, this._settings.Discovery.Value.Announce);
            return;
        }
        foreach (UnicastIPAddressInformation network in Networks())
            try
            {
                byte[] address = network.Address.GetAddressBytes();
                byte[] mask = network.IPv4Mask.GetAddressBytes();
                IPAddress broadcast = new IPAddress(address.Zip(mask, (a, m) => (byte)(a | ~m)).ToArray());
                this._socket.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.MulticastInterface, address);
                this._socket.SendTo(announce, new IPEndPoint(s_group, SoodMessage.Port));
                this._socket.SendTo(announce, new IPEndPoint(broadcast, SoodMessage.Port));
            }
            catch (SocketException exception)
            {
                this._settings.Log(EventLevel.Verbose, $"No announce on {network.Address}: {exception.Message}");
            }
    }

    #endregion
}
