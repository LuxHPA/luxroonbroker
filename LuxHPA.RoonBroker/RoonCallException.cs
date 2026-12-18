// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.RoonBroker;

/// <summary>
/// A failure status returned by the Core; the exception carries the status alone
/// </summary>
public sealed class RoonCallException : Exception
{
    /// <summary>
    /// Creates an error for a remote failure status
    /// </summary>
    /// <param name="status">Status sent by the Core</param>
    public RoonCallException(string status) : base("The Core rejected the method call")
    {
        this.Status = status;
    }

    /// <summary>
    /// Status sent by the Core
    /// </summary>
    public string Status { get; }
}
