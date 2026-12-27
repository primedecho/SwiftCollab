# Baseline performance measurements

These figures are **actual measured results** for the original SwiftCollab baselines. They are not proposed targets. No optimized binary tree, heap-based priority queue, faster sort, or resilient task executor was used.

Algorithm descriptions, expected complexity, and known limitations are in [`docs/01-Baseline.md`](../docs/01-Baseline.md).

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
| Command | `dotnet run --project SwiftCollab.App -c Release -- --measure-baseline` |
| Timing method | `Stopwatch` around each complete baseline operation |
| Warm-up runs discarded | 8 |
| Measured runs | 10 |
| Seed | `20261227` |
| Cache state | Warm process after discarded warm-up runs |
| Algorithm optimization | None |

Each measured run rebuilt or copied the deterministic dataset as needed, executed the original baseline, and checked the result. Times below are wall-clock milliseconds in execution order.

## Datasets

| Baseline | Dataset |
| --- | --- |
| Unbalanced BST, mixed input | 2,000 shuffled unique integers `1..2000`, seed `20261227`. Insert every value, search every value, then run in-order traversal. |
| Unbalanced BST, sorted input | 2,000 already-sorted integers `1..2000`. This produces a degenerate tree of height 2,000. |
| List-based priority queue | 1,500 `ApiRequest` values with endpoints `/api/resource/n` and priorities `1..10`, seed `20261227`. Enqueue every request, then dequeue the full queue. |
| Bubble sort, reverse input | 2,500 reverse-sorted integers. Each run sorts a fresh copy. |
| Bubble sort, shuffled input | 2,500 shuffled integers, seed `20261227`. Each run sorts a fresh copy. |
| Sequential TaskExecutor | 20,000 successful task names `Process-00001` … `Process-20000`. |

## Measured execution times

### Unbalanced BST, shuffled input

| Run | Time (ms) |
| --- | --- |
| 1 | 0.389 |
| 2 | 0.393 |
| 3 | 0.496 |
| 4 | 0.542 |
| 5 | 0.402 |
| 6 | 0.398 |
| 7 | 0.369 |
| 8 | 0.356 |
| 9 | 0.356 |
| 10 | 0.363 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.356 |
| Maximum | 0.542 |
| Average | 0.406 |
| Median | 0.391 |

### Unbalanced BST, already-sorted input

| Run | Time (ms) |
| --- | --- |
| 1 | 6.817 |
| 2 | 6.698 |
| 3 | 6.684 |
| 4 | 6.856 |
| 5 | 7.099 |
| 6 | 6.924 |
| 7 | 8.050 |
| 8 | 6.905 |
| 9 | 7.427 |
| 10 | 6.926 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 6.684 |
| Maximum | 8.050 |
| Average | 7.039 |
| Median | 6.915 |

The sorted-input tree is about 18 times slower than the shuffled-input tree on this machine, which matches the expected drop from roughly logarithmic height to linear height.

### List-based priority queue

| Run | Time (ms) |
| --- | --- |
| 1 | 15.227 |
| 2 | 16.477 |
| 3 | 15.625 |
| 4 | 15.296 |
| 5 | 15.465 |
| 6 | 15.457 |
| 7 | 15.358 |
| 8 | 15.908 |
| 9 | 16.049 |
| 10 | 15.444 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 15.227 |
| Maximum | 16.477 |
| Average | 15.631 |
| Median | 15.461 |

### Bubble sort, reverse-sorted input

| Run | Time (ms) |
| --- | --- |
| 1 | 3.376 |
| 2 | 3.200 |
| 3 | 3.357 |
| 4 | 3.181 |
| 5 | 3.421 |
| 6 | 3.186 |
| 7 | 3.448 |
| 8 | 3.196 |
| 9 | 3.251 |
| 10 | 3.370 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 3.181 |
| Maximum | 3.448 |
| Average | 3.299 |
| Median | 3.304 |

### Bubble sort, shuffled input

| Run | Time (ms) |
| --- | --- |
| 1 | 2.536 |
| 2 | 2.360 |
| 3 | 2.363 |
| 4 | 2.239 |
| 5 | 2.324 |
| 6 | 2.530 |
| 7 | 2.248 |
| 8 | 2.519 |
| 9 | 2.332 |
| 10 | 2.247 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 2.239 |
| Maximum | 2.536 |
| Average | 2.370 |
| Median | 2.346 |

### Sequential TaskExecutor

| Run | Time (ms) |
| --- | --- |
| 1 | 0.234 |
| 2 | 0.245 |
| 3 | 0.412 |
| 4 | 0.242 |
| 5 | 0.242 |
| 6 | 0.267 |
| 7 | 0.232 |
| 8 | 0.233 |
| 9 | 0.234 |
| 10 | 0.233 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.232 |
| Maximum | 0.412 |
| Average | 0.257 |
| Median | 0.238 |

## Summary

| Baseline | Median (ms) |
| --- | --- |
| Unbalanced BST insert and search, shuffled 2,000 values | 0.391 |
| Unbalanced BST insert and search, sorted 2,000 values | 6.915 |
| List-based priority queue, 1,500 requests | 15.461 |
| Bubble sort, 2,500 reverse-sorted values | 3.304 |
| Bubble sort, 2,500 shuffled values | 2.346 |
| Sequential TaskExecutor, 20,000 successful tasks | 0.238 |

Later optimized stages can repeat the same datasets, seed, warm-up count, and measured-run count, then compare medians against this table.
