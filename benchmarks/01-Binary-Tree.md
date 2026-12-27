# Binary tree optimization measurements

These figures are **actual measured results**. They compare the original unbalanced binary search tree with the self-balancing AVL tree on identical datasets. They are not proposed targets.

Design notes are in [`docs/02-Binary-Tree.md`](../docs/02-Binary-Tree.md). The earlier baseline-only timings are in [`benchmarks/01-Baseline.md`](01-Baseline.md).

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
| Command | `dotnet run --project SwiftCollab.App -c Release -- --compare-binary-tree` |
| Timing method | `Stopwatch` around insertion or search only |
| Warm-up runs discarded | 20 |
| Measured runs | 10 |
| Seed | `20261227` |
| Tree size | 2,000 unique integers |
| Duplicate policy | Ignore duplicates on both trees |

Insertion measurements rebuild a fresh tree from the dataset. Search measurements reuse one tree built before timing. Each search run looks up every inserted value and every corresponding missing value `-n`.

## Theoretical complexity

| Operation | Unbalanced BST | AVL tree |
| --- | --- | --- |
| Insert, mixed input | O(log n) average | O(log n) |
| Insert, sorted or reverse-sorted input | O(n) | O(log n) |
| Search, mixed input | O(log n) average | O(log n) |
| Search, sorted or reverse-sorted input | O(n) | O(log n) |
| Height after n insertions | Up to n | O(log n), at most about 1.44 log2(n) |

For `n = 2000`, a balanced AVL height is expected to be near 11 to 14. A degenerate unbalanced tree has height 2000.

## Tree height

| Dataset | Unbalanced BST height | AVL height |
| --- | --- | --- |
| Shuffled unique integers, seed `20261227` | 23 | 13 |
| Already-sorted integers `1..2000` | 2000 | 11 |
| Reverse-sorted integers `2000..1` | 2000 | 11 |

The shuffled baseline tree happened to stay reasonably short on this seed. The sorted and reverse-sorted datasets expose the original degeneration. The AVL tree stayed near the theoretical logarithmic height on every dataset.

## Shuffled unique integers

### Baseline insertion

| Run | Time (ms) |
| --- | --- |
| 1 | 0.229 |
| 2 | 0.228 |
| 3 | 0.197 |
| 4 | 0.192 |
| 5 | 0.201 |
| 6 | 0.195 |
| 7 | 0.190 |
| 8 | 0.189 |
| 9 | 0.200 |
| 10 | 0.236 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.189 |
| Maximum | 0.236 |
| Average | 0.206 |
| Median | 0.199 |

### AVL insertion

| Run | Time (ms) |
| --- | --- |
| 1 | 0.623 |
| 2 | 0.573 |
| 3 | 0.571 |
| 4 | 0.570 |
| 5 | 0.568 |
| 6 | 0.565 |
| 7 | 0.581 |
| 8 | 0.563 |
| 9 | 0.594 |
| 10 | 0.571 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.563 |
| Maximum | 0.623 |
| Average | 0.578 |
| Median | 0.571 |

On this already mixed dataset, AVL insertion was slower than the unbalanced tree. The extra work is height maintenance and occasional rotations. Search still favored the AVL tree because its height was 13 rather than 23, and because lookup is iterative.

### Baseline search

| Run | Time (ms) |
| --- | --- |
| 1 | 0.254 |
| 2 | 0.234 |
| 3 | 0.231 |
| 4 | 0.235 |
| 5 | 0.231 |
| 6 | 0.228 |
| 7 | 0.231 |
| 8 | 0.231 |
| 9 | 0.227 |
| 10 | 0.228 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.227 |
| Maximum | 0.254 |
| Average | 0.233 |
| Median | 0.231 |

### AVL search

| Run | Time (ms) |
| --- | --- |
| 1 | 0.142 |
| 2 | 0.139 |
| 3 | 0.135 |
| 4 | 0.138 |
| 5 | 0.136 |
| 6 | 0.136 |
| 7 | 0.137 |
| 8 | 0.135 |
| 9 | 0.132 |
| 10 | 0.134 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.132 |
| Maximum | 0.142 |
| Average | 0.136 |
| Median | 0.136 |

## Already-sorted integers

### Baseline insertion

| Run | Time (ms) |
| --- | --- |
| 1 | 4.803 |
| 2 | 4.672 |
| 3 | 6.824 |
| 4 | 6.035 |
| 5 | 6.357 |
| 6 | 4.511 |
| 7 | 4.564 |
| 8 | 4.563 |
| 9 | 4.534 |
| 10 | 4.550 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 4.511 |
| Maximum | 6.824 |
| Average | 5.141 |
| Median | 4.618 |

### AVL insertion

| Run | Time (ms) |
| --- | --- |
| 1 | 0.078 |
| 2 | 0.079 |
| 3 | 0.080 |
| 4 | 0.077 |
| 5 | 0.074 |
| 6 | 0.077 |
| 7 | 0.078 |
| 8 | 0.074 |
| 9 | 0.076 |
| 10 | 0.077 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.074 |
| Maximum | 0.080 |
| Average | 0.077 |
| Median | 0.077 |

### Baseline search

| Run | Time (ms) |
| --- | --- |
| 1 | 2.017 |
| 2 | 2.032 |
| 3 | 2.076 |
| 4 | 2.005 |
| 5 | 2.048 |
| 6 | 2.006 |
| 7 | 2.063 |
| 8 | 2.037 |
| 9 | 2.007 |
| 10 | 2.005 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 2.005 |
| Maximum | 2.076 |
| Average | 2.030 |
| Median | 2.024 |

### AVL search

| Run | Time (ms) |
| --- | --- |
| 1 | 0.064 |
| 2 | 0.061 |
| 3 | 0.062 |
| 4 | 0.061 |
| 5 | 0.061 |
| 6 | 0.059 |
| 7 | 0.059 |
| 8 | 0.059 |
| 9 | 0.059 |
| 10 | 0.060 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.059 |
| Maximum | 0.064 |
| Average | 0.061 |
| Median | 0.060 |

Sorted insertion made the baseline tree a 2,000-node chain. AVL insertion stayed logarithmic and was about 60 times faster on the median. AVL search was about 34 times faster than baseline search.

## Reverse-sorted integers

### Baseline insertion

| Run | Time (ms) |
| --- | --- |
| 1 | 8.159 |
| 2 | 7.798 |
| 3 | 7.710 |
| 4 | 7.628 |
| 5 | 7.931 |
| 6 | 7.130 |
| 7 | 7.075 |
| 8 | 7.224 |
| 9 | 8.856 |
| 10 | 7.266 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 7.075 |
| Maximum | 8.856 |
| Average | 7.678 |
| Median | 7.669 |

### AVL insertion

| Run | Time (ms) |
| --- | --- |
| 1 | 0.085 |
| 2 | 0.089 |
| 3 | 0.103 |
| 4 | 0.083 |
| 5 | 0.087 |
| 6 | 0.084 |
| 7 | 0.085 |
| 8 | 0.082 |
| 9 | 0.114 |
| 10 | 0.080 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.080 |
| Maximum | 0.114 |
| Average | 0.089 |
| Median | 0.085 |

### Baseline search

| Run | Time (ms) |
| --- | --- |
| 1 | 6.289 |
| 2 | 6.413 |
| 3 | 6.202 |
| 4 | 6.011 |
| 5 | 6.789 |
| 6 | 6.028 |
| 7 | 6.026 |
| 8 | 6.113 |
| 9 | 6.755 |
| 10 | 6.164 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 6.011 |
| Maximum | 6.789 |
| Average | 6.379 |
| Median | 6.183 |

### AVL search

| Run | Time (ms) |
| --- | --- |
| 1 | 0.061 |
| 2 | 0.062 |
| 3 | 0.060 |
| 4 | 0.060 |
| 5 | 0.060 |
| 6 | 0.059 |
| 7 | 0.059 |
| 8 | 0.060 |
| 9 | 0.059 |
| 10 | 0.064 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.059 |
| Maximum | 0.064 |
| Average | 0.060 |
| Median | 0.060 |

Reverse-sorted input produced the same AVL height as sorted input. Baseline search was slower on the reverse-sorted chain than on the sorted chain, which is consistent with recursive lookup of a left-leaning degenerate tree.

## Median comparison

| Dataset | Metric | Unbalanced BST | AVL tree |
| --- | --- | --- | --- |
| Shuffled | Insertion median (ms) | 0.199 | 0.571 |
| Shuffled | Search median (ms) | 0.231 | 0.136 |
| Shuffled | Height | 23 | 13 |
| Sorted | Insertion median (ms) | 4.618 | 0.077 |
| Sorted | Search median (ms) | 2.024 | 0.060 |
| Sorted | Height | 2000 | 11 |
| Reverse-sorted | Insertion median (ms) | 7.669 | 0.085 |
| Reverse-sorted | Search median (ms) | 6.183 | 0.060 |
| Reverse-sorted | Height | 2000 | 11 |

The AVL tree does not win every mixed-input insertion measurement, because balancing has a cost when the baseline tree is already short. It does keep height logarithmic for every insertion order, and that is the optimization Activity 1 required.
