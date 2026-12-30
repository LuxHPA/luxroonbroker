// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker.Tests;

/// <summary>
/// The decoding of the wire values, the frames and the SOOD datagrams
/// </summary>
public sealed class CodecTests
{
    #region Public methods

    /// <summary>
    /// Every property encoding with an encoded value
    /// </summary>
    /// <returns>The encoding, the bytes in hexadecimal and the decoded value</returns>
    public static IEnumerable<object?[]> Values()
    {
        yield return [0, "8fffffff7f", -1];
        yield return [1, "81ffffffffffffffff7f", -1L];
        yield return [2, "01", true];
        yield return [3, "00000000000000000000000000000000", Guid.Empty];
        yield return [4, "02aabb", new byte[] { 0xaa, 0xbb }];
        yield return [5, "000000000000f03f", 1d];
        yield return [6, "0000803f", 1f];
        yield return [7, "41", 'A'];
        yield return [8, "00", DateTime.MinValue];
        yield return [9, "810f", 143];
        yield return [10, "0101", 1];
        yield return [11, "0101", 1L];
        yield return [12, "02", null];
        yield return [13, "0100000000000000000000000000000000", Guid.Empty];
        yield return [14, "8fffffff7f", null];
        yield return [15, "01000000000000f03f", 1d];
        yield return [16, "010000803f", 1f];
        yield return [17, "0141", 'A'];
        yield return [18, "0100", DateTime.MinValue];
        yield return [19, "0101", 1];
        yield return [20, "02c3a9", "é"];
        yield return [21, "8fffffff7f", null];
        yield return [22, "00", null];
        yield return [23, "810f", new ObjectReference(143)];
        yield return [24, "02aabb", new byte[] { 0xaa, 0xbb }];
    }

    /// <summary>
    /// Every property encoding decodes to its .NET value
    /// </summary>
    /// <param name="type">The property encoding</param>
    /// <param name="hex">The encoded value</param>
    /// <param name="expected">The decoded value</param>
    [Theory]
    [MemberData(nameof(Values))]
    public void ReadsAllPropertyEncodings(int type, string hex, object? expected)
    {
        ObjectGraph graph = new ObjectGraph();
        WireReader reader = new WireReader(Convert.FromHexString(hex));
        Assert.Equal(expected, graph.ReadValue(ref reader, (PropertyType)type));
        Assert.Equal(0, reader.Remaining);
    }

    /// <summary>
    /// A flex integer that overflows 32 bits or ends early is refused
    /// </summary>
    /// <param name="hex">The malformed integer</param>
    [Theory]
    [InlineData("ffffffff7f")]
    [InlineData("808080808000")]
    [InlineData("81")]
    public void RejectsOverflowAndTruncation(string hex)
    {
        Assert.Throws<InvalidDataException>(() =>
        {
            WireReader reader = new WireReader(Convert.FromHexString(hex));
            reader.UInt32();
        });
    }

    /// <summary>
    /// A null string is the length -1, and a flex integer starts with its most significant group
    /// </summary>
    [Fact]
    public void WritesSignedNullLengthAndBigEndianFlexInteger()
    {
        Assert.Equal(Convert.FromHexString("8fffffff7f810f"), new WireWriter().String(null).Int32(143).ToArray());
    }

    /// <summary>
    /// A DataList of a catalog enum decodes its elements as integers
    /// </summary>
    /// <param name="type">The enum of the elements</param>
    [Theory]
    [InlineData("QobuzStreamFormat")]
    [InlineData("NugsStreamFormat")]
    public void StreamingFormatListsUseIntegerElements(string type)
    {
        ObjectGraph graph = new ObjectGraph();
        WireReader reader = new WireReader(Convert.FromHexString("0200810f"));
        ObjectValue list = graph.ReadFields(ref reader, new TypeDefinition(1, "Sooloos.Broker.Api.DataList<Sooloos.Broker.Api." + type + ">", []));
        Assert.Equal(new object[] { 0, 143 }, list.Fields["$items"]);
        reader.Finish();
    }

    /// <summary>
    /// The items of a PartialList decode to references, the length-prefixed members of other types stay as bytes
    /// </summary>
    /// <param name="type">The type that holds the Items member</param>
    /// <param name="references">Whether the items decode to references</param>
    [Theory]
    [InlineData("Sooloos.Broker.Api.PartialList<Sooloos.Broker.Api.AlbumLite>", true)]
    [InlineData("Sooloos.Broker.Api.Album", false)]
    public void PartialListItemsDecodeToReferences(string type, bool references)
    {
        ObjectGraph graph = new ObjectGraph();
        WireReader reader = new WireReader(Convert.FromHexString("0103020507" + "00"));
        ObjectValue value = graph.ReadFields(ref reader, new TypeDefinition(1, type, [new TypeMember(type + "::Items", PropertyType.LengthPrefixed)]));
        object? items = value.Fields[type + "::Items"];
        if (references)
            Assert.Equal(new object[] { new ObjectReference(5), new ObjectReference(7) }, (object?[])items!);
        else
            Assert.Equal(Convert.FromHexString("020507"), (byte[])items!);
        reader.Finish();
    }

    /// <summary>
    /// A DataDictionary keeps its entries as key, value pairs in one array
    /// </summary>
    [Fact]
    public void DataDictionaryKeepsItsEntries()
    {
        ObjectGraph graph = new ObjectGraph();
        WireReader reader = new WireReader(Convert.FromHexString("01016105"));
        ObjectValue dictionary = graph.ReadFields(ref reader, new TypeDefinition(1, "Sooloos.Broker.Api.DataDictionary<string, int>", []));
        reader.Finish();
        Assert.Equal(1, dictionary.Fields["$count"]);
        Assert.Equal(new object[] { "a", 5 }, dictionary.Fields["$entries"]);
    }

    /// <summary>
    /// A query carries its count as property 1, then one object per item
    /// </summary>
    [Fact]
    public void QueryReadsItsCountThenItsItems()
    {
        ObjectGraph graph = new ObjectGraph();
        WireReader reader = new WireReader(Convert.FromHexString("010200810f00"));
        ObjectValue query = graph.ReadFields(ref reader, new TypeDefinition(1, "Sooloos.Broker.Api.Query<Sooloos.Broker.Api.Zone>", []));
        reader.Finish();
        Assert.Equal(2, query.Fields["$count"]);
        Assert.Equal(new object?[] { new ObjectReference(143), null }, query.Fields["$items"]);
        Assert.Throws<InvalidDataException>(() =>
        {
            WireReader unknown = new WireReader(Convert.FromHexString("0201"));
            graph.ReadFields(ref unknown, new TypeDefinition(1, "Sooloos.Broker.Api.Query<Sooloos.Broker.Api.Zone>", []));
        });
    }

    /// <summary>
    /// A declared object stays unloaded until its state arrives, keeps its type, and a type keeps its definition
    /// </summary>
    [Fact]
    public void GraphLoadsDeclaredObjectsAndRefusesChangedTypes()
    {
        ObjectGraph graph = new ObjectGraph();
        graph.Ingest(new Frame(7, null, new WireWriter().UInt32(1).String("Sooloos.Broker.Api.Zone").Int32(1).String("string Sooloos.Broker.Api.Zone::Name").Int32(20).ToArray()));
        graph.Ingest(new Frame(7, null, new WireWriter().UInt32(2).String("Sooloos.Broker.Api.Endpoint").Int32(0).ToArray()));
        graph.Ingest(new Frame(4, null, new WireWriter().UInt64(9).UInt32(1).ToArray()));
        Assert.False(graph.Objects[9].IsLoaded);
        Assert.Equal("Sooloos.Broker.Api.Zone", graph.Objects[9].Value.TypeName);
        Assert.Empty(graph.Objects[9].Value.Fields);
        graph.Ingest(new Frame(3, null, new WireWriter().UInt64(9).UInt32(1).Int32(1).String("a").Int32(0).ToArray()));
        Assert.True(graph.Objects[9].IsLoaded);
        Assert.Equal("a", graph.Objects[9].Value.Fields["string Sooloos.Broker.Api.Zone::Name"]);
        graph.Ingest(new Frame(5, null, new WireWriter().UInt64(9).UInt32(1).Int32(0).ToArray()));
        Assert.Null(graph.Objects[9].Value.Fields["string Sooloos.Broker.Api.Zone::Name"]);
        graph.Ingest(new Frame(4, null, new WireWriter().UInt64(9).UInt32(1).ToArray()));
        Assert.True(graph.Objects[9].IsLoaded);
        graph.Ingest(new Frame(9, null, []));
        Assert.Throws<InvalidDataException>(() => graph.Ingest(new Frame(5, null, new WireWriter().UInt64(9).UInt32(2).Int32(0).ToArray())));
        Assert.Throws<InvalidDataException>(() => graph.Ingest(new Frame(5, null, new WireWriter().UInt64(1).UInt32(1).Int32(0).ToArray())));
        Assert.Throws<InvalidDataException>(() => graph.Ingest(new Frame(7, null, new WireWriter().UInt32(2).String("Sooloos.Broker.Api.Other").Int32(0).ToArray())));
        Assert.Throws<InvalidDataException>(() => graph.Ingest(new Frame(7, null, new WireWriter().UInt32(3).String("x").Int32(1).String("m").Int32(25).ToArray())));
    }

    /// <summary>
    /// The scalar members of a type start at their .NET defaults, the others at null
    /// </summary>
    [Fact]
    public void OmittedMembersHaveTheirDefaults()
    {
        PropertyType[] types = Enum.GetValues<PropertyType>();
        TypeMember[] members = new TypeMember[types.Length];
        for (int i = 0; i < types.Length; i++)
            members[i] = new TypeMember("m" + i, types[i]);
        ObjectGraph graph = new ObjectGraph();
        WireReader reader = new WireReader([0]);
        ObjectValue value = graph.ReadFields(ref reader, new TypeDefinition(1, "Sooloos.Broker.Api.Any", members));
        object?[] expected = [0, 0L, false, Guid.Empty, Array.Empty<byte>(), 0d, 0f, '\0', default(DateTime), 0];
        for (int i = 0; i < types.Length; i++)
        {
            object? field = value.Fields["m" + i];
            if (i < expected.Length)
            {
                Assert.Equal(expected[i], field);
                Assert.Equal(expected[i]!.GetType(), field!.GetType());
            }
            else
                Assert.Null(field);
        }
    }

    /// <summary>
    /// The SOOD query carries the service id and the transaction id as length-prefixed properties
    /// </summary>
    [Fact]
    public void SoodQueryCarriesServiceAndTransaction()
    {
        string expected = "534f4f440251" + "10" + Convert.ToHexString("query_service_id"u8) + "0024" + Convert.ToHexString("00720724-5143-4a9b-abac-0e50cba674bb"u8)
            + "04" + Convert.ToHexString("_tid"u8) + "0001" + Convert.ToHexString("t"u8);
        Assert.Equal(expected.ToLowerInvariant(), Convert.ToHexString(RoonDiscovery.EncodeQuery("t")).ToLowerInvariant());
    }

    /// <summary>
    /// Frames read one byte at a time and back to back decode whole
    /// </summary>
    [Fact]
    public async Task FrameReaderHandlesCoalescedResponsesAndPartialHeadersAsync()
    {
        byte[] bytes = Convert.FromHexString("c0810f026f6b0100");
        await using Stream input = new OneByteStream(bytes);
        Frame reply = await Frame.ReadAsync(input, 32, CancellationToken.None);
        Assert.True(reply.IsResponse);
        Assert.True(reply.IsFinal);
        Assert.Equal(143u, reply.RequestId);
        Assert.Equal("ok"u8.ToArray(), reply.Body);
        Frame ping = await Frame.ReadAsync(input, 32, CancellationToken.None);
        Assert.Equal(1, ping.Command);
        Assert.Null(ping.RequestId);
        Assert.Empty(ping.Body);
    }

    /// <summary>
    /// A body over the limit is refused from its length
    /// </summary>
    [Fact]
    public async Task FrameReaderRejectsOversizeBeforeReadingBodyAsync()
    {
        await using MemoryStream input = new MemoryStream(Convert.FromHexString("038100"));
        await Assert.ThrowsAsync<InvalidDataException>(() => Frame.ReadAsync(input, 127, CancellationToken.None));
    }

    /// <summary>
    /// A stream that ends inside a body fails
    /// </summary>
    [Fact]
    public async Task FrameReaderRejectsEofInsideBodyAsync()
    {
        await using MemoryStream input = new MemoryStream(Convert.FromHexString("030201"));
        await Assert.ThrowsAsync<EndOfStreamException>(() => Frame.ReadAsync(input, 32, CancellationToken.None));
    }

    /// <summary>
    /// A SOOD answer decodes its null properties, and a truncated one is refused
    /// </summary>
    [Fact]
    public void SoodParserHandlesNullPropertyAndRejectsTruncation()
    {
        byte[] bytes = Convert.FromHexString("534f4f4402520161ffff0162000178");
        Dictionary<string, string?> properties = SoodMessage.Decode(SoodMessage.Answer, bytes)!;
        Assert.Null(properties["a"]);
        Assert.Equal("x", properties["b"]);
        Assert.Null(SoodMessage.Decode(SoodMessage.Answer, bytes.AsSpan(0, bytes.Length - 1)));
    }

    #endregion

    #region Nested types

    /// <summary>
    /// A stream that returns at most one byte per read
    /// </summary>
    /// <param name="bytes">The contents of the stream</param>
    private sealed class OneByteStream(byte[] bytes) : MemoryStream(bytes)
    {
        /// <summary>
        /// Reads at most one byte
        /// </summary>
        /// <param name="buffer">The destination</param>
        /// <param name="cancellationToken">Cancels the read</param>
        /// <returns>The number of bytes read</returns>
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) =>
            base.ReadAsync(buffer.Slice(0, Math.Min(1, buffer.Length)), cancellationToken);
    }

    #endregion
}
