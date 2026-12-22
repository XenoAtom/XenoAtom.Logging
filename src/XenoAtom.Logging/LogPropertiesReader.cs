// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging;

/// <summary>
/// Represents a reader over structured log properties.
/// </summary>
public readonly ref struct LogPropertiesReader
{
    internal LogPropertiesReader(ReadOnlySpan<byte> payload, int count)
    {
        Payload = payload;
        Count = count;
    }

    internal ReadOnlySpan<byte> Payload { get; }

    /// <summary>
    /// Gets the number of properties in this reader.
    /// </summary>
    public int Count { get; }

    /// <summary>
    /// Gets a property by index. Prefer an enumeration to read all properties.
    /// </summary>
    /// <param name="index">The index of the property.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is not the index of a property.</exception>
    public LogProperty this[int index]
    {
        get
        {
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Count);
            var position = 0;
            var property = default(LogProperty);
            for (var i = 0; i <= index; i++)
            {
                property = LogPropertiesEncoding.ReadEntry(Payload, ref position);
            }

            return property;
        }
    }

    /// <summary>
    /// Gets an enumerator over properties.
    /// </summary>
    /// <returns>The enumerator.</returns>
    public Enumerator GetEnumerator() => new(this);

    /// <summary>
    /// Finds the first property with a name.
    /// </summary>
    /// <param name="name">The property name.</param>
    /// <param name="property">The property.</param>
    /// <returns><see langword="true"/> if the property exists; otherwise <see langword="false"/>.</returns>
    public bool TryGetProperty(ReadOnlySpan<char> name, out LogProperty property)
    {
        foreach (var candidate in this)
        {
            if (candidate.Name.SequenceEqual(name))
            {
                property = candidate;
                return true;
            }
        }

        property = default;
        return false;
    }

    /// <summary>
    /// Determines whether the reader contains an exact name/value property pair.
    /// </summary>
    /// <param name="name">The property name.</param>
    /// <param name="value">The text of the property value.</param>
    /// <returns><see langword="true"/> if the property exists; otherwise <see langword="false"/>.</returns>
    public bool Contains(ReadOnlySpan<char> name, ReadOnlySpan<char> value)
    {
        foreach (var property in this)
        {
            if (property.Name.SequenceEqual(name) && property.Value.SequenceEqual(value))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Enumerator for <see cref="LogPropertiesReader"/>.
    /// </summary>
    public ref struct Enumerator
    {
        private readonly ReadOnlySpan<byte> _payload;
        private int _remainingCount;
        private int _position;

        internal Enumerator(LogPropertiesReader reader)
        {
            _payload = reader.Payload;
            _remainingCount = reader.Count;
        }

        /// <summary>
        /// Advances to the next property in the reader.
        /// </summary>
        /// <returns><see langword="true"/> when a property is available; otherwise <see langword="false"/>.</returns>
        public bool MoveNext()
        {
            if (_remainingCount == 0)
            {
                return false;
            }

            _remainingCount--;
            Current = LogPropertiesEncoding.ReadEntry(_payload, ref _position);
            return true;
        }

        /// <summary>
        /// Gets the current property.
        /// </summary>
        public LogProperty Current { get; private set; }
    }
}
