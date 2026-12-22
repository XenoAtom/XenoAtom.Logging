// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging;

/// <summary>
/// Extensions of <see cref="Logger"/> for messages with markup, such as <c>[green]ready[/]</c>.
/// </summary>
/// <remarks>
/// They behave as the methods for plain messages: they never throw because of a value, and evaluate the values of an
/// interpolated string only if the message is logged.
/// </remarks>
public static partial class LoggerMarkupExtensions
{
}
