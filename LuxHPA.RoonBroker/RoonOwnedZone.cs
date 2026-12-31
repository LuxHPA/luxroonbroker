// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Api;
using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker;

/// <summary>Commands restricted to the device of one player in this session</summary>
public sealed partial class RoonOwnedZone
{
    #region Fields

    /// <summary>
    /// The session of the zone
    /// </summary>
    private readonly RoonSession _session;

    /// <summary>
    /// The key of the owned device
    /// </summary>
    private readonly RoonDeviceKey _key;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates the facade of a device of the session
    /// </summary>
    /// <param name="session">The session</param>
    /// <param name="key">The key of the device</param>
    internal RoonOwnedZone(RoonSession session, RoonDeviceKey key)
    {
        this._session = session;
        this._key = key;
    }

    #endregion

    #region Public methods

    /// <summary>Starts playback in the owned zone</summary>
    public Task PlayAsync(CancellationToken cancellationToken) => this.CommandAsync(false, "Play()", [], false, cancellationToken);

    /// <summary>Pauses playback in the owned zone</summary>
    public Task PauseAsync(CancellationToken cancellationToken) => this.CommandAsync(false, "Pause()", [], false, cancellationToken);

    /// <summary>Stops playback in the owned zone</summary>
    public Task StopAsync(CancellationToken cancellationToken) => this.CommandAsync(false, "Stop()", [], false, cancellationToken);

    /// <summary>Advances the owned zone</summary>
    public Task NextAsync(CancellationToken cancellationToken) => this.CommandAsync(false, "Next()", [], false, cancellationToken);

    /// <summary>Returns to the previous item in the owned zone</summary>
    public Task PreviousAsync(CancellationToken cancellationToken) => this.CommandAsync(false, "Previous()", [], false, cancellationToken);

    /// <summary>Seeks to an absolute position in seconds</summary>
    public Task SeekAsync(int seconds, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(seconds);
        return this.CommandAsync(false, "Seek(int, Base.ResultCallback)", [new ArgumentValue(PropertyType.Int, seconds, "int")], true, cancellationToken);
    }

    /// <summary>Changes shuffle in the owned zone</summary>
    public Task SetShuffleAsync(bool value, CancellationToken cancellationToken) =>
        this.CommandAsync(false, "SetShuffle(bool)", [new ArgumentValue(PropertyType.Bool, value, "bool")], false, cancellationToken);

    /// <summary>Changes loop mode in the owned zone</summary>
    public Task SetLoopAsync(LoopMode value, CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(value))
            throw new ArgumentOutOfRangeException(nameof(value));
        return this.CommandAsync(false, "SetLoop(Sooloos.Broker.Api.LoopMode)", [new ArgumentValue(PropertyType.Enum, value, "Sooloos.Broker.Api.LoopMode")], false, cancellationToken);
    }

    /// <summary>Changes automatic radio (AutoSwim) in the owned zone</summary>
    public Task SetAutoRadioAsync(bool value, CancellationToken cancellationToken) =>
        this.CommandAsync(false, "SetAutoSwim(bool)", [new ArgumentValue(PropertyType.Bool, value, "bool")], false, cancellationToken);

    /// <summary>Sets volume in the native units advertised by Endpoint.VolumeControlType</summary>
    public Task SetVolumeAsync(double value, CancellationToken cancellationToken) => this.VolumeAsync(value, false, cancellationToken);

    /// <summary>Changes volume by a delta in the native units advertised by Endpoint.VolumeControlType</summary>
    public Task IncrementVolumeAsync(double value, CancellationToken cancellationToken) => this.VolumeAsync(value, true, cancellationToken);

    /// <summary>Changes mute on the owned endpoint</summary>
    public Task SetMuteAsync(bool value, CancellationToken cancellationToken) =>
        this.CommandAsync(true, "SetMute(bool)", [new ArgumentValue(PropertyType.Bool, value, "bool")], false, cancellationToken);

    /// <summary>Opens a retained live query for the current owned queue</summary>
    public async Task<RoonQuery<TransportItem>> OpenQueueAsync(CancellationToken cancellationToken)
    {
        Api.Queue queue = this._session.RequireOwnedQueue(this._key);
        RoonResult<RoonObject> result = await this._session.InvokeAsync<RoonObject>(queue,
            "Sooloos.Broker.Api.Queue::ItemsQuery(Base.ResultCallback<Sooloos.Broker.Api.Query<Sooloos.Broker.Api.TransportItem>>)",
            [], PropertyType.Object, cancellationToken,
            () =>
            {
                if (this._session.RequireOwnedQueue(this._key).ObjectId != queue.ObjectId)
                    throw new InvalidOperationException("The owned queue changed");
            });
        return new RoonQuery<TransportItem>(this._session, result, queue.ObjectId);
    }

    /// <summary>Plays from a stable transport item id in the current owned queue</summary>
    public async Task PlayFromQueueAsync(long transportItemId, CancellationToken cancellationToken)
    {
        await using RoonQuery<TransportItem> query = await this.OpenQueueAsync(cancellationToken);
        Api.Queue queue = this._session.RequireOwnedQueue(this._key);
        if (query.SourceObjectId != queue.ObjectId || !query.Items.Any(item => item.TransportItemId == transportItemId))
            throw new InvalidOperationException("The transport item does not belong to the owned queue");
        await this._session.CallAsync(queue.ObjectId!.Value, "Sooloos.Broker.Api.Queue::PlayFromHere(long)",
            new WireWriter().Int64(transportItemId).ToArray(), false, cancellationToken,
            () =>
            {
                if (this._session.RequireOwnedQueue(this._key).ObjectId != queue.ObjectId || !query.Items.Any(item => item.TransportItemId == transportItemId))
                    throw new InvalidOperationException("The transport item no longer belongs to the owned queue");
            });
    }

    /// <summary>
    /// Removes every item of the owned queue but the current one, all of them when the queue has no current item; the
    /// current item stays, and so does the playback. With only the current item nothing is sent. The Core does not reply:
    /// the removal shows in the pushed state of the queue.
    /// </summary>
    /// <param name="cancellationToken">Deadline for sending</param>
    public async Task RemoveOthersFromQueueAsync(CancellationToken cancellationToken)
    {
        await using RoonQuery<TransportItem> query = await this.OpenQueueAsync(cancellationToken);
        int? current = this._session.RequireOwnedQueue(this._key).CurrentItemIndex;
        TransportItem[] items = query.Items.Where((_, index) => index != current).ToArray();
        if (items.Length == 0)
            return;
        await this.EditQueueAsync(query, items, "RemoveItems(System.Collections.Generic.IEnumerable<Sooloos.Broker.Api.TransportItem>)",
            [new ArgumentValue(PropertyType.LengthPrefixed, items, "System.Collections.Generic.IEnumerable<Sooloos.Broker.Api.TransportItem>")],
            false, cancellationToken,
            () =>
            {
                if (this._session.RequireOwnedQueue(this._key).CurrentItemIndex != current)
                    throw new InvalidOperationException("The current item of the owned queue changed");
            });
    }

    /// <summary>
    /// Removes every item of the owned queue, the current one too. The Core does not reply: the removal shows in the
    /// pushed state of the queue, and a play sent after it on the same session reaches the Core after it.
    /// </summary>
    /// <param name="cancellationToken">Deadline for sending</param>
    public async Task RemoveAllFromQueueAsync(CancellationToken cancellationToken)
    {
        Api.Queue queue = this._session.RequireOwnedQueue(this._key);
        await this._session.CallAsync(queue.ObjectId!.Value, "Sooloos.Broker.Api.Queue::RemoveAll()", [], false, cancellationToken,
            () =>
            {
                if (this._session.RequireOwnedQueue(this._key).ObjectId != queue.ObjectId)
                    throw new InvalidOperationException("The owned queue changed");
            });
    }

    /// <summary>
    /// Removes the item at a position of the current owned queue, as the queue stands when the call is made. The Core
    /// does not reply: the removal shows in the pushed state of the queue.
    /// </summary>
    /// <param name="index">The position of the item, from 0, in the items of <see cref="OpenQueueAsync"/></param>
    /// <param name="cancellationToken">Deadline for sending</param>
    /// <exception cref="InvalidOperationException">The queue has no item at <paramref name="index"/></exception>
    public async Task RemoveFromQueueAsync(int index, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        await using RoonQuery<TransportItem> query = await this.OpenQueueAsync(cancellationToken);
        IReadOnlyList<TransportItem> items = query.Items;
        if (index >= items.Count)
            throw new InvalidOperationException($"The owned queue has no item at {index}");
        TransportItem item = items[index];
        await this.EditQueueAsync(query, [item], "RemoveItems(System.Collections.Generic.IEnumerable<Sooloos.Broker.Api.TransportItem>)",
            [new ArgumentValue(PropertyType.LengthPrefixed, new[] { item }, "System.Collections.Generic.IEnumerable<Sooloos.Broker.Api.TransportItem>")],
            false, cancellationToken);
    }

    /// <summary>
    /// Moves the item at a position of the current owned queue so that it ends at another position, as the queue
    /// stands when the call is made: after the item at <paramref name="to"/> when it moves down, before it when it moves
    /// up. Moving an item to its own position sends nothing.
    /// </summary>
    /// <param name="from">The position of the item, from 0, in the items of <see cref="OpenQueueAsync"/></param>
    /// <param name="to">The position the item ends at</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <exception cref="InvalidOperationException">The queue has no item at <paramref name="from"/> or <paramref name="to"/></exception>
    public async Task MoveInQueueAsync(int from, int to, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(from);
        ArgumentOutOfRangeException.ThrowIfNegative(to);
        if (from == to)
            return;
        await using RoonQuery<TransportItem> query = await this.OpenQueueAsync(cancellationToken);
        IReadOnlyList<TransportItem> items = query.Items;
        if (from >= items.Count || to >= items.Count)
            throw new InvalidOperationException($"The owned queue has no item at {Math.Max(from, to)}");
        TransportItem item = items[from];
        TransportItem relativeTo = items[to];
        InsertionPoint point = to > from ? InsertionPoint.After : InsertionPoint.Before;
        await this.EditQueueAsync(query, [item, relativeTo],
            "MoveItems(System.Collections.Generic.IEnumerable<Sooloos.Broker.Api.TransportItem>, Sooloos.Broker.Api.InsertionPoint, Sooloos.Broker.Api.TransportItem, Base.ResultCallback)",
            [new ArgumentValue(PropertyType.LengthPrefixed, new[] { item }, "System.Collections.Generic.IEnumerable<Sooloos.Broker.Api.TransportItem>"),
             new ArgumentValue(PropertyType.Enum, point, "Sooloos.Broker.Api.InsertionPoint"),
             new ArgumentValue(PropertyType.Object, relativeTo, "Sooloos.Broker.Api.TransportItem")],
            true, cancellationToken);
    }

    /// <summary>
    /// Plays a track resolved by stable domain id in the current owned zone; with <c>replaceQueue</c> it takes the
    /// place of the queue, which every play method leaves as it is until the item is resolved
    /// </summary>
    public async Task<RoonResult<PlayFeedback>> PlayTrackAsync(
        long id, byte[] profileId, PlayParameters parameters, bool replaceQueue,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profileId);
        ArgumentNullException.ThrowIfNull(parameters);
        Zone zone = this.Current;
        await using RoonResult<TrackLite> detail = await this._session.Service<Library>().GetTrackLiteAsync(id, cancellationToken);
        TrackLite value = detail.Value ?? throw new InvalidOperationException("The track is unavailable");
        return await this.TransportPlayAsync(zone, profileId,
            "PlayTrack(Sooloos.Broker.Api.Zone, System.Sooid, Sooloos.Broker.Api.PlayParameters, Sooloos.Broker.Api.TrackBase, Base.ResultCallback<Sooloos.Broker.Api.PlayFeedback>)",
            [new ArgumentValue(PropertyType.Object, parameters, "Sooloos.Broker.Api.PlayParameters"), new ArgumentValue(PropertyType.Object, value, "Sooloos.Broker.Api.TrackBase")],
            replaceQueue, null, cancellationToken);
    }

    /// <summary>Plays an album resolved by stable domain id in the current owned zone</summary>
    public async Task<RoonResult<PlayFeedback>> PlayAlbumAsync(
        long id, byte[] profileId, PlayParameters parameters, bool favoritesOnly, bool includeHidden, bool replaceQueue,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profileId);
        ArgumentNullException.ThrowIfNull(parameters);
        Zone zone = this.Current;
        await using RoonResult<AlbumLite> detail = await this._session.Service<Library>().GetAlbumLiteAsync(id, cancellationToken);
        AlbumLite value = detail.Value ?? throw new InvalidOperationException("The album is unavailable");
        return await this.TransportPlayAsync(zone, profileId,
            "PlayAlbum(Sooloos.Broker.Api.Zone, System.Sooid, Sooloos.Broker.Api.PlayParameters, Sooloos.Broker.Api.AlbumBase, bool, bool, Base.ResultCallback<Sooloos.Broker.Api.PlayFeedback>)",
            [new ArgumentValue(PropertyType.Object, parameters, "Sooloos.Broker.Api.PlayParameters"), new ArgumentValue(PropertyType.Object, value, "Sooloos.Broker.Api.AlbumBase"),
             new ArgumentValue(PropertyType.Bool, favoritesOnly, "bool"), new ArgumentValue(PropertyType.Bool, includeHidden, "bool")],
            replaceQueue, null, cancellationToken);
    }

    /// <summary>Plays a performer resolved by stable domain id in the current owned zone</summary>
    public async Task<RoonResult<PlayFeedback>> PlayPerformerAsync(
        long id, byte[] profileId, PlayParameters parameters, bool includeHidden, bool replaceQueue,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profileId);
        ArgumentNullException.ThrowIfNull(parameters);
        Zone zone = this.Current;
        await using RoonResult<PerformerLite> detail = await this._session.Service<Library>().GetPerformerLiteAsync(id, cancellationToken);
        PerformerLite value = detail.Value ?? throw new InvalidOperationException("The performer is unavailable");
        return await this.TransportPlayAsync(zone, profileId,
            "PlayPerformer(Sooloos.Broker.Api.Zone, System.Sooid, Sooloos.Broker.Api.PlayParameters, Sooloos.Broker.Api.PerformerBase, bool, Base.ResultCallback<Sooloos.Broker.Api.PlayFeedback>)",
            [new ArgumentValue(PropertyType.Object, parameters, "Sooloos.Broker.Api.PlayParameters"), new ArgumentValue(PropertyType.Object, value, "Sooloos.Broker.Api.PerformerBase"),
             new ArgumentValue(PropertyType.Bool, includeHidden, "bool")],
            replaceQueue, null, cancellationToken);
    }

    /// <summary>Plays a station resolved by stable channel identity in the owned zone</summary>
    public async Task<RoonResult<PlayFeedback>> PlayChannelAsync(
        byte[] channelId, byte[] profileId, bool replaceQueue, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profileId);
        Zone zone = this.Current;
        await using RoonResult<Channel> detail = await this._session.Service<Radio>().GetChannelAsync(channelId, cancellationToken);
        Channel channel = detail.Value ?? throw new InvalidOperationException("The station is unavailable");
        return await this.TransportPlayAsync(zone, profileId,
            "PlayChannel(Sooloos.Broker.Api.Zone, System.Sooid, Sooloos.Broker.Api.Channel, Base.ResultCallback<Sooloos.Broker.Api.PlayFeedback>)",
            [new ArgumentValue(PropertyType.Object, channel, "Sooloos.Broker.Api.Channel")],
            replaceQueue, null, cancellationToken);
    }

    /// <summary>Plays a playlist resolved by stable identity, optionally beginning at its stable item id</summary>
    public async Task<RoonResult<PlayFeedback>> PlayPlaylistAsync(
        byte[] playlistId, byte[] profileId, PlayParameters parameters, long? fromItemId, bool replaceQueue,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profileId);
        ArgumentNullException.ThrowIfNull(parameters);
        Zone zone = this.Current;
        await using RoonResult<Playlist> detail = await this._session.Service<Playlists>().GetPlaylistAsync(playlistId, cancellationToken);
        Playlist playlist = detail.Value ?? throw new InvalidOperationException("The playlist is unavailable");
        await using RoonQuery<PlaylistItem>? query = fromItemId.HasValue
            ? await playlist.OpenItemsQueryAsync(profileId, new PlaylistItemQueryCriteria(), cancellationToken)
            : null;
        PlaylistItem? fromItem = query?.Items.SingleOrDefault(item => item.PlaylistItemId == fromItemId);
        if (fromItemId.HasValue && fromItem == null)
            throw new InvalidOperationException("The item does not belong to this playlist");
        return await this.TransportPlayAsync(zone, profileId,
            "PlayPlaylist(Sooloos.Broker.Api.Zone, System.Sooid, Sooloos.Broker.Api.PlayParameters, Sooloos.Broker.Api.Playlist, Sooloos.Broker.Api.PlaylistItem, Base.ResultCallback<Sooloos.Broker.Api.PlayFeedback>)",
            [new ArgumentValue(PropertyType.Object, parameters, "Sooloos.Broker.Api.PlayParameters"), new ArgumentValue(PropertyType.Object, playlist, "Sooloos.Broker.Api.Playlist"),
             new ArgumentValue(PropertyType.Object, fromItem, "Sooloos.Broker.Api.PlaylistItem")],
            replaceQueue,
            () =>
            {
                if (fromItem != null && (!query!.Items.Any(item => item.ObjectId == fromItem.ObjectId) || fromItem.Playlist?.ObjectId != playlist.ObjectId))
                    throw new InvalidOperationException("The item no longer belongs to this playlist");
            },
            cancellationToken);
    }

    /// <summary>Starts Roon Radio in the owned zone from the seeds of <paramref name="parameters"/></summary>
    public async Task<RoonResult<PlayFeedback>> PlaySwimAsync(byte[] profileId, SwimParameters parameters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profileId);
        ArgumentNullException.ThrowIfNull(parameters);
        Zone zone = this.Current;
        return await this.TransportPlayAsync(zone, profileId,
            "PlaySwim(Sooloos.Broker.Api.Zone, System.Sooid, Sooloos.Broker.Api.SwimParameters, Base.ResultCallback<Sooloos.Broker.Api.PlayFeedback>)",
            [new ArgumentValue(PropertyType.Object, parameters, "Sooloos.Broker.Api.SwimParameters")],
            false, null, cancellationToken);
    }

    /// <summary>Plays the albums of the library that match <paramref name="criteria"/> in the owned zone</summary>
    public async Task<RoonResult<PlayFeedback>> PlayAlbumQueryAsync(
        byte[] profileId, PlayParameters parameters, AlbumQueryCriteria criteria, bool replaceQueue,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profileId);
        ArgumentNullException.ThrowIfNull(parameters);
        ArgumentNullException.ThrowIfNull(criteria);
        Zone zone = this.Current;
        return await this.TransportPlayAsync(zone, profileId,
            "PlayAlbumQuery(Sooloos.Broker.Api.Zone, System.Sooid, Sooloos.Broker.Api.PlayParameters, Sooloos.Broker.Api.AlbumQueryCriteria, Base.ResultCallback<Sooloos.Broker.Api.PlayFeedback>)",
            [new ArgumentValue(PropertyType.Object, parameters, "Sooloos.Broker.Api.PlayParameters"), new ArgumentValue(PropertyType.Object, criteria, "Sooloos.Broker.Api.AlbumQueryCriteria")],
            replaceQueue, null, cancellationToken);
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Changes the volume of the owned endpoint, in the units and with the method its volume control takes
    /// </summary>
    /// <param name="value">The volume, or the change of volume</param>
    /// <param name="increment">Whether <paramref name="value"/> is a change</param>
    /// <param name="cancellationToken">Deadline for the command</param>
    private Task VolumeAsync(double value, bool increment, CancellationToken cancellationToken)
    {
        if (!double.IsFinite(value))
            throw new ArgumentOutOfRangeException(nameof(value));
        Endpoint endpoint = this.Endpoint;
        VolumeControlType? control = endpoint.VolumeControlType;
        if (control == null || control == VolumeControlType.None || control == VolumeControlType.Fixed || control == VolumeControlType.TemporarilyUnavailable)
            throw new NotSupportedException("The endpoint does not currently support volume control");
        if (!increment && control == VolumeControlType.Incremental)
            throw new NotSupportedException("The endpoint only supports volume increments");
        bool doubles = endpoint.SupportsVolumeDouble == true;
        if (!doubles && value != Math.Truncate(value))
            throw new ArgumentException("The endpoint requires integral volume units", nameof(value));

        string method;
        if (increment)
            method = "IncrementVolume";
        else
            method = "SetVolume";
        ArgumentValue argument;
        if (doubles)
        {
            method += "Double(double, Base.ResultCallback)";
            argument = new ArgumentValue(PropertyType.Double, value, "double");
        }
        else
        {
            method += "(int)";
            argument = new ArgumentValue(PropertyType.Int, checked((int)value), "int");
        }
        return this.CommandAsync(true, method, [argument], doubles, cancellationToken,
            current =>
            {
                if (current.SupportsVolumeDouble != endpoint.SupportsVolumeDouble || current.VolumeControlType != endpoint.VolumeControlType)
                    throw new InvalidOperationException("The endpoint volume control changed before sending");
            });
    }

    /// <summary>
    /// Sends a command to the owned endpoint or zone, checking again right before sending that the target is still owned
    /// </summary>
    /// <param name="onEndpoint">Whether the target is the endpoint; otherwise the zone</param>
    /// <param name="method">The method, without its type</param>
    /// <param name="arguments">The arguments</param>
    /// <param name="expectsResponse">Whether the Core replies, with no value</param>
    /// <param name="cancellationToken">Deadline for the command</param>
    /// <param name="validate">Checks the current endpoint right before sending</param>
    private async Task CommandAsync(bool onEndpoint, string method, ArgumentValue[] arguments, bool expectsResponse,
        CancellationToken cancellationToken, Action<Endpoint>? validate = null)
    {
        AudioDevice device = this._session.RequireOwnedDevice(this._key, false);
        byte[] bytes = await ValueCodec.ArgumentsAsync(this._session, arguments, cancellationToken);
        RoonObject target;
        string type;
        if (onEndpoint)
        {
            target = device.Endpoint!;
            type = "Endpoint";
        }
        else
        {
            target = device.Endpoint!.Zone!;
            type = "Zone";
        }
        byte[] reply = await this._session.CallAsync(target.ObjectId!.Value, "Sooloos.Broker.Api." + type + "::" + method, bytes, expectsResponse, cancellationToken,
            () =>
            {
                AudioDevice current = this._session.RequireOwnedDevice(this._key, false);
                ulong? currentTarget;
                if (onEndpoint)
                    currentTarget = current.Endpoint!.ObjectId;
                else
                    currentTarget = current.Endpoint!.Zone!.ObjectId;
                if (currentTarget != target.ObjectId)
                    throw new InvalidOperationException("The owned target changed before sending");
                validate?.Invoke(current.Endpoint!);
            });
        if (reply.Length != 0)
            throw new InvalidDataException("Unexpected command response");
    }

    /// <summary>
    /// Sends an edit of the owned queue, checking again right before sending that the queue is still the owned one and
    /// that <paramref name="items"/> are still among its items
    /// </summary>
    /// <param name="query">The open query of the queue the items were read from</param>
    /// <param name="items">The items of the queue the edit names</param>
    /// <param name="method">The method of the queue, without its type</param>
    /// <param name="arguments">The arguments</param>
    /// <param name="expectsResponse">Whether the Core replies, with no value</param>
    /// <param name="cancellationToken">Deadline for the edit</param>
    /// <param name="validate">Checks the queue again right before sending, after its items</param>
    private async Task EditQueueAsync(RoonQuery<TransportItem> query, TransportItem[] items, string method, ArgumentValue[] arguments,
        bool expectsResponse, CancellationToken cancellationToken, Action? validate = null)
    {
        Api.Queue queue = this._session.RequireOwnedQueue(this._key);
        if (query.SourceObjectId != queue.ObjectId)
            throw new InvalidOperationException("The owned queue changed");
        byte[] encoded = await ValueCodec.ArgumentsAsync(this._session, arguments, cancellationToken);
        byte[] reply = await this._session.CallAsync(queue.ObjectId!.Value, "Sooloos.Broker.Api.Queue::" + method, encoded, expectsResponse, cancellationToken,
            () =>
            {
                if (this._session.RequireOwnedQueue(this._key).ObjectId != queue.ObjectId)
                    throw new InvalidOperationException("The owned queue changed");
                foreach (TransportItem item in items)
                {
                    if (!query.Items.Any(current => current.ObjectId == item.ObjectId))
                        throw new InvalidOperationException("The transport item no longer belongs to the owned queue");
                }
                validate?.Invoke();
            });
        if (reply.Length != 0)
            throw new InvalidDataException("Unexpected queue edit response");
    }

    /// <summary>
    /// Plays in the owned zone through a play method of the transport, checking again right before sending that the
    /// zone is still the owned one
    /// </summary>
    /// <param name="zone">The owned zone when the play was asked</param>
    /// <param name="profileId">The profile that plays</param>
    /// <param name="method">The method of the transport, without its type</param>
    /// <param name="arguments">The arguments after the zone and the profile</param>
    /// <param name="replaceQueue">Whether the queue is emptied right before the play</param>
    /// <param name="validate">Checks the arguments again right before sending, after the zone</param>
    /// <param name="cancellationToken">Deadline for the play</param>
    /// <returns>The retained feedback of the Core</returns>
    private async Task<RoonResult<PlayFeedback>> TransportPlayAsync(
        Zone zone, byte[] profileId, string method, ArgumentValue[] arguments, bool replaceQueue, Action? validate,
        CancellationToken cancellationToken)
    {
        if (replaceQueue)
            await this.RemoveAllFromQueueAsync(cancellationToken);
        return await this._session.InvokeAsync<PlayFeedback>(
            this._session.Service<Transport>(), "Sooloos.Broker.Api.Transport::" + method,
            [new ArgumentValue(PropertyType.Object, zone, "Sooloos.Broker.Api.Zone"), new ArgumentValue(PropertyType.Sooid, profileId, "System.Sooid"), .. arguments],
            PropertyType.Object, cancellationToken,
            () =>
            {
                if (this.Current.ObjectId != zone.ObjectId)
                    throw new InvalidOperationException("The owned zone changed before playback");
                validate?.Invoke();
            });
    }

    #endregion

    #region Properties

    /// <summary>The current enabled, exclusive zone; throws when ownership cannot be resolved</summary>
    public Zone Current => this._session.RequireOwnedDevice(this._key, false).Endpoint!.Zone!;

    /// <summary>The current zone, resolved again on every access</summary>
    public Zone Zone => this.Current;

    /// <summary>The owned endpoint and its volume units and limits</summary>
    public Endpoint Endpoint => this._session.RequireOwnedDevice(this._key, false).Endpoint!;

    #endregion
}

public sealed partial class RoonSession
{
    #region Public methods

    /// <summary>Creates a session-bound command facade for the device of a player</summary>
    public RoonOwnedZone OwnedZone(RoonDeviceKey key)
    {
        ArgumentNullException.ThrowIfNull(key);
        lock (this._sync)
            this.ThrowIfClosed();
        return new RoonOwnedZone(this, key);
    }

    #endregion

    #region Internal methods

    /// <summary>
    /// The device of a player, when it is enabled in an exclusive, resolved zone with an endpoint that names it
    /// </summary>
    /// <param name="key">The key of the device</param>
    /// <param name="allowDisabled">Whether a disabled device outside a shared zone is accepted too</param>
    /// <returns>The device</returns>
    /// <exception cref="InvalidOperationException">The device is absent or not owned</exception>
    internal AudioDevice RequireOwnedDevice(RoonDeviceKey key, bool allowDisabled)
    {
        lock (this._sync)
        {
            RoonDeviceIdentity identity = this.ResolveDevice(key) ?? throw new InvalidOperationException("The expected device is not connected");
            AudioDevice device = this.FindDevice(key)!;
            if (identity.Enabled == false && allowDisabled)
            {
                if (device.Endpoint != null && !identity.HasExclusiveZone)
                    throw new InvalidOperationException("The device belongs to a shared or unresolved zone");
                return device;
            }
            bool resolved = identity.EndpointId != null && identity.EndpointId.Length > 0 && identity.ZoneId != null && identity.ZoneId.Length > 0;
            if (identity.Enabled != true || device.Endpoint?.ObjectId == null || device.Endpoint.Zone?.ObjectId == null
                || !resolved || !identity.HasExclusiveZone)
                throw new InvalidOperationException("The device must be enabled in an exclusive, resolved zone");
            if (device.Endpoint.Device?.ObjectId != device.ObjectId)
                throw new InvalidOperationException("The endpoint does not belong to the expected device");
            return device;
        }
    }

    /// <summary>
    /// The queue of the owned zone
    /// </summary>
    /// <param name="key">The key of the device</param>
    /// <returns>The queue</returns>
    /// <exception cref="InvalidOperationException">The zone is not owned or its queue does not belong to it</exception>
    internal Api.Queue RequireOwnedQueue(RoonDeviceKey key)
    {
        lock (this._sync)
        {
            Zone zone = this.RequireOwnedDevice(key, false).Endpoint!.Zone!;
            Api.Queue queue = zone.Queue ?? throw new InvalidOperationException("The owned zone has no queue");
            if (queue.ObjectId == null || queue.Zone?.ObjectId != zone.ObjectId)
                throw new InvalidOperationException("The queue does not belong to the owned zone");
            return queue;
        }
    }

    #endregion
}
