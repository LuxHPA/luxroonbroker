// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Api;
using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker.Tests;

internal sealed partial class TestCore
{
    /// <summary>
    /// The zone 32 the device 10 owns through the endpoint 25; the queue 60 of the zone holds the items 61 to 64, with
    /// the ids 1 to 4, which its query 70 lists in that order
    /// </summary>
    internal static class QueueFixture
    {
        #region Internal methods

        /// <summary>
        /// The definitions and the new objects of the zone, and the device 10 with its endpoint
        /// </summary>
        /// <param name="currentIndex">
        /// The position of the current item of the queue; null for a queue type without it
        /// </param>
        /// <returns>The frames to publish</returns>
        internal static Frame[] Frames(int? currentIndex)
        {
            WireWriter queue = new WireWriter().Int32(1).UInt64(32);
            MemberDefinition[] queueMembers = [new MemberDefinition("Zone", 23)];
            if (currentIndex.HasValue)
            {
                queue.Int32(2).Int32(currentIndex.Value);
                queueMembers = [.. queueMembers, new MemberDefinition("CurrentItemIndex", 0)];
            }
            WireWriter query = new WireWriter().Int32(1).Int32(4).Int32(0);
            for (ulong id = 61; id <= 64; id++)
                query.UInt64(id);
            List<Frame> frames =
            [
                Define(13, "Endpoint", new MemberDefinition("EndpointId", 4), new MemberDefinition("Zone", 23),
                    new MemberDefinition("Name", 20), new MemberDefinition("Device", 23),
                    new MemberDefinition("VolumeControlType", 9), new MemberDefinition("Volume", 0),
                    new MemberDefinition("IsMuted", 2)),
                Define(14, "Zone", new MemberDefinition("ZoneId", 4), new MemberDefinition("Endpoints", 23),
                    new MemberDefinition("Name", 20), new MemberDefinition("Queue", 23)),
                Define(15, "Queue", queueMembers),
                Define(16, "TransportItem", new MemberDefinition("TransportItemId", 1)),
                Define(17, "Query<Sooloos.Broker.Api.TransportItem>"),
                Endpoint(0, false) with { Header = 3 },
                Push(32, 14, new WireWriter().Int32(1).ByteArray([32]).Int32(2).UInt64(42).Int32(3).String("aa")
                    .Int32(4).UInt64(60).Int32(0)) with { Header = 3 },
                Push(42, 7, new WireWriter().Int32(1).UInt64(25)) with { Header = 3 },
                Push(60, 15, queue.Int32(0)) with { Header = 3 },
            ];
            for (ulong id = 61; id <= 64; id++)
                frames.Add(Push(id, 16, new WireWriter().Int32(1).Int64((long)id - 60).Int32(0)) with { Header = 3 });
            frames.Add(Push(70, 17, query) with { Header = 3 });
            frames.Add(Push(10, 4, new WireWriter().Int32(1).String("02:11:22:33:44:55").Int32(2).Boolean(true)
                .Int32(3).UInt64(25).Int32(4).String("aa").Int32(0)));
            return [.. frames];
        }

        /// <summary>
        /// The endpoint 25 with its volume, as the Core pushes it after a change
        /// </summary>
        /// <param name="volume">The volume, 0 to 100</param>
        /// <param name="muted">Whether it is muted</param>
        /// <returns>The UPDATEOBJ frame of the endpoint</returns>
        internal static Frame Endpoint(int volume, bool muted) =>
            Push(25, 13, new WireWriter().Int32(1).ByteArray([25]).Int32(2).UInt64(32).Int32(3).String("aa")
                .Int32(4).UInt64(10).Int32(5).Int32((int)VolumeControlType.Other).Int32(6).Int32(volume)
                .Int32(7).Boolean(muted).Int32(0));

        #endregion
    }
}
