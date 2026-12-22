// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace XenoAtom.Logging;

/// <inheritdoc />
public sealed partial class Logger
{
    [SkipLocalsInit]
    internal readonly ref struct InterpolatedLogMessageInternal
    {
        private readonly LogMessageInternal? _message;

        /// <summary>
        /// Creates a message for the current configuration of the logger.
        /// </summary>
        /// <returns>The message, or <see langword="null"/> if it is dropped or if logging was just shut down.</returns>
        private static LogMessageInternal? TryCreateMessage(
            Logger logger,
            LogLevel level,
            LogEventId eventId,
            LogPropertiesSnapshot properties,
            object? attachment,
            bool isMarkup,
            int initialTextCapacity)
        {
            if (logger.State is { } state)
            {
                // A dropped message also takes a sequence id, which makes it visible as a gap
                var processor = state.Processor;
                var sequenceId = processor.NextSequenceId();
                var thread = LogThreadState.Current;
                if (processor.TryRent(thread, level, state.OverflowMode, out var message))
                {
                    message.Initialize(
                        thread,
                        logger,
                        level,
                        processor.TimeProvider,
                        sequenceId,
                        LogScopeContext.CaptureSnapshot(),
                        eventId,
                        properties,
                        attachment,
                        isMarkup,
                        CultureInfo.InvariantCulture,
                        initialTextCapacity);
                    return message;
                }
            }

            properties.Dispose();
            return null;
        }

        private InterpolatedLogMessageInternal(
            Logger logger,
            LogLevel level,
            LogEventId eventId,
            LogPropertiesSnapshot properties,
            object? attachment,
            bool isMarkup)
        {
            _message = TryCreateMessage(logger, level, eventId, properties, attachment, isMarkup, initialTextCapacity: 0);
        }

        public InterpolatedLogMessageInternal(Logger logger, LogLevel level, string msg)
            : this(logger, level, LogEventId.Empty, LogPropertiesSnapshot.Empty, attachment: null, isMarkup: false)
        {
            _message?.AppendLiteral(msg);
        }

        public InterpolatedLogMessageInternal(Logger logger, LogLevel level, LogProperties properties, string msg)
            : this(logger, level, LogEventId.Empty, properties.Snapshot(), attachment: null, isMarkup: false)
        {
            _message?.AppendLiteral(msg);
        }

        public InterpolatedLogMessageInternal(Logger logger, LogLevel level, LogEventId eventId, string msg)
            : this(logger, level, eventId, LogPropertiesSnapshot.Empty, attachment: null, isMarkup: false)
        {
            _message?.AppendLiteral(msg);
        }

        public InterpolatedLogMessageInternal(Logger logger, LogLevel level, LogEventId eventId, LogProperties properties, string msg)
            : this(logger, level, eventId, properties.Snapshot(), attachment: null, isMarkup: false)
        {
            _message?.AppendLiteral(msg);
        }

        public InterpolatedLogMessageInternal(Logger logger, LogLevel level, object? attachment, string msg)
            : this(logger, level, LogEventId.Empty, LogPropertiesSnapshot.Empty, attachment, isMarkup: false)
        {
            _message?.AppendLiteral(msg);
        }

        public InterpolatedLogMessageInternal(Logger logger, LogLevel level, object? attachment, LogProperties properties, string msg)
            : this(logger, level, LogEventId.Empty, properties.Snapshot(), attachment, isMarkup: false)
        {
            _message?.AppendLiteral(msg);
        }

        public InterpolatedLogMessageInternal(Logger logger, LogLevel level, LogEventId eventId, object? attachment, string msg)
            : this(logger, level, eventId, LogPropertiesSnapshot.Empty, attachment, isMarkup: false)
        {
            _message?.AppendLiteral(msg);
        }

        public InterpolatedLogMessageInternal(Logger logger, LogLevel level, LogEventId eventId, object? attachment, LogProperties properties, string msg)
            : this(logger, level, eventId, properties.Snapshot(), attachment, isMarkup: false)
        {
            _message?.AppendLiteral(msg);
        }

        internal InterpolatedLogMessageInternal(
            Logger logger,
            LogLevel level,
            LogEventId eventId,
            LogPropertiesSnapshot properties,
            object? attachment,
            bool isMarkup,
            ReadOnlySpan<char> msg)
            : this(logger, level, eventId, properties, attachment, isMarkup)
        {
            _message?.AppendLiteral(msg);
        }

        public InterpolatedLogMessageInternal(
            LogLevel level,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int literalLength,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int formattedCount,
            Logger logger,
            out bool enabled)
            : this(level, literalLength, formattedCount, LogEventId.Empty, attachment: null, isMarkup: false, logger, properties: default, hasProperties: false, out enabled)
        {
        }

        public InterpolatedLogMessageInternal(
            LogLevel level,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int literalLength,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int formattedCount,
            Logger logger,
            LogProperties properties,
            out bool enabled)
            : this(level, literalLength, formattedCount, LogEventId.Empty, attachment: null, isMarkup: false, logger, properties, hasProperties: true, out enabled)
        {
        }

        public InterpolatedLogMessageInternal(
            LogLevel level,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int literalLength,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int formattedCount,
            LogEventId eventId,
            Logger logger,
            out bool enabled)
            : this(level, literalLength, formattedCount, eventId, attachment: null, isMarkup: false, logger, properties: default, hasProperties: false, out enabled)
        {
        }

        public InterpolatedLogMessageInternal(
            LogLevel level,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int literalLength,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int formattedCount,
            LogEventId eventId,
            Logger logger,
            LogProperties properties,
            out bool enabled)
            : this(level, literalLength, formattedCount, eventId, attachment: null, isMarkup: false, logger, properties, hasProperties: true, out enabled)
        {
        }

        public InterpolatedLogMessageInternal(
            LogLevel level,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int literalLength,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int formattedCount,
            object? attachment,
            Logger logger,
            out bool enabled)
            : this(level, literalLength, formattedCount, LogEventId.Empty, attachment, isMarkup: false, logger, properties: default, hasProperties: false, out enabled)
        {
        }

        public InterpolatedLogMessageInternal(
            LogLevel level,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int literalLength,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int formattedCount,
            object? attachment,
            Logger logger,
            LogProperties properties,
            out bool enabled)
            : this(level, literalLength, formattedCount, LogEventId.Empty, attachment, isMarkup: false, logger, properties, hasProperties: true, out enabled)
        {
        }

        public InterpolatedLogMessageInternal(
            LogLevel level,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int literalLength,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int formattedCount,
            LogEventId eventId,
            object? attachment,
            Logger logger,
            out bool enabled)
            : this(level, literalLength, formattedCount, eventId, attachment, isMarkup: false, logger, properties: default, hasProperties: false, out enabled)
        {
        }

        public InterpolatedLogMessageInternal(
            LogLevel level,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int literalLength,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int formattedCount,
            LogEventId eventId,
            object? attachment,
            Logger logger,
            LogProperties properties,
            out bool enabled)
            : this(level, literalLength, formattedCount, eventId, attachment, isMarkup: false, logger, properties, hasProperties: true, out enabled)
        {
        }

        public InterpolatedLogMessageInternal(
            LogLevel level,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int literalLength,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int formattedCount,
            object? attachment,
            bool isMarkup,
            Logger logger,
            out bool enabled)
            : this(level, literalLength, formattedCount, LogEventId.Empty, attachment, isMarkup, logger, properties: default, hasProperties: false, out enabled)
        {
        }

        public InterpolatedLogMessageInternal(
            LogLevel level,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int literalLength,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int formattedCount,
            object? attachment,
            bool isMarkup,
            Logger logger,
            LogProperties properties,
            out bool enabled)
            : this(level, literalLength, formattedCount, LogEventId.Empty, attachment, isMarkup, logger, properties, hasProperties: true, out enabled)
        {
        }

        public InterpolatedLogMessageInternal(
            LogLevel level,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int literalLength,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int formattedCount,
            LogEventId eventId,
            object? attachment,
            bool isMarkup,
            Logger logger,
            out bool enabled)
            : this(level, literalLength, formattedCount, eventId, attachment, isMarkup, logger, properties: default, hasProperties: false, out enabled)
        {
        }

        public InterpolatedLogMessageInternal(
            LogLevel level,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int literalLength,
            [SuppressMessage("ReSharper", "UnusedParameter.Local")] int formattedCount,
            LogEventId eventId,
            object? attachment,
            bool isMarkup,
            Logger logger,
            LogProperties properties,
            out bool enabled)
            : this(level, literalLength, formattedCount, eventId, attachment, isMarkup, logger, properties, hasProperties: true, out enabled)
        {
        }

        private InterpolatedLogMessageInternal(
            LogLevel level,
            int literalLength,
            int formattedCount,
            LogEventId eventId,
            object? attachment,
            bool isMarkup,
            Logger logger,
            LogProperties properties,
            bool hasProperties,
            out bool enabled)
        {
            if (!logger.IsEnabled(level))
            {
                enabled = false;
                _message = null;
                return;
            }

            _message = TryCreateMessage(
                logger,
                level,
                eventId,
                hasProperties ? properties.Snapshot() : LogPropertiesSnapshot.Empty,
                attachment,
                isMarkup,
                initialTextCapacity: literalLength + (formattedCount * 8));
            enabled = _message is not null;
        }

        public void AppendLiteral(ReadOnlySpan<char> s)
        {
            _message?.AppendLiteral(s);
        }

        public void AppendLiteral(ReadOnlySpan<byte> s)
        {
            _message?.AppendLiteral(s);
        }

        public void AppendLiteral(string s)
        {
            _message?.AppendLiteral(s);
        }

        public void AppendFormatted(string s, int alignment)
        {
            _message?.AppendFormatted(s, alignment);
        }

        public void AppendFormatted(ReadOnlySpan<char> s, int alignment)
        {
            _message?.AppendFormatted(s, alignment);
        }

        public void AppendFormatted(ReadOnlySpan<byte> s, int alignment)
        {
            _message?.AppendFormatted(s, alignment);
        }

        public void AppendFormatted(bool value)
        {
            _message?.AppendFormatted(value);
        }

        public void AppendFormatted(bool value, int alignment)
        {
            _message?.AppendFormatted(value, alignment);
        }

        public void AppendFormatted<T>(T value) where T : unmanaged, ISpanFormattable
        {
            _message?.AppendFormatted(value);
        }

        public void AppendFormatted<T>(T value, int alignment) where T : unmanaged, ISpanFormattable
        {
            _message?.AppendFormatted(value, alignment);
        }

        public void AppendFormatted<T>(T? value) where T : unmanaged, ISpanFormattable
        {
            _message?.AppendFormatted(value);
        }

        public void AppendFormatted<T>(T? value, int alignment) where T : unmanaged, ISpanFormattable
        {
            _message?.AppendFormatted(value, alignment);
        }

        public void AppendFormatted<T>(T? value, int alignment, string? format) where T : unmanaged, ISpanFormattable
        {
            _message?.AppendFormatted(value, alignment, format);
        }

        public void AppendFormatted<T>(T value, int alignment, string? format) where T : unmanaged, ISpanFormattable
        {
            _message?.AppendFormatted(value, alignment, format);
        }

        public void Log()
        {
            if (_message is { } message)
            {
                message.Logger.Submit(message);
            }
        }
    }
}
