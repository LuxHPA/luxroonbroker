// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Protocol;
using System.Net;
using System.Net.Sockets;

namespace LuxHPA.RoonBroker;

/// <summary>
/// A Core's identity advertised through SOOD. The remoting protocol uses TCP port 9332.
/// </summary>
/// <param name="Address">Address queried directly</param>
/// <param name="BrokerId">Core identity, serialized in .NET GUID byte order during the hello</param>
/// <param name="Name">Advertised Core name</param>
/// <param name="Version">Advertised display version</param>
/// <param name="HttpPort">TCP port of the Core's HTTP server, which serves the images</param>
public sealed record RoonCoreInfo(IPAddress Address, Guid BrokerId, string Name, string? Version, int HttpPort);

/// <summary>
/// Discovers a known Core with a unicast SOOD query
/// </summary>
public static class RoonDiscovery
{
    #region Constants

    /// <summary>
    /// The SOOD service id of the Roon Core
    /// </summary>
    private const string ServiceId = "00720724-5143-4a9b-abac-0e50cba674bb";

    #endregion

    #region Public methods

    /// <summary>
    /// Queries one IPv4 address, waiting for the matching answer until cancelled
    /// </summary>
    /// <param name="address">Unicast address of the Core</param>
    /// <param name="cancellationToken">Cancels discovery, including the receive wait</param>
    /// <returns>The matching Core advertisement</returns>
    public static async Task<RoonCoreInfo> QueryAsync(IPAddress address, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(address);
        byte[] octets = address.GetAddressBytes();
        if (address.AddressFamily != AddressFamily.InterNetwork || octets[0] >= 224 || octets[0] == 0
            || address.Equals(IPAddress.Any) || address.Equals(IPAddress.Broadcast))
            throw new ArgumentException("An IPv4 unicast address is required", nameof(address));

        string transactionId = Guid.NewGuid().ToString();
        byte[] query = EncodeQuery(transactionId);
        using UdpClient client = new UdpClient(AddressFamily.InterNetwork);
        client.EnableBroadcast = false;
        client.Connect(address, SoodMessage.Port);
        await client.SendAsync(query, cancellationToken);
        while (true)
        {
            UdpReceiveResult response = await client.ReceiveAsync(cancellationToken);
            Dictionary<string, string?>? properties = SoodMessage.Decode(SoodMessage.Answer, response.Buffer);
            if (properties == null || properties.GetValueOrDefault("service_id") != ServiceId)
                continue;
            string? replyId = properties.GetValueOrDefault("_tid");
            if (replyId != null && !string.Equals(replyId, transactionId, StringComparison.OrdinalIgnoreCase))
                continue;
            if (!Guid.TryParse(properties.GetValueOrDefault("unique_id"), out Guid brokerId)
                || !int.TryParse(properties.GetValueOrDefault("http_port"), out int httpPort) || httpPort < 1 || httpPort > 65535)
                continue;
            return new RoonCoreInfo(address, brokerId, properties.GetValueOrDefault("name") ?? "", properties.GetValueOrDefault("display_version"), httpPort);
        }
    }

    #endregion

    #region Internal methods

    /// <summary>
    /// Encodes a SOOD query for the Core service
    /// </summary>
    /// <param name="transactionId">The transaction id the answer echoes</param>
    /// <returns>The datagram</returns>
    internal static byte[] EncodeQuery(string transactionId) => SoodMessage.Encode(SoodMessage.Query, new Dictionary<string, string?>
    {
        ["query_service_id"] = ServiceId,
        ["_tid"] = transactionId
    });

    #endregion
}
