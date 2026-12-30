// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Api;
using System.Net.NetworkInformation;

namespace LuxHPA.RoonBroker;

/// <summary>
/// What a player tells the Core about itself, by which its audio device is found. Two keys of the same player are equal.
/// </summary>
public abstract record RoonDeviceKey
{
    #region Internal methods

    /// <summary>
    /// The devices of <paramref name="transport"/> with this key
    /// </summary>
    /// <param name="transport">The transport of the Core</param>
    /// <returns>The devices, more than one only when two players tell the same key</returns>
    internal abstract IEnumerable<AudioDevice> Find(Transport transport);

    #endregion
}

/// <summary>
/// The key of a Squeezebox device
/// </summary>
public sealed record RoonSqueezeboxKey : RoonDeviceKey
{
    #region Constructor

    /// <summary>
    /// Creates the key of the player with a MAC
    /// </summary>
    /// <param name="mac">Exactly six bytes, as sent in the player's SlimProto HELO</param>
    /// <exception cref="ArgumentException">The MAC does not contain six bytes</exception>
    public RoonSqueezeboxKey(ReadOnlySpan<byte> mac)
    {
        if (mac.Length != 6)
            throw new ArgumentException("A SlimProto MAC must contain six bytes", nameof(mac));
        this.Mac = new PhysicalAddress(mac.ToArray());
    }

    #endregion

    #region Internal methods

    /// <inheritdoc/>
    internal override IEnumerable<AudioDevice> Find(Transport transport) =>
        (transport.SqueezeboxAudioDevices ?? []).Where(device => PhysicalAddress.TryParse(device.MacAddress, out PhysicalAddress? mac) && mac.Equals(this.Mac));

    #endregion

    #region Properties

    /// <summary>
    /// The MAC of the player
    /// </summary>
    public PhysicalAddress Mac { get; }

    #endregion
}

/// <summary>
/// The key of a device of a RAAT endpoint
/// </summary>
/// <param name="MachineId">The machine id the endpoint announces</param>
/// <param name="DeviceId">The id of the device in the endpoint</param>
public sealed record RoonRaatKey(Guid MachineId, Guid DeviceId) : RoonDeviceKey
{
    #region Internal methods

    /// <inheritdoc/>
    internal override IEnumerable<AudioDevice> Find(Transport transport) =>
        (transport.RaatServers ?? []).Where(server => server.MachineId == this.MachineId)
            .SelectMany(server => server.Devices ?? [])
            .Where(device => device.LocalUniqueId == this.DeviceId.ToString());

    #endregion
}
