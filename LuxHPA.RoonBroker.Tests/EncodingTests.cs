// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Api;
using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker.Tests;

/// <summary>
/// The encoding of the arguments of a call, for every property encoding
/// </summary>
public sealed class EncodingTests
{
    #region Public methods

    /// <summary>
    /// The scalar and nullable encodings, as <see cref="CodecTests.Values"/> decodes them
    /// </summary>
    /// <returns>The encoding, the expected bytes and the value</returns>
    public static IEnumerable<object?[]> Scalars()
    {
        foreach (object?[] row in CodecTests.Values())
        {
            if ((int)row[0]! < 23)
                yield return row;
        }
        yield return [12, "01", true];
        yield return [12, "00", false];
        yield return [10, "00", null];
        yield return [22, "02aabb", new byte[] { 0xaa, 0xbb }];
    }

    /// <summary>
    /// Every scalar and nullable value is encoded as the Core decodes it
    /// </summary>
    /// <param name="type">The property encoding</param>
    /// <param name="hex">The expected bytes</param>
    /// <param name="value">The value</param>
    [Theory]
    [MemberData(nameof(Scalars))]
    public async Task EncodesScalarsAndNullablesAsync(int type, string hex, object? value)
    {
        byte[] encoded = await ValueCodec.EncodeAsync(null!, (PropertyType)type, value, "x?", CancellationToken.None);
        Assert.Equal(hex, Convert.ToHexString(encoded).ToLowerInvariant());
    }

    /// <summary>
    /// A length-prefixed list carries its length, the count and its elements, and a list of lists nests them
    /// </summary>
    [Fact]
    public async Task EncodesLengthPrefixedListsAndNestedListsAsync()
    {
        byte[] ints = await ValueCodec.EncodeAsync(null!, PropertyType.LengthPrefixed, new[] { 1, 143 }, "System.Collections.Generic.IList<int>", CancellationToken.None);
        Assert.Equal("040201810f", Convert.ToHexString(ints).ToLowerInvariant());
        byte[] nested = await ValueCodec.EncodeAsync(null!, PropertyType.LengthPrefixed, new[] { new[] { 'A' } },
            "System.Collections.Generic.IList<System.Collections.Generic.IList<char>>", CancellationToken.None);
        Assert.Equal("0401020141", Convert.ToHexString(nested).ToLowerInvariant());
        await Assert.ThrowsAsync<ArgumentException>(() => ValueCodec.EncodeAsync(null!, PropertyType.LengthPrefixed, "text", "System.Collections.Generic.IList<char>", CancellationToken.None));
    }

    /// <summary>
    /// A null object is the marker 0, and a value of no object form is refused
    /// </summary>
    [Fact]
    public async Task EncodesNullObjectAndRefusesOtherValuesAsync()
    {
        Assert.Equal("00", Convert.ToHexString(await ValueCodec.EncodeAsync(null!, PropertyType.Object, null, "x", CancellationToken.None)));
        await Assert.ThrowsAsync<ArgumentException>(() => ValueCodec.EncodeAsync(null!, PropertyType.Object, 1, "x", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => ValueCodec.EncodeAsync(null!, (PropertyType)25, 1, "x", CancellationToken.None));
    }

    /// <summary>
    /// A typed list sent as an object defines its DataList type, then carries its elements by value
    /// </summary>
    [Fact]
    public async Task EncodesDataListByValueAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        byte[] encoded = await ValueCodec.EncodeAsync(core.Session, PropertyType.Object, new long[] { 1, 2 }, "System.Collections.Generic.IList<long>", core.Token);
        Assert.Equal("0101030201 02".Replace(" ", ""), Convert.ToHexString(encoded).ToLowerInvariant());
    }

    /// <summary>
    /// A catalog value carries the members it sets, in the order of its schema, with its list members length-prefixed;
    /// an object of the session is its reference
    /// </summary>
    [Fact]
    public async Task EncodesStructMembersAndReferencesAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        await core.PublishPlaylistsAsync();
        TrackLite track = core.Session.FindAll<TrackLite>().Single();
        SwimParameters parameters = new SwimParameters { LimitToSeed = true, Genres = ["a"], Tracks = [track] };
        byte[] encoded = await ValueCodec.EncodeAsync(core.Session, PropertyType.Object, parameters, "Sooloos.Broker.Api.SwimParameters", core.Token);
        byte[] fields = new WireWriter()
            .Int32(3).Bytes(new WireWriter().Int32(3).Int32(1).UInt64(230).ToArray())
            .Int32(7).Bytes(new WireWriter().Int32(3).Int32(1).String("a").ToArray())
            .Int32(15).Boolean(true)
            .Int32(0).ToArray();
        Assert.Equal(new WireWriter().UInt64(1).UInt32(1).Int32(fields.Length).Bytes(fields).ToArray(), encoded);
        Assert.Equal(new WireWriter().UInt64(230).ToArray(), await ValueCodec.EncodeAsync(core.Session, PropertyType.Object, track, "x", core.Token));
    }

    /// <summary>
    /// A member set to null is left out like an unset one, for every priority and shuffle a play can carry
    /// </summary>
    [Fact]
    public async Task LeavesOutNullStructMembersAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        foreach (PlayPriority priority in Enum.GetValues<PlayPriority>())
        {
            foreach (bool? shuffle in new bool?[] { null, false, true })
            {
                PlayParameters parameters = new PlayParameters { Priority = priority, Shuffle = shuffle, ClickSource = null };
                byte[] encoded = await ValueCodec.EncodeAsync(core.Session, PropertyType.Object, parameters, "Sooloos.Broker.Api.PlayParameters", core.Token);
                WireWriter fields = new WireWriter().Int32(1).Int32((int)priority);
                if (shuffle is bool set)
                    fields.Int32(2).Boolean(set);
                byte[] data = fields.Int32(0).ToArray();
                Assert.Equal(new WireWriter().UInt64(1).UInt32(1).Int32(data.Length).Bytes(data).ToArray(), encoded);
            }
        }
    }

    #endregion
}
