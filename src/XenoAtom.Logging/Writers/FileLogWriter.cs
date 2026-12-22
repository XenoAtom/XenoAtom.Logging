// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Buffers;
using System.Globalization;
using System.Runtime.ExceptionServices;
using System.Text;
using XenoAtom.Logging.Formatters;
using XenoAtom.Logging.Helpers;

namespace XenoAtom.Logging.Writers;

/// <summary>
/// Writes formatted log messages to a file with optional rolling and retention policies.
/// </summary>
/// <remarks>
/// Concurrent writes are synchronized by this writer. Configure options up front and avoid mutating writer state while
/// logging is active.
/// </remarks>
public class FileLogWriter : LogWriter
{
    private const int FailedRollRetryDelayInMilliseconds = 1000;

    // Not an object: the compiler can then use one local for both the flag of the lock and an exception filter around it, which
    // clears the flag before the lock is released
    private readonly Lock _syncObject = new();
    private readonly string _filePath;
    private readonly string _directoryPath;
    private readonly string _archiveFileNamePrefix;
    private readonly string _archiveFileExtension;
    private readonly long? _fileSizeLimitBytes;
    private readonly FileRollingInterval _rollingInterval;
    private readonly int? _retainedFileCountLimit;
    private readonly bool _autoFlush;
    private readonly bool _useSegments;
    private readonly FileShare _fileShare;
    private readonly int _fileBufferSize;
    private readonly FileOptions _fileOptions;
    private readonly bool _flushToDisk;
    private readonly FileArchiveTimestampMode _archiveTimestampMode;
    private readonly Func<FileArchiveFileNameContext, string>? _archiveFileNameFormatter;
    private readonly string? _archiveTimestampFormat;
    private readonly FileLogWriterFailureMode _failureMode;
    private readonly Action<FileLogWriterFailureContext>? _failureHandler;
    private readonly int _retryCount;
    private readonly TimeSpan _retryDelay;

    private FileStream? _stream;
    private long _currentFileLength;
    private long _currentIntervalKey;
    private long _nextRollAttempt = long.MinValue;
    private long _incompleteWritePosition = -1;
    private string? _lastArchiveBaseName;
    private long _nextArchiveSequence;
    private bool _disposed;
    private volatile LogMessageProcessor? _processor; // Null if this writer is not in a configuration

    /// <summary>
    /// Initializes a new instance of <see cref="FileLogWriter"/> with default file options.
    /// </summary>
    /// <param name="filePath">The destination file path.</param>
    public FileLogWriter(string filePath) : this(new FileLogWriterOptions(filePath))
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="FileLogWriter"/>.
    /// </summary>
    /// <param name="options">Options used to configure file writing behavior.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">An option has an invalid value.</exception>
    public FileLogWriter(FileLogWriterOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(options.Encoding);
        ArgumentNullException.ThrowIfNull(options.Formatter);
        ArgumentNullException.ThrowIfNull(options.NewLine);
        if (!Enum.IsDefined(options.RollingInterval) || !Enum.IsDefined(options.ArchiveTimestampMode) || !Enum.IsDefined(options.FailureMode))
        {
            throw new ArgumentOutOfRangeException(nameof(options), "A file writer option has an undefined enum value.");
        }

        if (options.FileSizeLimitBytes.HasValue && options.FileSizeLimitBytes.Value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "FileSizeLimitBytes must be greater than zero.");
        }

        if (options.FileBufferSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "FileBufferSize must be greater than zero.");
        }

        if (options.RetainedFileCountLimit < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "RetainedFileCountLimit must be greater than or equal to zero.");
        }

        if (options.RetryCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "RetryCount must be greater than or equal to zero.");
        }

        if (options.RetryDelay < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "RetryDelay must be greater than or equal to zero.");
        }

        _filePath = Path.GetFullPath(options.FilePath);
        _directoryPath = Path.GetDirectoryName(_filePath) ?? Directory.GetCurrentDirectory();
        _archiveFileNamePrefix = Path.GetFileNameWithoutExtension(_filePath);
        _archiveFileExtension = Path.GetExtension(_filePath);

        Directory.CreateDirectory(_directoryPath);

        Encoding = options.Encoding;
        NewLine = options.NewLine;
        Formatter = options.Formatter;

        _fileSizeLimitBytes = options.FileSizeLimitBytes;
        _rollingInterval = options.RollingInterval;
        _retainedFileCountLimit = options.RetainedFileCountLimit;
        _autoFlush = options.AutoFlush;
        _useSegments = options.UseSegments;
        _fileShare = options.FileShare;
        _fileBufferSize = options.FileBufferSize;
        _fileOptions = options.FileOptions;
        _flushToDisk = options.FlushToDisk;
        _archiveTimestampMode = options.ArchiveTimestampMode;
        _archiveFileNameFormatter = options.ArchiveFileNameFormatter;
        _archiveTimestampFormat = _archiveFileNameFormatter is null
            || _archiveFileNameFormatter == FileArchiveFileNameFormatters.Default
            || _archiveFileNameFormatter == FileArchiveFileNameFormatters.DateTimeWithMilliseconds
            ? "yyyy-MM-dd-HH_mm_ss_fff"
            : _archiveFileNameFormatter == FileArchiveFileNameFormatters.DateTime
                ? "yyyy-MM-dd-HH_mm_ss"
                : _archiveFileNameFormatter == FileArchiveFileNameFormatters.Compact ? "yyyyMMddHHmmssfff" : null;
        _failureMode = options.FailureMode;
        _failureHandler = options.FailureHandler;
        _retryCount = options.RetryCount;
        _retryDelay = options.RetryDelay;

        try
        {
            EnsureStream();
            if (options.RollOnStartup && _currentFileLength > 0)
            {
                RollOnStartup();
            }

            // The content that remains can be of a previous interval
            _currentIntervalKey = GetIntervalKey(_currentFileLength > 0 ? File.GetLastWriteTimeUtc(_filePath) : DateTime.UtcNow, _rollingInterval);
        }
        catch
        {
            _stream?.Dispose();
            _stream = null;
            throw;
        }
    }

    /// <summary>
    /// Gets the destination file path.
    /// </summary>
    public string FilePath => _filePath;

    /// <summary>
    /// Gets the encoding used to persist log text.
    /// </summary>
    public Encoding Encoding { get; }

    /// <summary>
    /// Gets the newline appended after each entry.
    /// </summary>
    public string NewLine { get; }

    /// <summary>
    /// Gets the formatter used to render a log message before writing.
    /// </summary>
    /// <remarks>
    /// Set this property through <see cref="FileLogWriterOptions.Formatter"/> to avoid concurrent mutation while logging.
    /// </remarks>
    public LogFormatter Formatter { get; init; }

    /// <summary>
    /// Gets the configured file size limit in bytes.
    /// </summary>
    public long? FileSizeLimitBytes => _fileSizeLimitBytes;

    /// <summary>
    /// Gets the configured rolling interval.
    /// </summary>
    public FileRollingInterval RollingInterval => _rollingInterval;

    /// <summary>
    /// Gets the configured archive retention limit.
    /// </summary>
    public int? RetainedFileCountLimit => _retainedFileCountLimit;

    /// <summary>
    /// Gets the configured failure mode used for write/roll I/O errors.
    /// </summary>
    public FileLogWriterFailureMode FailureMode => _failureMode;

    /// <summary>
    /// Gets a value indicating whether flush operations force writes to durable storage.
    /// </summary>
    public bool FlushToDisk => _flushToDisk;

    /// <summary>
    /// Gets the clock mode used to generate archive file timestamps.
    /// </summary>
    public FileArchiveTimestampMode ArchiveTimestampMode => _archiveTimestampMode;

    /// <summary>
    /// Flushes the underlying stream.
    /// </summary>
    public override void Flush()
    {
        lock (_syncObject)
        {
            if (_disposed)
            {
                return;
            }

            if (_stream is { } stream)
            {
                RecoverIncompleteWrite(stream);
                FlushStream(stream, _flushToDisk);
            }
        }
    }

    /// <summary>
    /// Disposes this writer and closes the underlying file stream.
    /// </summary>
    public override void Dispose()
    {
        lock (_syncObject)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            if (_stream is { } stream)
            {
                _stream = null;
                try
                {
                    RecoverIncompleteWrite(stream);
                    FlushStream(stream, _flushToDisk);
                }
                finally
                {
                    stream.Dispose();
                }
            }
        }
    }

    internal override void Configure(LogMessageProcessor processor)
    {
        base.Configure(processor);
        _processor = processor;
    }

    /// <inheritdoc />
    protected sealed override void Log(LogMessage logMessage)
    {
        using var formatterBuffer = new LogFormatterBuffer();
        var segments = new LogMessageFormatSegments(_useSegments);
        char[]? strippedBuffer = null;

        try
        {
            var formatter = Formatter;
            var text = formatterBuffer.Format(logMessage, formatter, ref segments);
            if (logMessage.IsMarkup && !formatter.HandlesMarkup && text.Length > 0)
            {
                strippedBuffer = ArrayPool<char>.Shared.Rent(MarkupStripper.GetMaxOutputLength(text.Length));
                var charsWritten = MarkupStripper.Strip(text, strippedBuffer);
                text = strippedBuffer.AsSpan(0, charsWritten);
            }

            WriteEntry(logMessage.Timestamp, text);
        }
        finally
        {
            if (strippedBuffer is not null)
            {
                ArrayPool<char>.Shared.Return(strippedBuffer);
            }

            segments.Dispose();
        }
    }

    private void WriteEntry(DateTime timestamp, ReadOnlySpan<char> text)
    {
        using var encoderBuffer = new LogEncoderBuffer();
        var entryBytes = encoderBuffer.Encode(text, NewLine, Encoding);

        Exception? rollException = null;
        var isWritten = false;
        var attempt = 0;
        while (true)
        {
            try
            {
                lock (_syncObject)
                {
                    ThrowIfDisposed();
                    EnsureStream();

                    if (!isWritten)
                    {
                        RecoverIncompleteWrite(_stream!);
                        // A file that cannot be rolled continues to receive messages
                        rollException = RollIfNeeded(entryBytes.Length, timestamp);
                        // Rolling may have closed the old stream but failed to reopen the active file.
                        EnsureStream();

                        // A failed Write can have persisted a prefix. Roll it back before any retry or later entry.
                        _incompleteWritePosition = _stream!.Position;
                        _stream.Write(entryBytes);
                        _incompleteWritePosition = -1;
                        _currentFileLength += entryBytes.Length;
                        isWritten = true;
                    }

                    if (_autoFlush)
                    {
                        FlushStream(_stream!, _flushToDisk);
                    }
                }

                break;
            }
            catch (Exception exception) when (IsFileFailure(exception))
            {
                attempt++;
                var shouldRetry = _failureMode == FileLogWriterFailureMode.Retry && attempt <= _retryCount;
                _failureHandler?.Invoke(new FileLogWriterFailureContext(_filePath, attempt, exception, shouldRetry));

                switch (_failureMode)
                {
                    case FileLogWriterFailureMode.Throw:
                        throw;
                    case FileLogWriterFailureMode.Ignore:
                        return;
                    case FileLogWriterFailureMode.Retry:
                        if (!shouldRetry)
                        {
                            throw;
                        }

                        if (_retryDelay > TimeSpan.Zero)
                        {
                            Thread.Sleep(_retryDelay);
                        }
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(_failureMode), _failureMode, null);
                }
            }
        }

        if (rollException is not null)
        {
            _failureHandler?.Invoke(new FileLogWriterFailureContext(_filePath, 1, rollException, false));
            if (_failureMode != FileLogWriterFailureMode.Ignore || !IsFileFailure(rollException))
            {
                ExceptionDispatchInfo.Throw(rollException);
            }
        }
    }

    private static bool IsFileFailure(Exception exception) => exception is IOException or UnauthorizedAccessException;

    private void RollOnStartup()
    {
        try
        {
            RollFile(GetStartupArchiveTimestamp());
        }
        catch (Exception exception)
        {
            if (_failureMode != FileLogWriterFailureMode.Throw && IsFileFailure(exception))
            {
                // Continue the existing file
                _failureHandler?.Invoke(new FileLogWriterFailureContext(_filePath, 1, exception, false));
                return;
            }

            throw;
        }
    }

    /// <summary>
    /// Archives the current file if its interval ended or if an entry does not fit into it.
    /// </summary>
    /// <returns>The exception that prevented it, or <see langword="null"/>.</returns>
    private Exception? RollIfNeeded(int entryLength, DateTime timestamp)
    {
        var intervalKey = GetIntervalKey(timestamp, _rollingInterval);
        if (_currentFileLength == 0)
        {
            _currentIntervalKey = GetCurrentIntervalKey();
            return null;
        }

        if (intervalKey != _currentIntervalKey)
        {
            // The clock decides, and not the message, which can be a record of another day. The file is rolled once if the clock
            // was wrong and is set back.
            intervalKey = GetCurrentIntervalKey();
        }

        var isDue = intervalKey != _currentIntervalKey || _currentFileLength + entryLength > _fileSizeLimitBytes;
        if (!isDue || Environment.TickCount64 < _nextRollAttempt)
        {
            return null;
        }

        try
        {
            RollFile(timestamp);
            _currentIntervalKey = intervalKey;
            return null;
        }
        catch (Exception exception)
        {
            _nextRollAttempt = Environment.TickCount64 + FailedRollRetryDelayInMilliseconds;
            return exception;
        }
    }

    private long GetCurrentIntervalKey()
        => _rollingInterval == FileRollingInterval.None ? 0 : GetIntervalKey(_processor?.GetUtcNow().UtcDateTime ?? DateTime.UtcNow, _rollingInterval);

    private void RollFile(DateTime timestamp)
    {
        if (_stream is { } previousStream)
        {
            // If this fails, the stream stays open because it still contains messages
            FlushStream(previousStream, _flushToDisk);
            _stream = null;
            previousStream.Dispose();
        }

        bool isArchived;
        try
        {
            isArchived = TryMoveCurrentFileToArchive(timestamp);
        }
        finally
        {
            EnsureStream();
        }

        if (isArchived)
        {
            ApplyRetentionPolicy();
        }
    }

    private bool TryMoveCurrentFileToArchive(DateTime timestamp)
    {
        var archiveTimestamp = _archiveTimestampMode switch
        {
            FileArchiveTimestampMode.Utc => timestamp.Kind == DateTimeKind.Utc ? timestamp : timestamp.ToUniversalTime(),
            FileArchiveTimestampMode.Local => timestamp.Kind == DateTimeKind.Local ? timestamp : timestamp.ToLocalTime(),
            _ => throw new ArgumentOutOfRangeException(nameof(_archiveTimestampMode), _archiveTimestampMode, null)
        };

        var baseName = GetArchiveFileName(archiveTimestamp, 0);
        var sequence = baseName == _lastArchiveBaseName ? _nextArchiveSequence : GetNextArchiveSequence(baseName);
        var attemptedFileNames = new HashSet<string>(StringComparer.Ordinal);
        while (true)
        {
            var archiveFileName = sequence == 0 ? baseName : GetArchiveFileName(archiveTimestamp, sequence);
            if (sequence > 0 && archiveFileName == baseName)
            {
                archiveFileName = AppendSequenceSuffix(archiveFileName, sequence);
            }

            if (!attemptedFileNames.Add(archiveFileName))
            {
                archiveFileName = AppendSequenceSuffix(archiveFileName, sequence);
                if (!attemptedFileNames.Add(archiveFileName))
                {
                    sequence++;
                    continue;
                }
            }

            var archivePath = Path.Combine(_directoryPath, archiveFileName);
            try
            {
                File.Move(_filePath, archivePath, overwrite: false);
                _lastArchiveBaseName = baseName;
                _nextArchiveSequence = checked(sequence + 1);
                return true;
            }
            catch (FileNotFoundException)
            {
                return false;
            }
            catch (IOException) when (File.Exists(archivePath))
            {
                // A process created the same archive name concurrently, retry with next suffix.
            }

            sequence++;
        }
    }

    private long GetNextArchiveSequence(string baseName)
    {
        if (_archiveTimestampFormat is null || !TryReadArchiveName(baseName, out var timestamp, out _))
        {
            return 0;
        }

        var sequence = 0L;
        foreach (var path in Directory.EnumerateFiles(_directoryPath, $"{_archiveFileNamePrefix}.*{_archiveFileExtension}"))
        {
            if (TryReadArchiveName(path, out var otherTimestamp, out var otherSequence) && timestamp == otherTimestamp)
            {
                sequence = Math.Max(sequence, checked(otherSequence + 1));
            }
        }

        return sequence;
    }

    private string GetArchiveFileName(DateTime archiveTimestamp, long sequence)
    {
        var context = new FileArchiveFileNameContext(_archiveFileNamePrefix, _archiveFileExtension, archiveTimestamp, sequence);
        var formatter = _archiveFileNameFormatter;
        var archiveFileName = formatter is null
            ? FileArchiveFileNameFormatters.Default(context)
            : formatter(context);

        if (string.IsNullOrWhiteSpace(archiveFileName))
        {
            throw new InvalidOperationException("ArchiveFileNameFormatter returned null, empty, or whitespace.");
        }

        if (!string.Equals(Path.GetFileName(archiveFileName), archiveFileName, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("ArchiveFileNameFormatter must return a file name, not a path.");
        }

        return archiveFileName;
    }

    private static string AppendSequenceSuffix(string archiveFileName, long sequence)
    {
        var extension = Path.GetExtension(archiveFileName);
        var extensionLength = extension.Length;
        var baseFileName = extensionLength == 0
            ? archiveFileName
            : archiveFileName.Substring(0, archiveFileName.Length - extensionLength);
        return $"{baseFileName}.{sequence.ToString(CultureInfo.InvariantCulture)}{extension}";
    }

    private void ApplyRetentionPolicy()
    {
        var retainedFileCountLimit = _retainedFileCountLimit;
        if (!retainedFileCountLimit.HasValue)
        {
            return;
        }

        var pattern = $"{_archiveFileNamePrefix}.*{_archiveFileExtension}";
        var files = Directory.GetFiles(_directoryPath, pattern, SearchOption.TopDirectoryOnly);
        if (_archiveTimestampFormat is not null)
        {
            files = Array.FindAll(files, path => TryReadArchiveName(path, out _, out _));
        }

        if (files.Length <= retainedFileCountLimit.Value)
        {
            return;
        }

        Array.Sort(files, CompareArchiveNames);

        Exception? firstException = null;
        for (var index = retainedFileCountLimit.Value; index < files.Length; index++)
        {
            try
            {
                File.Delete(files[index]);
            }
            catch (Exception exception) when (IsFileFailure(exception))
            {
                firstException ??= exception;
            }
        }

        if (firstException is not null)
        {
            ExceptionDispatchInfo.Throw(firstException);
        }
    }

    private int CompareArchiveNames(string left, string right)
    {
        if (_archiveTimestampFormat is null)
        {
            return string.CompareOrdinal(right, left);
        }

        TryReadArchiveName(left, out var leftTimestamp, out var leftSequence);
        TryReadArchiveName(right, out var rightTimestamp, out var rightSequence);
        var comparison = rightTimestamp.CompareTo(leftTimestamp);
        return comparison != 0 ? comparison : rightSequence.CompareTo(leftSequence);
    }

    private bool TryReadArchiveName(string archivePath, out DateTime timestamp, out long sequence)
    {
        timestamp = default;
        sequence = 0;
        var name = Path.GetFileName(archivePath.AsSpan());
        var prefixLength = _archiveFileNamePrefix.Length;
        if (name.Length <= prefixLength + 1 + _archiveFileExtension.Length
            || !name.StartsWith(_archiveFileNamePrefix, StringComparison.Ordinal)
            || name[prefixLength] != '.'
            || !name.EndsWith(_archiveFileExtension, StringComparison.Ordinal))
        {
            return false;
        }

        var stamp = name.Slice(prefixLength + 1, name.Length - prefixLength - 1 - _archiveFileExtension.Length);
        var separator = stamp.IndexOf('.');
        if (separator >= 0)
        {
            if (!long.TryParse(stamp[(separator + 1)..], NumberStyles.None, CultureInfo.InvariantCulture, out sequence) || sequence == 0)
            {
                return false;
            }

            stamp = stamp[..separator];
        }

        return DateTime.TryParseExact(stamp, _archiveTimestampFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out timestamp);
    }

    private DateTime GetStartupArchiveTimestamp()
    {
        var timestamp = File.GetCreationTimeUtc(_filePath);
        if (timestamp <= DateTime.MinValue)
        {
            timestamp = DateTime.UtcNow;
        }

        return timestamp;
    }

    private static long GetIntervalKey(DateTime timestamp, FileRollingInterval interval)
    {
        if (interval == FileRollingInterval.None)
        {
            return 0;
        }

        var utcTimestamp = timestamp.Kind == DateTimeKind.Utc ? timestamp : timestamp.ToUniversalTime();
        return interval switch
        {
            FileRollingInterval.Hourly => utcTimestamp.Ticks / TimeSpan.TicksPerHour,
            FileRollingInterval.Daily => utcTimestamp.Ticks / TimeSpan.TicksPerDay,
            _ => throw new ArgumentOutOfRangeException(nameof(interval), interval, null)
        };
    }

    private FileStream OpenFileStream()
    {
        return new FileStream(
            _filePath,
            FileMode.Append,
            FileAccess.Write,
            _fileShare,
            _fileBufferSize,
            _fileOptions);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(FileLogWriter));
        }
    }

    private void EnsureStream()
    {
        if (_stream is not null)
        {
            return;
        }

        Directory.CreateDirectory(_directoryPath);
        _stream = OpenFileStream();
        _currentFileLength = _stream.Length;
    }

    private void RecoverIncompleteWrite(FileStream stream)
    {
        if (_incompleteWritePosition < 0)
        {
            return;
        }

        // SetLength also flushes any buffered prefix. If recovery fails, keep the position so no later entry is appended
        // to an incomplete record. As with rolling, this requires a single writer for the file.
        stream.SetLength(_incompleteWritePosition);
        stream.Position = _incompleteWritePosition;
        _currentFileLength = _incompleteWritePosition;
        _incompleteWritePosition = -1;
    }

    /// <summary>
    /// Flushes a stream, optionally forcing writes to durable storage.
    /// </summary>
    /// <param name="stream">The stream to flush.</param>
    /// <param name="flushToDisk">Whether to force writes to durable storage.</param>
    protected virtual void FlushStream(FileStream stream, bool flushToDisk)
    {
        if (flushToDisk)
        {
            stream.Flush(flushToDisk: true);
        }
        else
        {
            stream.Flush();
        }
    }
}
