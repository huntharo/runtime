# Web service measurements on x4

See [all windows](windows.csv) for timing phases, per-window delivery, driver usage and trace digests. These tables retain flagged windows. The checks flag incorrect or dropped replies, scheduled delivery below 99%, one-second goodput CV over 3%, connection changes, client CPU over 80%, traffic over 3,125 Mbit/s in one direction and missing or exceeded ENA counters. The link threshold screens against half the lower baseline across the two instance types.

After the service stopped, eight parallel TCP flows measured burst throughput in each direction. These are medians of three samples in Gbit/s. The allowance counters here cover only the link test. They are separate from the counters recorded during the HTTP runs.

| Observer | Toward server | Toward client | Allowance counter increase |
| --- | ---: | ---: | ---: |
| [server](link-server.json) | 12.32 | 12.32 | 42195 |
| [client](link-client.json) | 12.34 | 12.30 | 67980 |

## File

[Controller rows](results-file.jsonl) · [Config](file.json) · [Plan checks](file-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 58 | 30,774,383 | 30,774,383 | 30,774,383 | 0 | 0 | 3,449,491 | 30,760,432 |
| queued | 60 | 17,865,180 | 17,865,180 | 17,865,180 | 0 | 0 | 35,489 | 17,863,260 |

Maximum driver and database usage were 3.18 and 0.00 CPUs. Client receive and transmit peaked at 1,173 and 852 Mbit/s over a window. The largest p99 producer delay was 7.7 µs.

The following window numbers warrant review for the reasons shown in parentheses. 184 (CV), 236 (CV).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 18,500 / 3.12 | 18,905 / 11.58 | 18,070 / 42.75 |
| #138808 | 1 | 18,718 / 2.81 | 19,114 / 11.47 | 18,187 / 42.71 |
| R3 | 1 | 18,144 / 2.83 | 18,630 / 11.70 | 17,788 / 33.73 |
| R4 | 1 | 18,450 / 3.02 | 18,930 / 11.52 | 18,011 / 42.99 |
| Stock | 2 | 33,968 / 1.69 | 35,045 / 6.43 | 33,344 / 22.24 |
| #138808 | 2 | 34,691 / 1.67 | 35,541 / 6.24 | 33,873 / 21.80 |
| R3 | 2 | 34,795 / 1.60 | 35,414 / 5.69 | 33,218 / 22.36 |
| R4 | 2 | 34,542 / 1.77 | 33,972 / 6.42 | 33,377 / 21.92 |
| Stock | 4 | 64,265 / 1.10 | 68,203 / 3.30 | 69,799 / 11.61 |
| #138808 | 4 | 66,768 / 0.98 | 71,445 / 3.32 | 69,046 / 11.18 |
| R3 | 4 | 67,481 / 0.98 | 69,817 / 3.21 | 69,553 / 11.12 |
| R4 | 4 | 65,473 / 1.01 | 70,123 / 3.27 | 67,982 / 11.43 |
| Stock | 8 | 83,938 / 0.88 | 133,870 / 2.40 | 139,296 / 6.79 |
| R4 | 8 | 78,878 / 1.01 | 132,223 / 2.33 | 135,259 / 6.58 |
| Stock | 16 | 90,576 / 1.08 | 178,022 / 2.13 | 193,004 / 5.36 |
| R4 | 16 | 90,333 / 0.92 | 179,188 / 2.00 | 204,179 / 5.06 |
| Stock | Default | — | 181,947 / 2.04 | 209,399 / 4.90 |
| #138808 | Default | — | 206,916 / 1.66 | 211,154 / 4.84 |
| #139674 on | Default | — | 182,402 / 2.03 | 208,541 / 5.70 |
| R3 | Default | — | 217,929 / 1.61 | 215,790 / 4.64 |
| R4 | Default | — | 184,478 / 1.94 | 216,233 / 4.84 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 4,726 | 2 | 1.078 | 1.063 | 228.5 | — | 323 | 382 | 1007 | 0 |
| #138808 | 0.25× | 4,726 | 2 | 0.548 | 0.536 | 116.2 | — | 326 | 377 | 1017 | 0 |
| #139674 on | 0.25× | 4,726 | 2 | 1.002 | 0.994 | 212.3 | — | 320 | 370 | 926 | 0 |
| R3 | 0.25× | 4,726 | 2 | 0.370 | 0.436 | 78.5 | — | 316 | 370 | 1092 | 0 |
| R4 | 0.25× | 4,726 | 2 | 0.369 | 0.378 | 78.3 | — | 315 | 371 | 1038 | 1 |
| Stock | 0.5× | 9,452 | 2 | 2.061 | 1.983 | 218.4 | — | 312 | 443 | 966 | 0 |
| #138808 | 0.5× | 9,452 | 2 | 0.976 | 0.926 | 103.4 | — | 316 | 393 | 922 | 0 |
| #139674 on | 0.5× | 9,452 | 2 | 1.869 | 1.819 | 198.1 | — | 310 | 385 | 928 | 0 |
| R3 | 0.5× | 9,452 | 2 | 0.675 | 0.643 | 71.6 | — | 307 | 434 | 948 | 0 |
| R4 | 0.5× | 9,452 | 2 | 0.677 | 0.654 | 71.8 | — | 307 | 450 | 946 | 0 |
| Stock | 1× | 18,905 | 2 | 3.535 | 3.451 | 187.3 | — | 305 | 795 | 999 | 0 |
| #138808 | 1× | 18,905 | 2 | 1.923 | 1.853 | 101.9 | — | 307 | 1107 | 1320 | 0 |
| #139674 on | 1× | 18,905 | 2 | 2.686 | 2.607 | 142.3 | — | 303 | 626 | 779 | 0 |
| R3 | 1× | 18,905 | 2 | 1.436 | 1.403 | 76.1 | — | 307 | 711 | 842 | 0 |
| R4 | 1× | 18,905 | 2 | 1.313 | 1.298 | 69.6 | — | 302 | 750 | 923 | 0 |
| Stock | 2× | 37,810 | 2 | 6.013 | 5.902 | 159.3 | 2.77 | 310 | 776 | 910 | 0 |
| #138808 | 2× | 37,810 | 2 | 3.715 | 3.651 | 98.4 | 2.54 | 309 | 803 | 912 | 0 |
| #139674 on | 2× | 37,810 | 2 | 4.790 | 4.699 | 126.9 | 2.29 | 307 | 943 | 1099 | 0 |
| R3 | 2× | 37,810 | 2 | 2.912 | 2.901 | 77.1 | 2.08 | 323 | 832 | 1716 | 0 |
| R4 | 2× | 37,810 | 2 | 2.684 | 2.652 | 71.1 | 2.19 | 321 | 782 | 895 | 0 |
| Stock | 4× | 75,620 | 2 | 9.651 | 9.582 | 127.8 | — | 325 | 1060 | 2276 | 164 |
| #138808 | 4× | 75,620 | 2 | 6.744 | 6.715 | 89.3 | 1.27 | 320 | 1159 | 1639 | 3 |
| #139674 on | 4× | 75,620 | 2 | 8.441 | 8.351 | 111.8 | 1.45 | 324 | 989 | 1383 | 0 |
| R3 | 4× | 75,620 | 2 | 5.834 | 5.878 | 77.3 | 1.38 | 328 | 1146 | 2179 | 4 |
| R4 | 4× | 75,620 | 2 | 5.220 | 5.226 | 69.2 | 1.61 | 329 | 926 | 1624 | 0 |
| Stock | 8× | 151,240 | 2 | 11.200 | 11.095 | 74.2 | 0.38 | 549 | 4078 | 9467 | 11923 |
| #138808 | 8× | 151,240 | 2 | 11.298 | 11.280 | 74.8 | 0.45 | 372 | 2595 | 5951 | 3579 |
| #139674 on | 8× | 151,240 | 2 | 11.132 | 11.181 | 73.7 | 0.35 | 593 | 4449 | 8048 | 15679 |
| R3 | 8× | 151,240 | 2 | 11.058 | 10.896 | 73.2 | — | 385 | 2381 | 3865 | 248 |
| R4 | 8× | 151,240 | 2 | 10.149 | 9.952 | 67.2 | 0.51 | 454 | 2739 | 6255 | 3888 |

## Net

[Controller rows](results-net.jsonl) · [Config](net.json) · [Plan checks](net-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 22 | 15,344,324 | 15,344,324 | 15,344,324 | 0 | 0 | 448,695 | 15,338,436 |
| queued | 60 | 15,691,680 | 15,691,680 | 15,691,680 | 0 | 0 | 15,295 | 15,689,683 |

Maximum driver and database usage were 3.27 and 2.23 CPUs. Client receive and transmit peaked at 1,123 and 3,971 Mbit/s over a window. The largest p99 producer delay was 18.1 µs.

The following window numbers warrant review for the reasons shown in parentheses. 38 (bandwidth), 46 (bandwidth), 58 (bandwidth), 59 (bandwidth), 72 (bandwidth), 85 (bandwidth), 98 (bandwidth), 110 (bandwidth), 111 (bandwidth).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 16,605 / 3.13 | 16,371 / 11.71 | 15,170 / 45.26 |
| R4 | 1 | 16,556 / 3.14 | 16,487 / 11.50 | 15,320 / 44.92 |
| Stock | 16 | 53,289 / 1.00 | 146,866 / 1.94 | 183,779 / 5.07 |
| R4 | 16 | 51,199 / 1.41 | 136,924 / 1.99 | 184,238 / 4.92 |
| Stock | Default | — | 148,030 / 1.86 | 188,515 / 4.88 |
| #138808 | Default | — | 163,925 / 1.66 | 190,182 / 4.85 |
| #139674 on | Default | — | 146,460 / 1.89 | 188,266 / 5.09 |
| R3 | Default | — | 160,968 / 1.76 | 187,487 / 4.90 |
| R4 | Default | — | 138,301 / 1.96 | 191,468 / 4.82 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 4,151 | 2 | 1.052 | 1.050 | 254.0 | — | 568 | 645 | 1184 | 0 |
| #138808 | 0.25× | 4,151 | 2 | 0.506 | 0.526 | 122.2 | — | 578 | 650 | 1196 | 0 |
| #139674 on | 0.25× | 4,151 | 2 | 1.051 | 1.048 | 253.8 | — | 568 | 646 | 1354 | 0 |
| R3 | 0.25× | 4,151 | 2 | 0.376 | 0.398 | 90.7 | — | 573 | 647 | 1239 | 0 |
| R4 | 0.25× | 4,151 | 2 | 0.379 | 0.405 | 91.3 | 3.91 | 572 | 651 | 1347 | 0 |
| Stock | 0.5× | 8,302 | 2 | 2.000 | 1.934 | 241.3 | — | 556 | 633 | 1292 | 0 |
| #138808 | 0.5× | 8,302 | 2 | 0.915 | 0.863 | 110.4 | — | 565 | 639 | 1311 | 0 |
| #139674 on | 0.5× | 8,302 | 2 | 1.974 | 1.931 | 238.3 | 5.81 | 559 | 642 | 1317 | 0 |
| R3 | 0.5× | 8,302 | 2 | 0.694 | 0.661 | 83.7 | — | 561 | 662 | 1844 | 12 |
| R4 | 0.5× | 8,302 | 2 | 0.690 | 0.654 | 83.2 | — | 562 | 673 | 1230 | 0 |
| Stock | 1× | 16,605 | 2 | 3.375 | 3.341 | 203.6 | — | 554 | 921 | 1256 | 0 |
| #138808 | 1× | 16,605 | 2 | 1.823 | 1.762 | 109.9 | — | 564 | 902 | 1229 | 0 |
| #139674 on | 1× | 16,605 | 2 | 3.109 | 3.069 | 187.5 | — | 557 | 927 | 1297 | 0 |
| R3 | 1× | 16,605 | 2 | 1.460 | 1.441 | 88.1 | — | 568 | 954 | 1341 | 0 |
| R4 | 1× | 16,605 | 2 | 1.386 | 1.520 | 83.6 | — | 572 | 1053 | 1522 | 0 |
| Stock | 2× | 33,210 | 2 | 5.548 | 5.529 | 167.3 | 3.24 | 571 | 1141 | 1316 | 0 |
| #138808 | 2× | 33,210 | 2 | 3.529 | 3.561 | 106.4 | 3.01 | 578 | 1350 | 1502 | 0 |
| #139674 on | 2× | 33,210 | 2 | 5.255 | 5.236 | 158.5 | 3.14 | 576 | 1176 | 1464 | 0 |
| R3 | 2× | 33,210 | 2 | 2.684 | 2.723 | 81.0 | — | 595 | 1244 | 1394 | 0 |
| R4 | 2× | 33,210 | 2 | 2.455 | 2.532 | 74.0 | — | 595 | 1175 | 1318 | 0 |
| Stock | 4× | 66,420 | 2 | 8.913 | 8.972 | 134.4 | 1.77 | 603 | 1465 | 3102 | 71 |
| #138808 | 4× | 66,420 | 2 | 6.375 | 6.594 | 96.1 | 1.54 | 602 | 1251 | 1574 | 0 |
| #139674 on | 4× | 66,420 | 2 | 8.702 | 8.757 | 131.2 | 1.75 | 608 | 1356 | 2310 | 47 |
| R3 | 4× | 66,420 | 2 | 5.203 | 5.506 | 78.5 | 1.72 | 625 | 1366 | 2470 | 1 |
| R4 | 4× | 66,420 | 2 | 4.773 | 5.040 | 72.0 | 1.99 | 630 | 1607 | 2544 | 1 |
| Stock | 8× | 132,840 | 2 | 10.409 | 10.489 | 78.5 | 0.47 | 736 | 3049 | 7022 | 4603 |
| #138808 | 8× | 132,840 | 2 | 11.184 | 11.402 | 84.3 | 0.59 | 660 | 2378 | 4964 | 2075 |
| #139674 on | 8× | 132,840 | 2 | 10.471 | 10.573 | 79.0 | 0.48 | 767 | 3308 | 6332 | 3693 |
| R3 | 8× | 132,840 | 2 | 10.581 | 10.762 | 79.8 | 0.60 | 687 | 2624 | 4498 | 1093 |
| R4 | 8× | 132,840 | 2 | 8.854 | 8.873 | 66.8 | 0.58 | 942 | 3285 | 5851 | 3699 |

## Recheck

[Controller rows](results-recheck.jsonl) · [Config](recheck.json) · [Plan checks](recheck-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 6 | 667,056 | 667,056 | 667,056 | 0 | 0 | 433,617 | 665,712 |

Maximum driver and database usage were 0.24 and 0.00 CPUs. Client receive and transmit peaked at 102 and 74 Mbit/s over a window. The largest p99 producer delay was 0.0 µs.

All windows passed the listed screening checks.

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 18,596 / 3.03 | 19,038 / 11.44 | 18,173 / 41.58 |
| R4 | 1 | 18,401 / 3.12 | 18,689 / 12.04 | 18,056 / 43.33 |

[Paired comparisons](paired.csv) match each scheduled window to stock on plan and block. Positive changes mean the candidate used more CPU or had higher p99. The kept column requires both windows to pass the screening checks.
