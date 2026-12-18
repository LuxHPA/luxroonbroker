// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker.Tests;

internal sealed partial class TestCore
{
    /// <summary>
    /// The playlist service 200 with the writable playlist 201, its items 211 and 212, the read-only playlist 202 with
    /// its item 213, the profile 220, the track 230, the album 240 and the performer 250
    /// </summary>
    internal sealed class PlaylistFixture
    {
        #region Internal methods

        /// <summary>
        /// The definitions and the new objects of the service
        /// </summary>
        /// <returns>The frames to publish</returns>
        internal static Frame[] Frames()
        {
            return
            [
                Define(30, "Playlists"),
                Define(31, "Playlist", new MemberDefinition("PlaylistId", 4), new MemberDefinition("Name", 20), new MemberDefinition("IsReadOnly", 2)),
                Define(32, "PlaylistItem", new MemberDefinition("PlaylistItemId", 1), new MemberDefinition("Playlist", 23)),
                Define(33, "Profile", new MemberDefinition("ProfileId", 4)),
                Define(34, "TrackLite", new MemberDefinition("TrackId", 1)),
                Define(35, "PlaylistInsertionResult", new MemberDefinition("TotalTrackCount", 0), new MemberDefinition("UntranslatedTrackCount", 0)),
                Define(36, "AlbumLite", new MemberDefinition("AlbumId", 1)),
                Define(37, "PerformerLite", new MemberDefinition("PerformerId", 1)),
                Push(200, 30, new WireWriter().Int32(0)) with { Header = 3 },
                Push(201, 31, new WireWriter().Int32(1).ByteArray([0xa1]).Int32(2).String("Mine").Int32(3).Boolean(false).Int32(0)) with { Header = 3 },
                Push(202, 31, new WireWriter().Int32(1).ByteArray([0xa2]).Int32(2).String("Theirs").Int32(3).Boolean(true).Int32(0)) with { Header = 3 },
                Push(211, 32, new WireWriter().Int32(1).Int64(1).Int32(2).UInt64(201).Int32(0)) with { Header = 3 },
                Push(212, 32, new WireWriter().Int32(1).Int64(2).Int32(2).UInt64(201).Int32(0)) with { Header = 3 },
                Push(213, 32, new WireWriter().Int32(1).Int64(3).Int32(2).UInt64(202).Int32(0)) with { Header = 3 },
                Push(220, 33, new WireWriter().Int32(1).ByteArray([0x3f, 1]).Int32(0)) with { Header = 3 },
                Push(230, 34, new WireWriter().Int32(1).Int64(7).Int32(0)) with { Header = 3 },
                Push(240, 36, new WireWriter().Int32(1).Int64(8).Int32(0)) with { Header = 3 },
                Push(250, 37, new WireWriter().Int32(1).Int64(9).Int32(0)) with { Header = 3 },
            ];
        }

        /// <summary>
        /// Answers a call on the service: the creations with the playlist 201, the insertions with a by-value result,
        /// the other edits with no value
        /// </summary>
        /// <param name="core">The fixture that received the call</param>
        /// <param name="target">The id of the target object</param>
        /// <param name="signature">The signature of the method</param>
        /// <param name="requestId">The request id, when the call expects a reply</param>
        /// <returns>Whether the call was on the service</returns>
        internal async Task<bool> HandleAsync(TestCore core, ulong target, string signature, uint? requestId)
        {
            if (target != 200)
                return false;
            if (!requestId.HasValue)
                return true;
            WireWriter reply = new WireWriter().String("Success");
            if (signature.Contains("::CreatePlaylist"))
                reply.UInt64(201);
            else if (signature.Contains("::Insert"))
            {
                byte[] result = new WireWriter().Int32(1).Int32(1).Int32(2).Int32(0).Int32(0).ToArray();
                reply.UInt64(1).UInt32(35).Int32(result.Length).Bytes(result);
            }
            await core.SendAsync(new Frame(0xc0, requestId, reply.ToArray()));
            return true;
        }

        #endregion
    }
}
