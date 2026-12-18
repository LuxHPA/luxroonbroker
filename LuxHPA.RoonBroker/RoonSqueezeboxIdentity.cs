// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Api;
using System.Net.NetworkInformation;

namespace LuxHPA.RoonBroker;

/// <summary>
/// Identity resolved from a caller's known SlimProto MAC.
/// Object ids are valid only in the session that produced this snapshot.
/// </summary>
/// <param name="MacAddress">The exact MAC used in the SlimProto HELO, in uppercase hexadecimal</param>
/// <param name="DeviceObjectId">Session-local Squeezebox device id</param>
/// <param name="Enabled">Whether the device is enabled, or null until that property arrives</param>
/// <param name="EndpointId">Stable endpoint identity, if the Core has supplied one</param>
/// <param name="ZoneId">Current zone identity, if the Core has supplied one</param>
/// <param name="HasExclusiveZone">True only when the zone contains this device's endpoint and no others</param>
public sealed record RoonSqueezeboxIdentity(
    string MacAddress,
    ulong DeviceObjectId,
    bool? Enabled,
    byte[]? EndpointId,
    byte[]? ZoneId,
    bool HasExclusiveZone);

public sealed partial class RoonSession
{
    #region Public methods

    /// <summary>
    /// Resolves a known SlimProto MAC through Transport.SqueezeboxAudioDevices, Endpoint and Zone.
    /// The caller obtains this MAC from its registered player identity. A missing match returns null;
    /// duplicate matches fail without selecting a device. Only the MAC identifies the device.
    /// </summary>
    /// <param name="expectedMac">Exactly six bytes, as sent in the player's SlimProto HELO</param>
    /// <returns>A coherent identity snapshot, or null while the device is absent</returns>
    /// <exception cref="ArgumentException">The expected MAC does not contain six bytes</exception>
    /// <exception cref="InvalidDataException">The Core reports more than one device with the expected MAC</exception>
    public RoonSqueezeboxIdentity? ResolveSqueezebox(ReadOnlySpan<byte> expectedMac)
    {
        if (expectedMac.Length != 6)
            throw new ArgumentException("A SlimProto MAC must contain six bytes", nameof(expectedMac));

        lock (this._sync)
        {
            this.ThrowIfClosed();
            SqueezeboxAudioDevice? match = null;
            foreach (Transport transport in this.FindAll<Transport>())
            {
                foreach (SqueezeboxAudioDevice device in transport.SqueezeboxAudioDevices ?? [])
                {
                    if (!PhysicalAddress.TryParse(device.MacAddress, out PhysicalAddress? actual)
                        || !actual.GetAddressBytes().AsSpan().SequenceEqual(expectedMac))
                        continue;
                    if (match != null)
                        throw new InvalidDataException("More than one Squeezebox device has the expected MAC");
                    match = device;
                }
            }
            if (match == null)
                return null;

            Endpoint? endpoint = match.Endpoint;
            Zone? zone = endpoint?.Zone;
            IReadOnlyList<Endpoint>? members = zone?.Endpoints;
            ulong? ownId = endpoint?.ObjectId;
            bool exclusive = ownId != null && members != null && members.Count == 1 && members[0].ObjectId == ownId;
            return new RoonSqueezeboxIdentity(Convert.ToHexString(expectedMac), match.ObjectId!.Value,
                match.IsEnabled, endpoint?.EndpointId, zone?.ZoneId, exclusive);
        }
    }

    #endregion
}
