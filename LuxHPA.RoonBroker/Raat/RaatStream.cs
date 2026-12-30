// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.RoonBroker.Raat;

/// <summary>
/// The samples of a track between the Core, which sends them a few seconds ahead, and the player. Every position is a
/// sample of the stream; for DSD it is a multiple of 8.
/// </summary>
/// <remarks>Samples already read stay until newer ones need their place, so that playback can resume from the sample
/// heard when it stopped, which the reader had passed</remarks>
public sealed class RaatStream
{
    #region Fields

    /// <summary>
    /// Guards the fields below
    /// </summary>
    private readonly object _sync = new object();

    /// <summary>
    /// The ring of the frames; the frame n is at n modulo <see cref="_capacity"/>
    /// </summary>
    private readonly byte[] _ring;

    /// <summary>
    /// The number of frames the ring holds
    /// </summary>
    private readonly long _capacity;

    /// <summary>
    /// The oldest frame in the ring
    /// </summary>
    private long _first;

    /// <summary>
    /// The frame after the newest one in the ring
    /// </summary>
    private long _end;

    /// <summary>
    /// The next frame to read, null before the first read. Later frames are never overwritten.
    /// </summary>
    private long? _next;

    /// <summary>
    /// The number of samples playback missed
    /// </summary>
    private long _dropped;

    /// <summary>
    /// The number of times samples of the stream were replaced
    /// </summary>
    private long _revision;

    /// <summary>
    /// Completes at the next write
    /// </summary>
    private TaskCompletionSource _written = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

    #endregion

    #region Constructor

    /// <summary>
    /// Creates an empty stream
    /// </summary>
    /// <param name="format">The sample format</param>
    /// <param name="capacity">The number of samples of one channel it holds</param>
    internal RaatStream(RaatFormat format, long capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        this.Format = format;
        this._capacity = (capacity + format.FrameSamples - 1) / format.FrameSamples;
        this._ring = GC.AllocateUninitializedArray<byte>(checked((int)(this._capacity * format.FrameBytes)));
    }

    #endregion

    #region Public methods

    /// <summary>
    /// Reads the frames from a sample on, waiting until the Core has sent the first of them. Frames no longer held are
    /// silence.
    /// </summary>
    /// <param name="sample">The first sample</param>
    /// <param name="buffer">Receives the frames, at least one</param>
    /// <param name="cancellationToken">Cancels the wait</param>
    /// <returns>The number of bytes read, a whole number of frames</returns>
    public async ValueTask<int> ReadAsync(long sample, Memory<byte> buffer, CancellationToken cancellationToken)
    {
        long frame = this.ToFrame(sample);
        int wanted = buffer.Length / this.Format.FrameBytes;
        ArgumentOutOfRangeException.ThrowIfZero(wanted, nameof(buffer));
        while (true)
        {
            Task written;
            lock (this._sync)
            {
                this._next = frame;
                if (frame < this._end)
                {
                    int count = (int)Math.Min(wanted, (frame < this._first ? this._first : this._end) - frame);
                    Memory<byte> target = buffer.Slice(0, count * this.Format.FrameBytes);
                    if (frame < this._first)
                        target.Span.Fill(this.Format.Silence);
                    else
                    {
                        Span<byte> head = this.Frames(frame, count, out Span<byte> tail);
                        head.CopyTo(target.Span);
                        tail.CopyTo(target.Span.Slice(head.Length));
                    }
                    this._next = frame + count;
                    return target.Length;
                }
                written = this._written.Task;
            }
            await written.WaitAsync(cancellationToken);
        }
    }

    /// <summary>
    /// Whether <see cref="ReadAsync"/> has the frame of a sample without a wait
    /// </summary>
    /// <param name="sample">The sample</param>
    /// <returns>True when the Core has sent the sample, or later ones</returns>
    public bool Holds(long sample)
    {
        long frame = this.ToFrame(sample);
        lock (this._sync)
            return frame < this._end;
    }

    /// <summary>
    /// Reports samples that were not there when they had to be heard; the Core shows them as a dropout
    /// </summary>
    /// <param name="samples">The number of samples of one channel</param>
    public void AddDropout(long samples)
    {
        lock (this._sync)
            this._dropped += samples;
    }

    #endregion

    #region Internal methods

    /// <summary>
    /// Writes frames that hold only some of the channels; the others are silent
    /// </summary>
    /// <param name="sample">The position of the first sample</param>
    /// <param name="data">The frames, with the channels present packed in order</param>
    /// <param name="samples">The number of samples of one channel</param>
    /// <param name="channels">The channels present, a bit each; -1 for all</param>
    /// <returns>The number of samples that found no place and were lost</returns>
    /// <exception cref="ArgumentException">The data is shorter than the samples, or they exceed the capacity</exception>
    internal long Write(long sample, ReadOnlySpan<byte> data, long samples, int channels)
    {
        long frame = this.ToFrame(sample);
        long count = this.ToFrame(samples);
        int channelBytes = this.Format.FrameBytes / this.Format.Channels;
        int present = Enumerable.Range(0, this.Format.Channels).Count(o => (channels >> o & 1) != 0);
        if (count > this._capacity || count * present * channelBytes > data.Length)
            throw new ArgumentException("The samples do not match the data or exceed the stream");
        lock (this._sync)
        {
            // An empty stream begins where it is written, and so does one whose frames are too old to matter
            if (this._first == this._end || frame - this._end >= this._capacity)
                this._first = this._end = frame;
            long skipped = Math.Clamp(this._first - frame, 0, count);
            long limit = (this._next ?? this._first) + this._capacity;
            long kept = Math.Clamp(limit - frame, skipped, count);
            if (kept > skipped)
            {
                if (frame + skipped < this._end)
                    this._revision++;
                // A gap before the new frames is silence
                if (frame > this._end)
                {
                    Span<byte> gap = this.Frames(this._end, frame - this._end, out Span<byte> gapTail);
                    gap.Fill(this.Format.Silence);
                    gapTail.Fill(this.Format.Silence);
                }
                Span<byte> head = this.Frames(frame + skipped, kept - skipped, out Span<byte> tail);
                ReadOnlySpan<byte> source = data.Slice((int)(skipped * present * channelBytes));
                if (present == this.Format.Channels)
                {
                    source.Slice(0, head.Length).CopyTo(head);
                    source.Slice(head.Length, tail.Length).CopyTo(tail);
                }
                else
                {
                    source = this.Expand(source, head, channels, channelBytes);
                    this.Expand(source, tail, channels, channelBytes);
                }
                this._end = Math.Max(this._end, frame + kept);
                this._first = Math.Max(this._first, this._end - this._capacity);
                this._written.SetResult();
                this._written = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            }
            return (count - kept) * this.Format.FrameSamples;
        }
    }

    /// <summary>
    /// Forgets the samples
    /// </summary>
    internal void Clear()
    {
        lock (this._sync)
        {
            this._first = this._end;
            this._revision++;
        }
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Converts a number of samples to frames
    /// </summary>
    /// <param name="samples">The samples of one channel</param>
    /// <returns>The frames</returns>
    /// <exception cref="ArgumentException">The samples are negative or end inside a frame</exception>
    private long ToFrame(long samples)
    {
        if (samples < 0 || samples % this.Format.FrameSamples != 0)
            throw new ArgumentException("The position is not a frame of the stream");
        return samples / this.Format.FrameSamples;
    }

    /// <summary>
    /// The place of consecutive frames in the ring
    /// </summary>
    /// <param name="frame">The first frame</param>
    /// <param name="count">The number of frames, at most the capacity</param>
    /// <param name="tail">The part after the end of the ring, at its beginning</param>
    /// <returns>The part up to the end of the ring</returns>
    private Span<byte> Frames(long frame, long count, out Span<byte> tail)
    {
        long slot = frame % this._capacity;
        int head = (int)Math.Min(count, this._capacity - slot);
        tail = this._ring.AsSpan(0, (int)(count - head) * this.Format.FrameBytes);
        return this._ring.AsSpan((int)slot * this.Format.FrameBytes, head * this.Format.FrameBytes);
    }

    /// <summary>
    /// Copies frames that hold only some of the channels
    /// </summary>
    /// <param name="source">The frames, with the channels present packed in order</param>
    /// <param name="target">Receives whole frames</param>
    /// <param name="channels">The channels present, a bit each</param>
    /// <param name="channelBytes">The bytes of one channel of a frame</param>
    /// <returns>The rest of the source</returns>
    private ReadOnlySpan<byte> Expand(ReadOnlySpan<byte> source, Span<byte> target, int channels, int channelBytes)
    {
        target.Fill(this.Format.Silence);
        for (int position = 0; position < target.Length; position += channelBytes)
        {
            if ((channels >> position / channelBytes % this.Format.Channels & 1) == 0)
                continue;
            source.Slice(0, channelBytes).CopyTo(target.Slice(position));
            source = source.Slice(channelBytes);
        }
        return source;
    }

    #endregion

    #region Properties

    /// <summary>
    /// The sample format
    /// </summary>
    public RaatFormat Format { get; }

    /// <summary>
    /// Changes when the Core drops the samples or writes some of them again: audio read before is no longer that of the
    /// stream
    /// </summary>
    public long Revision
    {
        get
        {
            lock (this._sync)
                return this._revision;
        }
    }

    /// <summary>
    /// The size of the ring in bytes
    /// </summary>
    internal long Size => this._ring.Length;

    /// <summary>
    /// The number of samples playback missed
    /// </summary>
    internal long Dropped
    {
        get
        {
            lock (this._sync)
                return this._dropped;
        }
    }

    #endregion
}
