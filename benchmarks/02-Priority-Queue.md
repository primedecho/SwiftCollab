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

Enqueue measurements insert every request into an empty queue. Dequeue measurements fill a queue before timing, then drain it. Total measurements enqueue every request and then dequeue every request. The median of 10 runs is the average of the two central ordered values.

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
| 1 | 14.486 |
| 2 | 14.409 |
| 3 | 14.366 |
| 4 | 14.328 |
| 5 | 14.336 |
| 6 | 14.741 |
| 7 | 14.482 |
| 8 | 14.249 |
| 9 | 14.451 |
| 10 | 14.309 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 14.249 |
| Maximum | 14.741 |
| Average | 14.416 |
| Median | 14.388 |

### Heap enqueue

| Run | Time (ms) |
| --- | --- |
| 1 | 0.137 |
| 2 | 0.144 |
| 3 | 0.134 |
| 4 | 0.132 |
| 5 | 0.142 |
| 6 | 0.132 |
| 7 | 0.132 |
| 8 | 0.128 |
| 9 | 0.123 |
| 10 | 0.122 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.122 |
| Maximum | 0.144 |
| Average | 0.133 |
| Median | 0.132 |

### Baseline dequeue

| Run | Time (ms) |
| --- | --- |
| 1 | 0.115 |
| 2 | 0.119 |
| 3 | 0.112 |
| 4 | 0.115 |
| 5 | 0.114 |
| 6 | 0.112 |
| 7 | 0.117 |
| 8 | 0.117 |
| 9 | 0.113 |
| 10 | 0.111 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.111 |
| Maximum | 0.119 |
| Average | 0.115 |
| Median | 0.114 |

### Heap dequeue

| Run | Time (ms) |
| --- | --- |
| 1 | 0.549 |
| 2 | 0.538 |
| 3 | 0.538 |
| 4 | 0.535 |
| 5 | 0.540 |
| 6 | 0.533 |
| 7 | 0.542 |
| 8 | 0.600 |
| 9 | 0.530 |
| 10 | 0.531 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.530 |
| Maximum | 0.600 |
| Average | 0.544 |
| Median | 0.538 |

### Baseline total

| Run | Time (ms) |
| --- | --- |
| 1 | 14.493 |
| 2 | 15.431 |
| 3 | 15.049 |
| 4 | 14.515 |
| 5 | 14.913 |
| 6 | 14.885 |
| 7 | 14.926 |
| 8 | 15.166 |
| 9 | 14.717 |
| 10 | 14.774 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 14.493 |
| Maximum | 15.431 |
| Average | 14.887 |
| Median | 14.899 |

### Heap total

| Run | Time (ms) |
| --- | --- |
| 1 | 0.813 |
| 2 | 0.806 |
| 3 | 0.963 |
| 4 | 0.901 |
| 5 | 0.818 |
| 6 | 0.805 |
| 7 | 0.814 |
| 8 | 0.952 |
| 9 | 0.807 |
| 10 | 0.807 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.805 |
| Maximum | 0.963 |
| Average | 0.849 |
| Median | 0.813 |

### Heap batch enqueue

| Run | Time (ms) |
| --- | --- |
| 1 | 0.088 |
| 2 | 0.089 |
| 3 | 0.085 |
| 4 | 0.080 |
| 5 | 0.081 |
| 6 | 0.082 |
| 7 | 0.083 |
| 8 | 0.089 |
| 9 | 0.108 |
| 10 | 0.085 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.080 |
| Maximum | 0.108 |
| Average | 0.087 |
| Median | 0.085 |

On 1,500 requests, heap enqueue and total processing are much faster than the baseline. Heap dequeue is slower than baseline dequeue on this size. `List.RemoveAt(0)` is a tight shift of a small list, while each heap dequeue pays for sift-down, the priority/sequence comparison, and the lock. The enqueue savings dominate the full scheduling workload.

## 6,000 API requests

### Baseline enqueue

| Run | Time (ms) |
| --- | --- |
| 1 | 271.510 |
| 2 | 270.626 |
| 3 | 271.123 |
| 4 | 270.621 |
| 5 | 270.163 |
| 6 | 272.621 |
| 7 | 273.741 |
| 8 | 272.903 |
| 9 | 268.137 |
| 10 | 271.275 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 268.137 |
| Maximum | 273.741 |
| Average | 271.272 |
| Median | 271.199 |

### Heap enqueue

| Run | Time (ms) |
| --- | --- |
| 1 | 0.172 |
| 2 | 0.163 |
| 3 | 0.155 |
| 4 | 0.271 |
| 5 | 0.164 |
| 6 | 0.159 |
| 7 | 0.163 |
| 8 | 0.157 |
| 9 | 0.160 |
| 10 | 0.162 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.155 |
| Maximum | 0.271 |
| Average | 0.173 |
| Median | 0.163 |

### Baseline dequeue

| Run | Time (ms) |
| --- | --- |
| 1 | 1.466 |
| 2 | 1.450 |
| 3 | 1.513 |
| 4 | 1.526 |
| 5 | 1.573 |
| 6 | 1.531 |
| 7 | 1.514 |
| 8 | 1.502 |
| 9 | 1.509 |
| 10 | 1.505 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 1.450 |
| Maximum | 1.573 |
| Average | 1.509 |
| Median | 1.511 |

### Heap dequeue

| Run | Time (ms) |
| --- | --- |
| 1 | 0.865 |
| 2 | 0.784 |
| 3 | 0.758 |
| 4 | 0.764 |
| 5 | 0.781 |
| 6 | 0.856 |
| 7 | 0.756 |
| 8 | 0.790 |
| 9 | 0.779 |
| 10 | 0.819 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.756 |
| Maximum | 0.865 |
| Average | 0.795 |
| Median | 0.782 |

### Baseline total

| Run | Time (ms) |
| --- | --- |
| 1 | 271.810 |
| 2 | 272.566 |
| 3 | 270.271 |
| 4 | 275.418 |
| 5 | 270.171 |
| 6 | 272.052 |
| 7 | 273.250 |
| 8 | 269.288 |
| 9 | 271.069 |
| 10 | 270.805 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 269.288 |
| Maximum | 275.418 |
| Average | 271.670 |
| Median | 271.440 |

### Heap total

| Run | Time (ms) |
| --- | --- |
| 1 | 0.913 |
| 2 | 0.911 |
| 3 | 0.916 |
| 4 | 0.909 |
| 5 | 0.933 |
| 6 | 0.911 |
| 7 | 0.931 |
| 8 | 1.024 |
| 9 | 0.949 |
| 10 | 0.950 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.909 |
| Maximum | 1.024 |
| Average | 0.935 |
| Median | 0.923 |

### Heap batch enqueue

| Run | Time (ms) |
| --- | --- |
| 1 | 0.147 |
| 2 | 0.151 |
| 3 | 0.147 |
| 4 | 0.144 |
| 5 | 0.140 |
| 6 | 0.141 |
| 7 | 0.141 |
| 8 | 0.141 |
| 9 | 0.145 |
| 10 | 0.147 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.140 |
| Maximum | 0.151 |
| Average | 0.144 |
| Median | 0.145 |

At 6,000 requests the baseline enqueue median rose from 14.388 ms to 271.199 ms. That is consistent with repeated full-list sorting. Heap enqueue rose only from 0.132 ms to 0.163 ms. Heap dequeue also overtook baseline dequeue at this size.

## Median comparison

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

The heap replaces repeated list sorting with logarithmic updates, keeps equal-priority arrival order, and makes concurrent scheduling safe. Those are the Activity 2 improvements, even though a small unsynchronized drain can still beat a locked heap drain.
