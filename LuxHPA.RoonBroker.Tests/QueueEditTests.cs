// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Api;
using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker.Tests;

/// <summary>
/// The edits of the owned queue name the items at the positions of the queue, with the arguments the Core expects
/// </summary>
public sealed class QueueEditTests
{
    #region Constants

    /// <summary>
    /// The prefix of the methods of the queue
    /// </summary>
    private const string Queue = "Sooloos.Broker.Api.Queue::";

    /// <summary>
    /// The signature of the query of the items of the queue
    /// </summary>
    private const string ItemsQuery = Queue + "ItemsQuery(Base.ResultCallback<Sooloos.Broker.Api.Query<Sooloos.Broker.Api.TransportItem>>)";

    /// <summary>
    /// The signature of the removal of items
    /// </summary>
    private const string RemoveItems = Queue + "RemoveItems(System.Collections.Generic.IEnumerable<Sooloos.Broker.Api.TransportItem>)";

    /// <summary>
    /// The signature of the move of items
    /// </summary>
    private const string MoveItems = Queue + "MoveItems(System.Collections.Generic.IEnumerable<Sooloos.Broker.Api.TransportItem>, Sooloos.Broker.Api.InsertionPoint, Sooloos.Broker.Api.TransportItem, Base.ResultCallback)";

    #endregion

    #region Static fields

    /// <summary>
    /// The key of the owned device 10
    /// </summary>
    private static readonly RoonDeviceKey s_ownKey = new RoonSqueezeboxKey(Convert.FromHexString("021122334455"));

    #endregion

    #region Public methods

    /// <summary>
    /// Clearing removes every item but the current one; a removal names the item at its position; a move down goes
    /// after the item at the target position and a move up before it, so the item ends there; a move in place sends
    /// nothing; removing all sends no item
    /// </summary>
    [Fact]
    public async Task EditsNameTheItemsAtThePositionsAsync()
    {
        await using TestCore core = await ConnectAsync(1);
        RoonOwnedZone zone = core.Session.OwnedZone(s_ownKey);
        // Held until the end: releasing a query collects the fixture items no root reaches
        await using RoonQuery<TransportItem> held = await zone.OpenQueueAsync(core.Token);
        Assert.Equal([1L, 2L, 3L, 4L], held.Items.Select(item => item.TransportItemId!.Value));

        await zone.RemoveOthersFromQueueAsync(core.Token);
        await zone.RemoveFromQueueAsync(1, core.Token);
        await zone.MoveInQueueAsync(0, 2, core.Token);
        await zone.MoveInQueueAsync(3, 1, core.Token);
        await zone.MoveInQueueAsync(2, 2, core.Token);
        await zone.RemoveAllFromQueueAsync(core.Token);
        await core.Session.PingAsync(core.Token);

        AssertCalls(core.CallLog,
            new ExpectedCall(ItemsQuery, "", true),
            new ExpectedCall(ItemsQuery, "", true),
            new ExpectedCall(RemoveItems, Hex(new WireWriter().Bytes(References(61, 63, 64))), false),
            new ExpectedCall(ItemsQuery, "", true),
            new ExpectedCall(RemoveItems, Hex(new WireWriter().Bytes(References(62))), false),
            new ExpectedCall(ItemsQuery, "", true),
            new ExpectedCall(MoveItems, Hex(new WireWriter().Bytes(References(61)).Int32((int)InsertionPoint.After).UInt64(63)), true),
            new ExpectedCall(ItemsQuery, "", true),
            new ExpectedCall(MoveItems, Hex(new WireWriter().Bytes(References(64)).Int32((int)InsertionPoint.Before).UInt64(62)), true),
            new ExpectedCall(Queue + "RemoveAll()", "", false));
    }

    /// <summary>
    /// Clearing with the last item current removes the ones before it, and clearing a queue with no current item removes
    /// every item
    /// </summary>
    [Fact]
    public async Task ClearingKeepsTheCurrentItemAsync()
    {
        await using TestCore last = await ConnectAsync(3);
        await using (RoonQuery<TransportItem> held = await last.Session.OwnedZone(s_ownKey).OpenQueueAsync(last.Token))
        {
            await last.Session.OwnedZone(s_ownKey).RemoveOthersFromQueueAsync(last.Token);
            await last.Session.PingAsync(last.Token);
        }
        AssertCalls(last.CallLog,
            new ExpectedCall(ItemsQuery, "", true),
            new ExpectedCall(ItemsQuery, "", true),
            new ExpectedCall(RemoveItems, Hex(new WireWriter().Bytes(References(61, 62, 63))), false));

        await using TestCore none = await ConnectAsync(null);
        await using (RoonQuery<TransportItem> held = await none.Session.OwnedZone(s_ownKey).OpenQueueAsync(none.Token))
        {
            await none.Session.OwnedZone(s_ownKey).RemoveOthersFromQueueAsync(none.Token);
            await none.Session.PingAsync(none.Token);
        }
        AssertCalls(none.CallLog,
            new ExpectedCall(ItemsQuery, "", true),
            new ExpectedCall(ItemsQuery, "", true),
            new ExpectedCall(RemoveItems, Hex(new WireWriter().Bytes(References(61, 62, 63, 64))), false));
    }

    /// <summary>
    /// A position outside the queue fails before any edit is sent
    /// </summary>
    [Fact]
    public async Task PositionOutsideTheQueueSendsNoEditAsync()
    {
        await using TestCore core = await ConnectAsync(1);
        RoonOwnedZone zone = core.Session.OwnedZone(s_ownKey);
        await using RoonQuery<TransportItem> held = await zone.OpenQueueAsync(core.Token);

        await Assert.ThrowsAsync<InvalidOperationException>(() => zone.RemoveFromQueueAsync(4, core.Token));
        await Assert.ThrowsAsync<InvalidOperationException>(() => zone.MoveInQueueAsync(0, 4, core.Token));
        await Assert.ThrowsAsync<InvalidOperationException>(() => zone.MoveInQueueAsync(4, 0, core.Token));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => zone.RemoveFromQueueAsync(-1, core.Token));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => zone.MoveInQueueAsync(0, -1, core.Token));
        await core.Session.PingAsync(core.Token);

        Assert.All(core.CallLog.Where(call => call.Target == 60), call => Assert.Equal(ItemsQuery, call.Signature));
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Connects a fixture whose device 10 owns the zone 32 through the endpoint 25; the queue 60 of the zone holds the
    /// items 61 to 64, with the ids 1 to 4, which its query 70 lists in that order
    /// </summary>
    /// <param name="currentIndex">The position of the current item of the queue; null for a queue type without it</param>
    /// <returns>The fixture</returns>
    private static async Task<TestCore> ConnectAsync(int? currentIndex)
    {
        WireWriter queue = new WireWriter().Int32(1).UInt64(32);
        TestCore.MemberDefinition[] queueMembers = [new TestCore.MemberDefinition("Zone", 23)];
        if (currentIndex.HasValue)
        {
            queue.Int32(2).Int32(currentIndex.Value);
            queueMembers = [.. queueMembers, new TestCore.MemberDefinition("CurrentItemIndex", 0)];
        }
        TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        WireWriter query = new WireWriter().Int32(1).Int32(4).Int32(0);
        for (ulong id = 61; id <= 64; id++)
            query.UInt64(id);
        List<Frame> frames =
        [
            TestCore.Define(13, "Endpoint", new TestCore.MemberDefinition("EndpointId", 4), new TestCore.MemberDefinition("Zone", 23),
                new TestCore.MemberDefinition("Name", 20), new TestCore.MemberDefinition("Device", 23)),
            TestCore.Define(14, "Zone", new TestCore.MemberDefinition("ZoneId", 4), new TestCore.MemberDefinition("Endpoints", 23),
                new TestCore.MemberDefinition("Name", 20), new TestCore.MemberDefinition("Queue", 23)),
            TestCore.Define(15, "Queue", queueMembers),
            TestCore.Define(16, "TransportItem", new TestCore.MemberDefinition("TransportItemId", 1)),
            TestCore.Define(17, "Query<Sooloos.Broker.Api.TransportItem>"),
            TestCore.Push(25, 13, new WireWriter().Int32(1).ByteArray([25]).Int32(2).UInt64(32).Int32(3).String("aa").Int32(4).UInt64(10).Int32(0)) with { Header = 3 },
            TestCore.Push(32, 14, new WireWriter().Int32(1).ByteArray([32]).Int32(2).UInt64(42).Int32(3).String("aa").Int32(4).UInt64(60).Int32(0)) with { Header = 3 },
            TestCore.Push(42, 7, new WireWriter().Int32(1).UInt64(25)) with { Header = 3 },
            TestCore.Push(60, 15, queue.Int32(0)) with { Header = 3 },
        ];
        for (ulong id = 61; id <= 64; id++)
            frames.Add(TestCore.Push(id, 16, new WireWriter().Int32(1).Int64((long)id - 60).Int32(0)) with { Header = 3 });
        frames.Add(TestCore.Push(70, 17, query) with { Header = 3 });
        frames.Add(TestCore.Push(10, 4, new WireWriter().Int32(1).String("02:11:22:33:44:55").Int32(2).Boolean(true).Int32(3).UInt64(25).Int32(4).String("aa").Int32(0)));
        await core.PublishAsync([.. frames]);
        core.Responder = (target, signature) =>
        {
            WireWriter reply = new WireWriter().String("Success");
            if (signature == ItemsQuery)
                reply.UInt64(70);
            return reply.ToArray();
        };
        return core;
    }

    /// <summary>
    /// A length-prefixed list of references, as an IEnumerable argument is encoded
    /// </summary>
    /// <param name="ids">The ids of the objects</param>
    /// <returns>The encoded list</returns>
    private static byte[] References(params ulong[] ids)
    {
        WireWriter body = new WireWriter().Int32(ids.Length);
        foreach (ulong id in ids)
            body.UInt64(id);
        byte[] bytes = body.ToArray();
        return new WireWriter().Int32(bytes.Length).Bytes(bytes).ToArray();
    }

    /// <summary>
    /// The bytes of a writer in hexadecimal
    /// </summary>
    /// <param name="writer">The writer</param>
    /// <returns>The hexadecimal bytes</returns>
    private static string Hex(WireWriter writer) => Convert.ToHexString(writer.ToArray());

    /// <summary>
    /// Asserts the calls the session sent to the queue 60, in their order
    /// </summary>
    /// <param name="calls">The calls sent</param>
    /// <param name="expected">The calls expected</param>
    private static void AssertCalls(IEnumerable<TestCore.MethodCall> calls, params ExpectedCall[] expected)
    {
        TestCore.MethodCall[] sent = calls.Where(call => call.Target == 60).ToArray();
        Assert.Equal(expected.Select(call => call.Signature), sent.Select(call => call.Signature));
        Assert.Equal(expected.Select(call => call.Arguments), sent.Select(call => Convert.ToHexString(call.Arguments)));
        Assert.Equal(expected.Select(call => call.ExpectsResponse), sent.Select(call => call.ExpectsResponse));
    }

    #endregion

    #region Nested types

    /// <summary>
    /// A call the queue is expected to receive
    /// </summary>
    /// <param name="Signature">The signature of the method</param>
    /// <param name="Arguments">The encoded arguments, in hexadecimal</param>
    /// <param name="ExpectsResponse">Whether the call waits for a reply</param>
    private sealed record ExpectedCall(string Signature, string Arguments, bool ExpectsResponse);

    #endregion
}
