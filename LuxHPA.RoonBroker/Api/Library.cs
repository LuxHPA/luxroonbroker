// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker.Api;

public sealed partial class Library
{
    #region Public methods

    /// <summary>Gets Album by its stable domain id. Dispose the returned graph after use.</summary>
    /// <param name="id">The stable domain id</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained result</returns>
    public Task<RoonResult<Album>> GetAlbumAsync(long id, CancellationToken cancellationToken) =>
        this.Session!.InvokeAsync<Album>(this,
            "Sooloos.Broker.Api.Library::GetAlbum(long, Base.ResultCallback<Sooloos.Broker.Api.Album>)",
            [new ArgumentValue(PropertyType.Long, id, "long")], PropertyType.Object, cancellationToken);

    /// <summary>Gets AlbumLite by its stable domain id. Dispose the returned graph after use.</summary>
    /// <param name="id">The stable domain id</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained result</returns>
    public Task<RoonResult<AlbumLite>> GetAlbumLiteAsync(long id, CancellationToken cancellationToken) =>
        this.Session!.InvokeAsync<AlbumLite>(this,
            "Sooloos.Broker.Api.Library::GetAlbumLite(long, Base.ResultCallback<Sooloos.Broker.Api.AlbumLite>)",
            [new ArgumentValue(PropertyType.Long, id, "long")], PropertyType.Object, cancellationToken);

    /// <summary>Gets TrackLite by its stable domain id. Dispose the returned graph after use.</summary>
    /// <param name="id">The stable domain id</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained result</returns>
    public Task<RoonResult<TrackLite>> GetTrackLiteAsync(long id, CancellationToken cancellationToken) =>
        this.Session!.InvokeAsync<TrackLite>(this,
            "Sooloos.Broker.Api.Library::GetTrackLite(long, Base.ResultCallback<Sooloos.Broker.Api.TrackLite>)",
            [new ArgumentValue(PropertyType.Long, id, "long")], PropertyType.Object, cancellationToken);

    /// <summary>Gets PerformerLite by its stable domain id. Dispose the returned graph after use.</summary>
    /// <param name="id">The stable domain id</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained result</returns>
    public Task<RoonResult<PerformerLite>> GetPerformerLiteAsync(long id, CancellationToken cancellationToken) =>
        this.Session!.InvokeAsync<PerformerLite>(this,
            "Sooloos.Broker.Api.Library::GetPerformerLite(long, Base.ResultCallback<Sooloos.Broker.Api.PerformerLite>)",
            [new ArgumentValue(PropertyType.Long, id, "long")], PropertyType.Object, cancellationToken);
    /// <summary>Opens a paged album query for the explicit profile. Dispose it after reading.</summary>
    /// <param name="profileId">The profile the query reads for</param>
    /// <param name="criteria">The criteria of the query</param>
    /// <param name="pageSize">The number of items in a page</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained query</returns>
    public Task<RoonVirtualQuery<AlbumLite>> OpenAlbumQueryAsync(byte[] profileId, AlbumQueryCriteria criteria, int pageSize, CancellationToken cancellationToken) =>
        this.Session!.OpenVirtualQueryAsync<AlbumLite>(this,
            "Sooloos.Broker.Api.Library::VirtualAlbumQuery(System.Sooid, Sooloos.Broker.Api.AlbumQueryCriteria, Sooloos.Broker.Api.VirtualQueryParameters, Base.ResultCallback<Sooloos.Broker.Api.VirtualAlbumLiteQuery>)",
            [new ArgumentValue(PropertyType.Sooid, profileId, "System.Sooid"), new ArgumentValue(PropertyType.Object, criteria, "Sooloos.Broker.Api.AlbumQueryCriteria")], pageSize, cancellationToken);

    /// <summary>Opens a paged performer query for the explicit profile. Dispose it after reading.</summary>
    /// <param name="profileId">The profile the query reads for</param>
    /// <param name="criteria">The criteria of the query</param>
    /// <param name="pageSize">The number of items in a page</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained query</returns>
    public Task<RoonVirtualQuery<PerformerLite>> OpenPerformerQueryAsync(byte[] profileId, PerformerQueryCriteria criteria, int pageSize, CancellationToken cancellationToken) =>
        this.Session!.OpenVirtualQueryAsync<PerformerLite>(this,
            "Sooloos.Broker.Api.Library::VirtualPerformerQuery(System.Sooid, Sooloos.Broker.Api.PerformerQueryCriteria, Sooloos.Broker.Api.VirtualQueryParameters, Base.ResultCallback<Sooloos.Broker.Api.VirtualPerformerLiteQuery>)",
            [new ArgumentValue(PropertyType.Sooid, profileId, "System.Sooid"), new ArgumentValue(PropertyType.Object, criteria, "Sooloos.Broker.Api.PerformerQueryCriteria")], pageSize, cancellationToken);

    /// <summary>Opens a paged track query for the explicit profile. Dispose it after reading.</summary>
    /// <param name="profileId">The profile the query reads for</param>
    /// <param name="criteria">The criteria of the query</param>
    /// <param name="pageSize">The number of items in a page</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained query</returns>
    public Task<RoonVirtualQuery<TrackLite>> OpenTrackQueryAsync(byte[] profileId, TrackQueryCriteria criteria, int pageSize, CancellationToken cancellationToken) =>
        this.Session!.OpenVirtualQueryAsync<TrackLite>(this,
            "Sooloos.Broker.Api.Library::VirtualTrackQuery(System.Sooid, Sooloos.Broker.Api.TrackQueryCriteria, Sooloos.Broker.Api.VirtualQueryParameters, Base.ResultCallback<Sooloos.Broker.Api.VirtualTrackLiteQuery>)",
            [new ArgumentValue(PropertyType.Sooid, profileId, "System.Sooid"), new ArgumentValue(PropertyType.Object, criteria, "Sooloos.Broker.Api.TrackQueryCriteria")], pageSize, cancellationToken);

    /// <summary>
    /// Gets an album of the library or of a streaming service with its tracks, in album order. Dispose the returned
    /// graph after use.
    /// </summary>
    /// <param name="album">The album</param>
    /// <param name="mode">What the album carries</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained result</returns>
    public Task<RoonResult<Album>> GetAlbumAsync(AlbumLite album, GetAlbumMode mode, CancellationToken cancellationToken) =>
        this.Session!.InvokeAsync<Album>(this,
            "Sooloos.Broker.Api.Library::GetAlbum(Sooloos.Broker.Api.AlbumBase, Sooloos.Broker.Api.GetAlbumMode, Base.ResultCallback<Sooloos.Broker.Api.Album>)",
            [new ArgumentValue(PropertyType.Object, album, "Sooloos.Broker.Api.AlbumBase"), new ArgumentValue(PropertyType.Enum, mode, "Sooloos.Broker.Api.GetAlbumMode")], PropertyType.Object, cancellationToken);

    /// <summary>
    /// Gets the file information of tracks of the library in one call, in the order of <paramref name="trackIds"/>.
    /// A track of a streaming service has no information. Dispose the returned graph after use.
    /// </summary>
    /// <param name="trackIds">The ids of the tracks</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained result</returns>
    public Task<RoonResult<IReadOnlyList<ExtendedTrackInfo>>> GetExtendedTrackInfoAsync(IReadOnlyList<long> trackIds, CancellationToken cancellationToken) =>
        this.Session!.InvokeAsync<IReadOnlyList<ExtendedTrackInfo>>(this,
            "Sooloos.Broker.Api.Library::GetExtendedTrackInfo(System.Collections.Generic.IEnumerable<long>, Base.ResultCallback<System.Collections.Generic.IList<Sooloos.Broker.Api.ExtendedTrackInfo>>)",
            [new ArgumentValue(PropertyType.LengthPrefixed, trackIds, "System.Collections.Generic.IEnumerable<long>")], PropertyType.LengthPrefixed, cancellationToken);

    /// <summary>
    /// Gets the albums similar to an album for the explicit profile, as the album page of the Roon apps shows them:
    /// albums of the library and of the streaming services, those of its own performers among them, in no order of
    /// closeness. Dispose the returned graph after use.
    /// </summary>
    /// <param name="album">The album</param>
    /// <param name="profileId">The profile the albums are found for</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained result</returns>
    public Task<RoonResult<OneBoxSimilarAlbums>> GetOneBoxSimilarAlbumsAsync(AlbumLite album, byte[] profileId, CancellationToken cancellationToken) =>
        this.Session!.InvokeAsync<OneBoxSimilarAlbums>(this,
            "Sooloos.Broker.Api.Library::GetOneBoxSimilarAlbums(Sooloos.Broker.Api.AlbumLite, System.Sooid, Base.ResultCallback<Sooloos.Broker.Api.OneBox_SimilarAlbums>)",
            [new ArgumentValue(PropertyType.Object, album, "Sooloos.Broker.Api.AlbumLite"), new ArgumentValue(PropertyType.Sooid, profileId, "System.Sooid")], PropertyType.Object, cancellationToken);

    /// <summary>Opens the live genre query for the explicit profile</summary>
    /// <param name="profileId">The profile the query reads for</param>
    /// <param name="criteria">The criteria of the query</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained live query</returns>
    public Task<RoonQuery<GenreLite>> OpenGenreQueryAsync(byte[] profileId, GenreQueryCriteria criteria, CancellationToken cancellationToken) =>
        this.Session!.OpenQueryAsync<GenreLite>(this,
            "Sooloos.Broker.Api.Library::GenreQuery(System.Sooid, Sooloos.Broker.Api.GenreQueryCriteria, Base.ResultCallback<Sooloos.Broker.Api.Query<Sooloos.Broker.Api.GenreLite>>)",
            [new ArgumentValue(PropertyType.Sooid, profileId, "System.Sooid"), new ArgumentValue(PropertyType.Object, criteria, "Sooloos.Broker.Api.GenreQueryCriteria")], cancellationToken);

    /// <summary>Opens a paged play history query for the explicit profile. Dispose it after reading.</summary>
    /// <param name="profileId">The profile the query reads for</param>
    /// <param name="criteria">The criteria of the query</param>
    /// <param name="pageSize">The number of items in a page</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained query</returns>
    public Task<RoonVirtualQuery<HistoryPlay>> OpenHistoryQueryAsync(byte[] profileId, HistoryQueryCriteria criteria, int pageSize, CancellationToken cancellationToken) =>
        this.Session!.OpenVirtualQueryAsync<HistoryPlay>(this,
            "Sooloos.Broker.Api.Library::VirtualHistoryQuery(System.Sooid, Sooloos.Broker.Api.HistoryQueryCriteria, Sooloos.Broker.Api.VirtualQueryParameters, Base.ResultCallback<Sooloos.Broker.Api.VirtualHistoryPlayQuery>)",
            [new ArgumentValue(PropertyType.Sooid, profileId, "System.Sooid"), new ArgumentValue(PropertyType.Object, criteria, "Sooloos.Broker.Api.HistoryQueryCriteria")], pageSize, cancellationToken);

    #endregion
}

public sealed partial class Radio
{
    #region Public methods

    /// <summary>Opens a live station query for the explicit profile</summary>
    /// <param name="profileId">The profile the query reads for</param>
    /// <param name="criteria">The criteria of the query</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained live query</returns>
    public Task<RoonQuery<Channel>> OpenChannelQueryAsync(byte[] profileId, ChannelQueryCriteria criteria, CancellationToken cancellationToken) =>
        this.Session!.OpenQueryAsync<Channel>(this,
            "Sooloos.Broker.Api.Radio::ChannelQuery(System.Sooid, Sooloos.Broker.Api.ChannelQueryCriteria, Base.ResultCallback<Sooloos.Broker.Api.Query<Sooloos.Broker.Api.Channel>>)",
            [new ArgumentValue(PropertyType.Sooid, profileId, "System.Sooid"), new ArgumentValue(PropertyType.Object, criteria, "Sooloos.Broker.Api.ChannelQueryCriteria")], cancellationToken);

    /// <summary>Gets a station by its stable channel identity</summary>
    /// <param name="channelId">The stable identity of the station</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained result</returns>
    public Task<RoonResult<Channel>> GetChannelAsync(byte[] channelId, CancellationToken cancellationToken) =>
        this.Session!.InvokeAsync<Channel>(this, "Sooloos.Broker.Api.Radio::GetChannel(System.Sooid, Base.ResultCallback<Sooloos.Broker.Api.Channel>)",
            [new ArgumentValue(PropertyType.Sooid, channelId, "System.Sooid")], PropertyType.Object, cancellationToken);

    #endregion
}

/// <summary>
/// The playlists of the Core: the only part of the library this API changes. An edit is refused before anything is
/// sent when the playlist is not one the Core marks as writable, or when an item does not belong to it. The Core refuses
/// a name another playlist already uses.
/// </summary>
public sealed partial class Playlists
{
    #region Public methods

    /// <summary>Gets a playlist by its stable identity</summary>
    /// <param name="playlistId">The stable identity of the playlist</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained result</returns>
    public Task<RoonResult<Playlist>> GetPlaylistAsync(byte[] playlistId, CancellationToken cancellationToken) =>
        this.Session!.InvokeAsync<Playlist>(this, "Sooloos.Broker.Api.Playlists::GetPlaylist(System.Sooid, Base.ResultCallback<Sooloos.Broker.Api.Playlist>)",
            [new ArgumentValue(PropertyType.Sooid, playlistId, "System.Sooid")], PropertyType.Object, cancellationToken);

    /// <summary>Creates an empty playlist of the explicit profile. Dispose the returned graph after use.</summary>
    /// <param name="profileId">The profile the playlist belongs to</param>
    /// <param name="name">The name of the playlist</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The new playlist</returns>
    public Task<RoonResult<Playlist>> CreatePlaylistAsync(byte[] profileId, string name, CancellationToken cancellationToken) =>
        this.CreateAsync(profileId, name,
            "CreatePlaylist(Sooloos.Broker.Api.Profile, string, string, bool, Base.ResultCallback<Sooloos.Broker.Api.Playlist>)", [], cancellationToken);

    /// <summary>
    /// Creates a playlist of the explicit profile with the tracks of the queue of a zone, which the Core only reads.
    /// Dispose the returned graph after use.
    /// </summary>
    /// <param name="profileId">The profile the playlist belongs to</param>
    /// <param name="name">The name of the playlist</param>
    /// <param name="zone">The zone whose queue the playlist takes</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The new playlist</returns>
    public Task<RoonResult<Playlist>> CreatePlaylistFromZoneAsync(byte[] profileId, string name, Zone zone, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(zone);
        return this.CreateAsync(profileId, name,
            "CreatePlaylistFromZone(Sooloos.Broker.Api.Profile, string, string, bool, Sooloos.Broker.Api.Zone, Base.ResultCallback<Sooloos.Broker.Api.Playlist>)",
            [new ArgumentValue(PropertyType.Object, zone, "Sooloos.Broker.Api.Zone")], cancellationToken);
    }

    /// <summary>Renames a writable playlist</summary>
    /// <param name="playlist">The playlist</param>
    /// <param name="name">The new name</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    public Task RenameAsync(Playlist playlist, string name, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return this.EditAsync(playlist, [], "Rename(Sooloos.Broker.Api.Playlist, string, bool, Base.ResultCallback)",
            [new ArgumentValue(PropertyType.String, name, "string"), new ArgumentValue(PropertyType.Bool, false, "bool")], true, cancellationToken);
    }

    /// <summary>Deletes a writable playlist</summary>
    /// <param name="playlist">The playlist</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    public Task DeleteAsync(Playlist playlist, CancellationToken cancellationToken) =>
        this.EditAsync(playlist, [], "Delete(Sooloos.Broker.Api.Playlist, Base.ResultCallback)", [], true, cancellationToken);

    /// <summary>Adds tracks at the end of a writable playlist</summary>
    /// <param name="playlist">The playlist</param>
    /// <param name="tracks">The tracks, in their order</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    public Task InsertTracksAsync(Playlist playlist, IReadOnlyList<TrackLite> tracks, CancellationToken cancellationToken) =>
        this.InsertAsync(playlist, "InsertTracks", "TrackBase", tracks, cancellationToken);

    /// <summary>Adds the tracks of albums at the end of a writable playlist</summary>
    /// <param name="playlist">The playlist</param>
    /// <param name="albums">The albums, in their order</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    public Task InsertAlbumsAsync(Playlist playlist, IReadOnlyList<AlbumLite> albums, CancellationToken cancellationToken) =>
        this.InsertAsync(playlist, "InsertAlbums", "AlbumBase", albums, cancellationToken);

    /// <summary>Adds the tracks of performers at the end of a writable playlist</summary>
    /// <param name="playlist">The playlist</param>
    /// <param name="performers">The performers, in their order</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    public Task InsertPerformersAsync(Playlist playlist, IReadOnlyList<PerformerLite> performers, CancellationToken cancellationToken) =>
        this.InsertAsync(playlist, "InsertPerformers", "PerformerBase", performers, cancellationToken);

    /// <summary>
    /// Removes items from a writable playlist. The Core does not reply: the removal shows in the pushed changes of the
    /// playlist and of its live item queries.
    /// </summary>
    /// <param name="playlist">The playlist</param>
    /// <param name="items">Items of the playlist</param>
    /// <param name="cancellationToken">Deadline for sending</param>
    public Task RemoveItemsAsync(Playlist playlist, IReadOnlyList<PlaylistItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        if (items.Count == 0)
            throw new ArgumentException("At least one item is required", nameof(items));
        return this.EditAsync(playlist, items, "RemoveItems(Sooloos.Broker.Api.Playlist, System.Collections.Generic.IEnumerable<Sooloos.Broker.Api.PlaylistItem>)",
            [new ArgumentValue(PropertyType.LengthPrefixed, items, "System.Collections.Generic.IEnumerable<Sooloos.Broker.Api.PlaylistItem>")], false, cancellationToken);
    }

    /// <summary>Moves an item of a writable playlist before or after another of its items</summary>
    /// <param name="playlist">The playlist</param>
    /// <param name="item">The item moved</param>
    /// <param name="point"><see cref="InsertionPoint.Before"/> or <see cref="InsertionPoint.After"/></param>
    /// <param name="relativeTo">The item it moves next to</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    public Task MoveItemAsync(Playlist playlist, PlaylistItem item, InsertionPoint point, PlaylistItem relativeTo, CancellationToken cancellationToken)
    {
        if (point != InsertionPoint.Before && point != InsertionPoint.After)
            throw new ArgumentOutOfRangeException(nameof(point));
        return this.EditAsync(playlist, [item, relativeTo],
            "MoveItem(Sooloos.Broker.Api.Playlist, Sooloos.Broker.Api.PlaylistItem, Sooloos.Broker.Api.InsertionPoint, Sooloos.Broker.Api.PlaylistItem, Base.ResultCallback)",
            [new ArgumentValue(PropertyType.Object, item, "Sooloos.Broker.Api.PlaylistItem"), new ArgumentValue(PropertyType.Enum, point, "Sooloos.Broker.Api.InsertionPoint"),
             new ArgumentValue(PropertyType.Object, relativeTo, "Sooloos.Broker.Api.PlaylistItem")],
            true, cancellationToken);
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Creates a playlist of the explicit profile with a method whose arguments are the profile, the name, an empty
    /// description, false and <paramref name="arguments"/>
    /// </summary>
    /// <param name="profileId">The profile the playlist belongs to</param>
    /// <param name="name">The name of the playlist</param>
    /// <param name="method">The method of the service, without its type</param>
    /// <param name="arguments">The arguments after the common ones</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained new playlist</returns>
    private Task<RoonResult<Playlist>> CreateAsync(byte[] profileId, string name, string method, ArgumentValue[] arguments,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profileId);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Profile profile = this.Session!.FindAll<Profile>().SingleOrDefault(candidate => candidate.ProfileId?.AsSpan().SequenceEqual(profileId) == true)
            ?? throw new InvalidOperationException("The profile is not loaded");
        return this.Session!.InvokeAsync<Playlist>(this, "Sooloos.Broker.Api.Playlists::" + method,
            [new ArgumentValue(PropertyType.Object, profile, "Sooloos.Broker.Api.Profile"), new ArgumentValue(PropertyType.String, name, "string"),
             new ArgumentValue(PropertyType.String, "", "string"), new ArgumentValue(PropertyType.Bool, false, "bool"), .. arguments],
            PropertyType.Object, cancellationToken);
    }

    /// <summary>
    /// Adds the tracks of <paramref name="items"/> at the end of a writable playlist with an insertion method
    /// </summary>
    /// <typeparam name="T">The catalog type of the items</typeparam>
    /// <param name="playlist">The playlist</param>
    /// <param name="method">The name of the method, such as <c>InsertTracks</c></param>
    /// <param name="itemType">The type of the items in the signature, such as <c>TrackBase</c></param>
    /// <param name="items">The items, in their order</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    private Task InsertAsync<T>(Playlist playlist, string method, string itemType, IReadOnlyList<T> items, CancellationToken cancellationToken)
        where T : RoonObject
    {
        ArgumentNullException.ThrowIfNull(items);
        if (items.Count == 0)
            throw new ArgumentException("At least one item is required", nameof(items));
        string list = $"System.Collections.Generic.IEnumerable<Sooloos.Broker.Api.{itemType}>";
        // The result counts the tracks the Core took; the edit is confirmed by the reply itself
        return this.EditAsync(playlist, [],
            $"{method}(Sooloos.Broker.Api.Playlist, {list}, Sooloos.Broker.Api.InsertionPoint, Sooloos.Broker.Api.PlaylistItem, Base.ResultCallback<Sooloos.Broker.Api.PlaylistInsertionResult>)",
            [new ArgumentValue(PropertyType.LengthPrefixed, items, list),
             new ArgumentValue(PropertyType.Enum, InsertionPoint.End, "Sooloos.Broker.Api.InsertionPoint"), new ArgumentValue(PropertyType.Object, null, "Sooloos.Broker.Api.PlaylistItem")],
            null, cancellationToken);
    }

    /// <summary>
    /// Sends an edit of a writable playlist, after checking that <paramref name="items"/> belong to it
    /// </summary>
    /// <param name="playlist">The playlist, the first argument of the method</param>
    /// <param name="items">The items of the playlist the edit names</param>
    /// <param name="method">The method of the service, without its type</param>
    /// <param name="arguments">The arguments after the playlist</param>
    /// <param name="reply">
    /// Whether the Core replies with no value; <see langword="null"/> when its reply carries a by-value result, which is
    /// not read; false when it does not reply
    /// </param>
    /// <param name="cancellationToken">Deadline for the request</param>
    private async Task EditAsync(Playlist playlist, IReadOnlyList<PlaylistItem> items, string method, ArgumentValue[] arguments, bool? reply,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(playlist);
        if (playlist.IsReadOnly != false)
            throw new NotSupportedException("The playlist is read-only");
        foreach (PlaylistItem item in items)
        {
            ulong? owner = item.Playlist?.ObjectId;
            if (owner == null || owner != playlist.ObjectId)
                throw new InvalidOperationException("The item does not belong to this playlist");
        }
        byte[] encoded = await ValueCodec.ArgumentsAsync(this.Session!,
            [new ArgumentValue(PropertyType.Object, playlist, "Sooloos.Broker.Api.Playlist"), .. arguments], cancellationToken);
        byte[] response = await this.Session!.CallAsync(this.ObjectId!.Value, "Sooloos.Broker.Api.Playlists::" + method, encoded, reply != false, cancellationToken);
        if (reply == true && response.Length != 0)
            throw new InvalidDataException("Unexpected playlist edit response");
    }

    #endregion
}

public sealed partial class Playlist
{
    #region Public methods

    /// <summary>Opens a live, read-only item query for the explicit profile and criteria</summary>
    /// <param name="profileId">The profile the query reads for</param>
    /// <param name="criteria">The criteria of the query</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained live query</returns>
    public Task<RoonQuery<PlaylistItem>> OpenItemsQueryAsync(byte[] profileId, PlaylistItemQueryCriteria criteria, CancellationToken cancellationToken) =>
        this.Session!.OpenQueryAsync<PlaylistItem>(this,
            "Sooloos.Broker.Api.Playlist::GetItems(System.Sooid, Sooloos.Broker.Api.PlaylistItemQueryCriteria, Base.ResultCallback<Sooloos.Broker.Api.Query<Sooloos.Broker.Api.PlaylistItem>>)",
            [new ArgumentValue(PropertyType.Sooid, profileId, "System.Sooid"), new ArgumentValue(PropertyType.Object, criteria, "Sooloos.Broker.Api.PlaylistItemQueryCriteria")], cancellationToken);

    #endregion
}

public sealed partial class Qobuz
{
    #region Public methods

    /// <summary>Gets a page of the favorite albums of the Qobuz account. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<AlbumLite>>> GetFavoriteAlbumsAsync(int offset, int count, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<AlbumLite>(this, "GetFavoriteAlbums", offset, count, null, cancellationToken);

    /// <summary>Gets a page of the favorite artists of the Qobuz account. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<PerformerLite>>> GetFavoriteArtistsAsync(int offset, int count, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<PerformerLite>(this, "GetFavoriteArtists", offset, count, null, cancellationToken);

    /// <summary>Gets a page of the favorite tracks of the Qobuz account. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<TrackLite>>> GetFavoriteTracksAsync(int offset, int count, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<TrackLite>(this, "GetFavoriteTracks", offset, count, null, cancellationToken);

    /// <summary>Gets a page of the playlists of the Qobuz account. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<Playlist>>> GetMyPlaylistsAsync(int offset, int count, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<Playlist>(this, "GetMyPlaylists", offset, count, null, cancellationToken);

    /// <summary>Gets a page of the new releases of Qobuz in the genres given, all when none. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="genreIds">The ids of the genres; empty for all</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<AlbumLite>>> GetNewAlbumsAsync(int offset, int count, IReadOnlyList<string> genreIds, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<AlbumLite>(this, "GetNewAlbums", offset, count, genreIds, cancellationToken);

    /// <summary>Gets a page of the albums still trending on Qobuz in the genres given, all when none. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="genreIds">The ids of the genres; empty for all</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<AlbumLite>>> GetStillTrendingAlbumsAsync(int offset, int count, IReadOnlyList<string> genreIds, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<AlbumLite>(this, "GetStillTrendingAlbums", offset, count, genreIds, cancellationToken);

    /// <summary>Gets a page of the top albums of Qobuz in the genres given, all when none. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="genreIds">The ids of the genres; empty for all</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<AlbumLite>>> GetTopAlbumsAsync(int offset, int count, IReadOnlyList<string> genreIds, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<AlbumLite>(this, "GetTopAlbums", offset, count, genreIds, cancellationToken);

    /// <summary>Gets a page of the albums awarded by the press on Qobuz in the genres given, all when none. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="genreIds">The ids of the genres; empty for all</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<AlbumLite>>> GetPressAwardsAlbumsAsync(int offset, int count, IReadOnlyList<string> genreIds, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<AlbumLite>(this, "GetPressAwardsAlbums", offset, count, genreIds, cancellationToken);

    /// <summary>Gets a page of the Qobuzissimes in the genres given, all when none. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="genreIds">The ids of the genres; empty for all</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<AlbumLite>>> GetQobuzissimesAlbumsAsync(int offset, int count, IReadOnlyList<string> genreIds, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<AlbumLite>(this, "GetQobuzissimesAlbums", offset, count, genreIds, cancellationToken);

    /// <summary>Gets a page of the ideal discography of Qobuz in the genres given, all when none. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="genreIds">The ids of the genres; empty for all</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<AlbumLite>>> GetIdealDiscographyAlbumsAsync(int offset, int count, IReadOnlyList<string> genreIds, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<AlbumLite>(this, "GetIdealDiscographyAlbums", offset, count, genreIds, cancellationToken);

    /// <summary>Gets a page of the playlists picked by the editors of Qobuz in the genres given, all when none. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="genreIds">The ids of the genres; empty for all</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<Playlist>>> GetEditorPickPlaylistsAsync(int offset, int count, IReadOnlyList<string> genreIds, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<Playlist>(this, "GetAllEditorPickPlaylists", offset, count, genreIds, cancellationToken);

    /// <summary>Gets a page of the new playlists of Qobuz in the genres given, all when none. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="genreIds">The ids of the genres; empty for all</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<Playlist>>> GetNewPlaylistsAsync(int offset, int count, IReadOnlyList<string> genreIds, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<Playlist>(this, "GetNewPlaylists", offset, count, genreIds, cancellationToken);

    /// <summary>Gets the main albums of a performer on Qobuz. Dispose the returned graph after use.</summary>
    /// <param name="performerId">The stable domain id of the performer</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained result</returns>
    public Task<RoonResult<IReadOnlyList<AlbumLite>>> GetPerformerAlbumsAsync(long performerId, CancellationToken cancellationToken) =>
        this.Session!.InvokeAsync<IReadOnlyList<AlbumLite>>(this,
            "Sooloos.Broker.Api.Qobuz::GetPerformerMainAlbumLites(long, Base.ResultCallback<System.Collections.Generic.IList<Sooloos.Broker.Api.AlbumLite>>)",
            [new ArgumentValue(PropertyType.Long, performerId, "long")], PropertyType.LengthPrefixed, cancellationToken);

    /// <summary>Gets the genres of Qobuz under a parent genre, the top genres when it is null. Dispose the returned graph after use.</summary>
    /// <param name="parentId">The id of the parent genre; null for the top genres</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained result</returns>
    public Task<RoonResult<IReadOnlyList<QobuzGenre>>> GetGenresAsync(string? parentId, CancellationToken cancellationToken) =>
        this.Session!.InvokeAsync<IReadOnlyList<QobuzGenre>>(this,
            "Sooloos.Broker.Api.Qobuz::GetGenres(string, Base.ResultCallback<System.Collections.Generic.IList<Sooloos.Broker.Api.QobuzGenre>>)",
            [new ArgumentValue(PropertyType.String, parentId, "string")], PropertyType.LengthPrefixed, cancellationToken);

    #endregion
}

public sealed partial class Tidal
{
    #region Public methods

    /// <summary>Gets a page of the favorite albums of the TIDAL account. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<AlbumLite>>> GetFavoriteAlbumsAsync(int offset, int count, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<AlbumLite>(this, "GetFavoriteAlbums", offset, count, null, cancellationToken);

    /// <summary>Gets a page of the favorite artists of the TIDAL account. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<PerformerLite>>> GetFavoriteArtistsAsync(int offset, int count, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<PerformerLite>(this, "GetFavoriteArtists", offset, count, null, cancellationToken);

    /// <summary>Gets a page of the favorite tracks of the TIDAL account. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<TrackLite>>> GetFavoriteTracksAsync(int offset, int count, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<TrackLite>(this, "GetFavoriteTracks", offset, count, null, cancellationToken);

    /// <summary>Gets a page of the new albums of TIDAL. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<AlbumLite>>> GetNewAlbumsAsync(int offset, int count, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<AlbumLite>(this, "GetNewAlbums", offset, count, null, cancellationToken);

    /// <summary>Gets a page of the top albums of TIDAL. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<AlbumLite>>> GetTopAlbumsAsync(int offset, int count, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<AlbumLite>(this, "GetTopAlbums", offset, count, null, cancellationToken);

    /// <summary>Gets a page of the albums TIDAL recommends. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<AlbumLite>>> GetRecommendedAlbumsAsync(int offset, int count, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<AlbumLite>(this, "GetRecommendedAlbums", offset, count, null, cancellationToken);

    /// <summary>Gets a page of the new playlists of TIDAL. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<Playlist>>> GetNewPlaylistsAsync(int offset, int count, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<Playlist>(this, "GetNewPlaylists", offset, count, null, cancellationToken);

    /// <summary>Gets a page of the playlists TIDAL recommends. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<Playlist>>> GetRecommendedPlaylistsAsync(int offset, int count, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<Playlist>(this, "GetRecommendedPlaylists", offset, count, null, cancellationToken);

    /// <summary>Gets a page of the popular playlists of TIDAL. Dispose the returned graph after use.</summary>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained page</returns>
    public Task<RoonResult<PartialList<Playlist>>> GetPopularPlaylistsAsync(int offset, int count, CancellationToken cancellationToken) =>
        this.Session!.InvokePartialListAsync<Playlist>(this, "GetPopularPlaylists", offset, count, null, cancellationToken);

    /// <summary>Gets the main albums of a performer on TIDAL. Dispose the returned graph after use.</summary>
    /// <param name="performerId">The stable domain id of the performer</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained result</returns>
    public Task<RoonResult<IReadOnlyList<AlbumLite>>> GetPerformerAlbumsAsync(long performerId, CancellationToken cancellationToken) =>
        this.Session!.InvokeAsync<IReadOnlyList<AlbumLite>>(this,
            "Sooloos.Broker.Api.Tidal::GetPerformerMainAlbumLites(long, Base.ResultCallback<System.Collections.Generic.IList<Sooloos.Broker.Api.AlbumLite>>)",
            [new ArgumentValue(PropertyType.Long, performerId, "long")], PropertyType.LengthPrefixed, cancellationToken);

    #endregion
}
