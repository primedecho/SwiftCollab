# Final testing

This document records the final correctness and performance review of SwiftCollab. Every result below comes from an actual command, NUnit test, or targeted verification run on this machine. No timings were invented.

Related records:

- Algorithm notes: [`docs/01-Baseline.md`](01-Baseline.md), [`docs/02-Binary-Tree.md`](02-Binary-Tree.md), [`docs/03-Task-Scheduling.md`](03-Task-Scheduling.md), [`docs/04-Sorting-Optimization.md`](04-Sorting-Optimization.md), [`docs/05-Task-Execution-Debugging.md`](05-Task-Execution-Debugging.md)
- Measured results: [`benchmarks/01-Baseline.md`](../benchmarks/01-Baseline.md), [`benchmarks/01-Binary-Tree.md`](../benchmarks/01-Binary-Tree.md), [`benchmarks/02-Priority-Queue.md`](../benchmarks/02-Priority-Queue.md), [`benchmarks/03-Sorting.md`](../benchmarks/03-Sorting.md), [`benchmarks/04-Task-Execution.md`](../benchmarks/04-Task-Execution.md)
- Consolidated report: [`docs/Performance-Report.md`](Performance-Report.md)

## Environment

| Item | Value |
| --- | --- |
| Date | 27 December 2026 |
| Operating system | Windows 10.0.26300 |
| Processor | 13th Gen Intel Core i7-13700F, 16 cores, 24 logical processors |
| Memory | 32 GB |
| .NET SDK | 10.0.405 |
| Target framework | net10.0 |
| Test framework | NUnit 4.3.2 |
| Timing method | `System.Diagnostics.Stopwatch` |
| Seed | `20261227` |

## Commands executed

```powershell
dotnet test SwiftCollab.sln
dotnet build SwiftCollab.sln -c Release
dotnet test SwiftCollab.sln -c Release
dotnet run --project SwiftCollab.App -c Release --no-build -- --measure-baseline
dotnet run --project SwiftCollab.App -c Release --no-build -- --compare-binary-tree
dotnet run --project SwiftCollab.App -c Release --no-build -- --compare-priority-queue
dotnet run --project SwiftCollab.App -c Release --no-build -- --compare-sorting
dotnet run --project SwiftCollab.App -c Release --no-build -- --compare-task-execution
```

The initial Debug and Release test runs both passed 68 tests. After the review added coverage for previously untested edge cases, the suite was run again and passed 74 tests in both Debug and Release.

## Build results

| Command | Result |
| --- | --- |
| `dotnet build SwiftCollab.sln -c Release` | Succeeded with 0 warnings and 0 errors |
| `dotnet test SwiftCollab.sln` | Passed: 74 tests, 0 failed |
| `dotnet test SwiftCollab.sln -c Release` | Passed: 74 tests, 0 failed |

## Correctness review

The review checked the implemented algorithms directly, then confirmed the same behavior through the NUnit suite and a targeted edge-case run.

### AVL tree

Verified operations:

- insert, iterative search, in-order traversal, height, and cached balance factors
- left-left, right-right, left-right, and right-left rotations
- AVL invariants after mixed, sorted, reverse-sorted, and larger datasets
- ignored duplicate values
- negative and zero values

Results:

- Empty tree height is 0. A leaf height is 1.
- Mixed insert of `8, 3, 10, 1, 6, 14, 4, 7, 13` produced in-order `1, 3, 4, 6, 7, 8, 10, 13, 14`.
- Search found present values and rejected missing values.
- Sorted and reverse-sorted 2,000-value comparison trees both had AVL height 11. The unbalanced baseline height was 2,000.
- Shuffled comparison height was 13 for the AVL tree and 23 for the baseline.
- Negative and zero values remained ordered and balanced. Duplicates did not change `Count` or tree shape.
- `SatisfiesAvlInvariants()` held after the reviewed insertions.

The comparison runner also rebuilds the AVL tree during the Release benchmark and throws if invariants fail. That check passed.

### Binary min-heap priority queue

Verified operations:

- lower numerical priority leaves first
- equal priorities keep arrival order through sequence numbers
- peek, dequeue, try-peek, try-dequeue, and empty-queue handling
- batch `EnqueueRange`, including an empty batch
- concurrent producers, concurrent consumers, mixed producers and consumers, and concurrent batch enqueue

Results:

- `/api/health` priority 1 left before priority 3 and priority 5 requests.
- Equal priority 2 requests left in insertion order.
- Empty `Dequeue` and `Peek` threw `InvalidOperationException`. `TryDequeue` and `TryPeek` returned false.
- Batch enqueue after an existing request preserved earlier equal-priority order.
- Concurrent producers of 1,000 requests lost none and kept heap invariants.
- Four concurrent consumers dequeued 1,000 deterministic requests exactly once.
- Mixed producers and consumers dequeued every produced request exactly once.
- Concurrent batch enqueue of 400 requests kept heap order and lost none.
- The 5,000-request workload dequeued in priority order, then arrival order.

### Sorting

Verified operations:

- bubble sort, sequential merge sort, and parallel merge sort
- empty arrays, single-element arrays, already-sorted input, reverse-sorted input
- duplicate values and negative values
- forced parallel execution with a threshold of 4
- buffer reuse across successive sorts
- null-array rejection

Results:

- All implementations produced identical ascending results on the reviewed datasets.
- Empty and single-element arrays were unchanged.
- `{ 4, -1, 4, 0, -8, 3, -1, 2 }` sorted to `{ -8, -1, -1, 0, 2, 3, 4, 4 }`.
- A 4,096-value duplicates-and-negatives dataset matched `Array.Sort` for both merge-sort implementations.
- The Release sorting comparison verified every timed result against a known sorted copy and threw on mismatch. That check passed.

### Resilient task execution

Verified operations:

- rejection of null, empty, and whitespace names
- `Add` throwing `ArgumentException` for invalid input
- permanent failures without retry
- transient retry until success
- retry-limit exhaustion
- unexpected exceptions that do not stop later tasks
- empty-queue execution
- `MaxRetries = 0`
- negative retry-limit rejection
- `DefaultTaskRunner` mixed workload

Results:

- Invalid names never entered the queue. `RejectedCount` increased.
- `Fail-publish` failed once and was not retried.
- `Transient-sync` with `DefaultTaskRunner` succeeded on the third attempt and contributed 2 retries.
- With `MaxRetries = 0`, `Transient-sync` failed and `PublishDigest` still ran.
- `Crash-notify` failed without aborting later tasks.
- Mixed comparison outcomes remained: original completed 2 and crashed; corrected completed 3, recorded 4 failures including the rejected null, used 4 retries, and did not crash.
- Negative `MaxRetries` threw `ArgumentOutOfRangeException`.

## Theoretical complexity review

The documented bounds match the implementations:

| Structure or algorithm | Claim reviewed | Assessment |
| --- | --- | --- |
| Unbalanced BST | Mixed insert/search O(log n) average; sorted insert/search O(n); height up to n | Accurate for this recursive non-balancing tree |
| AVL tree | Insert and search O(log n) worst case; height O(log n); rotation O(1); cached balance O(1) | Accurate. Measured sorted height 11 for n = 2000 is consistent with the logarithmic bound |
| List priority queue | Enqueue O(n log n); dequeue O(n); full schedule about O(n² log n) | Accurate. `List.Sort` runs after every insert, and `RemoveAt(0)` shifts the remaining items |
| Binary min-heap | Enqueue/dequeue O(log n) heap work; peek O(1); batch heapify O(n) on an empty queue, O(n + k) if the queue already holds n items | Accurate. The lock adds constant synchronization cost |
| Bubble sort | O(n²) best, average, and worst; O(1) extra memory | Accurate because the implementation has no early exit |
| Sequential merge sort | O(n log n) best, average, and worst; O(n) reusable buffer | Accurate |
| Parallel merge sort | O(n log n) work; concurrent halves above the threshold | Accurate. The merge step remains sequential |
| Task executors | Sequential O(n · k) successful processing; retries bounded by `MaxRetries` | Accurate as an implementation-level bound |

One wording correction was made: with 10 measured runs, the reported median is the average of the two central ordered values, not a single middle sample.

## Performance re-measurement

The Release comparison commands were re-executed after the Release build. The tables in [`docs/Performance-Report.md`](Performance-Report.md) and the files under `benchmarks/` were updated from that run.

Verified medians from the re-measurement:

| Comparison | Result that still holds |
| --- | --- |
| Binary tree | AVL insertion was slower on shuffled input: 0.559 ms versus 0.202 ms. Sorted AVL insertion was 0.079 ms versus 4.665 ms. Heights remained 13/23 shuffled and 11/2000 sorted. |
| Priority queue | Heap enqueue and total processing were much faster. 1,500-request heap dequeue was slower: 0.538 ms versus 0.114 ms. 6,000-request heap dequeue was faster: 0.782 ms versus 1.511 ms. |
| Sorting | Sequential merge sort beat bubble sort at every measured size. Parallel merge sort was slightly slower at 500 values: 0.048 ms versus 0.046 ms. |
| Task execution | Corrected all-success execution was slower: 3.504 ms versus 0.243 ms. The mixed corrected run finished without crashing. |

Baseline medians from the same session:

| Baseline | Median (ms) |
| --- | --- |
| Unbalanced BST insert and search, shuffled 2,000 values | 0.367 |
| Unbalanced BST insert and search, sorted 2,000 values | 7.032 |
| List-based priority queue, 1,500 requests | 15.275 |
| Bubble sort, 2,500 reverse-sorted values | 3.305 |
| Bubble sort, 2,500 shuffled values | 2.288 |
| Sequential TaskExecutor, 20,000 successful tasks | 0.234 |

Wall-clock measurements vary between runs. The sorted baseline tree run included one 20.211 ms sample; the median remained 7.032 ms. The 1,000-value sequential merge-sort comparison included one 0.831 ms sample; the median remained 0.091 ms.

## Issues found and actions taken

No algorithm defect required a code change. The AVL, heap, sorting, and task-execution implementations produced the expected results on the reviewed cases.

The genuine issues found in this review were documentation and coverage gaps:

1. The consolidated performance report still described some earlier measurements that no longer matched a fresh Release run, including a 5,000-value sequential merge-sort median of 0.439 ms. The report and the per-activity measurement files were updated from the new Release run.
2. The median definition in the performance report was corrected to match `BenchmarkResult`.
3. Regression tests were added for AVL negative and zero values, empty and concurrent batch enqueue, `MaxRetries = 0`, the `DefaultTaskRunner` mixed path, and rejection of a negative retry limit.

The algorithms themselves were left unchanged.

## Known limitations

- AVL and baseline trees store unique integers only. Duplicate inserts are ignored. There is no delete operation.
- AVL insertion is recursive. A pathological future change that broke balancing could deepen the call stack; the current invariants keep height logarithmic.
- The list-based baseline queue is unsynchronized and does not preserve equal-priority order.
- Heap operations take one lock. That makes the queue thread-safe and can make a small drain slower than the unsynchronized baseline.
- `EnqueueRange` heapifies the whole queue, so a batch added to a non-empty queue costs O(n + k), not O(k) alone.
- Parallel merge sort uses the default threshold of 2,048. Arrays below that size stay sequential unless a caller lowers the threshold.
- Merge sort uses O(n) extra memory. Bubble sort uses O(1) extra memory and remains quadratic.
- The original task executor still aborts on null or `"Fail"` names. That behavior is retained as the baseline.
- `ResilientTaskExecutor.RejectedCount` accumulates for the lifetime of the executor instance. A later `ExecuteAll` reports the cumulative rejected count.
- The default task runner treats names containing `"Fail"`, `"Transient"`, or `"Crash"` as special cases. It is a deterministic demonstration runner, not a production job system.
- Benchmark search uses missing keys `-n`. That is safe for the positive comparison datasets and would be unsuitable for datasets that already contain those negative values.
- Timings are machine-specific wall-clock measurements. They confirm the implementation on this environment; they are not universal constants.
- The interactive menu option that runs full comparisons uses the same runners, so it can take tens of seconds in Release and longer in Debug.

## Final test suite

After the added regression tests:

```powershell
dotnet test SwiftCollab.sln
dotnet test SwiftCollab.sln -c Release
```

Both runs passed 74 tests, with 0 failed and 0 skipped. The Release build succeeded with 0 warnings and 0 errors.
