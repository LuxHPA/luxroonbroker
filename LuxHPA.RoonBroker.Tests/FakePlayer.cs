// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.RoonBroker.Raat;
using System.Text.Json.Nodes;

namespace LuxHPA.RoonBroker.Tests;

/// <summary>
/// A player without a device: it records what the endpoint asks for
/// </summary>
internal sealed class FakePlayer : IRaatPlayer
{
    #region Events

    /// <inheritdoc/>
    public event Action? OutputLost;

    /// <inheritdoc/>
    public event Action? VolumeChanged;

    #endregion

    #region Public methods

    /// <inheritdoc/>
    public Task SetUpAsync(RaatFormat format, CancellationToken cancellationToken)
    {
        this.Setup = format;
        return this.Failure == null ? Task.CompletedTask : Task.FromException(this.Failure);
    }

    /// <inheritdoc/>
    public Task TearDownAsync()
    {
        this.Setup = null;
        this.TornDown.Release();
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public void Start(RaatStream stream, long sample, long timestamp) => this.Playing = (stream, sample, timestamp);

    /// <inheritdoc/>
    public void Stop()
    {
        this.Playing!.Value.Stream.AddDropout(7);
        this.Playing = null;
    }

    /// <inheritdoc/>
    public void SetVolume(int value)
    {
        this.Volume = this.Volume! with { Value = value };
        this.VolumeChanged?.Invoke();
    }

    /// <inheritdoc/>
    public void SetMute(bool muted) => this.Volume = this.Volume! with { IsMuted = muted };

    #endregion

    #region Internal methods

    /// <summary>
    /// Loses the output
    /// </summary>
    internal void LoseOutput() => this.OutputLost?.Invoke();

    #endregion

    #region Properties

    /// <inheritdoc/>
    public Guid Id { get; } = Guid.NewGuid();

    /// <inheritdoc/>
    public string Name => "Test player";

    /// <inheritdoc/>
    public IReadOnlyList<RaatFormat> Formats { get; } = [new RaatFormat(false, 44100, 16, 2), new RaatFormat(true, 2822400, 1, 2)];

    /// <inheritdoc/>
    public RaatVolume? Volume { get; private set; } = new RaatVolume(0, false);

    /// <inheritdoc/>
    public TimeSpan OutputDelay => TimeSpan.FromMilliseconds(250);

    /// <inheritdoc/>
    public JsonArray SignalPath { get; } = [new JsonObject { ["type"] = "output" }];

    /// <inheritdoc/>
    public JsonObject? Configuration { get; set; }

    /// <summary>
    /// The format set up, null when released
    /// </summary>
    internal RaatFormat? Setup { get; private set; }

    /// <summary>
    /// The stream playing, its first sample and the timestamp of that sample, null when stopped
    /// </summary>
    internal (RaatStream Stream, long Sample, long Timestamp)? Playing { get; private set; }

    /// <summary>
    /// Released at every release of the output
    /// </summary>
    internal SemaphoreSlim TornDown { get; } = new SemaphoreSlim(0);

    /// <summary>
    /// The failure of the setups, null for none
    /// </summary>
    internal Exception? Failure { get; set; }

    #endregion
}
