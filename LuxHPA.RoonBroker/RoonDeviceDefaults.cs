// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Api;
using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker;

public sealed partial class RoonSession
{
    #region Fields

    /// <summary>
    /// Serializes the enables of devices with their defaults
    /// </summary>
    private readonly SemaphoreSlim _deviceConfiguration = new SemaphoreSlim(1);

    #endregion

    #region Public methods

    /// <summary>
    /// Enables the device of a player with LuxDSP's initial defaults, each where the Core offers it for the device: for
    /// a Squeezebox DoP v1.0, PCM up to 192 kHz, device volume, zero resync delay and FLAC compression off; for every
    /// device no MQA capability or Core decoder, and downmix when required. The enabled device takes
    /// <paramref name="name"/> as the name of its zone, as the enable in the Roon app asks for one, unless the Core gives
    /// its endpoint the name it already had. An already enabled device is returned without reapplying defaults or naming
    /// it. This method sends no playback commands.
    /// </summary>
    /// <param name="key">The key of the player</param>
    /// <param name="name">The name of the zone of a device the Core enables without a name</param>
    /// <param name="cancellationToken">Deadline for configuration, verification, enable and naming</param>
    /// <returns>The enabled device's current endpoint and zone identity</returns>
    /// <exception cref="ArgumentException"><paramref name="name"/> is blank</exception>
    public async Task<RoonDeviceIdentity> EnableDeviceWithDefaultsAsync(RoonDeviceKey key, string name, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        await this._deviceConfiguration.WaitAsync(cancellationToken);
        try
        {
            RoonDeviceIdentity identity = this.ResolveDevice(key)
                ?? throw new InvalidOperationException("The expected device is not connected");
            if (identity.Enabled == true)
                return identity;
            this.RequireOwnedDevice(key, true);
            if (identity.Enabled != false)
                throw new InvalidOperationException("The device enable state has not arrived");
            if (identity.ZoneId != null && !identity.HasExclusiveZone)
                throw new InvalidOperationException("The device belongs to a shared or unresolved zone");

            AudioDevice device = await this.ApplyDeviceDefaultsAsync(key, cancellationToken);
            identity = await this.EnableDeviceAsync(key, device, cancellationToken);
            await this.NameZoneAsync(key, name.Trim(), cancellationToken);
            await this.ApplyCommonDefaultsAsync(key, cancellationToken);
            return identity;
        }
        finally
        {
            this._deviceConfiguration.Release();
        }
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Applies the defaults of the disabled device where the Core offers them: a setting the Core does not offer, or
    /// one whose choices do not include the default, keeps the value the Core gives it. The Core shows the settings of
    /// its own only for a Squeezebox.
    /// </summary>
    /// <param name="key">The key of the device</param>
    /// <param name="cancellationToken">Deadline for the settings</param>
    /// <returns>The device, once every offered default is verified</returns>
    /// <exception cref="InvalidDataException">An offered default changed before the verification</exception>
    private async Task<AudioDevice> ApplyDeviceDefaultsAsync(RoonDeviceKey key, CancellationToken cancellationToken)
    {
        AudioDevice owned = this.RequireOwnedDevice(key, true);
        if (owned is not SqueezeboxAudioDevice device)
            return owned;

        DeviceDefault[] defaults =
        [
            new DeviceDefault(
                device.SupportsDsdStrategy == true
                    && device.Read<IReadOnlyList<DsdStrategy>>("SupportedDsdStrategies")?.Contains(DsdStrategy.EncapsulateDop) == true,
                "SetDsdStrategy(Sooloos.Broker.Api.DsdStrategy)",
                new ArgumentValue(PropertyType.Enum, DsdStrategy.EncapsulateDop, "Sooloos.Broker.Api.DsdStrategy"),
                d => d.DsdStrategy == DsdStrategy.EncapsulateDop),
            new DeviceDefault(device.SupportsMaxSampleRateMultiplier == true && device.MaxSampleRate >= 192000,
                "SetMaxSampleRateMultiplier(int?)", new ArgumentValue(PropertyType.NullableInt, 4, "int?"), d => d.MaxSampleRateMultiplier == 4),
            new DeviceDefault(device.SupportsDisableVolume == true,
                "SetDisableVolume(bool)", new ArgumentValue(PropertyType.Bool, false, "bool"), d => d.DisableVolume == false),
            new DeviceDefault(device.SupportsResyncDelay == true,
                "SetResyncDelay(double)", new ArgumentValue(PropertyType.Double, 0d, "double"), d => d.ResyncDelay == 0d),
            new DeviceDefault(device.SupportsUseFlacCompression == true,
                "SetUseFlacCompression(bool)", new ArgumentValue(PropertyType.Bool, false, "bool"), d => d.UseFlacCompression == false),
        ];

        foreach (DeviceDefault setting in defaults)
        {
            if (setting.Offered)
                await this.SetDeviceDefaultAsync(key, setting, cancellationToken);
        }

        device = (SqueezeboxAudioDevice)this.RequireOwnedDevice(key, true);
        foreach (DeviceDefault setting in defaults)
        {
            if (setting.Offered && !setting.IsApplied(device))
                throw new InvalidDataException("The device defaults changed before enabling");
        }
        return device;
    }

    /// <summary>
    /// Sends one default of the device, unless it already holds, and waits until the pushed state shows it
    /// </summary>
    /// <param name="key">The key of the device</param>
    /// <param name="setting">The default</param>
    /// <param name="cancellationToken">Deadline for the setting</param>
    private async Task SetDeviceDefaultAsync(RoonDeviceKey key, DeviceDefault setting, CancellationToken cancellationToken)
    {
        SqueezeboxAudioDevice device = (SqueezeboxAudioDevice)this.RequireOwnedDevice(key, true);
        if (setting.IsApplied(device))
            return;
        byte[] bytes = await ValueCodec.ArgumentsAsync(this, [setting.Argument], cancellationToken);
        await this.CallAsync(device.ObjectId!.Value, "Sooloos.Broker.Api.SqueezeboxAudioDevice::" + setting.Method, bytes, false, cancellationToken, () =>
        {
            if (this.RequireOwnedDevice(key, true).ObjectId != device.ObjectId)
                throw new InvalidOperationException("The device changed before configuration");
        });
        while (true)
        {
            long version = this.Version;
            if (setting.IsApplied((SqueezeboxAudioDevice)this.RequireOwnedDevice(key, true)))
                return;
            await this.WaitForChangeAsync(version, cancellationToken);
        }
    }

    /// <summary>
    /// Enables the device and waits for its endpoint and zone. The installed Core never completes the callback of
    /// Enable, so the call is sent without a request id and the enabled endpoint is awaited in the pushed state.
    /// </summary>
    /// <param name="key">The key of the device</param>
    /// <param name="device">The device with its verified defaults</param>
    /// <param name="cancellationToken">Deadline for the enable</param>
    /// <returns>The identity of the enabled device</returns>
    /// <exception cref="InvalidOperationException">The device changed, disconnected or has no exclusive zone</exception>
    private async Task<RoonDeviceIdentity> EnableDeviceAsync(RoonDeviceKey key, AudioDevice device, CancellationToken cancellationToken)
    {
        await this.CallAsync(device.ObjectId!.Value,
            device.WireName + "::Enable(Base.ResultCallback<Sooloos.Broker.Api.Endpoint>)",
            [], false, cancellationToken, () =>
            {
                if (this.RequireOwnedDevice(key, true).ObjectId != device.ObjectId)
                    throw new InvalidOperationException("The device changed before enable");
            });
        while (true)
        {
            long version = this.Version;
            RoonDeviceIdentity identity = this.ResolveDevice(key)
                ?? throw new InvalidOperationException("The device disconnected during enable");
            bool resolved = identity.EndpointId != null && identity.EndpointId.Length > 0 && identity.ZoneId != null && identity.ZoneId.Length > 0;
            if (identity.Enabled == true && resolved)
            {
                if (!identity.HasExclusiveZone)
                    throw new InvalidOperationException("The enabled device does not have an exclusive zone");
                return identity;
            }
            await this.WaitForChangeAsync(version, cancellationToken);
        }
    }

    /// <summary>
    /// Names the zone of the enabled device whose endpoint has no name, as the Roon app does: the Core gives the name to
    /// the endpoint and keeps it for the device, also across a disable. Zone::SetName has no reply, so the name is
    /// awaited in the pushed state. An endpoint the Core enabled with a name keeps it.
    /// </summary>
    /// <param name="key">The key of the device</param>
    /// <param name="name">The name, without surrounding spaces, as the Core stores it</param>
    /// <param name="cancellationToken">Deadline for the naming</param>
    /// <exception cref="InvalidOperationException">The device changed zone before the naming</exception>
    private async Task NameZoneAsync(RoonDeviceKey key, string name, CancellationToken cancellationToken)
    {
        Endpoint endpoint = this.RequireOwnedDevice(key, false).Endpoint!;
        if (!string.IsNullOrWhiteSpace(endpoint.Name))
            return;

        Zone zone = endpoint.Zone!;
        byte[] arguments = await ValueCodec.ArgumentsAsync(this, [new ArgumentValue(PropertyType.String, name, "string")], cancellationToken);
        await this.CallAsync(zone.ObjectId!.Value, "Sooloos.Broker.Api.Zone::SetName(string)", arguments, false, cancellationToken, () =>
        {
            if (this.RequireOwnedDevice(key, false).Endpoint!.Zone!.ObjectId != zone.ObjectId)
                throw new InvalidOperationException("The device changed zone before naming");
        });
        while (true)
        {
            long version = this.Version;
            if (this.RequireOwnedDevice(key, false).Endpoint!.Name == name)
                return;
            await this.WaitForChangeAsync(version, cancellationToken);
        }
    }

    /// <summary>
    /// Applies the defaults of the common configuration of the enabled device where the Core offers them, and verifies
    /// them. The installed Core takes the common configuration only of an enabled device: for a disabled one it offers
    /// no output mixing choices and never answers EditConfig.
    /// </summary>
    /// <param name="key">The key of the device</param>
    /// <param name="cancellationToken">Deadline for the configuration</param>
    /// <exception cref="InvalidDataException">The Core did not apply an offered default</exception>
    private async Task ApplyCommonDefaultsAsync(RoonDeviceKey key, CancellationToken cancellationToken)
    {
        AudioDeviceCommonConfig? config = this.RequireOwnedDevice(key, true).CommonConfig;
        if (config == null)
            return;

        await using RoonResult<AudioDeviceCommonConfigInfo> original = await this.ReadDeviceConfigAsync(config, cancellationToken);
        AudioDeviceCommonConfigInfo info = original.Value
            ?? throw new InvalidDataException("The Core returned no device configuration");
        CommonDefault[] defaults =
        [
            new CommonDefault(info.SupportsMQACapabilities == true && info.SupportedMQACapabilities?.Contains("none") == true,
                nameof(AudioDeviceCommonConfigEdit.MQACapabilities), "none", c => c.MQACapabilities == "none"),
            new CommonDefault(info.SupportsEnableMQACoreDecoder == true,
                nameof(AudioDeviceCommonConfigEdit.EnableMQACoreDecoder), false, c => c.EnableMQACoreDecoder == false),
            new CommonDefault(info.SupportsOutputMixing == true && info.SupportedOutputMixing?.Contains("downmix_only") == true,
                nameof(AudioDeviceCommonConfigEdit.OutputMixing), "downmix_only", c => c.OutputMixing == "downmix_only"),
            new CommonDefault(info.SupportsExternalVolumeControl == true,
                nameof(AudioDeviceCommonConfigEdit.ClearExternalVolumeControl), true, c => c.ExternalVolumeControl == null),
        ];

        // The edit carries only the settings it changes; the ones it leaves out keep their values in the Core
        AudioDeviceCommonConfigEdit edit = new AudioDeviceCommonConfigEdit();
        foreach (CommonDefault setting in defaults)
        {
            if (setting.Offered && !setting.IsApplied(info))
                edit.Values[setting.Member] = setting.Value;
        }
        if (edit.Values.Count > 0)
        {
            this.CheckDeviceConfigOwner(key, config);
            byte[] arguments = await ValueCodec.ArgumentsAsync(this,
                [new ArgumentValue(PropertyType.Object, edit, "Sooloos.Broker.Api.AudioDeviceCommonConfigEdit")], cancellationToken);
            byte[] reply = await this.CallAsync(config.ObjectId!.Value,
                "Sooloos.Broker.Api.AudioDeviceCommonConfig::EditConfig(Sooloos.Broker.Api.AudioDeviceCommonConfigEdit, Base.ResultCallback)",
                arguments, true, cancellationToken, () => this.CheckDeviceConfigOwner(key, config));
            if (reply.Length != 0)
                throw new InvalidDataException("Unexpected device configuration reply");
        }

        this.CheckDeviceConfigOwner(key, config);
        await using RoonResult<AudioDeviceCommonConfigInfo> verified = await this.ReadDeviceConfigAsync(config, cancellationToken);
        AudioDeviceCommonConfigInfo applied = verified.Value
            ?? throw new InvalidDataException("The Core returned no device configuration");
        foreach (CommonDefault setting in defaults)
        {
            if (setting.Offered && !setting.IsApplied(applied))
                throw new InvalidDataException("The Core did not apply all offered common audio defaults");
        }
    }

    /// <summary>
    /// Checks that the device still has the common configuration being edited
    /// </summary>
    /// <param name="key">The key of the device</param>
    /// <param name="config">The common configuration</param>
    /// <exception cref="InvalidOperationException">The device has another configuration</exception>
    private void CheckDeviceConfigOwner(RoonDeviceKey key, AudioDeviceCommonConfig config)
    {
        if (this.RequireOwnedDevice(key, true).CommonConfig?.ObjectId != config.ObjectId)
            throw new InvalidOperationException("The device configuration identity changed");
    }

    /// <summary>
    /// Reads the settings of a common configuration, returned by value
    /// </summary>
    /// <param name="config">The common configuration</param>
    /// <param name="cancellationToken">Deadline for the request</param>
    /// <returns>The retained settings</returns>
    private Task<RoonResult<AudioDeviceCommonConfigInfo>> ReadDeviceConfigAsync(AudioDeviceCommonConfig config, CancellationToken cancellationToken)
    {
        return this.InvokeAsync<AudioDeviceCommonConfigInfo>(config,
            "Sooloos.Broker.Api.AudioDeviceCommonConfig::GetConfigInfo(Base.ResultCallback<Sooloos.Broker.Api.AudioDeviceCommonConfigInfo>)",
            [], PropertyType.Object, cancellationToken);
    }

    #endregion

    #region Nested types

    /// <summary>
    /// A default of a Squeezebox device, set by its own method
    /// </summary>
    /// <param name="Offered">Whether the Core offers the setting with the default among its choices</param>
    /// <param name="Method">The setter of the device, without its type</param>
    /// <param name="Argument">The default, as the argument of the setter</param>
    /// <param name="IsApplied">Whether a state of the device holds the default</param>
    private sealed record DeviceDefault(bool Offered, string Method, ArgumentValue Argument, Func<SqueezeboxAudioDevice, bool> IsApplied);

    /// <summary>
    /// A default of the common configuration of a device, set through one member of an edit
    /// </summary>
    /// <param name="Offered">Whether the Core offers the setting with the default among its choices</param>
    /// <param name="Member">The member of the edit</param>
    /// <param name="Value">The value of the member</param>
    /// <param name="IsApplied">Whether the settings hold the default</param>
    private sealed record CommonDefault(bool Offered, string Member, object Value, Func<AudioDeviceCommonConfigInfo, bool> IsApplied);

    #endregion
}
