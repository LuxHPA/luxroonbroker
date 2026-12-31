// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker;

/// <summary>
/// A retained virtual query of the Core: its count is live, its items are read by pages that are retained only while
/// they are read. Dispose it to let the Core drop the query and to release its objects.
/// </summary>
/// <typeparam name="T">The catalog type of the items</typeparam>
public sealed class RoonVirtualQuery<T> : IAsyncDisposable where T : RoonObject
{
    #region Constants

    /// <summary>
    /// The type of the prefix of the alphabetical navigation: one list of accepted characters per position
    /// </summary>
    private const string NavigationPrefix = "System.Collections.Generic.IList<System.Collections.Generic.IList<char>>";

    #endregion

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
    /// The number of items in a page
    /// </summary>
    private readonly int _pageSize;

    /// <summary>
    /// 1 once disposed
    /// </summary>
    private int _disposed;

    #endregion

    #region Constructor

    /// <summary>
    /// Wraps the result of a call that opened a virtual query
    /// </summary>
    /// <param name="session">The session of the query</param>
    /// <param name="result">The retained result, a remote reference to the query</param>
    /// <param name="pageSize">The number of items in a page</param>
    /// <exception cref="InvalidDataException">The result is not a remote reference</exception>
    internal RoonVirtualQuery(RoonSession session, RoonResult<RoonObject> result, int pageSize)
    {
        if (result.Value?.ObjectId == null)
            throw new InvalidDataException("A virtual query must be a remote reference");
        this._session = session;
        this._result = result;
        this._pageSize = pageSize;
    }

    #endregion

    #region Public methods

    /// <summary>
    /// Reads the items from <paramref name="offset"/>: retains the pages that hold them, projects each item while
    /// its page is held, then releases the pages and the objects only they reached
    /// </summary>
    /// <typeparam name="TOut">The projection of an item</typeparam>
    /// <param name="offset">The index of the first item</param>
    /// <param name="count">Most items returned</param>
    /// <param name="project">Reads what the caller keeps of an item; the item is not valid after it returns</param>
    /// <param name="cancellationToken">Deadline for the read; a failed read closes the session</param>
    /// <returns>The projected items, in the order of the query</returns>
    public async Task<IReadOnlyList<TOut>> ReadAsync<TOut>(int offset, int count, Func<T, TOut> project, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ArgumentNullException.ThrowIfNull(project);
        int end = Math.Min(this.Count, offset + Math.Min(count, int.MaxValue - offset));
        List<TOut> items = new List<TOut>(Math.Max(0, end - offset));
        if (end <= offset)
            return items;

        RoonObject query = this._result.Value!;
        for (int page = offset / this._pageSize; page <= (end - 1) / this._pageSize; page++)
        {
            ulong[] elements = await this._session.RetainPageAsync(query, page, cancellationToken);
            try
            {
                int first = page * this._pageSize;
                for (int index = Math.Max(offset, first); index < Math.Min(end, first + elements.Length); index++)
                    items.Add(project(this._session.ElementData<T>(elements[index - first])));
            }
            finally
            {
                await this._session.ReleasePageAsync(query, page);
            }
        }
        using CancellationTokenSource deadline = new CancellationTokenSource(RoonSession.ReleaseDeadline);
        await this._session.CollectAsync(deadline.Token);
        return items;
    }

    /// <summary>The distinct first characters of the navigation keys of the items, in the order of the characters</summary>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The characters, as the Core folds them</returns>
    public async Task<IReadOnlyList<char>> FirstCharactersAsync(CancellationToken cancellationToken)
    {
        ObjectDisposedException.ThrowIf(this._disposed != 0, this);
        RoonObject query = this._result.Value!;
        // An empty prefix asks for the histogram of the first characters; each item is an inline HistogramItem<char>
        await using RoonResult<object?[]> histogram = await this._session.InvokeAsync<object?[]>(query,
            query.WireName + "::AlphaNavNextChars(" + NavigationPrefix + ", "
                + "Base.ResultCallback<System.Collections.Generic.IList<Sooloos.Broker.Api.HistogramItem<char>>>)",
            [new ArgumentValue(PropertyType.LengthPrefixed, Array.Empty<char[]>(), NavigationPrefix)],
            PropertyType.LengthPrefixed, cancellationToken);
        object?[] entries = histogram.Value!;
        char[] characters = new char[entries.Length];
        for (int i = 0; i < entries.Length; i++)
        {
            ObjectValue entry = (ObjectValue)entries[i]!;
            characters[i] = (char)entry.Fields.Single(field => field.Key.EndsWith("::Value", StringComparison.Ordinal)).Value!;
        }
        return characters;
    }

    /// <summary>
    /// The index of the first item whose navigation key starts with <paramref name="character"/>, in the order of the
    /// query; the key skips the leading articles and punctuation the order skips
    /// </summary>
    /// <param name="character">A first character as <see cref="FirstCharactersAsync"/> gives it</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The index the Core answers</returns>
    public async Task<int> IndexOfFirstCharacterAsync(char character, CancellationToken cancellationToken)
    {
        ObjectDisposedException.ThrowIf(this._disposed != 0, this);
        RoonObject query = this._result.Value!;
        // The prefix is one position that accepts the one character
        await using RoonResult<int> index = await this._session.InvokeAsync<int>(query,
            query.WireName + "::AlphaNavIndexOf(" + NavigationPrefix + ", Base.ResultCallback<int>)",
            [new ArgumentValue(PropertyType.LengthPrefixed, new[] { new[] { character } }, NavigationPrefix)],
            PropertyType.Int, cancellationToken);
        return index.Value;
    }

    /// <summary>Disposes the remote query, then releases its retained graph</summary>
    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref this._disposed, 1) != 0)
            return;
        await this._session.DisposeQueryAsync(this._result);
    }

    #endregion

    #region Properties

    /// <summary>The number of items the query matches now</summary>
    public int Count
    {
        get
        {
            ObjectDisposedException.ThrowIf(this._disposed != 0, this);
            return this._result.Value!.Read<int>("Count");
        }
    }

    #endregion
}

public sealed partial class RoonSession
{
    #region Internal methods

    /// <summary>
    /// Calls a method that opens a virtual query with the parameters of its pages, and wraps its result; the result is
    /// released when it is not a query
    /// </summary>
    /// <typeparam name="T">The catalog type of the items</typeparam>
    /// <param name="target">The target object</param>
    /// <param name="signature">The full signature of the method</param>
    /// <param name="arguments">The arguments before the parameters of the pages</param>
    /// <param name="pageSize">The number of items in a page</param>
    /// <param name="cancellationToken">Deadline for the call</param>
    /// <returns>The retained query</returns>
    internal async Task<RoonVirtualQuery<T>> OpenVirtualQueryAsync<T>(RoonObject target, string signature, ArgumentValue[] arguments,
        int pageSize, CancellationToken cancellationToken) where T : RoonObject
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        RoonResult<RoonObject> result = await this.InvokeAsync<RoonObject>(target, signature,
            [.. arguments, new ArgumentValue(PropertyType.Object, new Api.VirtualQueryParameters { PageSize = pageSize }, "Sooloos.Broker.Api.VirtualQueryParameters")],
            PropertyType.Object, cancellationToken);
        try
        {
            return new RoonVirtualQuery<T>(this, result, pageSize);
        }
        catch
        {
            await result.DisposeAsync();
            throw;
        }
    }

    /// <summary>
    /// Retains a page of a virtual query and waits until the Core announced its elements and pushed them with their data.
    /// Like a call result, the page is claimed under the lifetime gate: a collection running meanwhile would release the
    /// objects the Core pushes again for the page, already known from another result, while the page claims them.
    /// </summary>
    /// <param name="query">The virtual query</param>
    /// <param name="page">The number of the page</param>
    /// <param name="cancellationToken">
    /// Deadline for asking for the page, which is then waited for within <see cref="AnswerDeadline"/>
    /// </param>
    /// <returns>The ids of the elements of the page</returns>
    internal async Task<ulong[]> RetainPageAsync(RoonObject query, int page, CancellationToken cancellationToken)
    {
        PageKey key = new PageKey(query.ObjectId!.Value, page);
        await this._lifetime.WaitAsync(cancellationToken);
        try
        {
            long version;
            lock (this._sync)
            {
                this._graph.Pages.Remove(key);
                version = this._version;
            }
            await this.CallAsync(key.Query, query.WireName + "::RetainPage(int, Base.ResultCallback)", new WireWriter().Int32(page).ToArray(), true, cancellationToken);
            using CancellationTokenSource pushes = new CancellationTokenSource(AnswerDeadline);
            while (true)
            {
                lock (this._sync)
                {
                    this.ThrowIfClosed();
                    if (this._graph.Pages.TryGetValue(key, out ulong[]? elements) && this.IsPageLoaded(elements))
                        return elements;
                }
                version = await this.WaitForChangeAsync(version, pushes.Token);
            }
        }
        finally
        {
            this._lifetime.Release();
        }
    }

    /// <summary>
    /// Releases a retained page; the Core never answers ReleasePage, so it is sent without waiting for a reply
    /// </summary>
    /// <param name="query">The virtual query</param>
    /// <param name="page">The number of the page</param>
    internal async Task ReleasePageAsync(RoonObject query, int page)
    {
        PageKey key = new PageKey(query.ObjectId!.Value, page);
        lock (this._sync)
            this._graph.Pages.Remove(key);
        using CancellationTokenSource deadline = new CancellationTokenSource(ReleaseDeadline);
        await this.CallAsync(key.Query, query.WireName + "::ReleasePage(int, Base.ResultCallback)", new WireWriter().Int32(page).ToArray(), false, deadline.Token);
    }

    /// <summary>
    /// The item an element of a retained page holds as its data
    /// </summary>
    /// <typeparam name="T">The catalog type of the items</typeparam>
    /// <param name="element">The id of the element</param>
    /// <returns>The proxy of the item</returns>
    /// <exception cref="InvalidDataException">The element has no data</exception>
    internal T ElementData<T>(ulong element) where T : RoonObject
    {
        lock (this._sync)
        {
            ulong data = ElementDataId(this.GetState(element)) ?? throw new InvalidDataException("A virtual query element has no data");
            return (T)Api.CatalogFactory.Create(typeof(T), this, new ObjectReference(data));
        }
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Whether every element of a page and the item it holds are loaded; called under the lock
    /// </summary>
    /// <param name="elements">The ids of the elements of the page</param>
    /// <returns>True when the page can be read</returns>
    private bool IsPageLoaded(ulong[] elements)
    {
        foreach (ulong element in elements)
        {
            if (!this._graph.Objects.TryGetValue(element, out ObjectState? state) || !state.IsLoaded)
                return false;
            ulong? data = ElementDataId(state);
            if (data == null || !this._graph.Objects.TryGetValue(data.Value, out ObjectState? item) || !item.IsLoaded)
                return false;
        }
        return true;
    }

    /// <summary>
    /// The id of the item an element of a virtual query holds in its Data member
    /// </summary>
    /// <param name="element">The state of the element</param>
    /// <returns>The id, or null when the member is not a reference</returns>
    private static ulong? ElementDataId(ObjectState element)
    {
        object? data = element.Value.Fields.FirstOrDefault(field => field.Key.EndsWith("::Data", StringComparison.Ordinal)).Value;
        if (data is ObjectReference reference)
            return reference.Id;
        return null;
    }

    #endregion
}
