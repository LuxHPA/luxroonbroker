// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.RoonBroker.Api;

/// <summary>
/// An audio device of the Core, whatever the protocol it is reached with
/// </summary>
public abstract class AudioDevice : RoonObject
{
    #region Constructor

    /// <summary>
    /// Creates the proxy of a decoded device
    /// </summary>
    /// <param name="session">The session the device belongs to</param>
    /// <param name="value">The reference of the device</param>
    internal AudioDevice(RoonSession session, object value) : base(session, value) { }

    #endregion

    #region Properties

    /// <summary>
    /// Whether the device is enabled; null before the property is populated
    /// </summary>
    public bool? IsEnabled => this.Read<bool?>("IsEnabled");

    /// <summary>
    /// The endpoint of the enabled device
    /// </summary>
    public Endpoint? Endpoint => this.Read<Endpoint?>("Endpoint");

    /// <summary>
    /// The name the device gives itself
    /// </summary>
    public string? Name => this.Read<string?>("Name");

    /// <summary>
    /// The settings every kind of device has
    /// </summary>
    public AudioDeviceCommonConfig? CommonConfig => this.Read<AudioDeviceCommonConfig?>("CommonConfig");

    #endregion
}
