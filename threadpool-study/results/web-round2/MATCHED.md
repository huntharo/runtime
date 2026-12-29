# Matched primary service windows

Each cell shows service CPUs and p99 in milliseconds. A rate uses a common set of blocks across all variants. We remove the entire block at that rate when a measurement fails screening. A dash means that no complete block passed. The per-pair tables keep every observed window. The CSV files use pairwise matching, so additional pairs can survive there.

## x86 file at R1 of 18,928 replies/s

[All windows](x2/TABLES.md#file) · [Paired differences](x2/paired.csv) · [Measurements](x2/windows.csv)

| Runtime | ¼× | ½× | 1× | 2× | 4× | 8× |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 1.09 / 0.45 | 2.05 / 0.53 | 3.45 / 0.73 | 6.04 / 0.83 | 9.74 / 1.38 | 11.17 / 4.82 |
| #138808 | 0.54 / 0.40 | 0.99 / 0.54 | 1.93 / 0.70 | 3.80 / 1.00 | 6.81 / 1.13 | 11.38 / 2.43 |
| #139674 on | 1.00 / 0.46 | 1.86 / 0.54 | 2.69 / 0.69 | 4.81 / 0.80 | 8.69 / 1.32 | 11.25 / 3.30 |
| R3 | 0.38 / 0.46 | 0.68 / 0.55 | 1.42 / 0.89 | 2.89 / 0.77 | 5.87 / 1.17 | 11.06 / 2.56 |
| R3 on stock | 0.53 / 0.39 | 1.02 / 0.59 | 1.59 / 0.86 | 3.76 / 0.76 | 7.25 / 1.17 | 11.18 / 3.06 |
| R3 spin=0 | 0.35 / 0.45 | 0.65 / 0.62 | 1.32 / 0.69 | 2.72 / 0.83 | 5.54 / 1.21 | 10.27 / 2.52 |
| Stock spin=0 | 0.47 / 0.41 | 0.88 / 0.58 | 1.62 / 0.86 | 3.09 / 0.87 | 5.72 / 1.19 | 10.21 / 2.66 |
| Matched blocks | 2 | 1 | 2 | 2 | 2 | 2 |

Excluded ladder1 at 0.5× due to Stock (delivery).

### At the one-CPU reference rate

Changes compare the median to stock in the same blocks. Each listed p99 is a separate window.

| Runtime | CPUs | CPU µs/reply | CPU change | p99 ms | p99 change µs | Individual p99 µs |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 3.452 | 182.60 | +0.0% | 0.729 | +0 | 674, 783 |
| #138808 | 1.925 | 101.83 | -44.2% | 0.703 | -26 | 737, 668 |
| #139674 on | 2.692 | 142.43 | -22.0% | 0.694 | -35 | 691, 697 |
| R3 | 1.418 | 75.01 | -58.9% | 0.891 | +162 | 1113, 670 |
| R3 on stock | 1.595 | 84.35 | -53.8% | 0.857 | +128 | 1045, 668 |
| Stock spin=0 | 1.623 | 85.88 | -53.0% | 0.863 | +135 | 691, 1036 |
| R3 spin=0 | 1.324 | 70.04 | -61.6% | 0.693 | -36 | 662, 724 |

## x86 socket at R1 of 16,480 replies/s

[All windows](x2/TABLES.md#net) · [Paired differences](x2/paired.csv) · [Measurements](x2/windows.csv)

| Runtime | ¼× | ½× | 1× | 2× | 4× | 8× |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 1.04 / 0.65 | 1.98 / 0.66 | 3.36 / 0.99 | 5.50 / 1.15 | 8.92 / 1.35 | 10.29 / 2.58 |
| #138808 | 0.50 / 0.69 | 0.92 / 0.73 | 1.83 / 0.97 | 3.50 / 1.13 | 6.33 / 1.39 | 10.99 / 2.65 |
| #139674 on | 1.07 / 0.70 | 1.97 / 0.73 | 3.13 / 1.02 | 5.25 / 1.17 | 8.71 / 1.36 | 10.45 / 2.88 |
| R3 | 0.38 / 0.64 | 0.67 / 0.67 | 1.47 / 0.96 | 2.71 / 1.19 | 5.27 / 1.29 | 10.54 / 2.64 |
| R3 on stock | 0.56 / 0.64 | 1.09 / 0.66 | 1.89 / 1.01 | 3.82 / 1.24 | 7.23 / 1.65 | 10.17 / 2.58 |
| R3 spin=0 | 0.35 / 0.69 | 0.63 / 0.73 | 1.27 / 1.07 | 2.45 / 1.17 | 4.74 / 1.58 | 8.60 / 2.94 |
| Stock spin=0 | 0.44 / 0.65 | 0.81 / 0.74 | 1.47 / 1.00 | 2.67 / 1.11 | 4.83 / 1.49 | 8.72 / 3.55 |
| Matched blocks | 1 | 1 | 1 | 1 | 1 | 1 |

### At the one-CPU reference rate

Changes compare the median to stock in the same blocks. Each listed p99 is a separate window.

| Runtime | CPUs | CPU µs/reply | CPU change | p99 ms | p99 change µs | Individual p99 µs |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 3.357 | 203.96 | +0.0% | 0.986 | +0 | 986 |
| #138808 | 1.830 | 111.18 | -45.5% | 0.971 | -15 | 971 |
| #139674 on | 3.130 | 190.16 | -6.8% | 1.015 | +29 | 1015 |
| R3 | 1.472 | 89.44 | -56.2% | 0.965 | -21 | 965 |
| R3 on stock | 1.894 | 115.09 | -43.6% | 1.014 | +28 | 1014 |
| Stock spin=0 | 1.468 | 89.20 | -56.3% | 1.001 | +15 | 1001 |
| R3 spin=0 | 1.273 | 77.34 | -62.1% | 1.067 | +81 | 1067 |

## Arm file at R1 of 12,978 replies/s

[All windows](a2/TABLES.md#file) · [Paired differences](a2/paired.csv) · [Measurements](a2/windows.csv)

| Runtime | ¼× | ½× | 1× | 2× | 4× | 8× |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 1.01 / 0.21 | 1.95 / 0.23 | 3.06 / 0.74 | 5.67 / 0.93 | 9.26 / 0.90 | 12.29 / 2.60 |
| #138808 | 0.57 / 0.22 | 1.11 / 0.23 | 2.13 / 0.64 | 3.98 / 0.87 | 6.85 / 0.99 | 11.96 / 2.35 |
| #139674 on | 0.86 / 0.21 | 1.64 / 0.23 | 2.72 / 0.63 | 4.91 / 0.89 | 8.51 / 1.05 | 12.24 / 2.33 |
| R3 | 0.39 / 0.19 | 0.74 / 0.20 | 1.47 / 0.63 | 3.09 / 0.93 | 6.39 / 1.22 | 11.75 / 2.19 |
| R3 on stock | 0.49 / 0.19 | 0.95 / 0.20 | 1.60 / 0.54 | 3.59 / 0.81 | 6.95 / 1.12 | 12.02 / 2.71 |
| R3 spin=0 | 0.37 / 0.19 | 0.71 / 0.20 | 1.42 / 0.70 | 3.00 / 0.96 | 6.02 / 1.14 | 11.27 / 2.54 |
| Stock spin=0 | 0.55 / 0.22 | 1.05 / 0.25 | 1.86 / 0.96 | 3.47 / 1.04 | 6.33 / 1.14 | 11.21 / 2.56 |
| Matched blocks | 2 | 2 | 2 | 2 | 2 | 2 |

### At the one-CPU reference rate

Changes compare the median to stock in the same blocks. Each listed p99 is a separate window.

| Runtime | CPUs | CPU µs/reply | CPU change | p99 ms | p99 change µs | Individual p99 µs |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 3.058 | 235.96 | +0.0% | 0.743 | +0 | 580, 907 |
| #138808 | 2.128 | 164.16 | -30.4% | 0.635 | -108 | 715, 555 |
| #139674 on | 2.718 | 209.65 | -11.1% | 0.631 | -112 | 540, 723 |
| R3 | 1.470 | 113.36 | -52.0% | 0.628 | -115 | 655, 601 |
| R3 on stock | 1.597 | 123.25 | -47.8% | 0.540 | -203 | 574, 506 |
| Stock spin=0 | 1.860 | 143.48 | -39.2% | 0.962 | +218 | 1221, 702 |
| R3 spin=0 | 1.419 | 109.48 | -53.6% | 0.698 | -46 | 629, 766 |

## Arm socket at R1 of 11,841 replies/s

[All windows](a2/TABLES.md#net) · [Paired differences](a2/paired.csv) · [Measurements](a2/windows.csv)

| Runtime | ¼× | ½× | 1× | 2× | 4× | 8× |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 1.20 / 0.27 | 2.08 / 0.27 | 3.25 / 0.32 | 5.10 / 1.39 | 8.42 / 1.08 | 11.53 / 1.86 |
| #138808 | 0.50 / 0.27 | 1.02 / 0.28 | 1.97 / 0.33 | 3.66 / 0.97 | 6.49 / 1.14 | 11.35 / 1.91 |
| #139674 on | 1.13 / 0.27 | 1.96 / 0.27 | 3.11 / 0.32 | 5.03 / 0.91 | 8.56 / 1.20 | 11.66 / 1.79 |
| R3 | 0.37 / 0.25 | 0.68 / 0.28 | 1.43 / 0.35 | 2.76 / 1.01 | 5.25 / 1.10 | 10.10 / 1.68 |
| R3 on stock | 0.56 / 0.25 | 1.04 / 0.28 | 1.78 / 0.35 | 3.58 / 0.91 | 6.69 / 1.15 | 11.28 / 2.15 |
| R3 spin=0 | 0.34 / 0.26 | 0.65 / 0.29 | 1.34 / 0.38 | 2.61 / 0.82 | 5.07 / 1.41 | 9.35 / 2.33 |
| Stock spin=0 | 0.51 / 0.28 | 0.96 / 0.29 | 1.70 / 0.39 | 3.08 / 1.13 | 5.46 / 1.07 | 9.39 / 2.18 |
| Matched blocks | 1 | 1 | 1 | 1 | 1 | 1 |

### At the one-CPU reference rate

Changes compare the median to stock in the same blocks. Each listed p99 is a separate window.

| Runtime | CPUs | CPU µs/reply | CPU change | p99 ms | p99 change µs | Individual p99 µs |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 3.248 | 274.64 | +0.0% | 0.322 | +0 | 322 |
| #138808 | 1.965 | 166.16 | -39.5% | 0.329 | +7 | 329 |
| #139674 on | 3.106 | 262.64 | -4.4% | 0.318 | -4 | 318 |
| R3 | 1.431 | 121.00 | -55.9% | 0.347 | +25 | 347 |
| R3 on stock | 1.777 | 150.26 | -45.3% | 0.353 | +30 | 353 |
| Stock spin=0 | 1.695 | 143.33 | -47.8% | 0.385 | +63 | 385 |
| R3 spin=0 | 1.343 | 113.55 | -58.7% | 0.384 | +61 | 384 |
