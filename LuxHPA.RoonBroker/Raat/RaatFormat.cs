// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.RoonBroker.Raat;

/// <summary>
/// A sample format of a RAAT output. PCM is interleaved signed little-endian in packed samples; DSD is interleaved
/// bytes of 8 samples of one channel, the first in the most significant bit.
/// </summary>
/// <param name="IsDsd">True for DSD, whose samples have 1 bit</param>
/// <param name="SampleRate">Samples per second of one channel</param>
/// <param name="BitsPerSample">16, 24 or 32 for PCM, 1 for DSD</param>
/// <param name="Channels">Number of channels</param>
public sealed record RaatFormat(bool IsDsd, int SampleRate, int BitsPerSample, int Channels)
{
    #region Internal methods

    /// <summary>
    /// Reads the fields of a format of the scripts
    /// </summary>
    /// <param name="sampleType">The sample type</param>
    /// <param name="sampleRate">The sample rate</param>
    /// <param name="bitsPerSample">The bits of a sample</param>
    /// <param name="channels">The number of channels</param>
    /// <returns>The format, null when it is not PCM or DSD in one of the layouts of this type</returns>
    internal static RaatFormat? Parse(string sampleType, int sampleRate, int bitsPerSample, int channels)
    {
        bool isDsd = sampleType == "dsd";
        if (!isDsd && sampleType != "pcm" || sampleRate <= 0 || channels is < 1 or > 32
            || (isDsd ? bitsPerSample != 1 : bitsPerSample is not (16 or 24 or 32)))
            return null;
        return new RaatFormat(isDsd, sampleRate, bitsPerSample, channels);
    }

    #endregion

    #region Properties

    /// <summary>
    /// The sample type in the protocol
    /// </summary>
    internal string SampleType => this.IsDsd ? "dsd" : "pcm";

    /// <summary>
    /// The samples of one channel in a frame: 1 for PCM, 8 for DSD
    /// </summary>
    public int FrameSamples => this.IsDsd ? 8 : 1;

    /// <summary>
    /// The bytes of a frame, all channels
    /// </summary>
    public int FrameBytes => this.IsDsd ? this.Channels : this.BitsPerSample / 8 * this.Channels;

    /// <summary>
    /// The byte of silence
    /// </summary>
    public byte Silence => this.IsDsd ? (byte)0x69 : (byte)0;

    #endregion
}
