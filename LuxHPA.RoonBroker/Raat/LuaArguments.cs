// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Text;

namespace LuxHPA.RoonBroker.Raat;

/// <summary>
/// The arguments of a call of a script to its host
/// </summary>
/// <param name="values">The values, owned by the Lua state during the call</param>
internal readonly unsafe ref struct LuaArguments(ReadOnlySpan<LuaState.Value> values)
{
    #region Fields

    /// <summary>
    /// The values
    /// </summary>
    private readonly ReadOnlySpan<LuaState.Value> _values = values;

    #endregion

    #region Internal methods

    /// <summary>
    /// Reads an integer; a number with a fraction is rounded down, since the scripts compute times with fractions
    /// </summary>
    /// <param name="index">The position of the argument</param>
    /// <returns>The integer</returns>
    internal long Integer(int index) =>
        this.TypeOf(index) == LuaState.ValueType.Integer ? this._values[index].Integer : checked((long)Math.Floor(this.Number(index)));

    /// <summary>
    /// Reads an integer of 32 bits
    /// </summary>
    /// <param name="index">The position of the argument</param>
    /// <returns>The integer</returns>
    internal int Int32(int index) => checked((int)this.Integer(index));

    /// <summary>
    /// Reads a number
    /// </summary>
    /// <param name="index">The position of the argument</param>
    /// <returns>The number</returns>
    internal double Number(int index) => this.TypeOf(index) switch
    {
        LuaState.ValueType.Integer => this._values[index].Integer,
        LuaState.ValueType.Number => this._values[index].Number,
        _ => throw Unexpected(index, "a number")
    };

    /// <summary>
    /// Reads a condition as Lua does: only nil and false are false
    /// </summary>
    /// <param name="index">The position of the argument</param>
    /// <returns>The condition</returns>
    internal bool Boolean(int index) => this.TypeOf(index) switch
    {
        LuaState.ValueType.Nil => false,
        LuaState.ValueType.Boolean => this._values[index].Integer != 0,
        _ => true
    };

    /// <summary>
    /// Reads the bytes of a string or of a buffer
    /// </summary>
    /// <param name="index">The position of the argument</param>
    /// <returns>The bytes, valid during the call</returns>
    internal ReadOnlySpan<byte> Bytes(int index) => this.TypeOf(index) == LuaState.ValueType.Bytes
        ? new ReadOnlySpan<byte>(this._values[index].Data, checked((int)this._values[index].Length))
        : throw Unexpected(index, "a string");

    /// <summary>
    /// Reads a string
    /// </summary>
    /// <param name="index">The position of the argument</param>
    /// <returns>The string</returns>
    internal string String(int index) => Encoding.UTF8.GetString(this.Bytes(index));

    /// <summary>
    /// Reads a string that may be missing
    /// </summary>
    /// <param name="index">The position of the argument</param>
    /// <returns>The string, null for nil</returns>
    internal string? OptionalString(int index) => this.TypeOf(index) == LuaState.ValueType.Nil ? null : this.String(index);

    #endregion

    #region Private methods

    /// <summary>
    /// The type of an argument, nil past the last one
    /// </summary>
    /// <param name="index">The position of the argument</param>
    /// <returns>The type</returns>
    private LuaState.ValueType TypeOf(int index) => index < this._values.Length ? this._values[index].Type : LuaState.ValueType.Nil;

    /// <summary>
    /// The error of an argument of another type
    /// </summary>
    /// <param name="index">The position of the argument</param>
    /// <param name="expected">What the argument must be</param>
    /// <returns>The error</returns>
    private static ArgumentException Unexpected(int index, string expected) => new ArgumentException($"Argument {index} must be {expected}");

    #endregion
}
