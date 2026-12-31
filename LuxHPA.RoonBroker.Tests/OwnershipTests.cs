// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Api;
using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker.Tests;

/// <summary>
/// The commands of a device the session does not own
/// </summary>
public sealed class OwnershipTests
{
    #region Static fields

    /// <summary>
    /// The key of the device 10
    /// </summary>
    private static readonly RoonDeviceKey s_ownKey = new RoonSqueezeboxKey(Convert.FromHexString("021122334455"));

    #endregion

    #region Public methods

    /// <summary>
    /// Every command of an unknown MAC fails with no call
    /// </summary>
    [Fact]
    public async Task UnknownMacSendsNothingAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        await AssertRefusedWithoutCallsAsync(core, new RoonSqueezeboxKey(Convert.FromHexString("029999999999")));
    }

    /// <summary>
    /// Every command of a device grouped with another fails with no call
    /// </summary>
    [Fact]
    public async Task DeviceGroupedWithAnotherSendsNothingAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        await core.PublishAsync(
            TestCore.Push(20, 5, new WireWriter().Int32(1).ByteArray([20]).Int32(2).UInt64(31).Int32(3).String("aa").Int32(0)),
            TestCore.Push(41, 7, new WireWriter().Int32(2).UInt64(20).UInt64(21)));
        await AssertRefusedWithoutCallsAsync(core, s_ownKey);
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Asserts that the commands of a key fail and send no call
    /// </summary>
    /// <param name="core">The fixture</param>
    /// <param name="key">The key of the device</param>
    private static async Task AssertRefusedWithoutCallsAsync(TestCore core, RoonDeviceKey key)
    {
        RoonOwnedZone zone = core.Session.OwnedZone(key);
        await Assert.ThrowsAsync<InvalidOperationException>(() => zone.PlayAsync(core.Token));
        await Assert.ThrowsAsync<InvalidOperationException>(() => zone.SetVolumeAsync(1, core.Token));
        await Assert.ThrowsAsync<InvalidOperationException>(() => zone.PlayTrackAsync(1, [1], new PlayParameters(), false, core.Token));
        await Assert.ThrowsAsync<InvalidOperationException>(() => zone.OpenQueueAsync(core.Token));
        await Assert.ThrowsAsync<InvalidOperationException>(() => zone.PlaySwimAsync([1], new SwimParameters(), core.Token));
        await Assert.ThrowsAsync<InvalidOperationException>(() => zone.PlayAlbumQueryAsync([1], new PlayParameters(), new AlbumQueryCriteria(), false, core.Token));
        await core.Session.PingAsync(core.Token);
        Assert.Empty(core.CallLog);
    }

    #endregion
}
