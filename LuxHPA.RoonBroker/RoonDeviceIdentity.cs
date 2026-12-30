// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Api;

namespace LuxHPA.RoonBroker;

/// <summary>
/// Identity resolved from the key of a player.
/// Object ids are valid only in the session that produced this snapshot.
/// </summary>
/// <param name="Key">The key of the player</param>
/// <param name="DeviceObjectId">Session-local device id</param>
/// <param name="Enabled">Whether the device is enabled, or null until that property arrives</param>
/// <param name="EndpointId">Stable endpoint identity, if the Core has supplied one</param>
/// <param name="ZoneId">Current zone identity, if the Core has supplied one</param>
/// <param name="HasExclusiveZone">True only when the zone contains this device's endpoint and no others</param>
public sealed record RoonDeviceIdentity(
    RoonDeviceKey Key,
    ulong DeviceObjectId,
    bool? Enabled,
    byte[]? EndpointId,
    byte[]? ZoneId,
    bool HasExclusiveZone);

public sealed partial class RoonSession
{
    #region Public methods

    /// <summary>
    /// Resolves the key of a player through the devices of the transport, their endpoint and zone.
    /// A missing match returns null; duplicate matches fail without selecting a device. Only the key identifies the
    /// device.
    /// </summary>
    /// <param name="key">The key of the player</param>
    /// <returns>A coherent identity snapshot, or null while the device is absent</returns>
    /// <exception cref="InvalidDataException">The Core reports more than one device with the key</exception>
    public RoonDeviceIdentity? ResolveDevice(RoonDeviceKey key)
    {
        ArgumentNullException.ThrowIfNull(key);

        lock (this._sync)
        {
            AudioDevice? match = this.FindDevice(key);
            if (match == null)
                return null;

            Endpoint? endpoint = match.Endpoint;
            Zone? zone = endpoint?.Zone;
            IReadOnlyList<Endpoint>? members = zone?.Endpoints;
            ulong? ownId = endpoint?.ObjectId;
            bool exclusive = ownId != null && members != null && members.Count == 1 && members[0].ObjectId == ownId;
            return new RoonDeviceIdentity(key, match.ObjectId!.Value,
                match.IsEnabled, endpoint?.EndpointId, zone?.ZoneId, exclusive);
        }
    }

    #endregion

    #region Private methods

    /// <summary>
    /// The device with a key, whatever its state
    /// </summary>
    /// <param name="key">The key</param>
    /// <returns>The device, null while it is absent</returns>
    /// <exception cref="InvalidDataException">The Core reports more than one device with the key</exception>
    private AudioDevice? FindDevice(RoonDeviceKey key)
    {
        this.ThrowIfClosed();
        AudioDevice[] matches = this.FindAll<Transport>().SelectMany(key.Find).Take(2).ToArray();
        if (matches.Length > 1)
            throw new InvalidDataException("More than one device has the expected identity");
        return matches.FirstOrDefault();
    }

    #endregion
}
