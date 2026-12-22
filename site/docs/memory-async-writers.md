---
title: "Memory and Async Writers"
---

# Memory and Async Writers

These two writers complete the others: one keeps messages in memory, the other isolates a slow writer.

## `MemoryLogWriter`

It keeps the latest messages as [binary records](records.md) in a memory of a fixed size, 1 MiB by default. New messages replace the
oldest ones, and logging to it allocates nothing.

```csharp
var memory = new MemoryLogWriter(capacity: 256 * 1024);
config.RootLogger.Writers.Add(memory);
```

### Show the latest messages

```csharp
ReadOnlySpan<byte> records = memory.ToArray();
while (LogRecord.Read(records, out var record, out var size) == OperationStatus.Done)
{
    Console.WriteLine($"{record.Timestamp:HH:mm:ss.fff} {record.Level} {Encoding.UTF8.GetString(record.Text)}");
    records = records[size..];
}
```

`CopyLatestTo` copies the newest messages that fit into a buffer, without allocating. `OverwrittenCount` is the number of messages
that were replaced. All members can be used at any time from any thread, even after logging is shut down.

### Keep the first messages until a writer is available

A program can log before it knows where to write, for example before a disk is mounted:

```csharp
var file = new FileLogWriter("/data/logs/app.log");
config.RootLogger.Writers.Add(file);
config.ApplyChanges();
LogManager.Flush();
memory.ReplayTo(file);
```

`Flush` waits for the messages that were logged before the change and are not in memory yet: without it, the file would miss them.
No message is lost if it returns `true` and if `OverwrittenCount` is zero. New messages can be written between the replayed ones. A
message logged between `ApplyChanges` and `ReplayTo` can be written twice, with the same `SequenceId`.

`ReplayTo` calls `LogWriter.Dispatch` for each record. This method gives a record to one writer only, while
[`Logger.Dispatch`](records.md#dispatch-a-record) gives it to all the writers of a logger.
Do not dispose the other writer during the call.

## `AsyncLogWriter`

Writers share a thread, the one that logs or the one of the asynchronous mode, so a slow writer delays the others. `AsyncLogWriter`
gives a writer its own thread and its own queue:

```csharp
config.RootLogger.Writers.Add(new StreamLogWriter(serialConsole));
config.RootLogger.Writers.Add(new AsyncLogWriter(databaseWriter, new AsyncLogWriterOptions
{
    QueueCapacity = 4096,
    BatchSize = 500,
    FlushOnIdle = false,
    FlushInterval = TimeSpan.FromSeconds(2)
}));
```

- It works in synchronous and asynchronous modes. In synchronous mode, it makes a single writer asynchronous.
- It owns the other writer: do not add this one to the configuration too.
- `OverflowMode` is what happens when its queue is full. `Block` makes the other writers wait.
- The options about batches decide when `OnBatchCompleted` is called on the other writer. A writer to a database can commit a
  transaction there.
- `LogManager.Flush()` and `Shutdown()` wait for its queue. When it is disposed, the messages that are still in the queue after
  `ShutdownTimeout` are lost, which is reported to `LogManagerConfig.ErrorHandler`. This timeout should not be longer than the one of
  the configuration.
- `DroppedMessages` counts the messages that the other writer did not receive. They are not in `LogManager.GetDiagnostics()`.
