# LuxRoonBroker

A client for the Roon Core's internal protocol, part of [Lux High Precision Audio](https://luxhpa.github.io). When the
music server is Roon, LuxDSP uses it to browse the library, to control the queue, playback and volume of each player's
zone, and to set up the Squeezebox device that represents the player in Roon.

For downloads and the user guide, see [luxhpa.github.io](https://luxhpa.github.io). The Roon protocol is documented in
[docs/ROON_PROTOCOL.md](docs/ROON_PROTOCOL.md).

## Build

The build requires the .NET 10 SDK. LuxDSP references the library by relative path, so clone this repository next to
`luxdsp`.

```sh
git clone https://github.com/LuxHPA/luxroonbroker.git
dotnet build luxroonbroker/LuxRoonBroker.slnx -c Release
dotnet test luxroonbroker/LuxRoonBroker.slnx
```

## License

GPL-3.0-or-later, see [LICENSE](LICENSE). The remoting codec is derived from `roon-api-reverse-engineering` by Arthur
Soares, released under the MIT License. Its notice is in
[LICENSE.roon-api-reverse-engineering](LICENSE.roon-api-reverse-engineering).
