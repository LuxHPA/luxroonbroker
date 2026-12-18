// SPDX-FileCopyrightText: 2026 Arthur Soares
// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later AND MIT

using System.Buffers.Binary;
using System.Text;

namespace LuxHPA.RoonBroker.Protocol;

/// <summary>
/// Reads bounded remoting values. Signed integers use their unsigned bit pattern on the wire.
/// </summary>
/// <param name="data">The bytes to read</param>
internal ref struct WireReader(ReadOnlySpan<byte> data)
{
    #region Fields

    /// <summary>
    /// The bytes still to read
    /// </summary>
    private ReadOnlySpan<byte> _remaining = data;

    #endregion

    #region Internal methods

    /// <summary>
    /// Reads raw bytes
    /// </summary>
    /// <param name="count">The number of bytes</param>
    /// <returns>The bytes, a slice of the data</returns>
    /// <exception cref="InvalidDataException">Fewer bytes remain</exception>
    internal ReadOnlySpan<byte> Bytes(int count)
    {
        if (count < 0 || count > this._remaining.Length)
            throw new InvalidDataException("Truncated remoting value");
        ReadOnlySpan<byte> value = this._remaining.Slice(0, count);
        this._remaining = this._remaining.Slice(count);
        return value;
    }

    /// <summary>
    /// Reads one raw byte
    /// </summary>
    /// <returns>The byte</returns>
    internal byte Byte() => this.Bytes(1)[0];

    /// <summary>
    /// Reads a flex integer of at most five bytes
    /// </summary>
    /// <returns>The value</returns>
    /// <exception cref="InvalidDataException">The integer overflows 32 bits or is unterminated</exception>
    internal uint UInt32()
    {
        uint value = 0;
        for (int i = 0; i < 5; i++)
        {
            byte next = this.Byte();
            if (value > uint.MaxValue >> 7)
                throw new InvalidDataException("Remoting integer overflow");
            value = (value << 7) | (uint)(next & 0x7f);
            if ((next & 0x80) == 0)
                return value;
        }
        throw new InvalidDataException("Unterminated remoting integer");
    }

    /// <summary>
    /// Reads a flex integer of at most ten bytes
    /// </summary>
    /// <returns>The value</returns>
    /// <exception cref="InvalidDataException">The integer overflows 64 bits or is unterminated</exception>
    internal ulong UInt64()
    {
        ulong value = 0;
        for (int i = 0; i < 10; i++)
        {
            byte next = this.Byte();
            if (value > ulong.MaxValue >> 7)
                throw new InvalidDataException("Remoting long overflow");
            value = (value << 7) | (uint)(next & 0x7f);
            if ((next & 0x80) == 0)
                return value;
        }
        throw new InvalidDataException("Unterminated remoting long");
    }

    /// <summary>
    /// Reads a signed integer from the flex integer of its unsigned bit pattern
    /// </summary>
    /// <returns>The value</returns>
    internal int Int32() => unchecked((int)this.UInt32());

    /// <summary>
    /// Reads a signed long from the flex integer of its unsigned bit pattern
    /// </summary>
    /// <returns>The value</returns>
    internal long Int64() => unchecked((long)this.UInt64());

    /// <summary>
    /// Reads a boolean byte: any nonzero value is true
    /// </summary>
    /// <returns>The value</returns>
    internal bool Boolean() => this.Byte() != 0;

    /// <summary>
    /// Reads a GUID in .NET byte order
    /// </summary>
    /// <returns>The value</returns>
    internal Guid Guid() => new Guid(this.Bytes(16));

    /// <summary>
    /// Reads a little-endian double
    /// </summary>
    /// <returns>The value</returns>
    internal double Double() => BinaryPrimitives.ReadDoubleLittleEndian(this.Bytes(8));

    /// <summary>
    /// Reads a little-endian float
    /// </summary>
    /// <returns>The value</returns>
    internal float Single() => BinaryPrimitives.ReadSingleLittleEndian(this.Bytes(4));

    /// <summary>
    /// Reads a byte array written as its length, -1 for null, then its bytes
    /// </summary>
    /// <returns>A copy of the array, or null</returns>
    internal byte[]? ByteArray()
    {
        int length = this.Int32();
        if (length == -1)
            return null;
        return this.Bytes(length).ToArray();
    }

    /// <summary>
    /// Reads a string written as its UTF-8 length, -1 for null, then its UTF-8 bytes
    /// </summary>
    /// <returns>The string, or null</returns>
    internal string? String()
    {
        int length = this.Int32();
        if (length == -1)
            return null;
        return Encoding.UTF8.GetString(this.Bytes(length));
    }

    /// <summary>
    /// Checks that the value read all its bytes
    /// </summary>
    /// <exception cref="InvalidDataException">Bytes remain</exception>
    internal readonly void Finish()
    {
        if (!this._remaining.IsEmpty)
            throw new InvalidDataException("Unexpected bytes after remoting value");
    }

    #endregion

    #region Properties

    /// <summary>
    /// The number of bytes still to read
    /// </summary>
    internal readonly int Remaining => this._remaining.Length;

    #endregion
}
