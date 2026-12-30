// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.RoonBroker.Raat;

/// <summary>
/// A RAAT endpoint: the players of this machine as audio devices of one Core
/// </summary>
/// <remarks>The process needs the native library of <c>native/LuxRaat.targets</c></remarks>
public sealed class RaatEndpoint : IDisposable
{
    #region Constants

    /// <summary>
    /// The version of the protocol library whose behavior the endpoint has
    /// </summary>
    internal const string RaatVersion = "1.1.38";

    #endregion

    #region Fields

    /// <summary>
    /// The server that lists the devices
    /// </summary>
    private readonly RaatManager _manager;

    /// <summary>
    /// Makes the server known to the Core
    /// </summary>
    private readonly RaatDiscovery _discovery;

    #endregion

    #region Constructor

    /// <summary>
    /// Starts an endpoint without players
    /// </summary>
    /// <param name="settings">The settings</param>
    /// <exception cref="System.Net.Sockets.SocketException">A port is not available</exception>
    public RaatEndpoint(RaatEndpointSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        this._discovery = new RaatDiscovery(settings);
        try
        {
            this._manager = new RaatManager(settings, this._discovery.OnConnected);
        }
        catch
        {
            this._discovery.Dispose();
            throw;
        }
        this._discovery.Start(this._manager.Port);
    }

    #endregion

    #region Public methods

    /// <summary>
    /// Shows a player to the Core
    /// </summary>
    /// <param name="player">The player</param>
    /// <exception cref="ArgumentException">A player with this id is already there</exception>
    public void Add(IRaatPlayer player) => this._manager.Add(player);

    /// <summary>
    /// Takes a player away from the Core
    /// </summary>
    /// <param name="player">The player</param>
    public void Remove(IRaatPlayer player) => this._manager.Remove(player);

    /// <summary>
    /// Closes the connections of the Core and the servers
    /// </summary>
    public void Dispose()
    {
        this._discovery.Dispose();
        this._manager.Dispose();
    }

    #endregion
}
