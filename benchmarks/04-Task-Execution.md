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

Each run created a fresh executor, added the same task list, and executed the queue. The original executor accepted null names. The corrected executor rejected them before execution.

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
| Successful tasks | Original | 20,000 | 0 | 0 | No |
| Successful tasks | Corrected | 20,000 | 0 | 0 | No |
| Mixed failures | Original | 2 | 1 | 0 | Yes |
| Mixed failures | Corrected | 3 | 4 | 4 | No |

The corrected mixed failed count includes the rejected null name plus `Fail-publish`, `Crash-notify`, and `Transient-retry-limit`. The four retries are one retry for `Transient-sync` and three retries for `Transient-retry-limit`.

## Successful tasks

### Original TaskExecutor

| Run | Time (ms) |
| --- | --- |
| 1 | 0.278 |
| 2 | 0.289 |
| 3 | 0.249 |
| 4 | 0.251 |
| 5 | 0.234 |
| 6 | 0.233 |
| 7 | 0.241 |
| 8 | 0.259 |
| 9 | 0.281 |
| 10 | 0.236 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.233 |
| Maximum | 0.289 |
| Average | 0.255 |
| Median | 0.250 |

### Resilient TaskExecutor

| Run | Time (ms) |
| --- | --- |
| 1 | 3.251 |
| 2 | 3.546 |
| 3 | 3.397 |
| 4 | 3.207 |
| 5 | 3.166 |
| 6 | 3.246 |
| 7 | 3.462 |
| 8 | 3.373 |
| 9 | 3.155 |
| 10 | 3.385 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 3.155 |
| Maximum | 3.546 |
| Average | 3.319 |
| Median | 3.312 |

Both executors completed all 20,000 successful tasks. The corrected executor was slower because it validates every name, isolates each call, records a report, and writes structured log events.

## Mixed failures

### Original TaskExecutor

| Run | Time (ms) |
| --- | --- |
| 1 | 0.010 |
| 2 | 0.013 |
| 3 | 0.007 |
| 4 | 0.008 |
| 5 | 0.005 |
| 6 | 0.005 |
| 7 | 0.004 |
| 8 | 0.004 |
| 9 | 0.022 |
| 10 | 0.011 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.004 |
| Maximum | 0.022 |
| Average | 0.009 |
| Median | 0.008 |

The original run is short because execution stopped at `Fail-publish`. The remaining tasks were left in the queue.

### Resilient TaskExecutor

| Run | Time (ms) |
| --- | --- |
| 1 | 0.026 |
| 2 | 0.029 |
| 3 | 0.022 |
| 4 | 0.020 |
| 5 | 0.016 |
| 6 | 0.015 |
| 7 | 0.022 |
| 8 | 0.015 |
| 9 | 0.016 |
| 10 | 0.015 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.015 |
| Maximum | 0.029 |
| Average | 0.020 |
| Median | 0.018 |

The corrected mixed run took longer because it continued after each failure and retried the transient tasks. It finished the whole list without crashing.

## Summary

| Scenario | Original median (ms) | Corrected median (ms) | Original completed | Corrected completed |
| --- | --- | --- | --- | --- |
| 20,000 successful tasks | 0.250 | 3.312 | 20,000 | 20,000 |
| Mixed failures | 0.008 | 0.018 | 2 | 3 |

The original executor is cheaper when every task succeeds, but it cannot survive the mixed workload. The corrected executor trades some per-task overhead for validation, bounded retries, continued execution, and complete success and failure counts.
