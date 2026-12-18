// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Api;
using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker.Tests;

/// <summary>
/// The dates of the Core, as the members of an album carry them: one flex integer, year, month and day packed in
/// 16, 8 and 8 bits
/// </summary>
public sealed class NullDateTests
{
    #region Public methods

    /// <summary>
    /// The original release of I NEVER DIE and the debut of (G)I-DLE as captured from the Core, and the release of The
    /// Necrotic Manifesto, known to the Core only by its year, encoded in the same way
    /// </summary>
    /// <param name="body">The contents of the member</param>
    /// <param name="year">The year</param>
    /// <param name="month">The month</param>
    /// <param name="day">The day</param>
    [Theory]
    [InlineData("BF988612", 2022, 3, 18)]
    [InlineData("BEF88000", 2014, 0, 0)]
    [InlineData("BF888A02", 2018, 5, 2)]
    public void DecodesTheCapturedDates(string body, int year, int month, int day)
    {
        Assert.Equal(new NullDate(year, month, day), (NullDate?)ValueCodec.ConvertValue(null, typeof(NullDate?), Convert.FromHexString(body)));
    }

    /// <summary>
    /// A packed 0 is no date, and an absent member stays absent
    /// </summary>
    [Fact]
    public void ZeroAndAbsentAreNoDate()
    {
        Assert.Null(ValueCodec.ConvertValue(null, typeof(NullDate?), Convert.FromHexString("00")));
        Assert.Null(ValueCodec.ConvertValue(null, typeof(NullDate?), null));
    }

    /// <summary>
    /// A body with more than one integer is refused
    /// </summary>
    [Fact]
    public void RefusesTrailingBytes()
    {
        Assert.Throws<InvalidDataException>(() => ValueCodec.ConvertValue(null, typeof(NullDate?), Convert.FromHexString("BF98861200")));
    }

    #endregion
}
