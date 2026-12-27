# Priority queue optimization measurements

These figures are **actual measured results**. They compare the original `List.Sort` priority queue with the thread-safe binary min-heap on identical API request datasets. They are not proposed targets.

Design notes are in [`docs/03-Task-Scheduling.md`](../docs/03-Task-Scheduling.md). The earlier baseline-only timings are in [`benchmarks/01-Baseline.md`](01-Baseline.md).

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
| Command | `dotnet run --project SwiftCollab.App -c Release -- --compare-priority-queue` |
| Timing method | `Stopwatch` around enqueue, dequeue, or total processing |
| Warm-up runs discarded | 20 |
| Measured runs | 10 |
| Seed | `20261227` |
| Request priorities | Integers `1..10` |
| Heap synchronization | Enabled. Every public heap operation takes the queue lock. |

Enqueue measurements insert every request into an empty queue. Dequeue measurements fill a queue before timing, then drain it. Total measurements enqueue every request and then dequeue every request.

The 1,500-request dataset matches the earlier baseline size. The 6,000-request dataset is the same generator with four times as many requests, so the quadratic baseline cost is easier to see.

## Theoretical complexity

| Operation | Original `List.Sort` queue | Binary min-heap |
| --- | --- | --- |
| Enqueue | O(n log n) | O(log n) |
| Dequeue | O(n) | O(log n) |
| Peek | O(1) | O(1) |
| Full enqueue and drain of n requests | About O(n² log n) | O(n log n) |

## 1,500 API requests

### Baseline enqueue

| Run | Time (ms) |
| --- | --- |
| 1 | 15.448 |
| 2 | 15.165 |
| 3 | 15.021 |
| 4 | 15.208 |
| 5 | 14.992 |
| 6 | 15.243 |
| 7 | 15.100 |
| 8 | 15.046 |
| 9 | 14.991 |
| 10 | 15.225 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 14.991 |
| Maximum | 15.448 |
| Average | 15.144 |
| Median | 15.132 |

### Heap enqueue

| Run | Time (ms) |
| --- | --- |
| 1 | 0.139 |
| 2 | 0.157 |
| 3 | 0.125 |
| 4 | 0.125 |
| 5 | 0.124 |
| 6 | 0.129 |
| 7 | 0.123 |
| 8 | 0.124 |
| 9 | 0.119 |
| 10 | 0.117 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.117 |
| Maximum | 0.157 |
| Average | 0.128 |
| Median | 0.124 |

### Baseline dequeue

| Run | Time (ms) |
| --- | --- |
| 1 | 0.114 |
| 2 | 0.117 |
| 3 | 0.114 |
| 4 | 0.113 |
| 5 | 0.117 |
| 6 | 0.141 |
| 7 | 0.118 |
| 8 | 0.117 |
| 9 | 0.119 |
| 10 | 0.111 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.111 |
| Maximum | 0.141 |
| Average | 0.118 |
| Median | 0.117 |

### Heap dequeue

| Run | Time (ms) |
| --- | --- |
| 1 | 0.511 |
| 2 | 0.588 |
| 3 | 0.515 |
| 4 | 0.519 |
| 5 | 0.515 |
| 6 | 0.512 |
| 7 | 0.514 |
| 8 | 0.511 |
| 9 | 0.526 |
| 10 | 0.506 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.506 |
| Maximum | 0.588 |
| Average | 0.522 |
| Median | 0.515 |

### Baseline total

| Run | Time (ms) |
| --- | --- |
| 1 | 15.256 |
| 2 | 15.758 |
| 3 | 15.199 |
| 4 | 15.193 |
| 5 | 15.124 |
| 6 | 15.228 |
| 7 | 15.136 |
| 8 | 15.259 |
| 9 | 15.336 |
| 10 | 15.178 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 15.124 |
| Maximum | 15.758 |
| Average | 15.267 |
| Median | 15.213 |

### Heap total

| Run | Time (ms) |
| --- | --- |
| 1 | 0.800 |
| 2 | 0.794 |
| 3 | 0.792 |
| 4 | 0.797 |
| 5 | 0.892 |
| 6 | 0.796 |
| 7 | 0.801 |
| 8 | 0.794 |
| 9 | 0.789 |
| 10 | 0.777 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.777 |
| Maximum | 0.892 |
| Average | 0.803 |
| Median | 0.795 |

On 1,500 requests, heap enqueue and total processing are much faster than the baseline. Heap dequeue is slower than baseline dequeue on this size. `List.RemoveAt(0)` is a tight shift of a small list, while each heap dequeue pays for sift-down, the priority/sequence comparison, and the lock. The enqueue savings dominate the full scheduling workload.

## 6,000 API requests

### Baseline enqueue

| Run | Time (ms) |
| --- | --- |
| 1 | 275.798 |
| 2 | 274.079 |
| 3 | 274.421 |
| 4 | 274.077 |
| 5 | 273.602 |
| 6 | 274.880 |
| 7 | 273.553 |
| 8 | 273.841 |
| 9 | 274.741 |
| 10 | 275.477 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 273.553 |
| Maximum | 275.798 |
| Average | 274.447 |
| Median | 274.250 |

### Heap enqueue

| Run | Time (ms) |
| --- | --- |
| 1 | 0.180 |
| 2 | 0.166 |
| 3 | 0.160 |
| 4 | 0.160 |
| 5 | 0.169 |
| 6 | 0.162 |
| 7 | 0.163 |
| 8 | 0.230 |
| 9 | 0.194 |
| 10 | 0.172 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.160 |
| Maximum | 0.230 |
| Average | 0.176 |
| Median | 0.168 |

### Baseline dequeue

| Run | Time (ms) |
| --- | --- |
| 1 | 1.540 |
| 2 | 1.499 |
| 3 | 1.503 |
| 4 | 1.436 |
| 5 | 1.654 |
| 6 | 1.653 |
| 7 | 1.651 |
| 8 | 1.693 |
| 9 | 1.478 |
| 10 | 1.588 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 1.436 |
| Maximum | 1.693 |
| Average | 1.570 |
| Median | 1.564 |

### Heap dequeue

| Run | Time (ms) |
| --- | --- |
| 1 | 0.732 |
| 2 | 0.752 |
| 3 | 0.739 |
| 4 | 0.737 |
| 5 | 0.731 |
| 6 | 0.731 |
| 7 | 0.756 |
| 8 | 0.734 |
| 9 | 0.730 |
| 10 | 0.732 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.730 |
| Maximum | 0.756 |
| Average | 0.737 |
| Median | 0.733 |

### Baseline total

| Run | Time (ms) |
| --- | --- |
| 1 | 282.334 |
| 2 | 280.631 |
| 3 | 280.196 |
| 4 | 280.937 |
| 5 | 283.291 |
| 6 | 284.029 |
| 7 | 281.839 |
| 8 | 280.699 |
| 9 | 282.468 |
| 10 | 283.207 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 280.196 |
| Maximum | 284.029 |
| Average | 281.963 |
| Median | 282.087 |

### Heap total

| Run | Time (ms) |
| --- | --- |
| 1 | 0.911 |
| 2 | 1.213 |
| 3 | 0.963 |
| 4 | 0.902 |
| 5 | 0.910 |
| 6 | 0.897 |
| 7 | 1.183 |
| 8 | 0.969 |
| 9 | 0.895 |
| 10 | 1.006 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.895 |
| Maximum | 1.213 |
| Average | 0.985 |
| Median | 0.937 |

At 6,000 requests the baseline enqueue median rose from 15.132 ms to 274.250 ms. That is consistent with repeated full-list sorting. Heap enqueue rose only from 0.124 ms to 0.168 ms. Heap dequeue also overtook baseline dequeue at this size.

## Median comparison

| Dataset | Metric | List.Sort queue | Binary min-heap |
| --- | --- | --- | --- |
| 1,500 requests | Enqueue median (ms) | 15.132 | 0.124 |
| 1,500 requests | Dequeue median (ms) | 0.117 | 0.515 |
| 1,500 requests | Total median (ms) | 15.213 | 0.795 |
| 6,000 requests | Enqueue median (ms) | 274.250 | 0.168 |
| 6,000 requests | Dequeue median (ms) | 1.564 | 0.733 |
| 6,000 requests | Total median (ms) | 282.087 | 0.937 |

The heap replaces repeated list sorting with logarithmic updates, keeps equal-priority arrival order, and makes concurrent scheduling safe. Those are the Activity 2 improvements, even though a small unsynchronized drain can still beat a locked heap drain.
