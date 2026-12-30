// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace LuxHPA.RoonBroker.Raat;

/// <summary>
/// Serves a call of a script to its host
/// </summary>
/// <param name="arguments">The arguments, the name of the function first; valid during the call</param>
/// <returns>The results: null, <see cref="bool"/>, <see cref="long"/>, <see cref="double"/>, <see cref="string"/> or
/// a byte array</returns>
internal delegate object?[] LuaHost(LuaArguments arguments);

/// <summary>
/// The confined Lua state of <c>native/luxraat.c</c>. One thread at a time uses it.
/// </summary>
internal sealed unsafe partial class LuaState : IDisposable
{
    #region Constants

    /// <summary>
    /// The stack the thread that uses a state needs: Lua nests at most 200 C calls, some with a buffer of 8 KiB
    /// </summary>
    internal const int StackSize = 8 * 1024 * 1024;

    /// <summary>
    /// The most memory of the scripts, in bytes. Those of the Core use about 240 KiB, and a session message is at most
    /// 4 MiB.
    /// </summary>
    private const long MemoryLimit = 32 * 1024 * 1024;

    /// <summary>
    /// The most VM instructions of one call, about a second
    /// </summary>
    private const long InstructionLimit = 100_000_000;

    /// <summary>
    /// The most values one call passes or returns, <c>MAX_VALUES</c> of the library
    /// </summary>
    private const int MaxValues = 16;

    /// <summary>
    /// The result of a call that ran for too long, <c>RESULT_EXHAUSTED</c> of the library
    /// </summary>
    private const int Exhausted = 2;

    /// <summary>
    /// The name of the native library
    /// </summary>
    private const string Library = "luxraat";

    #endregion

    #region Static fields

    /// <summary>
    /// The script that builds the environment of the Core's scripts
    /// </summary>
    private static readonly byte[] s_bootstrap = ReadBootstrap();

    #endregion

    #region Fields

    /// <summary>
    /// Serves the calls of the scripts
    /// </summary>
    private readonly LuaHost _host;

    /// <summary>
    /// The reference the library holds to this object
    /// </summary>
    private readonly GCHandle _self;

    /// <summary>
    /// The native state
    /// </summary>
    private nint _state;

    /// <summary>
    /// The native memory of the bytes passed to Lua, valid until the next values are passed
    /// </summary>
    private byte* _bytes;

    /// <summary>
    /// The size of <see cref="_bytes"/>
    /// </summary>
    private int _capacity;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates a state and runs the bootstrap script, which already calls the host
    /// </summary>
    /// <param name="host">Serves the calls of the scripts</param>
    /// <exception cref="LuaException">The bootstrap script failed</exception>
    internal LuaState(LuaHost host)
    {
        this._host = host;
        this._self = GCHandle.Alloc(this);
        this._state = LuxNew(MemoryLimit, &CallHost, GCHandle.ToIntPtr(this._self));
        try
        {
            if (this._state == 0)
                throw new OutOfMemoryException();
            fixed (byte* bootstrap = s_bootstrap)
                this.Check(LuxOpen(this._state, bootstrap, s_bootstrap.Length, InstructionLimit));
        }
        catch
        {
            this.Dispose();
            throw;
        }
    }

    #endregion

    #region Public methods

    /// <summary>
    /// Frees the state
    /// </summary>
    public void Dispose()
    {
        if (this._state != 0)
            LuxFree(this._state);
        this._state = 0;
        if (this._self.IsAllocated)
            this._self.Free();
        NativeMemory.Free(this._bytes);
        this._bytes = null;
    }

    #endregion

    #region Internal methods

    /// <summary>
    /// Delivers an event to the scripts
    /// </summary>
    /// <param name="arguments">The name of the event and its values, of the types a <see cref="LuaHost"/> returns</param>
    /// <exception cref="LuaException">A script failed or exceeded a limit</exception>
    internal void Call(params object?[] arguments)
    {
        Value* values = stackalloc Value[MaxValues];
        this.Write(arguments, values);
        this.Check(LuxCall(this._state, values, arguments.Length, InstructionLimit));
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Reads the bootstrap script from the resources of the assembly
    /// </summary>
    /// <returns>The script</returns>
    private static byte[] ReadBootstrap()
    {
        using Stream resource = typeof(LuaState).Assembly.GetManifestResourceStream("Bootstrap.lua")!;
        byte[] script = new byte[resource.Length];
        resource.ReadExactly(script);
        return script;
    }

    /// <summary>
    /// Throws the failure of a call
    /// </summary>
    /// <param name="result">What the library returned</param>
    /// <exception cref="LuaException">The call failed</exception>
    private void Check(int result)
    {
        if (result != 0)
            throw new LuaException(Marshal.PtrToStringUTF8(LuxError(this._state)) ?? "", result == Exhausted);
    }

    /// <summary>
    /// Writes values for the library. The bytes go to native memory that stays valid until the next call.
    /// </summary>
    /// <param name="source">The values</param>
    /// <param name="target">Receives them</param>
    private void Write(object?[] source, Value* target)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(source.Length, MaxValues);
        int length = source.Sum(o => o is string text ? Encoding.UTF8.GetByteCount(text) : o is byte[] bytes ? bytes.Length : 0);
        if (length > this._capacity)
        {
            this._bytes = (byte*)NativeMemory.Realloc(this._bytes, (nuint)length);
            this._capacity = length;
        }
        Span<byte> free = new Span<byte>(this._bytes, this._capacity);
        for (int i = 0; i < source.Length; i++)
        {
            target[i] = default;
            switch (source[i])
            {
                case null:
                    break;
                case bool boolean:
                    target[i].Type = ValueType.Boolean;
                    target[i].Integer = boolean ? 1 : 0;
                    break;
                case long integer:
                    target[i].Type = ValueType.Integer;
                    target[i].Integer = integer;
                    break;
                case int integer:
                    target[i].Type = ValueType.Integer;
                    target[i].Integer = integer;
                    break;
                case double number:
                    target[i].Type = ValueType.Number;
                    target[i].Number = number;
                    break;
                case string text:
                    WriteBytes(ref target[i], ref free, Encoding.UTF8.GetBytes(text, free));
                    break;
                case byte[] bytes:
                    bytes.CopyTo(free);
                    WriteBytes(ref target[i], ref free, bytes.Length);
                    break;
                default:
                    throw new ArgumentException($"A {source[i]!.GetType()} cannot be passed to Lua", nameof(source));
            }
        }
    }

    /// <summary>
    /// Points a value to the bytes just copied at the start of the free memory
    /// </summary>
    /// <param name="value">The value</param>
    /// <param name="free">The free memory, moved past the bytes</param>
    /// <param name="length">The number of bytes</param>
    private static void WriteBytes(ref Value value, ref Span<byte> free, int length)
    {
        value.Type = ValueType.Bytes;
        value.Data = (byte*)Unsafe.AsPointer(ref MemoryMarshal.GetReference(free));
        value.Length = length;
        free = free.Slice(length);
    }

    /// <summary>
    /// Serves a call of the scripts. No exception may cross the native frames: it becomes a Lua error.
    /// </summary>
    /// <param name="context">The reference to the state</param>
    /// <param name="arguments">The arguments</param>
    /// <param name="count">The number of arguments</param>
    /// <param name="results">Receives the results, or the message of the error</param>
    /// <returns>The number of results, -1 for an error</returns>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static int CallHost(nint context, Value* arguments, int count, Value* results)
    {
        LuaState self = (LuaState)GCHandle.FromIntPtr(context).Target!;
        try
        {
            object?[] values = self._host(new LuaArguments(new ReadOnlySpan<Value>(arguments, count)));
            self.Write(values, results);
            return values.Length;
        }
        catch (Exception exception)
        {
            self.Write([exception.Message], results);
            return -1;
        }
    }

    /// <summary>
    /// Creates a state
    /// </summary>
    /// <param name="memoryLimit">The most memory it may use, in bytes</param>
    /// <param name="host">Serves the calls of the scripts</param>
    /// <param name="context">The first argument of the host</param>
    /// <returns>The state, 0 without memory</returns>
    [LibraryImport(Library, EntryPoint = "lux_new")]
    private static partial nint LuxNew(long memoryLimit, delegate* unmanaged[Cdecl]<nint, Value*, int, Value*, int> host, nint context);

    /// <summary>
    /// Runs the bootstrap script
    /// </summary>
    /// <param name="state">The state</param>
    /// <param name="bootstrap">The script</param>
    /// <param name="length">Its length in bytes</param>
    /// <param name="budget">The most instructions it may run</param>
    /// <returns>0, or a failure</returns>
    [LibraryImport(Library, EntryPoint = "lux_open")]
    private static partial int LuxOpen(nint state, byte* bootstrap, long length, long budget);

    /// <summary>
    /// Calls the function the bootstrap script returned
    /// </summary>
    /// <param name="state">The state</param>
    /// <param name="arguments">The arguments</param>
    /// <param name="count">The number of arguments</param>
    /// <param name="budget">The most instructions it may run</param>
    /// <returns>0, or a failure</returns>
    [LibraryImport(Library, EntryPoint = "lux_call")]
    private static partial int LuxCall(nint state, Value* arguments, int count, long budget);

    /// <summary>
    /// The message of the last failure
    /// </summary>
    /// <param name="state">The state</param>
    /// <returns>The message, UTF-8, owned by the state</returns>
    [LibraryImport(Library, EntryPoint = "lux_error")]
    private static partial nint LuxError(nint state);

    /// <summary>
    /// Frees a state
    /// </summary>
    /// <param name="state">The state</param>
    [LibraryImport(Library, EntryPoint = "lux_free")]
    private static partial void LuxFree(nint state);

    #endregion

    #region Nested types

    /// <summary>
    /// The type of a value, in the order of the library
    /// </summary>
    internal enum ValueType : long
    {
        /// <summary>
        /// nil
        /// </summary>
        Nil,

        /// <summary>
        /// A boolean, 0 or 1 in <see cref="Value.Integer"/>
        /// </summary>
        Boolean,

        /// <summary>
        /// An integer
        /// </summary>
        Integer,

        /// <summary>
        /// A floating point number
        /// </summary>
        Number,

        /// <summary>
        /// A string or the contents of a buffer
        /// </summary>
        Bytes
    }

    /// <summary>
    /// <c>lux_value</c> of the library
    /// </summary>
    [StructLayout(LayoutKind.Explicit)]
    internal struct Value
    {
        /// <summary>
        /// The type
        /// </summary>
        [FieldOffset(0)]
        internal ValueType Type;

        /// <summary>
        /// The value of a boolean or of an integer
        /// </summary>
        [FieldOffset(8)]
        internal long Integer;

        /// <summary>
        /// The value of a floating point number
        /// </summary>
        [FieldOffset(8)]
        internal double Number;

        /// <summary>
        /// The bytes
        /// </summary>
        [FieldOffset(16)]
        internal byte* Data;

        /// <summary>
        /// The number of bytes
        /// </summary>
        [FieldOffset(24)]
        internal long Length;
    }

    #endregion
}
