// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker;

/// <summary>
/// An object in one Core session. Read its properties again after a change notification.
/// Object ids are valid only in their session and until it reconnects.
/// </summary>
public class RoonObject
{
    #region Constructor

    /// <summary>
    /// Creates a catalog value to send, holding only the members set on it
    /// </summary>
    internal RoonObject() { }

    /// <summary>
    /// Creates the proxy of a decoded object
    /// </summary>
    /// <param name="session">The session the object belongs to</param>
    /// <param name="value">An <see cref="ObjectReference"/> or an inline <see cref="ObjectValue"/></param>
    /// <exception cref="InvalidDataException">The value is neither</exception>
    internal RoonObject(RoonSession session, object value)
    {
        this.Session = session;
        this.Reference = value as ObjectReference;
        this.Inline = value as ObjectValue;
        if (this.Reference == null && this.Inline == null)
            throw new InvalidDataException("Invalid object representation");
    }

    #endregion

    #region Internal methods

    /// <summary>
    /// Reads a member of the current state; a member not found by its full name is matched by its <c>::name</c> suffix
    /// </summary>
    /// <typeparam name="T">The catalog type of the member</typeparam>
    /// <param name="name">The full name of the member, or its short name</param>
    /// <returns>The converted value, null when the member is absent or null</returns>
    internal T? Read<T>(string name)
    {
        IReadOnlyDictionary<string, object?> fields = this.State.Fields;
        if (!fields.TryGetValue(name, out object? value))
        {
            string suffix = "::" + name;
            value = fields.FirstOrDefault(p => p.Key.EndsWith(suffix, StringComparison.Ordinal)).Value;
        }
        return (T?)ValueCodec.ConvertValue(this.Session, typeof(T), value);
    }

    #endregion

    #region Properties

    /// <summary>
    /// Session-local id, or null for a value object serialized inline
    /// </summary>
    public ulong? ObjectId => this.Reference?.Id;

    /// <summary>
    /// The session of a decoded object; null for a catalog value created to be sent
    /// </summary>
    internal RoonSession? Session { get; }

    /// <summary>
    /// The reference of a remote object
    /// </summary>
    internal ObjectReference? Reference { get; }

    /// <summary>
    /// The state of a value object serialized inline
    /// </summary>
    internal ObjectValue? Inline { get; }

    /// <summary>
    /// The members set on a catalog value created to be sent, by short name
    /// </summary>
    internal Dictionary<string, object?> Values { get; } = new Dictionary<string, object?>(StringComparer.Ordinal);

    /// <summary>
    /// The current state: of the remote object in its session, of the inline value, or of the members set
    /// </summary>
    internal ObjectValue State
    {
        get
        {
            if (this.Reference != null)
                return this.Session!.GetState(this.Reference.Id).Value;
            return this.Inline ?? new ObjectValue(this.WireName, this.Values);
        }
    }

    /// <summary>
    /// The full name of the remote type
    /// </summary>
    internal virtual string WireName => this.Inline?.TypeName ?? this.Session!.GetState(this.Reference!.Id).Value.TypeName;

    #endregion
}

/// <summary>
/// A catalog value object. Set only the fields required by a request; omitted fields, and fields set to null, retain the
/// Core's defaults.
/// </summary>
public abstract class RoonStruct : RoonObject
{
    #region Constructor

    /// <summary>
    /// Creates a catalog value to send
    /// </summary>
    internal RoonStruct() { }

    /// <summary>
    /// Creates the proxy of a decoded catalog value
    /// </summary>
    /// <param name="session">The session the value belongs to</param>
    /// <param name="value">An <see cref="ObjectReference"/> or an inline <see cref="ObjectValue"/></param>
    internal RoonStruct(RoonSession session, object value) : base(session, value) { }

    #endregion

    #region Properties

    /// <summary>
    /// The members of the remote type, in the order of their indexes
    /// </summary>
    internal abstract TypeMember[] Schema { get; }

    /// <summary>
    /// The type of each member in the signature, in the order of <see cref="Schema"/>
    /// </summary>
    internal abstract string[] MemberTypes { get; }

    #endregion
}

/// <summary>
/// A typed method result whose referenced objects stay retained until disposal.
/// Keep this handle while reading its value or its child objects.
/// </summary>
/// <typeparam name="T">Catalog return type</typeparam>
public sealed class RoonResult<T> : IAsyncDisposable
{
    #region Fields

    /// <summary>
    /// The session that retains the result
    /// </summary>
    private readonly RoonSession _session;

    /// <summary>
    /// The ids of the objects the result retains
    /// </summary>
    private readonly ulong[] _roots;

    /// <summary>
    /// 1 once disposed
    /// </summary>
    private int _disposed;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates the handle of a result the session already retains
    /// </summary>
    /// <param name="session">The session that retains the result</param>
    /// <param name="value">The converted value</param>
    /// <param name="roots">The ids of the objects the value references</param>
    internal RoonResult(RoonSession session, T? value, ulong[] roots)
    {
        this._session = session;
        this.Value = value;
        this._roots = roots;
    }

    #endregion

    #region Public methods

    /// <summary>
    /// Releases the result and reclaims objects no longer reachable from any retained root.
    /// A failed release closes the connection, releasing every Core-side binding.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref this._disposed, 1) == 0)
            await this._session.ReleaseAsync(this._roots);
    }

    #endregion

    #region Properties

    /// <summary>
    /// The decoded return value; valid while this handle and its session are open
    /// </summary>
    public T? Value { get; }

    #endregion
}
