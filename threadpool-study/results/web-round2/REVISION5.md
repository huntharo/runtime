# Matched revision 5 service windows

Each cell shows service CPUs and p99 in milliseconds. A rate uses a common set of blocks across all variants. We remove the entire block at that rate when a measurement fails screening. A dash means that no complete block passed. The per-pair tables keep every observed window. The CSV files use pairwise matching, so additional pairs can survive there.

## x86 file at R1 of 18,962 replies/s

[All windows](x5/TABLES.md#file) · [Paired differences](x5/paired.csv) · [Measurements](x5/windows.csv)

| Runtime | ¼× | ½× | 1× | 2× | 4× | 8× |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 1.09 / 0.35 | 2.07 / 0.45 | 3.46 / 0.72 | 6.11 / 0.86 | 9.36 / 1.25 | 11.13 / 4.04 |
| #138808 | 0.55 / 0.38 | 0.98 / 0.42 | 1.90 / 0.62 | 3.73 / 0.80 | 6.73 / 1.20 | 11.13 / 3.15 |
| #139674 on | 1.00 / 0.35 | 1.90 / 0.42 | 2.64 / 0.70 | 4.79 / 0.82 | 8.64 / 1.37 | 11.02 / 3.56 |
| R4 | 0.37 / 0.40 | 0.69 / 0.49 | 1.28 / 0.66 | 2.73 / 0.74 | 5.52 / 1.27 | 10.19 / 2.75 |
| R5 | 0.38 / 0.39 | 0.69 / 0.47 | 1.27 / 0.65 | 2.79 / 1.09 | 5.30 / 1.10 | 10.50 / 3.03 |
| Matched blocks | 2 | 2 | 2 | 2 | 2 | 2 |

### At the one-CPU reference rate

Changes compare the median to stock in the same blocks. Each listed p99 is a separate window.

| Runtime | CPUs | CPU µs/reply | CPU change | p99 ms | p99 change µs | Individual p99 µs |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 3.458 | 182.70 | +0.0% | 0.723 | +0 | 760, 687 |
| #138808 | 1.895 | 100.11 | -45.2% | 0.616 | -107 | 575, 658 |
| #139674 on | 2.642 | 139.56 | -23.6% | 0.698 | -25 | 564, 832 |
| R4 | 1.281 | 67.67 | -63.0% | 0.657 | -67 | 660, 654 |
| R5 | 1.271 | 67.15 | -63.2% | 0.655 | -69 | 578, 732 |

## x86 socket at R1 of 16,454 replies/s

[All windows](x5/TABLES.md#net) · [Paired differences](x5/paired.csv) · [Measurements](x5/windows.csv)

| Runtime | ¼× | ½× | 1× | 2× | 4× | 8× |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 1.03 / 0.66 | 1.94 / 0.66 | 3.34 / 0.79 | 5.49 / 1.17 | 8.71 / 1.33 | 10.27 / 3.19 |
| #138808 | 0.49 / 0.59 | 0.94 / 0.60 | 1.79 / 0.90 | 3.57 / 1.13 | 6.52 / 1.40 | 11.10 / 2.56 |
| #139674 on | 1.01 / 0.65 | 1.93 / 0.66 | 3.18 / 0.94 | 5.25 / 1.08 | 8.75 / 1.39 | 10.39 / 2.99 |
| R4 | 0.40 / 0.63 | 0.73 / 0.68 | 1.42 / 0.91 | 2.49 / 1.22 | 4.74 / 2.00 | 8.71 / 3.05 |
| R5 | 0.39 / 0.65 | 0.71 / 0.71 | 1.39 / 0.95 | 2.51 / 1.12 | 4.80 / 2.01 | 8.79 / 3.58 |
| Matched blocks | 2 | 2 | 2 | 2 | 2 | 2 |

### At the one-CPU reference rate

Changes compare the median to stock in the same blocks. Each listed p99 is a separate window.

| Runtime | CPUs | CPU µs/reply | CPU change | p99 ms | p99 change µs | Individual p99 µs |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 3.343 | 203.56 | +0.0% | 0.788 | +0 | 780, 795 |
| #138808 | 1.793 | 109.18 | -46.4% | 0.901 | +114 | 882, 921 |
| #139674 on | 3.182 | 193.71 | -4.8% | 0.936 | +148 | 962, 910 |
| R4 | 1.417 | 86.26 | -57.6% | 0.913 | +125 | 978, 848 |
| R5 | 1.388 | 84.50 | -58.5% | 0.946 | +159 | 989, 903 |

## Arm file at R1 of 12,648 replies/s

[All windows](a5/TABLES.md#file) · [Paired differences](a5/paired.csv) · [Measurements](a5/windows.csv)

| Runtime | ¼× | ½× | 1× | 2× | 4× | 8× |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.99 / 0.27 | 1.93 / 0.27 | 3.04 / 0.56 | 5.58 / 0.93 | 9.21 / 1.10 | 12.24 / 2.46 |
| #138808 | 0.56 / 0.27 | 1.11 / 0.29 | 2.11 / 0.67 | 3.91 / 0.90 | 6.83 / 1.13 | 11.89 / 2.43 |
| #139674 on | 0.83 / 0.27 | 1.60 / 0.27 | 2.58 / 0.62 | 4.77 / 1.02 | 8.19 / 1.02 | 12.21 / 2.29 |
| R4 | 0.38 / 0.25 | 0.73 / 0.27 | 1.39 / 0.63 | 2.91 / 1.05 | 5.77 / 1.15 | 11.01 / 2.48 |
| R5 | 0.38 / 0.25 | 0.73 / 0.26 | 1.38 / 0.70 | 2.92 / 1.21 | 5.71 / 1.02 | 10.98 / 2.41 |
| Matched blocks | 2 | 2 | 2 | 2 | 2 | 2 |

### At the one-CPU reference rate

Changes compare the median to stock in the same blocks. Each listed p99 is a separate window.

| Runtime | CPUs | CPU µs/reply | CPU change | p99 ms | p99 change µs | Individual p99 µs |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 3.037 | 240.48 | +0.0% | 0.556 | +0 | 628, 485 |
| #138808 | 2.110 | 167.10 | -30.5% | 0.670 | +114 | 675, 666 |
| #139674 on | 2.584 | 204.64 | -14.9% | 0.617 | +61 | 631, 604 |
| R4 | 1.386 | 109.81 | -54.3% | 0.633 | +76 | 667, 598 |
| R5 | 1.379 | 109.17 | -54.6% | 0.698 | +142 | 691, 705 |

## Arm socket at R1 of 11,730 replies/s

[All windows](a5/TABLES.md#net) · [Paired differences](a5/paired.csv) · [Measurements](a5/windows.csv)

| Runtime | ¼× | ½× | 1× | 2× | 4× | 8× |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 1.20 / 0.38 | 1.82 / 0.40 | 3.09 / 0.42 | 5.09 / 0.98 | 8.36 / 1.26 | 11.49 / 2.16 |
| #138808 | 0.51 / 0.39 | 1.01 / 0.42 | 1.93 / 0.44 | 3.66 / 1.06 | 6.49 / 1.28 | 11.21 / 1.77 |
| #139674 on | 1.10 / 0.38 | 1.81 / 0.40 | 3.00 / 0.41 | 4.99 / 1.01 | 8.39 / 1.28 | 11.50 / 2.09 |
| R4 | 0.38 / 0.37 | 0.75 / 0.42 | 1.38 / 0.46 | 2.60 / 1.13 | 5.05 / 1.28 | 9.18 / 2.71 |
| R5 | 0.50 / 0.39 | 0.82 / 0.42 | 1.51 / 0.44 | 2.75 / 0.99 | 5.22 / 1.30 | 9.25 / 2.82 |
| Matched blocks | 2 | 2 | 2 | 2 | 2 | 2 |

### At the one-CPU reference rate

Changes compare the median to stock in the same blocks. Each listed p99 is a separate window.

| Runtime | CPUs | CPU µs/reply | CPU change | p99 ms | p99 change µs | Individual p99 µs |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 3.088 | 263.76 | +0.0% | 0.417 | +0 | 418, 415 |
| #138808 | 1.927 | 164.60 | -37.6% | 0.436 | +19 | 439, 432 |
| #139674 on | 2.999 | 256.10 | -2.9% | 0.410 | -6 | 410, 410 |
| R4 | 1.379 | 117.77 | -55.4% | 0.457 | +40 | 462, 452 |
| R5 | 1.506 | 128.56 | -51.3% | 0.443 | +26 | 457, 429 |
