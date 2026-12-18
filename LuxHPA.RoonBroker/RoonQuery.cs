// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker;

/// <summary>A retained live query. Ordered updates replace its full item list.</summary>
/// <typeparam name="T">The catalog element type</typeparam>
public sealed class RoonQuery<T> : IAsyncDisposable where T : RoonObject
{
    #region Fields

    /// <summary>
    /// The session of the query
    /// </summary>
    private readonly RoonSession _session;

    /// <summary>
    /// The retained result that holds the remote query
    /// </summary>
    private readonly RoonResult<RoonObject> _result;

    /// <summary>
    /// 1 once disposed
    /// </summary>
    private int _disposed;

    #endregion

    #region Constructor

    /// <summary>
    /// Wraps the result of a call that opened a live query
    /// </summary>
    /// <param name="session">The session of the query</param>
    /// <param name="result">The retained result, a remote reference to the query</param>
    /// <param name="sourceObjectId">The id of the object the query was opened on, when the caller checks it later</param>
    /// <exception cref="InvalidDataException">The result is not a remote reference</exception>
    internal RoonQuery(RoonSession session, RoonResult<RoonObject> result, ulong? sourceObjectId = null)
    {
        if (result.Value?.ObjectId == null)
            throw new InvalidDataException("A query must be a remote reference");
        this._session = session;
        this._result = result;
        this.SourceObjectId = sourceObjectId;
    }

    #endregion

    #region Public methods

    /// <summary>Disposes the remote query before releasing its retained graph</summary>
    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref this._disposed, 1) != 0)
            return;
        await this._session.DisposeQueryAsync(this._result);
    }

    #endregion

    #region Properties

    /// <summary>
    /// The id of the object the query was opened on
    /// </summary>
    internal ulong? SourceObjectId { get; }

    /// <summary>The current query count</summary>
    public int Count
    {
        get
        {
            ObjectDisposedException.ThrowIf(this._disposed != 0, this);
            return (int)this._result.Value!.State.Fields["$count"]!;
        }
    }

    /// <summary>The current ordered items, valid while this query is retained</summary>
    public IReadOnlyList<T> Items
    {
        get
        {
            ObjectDisposedException.ThrowIf(this._disposed != 0, this);
            return (IReadOnlyList<T>)ValueCodec.ConvertValue(this._session, typeof(IReadOnlyList<T>), this._result.Value!.State)!;
        }
    }

    #endregion
}

public sealed partial class RoonSession
{
    #region Internal methods

    /// <summary>
    /// Calls a method that opens a live query and wraps its result; the result is released when it is not a query
    /// </summary>
    /// <typeparam name="T">The catalog type of the items</typeparam>
    /// <param name="target">The target object</param>
    /// <param name="signature">The full signature of the method</param>
    /// <param name="arguments">The arguments</param>
    /// <param name="cancellationToken">Deadline for the call</param>
    /// <returns>The retained query</returns>
    internal async Task<RoonQuery<T>> OpenQueryAsync<T>(RoonObject target, string signature, ArgumentValue[] arguments, CancellationToken cancellationToken) where T : RoonObject
    {
        RoonResult<RoonObject> result = await this.InvokeAsync<RoonObject>(target, signature, arguments, PropertyType.Object, cancellationToken);
        try
        {
            return new RoonQuery<T>(this, result);
        }
        catch
        {
            await result.DisposeAsync();
            throw;
        }
    }

    /// <summary>
    /// Disposes a remote query with a fire-and-forget Dispose call, then releases the result that holds it
    /// </summary>
    /// <param name="result">The retained result, a remote reference to the query</param>
    internal async Task DisposeQueryAsync(RoonResult<RoonObject> result)
    {
        try
        {
            using CancellationTokenSource deadline = new CancellationTokenSource(ReleaseDeadline);
            RoonObject query = result.Value!;
            await this.CallAsync(query.ObjectId!.Value, query.WireName + "::Dispose()", [], false, deadline.Token);
        }
        finally
        {
            await result.DisposeAsync();
        }
    }

    #endregion
}
