// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Net;
using System.Net.Sockets;

namespace LuxHPA.RoonBroker.Raat;

/// <summary>
/// Accepts the TCP connections of one Core and closes those of anyone else
/// </summary>
internal static class CoreListener
{
    #region Internal methods

    /// <summary>
    /// Opens a listener
    /// </summary>
    /// <param name="address">The local address</param>
    /// <param name="ports">The ports to try in order, 0 for any</param>
    /// <returns>The listening socket</returns>
    /// <exception cref="SocketException">No port is free</exception>
    internal static Socket Open(IPAddress address, IEnumerable<int> ports)
    {
        SocketException? failure = null;
        foreach (int port in ports)
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                socket.Bind(new IPEndPoint(address, port));
                socket.Listen();
                return socket;
            }
            catch (SocketException exception)
            {
                socket.Dispose();
                failure = exception;
            }
        }
        throw failure ?? new SocketException((int)SocketError.AddressNotAvailable);
    }

    /// <summary>
    /// Accepts connections until the listener is closed
    /// </summary>
    /// <param name="listener">The listening socket</param>
    /// <param name="isCore">Tells the addresses of the Core</param>
    /// <param name="accepted">Takes each connection of the Core; the next one waits for it</param>
    /// <returns>The task that completes when the listener is closed</returns>
    internal static async Task RunAsync(Socket listener, Func<IPAddress, bool> isCore, Func<Socket, Task> accepted)
    {
        while (true)
        {
            Socket socket;
            try
            {
                socket = await listener.AcceptAsync();
            }
            catch (Exception exception) when (exception is ObjectDisposedException or SocketException { SocketErrorCode: SocketError.OperationAborted or SocketError.InvalidArgument })
            {
                return;
            }
            catch (SocketException)
            {
                // The client left before it was accepted
                continue;
            }
            if (!isCore(((IPEndPoint)socket.RemoteEndPoint!).Address))
            {
                socket.Dispose();
                continue;
            }
            socket.NoDelay = true;
            await accepted(socket);
        }
    }

    #endregion
}
