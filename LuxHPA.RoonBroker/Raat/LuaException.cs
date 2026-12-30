// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.RoonBroker.Raat;

/// <summary>
/// A script failed or exceeded a limit
/// </summary>
/// <param name="message">The Lua error with its traceback</param>
/// <param name="isExhausted">True when a script ran for too long: its state runs nothing more</param>
internal sealed class LuaException(string message, bool isExhausted) : Exception(message)
{
    #region Properties

    /// <summary>
    /// True when a script ran for too long: its state runs nothing more
    /// </summary>
    internal bool IsExhausted { get; } = isExhausted;

    #endregion
}
