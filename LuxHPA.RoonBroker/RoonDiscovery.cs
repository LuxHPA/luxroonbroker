// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Text;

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

    /// <summary>
    /// The UDP port of SOOD
    /// </summary>
    private const int SoodPort = 9003;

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
        client.Connect(address, SoodPort);
        await client.SendAsync(query, cancellationToken);
        while (true)
        {
            UdpReceiveResult response = await client.ReceiveAsync(cancellationToken);
            Dictionary<string, string?>? properties = DecodeResponse(response.Buffer);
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
    internal static byte[] EncodeQuery(string transactionId)
    {
        using MemoryStream stream = new MemoryStream();
        stream.Write("SOOD\x02Q"u8);
        WriteProperty(stream, "query_service_id", ServiceId);
        WriteProperty(stream, "_tid", transactionId);
        return stream.ToArray();
    }

    /// <summary>
    /// Decodes a SOOD answer: its properties, each a name of one length byte and a value of a big-endian 16-bit length,
    /// 0xFFFF for null
    /// </summary>
    /// <param name="data">The datagram</param>
    /// <returns>The properties; null when the datagram is not a well-formed answer</returns>
    internal static Dictionary<string, string?>? DecodeResponse(ReadOnlySpan<byte> data)
    {
        if (data.Length < 6 || !data.Slice(0, 6).SequenceEqual("SOOD\x02R"u8))
            return null;
        Dictionary<string, string?> properties = new Dictionary<string, string?>(StringComparer.Ordinal);
        int position = 6;
        while (position < data.Length)
        {
            int nameLength = data[position++];
            if (nameLength > data.Length - position - 2)
                return null;
            string name = Encoding.UTF8.GetString(data.Slice(position, nameLength));
            position += nameLength;
            int length = BinaryPrimitives.ReadUInt16BigEndian(data.Slice(position, 2));
            position += 2;
            string? value = null;
            if (length != ushort.MaxValue)
            {
                if (length > data.Length - position)
                    return null;
                value = Encoding.UTF8.GetString(data.Slice(position, length));
                position += length;
            }
            if (!properties.TryAdd(name, value))
                return null;
        }
        return properties;
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Writes a property of a SOOD query: the name after its length byte, the value after its big-endian 16-bit length
    /// </summary>
    /// <param name="stream">The datagram being written</param>
    /// <param name="name">The name of the property</param>
    /// <param name="value">The value of the property</param>
    private static void WriteProperty(MemoryStream stream, string name, string value)
    {
        byte[] key = Encoding.UTF8.GetBytes(name);
        byte[] data = Encoding.UTF8.GetBytes(value);
        Span<byte> length = stackalloc byte[2];
        stream.WriteByte(checked((byte)key.Length));
        stream.Write(key);
        BinaryPrimitives.WriteUInt16BigEndian(length, checked((ushort)data.Length));
        stream.Write(length);
        stream.Write(data);
    }

    #endregion
}
