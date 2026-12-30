# The RAAT endpoint

`RaatEndpoint` (`LuxHPA.RoonBroker.Raat`) shows players to one Roon Core as audio devices. An application implements
`IRaatPlayer` for each player and adds it to the endpoint; the Core then sends the audio to the application, which
plays it.

The endpoint provides four layers: discovery, a manager, a server for each device, and the environment of the scripts
the Core sends. The scripts hold the session logic: setup, stream, start, stop, volume. Their protocol belongs to the
Core and may change with its version.

## Discovery: SOOD, UDP 9003

The datagrams are those of [ROON_PROTOCOL.md](ROON_PROTOCOL.md). The service id of the endpoints is
`d7634b85-8190-470f-aa51-6cb5538dc1b9`.

- The Core sends a query with `service_id` to the group 239.255.90.90 and in broadcast, when it starts and 5 seconds
  later. `_replyaddr` and `_replyport`, when present, name who asked.
- The endpoint answers with `_tid` of the query, `unique_id`, `machine_id`, `machine_name`, `os_version`, `vendor`,
  `model`, `tcp_port` (the manager), `raat_version`, `protocol_version`, `config_version` and `is_dev`.
- An announce is a query with the properties of the answer. The endpoint sends it while the Core is not connected,
  after 1, 2, 4 seconds and so on up to every 15 minutes, and begins again when the Core disconnects, when it queries
  and when the network changes.

The Core recognizes an enabled device by the id of the device, `unique_id` and `machine_id`. The application keeps them
the same across starts, and gives each installation its own `unique_id` and `machine_id`. How the Core lists the devices
is in [ROON_PROTOCOL.md](ROON_PROTOCOL.md#the-device-of-a-player).

## Frames

The manager and the device servers use the same frames over TCP: the whole length and the type, big-endian 32-bit, then
at most 4 MiB of body.

| Type | Meaning | Body |
|---|---|---|
| `0x80000001` | request | id (32-bit), JSON with `request` |
| `0x80000002` | response | id, 1 byte that is 1 for the final response, JSON with `status` |
| `0x80000003` | keepalive | empty |
| `0x80000004` | begin keepalives | interval and longest silence, 32-bit milliseconds |
| `0x80000005` | end keepalives | empty |
| below `0x80000000` | message of the scripts | theirs |

A request with the id `0xFFFFFFFF` gets no response.

## Manager: TCP 9200 to 9250

| Request | Effect |
|---|---|
| `enumerate_devices` | the devices, then `DeviceAdded`, `DeviceRemoved` and `DeviceChanged` on the same request |
| `enable_device` | opens the server of the device; `DeviceChanged` gives its port. It stays open after the connection closes |
| `disable_device`, `cancel_enumerate_devices` | ends the request of that `subscription_id` with `Canceled` |
| `get_device_config`, `set_device_config` | the configuration the Core stores in the endpoint, which the player keeps |
| `retry_device`, `refresh` | opens the server again; no effect |

`external_config.is_private` of the configuration makes the zone private. The Core gives the zone the machine of the
endpoint: the Roon apps on other machines hide it, the other clients see it, and the Core does not group it. The zone
takes the value when the Core creates it, so a change, from `RaatEndpoint.SetPrivate` or from the Core, takes an enabled
device away and shows it again, which stops its playback; the Core enables it again on its own.

## Sessions

Each connection to a device is a session with a Lua state and a thread of its own. The Core sends its scripts with
`load_script`: one with a `module` name is kept for `require`, the others run. The session ends when the connection
closes, when a script fails outside `load_script`, or when it calls `os.exit`.

`Raat/Bootstrap.lua` builds what the scripts use: `raat`, `buffer`, `stream`, `codec` and `uv`, the part of `luv` for TCP,
UDP and timers. Everything goes through one host function, served by `RaatSession`.

One session at a time has the output of a player. A setup from another session takes it over, and the first one is told
that the output is lost.

- **Clock.** It counts the nanoseconds the output has been set up and goes on at the next setup. The Core reads it over
  UDP together with the output delay, paces the audio with it, and starts the playback at least that delay ahead.
- **Stream.** The Core sends about 5 seconds ahead. `RaatStream` holds what the script asks for, 20 seconds. Samples
  already read stay until newer ones need their place, because a resume starts from the sample heard at the stop. The
  scripts do not tell the player where the audio ends: `Holds` says whether a sample has arrived, and the player gives
  silence for one that has not when it must be heard. `Revision` changes when the Core replaces samples.
- **DSD.** A byte holds 8 samples of one channel, the first in the most significant bit; the bytes of the channels
  alternate. Positions, counts and rates are in samples of one channel. Without conversions in the Core, the bytes are
  those of the file, compared at DSD64 and DSD128. Silence is the byte `0x69`. The Core can resume from a sample inside a
  byte; the player gets the first sample of that byte.
- **Pause before the first sample.** The Core then resumes from a negative sample. The player gets sample 0, with its
  instant moved forward by the difference.
- **Volume.** From 0 to 100, in steps of 1. The Core takes the volume and the mute the device holds when it connects,
  so the player keeps them across starts.

## What the scripts cannot do

The scripts come from the network without a signature. The endpoint accepts connections from the address of the Core
alone, or from any address of this machine when the Core runs on it, and confines the scripts:

- no files, processes, environment, native modules or debug interface: those libraries are not in the build;
- no precompiled chunks, which Lua does not verify;
- sockets on free ports that exchange data with the Core alone, 64 handles at most;
- 32 MiB of memory, 256 MiB of streams (20 seconds of stereo DSD1024 take 216), 100 million instructions for each event.

A script that exceeds a limit gets an error or loses its session; the other sessions and the process go on.

The instruction limit does not see the inside of a C function of Lua. A search with a pattern made to be slow can keep
the thread of its session busy; the other sessions go on.

## The native library

`native/luxraat.c` holds the Lua state and lets no Lua error reach managed code. `native/lua` holds the sources of
Lua 5.3.6 as published, without the two command-line programs. The project of the application imports
`native/LuxRaat.targets`, which compiles the library for the runtime identifier of the build and copies it to the output.

| Target | Compiler |
|---|---|
| The system and processor of the host | `cc` |
| macOS, both processors | `cc` on any Mac |
| Linux, the other processor | `aarch64-linux-gnu-gcc` or `x86_64-linux-gnu-gcc`, the cross compilers of Debian |
| Windows | `cl` in the Visual Studio developer shell for that processor |

Any other combination stops the build.
