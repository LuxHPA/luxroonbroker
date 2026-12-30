# LuxRoonBroker

A client for the Roon Core's internal protocol, part of [Lux High Precision Audio](https://luxhpa.github.io). When the
music server is Roon, LuxDSP uses it to browse the library, to control the queue, playback and volume of each player's
zone, and to set up the Squeezebox or RAAT device that represents the player in Roon. It also contains a RAAT endpoint,
which shows the players of an application to the Core as audio devices.

For downloads and the user guide, see [luxhpa.github.io](https://luxhpa.github.io). The Roon protocol is documented in
[docs/ROON_PROTOCOL.md](docs/ROON_PROTOCOL.md), the endpoint in [docs/RAAT.md](docs/RAAT.md).

## Build

The build requires the .NET 10 SDK. The tests, and an application that hosts the RAAT endpoint, also need a C compiler:
`cc`, or `cl` in a developer shell of Visual Studio on Windows. LuxDSP references the library by relative path, so clone this repository next to
`luxdsp`.

```sh
git clone https://github.com/LuxHPA/luxroonbroker.git
dotnet build luxroonbroker/LuxRoonBroker.slnx -c Release
dotnet test luxroonbroker/LuxRoonBroker.slnx
```

## License

GPL-3.0-or-later, see [LICENSE](LICENSE). The remoting codec is derived from `roon-api-reverse-engineering` by Arthur
Soares, released under the MIT License. Its notice is in
[LICENSE.roon-api-reverse-engineering](LICENSE.roon-api-reverse-engineering). `native/lua` contains Lua 5.3.6 by Lua.org,
PUC-Rio, released under the MIT License. Its notice is at the end of [native/lua/lua.h](native/lua/lua.h).
