// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Buffers;
using System.Buffers.Binary;

namespace XenoAtom.Logging.Writers;

/// <summary>
/// Keeps the latest messages in memory, as <see cref="LogRecord"/> values.
/// </summary>
/// <remarks>
/// <para>
/// The memory is allocated once by the constructor, and new messages replace the oldest ones. Use this writer to show recent
/// messages, to check messages in tests, or to keep the first messages of a program until another writer is available: see
/// <see cref="ReplayTo"/>.
/// </para>
/// <para>
/// All members are thread-safe. The messages can still be read after the writer is disposed, for example after the end of logging.
/// </para>
/// </remarks>
public sealed class MemoryLogWriter : LogWriter
{
    /// <summary>
    /// The default size of the memory in bytes: 1 MiB, for a few thousand messages.
    /// </summary>
    public const int DefaultCapacity = 1024 * 1024;

    private const int DefaultMaxRecordSize = 16 * 1024;

    private readonly Lock _lock = new();
    private readonly byte[] _ring;
    private readonly byte[] _record;
    private int _start;
    private int _length;
    private int _count;
    private long _overwrittenCount;

    /// <summary>
    /// Creates a writer with a memory of <see cref="DefaultCapacity"/>.
    /// </summary>
    public MemoryLogWriter() : this(DefaultCapacity)
    {
    }

    /// <summary>
    /// Creates a writer.
    /// </summary>
    /// <param name="capacity">
    /// The size of the memory in bytes. A message takes about 100 bytes, plus its text and its properties.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is less than 1024.</exception>
    public MemoryLogWriter(int capacity) : this(capacity, Math.Min(capacity, DefaultMaxRecordSize))
    {
    }

    /// <summary>
    /// Creates a writer.
    /// </summary>
    /// <param name="capacity">The size of the memory in bytes.</param>
    /// <param name="maxRecordSize">
    /// The maximum size of a message in bytes. A longer one is truncated: see <see cref="LogRecord.TryEncodeTruncated"/>.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="capacity"/> is less than 1024, or <paramref name="maxRecordSize"/> is less than 256 or more than
    /// <paramref name="capacity"/>.
    /// </exception>
    public MemoryLogWriter(int capacity, int maxRecordSize)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1024);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxRecordSize, 256);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(maxRecordSize, capacity);
        _ring = GC.AllocateUninitializedArray<byte>(capacity);
        _record = GC.AllocateUninitializedArray<byte>(maxRecordSize);
    }

    /// <summary>
    /// Gets the size of the memory in bytes.
    /// </summary>
    public int Capacity => _ring.Length;

    /// <summary>
    /// Gets the number of messages in memory.
    /// </summary>
    public int Count
    {
        get
        {
            lock (_lock)
            {
                return _count;
            }
        }
    }

    /// <summary>
    /// Gets the number of messages that newer ones replaced.
    /// </summary>
    public long OverwrittenCount
    {
        get
        {
            lock (_lock)
            {
                return _overwrittenCount;
            }
        }
    }

    /// <summary>
    /// Copies all messages, from the oldest to the newest.
    /// </summary>
    /// <returns>Consecutive records, to read with <see cref="LogRecord.Read(ReadOnlySpan{byte}, out LogRecord, out int)"/>.</returns>
    public byte[] ToArray()
    {
        lock (_lock)
        {
            var records = new byte[_length];
            CopyFromRing(_start, records);
            return records;
        }
    }

    /// <summary>
    /// Copies the newest messages that fit into a buffer, from the oldest to the newest. This method does not allocate.
    /// </summary>
    /// <param name="destination">The buffer.</param>
    /// <returns>The number of bytes written: consecutive records, to read with <see cref="LogRecord.Read(ReadOnlySpan{byte}, out LogRecord, out int)"/>.</returns>
    public int CopyLatestTo(Span<byte> destination)
    {
        lock (_lock)
        {
            var offset = _start;
            var length = _length;
            while (length > destination.Length)
            {
                var size = ReadRecordSize(offset);
                offset = Wrap(offset, size);
                length -= size;
            }

            CopyFromRing(offset, destination[..length]);
            return length;
        }
    }

    /// <summary>
    /// Gives all messages in memory to another writer, then flushes it.
    /// </summary>
    /// <param name="writer">The writer.</param>
    /// <returns>The number of messages, including those that the level or the filters of the writer reject.</returns>
    /// <remarks>
    /// To lose nothing when a writer becomes available after the start of a program, add it to the configuration, call
    /// <see cref="LogManagerConfig.ApplyChanges"/>, then <see cref="LogManager.Flush()"/>, then this method. The flush waits for the
    /// messages logged before the change that are not in memory yet, and must return <see langword="true"/>. A message logged after
    /// the change can be written twice, with the same <see cref="LogMessage.SequenceId"/>, and new messages can be written between
    /// the replayed ones. The writer must not be disposed during the call.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="writer"/> is this writer.</exception>
    public int ReplayTo(LogWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (writer == this)
        {
            throw new ArgumentException("A writer cannot receive its own messages.", nameof(writer));
        }

        ReadOnlySpan<byte> records = ToArray();
        var count = 0;
        while (LogRecord.Read(records, out var record, out var size) == OperationStatus.Done)
        {
            writer.Dispatch(record);
            records = records[size..];
            count++;
        }

        writer.Flush();
        return count;
    }

    /// <summary>
    /// Removes all messages.
    /// </summary>
    public void Clear()
    {
        lock (_lock)
        {
            _start = 0;
            _length = 0;
            _count = 0;
        }
    }

    /// <inheritdoc />
    protected override void Log(LogMessage logMessage)
    {
        lock (_lock)
        {
            if (!LogRecord.TryEncodeTruncated(logMessage, _record, out var size))
            {
                return;
            }

            while (_ring.Length - _length < size)
            {
                var oldestSize = ReadRecordSize(_start);
                _start = Wrap(_start, oldestSize);
                _length -= oldestSize;
                _count--;
                _overwrittenCount++;
            }

            var end = Wrap(_start, _length);
            var firstLength = Math.Min(size, _ring.Length - end);
            _record.AsSpan(0, firstLength).CopyTo(_ring.AsSpan(end));
            _record.AsSpan(firstLength, size - firstLength).CopyTo(_ring);
            _length += size;
            _count++;
        }
    }

    // The sum can exceed the range of an integer
    private int Wrap(int offset, int length) => (int)(((long)offset + length) % _ring.Length);

    private int ReadRecordSize(int offset)
    {
        Span<byte> size = stackalloc byte[sizeof(int)];
        CopyFromRing(offset, size);
        return BinaryPrimitives.ReadInt32LittleEndian(size);
    }

    private void CopyFromRing(int offset, Span<byte> destination)
    {
        var firstLength = Math.Min(destination.Length, _ring.Length - offset);
        _ring.AsSpan(offset, firstLength).CopyTo(destination);
        _ring.AsSpan(0, destination.Length - firstLength).CopyTo(destination[firstLength..]);
    }
}
