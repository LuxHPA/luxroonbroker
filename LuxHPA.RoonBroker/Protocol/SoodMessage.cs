// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Buffers.Binary;
using System.Text;

namespace LuxHPA.RoonBroker.Protocol;

/// <summary>
/// The datagrams of SOOD, the discovery protocol of Roon: a kind and properties, each a name of one length byte and a
/// value of a big-endian 16-bit length, 0xFFFF for null
/// </summary>
internal static class SoodMessage
{
    #region Constants

    /// <summary>
    /// The UDP port of SOOD
    /// </summary>
    internal const int Port = 9003;

    /// <summary>
    /// The longest datagram read
    /// </summary>
    internal const int MaxLength = 4096;

    /// <summary>
    /// The kind of a query
    /// </summary>
    internal const char Query = 'Q';

    /// <summary>
    /// The kind of an answer
    /// </summary>
    internal const char Answer = 'R';

    /// <summary>
    /// The bytes before the properties: the mark, the version and the kind
    /// </summary>
    private const int HeaderLength = 6;

    #endregion

    #region Internal methods

    /// <summary>
    /// Encodes a datagram
    /// </summary>
    /// <param name="kind">The kind</param>
    /// <param name="properties">The properties</param>
    /// <returns>The datagram</returns>
    internal static byte[] Encode(char kind, IEnumerable<KeyValuePair<string, string?>> properties)
    {
        using MemoryStream stream = new MemoryStream();
        stream.Write("SOOD\x02"u8);
        stream.WriteByte((byte)kind);
        Span<byte> length = stackalloc byte[2];
        foreach ((string name, string? value) in properties)
        {
            byte[] key = Encoding.UTF8.GetBytes(name);
            byte[] data = Encoding.UTF8.GetBytes(value ?? "");
            stream.WriteByte(checked((byte)key.Length));
            stream.Write(key);
            BinaryPrimitives.WriteUInt16BigEndian(length, value == null ? ushort.MaxValue : checked((ushort)data.Length));
            stream.Write(length);
            stream.Write(data);
        }
        return stream.ToArray();
    }

    /// <summary>
    /// Decodes a datagram
    /// </summary>
    /// <param name="kind">The kind expected</param>
    /// <param name="data">The datagram</param>
    /// <returns>The properties; null when the datagram is not a well-formed one of that kind</returns>
    internal static Dictionary<string, string?>? Decode(char kind, ReadOnlySpan<byte> data)
    {
        if (data.Length < HeaderLength || !data.StartsWith("SOOD\x02"u8) || data[HeaderLength - 1] != kind)
            return null;
        Dictionary<string, string?> properties = new Dictionary<string, string?>(StringComparer.Ordinal);
        int position = HeaderLength;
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
}
