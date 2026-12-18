// SPDX-FileCopyrightText: 2026 Arthur Soares
// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later AND MIT

using System.Buffers;
using System.Buffers.Binary;
using System.Text;

namespace LuxHPA.RoonBroker.Protocol;

/// <summary>
/// Writes big-endian base-128 integers and little-endian floating point values
/// </summary>
internal sealed class WireWriter
{
    #region Fields

    /// <summary>
    /// The bytes written so far
    /// </summary>
    private readonly ArrayBufferWriter<byte> _buffer = new ArrayBufferWriter<byte>();

    #endregion

    #region Internal methods

    /// <summary>
    /// Copies the bytes written so far
    /// </summary>
    /// <returns>The encoded bytes</returns>
    internal byte[] ToArray() => this._buffer.WrittenSpan.ToArray();

    /// <summary>
    /// Writes raw bytes
    /// </summary>
    /// <param name="data">The bytes</param>
    /// <returns>This writer</returns>
    internal WireWriter Bytes(ReadOnlySpan<byte> data)
    {
        this._buffer.Write(data);
        return this;
    }

    /// <summary>
    /// Writes one raw byte
    /// </summary>
    /// <param name="value">The byte</param>
    /// <returns>This writer</returns>
    internal WireWriter Byte(byte value)
    {
        this._buffer.GetSpan(1)[0] = value;
        this._buffer.Advance(1);
        return this;
    }

    /// <summary>
    /// Writes a flex integer: base-128 groups, most significant first, each but the last with its high bit set
    /// </summary>
    /// <param name="value">The value</param>
    /// <returns>This writer</returns>
    internal WireWriter UInt64(ulong value)
    {
        Span<byte> bytes = stackalloc byte[10];
        int index = bytes.Length;
        bytes[--index] = (byte)(value & 0x7f);
        while ((value >>= 7) != 0)
            bytes[--index] = (byte)((value & 0x7f) | 0x80);
        return this.Bytes(bytes.Slice(index));
    }

    /// <summary>
    /// Writes a flex integer
    /// </summary>
    /// <param name="value">The value</param>
    /// <returns>This writer</returns>
    internal WireWriter UInt32(uint value) => this.UInt64(value);

    /// <summary>
    /// Writes a signed integer as the flex integer of its unsigned bit pattern
    /// </summary>
    /// <param name="value">The value</param>
    /// <returns>This writer</returns>
    internal WireWriter Int32(int value) => this.UInt32(unchecked((uint)value));

    /// <summary>
    /// Writes a signed long as the flex integer of its unsigned bit pattern
    /// </summary>
    /// <param name="value">The value</param>
    /// <returns>This writer</returns>
    internal WireWriter Int64(long value) => this.UInt64(unchecked((ulong)value));

    /// <summary>
    /// Writes a boolean as one byte, 1 or 0
    /// </summary>
    /// <param name="value">The value</param>
    /// <returns>This writer</returns>
    internal WireWriter Boolean(bool value) => this.Byte(value ? (byte)1 : (byte)0);

    /// <summary>
    /// Writes a GUID in .NET byte order
    /// </summary>
    /// <param name="value">The value</param>
    /// <returns>This writer</returns>
    internal WireWriter Guid(Guid value) => this.Bytes(value.ToByteArray());

    /// <summary>
    /// Writes a double, little-endian
    /// </summary>
    /// <param name="value">The value</param>
    /// <returns>This writer</returns>
    internal WireWriter Double(double value)
    {
        BinaryPrimitives.WriteDoubleLittleEndian(this._buffer.GetSpan(8), value);
        this._buffer.Advance(8);
        return this;
    }

    /// <summary>
    /// Writes a float, little-endian
    /// </summary>
    /// <param name="value">The value</param>
    /// <returns>This writer</returns>
    internal WireWriter Single(float value)
    {
        BinaryPrimitives.WriteSingleLittleEndian(this._buffer.GetSpan(4), value);
        this._buffer.Advance(4);
        return this;
    }

    /// <summary>
    /// Writes a byte array as its length, -1 for null, then its bytes
    /// </summary>
    /// <param name="value">The array</param>
    /// <returns>This writer</returns>
    internal WireWriter ByteArray(byte[]? value)
    {
        this.Int32(value?.Length ?? -1);
        if (value != null)
            this.Bytes(value);
        return this;
    }

    /// <summary>
    /// Writes a string as its UTF-8 length, -1 for null, then its UTF-8 bytes
    /// </summary>
    /// <param name="value">The string</param>
    /// <returns>This writer</returns>
    internal WireWriter String(string? value)
    {
        if (value == null)
            return this.Int32(-1);
        int length = Encoding.UTF8.GetByteCount(value);
        this.Int32(length);
        Encoding.UTF8.GetBytes(value, this._buffer.GetSpan(length));
        this._buffer.Advance(length);
        return this;
    }

    #endregion
}
