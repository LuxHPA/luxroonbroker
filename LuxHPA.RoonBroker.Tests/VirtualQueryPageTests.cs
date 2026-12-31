// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker.Tests;

/// <summary>
/// The pages a virtual query announces
/// </summary>
public sealed class VirtualQueryPageTests
{
    #region Public methods

    /// <summary>
    /// The Page event records the elements of its page
    /// </summary>
    [Fact]
    public void PageEventRecordsTheElementsOfThePage()
    {
        ObjectGraph graph = GraphWithPageEvent();
        graph.Ingest(TestCore.PageEvent(70, 3, 71, 72, 73));
        Assert.Equal(new ulong[] { 71, 72, 73 }, graph.Pages[new PageKey(70, 3)]);
    }

    /// <summary>
    /// The other events leave the pages as they are
    /// </summary>
    [Fact]
    public void OtherEventsLeaveThePagesAlone()
    {
        ObjectGraph graph = GraphWithPageEvent();
        graph.Ingest(new Frame(2, null, new WireWriter().UInt64(70).UInt32(234).Int32(1).ToArray()));
        Assert.Empty(graph.Pages);
    }

    /// <summary>
    /// A truncated page fails and records nothing
    /// </summary>
    [Fact]
    public void TruncatedPageFails()
    {
        ObjectGraph graph = GraphWithPageEvent();
        byte[] list = new WireWriter().Int32(2).UInt64(71).ToArray();
        Frame truncated = new Frame(2, null, new WireWriter().UInt64(70).UInt32(232).Int32(0).Int32(list.Length).Bytes(list).ToArray());
        Assert.ThrowsAny<Exception>(() => graph.Ingest(truncated));
        Assert.Empty(graph.Pages);
    }

    /// <summary>
    /// An undefined event fails
    /// </summary>
    [Fact]
    public void UndefinedEventFails()
    {
        Assert.Throws<InvalidDataException>(() => new ObjectGraph().Ingest(TestCore.PageEvent(70, 0, 71)));
    }

    #endregion

    #region Private methods

    /// <summary>
    /// A graph with the Page event 232 and the DataChanged event 234 of a virtual query
    /// </summary>
    /// <returns>The graph</returns>
    private static ObjectGraph GraphWithPageEvent()
    {
        ObjectGraph graph = new ObjectGraph();
        graph.Ingest(new Frame(8, null, new WireWriter().UInt32(232).String("Sooloos.Broker.Api.VirtualAlbumLiteQuery::Page").ToArray()));
        graph.Ingest(new Frame(8, null, new WireWriter().UInt32(234).String("Sooloos.Broker.Api.VirtualAlbumLiteQuery::DataChanged").ToArray()));
        return graph;
    }

    #endregion
}
