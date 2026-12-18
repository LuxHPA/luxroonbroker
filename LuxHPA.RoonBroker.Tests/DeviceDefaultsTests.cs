// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.RoonBroker.Tests;

/// <summary>
/// The enable of a Squeezebox device with the defaults of LuxDSP
/// </summary>
public sealed class DeviceDefaultsTests
{
    #region Static fields

    /// <summary>
    /// The MAC address of the device 10
    /// </summary>
    private static readonly byte[] s_ownMac = Convert.FromHexString("021122334455");

    #endregion

    #region Public methods

    /// <summary>
    /// Enabling a disabled device applies every offered default, touching only the device and its configuration
    /// </summary>
    [Fact]
    public async Task AppliesExactlyTheScreenshotDefaultsAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55", configuration: true);
        RoonSqueezeboxIdentity identity = await core.Session.EnableSqueezeboxWithDefaultsAsync(s_ownMac, "Studio", core.Token);
        Assert.True(identity.Enabled);
        Assert.True(identity.HasExclusiveZone);
        TestCore.DeviceConfigurationFixture state = core.Configuration!;
        Assert.True(state.DefaultsVerifiedAtEnable);
        Assert.Equal(2, state.DsdStrategy);
        Assert.Equal(4, state.Multiplier);
        Assert.False(state.DisableVolume);
        Assert.Equal(0d, state.ResyncDelay);
        Assert.False(state.Flac);
        Assert.Equal("none", state.Mqa);
        Assert.False(state.MqaDecoder);
        Assert.Equal("downmix_only", state.Mixing);
        Assert.False(state.ExternalVolume);
        Assert.Equal(new[] { "ClearExternalVolumeControl", "EnableMQACoreDecoder", "MQACapabilities", "OutputMixing" },
            state.EditedCommonFields.OrderBy(name => name).ToArray());
        Assert.All(core.CallLog, call => Assert.Contains(call.Target, new ulong[] { 10, 30, 60 }));
        Assert.DoesNotContain(core.CallLog, call => call.Signature.Contains(".Library::"));
        Assert.Equal(new[] { "Sooloos.Broker.Api.Zone::SetName(string)" },
            core.CallLog.Where(call => call.Signature.Contains(".Zone::")).Select(call => call.Signature).ToArray());
    }

    /// <summary>
    /// The device enabled without a name takes the name, without surrounding spaces, as the name of its zone
    /// </summary>
    [Fact]
    public async Task EnableNamesTheZoneOfAnUnnamedDeviceAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55", configuration: true);
        await core.Session.EnableSqueezeboxWithDefaultsAsync(s_ownMac, " Studio ", core.Token);
        Assert.Equal("Studio", core.Configuration!.EndpointName);
        Assert.Equal("Studio", core.Session.OwnedZone(s_ownMac).Endpoint.Name);
        Assert.Single(core.CallLog, call => call.Target == 30 && call.Signature == "Sooloos.Broker.Api.Zone::SetName(string)" && !call.ExpectsResponse);
    }

    /// <summary>
    /// The device the Core enables with the name it already had keeps it
    /// </summary>
    [Fact]
    public async Task EnableKeepsTheNameTheCoreGivesBackAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55", configuration: true);
        core.Configuration!.EndpointName = "Living room";
        await core.Session.EnableSqueezeboxWithDefaultsAsync(s_ownMac, "Studio", core.Token);
        Assert.Equal("Living room", core.Configuration.EndpointName);
        Assert.DoesNotContain(core.CallLog, call => call.Signature.Contains("::SetName("));
    }

    /// <summary>
    /// A blank name fails with no call
    /// </summary>
    [Fact]
    public async Task BlankNameFailsWithNoCallAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55", configuration: true);
        await Assert.ThrowsAsync<ArgumentException>(() => core.Session.EnableSqueezeboxWithDefaultsAsync(s_ownMac, " ", core.Token));
        Assert.Empty(core.CallLog);
        Assert.False(core.Configuration!.Enabled);
    }

    /// <summary>
    /// An enabled device is returned as it is, with no call
    /// </summary>
    [Fact]
    public async Task RepeatedEnablePreservesExistingSettingsAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55", configuration: true, enabled: true);
        await core.Session.EnableSqueezeboxWithDefaultsAsync(s_ownMac, "Studio", core.Token);
        await core.Session.PingAsync(core.Token);
        Assert.Empty(core.CallLog);
        Assert.Equal("renderer", core.Configuration!.Mqa);
        Assert.True(core.Configuration.Flac);
    }

    /// <summary>
    /// A device without DoP keeps its DSD strategy and takes the other defaults
    /// </summary>
    [Fact]
    public async Task DsdStrategyWithoutDopKeepsItsValueAndTheOtherDefaultsApplyAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55", configuration: true, supportsDop: false);
        RoonSqueezeboxIdentity identity = await core.Session.EnableSqueezeboxWithDefaultsAsync(s_ownMac, "Studio", core.Token);
        Assert.True(identity.Enabled);
        Assert.True(core.Configuration!.DefaultsVerifiedAtEnable);
        Assert.Equal(0, core.Configuration.DsdStrategy);
        Assert.DoesNotContain(core.CallLog, call => call.Signature.Contains("::SetDsdStrategy("));
    }

    /// <summary>
    /// An absent MAC fails with no call, whatever the names of the other devices
    /// </summary>
    [Fact]
    public async Task MissingMacNeverFallsBackToTheOtherDeviceWithTheSameNameAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:aa:bb:cc:dd:ee", configuration: true);
        await Assert.ThrowsAsync<InvalidOperationException>(() => core.Session.EnableSqueezeboxWithDefaultsAsync(s_ownMac, "Studio", core.Token));
        Assert.Empty(core.CallLog);
        Assert.False(core.Configuration!.Enabled);
    }

    /// <summary>
    /// Output mixing the Core does not offer keeps its value, and the other common defaults apply
    /// </summary>
    [Fact]
    public async Task MixingNotOfferedKeepsItsValueAndTheOtherDefaultsApplyAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55", configuration: true);
        core.Configuration!.OffersMixing = false;
        RoonSqueezeboxIdentity identity = await core.Session.EnableSqueezeboxWithDefaultsAsync(s_ownMac, "Studio", core.Token);
        Assert.True(identity.Enabled);
        Assert.True(core.Configuration.DefaultsVerifiedAtEnable);
        Assert.Equal("none", core.Configuration.Mixing);
        Assert.Equal(new[] { "ClearExternalVolumeControl", "EnableMQACoreDecoder", "MQACapabilities" },
            core.Configuration.EditedCommonFields.OrderBy(name => name).ToArray());
    }

    /// <summary>
    /// A cancellation while a setting is awaited leaves the device disabled
    /// </summary>
    [Fact]
    public async Task CancellationWhileWaitingForASettingDoesNotEnableTheDeviceAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55", configuration: true);
        core.Configuration!.IgnoreDsdWrites = true;
        using CancellationTokenSource request = CancellationTokenSource.CreateLinkedTokenSource(core.Token);
        Task<RoonSqueezeboxIdentity> enable = core.Session.EnableSqueezeboxWithDefaultsAsync(s_ownMac, "Studio", request.Token);
        await core.Configuration.DsdWriteReceived.Task.WaitAsync(core.Token);
        request.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => enable);
        Assert.False(core.Configuration.Enabled);
        Assert.DoesNotContain(core.CallLog, call => call.Signature.Contains("::Enable("));
    }

    #endregion
}
