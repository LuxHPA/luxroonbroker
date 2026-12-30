// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Text.Json.Nodes;

namespace LuxHPA.RoonBroker.Raat;

/// <summary>
/// A player an endpoint shows to the Core as an audio device
/// </summary>
/// <remarks>The endpoint calls it from its own threads. The events must not be raised under a lock that the methods take:
/// the endpoint holds one of its own in both directions.</remarks>
public interface IRaatPlayer
{
    #region Events

    /// <summary>
    /// The output set up is gone, such as a player that left the network
    /// </summary>
    event Action? OutputLost;

    /// <summary>
    /// <see cref="Volume"/> changed, whoever changed it
    /// </summary>
    event Action? VolumeChanged;

    #endregion

    #region Methods

    /// <summary>
    /// Prepares the output for a format
    /// </summary>
    /// <param name="format">One of <see cref="Formats"/></param>
    /// <param name="cancellationToken">Cancelled when the Core gives the setup up</param>
    /// <returns>The task that completes when <see cref="Start"/> can be called</returns>
    /// <exception cref="RaatSetupException">The output cannot be prepared</exception>
    Task SetUpAsync(RaatFormat format, CancellationToken cancellationToken);

    /// <summary>
    /// Releases the output. Called after every <see cref="SetUpAsync"/>, also one that failed or was cancelled, and
    /// for a setup given up before it began.
    /// </summary>
    /// <returns>The task that completes when another setup can begin</returns>
    Task TearDownAsync();

    /// <summary>
    /// Starts playing a stream
    /// </summary>
    /// <param name="stream">The stream, read from the given sample on</param>
    /// <param name="sample">The first sample to play</param>
    /// <param name="timestamp">When that sample must be heard, a <see cref="System.Diagnostics.Stopwatch"/>
    /// timestamp at least <see cref="OutputDelay"/> ahead</param>
    void Start(RaatStream stream, long sample, long timestamp);

    /// <summary>
    /// Stops playing. A later <see cref="Start"/> of the same stream resumes from the sample heard at this moment.
    /// </summary>
    void Stop();

    /// <summary>
    /// Changes the volume
    /// </summary>
    /// <param name="value">The volume, from 0 to 100</param>
    void SetVolume(int value);

    /// <summary>
    /// Mutes or unmutes
    /// </summary>
    /// <param name="muted">True to mute</param>
    void SetMute(bool muted);

    #endregion

    #region Properties

    /// <summary>
    /// The identity of the device in the Core, the same at every start
    /// </summary>
    Guid Id { get; }

    /// <summary>
    /// The name of the device
    /// </summary>
    string Name { get; }

    /// <summary>
    /// The formats the output takes, at least one
    /// </summary>
    IReadOnlyList<RaatFormat> Formats { get; }

    /// <summary>
    /// The volume from 0 to 100, null for a player without a volume control
    /// </summary>
    RaatVolume? Volume { get; }

    /// <summary>
    /// The time from <see cref="Start"/> to the first sample heard. It stays the same while the output is set up.
    /// </summary>
    TimeSpan OutputDelay { get; }

    /// <summary>
    /// The elements of the signal path the Core shows, for the format set up
    /// </summary>
    JsonArray SignalPath { get; }

    /// <summary>
    /// The device configuration the Core stores in the endpoint, null before the first one. The player keeps it across
    /// starts.
    /// </summary>
    JsonObject? Configuration { get; set; }

    #endregion
}
