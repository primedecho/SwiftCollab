# Task execution debugging measurements

These figures are **actual measured results**. They compare the original abort-on-failure `TaskExecutor` with the corrected resilient executor under equivalent task lists. They are not proposed targets.

Debugging notes are in [`docs/05-Task-Execution-Debugging.md`](../docs/05-Task-Execution-Debugging.md).

## Testing conditions

| Condition | Value |
| --- | --- |
| Date | 27 December 2026 |
| Operating system | Windows 10.0.26300 |
| Processor | 13th Gen Intel Core i7-13700F, 16 cores, 24 logical processors |
| Memory | 32 GB |
| .NET SDK | 10.0.405 |
| Target framework | net10.0 |
| Configuration | Release |
| Command | `dotnet run --project SwiftCollab.App -c Release -- --compare-task-execution` |
| Timing method | `Stopwatch` around enqueue plus `ExecuteAll` |
| Warm-up runs discarded | 8 |
| Measured runs | 10 |
| Successful dataset | 20,000 task names `Process-00001` … `Process-20000` |
| Corrected retry limit | 3 |
| Corrected logging | `NullLogger`, so console output is not part of the measured time |
| Execution model | Sequential on the calling thread |

Each run created a fresh executor, added the same task list, and executed the queue. The original executor accepted null names. The corrected executor rejected them before execution. The median of 10 runs is the average of the two central ordered values.

## Datasets

Successful tasks: 20,000 names that neither executor treats as failures.

Mixed failures:

| Order | Task | Original behavior | Corrected behavior |
| --- | --- | --- | --- |
| 1 | `LoadWorkspace` | Success | Success |
| 2 | `Transient-sync` | Success, because the name does not contain `"Fail"` | Transient failure, then success on retry |
| 3 | `Fail-publish` | Throws and aborts | Permanent failure, no retry |
| 4 | `null` | Would throw if reached | Rejected at add time |
| 5 | `Crash-notify` | Never reached | Unexpected failure, no retry |
| 6 | `PublishDigest` | Never reached | Success |
| 7 | `Transient-retry-limit` | Never reached | Transient failure until the retry limit |

## Outcome comparison

| Scenario | Implementation | Completed | Failed | Retries | Crashed |
| --- | --- | --- | --- | --- | --- |
| Successful tasks | Original | 20000 | 0 | 0 | No |
| Successful tasks | Corrected | 20000 | 0 | 0 | No |
| Mixed failures | Original | 2 | 1 | 0 | Yes |
| Mixed failures | Corrected | 3 | 4 | 4 | No |

The corrected mixed failed count includes the rejected null name plus `Fail-publish`, `Crash-notify`, and `Transient-retry-limit`. The four retries are one retry for `Transient-sync` and three retries for `Transient-retry-limit`.

## Successful tasks

### Original TaskExecutor

| Run | Time (ms) |
| --- | --- |
| 1 | 0.295 |
| 2 | 0.280 |
| 3 | 0.258 |
| 4 | 0.259 |
| 5 | 0.245 |
| 6 | 0.236 |
| 7 | 0.233 |
| 8 | 0.232 |
| 9 | 0.241 |
| 10 | 0.239 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.232 |
| Maximum | 0.295 |
| Average | 0.252 |
| Median | 0.243 |

The original executor completed all 20,000 successful tasks.

### Resilient TaskExecutor

| Run | Time (ms) |
| --- | --- |
| 1 | 3.440 |
| 2 | 3.629 |
| 3 | 3.531 |
| 4 | 3.454 |
| 5 | 3.640 |
| 6 | 3.569 |
| 7 | 3.456 |
| 8 | 3.569 |
| 9 | 3.439 |
| 10 | 3.477 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 3.439 |
| Maximum | 3.640 |
| Average | 3.520 |
| Median | 3.504 |

Both executors completed all 20,000 successful tasks. The corrected executor was slower because it validates every name, isolates each call, records a report, and writes structured log events.

## Mixed failures

### Original TaskExecutor

| Run | Time (ms) |
| --- | --- |
| 1 | 0.008 |
| 2 | 0.006 |
| 3 | 0.006 |
| 4 | 0.004 |
| 5 | 0.012 |
| 6 | 0.009 |
| 7 | 0.006 |
| 8 | 0.005 |
| 9 | 0.005 |
| 10 | 0.005 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.004 |
| Maximum | 0.012 |
| Average | 0.007 |
| Median | 0.006 |

The original run is short because execution stopped at `Fail-publish`. The remaining tasks were left in the queue.

### Resilient TaskExecutor

| Run | Time (ms) |
| --- | --- |
| 1 | 0.019 |
| 2 | 0.022 |
| 3 | 0.019 |
| 4 | 0.018 |
| 5 | 0.022 |
| 6 | 0.017 |
| 7 | 0.016 |
| 8 | 0.016 |
| 9 | 0.016 |
| 10 | 0.024 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.016 |
| Maximum | 0.024 |
| Average | 0.019 |
| Median | 0.018 |

The corrected mixed run took longer because it continued after each failure and retried the transient tasks. It finished the whole list without crashing.

## Summary

| Scenario | Original median (ms) | Corrected median (ms) | Original completed | Corrected completed |
| --- | --- | --- | --- | --- |
| 20,000 successful tasks | 0.243 | 3.504 | 20,000 | 20,000 |
| Mixed failures | 0.006 | 0.018 | 2 | 3 |

The original executor is cheaper when every task succeeds, but it cannot survive the mixed workload. The corrected executor trades some per-task overhead for validation, bounded retries, continued execution, and complete success and failure counts.
