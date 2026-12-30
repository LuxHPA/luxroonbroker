// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Diagnostics.Tracing;
using System.Net;
using System.Net.Sockets;

namespace LuxHPA.RoonBroker.Raat;

/// <summary>
/// The settings of an endpoint
/// </summary>
public sealed class RaatEndpointSettings
{
    #region Internal methods

    /// <summary>
    /// Tells the Core from anyone else. A Core on this machine can use any of its addresses, whichever one was given for
    /// it: the endpoint shows itself on every network, and the Core connects to the address it finds there.
    /// </summary>
    /// <param name="address">An IPv4 address</param>
    /// <returns>True for an address of the Core</returns>
    internal bool IsCore(IPAddress address) => address.Equals(this.Core) || (IsLocal(this.Core) && IsLocal(address));

    #endregion

    #region Private methods

    /// <summary>
    /// Tells the addresses of this machine: a socket can only be bound to one of them
    /// </summary>
    /// <param name="address">An IPv4 address</param>
    /// <returns>True for an address of this machine</returns>
    private static bool IsLocal(IPAddress address)
    {
        using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        try
        {
            socket.Bind(new IPEndPoint(address, 0));
            return true;
        }
        catch (SocketException)
        {
            return false;
        }
    }

    #endregion

    #region Properties

    /// <summary>
    /// The IPv4 address of the Core, the only machine the endpoint answers
    /// </summary>
    public required IPAddress Core { get; init; }

    /// <summary>
    /// The identity of the endpoint, the same at every start
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// The identity of the machine, the same at every start. The Core recognizes an enabled device by its id and this
    /// one.
    /// </summary>
    public required Guid MachineId { get; init; }

    /// <summary>
    /// The name of the machine
    /// </summary>
    public required string MachineName { get; init; }

    /// <summary>
    /// The maker the Core shows
    /// </summary>
    public required string Vendor { get; init; }

    /// <summary>
    /// The product the Core shows
    /// </summary>
    public required string Model { get; init; }

    /// <summary>
    /// The version of the product
    /// </summary>
    public required string Version { get; init; }

    /// <summary>
    /// Receives the log, from any thread
    /// </summary>
    public required Action<EventLevel, string> Log { get; init; }

    /// <summary>
    /// The local address of the servers
    /// </summary>
    internal IPAddress Address { get; init; } = IPAddress.Any;

    /// <summary>
    /// Where the discovery listens and announces, null for the group and the port of the protocol on every network
    /// </summary>
    internal (IPEndPoint Local, IPEndPoint Announce)? Discovery { get; init; }

    #endregion
}
