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
    /// Reads whether the zone of a player is private
    /// </summary>
    /// <param name="player">The player</param>
    /// <returns>Null when the player is not shown to the Core</returns>
    public bool? IsPrivate(IRaatPlayer player) => this._manager.IsPrivate(player);

    /// <summary>
    /// Makes the zone of a player private or not. The Roon apps hide a private zone, unless they run on the machine of
    /// the endpoint; the Core shows it to the other clients, and does not group it. A change creates the zone of an
    /// enabled player again, which stops its playback.
    /// </summary>
    /// <param name="player">The player</param>
    /// <param name="isPrivate">True to make it private</param>
    /// <returns>False when the player is not shown to the Core</returns>
    public bool SetPrivate(IRaatPlayer player, bool isPrivate) => this._manager.SetPrivate(player, isPrivate);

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
