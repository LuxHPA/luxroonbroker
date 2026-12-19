# LuxRoonBroker

A client of the internal protocol of the Roon Core, part of [Lux High Precision Audio](https://luxhpa.github.io). LuxDSP uses it when
the music server is Roon: for the library, the queue, the transport and the volume of each player's zone, and to set
up the Squeezebox device the player appears as.

To download, install and use Lux, see [luxhpa.github.io](https://luxhpa.github.io). What the library knows of the
Roon protocol is in [docs/ROON_PROTOCOL.md](docs/ROON_PROTOCOL.md).

## Build

The library stands alone and needs the .NET 10 SDK. LuxDSP references it by relative path, from a clone next to
`luxdsp`.

```sh
git clone https://github.com/LuxHPA/luxroonbroker.git
dotnet build luxroonbroker/LuxRoonBroker.slnx -c Release
dotnet test luxroonbroker/LuxRoonBroker.slnx
```

## License

GPL-3.0-or-later, see [LICENSE](LICENSE). The remoting codec derives from `roon-api-reverse-engineering` by Arthur
Soares, under the MIT license; its notice is in
[LICENSE.roon-api-reverse-engineering](LICENSE.roon-api-reverse-engineering).
