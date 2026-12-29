# Web service measurements on x2

See [all windows](windows.csv) for timing phases, per-window delivery, driver usage and trace digests. These tables retain flagged windows. The checks flag incorrect or dropped replies, scheduled delivery below 99%, one-second goodput CV over 3%, connection changes, client CPU over 80%, traffic over 3,125 Mbit/s in one direction and missing or exceeded ENA counters. The link threshold screens against half the lower baseline across the two instance types.

After the service stopped, eight parallel TCP flows measured burst throughput in each direction. These are medians of three samples in Gbit/s. The allowance counters here cover only the link test. They are separate from the counters recorded during the HTTP runs.

| Observer | Toward server | Toward client | Allowance counter increase |
| --- | ---: | ---: | ---: |
| [server](link-server.json) | 12.13 | 11.35 | 45913 |
| [client](link-client.json) | 12.15 | 11.31 | 48018 |

## File

[Controller rows](results-file.jsonl) · [Config](file.json) · [Plan checks](file-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 44 | 31,034,532 | 31,034,532 | 31,034,532 | 0 | 0 | 1,822,479 | 31,023,333 |
| queued | 84 | 33,388,992 | 33,388,991 | 33,388,991 | 1 | 0 | 47,056 | 33,386,388 |

Maximum driver and database usage were 3.30 and 0.00 CPUs. Client receive and transmit peaked at 1,162 and 845 Mbit/s over a window. The largest p99 producer delay was 7.5 µs.

The following window numbers warrant review for the reasons shown in parentheses. 241 (delivery).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 18,520 / 2.81 | 18,928 / 11.58 | 17,964 / 43.34 |
| R3 | 1 | 18,128 / 3.02 | 18,419 / 11.76 | 17,725 / 44.87 |
| Stock | 2 | 33,462 / 1.92 | 34,312 / 6.80 | 33,086 / 21.40 |
| R3 | 2 | 34,816 / 1.71 | 35,523 / 5.68 | 33,080 / 21.01 |
| Stock | 4 | 63,132 / 1.13 | 69,783 / 3.28 | 69,386 / 11.88 |
| R3 | 4 | 66,690 / 1.00 | 69,090 / 3.26 | 69,452 / 11.54 |
| Stock | 8 | 84,163 / 0.87 | 130,236 / 2.46 | 137,270 / 6.38 |
| R3 | 8 | 83,817 / 0.87 | 136,531 / 2.26 | 136,413 / 6.53 |
| Stock | 16 | 93,332 / 0.86 | 176,765 / 2.10 | 193,740 / 5.50 |
| R3 | 16 | 91,915 / 0.90 | 205,780 / 1.70 | 212,876 / 4.71 |
| Stock | Default | — | 176,554 / 2.08 | 206,102 / 5.03 |
| #138808 | Default | — | 193,569 / 1.80 | 211,269 / 4.93 |
| #139674 on | Default | — | 176,323 / 2.11 | 207,837 / 5.64 |
| R3 | Default | — | 214,972 / 1.62 | 215,670 / 4.79 |
| R3 on stock | Default | — | 171,652 / 2.11 | 207,399 / 4.93 |
| R3 spin=0 | Default | — | 181,315 / 1.98 | 208,777 / 4.92 |
| Stock spin=0 | Default | — | 182,654 / 1.99 | 212,126 / 4.83 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 4,732 | 2 | 1.088 | 1.071 | 230.2 | — | 319 | 446 | 1162 | 0 |
| #138808 | 0.25× | 4,732 | 2 | 0.538 | 0.524 | 113.7 | — | 324 | 399 | 936 | 0 |
| #139674 on | 0.25× | 4,732 | 2 | 1.002 | 1.014 | 212.0 | — | 321 | 456 | 976 | 0 |
| R3 | 0.25× | 4,732 | 2 | 0.376 | 0.393 | 79.5 | — | 313 | 459 | 1109 | 0 |
| R3 on stock | 0.25× | 4,732 | 2 | 0.534 | 0.540 | 112.9 | — | 312 | 392 | 991 | 0 |
| R3 spin=0 | 0.25× | 4,732 | 2 | 0.348 | 0.360 | 73.7 | — | 314 | 448 | 992 | 0 |
| Stock spin=0 | 0.25× | 4,732 | 2 | 0.466 | 0.458 | 98.5 | — | 322 | 407 | 1011 | 2 |
| Stock | 0.5× | 9,464 | 2 | 2.056 | 1.994 | 217.5 | — | 311 | 537 | 905 | 0 |
| #138808 | 0.5× | 9,464 | 2 | 0.981 | 0.913 | 103.8 | — | 316 | 494 | 896 | 0 |
| #139674 on | 0.5× | 9,464 | 2 | 1.852 | 1.808 | 196.0 | — | 312 | 529 | 969 | 0 |
| R3 | 0.5× | 9,464 | 2 | 0.688 | 0.681 | 72.7 | — | 305 | 552 | 950 | 0 |
| R3 on stock | 0.5× | 9,464 | 2 | 1.010 | 0.978 | 106.8 | — | 305 | 531 | 930 | 0 |
| R3 spin=0 | 0.5× | 9,464 | 2 | 0.647 | 0.624 | 68.5 | — | 306 | 574 | 890 | 0 |
| Stock spin=0 | 0.5× | 9,464 | 2 | 0.865 | 0.792 | 91.6 | — | 314 | 548 | 896 | 0 |
| Stock | 1× | 18,928 | 2 | 3.452 | 3.400 | 182.6 | — | 304 | 729 | 870 | 0 |
| #138808 | 1× | 18,928 | 2 | 1.925 | 1.853 | 101.8 | — | 308 | 703 | 833 | 0 |
| #139674 on | 1× | 18,928 | 2 | 2.692 | 2.598 | 142.4 | — | 301 | 694 | 801 | 0 |
| R3 | 1× | 18,928 | 2 | 1.418 | 1.397 | 75.0 | — | 303 | 891 | 1056 | 0 |
| R3 on stock | 1× | 18,928 | 2 | 1.595 | 1.538 | 84.3 | — | 302 | 857 | 1039 | 0 |
| R3 spin=0 | 1× | 18,928 | 2 | 1.324 | 1.305 | 70.0 | 2.22 | 314 | 693 | 811 | 0 |
| Stock spin=0 | 1× | 18,928 | 2 | 1.623 | 1.542 | 85.9 | 4.49 | 309 | 863 | 1026 | 0 |
| Stock | 2× | 37,856 | 2 | 6.044 | 5.969 | 159.9 | — | 308 | 830 | 1022 | 0 |
| #138808 | 2× | 37,856 | 2 | 3.798 | 3.779 | 100.5 | — | 308 | 995 | 1197 | 0 |
| #139674 on | 2× | 37,856 | 2 | 4.807 | 4.714 | 127.1 | 2.30 | 305 | 802 | 1056 | 0 |
| R3 | 2× | 37,856 | 2 | 2.887 | 2.828 | 76.4 | 2.08 | 320 | 765 | 1075 | 0 |
| R3 on stock | 2× | 37,856 | 2 | 3.760 | 3.774 | 99.4 | — | 316 | 762 | 891 | 0 |
| R3 spin=0 | 2× | 37,856 | 2 | 2.724 | 2.704 | 72.1 | 2.16 | 319 | 834 | 952 | 0 |
| Stock spin=0 | 2× | 37,856 | 2 | 3.092 | 2.986 | 81.8 | — | 311 | 869 | 1119 | 0 |
| Stock | 4× | 75,712 | 2 | 9.740 | 9.566 | 128.8 | — | 325 | 1383 | 2402 | 42 |
| #138808 | 4× | 75,712 | 2 | 6.813 | 6.811 | 90.1 | 1.28 | 315 | 1126 | 1901 | 25 |
| #139674 on | 4× | 75,712 | 2 | 8.691 | 8.584 | 114.9 | — | 324 | 1316 | 2713 | 425 |
| R3 | 4× | 75,712 | 2 | 5.874 | 5.840 | 77.7 | 1.39 | 329 | 1167 | 2349 | 132 |
| R3 on stock | 4× | 75,712 | 2 | 7.253 | 7.261 | 95.9 | 1.18 | 324 | 1169 | 2134 | 15 |
| R3 spin=0 | 4× | 75,712 | 2 | 5.541 | 5.496 | 73.3 | — | 331 | 1214 | 2048 | 5 |
| Stock spin=0 | 4× | 75,712 | 2 | 5.724 | 5.711 | 75.7 | 1.94 | 324 | 1191 | 2192 | 44 |
| Stock | 8× | 151,424 | 2 | 11.168 | 11.081 | 73.9 | 0.38 | 564 | 4818 | 9930 | 24992 |
| #138808 | 8× | 151,424 | 2 | 11.376 | 11.287 | 75.2 | 0.47 | 376 | 2430 | 7728 | 6043 |
| #139674 on | 8× | 151,424 | 2 | 11.251 | 11.196 | 74.4 | 0.40 | 502 | 3300 | 8301 | 7276 |
| R3 | 8× | 151,424 | 2 | 11.064 | 11.017 | 73.2 | 0.49 | 386 | 2557 | 5278 | 2540 |
| R3 on stock | 8× | 151,424 | 2 | 11.175 | 11.071 | 73.9 | 0.37 | 550 | 3060 | 6005 | 4953 |
| R3 spin=0 | 8× | 151,424 | 2 | 10.274 | 10.096 | 67.9 | 0.47 | 463 | 2520 | 3926 | 171 |
| Stock spin=0 | 8× | 151,424 | 2 | 10.207 | 10.087 | 67.5 | 0.52 | 473 | 2656 | 3996 | 391 |

## Net

[Controller rows](results-net.jsonl) · [Config](net.json) · [Plan checks](net-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 26 | 19,406,456 | 19,406,456 | 19,406,456 | 0 | 0 | 476,653 | 19,399,288 |
| queued | 42 | 14,535,360 | 14,535,360 | 14,535,360 | 0 | 0 | 10,320 | 14,533,750 |

Maximum driver and database usage were 3.25 and 2.22 CPUs. Client receive and transmit peaked at 1,130 and 3,996 Mbit/s over a window. The largest p99 producer delay was 19.1 µs.

The following window numbers warrant review for the reasons shown in parentheses. 37 (bandwidth), 38 (bandwidth), 46 (bandwidth), 58 (bandwidth), 59 (bandwidth), 72 (bandwidth), 84 (bandwidth), 85 (bandwidth), 98 (bandwidth), 111 (bandwidth), 124 (bandwidth), 137 (bandwidth).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 16,439 / 2.78 | 16,480 / 11.22 | 14,860 / 45.79 |
| R3 | 1 | 16,135 / 3.38 | 15,937 / 11.94 | 14,779 / 46.95 |
| Stock | 16 | 53,889 / 1.07 | 150,216 / 1.76 | 187,642 / 4.96 |
| R3 | 16 | 51,697 / 1.03 | 158,766 / 1.77 | 184,728 / 5.00 |
| Stock | Default | — | 146,099 / 1.91 | 187,571 / 5.01 |
| #138808 | Default | — | 161,712 / 1.67 | 178,605 / 5.12 |
| #139674 on | Default | — | 143,884 / 1.93 | 183,585 / 5.34 |
| R3 | Default | — | 165,874 / 1.72 | 192,466 / 4.76 |
| R3 on stock | Default | — | 144,612 / 1.81 | 182,964 / 5.15 |
| R3 spin=0 | Default | — | 142,375 / 1.91 | 192,717 / 4.80 |
| Stock spin=0 | Default | — | 139,638 / 1.96 | 189,545 / 4.87 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 4,120 | 1 | 1.045 | 1.045 | 254.0 | 6.40 | 567 | 648 | 1209 | 0 |
| #138808 | 0.25× | 4,120 | 1 | 0.504 | 0.511 | 122.5 | — | 573 | 691 | 1336 | 0 |
| #139674 on | 0.25× | 4,120 | 1 | 1.066 | 1.074 | 259.1 | 6.05 | 568 | 702 | 1414 | 0 |
| R3 | 0.25× | 4,120 | 1 | 0.376 | 0.408 | 91.4 | — | 568 | 642 | 1146 | 0 |
| R3 on stock | 0.25× | 4,120 | 1 | 0.563 | 0.592 | 136.8 | — | 563 | 637 | 1103 | 0 |
| R3 spin=0 | 0.25× | 4,120 | 1 | 0.347 | 0.378 | 84.3 | — | 570 | 690 | 1251 | 0 |
| Stock spin=0 | 0.25× | 4,120 | 1 | 0.443 | 0.464 | 107.7 | 6.84 | 574 | 650 | 1140 | 0 |
| Stock | 0.5× | 8,240 | 1 | 1.976 | 1.935 | 240.1 | — | 556 | 664 | 1299 | 0 |
| #138808 | 0.5× | 8,240 | 1 | 0.919 | 0.874 | 111.7 | — | 559 | 728 | 1204 | 0 |
| #139674 on | 0.5× | 8,240 | 1 | 1.971 | 1.941 | 239.5 | — | 554 | 727 | 1226 | 0 |
| R3 | 0.5× | 8,240 | 1 | 0.673 | 0.638 | 81.8 | 3.76 | 555 | 671 | 1337 | 0 |
| R3 on stock | 0.5× | 8,240 | 1 | 1.089 | 1.055 | 132.3 | — | 554 | 655 | 1328 | 0 |
| R3 spin=0 | 0.5× | 8,240 | 1 | 0.629 | 0.603 | 76.4 | — | 559 | 732 | 1296 | 0 |
| Stock spin=0 | 0.5× | 8,240 | 1 | 0.815 | 0.765 | 99.0 | — | 564 | 740 | 1216 | 0 |
| Stock | 1× | 16,480 | 1 | 3.357 | 3.351 | 204.0 | — | 549 | 986 | 1173 | 0 |
| #138808 | 1× | 16,480 | 1 | 1.830 | 1.799 | 111.2 | — | 558 | 971 | 1177 | 0 |
| #139674 on | 1× | 16,480 | 1 | 3.130 | 3.105 | 190.2 | — | 548 | 1015 | 1220 | 0 |
| R3 | 1× | 16,480 | 1 | 1.472 | 1.476 | 89.4 | — | 562 | 965 | 1174 | 0 |
| R3 on stock | 1× | 16,480 | 1 | 1.894 | 1.887 | 115.1 | — | 557 | 1014 | 1307 | 0 |
| R3 spin=0 | 1× | 16,480 | 1 | 1.273 | 1.262 | 77.3 | 3.76 | 573 | 1067 | 1293 | 0 |
| Stock spin=0 | 1× | 16,480 | 1 | 1.468 | 1.427 | 89.2 | — | 560 | 1001 | 1223 | 0 |
| Stock | 2× | 32,960 | 1 | 5.504 | 5.517 | 167.2 | 3.18 | 569 | 1151 | 1314 | 0 |
| #138808 | 2× | 32,960 | 1 | 3.504 | 3.532 | 106.4 | 3.05 | 571 | 1128 | 1274 | 0 |
| #139674 on | 2× | 32,960 | 1 | 5.245 | 5.257 | 159.3 | 3.08 | 573 | 1171 | 1350 | 0 |
| R3 | 2× | 32,960 | 1 | 2.709 | 2.809 | 82.3 | 2.77 | 593 | 1192 | 1297 | 0 |
| R3 on stock | 2× | 32,960 | 1 | 3.818 | 3.904 | 116.0 | 2.46 | 582 | 1242 | 1829 | 0 |
| R3 spin=0 | 2× | 32,960 | 1 | 2.446 | 2.582 | 74.3 | 2.96 | 597 | 1175 | 1279 | 0 |
| Stock spin=0 | 2× | 32,960 | 1 | 2.675 | 2.695 | 81.3 | 4.22 | 573 | 1113 | 1284 | 0 |
| Stock | 4× | 65,920 | 1 | 8.919 | 9.027 | 135.5 | 1.78 | 601 | 1347 | 2009 | 1 |
| #138808 | 4× | 65,920 | 1 | 6.333 | 6.652 | 96.2 | 1.52 | 601 | 1390 | 2192 | 2 |
| #139674 on | 4× | 65,920 | 1 | 8.707 | 8.761 | 132.2 | 1.75 | 607 | 1358 | 2779 | 0 |
| R3 | 4× | 65,920 | 1 | 5.273 | 5.595 | 80.1 | 1.72 | 621 | 1288 | 1771 | 0 |
| R3 on stock | 4× | 65,920 | 1 | 7.228 | 7.438 | 109.8 | — | 609 | 1650 | 2309 | 9 |
| R3 spin=0 | 4× | 65,920 | 1 | 4.739 | 5.080 | 72.0 | 1.96 | 625 | 1584 | 2912 | 2 |
| Stock spin=0 | 4× | 65,920 | 1 | 4.835 | 5.147 | 73.4 | 2.32 | 617 | 1490 | 2707 | 1 |
| Stock | 8× | 131,840 | 1 | 10.294 | 10.424 | 78.2 | 0.44 | 751 | 2582 | 3768 | 153 |
| #138808 | 8× | 131,840 | 1 | 10.995 | 11.260 | 83.5 | 0.55 | 669 | 2653 | 6408 | 2676 |
| #139674 on | 8× | 131,840 | 1 | 10.451 | 10.609 | 79.4 | 0.53 | 772 | 2882 | 4525 | 642 |
| R3 | 8× | 131,840 | 1 | 10.545 | 10.691 | 80.1 | 0.63 | 678 | 2637 | 5485 | 1292 |
| R3 on stock | 8× | 131,840 | 1 | 10.171 | 10.255 | 77.2 | 0.54 | 769 | 2583 | 3543 | 62 |
| R3 spin=0 | 8× | 131,840 | 1 | 8.603 | 8.663 | 65.3 | 0.62 | 849 | 2943 | 5371 | 1260 |
| Stock spin=0 | 8× | 131,840 | 1 | 8.724 | 8.702 | 66.3 | 0.64 | 908 | 3547 | 7235 | 4220 |

## Recheck

[Controller rows](results-recheck.jsonl) · [Config](recheck.json) · [Plan checks](recheck-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 6 | 656,376 | 656,376 | 656,376 | 0 | 0 | 430,890 | 655,032 |

Maximum driver and database usage were 0.23 and 0.00 CPUs. Client receive and transmit peaked at 101 and 73 Mbit/s over a window. The largest p99 producer delay was 0.0 µs.

All windows passed the listed screening checks.

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 18,274 / 3.02 | 18,759 / 11.64 | 17,992 / 42.45 |
| R3 | 1 | 18,000 / 3.10 | 18,527 / 11.78 | 17,619 / 43.61 |

[Paired comparisons](paired.csv) match each scheduled window to stock on plan and block. Positive changes mean the candidate used more CPU or had higher p99. The kept column requires both windows to pass the screening checks.
