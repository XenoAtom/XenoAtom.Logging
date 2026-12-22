// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace XenoAtom.Logging;

/// <summary>
/// Builds a log message piece by piece, in reused buffers.
/// </summary>
/// <remarks>
/// <para>
/// Log methods with an interpolated string and methods with <see cref="LogMethodAttribute"/> use this type. Use it directly to
/// build a message with a loop or with conditions. Nothing is logged until <see cref="Log"/> is called.
/// </para>
/// <para>
/// All methods do nothing if <see cref="IsEnabled"/> is <see langword="false"/>. Do not copy an instance.
/// Dispose it if the message may not be logged in the end, to reuse its buffers.
/// </para>
/// <para>
/// A value that fails to format is replaced by an error marker. Nothing is allocated once the buffers have their working size,
/// unless a value allocates to format itself.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// using var builder = new LogMessageBuilder(logger, LogLevel.Info);
/// if (builder.IsEnabled)
/// {
///     builder.AppendLiteral("Devices:");
///     foreach (var device in devices)
///     {
///         builder.AppendLiteral(" ");
///         builder.AppendFormatted(device.Name);
///     }
///
///     builder.AddProperty("count", devices.Count);
///     builder.Log();
/// }
/// </code>
/// </example>
public ref struct LogMessageBuilder : IDisposable
{
    private LogMessageInternal? _message;

    /// <summary>
    /// Starts a message.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="level">The level of the message.</param>
    public LogMessageBuilder(Logger logger, LogLevel level) : this(logger, level, LogEventId.Empty, null, null)
    {
    }

    /// <summary>
    /// Starts a message.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="level">The level of the message.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message, such as an exception.</param>
    /// <param name="messageTemplate">An optional constant that identifies the messages of the same kind.</param>
    public LogMessageBuilder(Logger logger, LogLevel level, LogEventId eventId, object? attachment, string? messageTemplate)
        : this(logger, level, eventId, attachment, default, messageTemplate, isMarkup: false, textCapacity: 0)
    {
    }

    /// <summary>
    /// Starts a message that can contain markup.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="level">The level of the message.</param>
    /// <param name="eventId">The event identifier associated with the message.</param>
    /// <param name="attachment">An optional attachment associated with the message.</param>
    /// <param name="messageTemplate">An optional constant that identifies messages of the same kind.</param>
    /// <param name="isMarkup">
    /// Indicates that literals contain markup tags. Tags in the values are then escaped in the text, and not in the properties.
    /// </param>
    public LogMessageBuilder(Logger logger, LogLevel level, LogEventId eventId, object? attachment, string? messageTemplate, bool isMarkup)
        : this(logger, level, eventId, attachment, default, messageTemplate, isMarkup, textCapacity: 0)
    {
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal LogMessageBuilder(
        Logger logger,
        LogLevel level,
        LogEventId eventId,
        object? attachment,
        scoped in LogProperties properties,
        string? messageTemplate,
        bool isMarkup,
        int textCapacity)
    {
        _message = logger.IsEnabled(level)
            ? logger.TryCreateMessage(level, eventId, attachment, in properties, messageTemplate, isMarkup, textCapacity)
            : null;
    }

    /// <summary>
    /// Gets a value indicating whether there is a message to build. There is none if the level of the logger does not allow it, if
    /// the queue is full, or after a call to <see cref="Log"/> or <see cref="Dispose"/>.
    /// </summary>
    public readonly bool IsEnabled => _message is not null;

    /// <summary>
    /// Appends a text.
    /// </summary>
    /// <param name="text">The text.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void AppendLiteral(ReadOnlySpan<char> text) => _message?.AppendText(text);

    /// <summary>
    /// Appends a text.
    /// </summary>
    /// <param name="text">The text.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void AppendLiteral(string text) => _message?.AppendText(text);

    /// <summary>
    /// Appends a UTF-8 text.
    /// </summary>
    /// <param name="utf8Text">The text.</param>
    public readonly void AppendLiteral(ReadOnlySpan<byte> utf8Text) => _message?.AppendText(utf8Text, alignment: 0);

    /// <summary>
    /// Appends a string.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="alignment">The minimum width. The value is aligned to the left if it is negative.</param>
    /// <param name="format">Ignored.</param>
    /// <param name="name">The name of the property that <see cref="LogManagerConfig.CaptureInterpolatedValues"/> creates.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [OverloadResolutionPriority(1)]
    public readonly void AppendFormatted(string? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
    {
        if (_message is { } message)
        {
            message.AppendText(value, alignment);
            if (message.CapturesValues)
            {
                message.CaptureProperty(name, value);
            }
        }
    }

    /// <summary>
    /// Appends a text.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="alignment">The minimum width. The value is aligned to the left if it is negative.</param>
    /// <param name="format">Ignored.</param>
    /// <param name="name">The name of the property that <see cref="LogManagerConfig.CaptureInterpolatedValues"/> creates.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void AppendFormatted(ReadOnlySpan<char> value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
    {
        if (_message is { } message)
        {
            message.AppendText(value, alignment);
            if (message.CapturesValues)
            {
                message.CaptureProperty(name, value);
            }
        }
    }

    /// <summary>
    /// Appends a UTF-8 text.
    /// </summary>
    /// <param name="utf8Value">The value.</param>
    /// <param name="alignment">The minimum width. The value is aligned to the left if it is negative.</param>
    /// <param name="format">Ignored.</param>
    /// <param name="name">The name of the property that <see cref="LogManagerConfig.CaptureInterpolatedValues"/> creates.</param>
    public readonly void AppendFormatted(ReadOnlySpan<byte> utf8Value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(utf8Value))] string? name = null)
    {
        if (_message is { } message)
        {
            var start = message.Text.Length;
            var text = message.AppendText(utf8Value, alignment);
            if (message.CapturesValues)
            {
                message.CaptureProperty(name, text);
            }

            if (message.IsMarkup)
            {
                message.EscapeMarkup(start);
            }
        }
    }

    /// <summary>
    /// Appends a boolean.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="alignment">The minimum width. The value is aligned to the left if it is negative.</param>
    /// <param name="format">Ignored.</param>
    /// <param name="name">The name of the property that <see cref="LogManagerConfig.CaptureInterpolatedValues"/> creates.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void AppendFormatted(bool value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
    {
        if (_message is { } message)
        {
            message.AppendText(value ? bool.TrueString : bool.FalseString, alignment);
            if (message.CapturesValues && name is not null)
            {
                message.PropertyList.Add(name, value);
            }
        }
    }

    /// <summary>
    /// Appends a nullable boolean, or nothing if it is <see langword="null"/>.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="alignment">The minimum width. The value is aligned to the left if it is negative.</param>
    /// <param name="format">Ignored.</param>
    /// <param name="name">The name used when capturing interpolated values.</param>
    public readonly void AppendFormatted(bool? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
    {
        if (value.HasValue)
        {
            AppendFormatted(value.GetValueOrDefault(), alignment, format, name);
        }
        else
        {
            AppendFormatted((string?)null, alignment, format, name);
        }
    }

    /// <summary>
    /// Appends a value.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value.</param>
    /// <param name="alignment">The minimum width. The value is aligned to the left if it is negative.</param>
    /// <param name="format">The format, or <see langword="null"/> for the default one.</param>
    /// <param name="name">The name of the property that <see cref="LogManagerConfig.CaptureInterpolatedValues"/> creates.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void AppendFormatted<T>(T value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
        where T : unmanaged, ISpanFormattable
        => _message?.AppendValue(value, alignment, format, _message.CapturesValues ? name : null);

    /// <summary>
    /// Appends a value, or nothing if it is <see langword="null"/>.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value.</param>
    /// <param name="alignment">The minimum width. The value is aligned to the left if it is negative.</param>
    /// <param name="format">The format, or <see langword="null"/> for the default one.</param>
    /// <param name="name">The name of the property that <see cref="LogManagerConfig.CaptureInterpolatedValues"/> creates.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void AppendFormatted<T>(T? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
        where T : unmanaged, ISpanFormattable
        => _message?.AppendValue(value, alignment, format, _message.CapturesValues ? name : null);

    /// <summary>
    /// Appends an object that formats itself without allocating a string, such as an <see cref="System.Net.IPAddress"/>, or
    /// nothing if it is <see langword="null"/>.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="alignment">The minimum width. The value is aligned to the left if it is negative.</param>
    /// <param name="format">The format, or <see langword="null"/> for the default one.</param>
    /// <param name="name">The name of the property that <see cref="LogManagerConfig.CaptureInterpolatedValues"/> creates.</param>
    public readonly void AppendFormatted(ISpanFormattable? value, int alignment = 0, string? format = null, [CallerArgumentExpression(nameof(value))] string? name = null)
        => _message?.AppendValue(value, alignment, format, _message.CapturesValues ? name : null);

    /// <summary>
    /// Appends a string and adds it as a property.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    /// <param name="alignment">The minimum width. The value is aligned to the left if it is negative.</param>
    [OverloadResolutionPriority(1)]
    public readonly void AppendProperty(string name, string? value, int alignment = 0)
    {
        if (_message is { } message)
        {
            message.AppendText(value, alignment);
            message.PropertyList.Add(name, value);
        }
    }

    /// <summary>
    /// Appends a character span and adds it as a property.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    /// <param name="alignment">The minimum width. The value is aligned to the left if it is negative.</param>
    public readonly void AppendProperty(string name, ReadOnlySpan<char> value, int alignment = 0)
    {
        if (_message is { } message)
        {
            message.AppendText(value, alignment);
            message.PropertyList.Add(name, value);
        }
    }

    /// <summary>
    /// Appends a boolean and adds it as a property.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    /// <param name="alignment">The minimum width. The value is aligned to the left if it is negative.</param>
    public readonly void AppendProperty(string name, bool value, int alignment = 0)
    {
        if (_message is { } message)
        {
            message.AppendText(value ? bool.TrueString : bool.FalseString, alignment);
            message.PropertyList.Add(name, value);
        }
    }

    /// <summary>
    /// Appends a nullable boolean and adds it as a property.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    /// <param name="alignment">The minimum width. The value is aligned to the left if it is negative.</param>
    public readonly void AppendProperty(string name, bool? value, int alignment = 0)
    {
        if (value.HasValue)
        {
            AppendProperty(name, value.GetValueOrDefault(), alignment);
        }
        else
        {
            AppendProperty(name, (string?)null, alignment);
        }
    }

    /// <summary>
    /// Appends a value and adds it as a property.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    /// <param name="alignment">The minimum width. The value is aligned to the left if it is negative.</param>
    /// <param name="format">The format of the text, or <see langword="null"/> for the default one. The property ignores it.</param>
    public readonly void AppendProperty<T>(string name, T value, int alignment = 0, string? format = null) where T : unmanaged, ISpanFormattable
        => _message?.AppendValue(value, alignment, format, name);

    /// <summary>
    /// Appends a value, or nothing if it is <see langword="null"/>, and adds it as a property.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    /// <param name="alignment">The minimum width. The value is aligned to the left if it is negative.</param>
    /// <param name="format">The format of the text, or <see langword="null"/> for the default one. The property ignores it.</param>
    public readonly void AppendProperty<T>(string name, T? value, int alignment = 0, string? format = null) where T : unmanaged, ISpanFormattable
        => _message?.AppendValue(value, alignment, format, name);

    /// <summary>
    /// Appends a span-formattable object and adds it as a property, or adds null if it is <see langword="null"/>.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    /// <param name="alignment">The minimum width. The value is aligned to the left if it is negative.</param>
    /// <param name="format">The format of the text. The property uses the canonical format of its kind.</param>
    public readonly void AppendProperty(string name, ISpanFormattable? value, int alignment = 0, string? format = null)
        => _message?.AppendValue(value, alignment, format, name);

    /// <summary>
    /// Adds a property that is not part of the text.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    [OverloadResolutionPriority(1)]
    public readonly void AddProperty(string name, string? value) => _message?.PropertyList.Add(name, value);

    /// <summary>
    /// Adds a property that is not part of the text.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    public readonly void AddProperty(string name, ReadOnlySpan<char> value) => _message?.PropertyList.Add(name, value);

    /// <summary>
    /// Adds a property that is not part of the text.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    public readonly void AddProperty(string name, bool value) => _message?.PropertyList.Add(name, value);

    /// <summary>
    /// Adds a nullable boolean property that is not part of the text.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    public readonly void AddProperty(string name, bool? value) => _message?.PropertyList.Add(name, value);

    /// <summary>
    /// Adds a property that is not part of the text.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    public readonly void AddProperty<T>(string name, T value) where T : unmanaged, ISpanFormattable => _message?.PropertyList.Add(name, value);

    /// <summary>
    /// Adds a property that is not part of the text.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    public readonly void AddProperty<T>(string name, T? value) where T : unmanaged, ISpanFormattable => _message?.PropertyList.Add(name, value);

    /// <summary>
    /// Adds a span-formattable object as a property, or adds null if it is <see langword="null"/>.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    public readonly void AddProperty(string name, ISpanFormattable? value)
    {
        if (_message is { } message)
        {
            if (value is null)
            {
                message.PropertyList.AddNull(name);
            }
            else
            {
                message.PropertyList.AddValue(name, value);
            }
        }
    }

    /// <summary>
    /// Adds copies of properties.
    /// </summary>
    /// <param name="properties">The properties to copy.</param>
    public readonly void AddProperties(LogProperties properties) => _message?.PropertyList.AddRange(properties);

    /// <summary>
    /// Logs the message. This instance does nothing afterwards.
    /// </summary>
    public void Log()
    {
        if (_message is { } message)
        {
            _message = null;
            message.Logger.Submit(message);
        }
    }

    /// <summary>
    /// Discards the message if it was not logged.
    /// </summary>
    public void Dispose()
    {
        if (_message is { } message)
        {
            _message = null;
            message.ReturnUnsubmitted();
        }
    }
}
