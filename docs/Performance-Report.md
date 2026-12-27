# SwiftCollab performance report

This report consolidates the four SwiftCollab activities. Every figure below is an **actual Release measurement** from this machine. Theoretical complexity is listed separately from wall-clock time. An optimization is reported as faster, slower, or unchanged according to the measured medians.

The per-activity notes remain in:

- [`docs/02-Binary-Tree.md`](02-Binary-Tree.md) and [`benchmarks/01-Binary-Tree.md`](../benchmarks/01-Binary-Tree.md)
- [`docs/03-Task-Scheduling.md`](03-Task-Scheduling.md) and [`benchmarks/02-Priority-Queue.md`](../benchmarks/02-Priority-Queue.md)
- [`docs/04-Sorting-Optimization.md`](04-Sorting-Optimization.md) and [`benchmarks/03-Sorting.md`](../benchmarks/03-Sorting.md)
- [`docs/05-Task-Execution-Debugging.md`](05-Task-Execution-Debugging.md) and [`benchmarks/04-Task-Execution.md`](../benchmarks/04-Task-Execution.md)

## Testing environment

| Item | Value |
| --- | --- |
| Date | 27 December 2026 |
| Operating system | Windows 10.0.26300 |
| Processor | 13th Gen Intel Core i7-13700F, 16 cores, 24 logical processors |
| Memory | 32 GB |
| .NET SDK | 10.0.405 |
| Target framework | net10.0 |
| Configuration | Release |
| Timing method | `System.Diagnostics.Stopwatch` |
| Seed | `20261227` |

## Methodology

The figures in this report were re-measured during final testing on 27 December 2026. All comparison commands were run in Release configuration after a Release build:

```powershell
dotnet build SwiftCollab.sln -c Release
dotnet run --project SwiftCollab.App -c Release --no-build -- --compare-binary-tree
dotnet run --project SwiftCollab.App -c Release --no-build -- --compare-priority-queue
dotnet run --project SwiftCollab.App -c Release --no-build -- --compare-sorting
dotnet run --project SwiftCollab.App -c Release --no-build -- --compare-task-execution
```

Common rules:

- Datasets are deterministic. The same seed and size always produce the same integers, API requests, or task names.
- Warm-up runs are discarded before measurement.
- Each reported median is the average of the two central ordered values from 10 measured runs.
- Binary-tree, priority-queue, and sorting comparisons give each implementation a fresh structure or a fresh copy of the same unsorted data.
- Sorting time excludes dataset generation, array cloning, and the post-sort correctness check.
- Task-execution time includes adding the task list and running `ExecuteAll`.
- The corrected task executor used `NullLogger` so console output was not part of the measured time.

Warm-up counts:

| Comparison | Warm-up runs discarded | Measured runs |
| --- | --- | --- |
| Binary tree | 20 | 10 |
| Priority queue | 20 | 10 |
| Sorting | 8 | 10 |
| Task execution | 8 | 10 |

Theoretical complexity describes how work grows with input size. Measured milliseconds describe this implementation on this machine. A better asymptotic bound does not guarantee a win on every metric or every dataset size.

## 1. Binary tree

The original structure is `UnbalancedBinarySearchTree`. The optimized structure is `AvlTree`. Both ignore duplicate values. The comparison used 2,000 unique integers in shuffled, sorted, and reverse-sorted order.

### Theoretical complexity

| Operation | Unbalanced BST | AVL tree |
| --- | --- | --- |
| Insert, mixed input | O(log n) average | O(log n) worst case |
| Insert, sorted input | O(n) | O(log n) |
| Search, mixed input | O(log n) average | O(log n) worst case |
| Search, sorted input | O(n) | O(log n) |
| Height | Up to n | O(log n) |
| Extra space | O(n) nodes | O(n) nodes, plus a cached height on each node |

AVL search is iterative. Baseline search is recursive.

### Measured results

| Dataset | Metric | Unbalanced BST | AVL tree |
| --- | --- | --- | --- |
| Shuffled | Insertion median (ms) | 0.202 | 0.559 |
| Shuffled | Search median (ms) | 0.233 | 0.136 |
| Shuffled | Height | 23 | 13 |
| Sorted | Insertion median (ms) | 4.665 | 0.079 |
| Sorted | Search median (ms) | 2.045 | 0.063 |
| Sorted | Height | 2000 | 11 |
| Reverse-sorted | Insertion median (ms) | 7.532 | 0.078 |
| Reverse-sorted | Search median (ms) | 6.040 | 0.062 |
| Reverse-sorted | Height | 2000 | 11 |

The AVL tree did **not** win shuffled insertion. On that dataset the baseline tree already had height 23, and the AVL rotations plus height updates cost more than the original recursive inserts. AVL search was still faster on the shuffled tree because the height was lower and lookup is iterative.

The optimization is decisive when input order would otherwise degenerate the baseline tree. Sorted and reverse-sorted AVL height stayed 11, while the baseline height became 2000.

### Trade-off

AVL nodes store an extra height field, and insertion does more work per node. That extra memory and CPU are the price of keeping height logarithmic for every insertion order.

### Annotated excerpt

The baseline search recurses and never rebalances:

```csharp
return value < node.Value
    ? SearchRecursive(node.Left, value)
    : SearchRecursive(node.Right, value);
```

The AVL tree searches iteratively and rebalances after insertion:

```csharp
while (current is not null)
{
    if (value == current.Value)
    {
        return true;
    }

    current = value < current.Value ? current.Left : current.Right;
}
```

```csharp
if (balance > 1 && insertedValue < node.Left!.Value)
{
    return RotateRight(node);
}
```

The rotation restores a balance factor of -1, 0, or 1, which is what keeps later searches logarithmic.

## 2. Priority queue

The original structure is `ListBasedPriorityQueue`, which sorts the entire list after every insertion. The optimized structure is `HeapPriorityQueue`, an explicit binary min-heap. Lower numerical priority values leave first. The heap also stores a sequence number so equal priorities keep arrival order.

### Theoretical complexity

| Operation | List.Sort queue | Binary min-heap |
| --- | --- | --- |
| Enqueue one request | O(n log n) | O(log n) |
| Dequeue | O(n) | O(log n) |
| Peek | O(1) | O(1) |
| Batch enqueue of n requests | Not provided; n single inserts cost about O(n² log n) | O(n) heap construction |
| Extra space | O(n) | O(n) |
| Thread safety | None | One lock around every public operation |

### Measured results

| Dataset | Metric | List.Sort queue | Binary min-heap |
| --- | --- | --- | --- |
| 1,500 requests | Enqueue median (ms) | 14.388 | 0.132 |
| 1,500 requests | Dequeue median (ms) | 0.114 | 0.538 |
| 1,500 requests | Total median (ms) | 14.899 | 0.813 |
| 1,500 requests | Heap batch enqueue median (ms) | n/a | 0.085 |
| 6,000 requests | Enqueue median (ms) | 271.199 | 0.163 |
| 6,000 requests | Dequeue median (ms) | 1.511 | 0.782 |
| 6,000 requests | Total median (ms) | 271.440 | 0.923 |
| 6,000 requests | Heap batch enqueue median (ms) | n/a | 0.145 |

Enqueue and total processing strongly favored the heap on both sizes. Dequeue did **not** improve at 1,500 requests: the unsynchronized baseline drain was faster than the locked heap drain. At 6,000 requests, heap dequeue overtook the baseline because `List.RemoveAt(0)` is linear per item.

Batch enqueue was faster than sequential heap enqueue on both datasets: 0.085 ms versus 0.132 ms for 1,500 requests, and 0.145 ms versus 0.163 ms for 6,000 requests. That matches the O(n) heapify path versus n separate O(log n) inserts.

### Thread-safety considerations

The original queue has no synchronization. Concurrent enqueue or dequeue can corrupt the list. The heap takes one private lock for `Enqueue`, `EnqueueRange`, `Dequeue`, `TryDequeue`, `Peek`, `TryPeek`, and `Count`. That lock prevents races, and it is part of the dequeue cost visible on the 1,500-request drain.

### Trade-off

The heap uses comparable O(n) storage, plus a sequence number per entry. Synchronization adds constant overhead to every operation. The algorithmic win is largest when many requests are enqueued, not when a small unsynchronized list is only being drained.

### Annotated excerpt

The baseline sorts the whole list after every insert and then removes the first element:

```csharp
_requests.Add(request);
_requests.Sort(static (left, right) => left.Priority.CompareTo(right.Priority));
```

```csharp
var next = _requests[0];
_requests.RemoveAt(0);
```

The heap sifts one path, heapifies a batch once, and serializes access:

```csharp
lock (_sync)
{
    EnqueueUnlocked(request);
}
```

```csharp
queue.EnqueueRange(requests);
```

```csharp
for (var index = (_heap.Count / 2) - 1; index >= 0; index--)
{
    SiftDownUnlocked(index);
}
```

## 3. Sorting

The original algorithm is bubble sort. The optimized algorithms are sequential merge sort and parallel merge sort. Merge sort reuses one temporary buffer for every merge.

### Theoretical complexity

| Algorithm | Time | Auxiliary memory |
| --- | --- | --- |
| Bubble sort | O(n²) best, average, and worst | O(1) |
| Sequential merge sort | O(n log n) best, average, and worst | O(n) reusable buffer |
| Parallel merge sort | O(n log n) work; concurrent halves above the threshold | O(n) shared buffer |

Bubble sort uses less extra memory. Merge sort spends O(n) extra memory to obtain the better time bound.

### Dataset sizes

Shuffled sizes: 500, 1,000, 2,500, 5,000, 10,000. Additional 5,000-value datasets: reverse-sorted, already sorted, and values with duplicates and negatives.

Parallel merge sort uses a threshold of 2,048 and a maximum degree of parallelism equal to the processor count.

### Measured results

| Size | Bubble sort median (ms) | Sequential merge sort median (ms) | Parallel merge sort median (ms) |
| --- | --- | --- | --- |
| 500 shuffled | 0.133 | 0.046 | 0.048 |
| 1,000 shuffled | 0.411 | 0.091 | 0.089 |
| 2,500 shuffled | 2.228 | 0.229 | 0.138 |
| 5,000 shuffled | 8.498 | 0.240 | 0.145 |
| 10,000 shuffled | 36.399 | 0.515 | 0.250 |
| 5,000 reverse-sorted | 12.989 | 0.058 | 0.051 |
| 5,000 already sorted | 5.527 | 0.058 | 0.039 |
| 5,000 duplicates and negatives | 8.605 | 0.239 | 0.131 |

Sequential merge sort beat bubble sort at every measured size. Parallel merge sort did **not** beat sequential merge sort at 500 values, where 0.048 ms was slightly slower than 0.046 ms. Both sizes below 2,048 stayed sequential, so the parallel wrapper added no useful work. At 1,000 values the medians were close: 0.089 ms for parallel merge sort and 0.091 ms for sequential merge sort. The 1,000-value sequential run also contained one 0.831 ms outlier; the median stayed 0.091 ms. On the already-sorted 5,000-value dataset, parallel merge sort was faster on this run: 0.039 ms versus 0.058 ms.

From 2,500 shuffled values upward, parallel merge sort was faster than sequential merge sort on this machine. Bubble-sort time grew much faster as n increased, which matches the quadratic bound.

### Trade-off

Merge sort needs an O(n) buffer. Parallel merge sort can reduce wall-clock time on large arrays, but task scheduling is wasted on small arrays. The merge step remains sequential, so extra cores cannot remove all of the work.

### Annotated excerpt

Bubble sort always performs nested adjacent swaps:

```csharp
for (var pass = 0; pass < length - 1; pass++)
{
    for (var index = 0; index < length - 1 - pass; index++)
    {
        if (values[index] > values[index + 1])
        {
            (values[index], values[index + 1]) = (values[index + 1], values[index]);
        }
    }
}
```

Sequential merge sort reuses one buffer:

```csharp
EnsureBuffer(values.Length);
SortRange(values, _buffer, 0, values.Length - 1);
```

Parallel merge sort creates tasks only for large ranges, and the two halves write disjoint slices:

```csharp
Parallel.Invoke(
    new ParallelOptions { MaxDegreeOfParallelism = _options.MaxDegreeOfParallelism },
    () => SortRange(values, buffer, left, middle, depth + 1, maxParallelDepth),
    () => SortRange(values, buffer, middle + 1, right, depth + 1, maxParallelDepth));
```

## 4. Task execution

The original `TaskExecutor` throws on a null task or a name containing `"Fail"` and abandons the remaining queue. The corrected `ResilientTaskExecutor` validates input, isolates each task, retries only transient failures, and continues.

### Theoretical behavior

Both executors are sequential, so successful processing is O(n · k) in the number of tasks and the task-name length. The original executor can stop after the first failure, which makes its mixed-workload time small and its completion count incomplete. The corrected executor always attempts the remaining valid tasks. Retry adds at most `MaxRetries` extra attempts for a transient failure. Extra space is O(n) for the queue and the success/failure lists.

### Measured results

Successful dataset: 20,000 task names. Mixed dataset: `LoadWorkspace`, `Transient-sync`, `Fail-publish`, `null`, `Crash-notify`, `PublishDigest`, `Transient-retry-limit`.

| Scenario | Implementation | Completed | Failed | Retries | Crashed | Median time (ms) |
| --- | --- | --- | --- | --- | --- | --- |
| Successful tasks | Original | 20,000 | 0 | 0 | No | 0.243 |
| Successful tasks | Corrected | 20,000 | 0 | 0 | No | 3.504 |
| Mixed failures | Original | 2 | 1 | 0 | Yes | 0.006 |
| Mixed failures | Corrected | 3 | 4 | 4 | No | 0.018 |

Tasks processed after a failure:

| Implementation | After the first failure |
| --- | --- |
| Original | None. `Fail-publish` threw, and `Crash-notify`, `PublishDigest`, and `Transient-retry-limit` stayed unprocessed. The null name was never reached. |
| Corrected | The null name was rejected at add time. After `Fail-publish`, the executor still processed `Crash-notify`, `PublishDigest`, and `Transient-retry-limit`. |

Retry results on the mixed list:

- `Transient-sync` failed once, then succeeded. That contributed 1 retry.
- `Transient-retry-limit` failed on the first attempt and all 3 retries. That contributed 3 retries.
- `Fail-publish` and `Crash-notify` were not retried.

The corrected executor was **slower** on the all-success workload: 3.504 ms versus 0.243 ms. The extra time is validation, per-task exception isolation, report construction, and structured logging. Reliability improved: the mixed run finished without crashing, later tasks still ran, and the report contained complete success, failure, and retry counts.

### Trade-off

Resilience costs CPU on the happy path. The original executor is cheaper when every task succeeds, but it cannot survive the mixed workload. The corrected executor spends more time in order to finish the queue and record what happened.

### Annotated excerpt

The original executor throws and stops:

```csharp
if (task is null)
{
    throw new InvalidOperationException("A null task cannot be executed.");
}

if (task.Contains("Fail", StringComparison.Ordinal))
{
    throw new InvalidOperationException($"Task '{task}' failed.");
}
```

The corrected executor isolates each task and continues:

```csharp
if (TryExecuteWithRetry(task, ref retryCount))
{
    succeeded.Add(task);
}
else
{
    failed.Add(task);
}
```

Only transient failures are retried, and only up to the configured limit:

```csharp
catch (TransientTaskException exception) when (attempt < maxAttempts)
{
    retryCount++;
}
catch (PermanentTaskException exception)
{
    return false;
}
```

## Cross-activity summary

| Activity | Clear measured win | Metric that did not improve |
| --- | --- | --- |
| Binary tree | Sorted and reverse-sorted insertion, search, and height | Shuffled insertion was slower for the AVL tree |
| Priority queue | Enqueue, total processing, and large-queue dequeue | 1,500-request dequeue was slower for the locked heap |
| Sorting | Merge sort versus bubble sort at every measured size | Parallel merge sort was not faster at 500 values; at 1,000 values both implementations stayed sequential and the medians were close |
| Task execution | Mixed workload completed without crashing; later tasks still ran | All-success execution was slower for the resilient executor |

The useful conclusion is not that every optimized path is faster on every measurement. The AVL tree, heap, merge sort, and resilient executor improve the cases that made the baselines unreliable or asymptotically expensive. They also introduce costs: extra node fields, O(n) merge buffers, lock overhead, thread scheduling, validation, and logging. Those costs appear in the measured results and should be kept when reading the tables.
