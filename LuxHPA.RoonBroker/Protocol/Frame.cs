// SPDX-FileCopyrightText: 2026 Arthur Soares
// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later AND MIT

namespace LuxHPA.RoonBroker.Protocol;

/// <summary>
/// A remoting request or response. Command numbers depend on the direction of travel.
/// </summary>
/// <param name="Header">The header byte: response bit 0x80, request id bit 0x40, command in the low six bits</param>
/// <param name="RequestId">The request id, present when the header has either of its two high bits</param>
/// <param name="Body">The body</param>
internal sealed record Frame(byte Header, uint? RequestId, byte[] Body)
{
    #region Internal methods

    /// <summary>
    /// Encodes the frame: the header, the request id when present, the body length and the body
    /// </summary>
    /// <returns>The bytes of the frame</returns>
    /// <exception cref="ArgumentException">The request id does not match the header</exception>
    internal byte[] Encode()
    {
        if (((this.Header & 0xc0) != 0) != this.RequestId.HasValue)
            throw new ArgumentException("Request id does not match the frame header");
        WireWriter writer = new WireWriter().Byte(this.Header);
        if (this.RequestId.HasValue)
            writer.UInt32(this.RequestId.Value);
        return writer.Int32(this.Body.Length).Bytes(this.Body).ToArray();
    }

    /// <summary>
    /// Reads one frame, refusing a body longer than the limit before reading it
    /// </summary>
    /// <param name="stream">The stream</param>
    /// <param name="maxBodyLength">The longest body accepted</param>
    /// <param name="cancellationToken">Cancels the read</param>
    /// <returns>The frame</returns>
    /// <exception cref="InvalidDataException">A header integer is unterminated or the body exceeds the limit</exception>
    internal static async Task<Frame> ReadAsync(Stream stream, int maxBodyLength, CancellationToken cancellationToken)
    {
        // The header byte, then up to two flex integers of at most five bytes each
        byte[] header = new byte[11];
        await stream.ReadExactlyAsync(header.AsMemory(0, 1), cancellationToken);
        int start = 1;
        uint? requestId = null;
        if ((header[0] & 0xc0) != 0)
        {
            int requestIdEnd = await ReadHeaderIntegerAsync(stream, header, start, cancellationToken);
            requestId = new WireReader(header.AsSpan(start, requestIdEnd - start)).UInt32();
            start = requestIdEnd;
        }
        int lengthEnd = await ReadHeaderIntegerAsync(stream, header, start, cancellationToken);
        uint length = new WireReader(header.AsSpan(start, lengthEnd - start)).UInt32();
        if (length > maxBodyLength)
            throw new InvalidDataException("Remoting frame exceeds the receive limit");
        byte[] body = new byte[(int)length];
        await stream.ReadExactlyAsync(body, cancellationToken);
        return new Frame(header[0], requestId, body);
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Reads the bytes of one flex integer of the header, up to the byte without its high bit
    /// </summary>
    /// <param name="stream">The stream</param>
    /// <param name="header">The header buffer</param>
    /// <param name="start">The position of the first byte of the integer in the buffer</param>
    /// <param name="cancellationToken">Cancels the read</param>
    /// <returns>The position after the last byte of the integer</returns>
    /// <exception cref="InvalidDataException">The integer is longer than five bytes</exception>
    private static async Task<int> ReadHeaderIntegerAsync(Stream stream, byte[] header, int start, CancellationToken cancellationToken)
    {
        int end = start;
        do
        {
            if (end - start == 5)
                throw new InvalidDataException("Unterminated frame header integer");
            await stream.ReadExactlyAsync(header.AsMemory(end, 1), cancellationToken);
            end++;
        } while ((header[end - 1] & 0x80) != 0);
        return end;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Whether the frame answers a request
    /// </summary>
    internal bool IsResponse => (this.Header & 0x80) != 0;

    /// <summary>
    /// Whether the frame is the last part of a response
    /// </summary>
    internal bool IsFinal => this.IsResponse && (this.Header & 0x40) != 0;

    /// <summary>
    /// The command number
    /// </summary>
    internal int Command => this.Header & 0x3f;

    #endregion
}
