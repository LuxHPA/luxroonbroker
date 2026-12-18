// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Api;
using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker.Tests;

/// <summary>
/// The edits of the playlists
/// </summary>
public sealed class PlaylistEditTests
{
    #region Constants

    /// <summary>
    /// The prefix of the methods of the playlist service
    /// </summary>
    private const string Service = "Sooloos.Broker.Api.Playlists::";

    #endregion

    #region Public methods

    /// <summary>
    /// Each edit sends its catalog method with the playlist and its items
    /// </summary>
    [Fact]
    public async Task EditsSendTheCatalogMethodsWithThePlaylistAndItsItemsAsync()
    {
        await using TestCore core = await ConnectAsync();
        Playlists playlists = core.Session.Service<Playlists>();
        Playlist mine = Object<Playlist>(core, 201);
        PlaylistItem first = Object<PlaylistItem>(core, 211);
        PlaylistItem second = Object<PlaylistItem>(core, 212);

        // Kept until the end: releasing a result collects the fixture objects no root reaches
        await using RoonResult<Playlist> created = await playlists.CreatePlaylistAsync([0x3f, 1], "New", core.Token);
        Assert.Equal("Mine", created.Value!.Name);
        await playlists.RenameAsync(mine, "Renamed", core.Token);
        await playlists.InsertTracksAsync(mine, [Object<TrackLite>(core, 230)], core.Token);
        await playlists.InsertAlbumsAsync(mine, [Object<AlbumLite>(core, 240)], core.Token);
        await playlists.InsertPerformersAsync(mine, [Object<PerformerLite>(core, 250)], core.Token);
        await using RoonResult<Playlist> saved = await playlists.CreatePlaylistFromZoneAsync([0x3f, 1], "Queue", Object<Zone>(core, 30), core.Token);
        await playlists.MoveItemAsync(mine, first, InsertionPoint.After, second, core.Token);
        await playlists.RemoveItemsAsync(mine, [second], core.Token);
        await playlists.DeleteAsync(mine, core.Token);
        await core.Session.PingAsync(core.Token);

        ExpectedCall[] expected =
        [
            new ExpectedCall("CreatePlaylist(Sooloos.Broker.Api.Profile, string, string, bool, Base.ResultCallback<Sooloos.Broker.Api.Playlist>)",
                new WireWriter().UInt64(220).String("New").String("").Boolean(false).ToArray()),
            new ExpectedCall("Rename(Sooloos.Broker.Api.Playlist, string, bool, Base.ResultCallback)",
                new WireWriter().UInt64(201).String("Renamed").Boolean(false).ToArray()),
            new ExpectedCall("InsertTracks(Sooloos.Broker.Api.Playlist, System.Collections.Generic.IEnumerable<Sooloos.Broker.Api.TrackBase>, Sooloos.Broker.Api.InsertionPoint, Sooloos.Broker.Api.PlaylistItem, Base.ResultCallback<Sooloos.Broker.Api.PlaylistInsertionResult>)",
                new WireWriter().UInt64(201).Bytes(References(230)).Int32((int)InsertionPoint.End).UInt64(0).ToArray()),
            new ExpectedCall("InsertAlbums(Sooloos.Broker.Api.Playlist, System.Collections.Generic.IEnumerable<Sooloos.Broker.Api.AlbumBase>, Sooloos.Broker.Api.InsertionPoint, Sooloos.Broker.Api.PlaylistItem, Base.ResultCallback<Sooloos.Broker.Api.PlaylistInsertionResult>)",
                new WireWriter().UInt64(201).Bytes(References(240)).Int32((int)InsertionPoint.End).UInt64(0).ToArray()),
            new ExpectedCall("InsertPerformers(Sooloos.Broker.Api.Playlist, System.Collections.Generic.IEnumerable<Sooloos.Broker.Api.PerformerBase>, Sooloos.Broker.Api.InsertionPoint, Sooloos.Broker.Api.PlaylistItem, Base.ResultCallback<Sooloos.Broker.Api.PlaylistInsertionResult>)",
                new WireWriter().UInt64(201).Bytes(References(250)).Int32((int)InsertionPoint.End).UInt64(0).ToArray()),
            new ExpectedCall("CreatePlaylistFromZone(Sooloos.Broker.Api.Profile, string, string, bool, Sooloos.Broker.Api.Zone, Base.ResultCallback<Sooloos.Broker.Api.Playlist>)",
                new WireWriter().UInt64(220).String("Queue").String("").Boolean(false).UInt64(30).ToArray()),
            new ExpectedCall("MoveItem(Sooloos.Broker.Api.Playlist, Sooloos.Broker.Api.PlaylistItem, Sooloos.Broker.Api.InsertionPoint, Sooloos.Broker.Api.PlaylistItem, Base.ResultCallback)",
                new WireWriter().UInt64(201).UInt64(211).Int32((int)InsertionPoint.After).UInt64(212).ToArray()),
            new ExpectedCall("RemoveItems(Sooloos.Broker.Api.Playlist, System.Collections.Generic.IEnumerable<Sooloos.Broker.Api.PlaylistItem>)",
                new WireWriter().UInt64(201).Bytes(References(212)).ToArray()),
            new ExpectedCall("Delete(Sooloos.Broker.Api.Playlist, Base.ResultCallback)", new WireWriter().UInt64(201).ToArray()),
        ];
        TestCore.MethodCall[] calls = core.CallLog.Where(call => call.Target == 200).ToArray();
        Assert.Equal(expected.Select(call => Service + call.Signature), calls.Select(call => call.Signature));
        Assert.Equal(expected.Select(call => call.Arguments), calls.Select(call => call.Arguments));
    }

    /// <summary>
    /// Every edit of a read-only playlist fails with no call
    /// </summary>
    [Fact]
    public async Task ReadOnlyPlaylistSendsNothingAsync()
    {
        await using TestCore core = await ConnectAsync();
        Playlists playlists = core.Session.Service<Playlists>();
        Playlist theirs = Object<Playlist>(core, 202);
        PlaylistItem item = Object<PlaylistItem>(core, 213);

        await Assert.ThrowsAsync<NotSupportedException>(() => playlists.RenameAsync(theirs, "Renamed", core.Token));
        await Assert.ThrowsAsync<NotSupportedException>(() => playlists.DeleteAsync(theirs, core.Token));
        await Assert.ThrowsAsync<NotSupportedException>(() => playlists.InsertTracksAsync(theirs, [Object<TrackLite>(core, 230)], core.Token));
        await Assert.ThrowsAsync<NotSupportedException>(() => playlists.InsertAlbumsAsync(theirs, [Object<AlbumLite>(core, 240)], core.Token));
        await Assert.ThrowsAsync<NotSupportedException>(() => playlists.InsertPerformersAsync(theirs, [Object<PerformerLite>(core, 250)], core.Token));
        await Assert.ThrowsAsync<NotSupportedException>(() => playlists.MoveItemAsync(theirs, item, InsertionPoint.Before, item, core.Token));
        await Assert.ThrowsAsync<NotSupportedException>(() => playlists.RemoveItemsAsync(theirs, [item], core.Token));
        await core.Session.PingAsync(core.Token);
        Assert.Empty(core.CallLog);
    }

    /// <summary>
    /// An item of another playlist, an invalid point or an unknown profile fail with no call
    /// </summary>
    [Fact]
    public async Task ItemOfAnotherPlaylistOrUnknownProfileSendsNothingAsync()
    {
        await using TestCore core = await ConnectAsync();
        Playlists playlists = core.Session.Service<Playlists>();
        Playlist mine = Object<Playlist>(core, 201);
        PlaylistItem own = Object<PlaylistItem>(core, 211);
        PlaylistItem foreign = Object<PlaylistItem>(core, 213);

        await Assert.ThrowsAsync<InvalidOperationException>(() => playlists.MoveItemAsync(mine, own, InsertionPoint.Before, foreign, core.Token));
        await Assert.ThrowsAsync<InvalidOperationException>(() => playlists.RemoveItemsAsync(mine, [foreign], core.Token));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => playlists.MoveItemAsync(mine, own, InsertionPoint.End, own, core.Token));
        await Assert.ThrowsAsync<InvalidOperationException>(() => playlists.CreatePlaylistAsync([0x3f, 2], "New", core.Token));
        await Assert.ThrowsAsync<InvalidOperationException>(() => playlists.CreatePlaylistFromZoneAsync([0x3f, 2], "New", Object<Zone>(core, 30), core.Token));
        await core.Session.PingAsync(core.Token);
        Assert.Empty(core.CallLog);
    }

    #endregion

    #region Private methods

    /// <summary>
    /// The loaded object of a type with an id
    /// </summary>
    /// <typeparam name="T">The catalog type</typeparam>
    /// <param name="core">The fixture</param>
    /// <param name="id">The id of the object</param>
    /// <returns>The proxy of the object</returns>
    private static T Object<T>(TestCore core, ulong id) where T : RoonObject => core.Session.FindAll<T>().Single(o => o.ObjectId == id);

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
    /// Connects a fixture and publishes its playlist service
    /// </summary>
    /// <returns>The fixture</returns>
    private static async Task<TestCore> ConnectAsync()
    {
        TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        await core.PublishPlaylistsAsync();
        return core;
    }

    #endregion

    #region Nested types

    /// <summary>
    /// A call the playlist service expects
    /// </summary>
    /// <param name="Signature">The signature of the method, without its type</param>
    /// <param name="Arguments">The encoded arguments</param>
    private sealed record ExpectedCall(string Signature, byte[] Arguments);

    #endregion
}
