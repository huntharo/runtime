# Matched validation service windows

Each cell shows service CPUs and p99 in milliseconds. A rate uses a common set of blocks across all variants. We remove the entire block at that rate when a measurement fails screening. A dash means that no complete block passed. The per-pair tables keep every observed window. The CSV files use pairwise matching, so additional pairs can survive there.

## x86 file at R1 of 18,905 replies/s

[All windows](x4/TABLES.md#file) · [Paired differences](x4/paired.csv) · [Measurements](x4/windows.csv)

| Runtime | ¼× | ½× | 1× | 2× | 4× | 8× |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 1.08 / 0.38 | 2.06 / 0.44 | 3.54 / 0.79 | 6.01 / 0.78 | 9.65 / 1.06 | 11.20 / 4.08 |
| #138808 | 0.55 / 0.38 | 0.98 / 0.39 | 1.92 / 1.11 | 3.71 / 0.80 | 6.74 / 1.16 | 11.30 / 2.59 |
| #139674 on | 1.00 / 0.37 | 1.87 / 0.39 | 2.69 / 0.63 | 4.79 / 0.94 | 8.44 / 0.99 | 11.13 / 4.45 |
| R3 | 0.37 / 0.37 | 0.68 / 0.43 | 1.44 / 0.71 | 2.91 / 0.83 | 5.83 / 1.15 | 11.06 / 2.38 |
| R4 | 0.37 / 0.37 | 0.68 / 0.45 | 1.31 / 0.75 | 2.68 / 0.78 | 5.22 / 0.93 | 10.15 / 2.74 |
| Matched blocks | 2 | 2 | 2 | 2 | 2 | 2 |

### At the one-CPU reference rate

Changes compare the median to stock in the same blocks. Each listed p99 is a separate window.

| Runtime | CPUs | CPU µs/reply | CPU change | p99 ms | p99 change µs | Individual p99 µs |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 3.535 | 187.30 | +0.0% | 0.795 | +0 | 659, 930 |
| #138808 | 1.923 | 101.89 | -45.6% | 1.107 | +312 | 1126, 1088 |
| #139674 on | 2.686 | 142.29 | -24.0% | 0.626 | -168 | 654, 598 |
| R3 | 1.436 | 76.09 | -59.4% | 0.711 | -83 | 753, 670 |
| R4 | 1.313 | 69.57 | -62.9% | 0.750 | -45 | 825, 675 |

## x86 socket at R1 of 16,605 replies/s

[All windows](x4/TABLES.md#net) · [Paired differences](x4/paired.csv) · [Measurements](x4/windows.csv)

| Runtime | ¼× | ½× | 1× | 2× | 4× | 8× |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 1.05 / 0.65 | 2.00 / 0.63 | 3.38 / 0.92 | 5.55 / 1.14 | 8.91 / 1.47 | 10.41 / 3.05 |
| #138808 | 0.51 / 0.65 | 0.92 / 0.64 | 1.82 / 0.90 | 3.53 / 1.35 | 6.38 / 1.25 | 11.18 / 2.38 |
| #139674 on | 1.05 / 0.65 | 1.97 / 0.64 | 3.11 / 0.93 | 5.25 / 1.18 | 8.70 / 1.36 | 10.47 / 3.31 |
| R3 | 0.38 / 0.65 | 0.69 / 0.66 | 1.46 / 0.95 | 2.68 / 1.24 | 5.20 / 1.37 | 10.58 / 2.62 |
| R4 | 0.38 / 0.65 | 0.69 / 0.67 | 1.39 / 1.05 | 2.46 / 1.18 | 4.77 / 1.61 | 8.85 / 3.28 |
| Matched blocks | 2 | 2 | 2 | 2 | 2 | 2 |

### At the one-CPU reference rate

Changes compare the median to stock in the same blocks. Each listed p99 is a separate window.

| Runtime | CPUs | CPU µs/reply | CPU change | p99 ms | p99 change µs | Individual p99 µs |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 3.375 | 203.59 | +0.0% | 0.921 | +0 | 886, 955 |
| #138808 | 1.823 | 109.94 | -46.0% | 0.902 | -19 | 931, 873 |
| #139674 on | 3.109 | 187.54 | -7.9% | 0.927 | +6 | 982, 871 |
| R3 | 1.460 | 88.07 | -56.7% | 0.954 | +33 | 996, 912 |
| R4 | 1.386 | 83.61 | -58.9% | 1.053 | +132 | 1082, 1023 |

## Arm file at R1 of 12,759 replies/s

[All windows](a4/TABLES.md#file) · [Paired differences](a4/paired.csv) · [Measurements](a4/windows.csv)

| Runtime | ¼× | ½× | 1× | 2× | 4× | 8× |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.99 / 0.22 | 1.92 / 0.24 | 3.04 / 0.79 | 5.59 / 0.91 | 9.27 / 1.28 | 12.08 / 2.42 |
| #138808 | 0.54 / 0.23 | 1.06 / 0.24 | 2.04 / 0.77 | 3.84 / 0.84 | 6.68 / 0.96 | 11.88 / 2.30 |
| #139674 on | 0.85 / 0.23 | 1.61 / 0.24 | 2.59 / 0.56 | 4.80 / 0.88 | 8.27 / 1.00 | 12.24 / 2.75 |
| R3 | 0.38 / 0.21 | 0.71 / 0.23 | 1.39 / 0.66 | 3.03 / 0.91 | 6.01 / 1.00 | 11.62 / 2.32 |
| R4 | 0.38 / 0.21 | 0.73 / 0.23 | 1.35 / 0.62 | 2.90 / 0.96 | 5.68 / 0.98 | 11.14 / 2.56 |
| Matched blocks | 2 | 2 | 2 | 2 | 2 | 2 |

### At the one-CPU reference rate

Changes compare the median to stock in the same blocks. Each listed p99 is a separate window.

| Runtime | CPUs | CPU µs/reply | CPU change | p99 ms | p99 change µs | Individual p99 µs |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 3.035 | 238.27 | +0.0% | 0.790 | +0 | 687, 893 |
| #138808 | 2.038 | 159.96 | -32.9% | 0.766 | -24 | 904, 629 |
| #139674 on | 2.587 | 203.10 | -14.8% | 0.564 | -226 | 574, 553 |
| R3 | 1.391 | 109.20 | -54.2% | 0.662 | -128 | 682, 642 |
| R4 | 1.345 | 105.63 | -55.7% | 0.616 | -174 | 698, 533 |

## Arm socket at R1 of 11,270 replies/s

[All windows](a4/TABLES.md#net) · [Paired differences](a4/paired.csv) · [Measurements](a4/windows.csv)

| Runtime | ¼× | ½× | 1× | 2× | 4× | 8× |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 1.14 / 0.29 | 1.95 / 0.30 | 3.10 / 0.33 | 4.93 / 0.84 | 8.20 / 1.21 | 11.59 / 2.16 |
| #138808 | 0.48 / 0.30 | 0.94 / 0.32 | 1.86 / 0.35 | 3.49 / 0.95 | 6.22 / 1.16 | 10.98 / 1.86 |
| #139674 on | 1.08 / 0.30 | 1.80 / 0.32 | 3.01 / 0.35 | 4.83 / 1.15 | 8.23 / 1.48 | 11.61 / 1.80 |
| R3 | 0.36 / 0.29 | 0.71 / 0.33 | 1.42 / 0.37 | 2.74 / 0.95 | 5.27 / 1.16 | 10.09 / 1.74 |
| R4 | 0.36 / 0.28 | 0.69 / 0.32 | 1.29 / 0.36 | 2.51 / 0.99 | 4.93 / 1.21 | 9.04 / 2.45 |
| Matched blocks | 2 | 2 | 2 | 2 | 2 | 2 |

### At the one-CPU reference rate

Changes compare the median to stock in the same blocks. Each listed p99 is a separate window.

| Runtime | CPUs | CPU µs/reply | CPU change | p99 ms | p99 change µs | Individual p99 µs |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 3.101 | 275.66 | +0.0% | 0.333 | +0 | 326, 339 |
| #138808 | 1.859 | 165.18 | -40.1% | 0.350 | +18 | 348, 353 |
| #139674 on | 3.010 | 267.48 | -3.0% | 0.353 | +20 | 369, 336 |
| R3 | 1.418 | 126.03 | -54.3% | 0.374 | +41 | 375, 373 |
| R4 | 1.289 | 114.61 | -58.4% | 0.361 | +28 | 365, 356 |
