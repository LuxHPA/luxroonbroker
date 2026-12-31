// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Api;
using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker.Tests;

/// <summary>
/// The commands of an owned zone reach its zone, its endpoint or the transport with the arguments the Core expects
/// </summary>
public sealed class OwnedZoneTests
{
    #region Static fields

    /// <summary>
    /// The key of the owned device 10
    /// </summary>
    private static readonly RoonDeviceKey s_ownKey = new RoonSqueezeboxKey(Convert.FromHexString("021122334455"));

    #endregion

    #region Public methods

    /// <summary>
    /// The transport commands go to the zone, mute to the endpoint; only Seek waits for a reply
    /// </summary>
    [Fact]
    public async Task ZoneCommandsReachTheOwnedZoneAndEndpointAsync()
    {
        await using TestCore core = await ConnectAsync(VolumeControlType.DigitalAttenuationDb, false);
        RoonOwnedZone zone = core.Session.OwnedZone(s_ownKey);
        Assert.Equal(30ul, zone.Current.ObjectId);
        Assert.Equal(30ul, zone.Zone.ObjectId);
        Assert.Equal(25ul, zone.Endpoint.ObjectId);
        await zone.PlayAsync(core.Token);
        await zone.PauseAsync(core.Token);
        await zone.StopAsync(core.Token);
        await zone.NextAsync(core.Token);
        await zone.PreviousAsync(core.Token);
        await zone.SeekAsync(5, core.Token);
        await zone.SetShuffleAsync(true, core.Token);
        await zone.SetLoopAsync(LoopMode.LoopOne, core.Token);
        await zone.SetAutoRadioAsync(false, core.Token);
        await zone.SetMuteAsync(true, core.Token);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => zone.SeekAsync(-1, core.Token));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => zone.SetLoopAsync((LoopMode)7, core.Token));
        await core.Session.PingAsync(core.Token);

        AssertCalls(core.CallLog,
            new ExpectedCall(30, "Sooloos.Broker.Api.Zone::Play()", "", false),
            new ExpectedCall(30, "Sooloos.Broker.Api.Zone::Pause()", "", false),
            new ExpectedCall(30, "Sooloos.Broker.Api.Zone::Stop()", "", false),
            new ExpectedCall(30, "Sooloos.Broker.Api.Zone::Next()", "", false),
            new ExpectedCall(30, "Sooloos.Broker.Api.Zone::Previous()", "", false),
            new ExpectedCall(30, "Sooloos.Broker.Api.Zone::Seek(int, Base.ResultCallback)", "05", true),
            new ExpectedCall(30, "Sooloos.Broker.Api.Zone::SetShuffle(bool)", "01", false),
            new ExpectedCall(30, "Sooloos.Broker.Api.Zone::SetLoop(Sooloos.Broker.Api.LoopMode)", "02", false),
            new ExpectedCall(30, "Sooloos.Broker.Api.Zone::SetAutoSwim(bool)", "00", false),
            new ExpectedCall(25, "Sooloos.Broker.Api.Endpoint::SetMute(bool)", "01", false));
    }

    /// <summary>
    /// An endpoint without double volume takes integral units and refuses fractions
    /// </summary>
    [Fact]
    public async Task IntegralVolumeUsesTheIntegerMethodsAsync()
    {
        await using TestCore core = await ConnectAsync(VolumeControlType.DigitalAttenuationDb, false);
        RoonOwnedZone zone = core.Session.OwnedZone(s_ownKey);
        await zone.SetVolumeAsync(-20, core.Token);
        await zone.IncrementVolumeAsync(1, core.Token);
        await Assert.ThrowsAsync<ArgumentException>(() => zone.SetVolumeAsync(1.5, core.Token));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => zone.SetVolumeAsync(double.NaN, core.Token));
        await core.Session.PingAsync(core.Token);

        AssertCalls(core.CallLog,
            new ExpectedCall(25, "Sooloos.Broker.Api.Endpoint::SetVolume(int)", "8fffffff6c", false),
            new ExpectedCall(25, "Sooloos.Broker.Api.Endpoint::IncrementVolume(int)", "01", false));
    }

    /// <summary>
    /// An endpoint with double volume takes the double methods, which reply
    /// </summary>
    [Fact]
    public async Task DoubleVolumeUsesTheDoubleMethodsAsync()
    {
        await using TestCore core = await ConnectAsync(VolumeControlType.DigitalAttenuationDb, true);
        RoonOwnedZone zone = core.Session.OwnedZone(s_ownKey);
        await zone.SetVolumeAsync(-20.5, core.Token);
        await zone.IncrementVolumeAsync(0.5, core.Token);
        await core.Session.PingAsync(core.Token);

        AssertCalls(core.CallLog,
            new ExpectedCall(25, "Sooloos.Broker.Api.Endpoint::SetVolumeDouble(double, Base.ResultCallback)",
                Convert.ToHexString(new WireWriter().Double(-20.5).ToArray()), true),
            new ExpectedCall(25, "Sooloos.Broker.Api.Endpoint::IncrementVolumeDouble(double, Base.ResultCallback)",
                Convert.ToHexString(new WireWriter().Double(0.5).ToArray()), true));
    }

    /// <summary>
    /// An incremental endpoint takes only increments, and a fixed endpoint no volume command
    /// </summary>
    [Fact]
    public async Task IncrementalAndFixedVolumesRefuseWhatTheyLackAsync()
    {
        await using TestCore core = await ConnectAsync(VolumeControlType.Incremental, false);
        RoonOwnedZone zone = core.Session.OwnedZone(s_ownKey);
        await Assert.ThrowsAsync<NotSupportedException>(() => zone.SetVolumeAsync(1, core.Token));
        await zone.IncrementVolumeAsync(-1, core.Token);
        await core.PublishAsync(OwnedEndpoint(VolumeControlType.Fixed, false));
        await Assert.ThrowsAsync<NotSupportedException>(() => zone.IncrementVolumeAsync(1, core.Token));
        await Assert.ThrowsAsync<NotSupportedException>(() => zone.SetVolumeAsync(1, core.Token));
        await core.Session.PingAsync(core.Token);

        AssertCalls(core.CallLog, new ExpectedCall(25, "Sooloos.Broker.Api.Endpoint::IncrementVolume(int)", "8fffffff7f", false));
    }

    /// <summary>
    /// Each play method sends the owned zone, the profile, its parameters and the resolved item to the transport
    /// </summary>
    [Fact]
    public async Task PlayMethodsSendTheOwnedZoneAndTheResolvedItemAsync()
    {
        await using TestCore core = await ConnectAsync(VolumeControlType.DigitalAttenuationDb, false);
        await core.PublishPlaylistsAsync();
        // Held until the end: releasing a result collects the fixture objects no root reaches
        Library library = core.Session.Service<Library>();
        await using RoonResult<TrackLite> track = await library.GetTrackLiteAsync(7, core.Token);
        await using RoonResult<AlbumLite> album = await library.GetAlbumLiteAsync(8, core.Token);
        await using RoonResult<PerformerLite> performer = await library.GetPerformerLiteAsync(9, core.Token);
        int held = core.CallLog.Count;
        RoonOwnedZone zone = core.Session.OwnedZone(s_ownKey);
        await using (RoonResult<PlayFeedback> feedback = await zone.PlayTrackAsync(7, [1], new PlayParameters(), false, core.Token))
            Assert.Null(feedback.Value);
        await using (RoonResult<PlayFeedback> feedback = await zone.PlayAlbumAsync(8, [1], new PlayParameters(), true, false, false, core.Token))
            Assert.Null(feedback.Value);
        await using (RoonResult<PlayFeedback> feedback = await zone.PlayPerformerAsync(9, [1], new PlayParameters(), true, false, core.Token))
            Assert.Null(feedback.Value);
        await using (RoonResult<PlayFeedback> feedback = await zone.PlaySwimAsync([1], new SwimParameters(), core.Token))
            Assert.Null(feedback.Value);
        await using (RoonResult<PlayFeedback> feedback = await zone.PlayAlbumQueryAsync([1], new PlayParameters(), new AlbumQueryCriteria(), false, core.Token))
            Assert.Null(feedback.Value);

        // The outbound types are defined in the order of their first use: PlayParameters 1, SwimParameters 2, AlbumQueryCriteria 3
        string common = Convert.ToHexString(new WireWriter().UInt64(30).ByteArray([1]).ToArray());
        string parameters = Convert.ToHexString(new WireWriter().UInt64(1).UInt32(1).Int32(1).Int32(0).ToArray());
        string swim = Convert.ToHexString(new WireWriter().UInt64(1).UInt32(2).Int32(1).Int32(0).ToArray());
        string criteria = Convert.ToHexString(new WireWriter().UInt64(1).UInt32(3).Int32(1).Int32(0).ToArray());
        AssertCalls(core.CallLog.Skip(held),
            new ExpectedCall(50, "Sooloos.Broker.Api.Library::GetTrackLite(long, Base.ResultCallback<Sooloos.Broker.Api.TrackLite>)", "07", true),
            new ExpectedCall(6, "Sooloos.Broker.Api.Transport::PlayTrack(Sooloos.Broker.Api.Zone, System.Sooid, Sooloos.Broker.Api.PlayParameters, Sooloos.Broker.Api.TrackBase, Base.ResultCallback<Sooloos.Broker.Api.PlayFeedback>)",
                common + parameters + "8166", true),
            new ExpectedCall(50, "Sooloos.Broker.Api.Library::GetAlbumLite(long, Base.ResultCallback<Sooloos.Broker.Api.AlbumLite>)", "08", true),
            new ExpectedCall(6, "Sooloos.Broker.Api.Transport::PlayAlbum(Sooloos.Broker.Api.Zone, System.Sooid, Sooloos.Broker.Api.PlayParameters, Sooloos.Broker.Api.AlbumBase, bool, bool, Base.ResultCallback<Sooloos.Broker.Api.PlayFeedback>)",
                common + parameters + "8170" + "01" + "00", true),
            new ExpectedCall(50, "Sooloos.Broker.Api.Library::GetPerformerLite(long, Base.ResultCallback<Sooloos.Broker.Api.PerformerLite>)", "09", true),
            new ExpectedCall(6, "Sooloos.Broker.Api.Transport::PlayPerformer(Sooloos.Broker.Api.Zone, System.Sooid, Sooloos.Broker.Api.PlayParameters, Sooloos.Broker.Api.PerformerBase, bool, Base.ResultCallback<Sooloos.Broker.Api.PlayFeedback>)",
                common + parameters + "817a" + "01", true),
            new ExpectedCall(6, "Sooloos.Broker.Api.Transport::PlaySwim(Sooloos.Broker.Api.Zone, System.Sooid, Sooloos.Broker.Api.SwimParameters, Base.ResultCallback<Sooloos.Broker.Api.PlayFeedback>)",
                common + swim, true),
            new ExpectedCall(6, "Sooloos.Broker.Api.Transport::PlayAlbumQuery(Sooloos.Broker.Api.Zone, System.Sooid, Sooloos.Broker.Api.PlayParameters, Sooloos.Broker.Api.AlbumQueryCriteria, Base.ResultCallback<Sooloos.Broker.Api.PlayFeedback>)",
                common + parameters + criteria, true));
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Connects a fixture whose device 10 owns the zone 30 through the endpoint 25, and answers the calls of the
    /// owned zone: the item lookups of the library with the fixture objects, the other calls with no value
    /// </summary>
    /// <param name="volume">The volume control of the endpoint</param>
    /// <param name="doubles">Whether the endpoint takes double volume units</param>
    /// <returns>The fixture</returns>
    private static async Task<TestCore> ConnectAsync(VolumeControlType volume, bool doubles)
    {
        TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        await core.PublishAsync(
            TestCore.Define(13, "Endpoint", new TestCore.MemberDefinition("EndpointId", 4), new TestCore.MemberDefinition("Zone", 23),
                new TestCore.MemberDefinition("Name", 20), new TestCore.MemberDefinition("Device", 23),
                new TestCore.MemberDefinition("VolumeControlType", 9), new TestCore.MemberDefinition("SupportsVolumeDouble", 2)),
            OwnedEndpoint(volume, doubles) with { Header = 3 },
            TestCore.Push(10, 4, new WireWriter().Int32(1).String("02:11:22:33:44:55").Int32(2).Boolean(true).Int32(3).UInt64(25).Int32(4).String("aa").Int32(0)),
            TestCore.Push(40, 7, new WireWriter().Int32(1).UInt64(25)));
        core.Responder = (target, signature) =>
        {
            WireWriter reply = new WireWriter().String("Success");
            if (signature.Contains("::GetTrackLite(", StringComparison.Ordinal))
                reply.UInt64(230);
            else if (signature.Contains("::GetAlbumLite(", StringComparison.Ordinal))
                reply.UInt64(240);
            else if (signature.Contains("::GetPerformerLite(", StringComparison.Ordinal))
                reply.UInt64(250);
            else if (target == 6)
                reply.UInt64(0);
            return reply.ToArray();
        };
        return core;
    }

    /// <summary>
    /// The endpoint 25 of the device 10 in the zone 30
    /// </summary>
    /// <param name="volume">Its volume control</param>
    /// <param name="doubles">Whether it takes double volume units</param>
    /// <returns>The UPDATEOBJ frame of the endpoint</returns>
    private static Frame OwnedEndpoint(VolumeControlType volume, bool doubles)
    {
        return TestCore.Push(25, 13, new WireWriter().Int32(1).ByteArray([25]).Int32(2).UInt64(30).Int32(3).String("aa")
            .Int32(4).UInt64(10).Int32(5).Int32((int)volume).Int32(6).Boolean(doubles).Int32(0));
    }

    /// <summary>
    /// Asserts the calls the session sent, in their order
    /// </summary>
    /// <param name="calls">The calls sent</param>
    /// <param name="expected">The calls expected</param>
    private static void AssertCalls(IEnumerable<TestCore.MethodCall> calls, params ExpectedCall[] expected)
    {
        TestCore.MethodCall[] sent = calls.ToArray();
        Assert.Equal(expected.Select(call => call.Target), sent.Select(call => call.Target));
        Assert.Equal(expected.Select(call => call.Signature), sent.Select(call => call.Signature));
        Assert.Equal(expected.Select(call => call.Arguments.ToLowerInvariant()), sent.Select(call => Convert.ToHexString(call.Arguments).ToLowerInvariant()));
        Assert.Equal(expected.Select(call => call.ExpectsResponse), sent.Select(call => call.ExpectsResponse));
    }

    #endregion

    #region Nested types

    /// <summary>
    /// A call the owned zone is expected to send
    /// </summary>
    /// <param name="Target">The id of the target object</param>
    /// <param name="Signature">The signature of the method</param>
    /// <param name="Arguments">The encoded arguments, in hexadecimal</param>
    /// <param name="ExpectsResponse">Whether the call waits for a reply</param>
    private sealed record ExpectedCall(ulong Target, string Signature, string Arguments, bool ExpectsResponse);

    #endregion
}
