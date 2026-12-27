# Sorting optimization measurements

These figures are **actual measured results**. They compare the original bubble sort with sequential merge sort and parallel merge sort. They are not proposed targets.

Design notes are in [`docs/04-Sorting-Optimization.md`](../docs/04-Sorting-Optimization.md).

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
| Command | `dotnet run --project SwiftCollab.App -c Release -- --compare-sorting` |
| Timing method | `Stopwatch` around the sort call only |
| Warm-up runs discarded | 8 |
| Measured runs | 10 |
| Seed | `20261227` |
| Parallel threshold | 2,048 |
| Parallel degree | Processor count |
| Dataset handling | Each algorithm received a fresh copy of the same unsorted array |

Data generation, array cloning, and the post-sort correctness check were excluded from the measured sorting time.

## Complexity

| Algorithm | Time complexity | Auxiliary memory |
| --- | --- | --- |
| Bubble sort | O(n²) in the best, average, and worst cases | O(1) |
| Sequential merge sort | O(n log n) in the best, average, and worst cases | O(n) reusable buffer |
| Parallel merge sort | O(n log n) work; concurrent halves when the range is large enough | O(n) shared buffer |

## Increasing shuffled datasets

| Size | Bubble sort median (ms) | Sequential merge sort median (ms) | Parallel merge sort median (ms) |
| --- | --- | --- | --- |
| 500 | 0.135 | 0.046 | 0.046 |
| 1,000 | 0.412 | 0.090 | 0.086 |
| 2,500 | 2.261 | 0.217 | 0.140 |
| 5,000 | 8.685 | 0.241 | 0.111 |
| 10,000 | 36.480 | 0.507 | 0.199 |

Bubble-sort time grew much faster than merge-sort time as the dataset size increased. At 500 and 1,000 values, both sizes are below the parallel threshold of 2,048, so parallel merge sort stayed sequential and matched the sequential implementation. From 2,500 values upward, parallel merge sort was faster than sequential merge sort on this machine.

### 500 shuffled integers

| Algorithm | Min | Max | Average | Median |
| --- | --- | --- | --- | --- |
| Bubble sort | 0.126 | 0.156 | 0.137 | 0.135 |
| Sequential merge sort | 0.044 | 0.053 | 0.046 | 0.046 |
| Parallel merge sort | 0.043 | 0.049 | 0.046 | 0.046 |

Bubble sort runs (ms): 0.141, 0.140, 0.135, 0.135, 0.131, 0.127, 0.126, 0.128, 0.156, 0.146

Sequential merge sort runs (ms): 0.053, 0.047, 0.047, 0.046, 0.045, 0.044, 0.046, 0.045, 0.047, 0.044

Parallel merge sort runs (ms): 0.049, 0.046, 0.046, 0.046, 0.046, 0.045, 0.048, 0.046, 0.044, 0.043

### 1,000 shuffled integers

| Algorithm | Min | Max | Average | Median |
| --- | --- | --- | --- | --- |
| Bubble sort | 0.399 | 0.426 | 0.413 | 0.412 |
| Sequential merge sort | 0.083 | 0.718 | 0.152 | 0.090 |
| Parallel merge sort | 0.084 | 0.090 | 0.087 | 0.086 |

Bubble sort runs (ms): 0.411, 0.413, 0.413, 0.408, 0.415, 0.408, 0.423, 0.399, 0.426, 0.410

Sequential merge sort runs (ms): 0.094, 0.718, 0.095, 0.090, 0.092, 0.091, 0.086, 0.083, 0.084, 0.084

Parallel merge sort runs (ms): 0.088, 0.087, 0.086, 0.085, 0.086, 0.085, 0.086, 0.090, 0.090, 0.084

### 2,500 shuffled integers

| Algorithm | Min | Max | Average | Median |
| --- | --- | --- | --- | --- |
| Bubble sort | 2.192 | 2.389 | 2.268 | 2.261 |
| Sequential merge sort | 0.210 | 0.246 | 0.220 | 0.217 |
| Parallel merge sort | 0.129 | 0.209 | 0.150 | 0.140 |

Bubble sort runs (ms): 2.267, 2.238, 2.200, 2.389, 2.289, 2.192, 2.252, 2.256, 2.318, 2.280

Sequential merge sort runs (ms): 0.229, 0.220, 0.210, 0.217, 0.214, 0.215, 0.210, 0.246, 0.216, 0.219

Parallel merge sort runs (ms): 0.209, 0.182, 0.162, 0.149, 0.145, 0.136, 0.133, 0.129, 0.129, 0.129

### 5,000 shuffled integers

| Algorithm | Min | Max | Average | Median |
| --- | --- | --- | --- | --- |
| Bubble sort | 8.515 | 9.080 | 8.723 | 8.685 |
| Sequential merge sort | 0.233 | 0.303 | 0.253 | 0.241 |
| Parallel merge sort | 0.096 | 0.211 | 0.125 | 0.111 |

Bubble sort runs (ms): 8.585, 8.515, 8.809, 8.537, 8.668, 9.080, 8.916, 8.685, 8.686, 8.754

Sequential merge sort runs (ms): 0.241, 0.303, 0.254, 0.247, 0.241, 0.290, 0.240, 0.242, 0.240, 0.233

Parallel merge sort runs (ms): 0.096, 0.116, 0.098, 0.117, 0.101, 0.211, 0.183, 0.104, 0.115, 0.108

### 10,000 shuffled integers

| Algorithm | Min | Max | Average | Median |
| --- | --- | --- | --- | --- |
| Bubble sort | 35.498 | 37.225 | 36.471 | 36.480 |
| Sequential merge sort | 0.502 | 0.538 | 0.512 | 0.508 |
| Parallel merge sort | 0.193 | 0.212 | 0.202 | 0.199 |

Bubble sort runs (ms): 36.529, 36.634, 36.829, 36.183, 35.954, 37.137, 36.285, 36.431, 37.225, 35.498

Sequential merge sort runs (ms): 0.538, 0.527, 0.513, 0.503, 0.506, 0.504, 0.511, 0.502, 0.504, 0.509

Parallel merge sort runs (ms): 0.211, 0.205, 0.198, 0.198, 0.197, 0.208, 0.200, 0.212, 0.193, 0.195

## Additional 5,000-value datasets

| Dataset | Bubble sort median (ms) | Sequential merge sort median (ms) | Parallel merge sort median (ms) |
| --- | --- | --- | --- |
| Reverse-sorted integers | 12.951 | 0.057 | 0.040 |
| Already sorted integers | 5.571 | 0.059 | 0.035 |
| Duplicates and negatives, seed `20261227` | 8.657 | 0.238 | 0.100 |

Bubble sort remained quadratic on already sorted input. Merge sort was especially fast on sorted and reverse-sorted input because those merges take a simple leftover-copy path after one side is exhausted. The duplicates-and-negatives dataset behaved like the shuffled dataset.

### 5,000 reverse-sorted integers

| Algorithm | Min | Max | Average | Median |
| --- | --- | --- | --- | --- |
| Bubble sort | 12.821 | 13.070 | 12.934 | 12.951 |
| Sequential merge sort | 0.057 | 0.058 | 0.057 | 0.057 |
| Parallel merge sort | 0.035 | 0.047 | 0.040 | 0.040 |

Bubble sort runs (ms): 12.847, 12.873, 12.881, 12.971, 12.930, 13.070, 12.992, 12.821, 12.973, 12.986

Sequential merge sort runs (ms): 0.057, 0.057, 0.057, 0.058, 0.058, 0.058, 0.057, 0.057, 0.058, 0.057

Parallel merge sort runs (ms): 0.037, 0.042, 0.038, 0.041, 0.036, 0.043, 0.045, 0.036, 0.035, 0.047

### 5,000 already sorted integers

| Algorithm | Min | Max | Average | Median |
| --- | --- | --- | --- | --- |
| Bubble sort | 5.376 | 6.041 | 5.666 | 5.571 |
| Sequential merge sort | 0.057 | 0.065 | 0.060 | 0.059 |
| Parallel merge sort | 0.023 | 0.050 | 0.035 | 0.035 |

Bubble sort runs (ms): 5.454, 5.470, 6.011, 5.453, 5.509, 6.041, 5.678, 6.031, 5.376, 5.634

Sequential merge sort runs (ms): 0.059, 0.059, 0.059, 0.060, 0.065, 0.058, 0.060, 0.060, 0.057, 0.059

Parallel merge sort runs (ms): 0.050, 0.040, 0.030, 0.035, 0.029, 0.036, 0.040, 0.029, 0.035, 0.023

### 5,000 integers with duplicates and negatives

| Algorithm | Min | Max | Average | Median |
| --- | --- | --- | --- | --- |
| Bubble sort | 8.504 | 8.932 | 8.686 | 8.657 |
| Sequential merge sort | 0.231 | 0.312 | 0.244 | 0.238 |
| Parallel merge sort | 0.094 | 0.160 | 0.107 | 0.100 |

Bubble sort runs (ms): 8.706, 8.883, 8.608, 8.504, 8.756, 8.646, 8.618, 8.932, 8.667, 8.539

Sequential merge sort runs (ms): 0.312, 0.238, 0.241, 0.239, 0.234, 0.234, 0.236, 0.231, 0.239, 0.237

Parallel merge sort runs (ms): 0.114, 0.100, 0.097, 0.094, 0.098, 0.160, 0.100, 0.106, 0.099, 0.104

## Summary

Merge sort replaced quadratic bubble sort with O(n log n) sorting and a reusable O(n) buffer. Sequential merge sort was already much faster than bubble sort at every measured size. Parallel merge sort helped once the dataset exceeded the 2,048 threshold, and it offered no useful gain on the smaller arrays that stayed sequential.
