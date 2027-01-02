# Web service measurements on x5

See [all windows](windows.csv) for timing phases, per-window delivery, driver usage and trace digests. These tables retain flagged windows. The checks flag incorrect or dropped replies, scheduled delivery below 99%, one-second goodput CV over 3%, connection changes, client CPU over 80%, traffic over 3,125 Mbit/s in one direction and missing or exceeded ENA counters. The link threshold screens against half the lower baseline across the two instance types.

After the service stopped, eight parallel TCP flows measured burst throughput in each direction. These are medians of three samples in Gbit/s. The allowance counters here cover only the link test. They are separate from the counters recorded during the HTTP runs.

| Observer | Toward server | Toward client | Allowance counter increase |
| --- | ---: | ---: | ---: |
| [server](link-server.json) | 12.43 | 12.45 | 44552 |
| [client](link-client.json) | 12.45 | 12.42 | 72847 |

## File

[Controller rows](results-file.jsonl) · [Config](file.json) · [Plan checks](file-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 58 | 30,499,812 | 30,499,812 | 30,499,812 | 0 | 0 | 3,448,524 | 30,485,860 |
| queued | 60 | 17,919,060 | 17,919,060 | 17,919,060 | 0 | 0 | 19,667 | 17,917,558 |

Maximum driver and database usage were 3.15 and 0.00 CPUs. Client receive and transmit peaked at 1,145 and 833 Mbit/s over a window. The largest p99 producer delay was 11.8 µs.

The following window numbers warrant review for the reasons shown in parentheses. 235 (CV).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 18,653 / 2.98 | 18,963 / 11.60 | 18,082 / 41.64 |
| #138808 | 1 | 18,830 / 3.04 | 19,096 / 11.51 | 18,160 / 40.65 |
| R4 | 1 | 18,830 / 3.03 | 19,112 / 11.49 | 18,297 / 42.53 |
| R5 | 1 | 18,558 / 3.00 | 19,012 / 11.66 | 18,172 / 39.37 |
| Stock | 2 | 34,000 / 1.89 | 34,148 / 6.51 | 33,630 / 21.42 |
| #138808 | 2 | 35,241 / 1.58 | 35,593 / 5.43 | 34,232 / 21.10 |
| R4 | 2 | 34,803 / 1.57 | 34,502 / 5.55 | 33,835 / 21.14 |
| R5 | 2 | 34,970 / 1.69 | 35,646 / 5.97 | 33,546 / 21.40 |
| Stock | 4 | 63,620 / 1.09 | 69,949 / 3.37 | 67,848 / 11.84 |
| #138808 | 4 | 64,822 / 1.04 | 71,895 / 3.46 | 68,607 / 11.40 |
| R4 | 4 | 65,490 / 1.04 | 69,826 / 3.50 | 68,200 / 12.07 |
| R5 | 4 | 65,723 / 1.07 | 70,343 / 3.13 | 69,496 / 11.35 |
| Stock | 8 | 91,675 / 0.85 | 131,786 / 2.48 | 138,533 / 6.24 |
| R5 | 8 | 81,917 / 0.95 | 130,878 / 2.46 | 134,471 / 6.11 |
| Stock | 16 | 97,985 / 0.87 | 176,930 / 2.15 | 201,099 / 5.28 |
| R5 | 16 | 91,917 / 1.18 | 182,003 / 2.06 | 209,920 / 4.74 |
| Stock | Default | — | 180,221 / 2.08 | 204,533 / 4.97 |
| #138808 | Default | — | 196,895 / 1.80 | 209,932 / 4.88 |
| #139674 on | Default | — | 177,208 / 2.15 | 203,486 / 5.83 |
| R4 | Default | — | 186,118 / 1.95 | 212,486 / 4.77 |
| R5 | Default | — | 180,831 / 2.07 | 206,424 / 4.91 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 4,740 | 2 | 1.091 | 1.086 | 230.5 | — | 295 | 349 | 1056 | 1 |
| #138808 | 0.25× | 4,740 | 2 | 0.552 | 0.546 | 116.6 | — | 299 | 378 | 1012 | 0 |
| #139674 on | 0.25× | 4,740 | 2 | 1.003 | 1.003 | 212.1 | — | 295 | 353 | 901 | 0 |
| R4 | 0.25× | 4,740 | 2 | 0.373 | 0.377 | 78.9 | — | 290 | 399 | 967 | 0 |
| R5 | 0.25× | 4,740 | 2 | 0.380 | 0.385 | 80.2 | — | 288 | 387 | 1077 | 0 |
| Stock | 0.5× | 9,481 | 2 | 2.074 | 2.006 | 219.2 | — | 285 | 449 | 957 | 0 |
| #138808 | 0.5× | 9,481 | 2 | 0.984 | 0.921 | 103.9 | — | 287 | 419 | 1010 | 0 |
| #139674 on | 0.5× | 9,481 | 2 | 1.902 | 1.864 | 201.0 | — | 284 | 417 | 947 | 0 |
| R4 | 0.5× | 9,481 | 2 | 0.690 | 0.663 | 72.9 | — | 278 | 487 | 969 | 0 |
| R5 | 0.5× | 9,481 | 2 | 0.692 | 0.675 | 73.1 | — | 279 | 468 | 961 | 0 |
| Stock | 1× | 18,962 | 2 | 3.458 | 3.361 | 182.7 | — | 276 | 723 | 916 | 0 |
| #138808 | 1× | 18,962 | 2 | 1.895 | 1.810 | 100.1 | — | 279 | 616 | 824 | 0 |
| #139674 on | 1× | 18,962 | 2 | 2.642 | 2.575 | 139.6 | — | 274 | 698 | 921 | 0 |
| R4 | 1× | 18,962 | 2 | 1.281 | 1.251 | 67.7 | — | 270 | 657 | 828 | 1 |
| R5 | 1× | 18,962 | 2 | 1.271 | 1.245 | 67.1 | — | 271 | 655 | 804 | 0 |
| Stock | 2× | 37,924 | 2 | 6.111 | 5.995 | 161.4 | 2.89 | 279 | 859 | 1126 | 1 |
| #138808 | 2× | 37,924 | 2 | 3.735 | 3.680 | 98.7 | 2.52 | 282 | 795 | 1356 | 1 |
| #139674 on | 2× | 37,924 | 2 | 4.792 | 4.696 | 126.6 | 2.34 | 277 | 820 | 1484 | 2 |
| R4 | 2× | 37,924 | 2 | 2.733 | 2.711 | 72.2 | 2.21 | 292 | 742 | 1337 | 0 |
| R5 | 2× | 37,924 | 2 | 2.785 | 2.757 | 73.6 | 2.18 | 292 | 1087 | 1470 | 0 |
| Stock | 4× | 75,848 | 2 | 9.360 | 9.217 | 123.6 | 1.44 | 299 | 1247 | 2543 | 2 |
| #138808 | 4× | 75,848 | 2 | 6.735 | 6.718 | 88.9 | 1.23 | 294 | 1197 | 2350 | 5 |
| #139674 on | 4× | 75,848 | 2 | 8.637 | 8.595 | 114.1 | 1.42 | 295 | 1367 | 2315 | 9 |
| R4 | 4× | 75,848 | 2 | 5.524 | 5.534 | 73.0 | — | 304 | 1270 | 2780 | 38 |
| R5 | 4× | 75,848 | 2 | 5.300 | 5.239 | 70.0 | — | 302 | 1098 | 2158 | 0 |
| Stock | 8× | 151,696 | 2 | 11.125 | 11.042 | 73.5 | 0.34 | 519 | 4038 | 8544 | 10768 |
| #138808 | 8× | 151,696 | 2 | 11.133 | 11.125 | 73.5 | 0.37 | 516 | 3151 | 5095 | 2120 |
| #139674 on | 8× | 151,696 | 2 | 11.018 | 10.846 | 72.8 | 0.35 | 498 | 3555 | 6636 | 5039 |
| R4 | 8× | 151,696 | 2 | 10.186 | 10.011 | 67.3 | — | 522 | 2754 | 4072 | 401 |
| R5 | 8× | 151,696 | 2 | 10.503 | 10.288 | 69.4 | 0.46 | 550 | 3031 | 4713 | 1279 |

## Net

[Controller rows](results-net.jsonl) · [Config](net.json) · [Plan checks](net-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 22 | 15,347,215 | 15,347,215 | 15,347,215 | 0 | 0 | 484,204 | 15,341,327 |
| queued | 60 | 15,549,000 | 15,549,000 | 15,549,000 | 0 | 0 | 18,181 | 15,547,166 |

Maximum driver and database usage were 3.25 and 2.18 CPUs. Client receive and transmit peaked at 1,112 and 3,932 Mbit/s over a window. The largest p99 producer delay was 18.4 µs.

The following window numbers warrant review for the reasons shown in parentheses. 38 (bandwidth), 45 (bandwidth), 46 (bandwidth), 58 (bandwidth), 59 (bandwidth), 71 (bandwidth), 72 (bandwidth), 85 (bandwidth), 98 (CV, bandwidth), 113 (bandwidth).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 16,454 / 3.22 | 16,433 / 11.60 | 14,998 / 46.64 |
| R5 | 1 | 16,346 / 3.24 | 16,108 / 11.51 | 15,102 / 44.25 |
| Stock | 16 | 57,995 / 0.98 | 152,501 / 1.86 | 185,060 / 5.08 |
| R5 | 16 | 55,994 / 1.28 | 143,051 / 2.00 | 189,312 / 4.98 |
| Stock | Default | — | 150,002 / 2.02 | 176,003 / 5.90 |
| #138808 | Default | — | 170,302 / 1.68 | 187,606 / 5.00 |
| #139674 on | Default | — | 151,175 / 1.88 | 181,721 / 5.46 |
| R4 | Default | — | 143,688 / 2.01 | 189,657 / 4.92 |
| R5 | Default | — | 142,820 / 2.02 | 184,557 / 5.13 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 4,113 | 2 | 1.030 | 1.010 | 250.9 | — | 526 | 661 | 2389 | 13 |
| #138808 | 0.25× | 4,113 | 2 | 0.492 | 0.501 | 119.8 | — | 527 | 592 | 1354 | 0 |
| #139674 on | 0.25× | 4,113 | 2 | 1.011 | 1.002 | 246.2 | — | 525 | 646 | 1216 | 0 |
| R4 | 0.25× | 4,113 | 2 | 0.395 | 0.420 | 96.2 | — | 532 | 629 | 1346 | 0 |
| R5 | 0.25× | 4,113 | 2 | 0.393 | 0.392 | 95.7 | — | 532 | 653 | 1249 | 0 |
| Stock | 0.5× | 8,227 | 2 | 1.936 | 1.881 | 235.7 | — | 512 | 659 | 1274 | 0 |
| #138808 | 0.5× | 8,227 | 2 | 0.940 | 0.895 | 114.4 | — | 520 | 600 | 1218 | 0 |
| #139674 on | 0.5× | 8,227 | 2 | 1.926 | 1.881 | 234.6 | 5.27 | 512 | 656 | 1301 | 0 |
| R4 | 0.5× | 8,227 | 2 | 0.732 | 0.704 | 89.2 | — | 523 | 677 | 1350 | 0 |
| R5 | 0.5× | 8,227 | 2 | 0.710 | 0.665 | 86.5 | — | 520 | 705 | 1360 | 0 |
| Stock | 1× | 16,454 | 2 | 3.343 | 3.287 | 203.6 | — | 496 | 788 | 1197 | 1 |
| #138808 | 1× | 16,454 | 2 | 1.793 | 1.732 | 109.2 | — | 507 | 901 | 1119 | 0 |
| #139674 on | 1× | 16,454 | 2 | 3.182 | 3.131 | 193.7 | — | 500 | 936 | 1288 | 0 |
| R4 | 1× | 16,454 | 2 | 1.417 | 1.421 | 86.3 | — | 513 | 913 | 1326 | 0 |
| R5 | 1× | 16,454 | 2 | 1.388 | 1.379 | 84.5 | — | 511 | 946 | 1203 | 0 |
| Stock | 2× | 32,908 | 2 | 5.488 | 5.472 | 167.0 | — | 517 | 1169 | 1766 | 0 |
| #138808 | 2× | 32,908 | 2 | 3.573 | 3.578 | 108.8 | 2.96 | 518 | 1132 | 1564 | 21 |
| #139674 on | 2× | 32,908 | 2 | 5.255 | 5.223 | 159.9 | 3.16 | 514 | 1079 | 1313 | 0 |
| R4 | 2× | 32,908 | 2 | 2.494 | 2.560 | 75.9 | 2.86 | 540 | 1220 | 1487 | 0 |
| R5 | 2× | 32,908 | 2 | 2.510 | 2.550 | 76.4 | — | 537 | 1121 | 1616 | 2 |
| Stock | 4× | 65,816 | 2 | 8.708 | 8.755 | 132.5 | 1.75 | 548 | 1329 | 2547 | 0 |
| #138808 | 4× | 65,816 | 2 | 6.523 | 6.748 | 99.3 | 1.49 | 549 | 1396 | 2389 | 93 |
| #139674 on | 4× | 65,816 | 2 | 8.749 | 8.819 | 133.2 | 1.75 | 552 | 1391 | 2076 | 1 |
| R4 | 4× | 65,816 | 2 | 4.739 | 4.990 | 72.1 | 1.95 | 577 | 2001 | 3195 | 0 |
| R5 | 4× | 65,816 | 2 | 4.800 | 5.032 | 73.1 | 2.08 | 573 | 2010 | 3173 | 0 |
| Stock | 8× | 131,632 | 2 | 10.268 | 10.356 | 78.1 | 0.47 | 688 | 3191 | 6253 | 3516 |
| #138808 | 8× | 131,632 | 2 | 11.102 | 11.311 | 84.5 | 0.52 | 604 | 2562 | 9090 | 6710 |
| #139674 on | 8× | 131,632 | 2 | 10.387 | 10.517 | 79.1 | 0.51 | 712 | 2992 | 4723 | 1201 |
| R4 | 8× | 131,632 | 2 | 8.708 | 8.662 | 66.3 | 0.58 | 880 | 3054 | 5013 | 1580 |
| R5 | 8× | 131,632 | 2 | 8.785 | 8.758 | 66.9 | 0.57 | 913 | 3582 | 6619 | 5043 |

## Recheck

[Controller rows](results-recheck.jsonl) · [Config](recheck.json) · [Plan checks](recheck-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 6 | 668,192 | 668,192 | 668,192 | 0 | 0 | 432,079 | 666,848 |

Maximum driver and database usage were 0.24 and 0.00 CPUs. Client receive and transmit peaked at 103 and 74 Mbit/s over a window. The largest p99 producer delay was 0.0 µs.

All windows passed the listed screening checks.

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 18,448 / 3.10 | 18,876 / 11.70 | 17,981 / 42.93 |
| R5 | 1 | 18,691 / 3.10 | 19,097 / 11.70 | 18,048 / 42.47 |

[Paired comparisons](paired.csv) match each scheduled window to stock on plan and block. Positive changes mean the candidate used more CPU or had higher p99. The kept column requires both windows to pass the screening checks.
