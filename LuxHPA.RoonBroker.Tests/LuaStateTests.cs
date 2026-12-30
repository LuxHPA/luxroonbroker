// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Raat;

namespace LuxHPA.RoonBroker.Tests;

/// <summary>
/// The limits of the scripts
/// </summary>
public sealed class LuaStateTests
{
    #region Public methods

    /// <summary>
    /// What a script must not have is missing, and what replaces it holds
    /// </summary>
    /// <param name="script">A script that ends without an error</param>
    [Theory]
    [InlineData("assert(not (io or debug or dofile or loadfile or package.loadlib or package.searchers or package.cpath))")]
    [InlineData("for name in pairs(os) do assert(name == 'exit') end")]
    [InlineData("assert(not load(string.dump(function() end)) and not load(string.dump(function() end), 'x', 'b'))")]
    [InlineData("assert(load('return 1')() == 1 and load('return a', 'x', 't', { a = 2 })() == 2)")]
    [InlineData("assert(getmetatable(buffer.new(1)) == false)")]
    [InlineData("setmetatable({}, { __gc = function() while true do end end }) collectgarbage()")]
    [InlineData("for _, f in ipairs { 'get_string', 'set_string' } do assert(not pcall(buffer.new(4)[f], buffer.new(4), 2, 'abc')) end")]
    [InlineData("local b = buffer.new(4) assert(not pcall(b.get_string, b, 2, 3) and not pcall(b.get_int32_be, b, 1) and not pcall(b.get_uint8, b, -1))")]
    [InlineData("local b = buffer.new(8) b:set_int64_be(0, -2) assert(b:get_int64_be(0) == -2 and b:get_int32_be(4) == -2 and b:get_uint8(7) == 254)")]
    public void ScriptIsConfined(string script)
    {
        using LuaState lua = new LuaState(Host);
        lua.Call("script", script, "test", null);
    }

    /// <summary>
    /// A script that takes too much time or memory ends with an error, however it hides from it
    /// </summary>
    /// <param name="script">The script</param>
    /// <param name="error">A part of the error</param>
    [Theory]
    [InlineData("while true do end", "too long")]
    [InlineData("while true do pcall(function() while true do end end) end", "too long")]
    [InlineData("while true do coroutine.wrap(function() pcall(function() while true do end end) end)() end", "too long")]
    [InlineData("local t = {} while true do t[#t + 1] = string.rep('x', 1e6) .. #t end", "not enough memory")]
    [InlineData("buffer.new(6e7)", "not enough memory")]
    [InlineData("local function f() return (('x'):gsub('x', f)) end f()", "overflow")]
    [InlineData("local function f() return f() + 1 end f()", "not enough memory")]
    [InlineData("error(setmetatable({}, { __tostring = error }))", "")]
    public void ExcessIsAnError(string script, string error)
    {
        Exception? exception = null;
        Thread thread = new Thread(() =>
        {
            using LuaState lua = new LuaState(Host);
            exception = Record.Exception(() => lua.Call("script", script, "test", null));
        }, LuaState.StackSize);
        thread.Start();
        thread.Join();
        Assert.Contains(error, Assert.IsType<LuaException>(exception).Message);
    }

    #endregion

    #region Private methods

    /// <summary>
    /// A host without players
    /// </summary>
    /// <param name="arguments">The arguments</param>
    /// <returns>The results</returns>
    private static object?[] Host(LuaArguments arguments) => arguments.String(0) == "format_count" ? [0] : [];

    #endregion
}
