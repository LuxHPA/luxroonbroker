// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker.Tests;

/// <summary>
/// The resolution of a Squeezebox device from its MAC, and the collection of the objects it leaves
/// </summary>
public sealed class IdentityTests
{
    #region Static fields

    /// <summary>
    /// The MAC address of the device 10
    /// </summary>
    private static readonly byte[] s_ownMac = Convert.FromHexString("021122334455");

    #endregion

    #region Public methods

    /// <summary>
    /// A MAC written in any of its forms resolves to its device, endpoint and zone
    /// </summary>
    /// <param name="mac">The MAC as the Core writes it</param>
    [Theory]
    [InlineData("02:11:22:33:44:55")]
    [InlineData("02-11-22-33-44-55")]
    [InlineData("021122334455")]
    public async Task ResolvesExactMacThroughDeviceEndpointAndZoneAsync(string mac)
    {
        await using TestCore core = await TestCore.ConnectAsync(mac);
        RoonSqueezeboxIdentity identity = Assert.IsType<RoonSqueezeboxIdentity>(core.Session.ResolveSqueezebox(s_ownMac));
        Assert.Equal(10ul, identity.DeviceObjectId);
        Assert.Equal(new byte[] { 20 }, identity.EndpointId);
        Assert.Equal(new byte[] { 30 }, identity.ZoneId);
        Assert.True(identity.HasExclusiveZone);
    }

    /// <summary>
    /// A device with another MAC does not match
    /// </summary>
    [Fact]
    public async Task DoesNotMatchNamesOrAddressesAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:aa:bb:cc:dd:ee");
        Assert.Null(core.Session.ResolveSqueezebox(s_ownMac));
    }

    /// <summary>
    /// Two devices with the expected MAC fail the resolution
    /// </summary>
    [Fact]
    public async Task DuplicateMacFailsInsteadOfChoosingFirstDeviceAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        await core.PublishAsync(
            TestCore.Push(11, 4, new WireWriter().Int32(1).String("02:11:22:33:44:55").Int32(0)));
        Assert.Throws<InvalidDataException>(() => core.Session.ResolveSqueezebox(s_ownMac));
    }

    /// <summary>
    /// The identity follows the zone of the endpoint, whatever the name of the device
    /// </summary>
    [Fact]
    public async Task FollowsZoneChangesAndIgnoresRenamesAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        long version = core.Session.Version;
        Task<long> change = core.Session.WaitForChangeAsync(version, core.Token);
        await core.PublishAsync(
            TestCore.Push(10, 4, new WireWriter().Int32(1).String("02:11:22:33:44:55").Int32(2).Boolean(true).Int32(3).UInt64(20).Int32(4).String("Renamed device").Int32(0)),
            TestCore.Push(20, 5, new WireWriter().Int32(1).ByteArray([20]).Int32(2).UInt64(31).Int32(3).String("aa").Int32(0)));
        Assert.True(await change > version);
        Assert.Equal(new byte[] { 31 }, core.Session.ResolveSqueezebox(s_ownMac)!.ZoneId);
        Assert.False(core.Session.ResolveSqueezebox(s_ownMac)!.HasExclusiveZone);
    }

    /// <summary>
    /// A disabled device resolves before it has an endpoint
    /// </summary>
    [Fact]
    public async Task DisabledDeviceCanBeIdentifiedBeforeEndpointExistsAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        await core.PublishAsync(TestCore.Push(10, 4, new WireWriter().Int32(1).String("02:11:22:33:44:55").Int32(0)));
        RoonSqueezeboxIdentity identity = core.Session.ResolveSqueezebox(s_ownMac)!;
        Assert.False(identity.Enabled);
        Assert.Null(identity.EndpointId);
        Assert.Null(identity.ZoneId);
        Assert.False(identity.HasExclusiveZone);
    }

    /// <summary>
    /// A zone with two endpoints is not exclusive
    /// </summary>
    [Fact]
    public async Task SharedZoneIsNotExclusiveAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        await core.PublishAsync(TestCore.Push(40, 7, new WireWriter().Int32(2).UInt64(20).UInt64(21)));
        Assert.False(core.Session.ResolveSqueezebox(s_ownMac)!.HasExclusiveZone);
    }

    /// <summary>
    /// A device removed from the transport stops matching while its object stays in the graph
    /// </summary>
    [Fact]
    public async Task RemovedDeviceDoesNotMatchStaleObjectLeftInGraphAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        await core.PublishAsync(TestCore.Push(7, 3, new WireWriter().Int32(1).UInt64(11)));
        Assert.Null(core.Session.ResolveSqueezebox(s_ownMac));
    }

    /// <summary>
    /// The ping is echoed, and a disposed session resolves nothing
    /// </summary>
    [Fact]
    public async Task PingEchoAndDisposalInvalidateSessionIdentitiesAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        await core.Session.PingAsync(core.Token);
        await core.Session.DisposeAsync();
        Assert.Throws<ObjectDisposedException>(() => core.Session.ResolveSqueezebox(s_ownMac));
    }

    /// <summary>
    /// The resolution sends no call
    /// </summary>
    [Fact]
    public async Task NoZoneCommandsAreSentDuringIdentityResolutionAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        core.Session.ResolveSqueezebox(s_ownMac);
        await core.Session.PingAsync(core.Token);
        Assert.Empty(core.CallLog);
    }

    /// <summary>
    /// A collection releases the device nothing reaches, after the acknowledgement of the Core
    /// </summary>
    [Fact]
    public async Task CollectionReleasesRemovedDeviceAndWaitsForAcknowledgementAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        await core.PublishAsync(TestCore.Push(7, 3, new WireWriter().Int32(1).UInt64(11)));
        await core.Session.CollectAsync(core.Token);
        Assert.Equal(new ulong[] { 10 }, core.ReleasedIds.OrderBy(id => id).ToArray());
        Assert.Null(core.Session.ResolveSqueezebox(s_ownMac));
        Assert.Single(core.Session.Service<Api.Transport>().SqueezeboxAudioDevices!);
    }

    /// <summary>
    /// A collection waits for the change batch in progress
    /// </summary>
    [Fact]
    public async Task CollectionWaitsForAnUnfinishedChangeBatchAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        await core.SendAsync(TestCore.Push(7, 3, new WireWriter().Int32(1).UInt64(11)));
        await core.Session.PingAsync(core.Token);
        Assert.NotNull(core.Session.ResolveSqueezebox(s_ownMac));
        Task collection = core.Session.CollectAsync(core.Token);
        Assert.False(collection.IsCompleted);
        await core.PublishAsync();
        await collection;
        Assert.Equal(new ulong[] { 10 }, core.ReleasedIds.OrderBy(id => id).ToArray());
        Assert.Null(core.Session.ResolveSqueezebox(s_ownMac));
    }

    /// <summary>
    /// A call without response carries no request id
    /// </summary>
    [Fact]
    public async Task LowLevelTransportSupportsFireAndForgetWithoutRequestIdAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        await core.Session.CallAsync(30, "Sooloos.Broker.Api.Zone::Pause()", [], false, core.Token);
        await core.Session.PingAsync(core.Token);
        Assert.False(Assert.Single(core.CallLog).ExpectsResponse);
    }

    #endregion
}
