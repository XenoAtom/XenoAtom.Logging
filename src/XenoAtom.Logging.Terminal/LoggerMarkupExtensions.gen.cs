// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.
//
// This file is auto-generated. Edit LoggerMarkupExtensions.gen.tt to modify it.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace XenoAtom.Logging;

partial class LoggerMarkupExtensions
{

    /// <summary>
    /// Interpolated string handler for a markup message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <remarks>
    /// Formatting uses the invariant culture and replaces formatting failures with an error marker.
    /// The literal parts contain markup. Markup tags in the values are escaped.
    /// </remarks>
    [InterpolatedStringHandler]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    public ref struct TraceMarkupInterpolatedLogMessage
    {
        internal LogMessageBuilder Builder;

        /// <summary>
        /// Initializes a new instance of the <see cref="TraceMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public TraceMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Trace, default, null, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TraceMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public TraceMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Trace, default, null, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TraceMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public TraceMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Trace, default, attachment, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TraceMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public TraceMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Trace, default, attachment, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TraceMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public TraceMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Trace, eventId, null, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TraceMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public TraceMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Trace, eventId, null, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TraceMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public TraceMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Trace, eventId, attachment, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TraceMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public TraceMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Trace, eventId, attachment, in properties, null, true, literalLength + (formattedCount * 8));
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
    /// Interpolated string handler for a markup message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <remarks>
    /// Formatting uses the invariant culture and replaces formatting failures with an error marker.
    /// The literal parts contain markup. Markup tags in the values are escaped.
    /// </remarks>
    [InterpolatedStringHandler]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    public ref struct DebugMarkupInterpolatedLogMessage
    {
        internal LogMessageBuilder Builder;

        /// <summary>
        /// Initializes a new instance of the <see cref="DebugMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public DebugMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Debug, default, null, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DebugMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public DebugMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Debug, default, null, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DebugMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public DebugMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Debug, default, attachment, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DebugMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public DebugMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Debug, default, attachment, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DebugMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public DebugMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Debug, eventId, null, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DebugMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public DebugMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Debug, eventId, null, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DebugMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public DebugMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Debug, eventId, attachment, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DebugMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public DebugMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Debug, eventId, attachment, in properties, null, true, literalLength + (formattedCount * 8));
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
    /// Interpolated string handler for a markup message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <remarks>
    /// Formatting uses the invariant culture and replaces formatting failures with an error marker.
    /// The literal parts contain markup. Markup tags in the values are escaped.
    /// </remarks>
    [InterpolatedStringHandler]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    public ref struct InfoMarkupInterpolatedLogMessage
    {
        internal LogMessageBuilder Builder;

        /// <summary>
        /// Initializes a new instance of the <see cref="InfoMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InfoMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Info, default, null, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InfoMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InfoMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Info, default, null, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InfoMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InfoMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Info, default, attachment, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InfoMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InfoMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Info, default, attachment, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InfoMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InfoMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Info, eventId, null, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InfoMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InfoMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Info, eventId, null, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InfoMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InfoMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Info, eventId, attachment, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InfoMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public InfoMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Info, eventId, attachment, in properties, null, true, literalLength + (formattedCount * 8));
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
    /// Interpolated string handler for a markup message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <remarks>
    /// Formatting uses the invariant culture and replaces formatting failures with an error marker.
    /// The literal parts contain markup. Markup tags in the values are escaped.
    /// </remarks>
    [InterpolatedStringHandler]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    public ref struct WarnMarkupInterpolatedLogMessage
    {
        internal LogMessageBuilder Builder;

        /// <summary>
        /// Initializes a new instance of the <see cref="WarnMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public WarnMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Warn, default, null, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WarnMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public WarnMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Warn, default, null, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WarnMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public WarnMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Warn, default, attachment, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WarnMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public WarnMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Warn, default, attachment, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WarnMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public WarnMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Warn, eventId, null, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WarnMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public WarnMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Warn, eventId, null, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WarnMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public WarnMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Warn, eventId, attachment, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WarnMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public WarnMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Warn, eventId, attachment, in properties, null, true, literalLength + (formattedCount * 8));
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
    /// Interpolated string handler for a markup message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <remarks>
    /// Formatting uses the invariant culture and replaces formatting failures with an error marker.
    /// The literal parts contain markup. Markup tags in the values are escaped.
    /// </remarks>
    [InterpolatedStringHandler]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    public ref struct ErrorMarkupInterpolatedLogMessage
    {
        internal LogMessageBuilder Builder;

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public ErrorMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Error, default, null, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public ErrorMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Error, default, null, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public ErrorMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Error, default, attachment, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public ErrorMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Error, default, attachment, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public ErrorMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Error, eventId, null, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public ErrorMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Error, eventId, null, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public ErrorMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Error, eventId, attachment, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public ErrorMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Error, eventId, attachment, in properties, null, true, literalLength + (formattedCount * 8));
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
    /// Interpolated string handler for a markup message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <remarks>
    /// Formatting uses the invariant culture and replaces formatting failures with an error marker.
    /// The literal parts contain markup. Markup tags in the values are escaped.
    /// </remarks>
    [InterpolatedStringHandler]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    public ref struct FatalMarkupInterpolatedLogMessage
    {
        internal LogMessageBuilder Builder;

        /// <summary>
        /// Initializes a new instance of the <see cref="FatalMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public FatalMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Fatal, default, null, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FatalMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public FatalMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Fatal, default, null, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FatalMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public FatalMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Fatal, default, attachment, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FatalMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public FatalMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Fatal, default, attachment, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FatalMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public FatalMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Fatal, eventId, null, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FatalMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public FatalMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Fatal, eventId, null, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FatalMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public FatalMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Fatal, eventId, attachment, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FatalMarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public FatalMarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogEventId eventId, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, LogLevel.Fatal, eventId, attachment, in properties, null, true, literalLength + (formattedCount * 8));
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
    /// Interpolated string handler for a markup message at any <see cref="LogLevel"/>.
    /// </summary>
    /// <remarks>
    /// Formatting uses the invariant culture and replaces formatting failures with an error marker.
    /// The literal parts contain markup. Markup tags in the values are escaped.
    /// </remarks>
    [InterpolatedStringHandler]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    public ref struct MarkupInterpolatedLogMessage
    {
        internal LogMessageBuilder Builder;

        /// <summary>
        /// Initializes a new instance of the <see cref="MarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="level">The level of the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public MarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogLevel level, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, level, default, null, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="level">The level of the message.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public MarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogLevel level, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, level, default, null, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="level">The level of the message.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public MarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogLevel level, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, level, default, attachment, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="level">The level of the message.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public MarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogLevel level, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, level, default, attachment, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="level">The level of the message.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public MarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogLevel level, LogEventId eventId, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, level, eventId, null, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="level">The level of the message.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public MarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogLevel level, LogEventId eventId, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, level, eventId, null, in properties, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="level">The level of the message.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public MarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogLevel level, LogEventId eventId, object? attachment, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, level, eventId, attachment, default, null, true, literalLength + (formattedCount * 8));
            enabled = Builder.IsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarkupInterpolatedLogMessage"/> struct.
        /// </summary>
        /// <param name="literalLength">The total number of literal characters.</param>
        /// <param name="formattedCount">The number of formatted values.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="level">The level of the message.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="attachment">An optional attachment.</param>
        /// <param name="properties">The properties to copy into the message.</param>
        /// <param name="enabled">Whether the caller should evaluate and append the message parts. This does not guarantee delivery.</param>
        public MarkupInterpolatedLogMessage(int literalLength, int formattedCount, Logger logger, LogLevel level, LogEventId eventId, object? attachment, LogProperties properties, out bool enabled)
        {
            Builder = new LogMessageBuilder(logger, level, eventId, attachment, in properties, null, true, literalLength + (formattedCount * 8));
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

partial class LoggerMarkupExtensions
{

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The markup message.</param>
    public static void TraceMarkup(this Logger logger, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Trace)) return;
        logger.LogText(LogLevel.Trace, default, null, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void TraceMarkup(this Logger logger, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Trace)) return;
        logger.LogText(LogLevel.Trace, default, null, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void TraceMarkup(this Logger logger, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Trace)) return;
        logger.LogText(LogLevel.Trace, default, attachment, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void TraceMarkup(this Logger logger, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Trace)) return;
        logger.LogText(LogLevel.Trace, default, attachment, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void TraceMarkup(this Logger logger, LogEventId eventId, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Trace)) return;
        logger.LogText(LogLevel.Trace, eventId, null, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void TraceMarkup(this Logger logger, LogEventId eventId, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Trace)) return;
        logger.LogText(LogLevel.Trace, eventId, null, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void TraceMarkup(this Logger logger, LogEventId eventId, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Trace)) return;
        logger.LogText(LogLevel.Trace, eventId, attachment, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void TraceMarkup(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Trace)) return;
        logger.LogText(LogLevel.Trace, eventId, attachment, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void TraceMarkup(this Logger logger, [InterpolatedStringHandlerArgument("logger")] ref TraceMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void TraceMarkup(this Logger logger, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "properties")] ref TraceMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void TraceMarkup(this Logger logger, object? attachment, [InterpolatedStringHandlerArgument("logger", "attachment")] ref TraceMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void TraceMarkup(this Logger logger, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "attachment", "properties")] ref TraceMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void TraceMarkup(this Logger logger, LogEventId eventId, [InterpolatedStringHandlerArgument("logger", "eventId")] ref TraceMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void TraceMarkup(this Logger logger, LogEventId eventId, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "properties")] ref TraceMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void TraceMarkup(this Logger logger, LogEventId eventId, object? attachment, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment")] ref TraceMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Trace"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void TraceMarkup(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment", "properties")] ref TraceMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The markup message.</param>
    public static void DebugMarkup(this Logger logger, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Debug)) return;
        logger.LogText(LogLevel.Debug, default, null, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void DebugMarkup(this Logger logger, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Debug)) return;
        logger.LogText(LogLevel.Debug, default, null, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void DebugMarkup(this Logger logger, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Debug)) return;
        logger.LogText(LogLevel.Debug, default, attachment, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void DebugMarkup(this Logger logger, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Debug)) return;
        logger.LogText(LogLevel.Debug, default, attachment, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void DebugMarkup(this Logger logger, LogEventId eventId, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Debug)) return;
        logger.LogText(LogLevel.Debug, eventId, null, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void DebugMarkup(this Logger logger, LogEventId eventId, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Debug)) return;
        logger.LogText(LogLevel.Debug, eventId, null, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void DebugMarkup(this Logger logger, LogEventId eventId, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Debug)) return;
        logger.LogText(LogLevel.Debug, eventId, attachment, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void DebugMarkup(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Debug)) return;
        logger.LogText(LogLevel.Debug, eventId, attachment, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void DebugMarkup(this Logger logger, [InterpolatedStringHandlerArgument("logger")] ref DebugMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void DebugMarkup(this Logger logger, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "properties")] ref DebugMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void DebugMarkup(this Logger logger, object? attachment, [InterpolatedStringHandlerArgument("logger", "attachment")] ref DebugMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void DebugMarkup(this Logger logger, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "attachment", "properties")] ref DebugMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void DebugMarkup(this Logger logger, LogEventId eventId, [InterpolatedStringHandlerArgument("logger", "eventId")] ref DebugMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void DebugMarkup(this Logger logger, LogEventId eventId, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "properties")] ref DebugMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void DebugMarkup(this Logger logger, LogEventId eventId, object? attachment, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment")] ref DebugMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Debug"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void DebugMarkup(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment", "properties")] ref DebugMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The markup message.</param>
    public static void InfoMarkup(this Logger logger, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Info)) return;
        logger.LogText(LogLevel.Info, default, null, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void InfoMarkup(this Logger logger, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Info)) return;
        logger.LogText(LogLevel.Info, default, null, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void InfoMarkup(this Logger logger, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Info)) return;
        logger.LogText(LogLevel.Info, default, attachment, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void InfoMarkup(this Logger logger, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Info)) return;
        logger.LogText(LogLevel.Info, default, attachment, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void InfoMarkup(this Logger logger, LogEventId eventId, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Info)) return;
        logger.LogText(LogLevel.Info, eventId, null, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void InfoMarkup(this Logger logger, LogEventId eventId, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Info)) return;
        logger.LogText(LogLevel.Info, eventId, null, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void InfoMarkup(this Logger logger, LogEventId eventId, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Info)) return;
        logger.LogText(LogLevel.Info, eventId, attachment, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void InfoMarkup(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Info)) return;
        logger.LogText(LogLevel.Info, eventId, attachment, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void InfoMarkup(this Logger logger, [InterpolatedStringHandlerArgument("logger")] ref InfoMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void InfoMarkup(this Logger logger, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "properties")] ref InfoMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void InfoMarkup(this Logger logger, object? attachment, [InterpolatedStringHandlerArgument("logger", "attachment")] ref InfoMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void InfoMarkup(this Logger logger, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "attachment", "properties")] ref InfoMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void InfoMarkup(this Logger logger, LogEventId eventId, [InterpolatedStringHandlerArgument("logger", "eventId")] ref InfoMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void InfoMarkup(this Logger logger, LogEventId eventId, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "properties")] ref InfoMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void InfoMarkup(this Logger logger, LogEventId eventId, object? attachment, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment")] ref InfoMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Info"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void InfoMarkup(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment", "properties")] ref InfoMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The markup message.</param>
    public static void WarnMarkup(this Logger logger, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Warn)) return;
        logger.LogText(LogLevel.Warn, default, null, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void WarnMarkup(this Logger logger, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Warn)) return;
        logger.LogText(LogLevel.Warn, default, null, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void WarnMarkup(this Logger logger, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Warn)) return;
        logger.LogText(LogLevel.Warn, default, attachment, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void WarnMarkup(this Logger logger, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Warn)) return;
        logger.LogText(LogLevel.Warn, default, attachment, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void WarnMarkup(this Logger logger, LogEventId eventId, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Warn)) return;
        logger.LogText(LogLevel.Warn, eventId, null, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void WarnMarkup(this Logger logger, LogEventId eventId, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Warn)) return;
        logger.LogText(LogLevel.Warn, eventId, null, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void WarnMarkup(this Logger logger, LogEventId eventId, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Warn)) return;
        logger.LogText(LogLevel.Warn, eventId, attachment, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void WarnMarkup(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Warn)) return;
        logger.LogText(LogLevel.Warn, eventId, attachment, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void WarnMarkup(this Logger logger, [InterpolatedStringHandlerArgument("logger")] ref WarnMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void WarnMarkup(this Logger logger, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "properties")] ref WarnMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void WarnMarkup(this Logger logger, object? attachment, [InterpolatedStringHandlerArgument("logger", "attachment")] ref WarnMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void WarnMarkup(this Logger logger, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "attachment", "properties")] ref WarnMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void WarnMarkup(this Logger logger, LogEventId eventId, [InterpolatedStringHandlerArgument("logger", "eventId")] ref WarnMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void WarnMarkup(this Logger logger, LogEventId eventId, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "properties")] ref WarnMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void WarnMarkup(this Logger logger, LogEventId eventId, object? attachment, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment")] ref WarnMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Warn"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void WarnMarkup(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment", "properties")] ref WarnMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The markup message.</param>
    public static void ErrorMarkup(this Logger logger, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Error)) return;
        logger.LogText(LogLevel.Error, default, null, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void ErrorMarkup(this Logger logger, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Error)) return;
        logger.LogText(LogLevel.Error, default, null, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void ErrorMarkup(this Logger logger, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Error)) return;
        logger.LogText(LogLevel.Error, default, attachment, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void ErrorMarkup(this Logger logger, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Error)) return;
        logger.LogText(LogLevel.Error, default, attachment, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void ErrorMarkup(this Logger logger, LogEventId eventId, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Error)) return;
        logger.LogText(LogLevel.Error, eventId, null, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void ErrorMarkup(this Logger logger, LogEventId eventId, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Error)) return;
        logger.LogText(LogLevel.Error, eventId, null, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void ErrorMarkup(this Logger logger, LogEventId eventId, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Error)) return;
        logger.LogText(LogLevel.Error, eventId, attachment, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void ErrorMarkup(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Error)) return;
        logger.LogText(LogLevel.Error, eventId, attachment, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void ErrorMarkup(this Logger logger, [InterpolatedStringHandlerArgument("logger")] ref ErrorMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void ErrorMarkup(this Logger logger, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "properties")] ref ErrorMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void ErrorMarkup(this Logger logger, object? attachment, [InterpolatedStringHandlerArgument("logger", "attachment")] ref ErrorMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void ErrorMarkup(this Logger logger, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "attachment", "properties")] ref ErrorMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void ErrorMarkup(this Logger logger, LogEventId eventId, [InterpolatedStringHandlerArgument("logger", "eventId")] ref ErrorMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void ErrorMarkup(this Logger logger, LogEventId eventId, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "properties")] ref ErrorMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void ErrorMarkup(this Logger logger, LogEventId eventId, object? attachment, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment")] ref ErrorMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Error"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void ErrorMarkup(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment", "properties")] ref ErrorMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The markup message.</param>
    public static void FatalMarkup(this Logger logger, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Fatal)) return;
        logger.LogText(LogLevel.Fatal, default, null, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void FatalMarkup(this Logger logger, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Fatal)) return;
        logger.LogText(LogLevel.Fatal, default, null, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void FatalMarkup(this Logger logger, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Fatal)) return;
        logger.LogText(LogLevel.Fatal, default, attachment, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void FatalMarkup(this Logger logger, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Fatal)) return;
        logger.LogText(LogLevel.Fatal, default, attachment, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void FatalMarkup(this Logger logger, LogEventId eventId, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Fatal)) return;
        logger.LogText(LogLevel.Fatal, eventId, null, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void FatalMarkup(this Logger logger, LogEventId eventId, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Fatal)) return;
        logger.LogText(LogLevel.Fatal, eventId, null, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void FatalMarkup(this Logger logger, LogEventId eventId, object? attachment, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Fatal)) return;
        logger.LogText(LogLevel.Fatal, eventId, attachment, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void FatalMarkup(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(LogLevel.Fatal)) return;
        logger.LogText(LogLevel.Fatal, eventId, attachment, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void FatalMarkup(this Logger logger, [InterpolatedStringHandlerArgument("logger")] ref FatalMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void FatalMarkup(this Logger logger, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "properties")] ref FatalMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void FatalMarkup(this Logger logger, object? attachment, [InterpolatedStringHandlerArgument("logger", "attachment")] ref FatalMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void FatalMarkup(this Logger logger, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "attachment", "properties")] ref FatalMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void FatalMarkup(this Logger logger, LogEventId eventId, [InterpolatedStringHandlerArgument("logger", "eventId")] ref FatalMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void FatalMarkup(this Logger logger, LogEventId eventId, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "properties")] ref FatalMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void FatalMarkup(this Logger logger, LogEventId eventId, object? attachment, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment")] ref FatalMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with <see cref="LogLevel.Fatal"/> level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void FatalMarkup(this Logger logger, LogEventId eventId, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "eventId", "attachment", "properties")] ref FatalMarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="msg">The markup message.</param>
    public static void LogMarkup(this Logger logger, LogLevel level, string msg)
    {
        if (!logger.IsEnabled(level)) return;
        logger.LogText(level, default, null, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void LogMarkup(this Logger logger, LogLevel level, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(level)) return;
        logger.LogText(level, default, null, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void LogMarkup(this Logger logger, LogLevel level, object? attachment, string msg)
    {
        if (!logger.IsEnabled(level)) return;
        logger.LogText(level, default, attachment, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void LogMarkup(this Logger logger, LogLevel level, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(level)) return;
        logger.LogText(level, default, attachment, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void LogMarkup(this Logger logger, LogLevel level, LogEventId eventId, string msg)
    {
        if (!logger.IsEnabled(level)) return;
        logger.LogText(level, eventId, null, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void LogMarkup(this Logger logger, LogLevel level, LogEventId eventId, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(level)) return;
        logger.LogText(level, eventId, null, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void LogMarkup(this Logger logger, LogLevel level, LogEventId eventId, object? attachment, string msg)
    {
        if (!logger.IsEnabled(level)) return;
        logger.LogText(level, eventId, attachment, default, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The markup message.</param>
    public static void LogMarkup(this Logger logger, LogLevel level, LogEventId eventId, object? attachment, LogProperties properties, string msg)
    {
        if (!logger.IsEnabled(level)) return;
        logger.LogText(level, eventId, attachment, in properties, msg, isMarkup: true);
    }

    /// <summary>
    /// Logs a markup message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void LogMarkup(this Logger logger, LogLevel level, [InterpolatedStringHandlerArgument("logger", "level")] ref MarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void LogMarkup(this Logger logger, LogLevel level, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "level", "properties")] ref MarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void LogMarkup(this Logger logger, LogLevel level, object? attachment, [InterpolatedStringHandlerArgument("logger", "level", "attachment")] ref MarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void LogMarkup(this Logger logger, LogLevel level, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "level", "attachment", "properties")] ref MarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void LogMarkup(this Logger logger, LogLevel level, LogEventId eventId, [InterpolatedStringHandlerArgument("logger", "level", "eventId")] ref MarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void LogMarkup(this Logger logger, LogLevel level, LogEventId eventId, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "level", "eventId", "properties")] ref MarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void LogMarkup(this Logger logger, LogLevel level, LogEventId eventId, object? attachment, [InterpolatedStringHandlerArgument("logger", "level", "eventId", "attachment")] ref MarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();

    /// <summary>
    /// Logs a markup message with a level.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="level">The level of the message. Nothing is logged for <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="properties">Structured properties associated with the message.</param>
    /// <param name="msg">The interpolated markup message. Markup tags in the values are escaped.</param>
    [OverloadResolutionPriority(1)]
    public static void LogMarkup(this Logger logger, LogLevel level, LogEventId eventId, object? attachment, LogProperties properties, [InterpolatedStringHandlerArgument("logger", "level", "eventId", "attachment", "properties")] ref MarkupInterpolatedLogMessage msg)
        => msg.Builder.Log();
}
