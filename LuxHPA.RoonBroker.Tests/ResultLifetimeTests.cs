// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Api;
using LuxHPA.RoonBroker.Protocol;

namespace LuxHPA.RoonBroker.Tests;

/// <summary>
/// The retention of the objects of call results and pages
/// </summary>
public sealed class ResultLifetimeTests
{
    #region Public methods

    /// <summary>
    /// A reply waits for the objects of its result, and the disposal releases the whole graph
    /// </summary>
    [Fact]
    public async Task ReplyWaitsForItsResultPushAndDisposalReleasesEntireGraphAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        Task<RoonResult<Album>> pending = core.Session.Service<Library>().GetAlbumAsync(7, core.Token);
        await core.AlbumRequested.Task.WaitAsync(core.Token);
        await core.Session.PingAsync(core.Token);
        Assert.False(pending.IsCompleted);
        await core.PublishAlbumAsync();
        RoonResult<Album> result = await pending;
        Assert.Equal("Miles Davis", Assert.Single(result.Value!.MainPerformers!).Name);
        await result.DisposeAsync();
        Assert.Equal(new ulong[] { 100, 101, 102 }, core.ReleasedIds.OrderBy(id => id).ToArray());
        Assert.Throws<InvalidOperationException>(() => result.Value.MainPerformers);
    }

    /// <summary>
    /// Objects two results share stay retained until both are disposed
    /// </summary>
    [Fact]
    public async Task SharedResultStaysHeldUntilLastHandleIsDisposedAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        Task<RoonResult<Album>> pending = core.Session.Service<Library>().GetAlbumAsync(7, core.Token);
        await core.AlbumRequested.Task.WaitAsync(core.Token);
        await core.PublishAlbumAsync();
        RoonResult<Album> first = await pending;
        RoonResult<Album> second = await core.Session.Service<Library>().GetAlbumAsync(7, core.Token);
        await first.DisposeAsync();
        Assert.Empty(core.ReleasedIds);
        Assert.Equal("Miles Davis", Assert.Single(second.Value!.MainPerformers!).Name);
        await second.DisposeAsync();
        Assert.Equal(new ulong[] { 100, 101, 102 }, core.ReleasedIds.OrderBy(id => id).ToArray());
    }

    /// <summary>
    /// A caller that gives up on a call the Core has not answered yet leaves the session to the others, and the result
    /// that then arrives is released
    /// </summary>
    [Fact]
    public async Task ACallGivenUpLeavesTheSessionToTheOthersAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        Library library = core.Session.Service<Library>();
        using CancellationTokenSource caller = CancellationTokenSource.CreateLinkedTokenSource(core.Token);
        Task<RoonResult<Album>> given = library.GetAlbumAsync(7, caller.Token);
        await core.AlbumRequested.Task.WaitAsync(core.Token);
        await caller.CancelAsync();
        // A call not sent yet is given up at once
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => library.GetAlbumAsync(7, caller.Token));

        await core.Session.PingAsync(core.Token);
        await core.PublishAlbumAsync();
        await (await given).DisposeAsync();
        Assert.Equal(new ulong[] { 100, 101, 102 }, core.ReleasedIds.OrderBy(id => id).ToArray());
        Assert.Single(core.CallLog);
    }

    /// <summary>
    /// A page is asked for only after the collection in progress
    /// </summary>
    [Fact]
    public async Task PageIsAskedForOnlyAfterTheCollectionInProgressAsync()
    {
        await using TestCore core = await TestCore.ConnectAsync("02:11:22:33:44:55");
        Library library = core.Session.Service<Library>();
        // An object nothing holds, so the collection releases it
        await core.PublishAsync(TestCore.Push(60, 9, new WireWriter().Int32(1).Int32(1).Int32(2).Int32(2).Int32(0)) with { Header = 3 });
        core.HeldRelease = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Task collecting = core.Session.CollectAsync(core.Token);
        await core.Session.PingAsync(core.Token);
        Assert.Contains(60ul, core.ReleasedIds);

        // A page asked for now could claim objects the Core is releasing
        Task<ulong[]> retaining = core.Session.RetainPageAsync(library, 0, core.Token);
        await core.Session.PingAsync(core.Token);
        Assert.DoesNotContain(core.CallLog, call => call.Signature.Contains("::RetainPage(", StringComparison.Ordinal));

        core.HeldRelease.SetResult();
        await collecting;
        while (!core.CallLog.Any(call => call.Signature.Contains("::RetainPage(", StringComparison.Ordinal)))
            await core.Session.PingAsync(core.Token);

        // The fixture never answers the page: closing the session fails the wait
        await core.Session.DisposeAsync();
        await Assert.ThrowsAnyAsync<Exception>(() => retaining);
    }

    #endregion
}
