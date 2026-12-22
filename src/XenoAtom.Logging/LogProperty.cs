// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace XenoAtom.Logging;

/// <summary>
/// Represents a single named property.
/// </summary>
public readonly ref struct LogProperty
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LogProperty"/> struct with a text value.
    /// </summary>
    /// <param name="name">The property name.</param>
    /// <param name="value">The property value.</param>
    public LogProperty(ReadOnlySpan<char> name, ReadOnlySpan<char> value) : this(name, value, LogPropertyKind.Text)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LogProperty"/> struct.
    /// </summary>
    /// <param name="name">The property name.</param>
    /// <param name="value">The text of the property value.</param>
    /// <param name="kind">The kind of value that the text represents.</param>
    public LogProperty(ReadOnlySpan<char> name, ReadOnlySpan<char> value, LogPropertyKind kind)
    {
        Name = name;
        Value = value;
        Kind = kind;
    }

    /// <summary>
    /// Gets the property name, empty for an unnamed property.
    /// </summary>
    public ReadOnlySpan<char> Name { get; }

    /// <summary>
    /// Gets the text of the property value.
    /// </summary>
    public ReadOnlySpan<char> Value { get; }

    /// <summary>
    /// Gets the kind of value that <see cref="Value"/> represents.
    /// </summary>
    public LogPropertyKind Kind { get; }

    /// <summary>
    /// Reads the value as a type, such as <see cref="int"/>, <see cref="bool"/> or <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <typeparam name="T">The type to read.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> if the value is not null and its text represents a <typeparamref name="T"/>.</returns>
    public bool TryGetValue<T>([MaybeNullWhen(false)] out T value) where T : ISpanParsable<T>
    {
        if (Kind != LogPropertyKind.Null)
        {
            return T.TryParse(Value, CultureInfo.InvariantCulture, out value);
        }

        value = default;
        return false;
    }
}
