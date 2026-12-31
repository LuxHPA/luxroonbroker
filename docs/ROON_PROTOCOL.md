# Roon internal protocol

The protocol of the Roon apps with the Roon Core, reverse-engineered, as LuxRoonBroker speaks it. The library
implements only what LuxDSP needs. The codec derives from `roon-api-reverse-engineering` (MIT, see
[LICENSE.roon-api-reverse-engineering](../LICENSE.roon-api-reverse-engineering)).

## Discovery: SOOD, UDP 9003

`RoonDiscovery.QueryAsync` sends one SOOD query to UDP 9003 of a known IPv4 unicast address and waits for the
answer.

A datagram is `SOOD`, the byte 2, then `Q` (query) or `R` (answer), then properties: a name after a one-byte length,
a value after a big-endian 16-bit length, `0xFFFF` for null.

- The query carries `query_service_id` = `00720724-5143-4a9b-abac-0e50cba674bb` (the Core) and `_tid`, a new
  transaction id.
- An answer counts when `service_id` is the Core's, `_tid` (if present) echoes the query, `unique_id` is a GUID and
  `http_port` a port. It gives `RoonCoreInfo`: the broker id of the Core (`unique_id`), `name`, `display_version`
  and the HTTP port that serves the images.

## Session: TCP 9332

`RoonSession.ConnectAsync`:

1. Broker hello: `ROON 01 04`, the Core broker id, a new client broker id (GUIDs in .NET byte order). The Core
   answers `ROON 01 80`.
2. Session: `ROON 01 02`. The Core answers 22 bytes starting `ROON 01 82`.
3. Connect request: the serialized `Sooloos.Msg.DistributedBroker.ConnectRequest` that the installed Roon client
   sends, with the new client broker id written in (`RoonSession.ConnectRequest`). It carries that client's name,
   protocol version and hash, and the branch `production`.
4. Root: request 2 with the id of the root service; the answer is a status and the root object id, retained for the
   whole session.

The library sends no token or other credential: the session rests on the broker id from SOOD and the connect request.

Object, method and type ids belong to one session. A closed session is not resumed: the caller connects again.

## Frames

A frame is a header byte, a request id when either high bit is set, the body length, the body. The request id and
the length are flex integers.

| Header bits | Meaning |
|---|---|
| `0x80` | response |
| `0x40` | request: carries an id and expects a response; response: final part |
| `0x3F` | command |

A response may come in several parts; the session joins them until the final part. A body above 64 MiB closes the
session.

| Client → Core | Body |
|---|---|
| 1 ping | any bytes; the Core echoes them |
| 2 root service | the service id |
| 3 call | object id, method id, arguments |
| 4 `GCOBJS` | count, then the object ids to release; empty acknowledgement |
| 5 define type | type id, full name, member count, then each member name and encoding |
| 6 declare method | method id, full signature |

| Core → client | Meaning |
|---|---|
| 1 | ping; answered with its own body when it has a request id |
| 2 | event occurrence |
| 3, 5 | complete state of an object |
| 4 | declaration of an object, without state |
| 7 | type definition (`DEFTYPE`) |
| 8 | event definition: id and full name |
| 6, 9 | end of a change batch; answered with an empty body when it has a request id |

Commands 2–5, 7 and 8 gather into a batch applied at its end. Each batch increments `Version`;
`WaitForChangeAsync` returns when it moves. Any other command closes the session.

A method is declared on its first call, ids from 1, under the same send lock as that call. An outbound type is
defined once per session.

## Calls

A call reply starts with a status string: null, empty or `Success` is success; anything else throws
`RoonCallException`. A call once sent is waited for until the Core answers and pushes the objects of its result, even
when its caller cancels it, so that the session claims those objects and releases them. A call without an answer within
60 seconds, a ping or a collection past its deadline, or a failed write closes the session: the Core may already hold
objects for it, and closing releases them.

Some methods of the Core never reply. The library sends them without request id and waits for their effect in the
pushed state.

## Values

| Primitive | Wire |
|---|---|
| flex integer | base-128 groups, most significant first, high bit on all but the last; ≤ 5 bytes for 32 bits, ≤ 10 for 64. Signed values use their unsigned bit pattern |
| bool | one byte, nonzero is true |
| GUID | 16 bytes, .NET order |
| double, float | little-endian IEEE 754 |
| string, byte array | flex length, −1 for null, then the bytes (UTF-8 for strings) |

The 25 member encodings of a type:

| Encoding | Wire |
|---|---|
| `Int`, `Enum`, `Long` | flex integer |
| `Bool`, `Guid`, `Double`, `Float` | as above |
| `Char` | flex integer of the UTF-16 unit |
| `DateTime` | flex integer of the .NET binary date |
| `Sooid`, `ByteArray` | byte array |
| `String` | string |
| `Message` | length and bytes; length 0 is null |
| `LengthPrefixed` | length and bytes; a list inside is a count, then one value per element |
| `Object` | 0 null; 1 inline value: type id, length, members; any other value: reference to that object id |
| `NullableX` | encoding of `X` + 10: presence bool, then the value. `NullableBool` is one byte 0, 1 or 2 (null); `NullableSooid` is a byte array |

Members of an object or inline value are written as index (from 1) and value, ended by index 0. An omitted member is
the .NET default of a scalar, or null. A partial date (`NullDate`) is a `LengthPrefixed` member holding one flex
integer: `year << 16 | month << 8 | day`, 0 for none.

## Object graph

The session keeps every type, event and object the Core pushes. A type id redefined differently, an object that
changes type or a malformed value closes the session. An object declared with command 4 is unloaded until its state
arrives; a state carries all members. Lists arrive as `DataList`, dictionaries as `DataDictionary`, a page of a
streaming service as `PartialList`.

The catalog in `Api/` reads the current state at each property access. A call result whose inline values use a type
not yet defined waits for the batch that defines it.

The Core keeps every object pushed to the session until the session releases it. The library retains the root
service, the objects reachable from each open `RoonResult<T>`, and the elements of a virtual query page while it is
read. `CollectAsync` releases everything else with `GCOBJS`, only between batches; a failed collection closes the
session.

## Queries

- **Live query** (`RoonQuery<T>`): count and all items, kept current by the Core. Disposing calls `Dispose()` on it
  without reply.
- **Virtual query** (`RoonVirtualQuery<T>`): live count, items by page (`VirtualQueryParameters.PageSize`).
  `RetainPage` makes the Core announce the page with a `…::Page` event and push its elements; `ReleasePage`, which
  never replies, lets it go. `AlphaNavNextChars` and `AlphaNavIndexOf` serve alphabetical navigation.

## Calls the library makes

Reply: **yes** waits for the reply; **no** sends without request id.

| Area | Target | Methods | Reply |
|---|---|---|---|
| library | `Library` | `GetAlbum`, `GetAlbumLite`, `GetTrackLite`, `GetPerformerLite`, `GetExtendedTrackInfo`, `GetOneBoxSimilarAlbums`, `GenreQuery`, `Virtual{Album,Track,Performer,History}Query` | yes |
| | `Playlists`, `Playlist` | `GetPlaylist`, `GetItems` | yes |
| | `Radio` | `ChannelQuery`, `GetChannel` | yes |
| | `Qobuz`, `Tidal` | `GetPerformerMainAlbumLites`, `GetGenres` (Qobuz), the paged `PartialList` lists (`GetFavoriteAlbums`, `GetNewAlbums`, `GetTopAlbums`…) | yes |
| playlist edits | `Playlists` | `CreatePlaylist`, `CreatePlaylistFromZone`, `Rename`, `Delete`, `MoveItem`, `InsertTracks`, `InsertAlbums`, `InsertPerformers` | yes |
| | `Playlists` | `RemoveItems` | no |
| queries | the query | `RetainPage`, `AlphaNavNextChars`, `AlphaNavIndexOf` | yes |
| | the query | `ReleasePage`, `Dispose` | no |
| zone | `Zone` | `Play`, `Pause`, `Stop`, `Next`, `Previous`, `SetShuffle`, `SetLoop`, `SetAutoSwim` | no |
| | `Zone` | `Seek` | yes |
| | `Endpoint` | `SetVolume(int)`, `IncrementVolume(int)`, `SetMute` | no |
| | `Endpoint` | `SetVolumeDouble`, `IncrementVolumeDouble` | yes |
| | `Queue` | `ItemsQuery`, `MoveItems` | yes |
| | `Queue` | `PlayFromHere`, `RemoveItems`, `RemoveAll` | no |
| | `Transport` | `PlayTrack`, `PlayAlbum`, `PlayPerformer`, `PlayChannel`, `PlayPlaylist`, `PlaySwim`, `PlayAlbumQuery` | yes |
| device | `SqueezeboxAudioDevice` | `SetDsdStrategy`, `SetMaxSampleRateMultiplier`, `SetDisableVolume`, `SetResyncDelay`, `SetUseFlacCompression` | no |
| | `SqueezeboxAudioDevice`, `RaatServerAudioDevice` | `Enable` | no |
| | `Zone` | `SetName` | no |
| | `AudioDeviceCommonConfig` | `GetConfigInfo`, `EditConfig` | yes |

Playlist edits go out only for a playlist the Core marks writable, and only with items of that playlist. Queue edits
go out only to the owned queue, and only with items its live query still lists right before sending; a position names
the item at that place in the query. Clearing the queue removes with `RemoveItems` every item but the one at
`CurrentItemIndex`, all of them without a current item, and goes out only while the current item is still the one read.
`RemoveAll` empties the owned queue, the current item too. The volume method
and units follow the endpoint's volume control.

## The device of a player

A Lux player reaches Roon as a Squeezebox or as a device of a [RAAT endpoint](RAAT.md). A `RoonDeviceKey` names it by
what the player tells the Core:

| Key | List in `Transport` | Match |
|---|---|---|
| `RoonSqueezeboxKey` | `SqueezeboxAudioDevices` | `MacAddress` is the MAC of the SlimProto `HELO` |
| `RoonRaatKey` | `RaatServers`, one for each endpoint, then its `Devices` | `RaatServer.MachineId` is the `machine_id` announced, `RaatServerAudioDevice.LocalUniqueId` the `device_id` |

A disabled device is in its list with `IsEnabled` false and no `Endpoint`. The `GlobalUniqueId` of a RAAT device is the
MD5 of `<unique_id>::<device_id>` as a GUID, and its `EndpointId` is `1701` followed by those bytes. A
`RaatServerAudioDevice` leaves `RaatServers` when its endpoint disconnects.

`ResolveDevice` finds the device, then its endpoint and zone; the zone is exclusive when it holds this endpoint alone.
Two devices with one key are an error.

`EnableDeviceWithDefaultsAsync` enables a disabled device; an enabled one is returned as it is. It sends no
playback command.

1. **Device defaults**, for a Squeezebox alone, each only where the Core offers it among its choices: DSD as DoP,
   sample rate multiplier 4 (PCM to 192 kHz) when the device reaches 192 kHz, volume control on, resync delay 0, FLAC
   compression off. Each setter has no reply; the library waits until the pushed state shows the value, then checks
   them all.
2. **Enable.** The Core never completes the callback of `Enable`; the library waits for the endpoint and an exclusive
   zone in the pushed state.
3. **Name.** An endpoint enabled without a name gets the caller's name, trimmed, through `Zone::SetName(string)`, as
   the Roon app asks for one at enable. It has no reply; the library waits for the name. The Core keeps the name
   across a disable, and a name it gives back stays.
4. **Common configuration**, on the enabled device only, where offered: MQA capabilities `none`, Core MQA decoder off,
   output mixing `downmix_only`, external volume control cleared. One `EditConfig` carries the changes; a second
   `GetConfigInfo` verifies them.

`OwnedZone` controls the zone of a device the session owns: enabled, in an exclusive zone, with an endpoint that
names it. Each command checks, right before it is sent, that the target is still the owned one.
