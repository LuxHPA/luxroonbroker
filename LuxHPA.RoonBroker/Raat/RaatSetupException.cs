// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.RoonBroker.Raat;

/// <summary>
/// Why an output cannot be prepared
/// </summary>
public enum RaatSetupFailure
{
    /// <summary>
    /// Another program uses the device
    /// </summary>
    DeviceInUse,

    /// <summary>
    /// The device did not open
    /// </summary>
    DeviceOpenFailed,

    /// <summary>
    /// The device opened and refused its settings
    /// </summary>
    DeviceInitFailed,

    /// <summary>
    /// The device does not take the format
    /// </summary>
    FormatNotSupported
}

/// <summary>
/// An output cannot be prepared
/// </summary>
/// <param name="failure">The reason, which the Core shows</param>
/// <param name="message">The details, for the log</param>
public sealed class RaatSetupException(RaatSetupFailure failure, string message) : Exception(message)
{
    #region Properties

    /// <summary>
    /// The reason, which the Core shows
    /// </summary>
    public RaatSetupFailure Failure { get; } = failure;

    /// <summary>
    /// The reason as the scripts expect it
    /// </summary>
    internal string Status => "RAAT__OUTPUT_PLUGIN_STATUS_" + this.Failure switch
    {
        RaatSetupFailure.DeviceInUse => "DEVICE_IN_USE",
        RaatSetupFailure.DeviceOpenFailed => "DEVICE_OPEN_FAILED",
        RaatSetupFailure.FormatNotSupported => "FORMAT_NOT_SUPPORTED",
        _ => "DEVICE_INIT_FAILED"
    };

    #endregion
}
