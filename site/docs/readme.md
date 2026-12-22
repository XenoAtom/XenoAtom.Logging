---
title: "User Guide"
---

# User Guide

![XenoAtom.Logging demo screenshot](../img/screenshot.png){.terminal}

Welcome to the XenoAtom.Logging documentation.

This section is organized as a practical map: start quickly, then go deeper by topic based on your use case.

## Start here

- [Getting Started](getting-started.md): install packages, configure logging, and run your first sync/async setup.
- [Migration from Microsoft.Extensions.Logging](microsoft-extensions-logging.md): API mapping and rollout guidance.
- [Migration from 1.x to 2.0](migration-2.md): what changes when you update.
- [Package Consumption Guide](packages.md): package layout and when to use each package.

## Core runtime topics

- [Messages, Properties and Scopes](messages.md): log methods, typed properties, scopes, and how a writer reads them.
- [Binary Records](records.md): store messages, send them to another process and dispatch them again.
- [Filtering and Routing](filtering.md): logger hierarchy, writer fan-out, and filters.
- [File and JSON Writers](file-writer.md): rolling files, retention, JSONL output, and failure handling.
- [Memory and Async Writers](memory-async-writers.md): keep the latest messages in memory, and isolate slow writers.
- [Flush, Shutdown and Failures](shutdown.md): when messages reach their destination, and what happens when a writer fails.
- [Thread Safety](thread-safety.md): what is safe concurrently and what must be configured carefully.

## Formatting and generated APIs

- [Log Formatters](log-formatter.md): built-in formatters, template syntax, and custom formatter generation.
- [Source-generated Logging](source-generator.md): `[LogMethod]`, `[LogMethodMarkup]`, and diagnostics.

## Terminal and UI output

- [Terminal Integration](terminal.md): `TerminalLogWriter`, `TerminalLogControlWriter`, markup, and styling.
- [Terminal Visual Examples](terminal-visuals.md): rendered examples and styling walkthrough.

## Performance and deployment

- [Benchmarks](benchmarks.md): benchmark setup, scenarios, and interpretation guidance.
- [Native AOT and Trimming](aot.md): AOT/trimming-oriented behavior and constraints.

## Recommended reading order

1. [Getting Started](getting-started.md)
2. [Messages, Properties and Scopes](messages.md)
3. [Filtering and Routing](filtering.md)
4. [File and JSON Writers](file-writer.md)
5. [Log Formatters](log-formatter.md)
6. [Thread Safety](thread-safety.md)
7. [Flush, Shutdown and Failures](shutdown.md)
