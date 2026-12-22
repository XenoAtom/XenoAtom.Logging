// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.
//
// This file is auto-generated. Edit Logger.gen.tt to modify it.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace XenoAtom.Logging;

partial class Logger
{

    /// <summary>
    /// Interpolated string handler for a message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <remarks>
    /// Formatting uses the invariant culture and replaces formatting failures with an error marker.
    /// </remarks>
    [InterpolatedStringHandler]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    public ref struct TraceInterpolatedLogMessage
    {
        internal LogMessageBuilder Builder;

        /// <summary>
        /// Initializes a new instance of the <see cref="TraceInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public TraceInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Trace, default, null, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TraceInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public TraceInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Trace, default, null, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TraceInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public TraceInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Trace, default, attachment, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TraceInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public TraceInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Trace, default, attachment, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TraceInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public TraceInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Trace, eventId, null, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TraceInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public TraceInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Trace, eventId, null, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TraceInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public TraceInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Trace, eventId, attachment, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TraceInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public TraceInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Trace, eventId, attachment, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Appends a literal span of chars to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendLiteral(ReadOnlySpan<char> s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a literal span of UTF-8 bytes to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal UTF-8 text.</param>
        public readonly void AppendLiteral(ReadOnlySpan<byte> s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a literal string to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendLiteral([ConstantExpected] string s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a string to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [OverloadResolutionPriority(1)]
        public readonly void AppendFormatted(string? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a span of chars to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ReadOnlySpan<char> value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a span of UTF-8 bytes to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ReadOnlySpan<byte> value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a boolean to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(bool value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a nullable boolean to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(bool? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a value to the interpolated log message.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted<T>(T value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null) where T : unmanaged, ISpanFormattable
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a nullable value to the interpolated log message.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted<T>(T? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null) where T : unmanaged, ISpanFormattable
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends an object that formats itself without allocating a string to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ISpanFormattable? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);
    }

    /// <summary>
    /// Interpolated string handler for a message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <remarks>
    /// Formatting uses the invariant culture and replaces formatting failures with an error marker.
    /// </remarks>
    [InterpolatedStringHandler]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    public ref struct DebugInterpolatedLogMessage
    {
        internal LogMessageBuilder Builder;

        /// <summary>
        /// Initializes a new instance of the <see cref="DebugInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public DebugInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Debug, default, null, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DebugInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public DebugInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Debug, default, null, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DebugInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public DebugInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Debug, default, attachment, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DebugInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public DebugInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Debug, default, attachment, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DebugInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public DebugInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Debug, eventId, null, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DebugInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public DebugInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Debug, eventId, null, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DebugInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public DebugInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Debug, eventId, attachment, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DebugInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public DebugInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Debug, eventId, attachment, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Appends a literal span of chars to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendLiteral(ReadOnlySpan<char> s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a literal span of UTF-8 bytes to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal UTF-8 text.</param>
        public readonly void AppendLiteral(ReadOnlySpan<byte> s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a literal string to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendLiteral([ConstantExpected] string s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a string to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [OverloadResolutionPriority(1)]
        public readonly void AppendFormatted(string? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a span of chars to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ReadOnlySpan<char> value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a span of UTF-8 bytes to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ReadOnlySpan<byte> value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a boolean to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(bool value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a nullable boolean to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(bool? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a value to the interpolated log message.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted<T>(T value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null) where T : unmanaged, ISpanFormattable
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a nullable value to the interpolated log message.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted<T>(T? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null) where T : unmanaged, ISpanFormattable
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends an object that formats itself without allocating a string to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ISpanFormattable? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);
    }

    /// <summary>
    /// Interpolated string handler for a message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <remarks>
    /// Formatting uses the invariant culture and replaces formatting failures with an error marker.
    /// </remarks>
    [InterpolatedStringHandler]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    public ref struct InfoInterpolatedLogMessage
    {
        internal LogMessageBuilder Builder;

        /// <summary>
        /// Initializes a new instance of the <see cref="InfoInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InfoInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Info, default, null, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InfoInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InfoInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Info, default, null, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InfoInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InfoInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Info, default, attachment, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InfoInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InfoInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Info, default, attachment, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InfoInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InfoInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Info, eventId, null, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InfoInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InfoInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Info, eventId, null, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InfoInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InfoInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Info, eventId, attachment, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InfoInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InfoInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Info, eventId, attachment, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Appends a literal span of chars to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendLiteral(ReadOnlySpan<char> s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a literal span of UTF-8 bytes to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal UTF-8 text.</param>
        public readonly void AppendLiteral(ReadOnlySpan<byte> s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a literal string to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendLiteral([ConstantExpected] string s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a string to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [OverloadResolutionPriority(1)]
        public readonly void AppendFormatted(string? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a span of chars to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ReadOnlySpan<char> value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a span of UTF-8 bytes to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ReadOnlySpan<byte> value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a boolean to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(bool value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a nullable boolean to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(bool? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a value to the interpolated log message.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted<T>(T value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null) where T : unmanaged, ISpanFormattable
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a nullable value to the interpolated log message.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted<T>(T? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null) where T : unmanaged, ISpanFormattable
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends an object that formats itself without allocating a string to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ISpanFormattable? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);
    }

    /// <summary>
    /// Interpolated string handler for a message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <remarks>
    /// Formatting uses the invariant culture and replaces formatting failures with an error marker.
    /// </remarks>
    [InterpolatedStringHandler]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    public ref struct WarnInterpolatedLogMessage
    {
        internal LogMessageBuilder Builder;

        /// <summary>
        /// Initializes a new instance of the <see cref="WarnInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public WarnInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Warn, default, null, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WarnInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public WarnInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Warn, default, null, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WarnInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public WarnInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Warn, default, attachment, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WarnInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public WarnInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Warn, default, attachment, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WarnInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public WarnInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Warn, eventId, null, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WarnInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public WarnInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Warn, eventId, null, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WarnInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public WarnInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Warn, eventId, attachment, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WarnInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public WarnInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Warn, eventId, attachment, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Appends a literal span of chars to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendLiteral(ReadOnlySpan<char> s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a literal span of UTF-8 bytes to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal UTF-8 text.</param>
        public readonly void AppendLiteral(ReadOnlySpan<byte> s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a literal string to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendLiteral([ConstantExpected] string s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a string to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [OverloadResolutionPriority(1)]
        public readonly void AppendFormatted(string? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a span of chars to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ReadOnlySpan<char> value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a span of UTF-8 bytes to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ReadOnlySpan<byte> value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a boolean to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(bool value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a nullable boolean to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(bool? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a value to the interpolated log message.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted<T>(T value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null) where T : unmanaged, ISpanFormattable
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a nullable value to the interpolated log message.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted<T>(T? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null) where T : unmanaged, ISpanFormattable
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends an object that formats itself without allocating a string to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ISpanFormattable? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);
    }

    /// <summary>
    /// Interpolated string handler for a message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <remarks>
    /// Formatting uses the invariant culture and replaces formatting failures with an error marker.
    /// </remarks>
    [InterpolatedStringHandler]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    public ref struct ErrorInterpolatedLogMessage
    {
        internal LogMessageBuilder Builder;

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public ErrorInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Error, default, null, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public ErrorInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Error, default, null, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public ErrorInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Error, default, attachment, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public ErrorInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Error, default, attachment, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public ErrorInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Error, eventId, null, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public ErrorInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Error, eventId, null, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public ErrorInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Error, eventId, attachment, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public ErrorInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Error, eventId, attachment, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Appends a literal span of chars to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendLiteral(ReadOnlySpan<char> s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a literal span of UTF-8 bytes to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal UTF-8 text.</param>
        public readonly void AppendLiteral(ReadOnlySpan<byte> s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a literal string to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendLiteral([ConstantExpected] string s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a string to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [OverloadResolutionPriority(1)]
        public readonly void AppendFormatted(string? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a span of chars to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ReadOnlySpan<char> value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a span of UTF-8 bytes to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ReadOnlySpan<byte> value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a boolean to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(bool value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a nullable boolean to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(bool? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a value to the interpolated log message.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted<T>(T value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null) where T : unmanaged, ISpanFormattable
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a nullable value to the interpolated log message.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted<T>(T? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null) where T : unmanaged, ISpanFormattable
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends an object that formats itself without allocating a string to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ISpanFormattable? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);
    }

    /// <summary>
    /// Interpolated string handler for a message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <remarks>
    /// Formatting uses the invariant culture and replaces formatting failures with an error marker.
    /// </remarks>
    [InterpolatedStringHandler]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    public ref struct FatalInterpolatedLogMessage
    {
        internal LogMessageBuilder Builder;

        /// <summary>
        /// Initializes a new instance of the <see cref="FatalInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public FatalInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Fatal, default, null, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FatalInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public FatalInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Fatal, default, null, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FatalInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public FatalInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Fatal, default, attachment, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FatalInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public FatalInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Fatal, default, attachment, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FatalInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public FatalInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Fatal, eventId, null, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FatalInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public FatalInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Fatal, eventId, null, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FatalInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public FatalInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Fatal, eventId, attachment, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FatalInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public FatalInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Fatal, eventId, attachment, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Appends a literal span of chars to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendLiteral(ReadOnlySpan<char> s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a literal span of UTF-8 bytes to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal UTF-8 text.</param>
        public readonly void AppendLiteral(ReadOnlySpan<byte> s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a literal string to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendLiteral([ConstantExpected] string s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a string to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [OverloadResolutionPriority(1)]
        public readonly void AppendFormatted(string? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a span of chars to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ReadOnlySpan<char> value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a span of UTF-8 bytes to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ReadOnlySpan<byte> value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a boolean to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(bool value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a nullable boolean to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(bool? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a value to the interpolated log message.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted<T>(T value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null) where T : unmanaged, ISpanFormattable
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a nullable value to the interpolated log message.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted<T>(T? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null) where T : unmanaged, ISpanFormattable
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends an object that formats itself without allocating a string to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ISpanFormattable? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);
    }

    /// <summary>
    /// Interpolated string handler for a message at any <see cref="LogLevel"/>.
    /// </summary>
    /// <remarks>
    /// Formatting uses the invariant culture and replaces formatting failures with an error marker.
    /// </remarks>
    [InterpolatedStringHandler]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    public ref struct InterpolatedLogMessage
    {
        internal LogMessageBuilder Builder;

        /// <summary>
        /// Initializes a new instance of the <see cref="InterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="level">The level of the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogLevel level, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, level, default, null, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="level">The level of the message.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogLevel level, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, level, default, null, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="level">The level of the message.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogLevel level, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, level, default, attachment, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="level">The level of the message.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogLevel level, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, level, default, attachment, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="level">The level of the message.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogLevel level, LogEventId eventId, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, level, eventId, null, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="level">The level of the message.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogLevel level, LogEventId eventId, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, level, eventId, null, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="level">The level of the message.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogLevel level, LogEventId eventId, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, level, eventId, attachment, default, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="level">The level of the message.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogLevel level, LogEventId eventId, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, level, eventId, attachment, in properties, null, false, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Appends a literal span of chars to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendLiteral(ReadOnlySpan<char> s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a literal span of UTF-8 bytes to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal UTF-8 text.</param>
        public readonly void AppendLiteral(ReadOnlySpan<byte> s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a literal string to the interpolated log message.
        /// </summary>
        /// <param name="s">The literal text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendLiteral([ConstantExpected] string s)
            => Builder.AppendLiteral(s);

        /// <summary>
        /// Appends a string to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [OverloadResolutionPriority(1)]
        public readonly void AppendFormatted(string? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a span of chars to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ReadOnlySpan<char> value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a span of UTF-8 bytes to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ReadOnlySpan<byte> value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a boolean to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(bool value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a nullable boolean to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">Ignored.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(bool? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a value to the interpolated log message.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted<T>(T value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null) where T : unmanaged, ISpanFormattable
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends a nullable value to the interpolated log message.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted<T>(T? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null) where T : unmanaged, ISpanFormattable
            => Builder.AppendFormatted(value, alignment, format, name);

        /// <summary>
        /// Appends an object that formats itself without allocating a string to the interpolated log message.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="alignment">The minimum width; negative values align to the left.</param>
        /// <param name="format">The format, or null for the default format.</param>
        /// <param name="name">The property name when capturing interpolated values, normally the source expression.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void AppendFormatted(ISpanFormattable? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
            => Builder.AppendFormatted(value, alignment, format, name);
    }
}

partial class LoggerExtensions
{

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The message.</param>
    public static void Trace(this Logger logger, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Trace)) return;
        logger.LogText(LogLevel.Trace, default, null, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Trace(this Logger logger, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Trace)) return;
        logger.LogText(LogLevel.Trace, default, null, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Trace(this Logger logger, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Trace)) return;
        logger.LogText(LogLevel.Trace, default, attachment, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Trace(this Logger logger, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Trace)) return;
        logger.LogText(LogLevel.Trace, default, attachment, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Trace(this Logger logger, LogEventId eventId, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Trace)) return;
        logger.LogText(LogLevel.Trace, eventId, null, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Trace(this Logger logger, LogEventId eventId, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Trace)) return;
        logger.LogText(LogLevel.Trace, eventId, null, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Trace(this Logger logger, LogEventId eventId, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Trace)) return;
        logger.LogText(LogLevel.Trace, eventId, attachment, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Trace(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Trace)) return;
        logger.LogText(LogLevel.Trace, eventId, attachment, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Trace(this Logger logger, [InterpolatedStringHandlerArgument("logger")] ref Logger.TraceInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Trace(this Logger logger, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "properties")] ref Logger.TraceInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Trace(this Logger logger, object? attachment, [InterpolatedStringHandlerArgument("logger", "attachment")] ref Logger.TraceInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Trace(this Logger logger, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "attachment", "properties")] ref Logger.TraceInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Trace(this Logger logger, LogEventId eventId, [InterpolatedStringHandlerArgument("logger", "eventId")] ref Logger.TraceInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Trace(this Logger logger, LogEventId eventId, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "properties")] ref Logger.TraceInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Trace(this Logger logger, LogEventId eventId, object? attachment, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment")] ref Logger.TraceInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Trace(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment", "properties")] ref Logger.TraceInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The message.</param>
    public static void Debug(this Logger logger, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Debug)) return;
        logger.LogText(LogLevel.Debug, default, null, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Debug(this Logger logger, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Debug)) return;
        logger.LogText(LogLevel.Debug, default, null, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Debug(this Logger logger, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Debug)) return;
        logger.LogText(LogLevel.Debug, default, attachment, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Debug(this Logger logger, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Debug)) return;
        logger.LogText(LogLevel.Debug, default, attachment, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Debug(this Logger logger, LogEventId eventId, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Debug)) return;
        logger.LogText(LogLevel.Debug, eventId, null, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Debug(this Logger logger, LogEventId eventId, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Debug)) return;
        logger.LogText(LogLevel.Debug, eventId, null, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Debug(this Logger logger, LogEventId eventId, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Debug)) return;
        logger.LogText(LogLevel.Debug, eventId, attachment, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Debug(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Debug)) return;
        logger.LogText(LogLevel.Debug, eventId, attachment, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Debug(this Logger logger, [InterpolatedStringHandlerArgument("logger")] ref Logger.DebugInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Debug(this Logger logger, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "properties")] ref Logger.DebugInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Debug(this Logger logger, object? attachment, [InterpolatedStringHandlerArgument("logger", "attachment")] ref Logger.DebugInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Debug(this Logger logger, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "attachment", "properties")] ref Logger.DebugInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Debug(this Logger logger, LogEventId eventId, [InterpolatedStringHandlerArgument("logger", "eventId")] ref Logger.DebugInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Debug(this Logger logger, LogEventId eventId, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "properties")] ref Logger.DebugInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Debug(this Logger logger, LogEventId eventId, object? attachment, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment")] ref Logger.DebugInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Debug(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment", "properties")] ref Logger.DebugInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The message.</param>
    public static void Info(this Logger logger, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Info)) return;
        logger.LogText(LogLevel.Info, default, null, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Info(this Logger logger, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Info)) return;
        logger.LogText(LogLevel.Info, default, null, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Info(this Logger logger, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Info)) return;
        logger.LogText(LogLevel.Info, default, attachment, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Info(this Logger logger, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Info)) return;
        logger.LogText(LogLevel.Info, default, attachment, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Info(this Logger logger, LogEventId eventId, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Info)) return;
        logger.LogText(LogLevel.Info, eventId, null, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Info(this Logger logger, LogEventId eventId, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Info)) return;
        logger.LogText(LogLevel.Info, eventId, null, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Info(this Logger logger, LogEventId eventId, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Info)) return;
        logger.LogText(LogLevel.Info, eventId, attachment, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Info(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Info)) return;
        logger.LogText(LogLevel.Info, eventId, attachment, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Info(this Logger logger, [InterpolatedStringHandlerArgument("logger")] ref Logger.InfoInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Info(this Logger logger, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "properties")] ref Logger.InfoInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Info(this Logger logger, object? attachment, [InterpolatedStringHandlerArgument("logger", "attachment")] ref Logger.InfoInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Info(this Logger logger, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "attachment", "properties")] ref Logger.InfoInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Info(this Logger logger, LogEventId eventId, [InterpolatedStringHandlerArgument("logger", "eventId")] ref Logger.InfoInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Info(this Logger logger, LogEventId eventId, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "properties")] ref Logger.InfoInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Info(this Logger logger, LogEventId eventId, object? attachment, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment")] ref Logger.InfoInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Info(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment", "properties")] ref Logger.InfoInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The message.</param>
    public static void Warn(this Logger logger, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Warn)) return;
        logger.LogText(LogLevel.Warn, default, null, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Warn(this Logger logger, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Warn)) return;
        logger.LogText(LogLevel.Warn, default, null, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Warn(this Logger logger, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Warn)) return;
        logger.LogText(LogLevel.Warn, default, attachment, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Warn(this Logger logger, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Warn)) return;
        logger.LogText(LogLevel.Warn, default, attachment, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Warn(this Logger logger, LogEventId eventId, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Warn)) return;
        logger.LogText(LogLevel.Warn, eventId, null, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Warn(this Logger logger, LogEventId eventId, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Warn)) return;
        logger.LogText(LogLevel.Warn, eventId, null, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Warn(this Logger logger, LogEventId eventId, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Warn)) return;
        logger.LogText(LogLevel.Warn, eventId, attachment, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Warn(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Warn)) return;
        logger.LogText(LogLevel.Warn, eventId, attachment, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Warn(this Logger logger, [InterpolatedStringHandlerArgument("logger")] ref Logger.WarnInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Warn(this Logger logger, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "properties")] ref Logger.WarnInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Warn(this Logger logger, object? attachment, [InterpolatedStringHandlerArgument("logger", "attachment")] ref Logger.WarnInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Warn(this Logger logger, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "attachment", "properties")] ref Logger.WarnInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Warn(this Logger logger, LogEventId eventId, [InterpolatedStringHandlerArgument("logger", "eventId")] ref Logger.WarnInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Warn(this Logger logger, LogEventId eventId, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "properties")] ref Logger.WarnInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Warn(this Logger logger, LogEventId eventId, object? attachment, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment")] ref Logger.WarnInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Warn(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment", "properties")] ref Logger.WarnInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The message.</param>
    public static void Error(this Logger logger, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Error)) return;
        logger.LogText(LogLevel.Error, default, null, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Error(this Logger logger, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Error)) return;
        logger.LogText(LogLevel.Error, default, null, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Error(this Logger logger, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Error)) return;
        logger.LogText(LogLevel.Error, default, attachment, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Error(this Logger logger, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Error)) return;
        logger.LogText(LogLevel.Error, default, attachment, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Error(this Logger logger, LogEventId eventId, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Error)) return;
        logger.LogText(LogLevel.Error, eventId, null, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Error(this Logger logger, LogEventId eventId, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Error)) return;
        logger.LogText(LogLevel.Error, eventId, null, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Error(this Logger logger, LogEventId eventId, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Error)) return;
        logger.LogText(LogLevel.Error, eventId, attachment, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Error(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Error)) return;
        logger.LogText(LogLevel.Error, eventId, attachment, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Error(this Logger logger, [InterpolatedStringHandlerArgument("logger")] ref Logger.ErrorInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Error(this Logger logger, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "properties")] ref Logger.ErrorInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Error(this Logger logger, object? attachment, [InterpolatedStringHandlerArgument("logger", "attachment")] ref Logger.ErrorInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Error(this Logger logger, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "attachment", "properties")] ref Logger.ErrorInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Error(this Logger logger, LogEventId eventId, [InterpolatedStringHandlerArgument("logger", "eventId")] ref Logger.ErrorInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Error(this Logger logger, LogEventId eventId, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "properties")] ref Logger.ErrorInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Error(this Logger logger, LogEventId eventId, object? attachment, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment")] ref Logger.ErrorInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Error(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment", "properties")] ref Logger.ErrorInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The message.</param>
    public static void Fatal(this Logger logger, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Fatal)) return;
        logger.LogText(LogLevel.Fatal, default, null, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Fatal(this Logger logger, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Fatal)) return;
        logger.LogText(LogLevel.Fatal, default, null, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Fatal(this Logger logger, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Fatal)) return;
        logger.LogText(LogLevel.Fatal, default, attachment, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Fatal(this Logger logger, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Fatal)) return;
        logger.LogText(LogLevel.Fatal, default, attachment, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Fatal(this Logger logger, LogEventId eventId, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Fatal)) return;
        logger.LogText(LogLevel.Fatal, eventId, null, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Fatal(this Logger logger, LogEventId eventId, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Fatal)) return;
        logger.LogText(LogLevel.Fatal, eventId, null, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Fatal(this Logger logger, LogEventId eventId, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Fatal)) return;
        logger.LogText(LogLevel.Fatal, eventId, attachment, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Fatal(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Fatal)) return;
        logger.LogText(LogLevel.Fatal, eventId, attachment, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Fatal(this Logger logger, [InterpolatedStringHandlerArgument("logger")] ref Logger.FatalInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Fatal(this Logger logger, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "properties")] ref Logger.FatalInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Fatal(this Logger logger, object? attachment, [InterpolatedStringHandlerArgument("logger", "attachment")] ref Logger.FatalInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Fatal(this Logger logger, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "attachment", "properties")] ref Logger.FatalInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Fatal(this Logger logger, LogEventId eventId, [InterpolatedStringHandlerArgument("logger", "eventId")] ref Logger.FatalInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Fatal(this Logger logger, LogEventId eventId, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "properties")] ref Logger.FatalInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Fatal(this Logger logger, LogEventId eventId, object? attachment, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment")] ref Logger.FatalInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Fatal(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment", "properties")] ref Logger.FatalInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="msg">The message.</param>
    public static void Log(this Logger logger, LogLevel level, string msg)
    {
        if (!logger.IsEnabled(level)) return;
        logger.LogText(level, default, null, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Log(this Logger logger, LogLevel level, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(level)) return;
        logger.LogText(level, default, null, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Log(this Logger logger, LogLevel level, object? attachment, string msg)
    {
        if (!logger.IsEnabled(level)) return;
        logger.LogText(level, default, attachment, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Log(this Logger logger, LogLevel level, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(level)) return;
        logger.LogText(level, default, attachment, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Log(this Logger logger, LogLevel level, LogEventId eventId, string msg)
    {
        if (!logger.IsEnabled(level)) return;
        logger.LogText(level, eventId, null, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Log(this Logger logger, LogLevel level, LogEventId eventId, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(level)) return;
        logger.LogText(level, eventId, null, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Log(this Logger logger, LogLevel level, LogEventId eventId, object? attachment, string msg)
    {
        if (!logger.IsEnabled(level)) return;
        logger.LogText(level, eventId, attachment, default, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The message.</param>
    public static void Log(this Logger logger, LogLevel level, LogEventId eventId, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(level)) return;
        logger.LogText(level, eventId, attachment, in properties, msg, isMarkup: false);
    }

    /// <summary>
    /// Logs a message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Log(this Logger logger, LogLevel level, [InterpolatedStringHandlerArgument("logger", "level")] ref Logger.InterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Log(this Logger logger, LogLevel level, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "level", "properties")] ref Logger.InterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Log(this Logger logger, LogLevel level, object? attachment, [InterpolatedStringHandlerArgument("logger", "level", "attachment")] ref Logger.InterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Log(this Logger logger, LogLevel level, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "level", "attachment", "properties")] ref Logger.InterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Log(this Logger logger, LogLevel level, LogEventId eventId, [InterpolatedStringHandlerArgument("logger", "level", "eventId")] ref Logger.InterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Log(this Logger logger, LogLevel level, LogEventId eventId, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "level", "eventId", "properties")] ref Logger.InterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Log(this Logger logger, LogLevel level, LogEventId eventId, object? attachment, [InterpolatedStringHandlerArgument("logger", "level", "eventId", "attachment")] ref Logger.InterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated message.</param>
    [OverloadResolutionPriority(1)]
    public static void Log(this Logger logger, LogLevel level, LogEventId eventId, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "level", "eventId", "attachment", "properties")] ref Logger.InterpolatedLogMessage msg)
        => msg.Builder.Log();
}
