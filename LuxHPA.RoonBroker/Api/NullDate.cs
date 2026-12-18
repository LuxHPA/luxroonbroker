// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker.Api;

/// <summary>
/// A date of the Core that may be partial, such as the release of an album known only by its year
/// </summary>
/// <param name="Year">The year</param>
/// <param name="Month">The month, 1 to 12; 0 when unknown</param>
/// <param name="Day">The day of the month; 0 when unknown</param>
public readonly record struct NullDate(int Year, int Month, int Day)
{
    /// <summary>
    /// Decodes a date as the Core sends it: a length-prefixed member holding one flex integer, the year shifted by 16
    /// bits, the month by 8 and the day
    /// </summary>
    /// <param name="body">The contents of the member</param>
    /// <returns>The date; <see langword="null"/> when the packed value is 0, a date without even a year</returns>
    /// <exception cref="InvalidDataException">The contents are not one flex integer</exception>
    internal static NullDate? Decode(byte[] body)
    {
        WireReader reader = new WireReader(body);
        int packed = reader.Int32();
        reader.Finish();
        return packed == 0 ? null : new NullDate(packed >> 16, (packed >> 8) & 0xFF, packed & 0xFF);
    }
}
