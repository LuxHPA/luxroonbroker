// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Net;
using System.Net.Sockets;

namespace LuxHPA.RoonBroker.Raat;

/// <summary>
/// The sockets and timers of the scripts of a session. The sockets have free ports and exchange data with the Core
/// alone.
/// </summary>
/// <param name="address">The local address of the sockets</param>
/// <param name="isCore">Tells the addresses of the Core</param>
/// <param name="dispatch">Delivers an event to the scripts; its result completes with false when the session is over</param>
/// <remarks>The functions run on the thread of the session</remarks>
internal sealed class ScriptHandles(IPAddress address, Func<IPAddress, bool> isCore, Func<object?[], Task<bool>> dispatch) : IDisposable
{
    #region Constants

    /// <summary>
    /// The most handles open at a time. The scripts of the Core use about ten.
    /// </summary>
    private const int MaxHandles = 64;

    /// <summary>
    /// The longest piece of a TCP stream passed to the scripts, and the longest datagram
    /// </summary>
    private const int MaxReadLength = 64 * 1024;

    #endregion

    #region Static fields

    /// <summary>
    /// The result of a function of luv that succeeded
    /// </summary>
    private static readonly object?[] s_success = [0L];

    #endregion

    #region Fields

    /// <summary>
    /// The open handles
    /// </summary>
    private readonly Dictionary<long, Handle> _handles = new Dictionary<long, Handle>();

    /// <summary>
    /// The id of the last handle
    /// </summary>
    private long _lastId;

    #endregion

    #region Public methods

    /// <summary>
    /// Closes every handle
    /// </summary>
    public void Dispose()
    {
        foreach (Handle handle in this._handles.Values)
            handle.Dispose();
        this._handles.Clear();
    }

    #endregion

    #region Internal methods

    /// <summary>
    /// Serves a call of the scripts
    /// </summary>
    /// <param name="function">The name of the function</param>
    /// <param name="arguments">Its arguments, the name first</param>
    /// <returns>The results, as luv returns them; null for a function that is not of this class</returns>
    internal object?[]? Call(string function, LuaArguments arguments)
    {
        try
        {
            switch (function)
            {
                case "handle_new":
                    return [this.Open(arguments.String(1))];
                case "handle_close":
                    if (this._handles.Remove(arguments.Integer(1), out Handle? closed))
                        closed.Dispose();
                    return [];
                case "handle_bind":
                    if (arguments.Integer(3) != 0)
                        throw new SocketException((int)SocketError.AccessDenied);
                    this.Socket(arguments).Bind(new IPEndPoint(address, 0));
                    return s_success;
                case "handle_address":
                    IPEndPoint local = (IPEndPoint)this.Socket(arguments).LocalEndPoint!;
                    return [local.Address.ToString(), local.Port];
                case "tcp_listen":
                    this.Listen(arguments.Integer(1), arguments.Int32(2));
                    return s_success;
                case "tcp_accept":
                    Handle listener = this.Find(arguments.Integer(1));
                    this.Find(arguments.Integer(2)).Socket = listener.Accepted ?? throw new SocketException((int)SocketError.WouldBlock);
                    listener.Accepted = null;
                    return s_success;
                case "tcp_read":
                    _ = this.ReadAsync(arguments.Integer(1), this.Socket(arguments));
                    return s_success;
                case "udp_send":
                    IPEndPoint target = new IPEndPoint(IPAddress.Parse(arguments.String(3)), arguments.Int32(4));
                    if (!isCore(target.Address))
                        throw new SocketException((int)SocketError.AccessDenied);
                    this.Socket(arguments).SendTo(arguments.Bytes(2), target);
                    return s_success;
                case "udp_receive":
                    this.Receive(arguments.Integer(1), arguments.Boolean(2));
                    return s_success;
                case "timer_start":
                    this.StartTimer(arguments.Integer(1), arguments.Integer(2), arguments.Integer(3));
                    return s_success;
                case "timer_stop":
                    this.Find(arguments.Integer(1)).StopTimer();
                    return s_success;
                default:
                    return null;
            }
        }
        catch (SocketException exception)
        {
            string name = exception.SocketErrorCode.ToString();
            return [null, $"{name}: {exception.Message}", name];
        }
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Opens a handle
    /// </summary>
    /// <param name="kind"><c>tcp</c>, <c>udp</c> or <c>timer</c></param>
    /// <returns>The id of the handle</returns>
    private long Open(string kind)
    {
        if (this._handles.Count >= MaxHandles)
            throw new InvalidOperationException("Too many open handles");
        this._handles[++this._lastId] = new Handle
        {
            Socket = kind switch
            {
                "tcp" => new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp),
                "udp" => new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp),
                _ => null
            }
        };
        return this._lastId;
    }

    /// <summary>
    /// Finds an open handle
    /// </summary>
    /// <param name="id">The id of the handle</param>
    /// <returns>The handle</returns>
    private Handle Find(long id) => this._handles.GetValueOrDefault(id) ?? throw new InvalidOperationException("The handle is closed");

    /// <summary>
    /// The socket of the handle in the first argument
    /// </summary>
    /// <param name="arguments">The arguments</param>
    /// <returns>The socket</returns>
    private Socket Socket(LuaArguments arguments) => this.Find(arguments.Integer(1)).Socket ?? throw new InvalidOperationException("The handle is a timer");

    /// <summary>
    /// Listens for connections; the scripts take each one with <c>accept</c> during the event
    /// </summary>
    /// <param name="id">The id of the handle</param>
    /// <param name="backlog">The most connections waiting to be accepted</param>
    private void Listen(long id, int backlog)
    {
        Handle handle = this.Find(id);
        handle.Socket!.Listen(backlog);
        _ = CoreListener.RunAsync(handle.Socket, isCore, async socket =>
        {
            handle.Accepted = socket;
            if (!await dispatch(["connection", id]) || handle.Accepted != null)
                socket.Dispose();
            handle.Accepted = null;
        });
    }

    /// <summary>
    /// Passes a TCP stream to the scripts, reading the next piece when they have taken the last one. The end of the
    /// stream is an event without data.
    /// </summary>
    /// <param name="id">The id of the handle</param>
    /// <param name="socket">The connection</param>
    /// <returns>The task of the loop</returns>
    private async Task ReadAsync(long id, Socket socket)
    {
        byte[] buffer = new byte[MaxReadLength];
        int length;
        do
        {
            try
            {
                length = await socket.ReceiveAsync(buffer);
            }
            catch (Exception exception) when (exception is SocketException or ObjectDisposedException)
            {
                length = 0;
            }
        }
        while (await dispatch(["read", id, length == 0 ? null : buffer.AsSpan(0, length).ToArray()]) && length > 0);
    }

    /// <summary>
    /// Starts or stops passing the datagrams of the Core to the scripts
    /// </summary>
    /// <param name="id">The id of the handle</param>
    /// <param name="isReceiving">True to start</param>
    private void Receive(long id, bool isReceiving)
    {
        Handle handle = this.Find(id);
        handle.IsReceiving = isReceiving;
        if (isReceiving && !handle.HasReceiver)
        {
            handle.HasReceiver = true;
            _ = this.ReceiveAsync(id, handle);
        }
    }

    /// <summary>
    /// Passes the datagrams of the Core to the scripts until the handle closes
    /// </summary>
    /// <param name="id">The id of the handle</param>
    /// <param name="handle">The handle</param>
    /// <returns>The task of the loop</returns>
    private async Task ReceiveAsync(long id, Handle handle)
    {
        byte[] buffer = new byte[MaxReadLength];
        while (true)
            try
            {
                SocketReceiveFromResult result = await handle.Socket!.ReceiveFromAsync(buffer, new IPEndPoint(IPAddress.Any, 0));
                IPEndPoint sender = (IPEndPoint)result.RemoteEndPoint;
                if (handle.IsReceiving && isCore(sender.Address)
                    && !await dispatch(["datagram", id, buffer.AsSpan(0, result.ReceivedBytes).ToArray(), sender.Address.ToString(), sender.Port]))
                    return;
            }
            catch (SocketException exception) when (exception.SocketErrorCode == SocketError.ConnectionReset)
            {
                // Windows reports here that an earlier datagram found no one listening
            }
            catch (Exception exception) when (exception is SocketException or ObjectDisposedException)
            {
                return;
            }
    }

    /// <summary>
    /// Starts a timer, again if it is running
    /// </summary>
    /// <param name="id">The id of the handle</param>
    /// <param name="timeout">The milliseconds to the first event</param>
    /// <param name="period">The milliseconds between the next ones, 0 for one event only</param>
    private void StartTimer(long id, long timeout, long period)
    {
        Handle handle = this.Find(id);
        handle.StopTimer();
        CancellationTokenSource stop = handle.TimerStop = new CancellationTokenSource();
        _ = RunAsync();

        async Task RunAsync()
        {
            try
            {
                await Task.Delay(TimeSpan.FromMilliseconds(Math.Max(0, timeout)), stop.Token);
                if (period <= 0)
                {
                    await dispatch(["timer", id]);
                    return;
                }
                using PeriodicTimer timer = new PeriodicTimer(TimeSpan.FromMilliseconds(period));
                while (!stop.IsCancellationRequested && await dispatch(["timer", id]))
                    await timer.WaitForNextTickAsync(stop.Token);
            }
            catch (OperationCanceledException)
            {
            }
        }
    }

    #endregion

    #region Nested types

    /// <summary>
    /// A socket or a timer
    /// </summary>
    private sealed class Handle : IDisposable
    {
        #region Public methods

        /// <summary>
        /// Closes the handle
        /// </summary>
        public void Dispose()
        {
            this.StopTimer();
            this.Accepted?.Dispose();
            this.Socket?.Dispose();
        }

        #endregion

        #region Internal methods

        /// <summary>
        /// Stops the timer, if it is running
        /// </summary>
        internal void StopTimer() => this.TimerStop?.Cancel();

        #endregion

        #region Properties

        /// <summary>
        /// The socket, null for a timer. An accepted connection replaces the one the handle opened with.
        /// </summary>
        internal Socket? Socket
        {
            get;
            set
            {
                field?.Dispose();
                field = value;
            }
        }

        /// <summary>
        /// The connection a listener is offering to the scripts
        /// </summary>
        internal Socket? Accepted { get; set; }

        /// <summary>
        /// True when the scripts want the datagrams
        /// </summary>
        internal bool IsReceiving { get; set; }

        /// <summary>
        /// True once the loop that reads the datagrams runs
        /// </summary>
        internal bool HasReceiver { get; set; }

        /// <summary>
        /// Stops the timer
        /// </summary>
        internal CancellationTokenSource? TimerStop { get; set; }

        #endregion
    }

    #endregion
}
