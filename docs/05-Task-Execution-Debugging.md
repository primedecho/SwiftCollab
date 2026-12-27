# Task execution debugging

Activity 4 reviews the original `TaskExecutor` and replaces it with a resilient sequential executor. The original implementation remains in [`SwiftCollab.App/Baseline/TaskExecutor.cs`](../SwiftCollab.App/Baseline/TaskExecutor.cs). The corrected implementation is [`SwiftCollab.App/Optimization/ResilientTaskExecutor.cs`](../SwiftCollab.App/Optimization/ResilientTaskExecutor.cs).

Measured comparison results are in [`benchmarks/04-Task-Execution.md`](../benchmarks/04-Task-Execution.md).

## Original behavior

The original executor:

1. Accepts any `string?` into the queue, including null.
2. Dequeues tasks one at a time.
3. Throws if the task is null.
4. Throws if the task name contains `"Fail"`.
5. Lets any other execution error escape `ExecuteAll`.

Because `ExecuteAll` has no per-task `try/catch`, the first failure aborts the method. Tasks still in the queue are never attempted. The caller sees an exception instead of a success or failure report.

## Identified issues

| Issue | Original effect |
| --- | --- |
| Null task | `InvalidOperationException` during execution |
| Empty or whitespace task | Not validated; later execution can fail unpredictably |
| Name containing `"Fail"` | Exception aborts the remaining queue |
| Unexpected execution error | Exception aborts the remaining queue |
| No retry policy | A temporary failure is treated the same as a permanent crash |
| No statistics | The caller cannot see completed, failed, or retried counts |
| No structured logging | Failures are visible only as thrown exceptions |

## Applied fixes

### Input validation when adding tasks

`TryAdd` rejects null, empty, and whitespace names before they enter the queue. Rejected input increments `RejectedCount` and is logged as a warning. `Add` uses the same check and throws `ArgumentException` when the caller requires a hard failure.

### Defensive validation during execution

`ExecuteAll` validates the dequeued name again. This is a second line of defense if an invalid value ever reaches the queue.

### Safe sequential processing

The corrected executor still runs tasks one after another on the calling thread. No extra concurrency was added. The queue loop continues until every queued task has been attempted.

### Individual exception handling

Each task runs inside its own `try/catch`. A failure is recorded and logged, then the executor moves to the next task.

### Transient versus non-retriable errors

| Category | Examples | Retry? |
| --- | --- | --- |
| Invalid input | null, empty, whitespace | No |
| Permanent failure | `PermanentTaskException`, names containing `"Fail"` | No |
| Transient failure | `TransientTaskException` | Yes, up to `MaxRetries` |
| Unexpected error | any other exception | No |

`MaxRetries` is configurable and defaults to 3. The executor never retries invalid input or permanent failures. Transient retries stop when the limit is reached, so a failing task cannot loop indefinitely.

### Injectable execution

`ITaskRunner` performs the actual task work. Production code uses `DefaultTaskRunner`. Tests inject a scripted runner that can force permanent, transient, or unexpected failures on demand. That makes the failure cases reproducible.

### Logging, reporting and statistics

The executor uses `Microsoft.Extensions.Logging` for structured messages:

- information when a task succeeds
- warning when a transient failure is retried
- error when a task fails permanently, exhausts retries, or throws unexpectedly

`TaskExecutionReport` returns succeeded tasks, failed tasks, completed count, failed count, retry count, rejected count, and execution time.

### Empty queue

`ExecuteAll` on an empty queue returns a zeroed report. It does not throw.

## Original versus corrected outcomes

On an all-success list, both executors complete every task. The corrected executor is slower because it validates names, writes log messages, isolates exceptions, and builds a report.

On a mixed list that includes a transient failure, a `"Fail"` task, a null name, an unexpected crash, and a retry-limit task:

- the original executor completes the first two tasks and then crashes
- the corrected executor rejects the null name, retries only transient failures, records permanent and unexpected failures, and still runs the later successful task

The extra time on the corrected path is the cost of finishing the queue safely.

## Verification

```powershell
dotnet build SwiftCollab.sln
dotnet test SwiftCollab.sln
dotnet run --project SwiftCollab.App -c Release -- --compare-task-execution
```

The NUnit suite covers successful execution, null input, empty input, permanent failure, transient failure followed by success, retry-limit exhaustion, continued execution after failure, success and failure counts, and empty-queue handling.
