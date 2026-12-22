// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace XenoAtom.Logging;

internal sealed class ComputedLoggerState
{
    public ComputedLoggerState(LogMessageProcessor processor, LogConfigurationGeneration generation, LogLevel level, LoggerOverflowMode overflowMode)
    {
        Processor = processor;
        Generation = generation;
        Level = level;
        OverflowMode = overflowMode;
    }

    public readonly LogMessageProcessor Processor;

    public readonly LogConfigurationGeneration Generation;

    public readonly LogLevel Level;

    public readonly LoggerOverflowMode OverflowMode;

    public LogWritersPerLevel WritersPerLevel;

    [InlineArray(Length)]
    public struct LogWritersPerLevel
    {
        public const int Length = (int)LogLevel.None + 1;

        public LogWriter[] Writers;
    }
}
