---
title: "Thread Safety"
---

# Thread Safety

This document summarizes thread-safety guarantees and configuration rules for `XenoAtom.Logging`.

## Runtime usage

- `LogManager` static APIs are thread-safe.
- `Logger` instances are safe for concurrent log calls.
- `LogWriter` implementations may receive concurrent calls depending on processor mode and configuration.
- A writer is never disposed while it is in use, including when logging is shut down or reconfigured by another thread.

Writer exceptions do not propagate to the caller of a log method. See [Writer failures](shutdown.md#writer-failures).

## Configuration mutation

- Treat `LogManagerConfig`, `LoggerConfig.Writers`, and writer filter collections as single-threaded configuration objects.
- Build or update configuration from one thread, then call `LogManagerConfig.ApplyChanges()` to publish it. Until then, both existing and newly requested loggers use the previous snapshot, filters included, so this is safe while other threads log.

## `LogProperties` ownership

- `LogProperties` is a mutable value type that rents pooled buffers.
- Avoid copying populated `LogProperties` values.
- Dispose only the original owner instance. Log calls and scopes have their own copy, so it can be disposed right after the call.
- If you need to merge properties, create a new instance and call `AddRange`.

## Writer-specific notes

- `StreamLogWriter` serializes stream writes internally and can optionally own/dispose its stream.
- `FileLogWriter` serializes file operations internally and is safe for concurrent logging.
- `MemoryLogWriter` can be read, replayed and cleared while other threads log.
- `AsyncLogWriter` calls its inner writer from a single thread.
- `TerminalLogWriter` writes through `XenoAtom.Terminal`; `TerminalLogStyleConfiguration` should be treated as startup-time configuration (not thread-safe for concurrent mutation/read).
