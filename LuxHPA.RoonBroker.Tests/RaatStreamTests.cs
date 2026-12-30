// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Raat;

namespace LuxHPA.RoonBroker.Tests;

/// <summary>
/// The ring of the samples between the Core and the player
/// </summary>
public sealed class RaatStreamTests
{
    #region Public methods

    /// <summary>
    /// Samples already read stay for a resume until new ones need their place, and unread ones are never overwritten
    /// </summary>
    [Fact]
    public async Task PlayedSamplesStayUntilTheirPlaceIsNeededAsync()
    {
        RaatStream stream = new RaatStream(new RaatFormat(false, 44100, 16, 1), 8);
        Assert.Equal(0, stream.Write(0, Samples(0, 8), 8, -1));
        Assert.Equal(1, stream.Write(8, Samples(8, 1), 1, -1));
        Assert.Equal(Samples(0, 6), await ReadAsync(stream, 0, 6));
        Assert.Equal(Samples(2, 4), await ReadAsync(stream, 2, 4));
        Assert.Equal(0, stream.Write(8, Samples(8, 4), 4, -1));
        // 0 to 3 gave way: they are silent, and the read stops where the samples held begin
        Assert.Equal(Samples(0, 0).Concat(new byte[4]), await ReadAsync(stream, 2, 6));
        Assert.Equal(Samples(4, 8).Take(8), await ReadAsync(stream, 4, 4));
        Assert.Equal(Samples(8, 4), await ReadAsync(stream, 8, 8));
    }

    /// <summary>
    /// A read waits for its samples; a gap before them is silent
    /// </summary>
    [Fact]
    public async Task ReadWaitsForTheCoreAsync()
    {
        RaatStream stream = new RaatStream(new RaatFormat(false, 44100, 16, 1), 16);
        stream.Write(0, Samples(0, 2), 2, -1);
        Task<byte[]> read = ReadAsync(stream, 2, 4);
        Assert.False(read.IsCompleted);
        stream.Write(4, Samples(4, 2), 2, -1);
        Assert.Equal([0, 0, 0, 0, .. Samples(4, 2)], await read.WaitAsync(TimeSpan.FromSeconds(10)));
        // Far past the samples held, which no longer matter
        read = ReadAsync(stream, 100, 1);
        stream.Write(100, Samples(3, 1), 1, -1);
        Assert.Equal(Samples(3, 1), await read.WaitAsync(TimeSpan.FromSeconds(10)));
    }

    /// <summary>
    /// The channels missing from the data are silent, in PCM and in DSD, also across the end of the ring
    /// </summary>
    [Fact]
    public async Task MissingChannelsAreSilentAsync()
    {
        RaatStream stream = new RaatStream(new RaatFormat(true, 2822400, 1, 2), 32);
        stream.Write(0, new byte[4], 16, -1);
        await ReadAsync(stream, 0, 4);
        stream.Write(16, [1, 2, 3], 24, 2);
        Assert.Equal([0x69, 1, 0x69, 2, 0x69, 3], await ReadAsync(stream, 16, 6));
        Assert.Throws<ArgumentException>(() => stream.Write(40, [1], 16, 2));
        Assert.Throws<ArgumentException>(() => stream.Write(41, new byte[2], 8, -1));
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Samples of 16 bits that hold their position, from 1
    /// </summary>
    /// <param name="first">The first position</param>
    /// <param name="count">The number of samples</param>
    /// <returns>The bytes</returns>
    private static byte[] Samples(int first, int count) => Enumerable.Range(first + 1, count).SelectMany(o => new byte[] { (byte)o, 0x55 }).ToArray();

    /// <summary>
    /// Reads once
    /// </summary>
    /// <param name="stream">The stream</param>
    /// <param name="sample">The first sample</param>
    /// <param name="frames">The most frames to read</param>
    /// <returns>The bytes read</returns>
    private static async Task<byte[]> ReadAsync(RaatStream stream, long sample, int frames)
    {
        byte[] buffer = new byte[frames * stream.Format.FrameBytes];
        return buffer[..await stream.ReadAsync(sample, buffer, CancellationToken.None)];
    }

    #endregion
}
