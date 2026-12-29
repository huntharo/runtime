# Web service measurements on a2

See [all windows](windows.csv) for timing phases, per-window delivery, driver usage and trace digests. These tables retain flagged windows. The checks flag incorrect or dropped replies, scheduled delivery below 99%, one-second goodput CV over 3%, connection changes, client CPU over 80%, traffic over 3,125 Mbit/s in one direction and missing or exceeded ENA counters. The link threshold screens against half the lower baseline across the two instance types.

After the service stopped, eight parallel TCP flows measured burst throughput in each direction. These are medians of three samples in Gbit/s. The allowance counters here cover only the link test. They are separate from the counters recorded during the HTTP runs.

| Observer | Toward server | Toward client | Allowance counter increase |
| --- | ---: | ---: | ---: |
| [server](link-server.json) | 14.91 | 14.95 | 50405 |
| [client](link-client.json) | 14.96 | 14.92 | 44011 |

## File

[Controller rows](results-file.jsonl) · [Config](file.json) · [Plan checks](file-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 44 | 23,439,033 | 23,439,033 | 23,439,033 | 0 | 0 | 2,566,410 | 23,427,835 |
| queued | 84 | 22,893,136 | 22,893,136 | 22,893,136 | 0 | 0 | 9,548 | 22,892,367 |

Maximum driver and database usage were 2.71 and 0.00 CPUs. Client receive and transmit peaked at 858 and 624 Mbit/s over a window. The largest p99 producer delay was 7.5 µs.

All windows passed the listed screening checks.

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 12,734 / 4.57 | 12,978 / 17.50 | 10,980 / 61.58 |
| R3 | 1 | 12,593 / 4.17 | 12,792 / 17.39 | 10,868 / 66.44 |
| Stock | 2 | 22,865 / 3.30 | 22,794 / 9.73 | 22,176 / 31.15 |
| R3 | 2 | 21,404 / 3.40 | 22,461 / 9.39 | 20,584 / 31.52 |
| Stock | 4 | 41,777 / 1.65 | 45,211 / 5.21 | 44,737 / 16.60 |
| R3 | 4 | 41,754 / 1.86 | 45,379 / 4.72 | 44,398 / 16.53 |
| Stock | 8 | 76,214 / 1.15 | 81,828 / 3.64 | 82,169 / 9.80 |
| R3 | 8 | 76,933 / 1.15 | 80,913 / 3.73 | 84,489 / 9.66 |
| Stock | 16 | 119,422 / 1.21 | 144,854 / 2.94 | 157,014 / 6.45 |
| R3 | 16 | 127,650 / 1.21 | 149,040 / 2.82 | 159,159 / 6.05 |
| Stock | Default | — | 143,355 / 2.97 | 151,822 / 6.46 |
| #138808 | Default | — | 149,216 / 2.75 | 158,272 / 6.05 |
| #139674 on | Default | — | 147,523 / 2.76 | 153,820 / 8.01 |
| R3 | Default | — | 147,194 / 2.70 | 151,389 / 6.17 |
| R3 on stock | Default | — | 143,847 / 2.92 | 157,928 / 5.98 |
| R3 spin=0 | Default | — | 146,420 / 2.78 | 153,275 / 6.14 |
| Stock spin=0 | Default | — | 143,059 / 2.95 | 149,349 / 6.78 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 3,244 | 2 | 1.008 | 0.995 | 311.1 | — | 174 | 211 | 1119 | 15 |
| #138808 | 0.25× | 3,244 | 2 | 0.567 | 0.554 | 175.0 | — | 182 | 216 | 802 | 0 |
| #139674 on | 0.25× | 3,244 | 2 | 0.864 | 0.846 | 266.7 | — | 178 | 215 | 881 | 0 |
| R3 | 0.25× | 3,244 | 2 | 0.387 | 0.386 | 119.4 | — | 156 | 195 | 860 | 0 |
| R3 on stock | 0.25× | 3,244 | 2 | 0.491 | 0.484 | 151.5 | — | 156 | 193 | 846 | 3 |
| R3 spin=0 | 0.25× | 3,244 | 2 | 0.367 | 0.361 | 113.4 | — | 158 | 193 | 758 | 0 |
| Stock spin=0 | 0.25× | 3,244 | 2 | 0.548 | 0.519 | 169.1 | — | 189 | 223 | 820 | 0 |
| Stock | 0.5× | 6,489 | 2 | 1.953 | 1.922 | 301.3 | — | 168 | 230 | 855 | 0 |
| #138808 | 0.5× | 6,489 | 2 | 1.106 | 1.040 | 170.7 | — | 175 | 233 | 802 | 0 |
| #139674 on | 0.5× | 6,489 | 2 | 1.639 | 1.606 | 252.9 | — | 169 | 230 | 840 | 0 |
| R3 | 0.5× | 6,489 | 2 | 0.738 | 0.716 | 114.0 | — | 149 | 198 | 868 | 0 |
| R3 on stock | 0.5× | 6,489 | 2 | 0.948 | 0.907 | 146.2 | — | 148 | 195 | 825 | 1 |
| R3 spin=0 | 0.5× | 6,489 | 2 | 0.710 | 0.690 | 109.5 | — | 151 | 200 | 863 | 4 |
| Stock spin=0 | 0.5× | 6,489 | 2 | 1.054 | 0.981 | 162.7 | — | 182 | 255 | 786 | 0 |
| Stock | 1× | 12,978 | 2 | 3.058 | 2.965 | 236.0 | — | 154 | 743 | 1087 | 0 |
| #138808 | 1× | 12,978 | 2 | 2.128 | 2.050 | 164.2 | — | 165 | 635 | 881 | 0 |
| #139674 on | 1× | 12,978 | 2 | 2.718 | 2.716 | 209.7 | — | 158 | 631 | 1008 | 3 |
| R3 | 1× | 12,978 | 2 | 1.470 | 1.422 | 113.4 | — | 177 | 628 | 874 | 0 |
| R3 on stock | 1× | 12,978 | 2 | 1.597 | 1.490 | 123.2 | — | 166 | 540 | 808 | 0 |
| R3 spin=0 | 1× | 12,978 | 2 | 1.419 | 1.384 | 109.5 | — | 181 | 698 | 899 | 0 |
| Stock spin=0 | 1× | 12,978 | 2 | 1.860 | 1.770 | 143.5 | — | 170 | 962 | 1223 | 0 |
| Stock | 2× | 25,956 | 2 | 5.674 | 5.582 | 218.9 | — | 151 | 932 | 1140 | 0 |
| #138808 | 2× | 25,956 | 2 | 3.976 | 3.932 | 153.4 | 2.82 | 156 | 868 | 1208 | 26 |
| #139674 on | 2× | 25,956 | 2 | 4.910 | 4.817 | 189.4 | 2.44 | 151 | 892 | 1027 | 0 |
| R3 | 2× | 25,956 | 2 | 3.087 | 3.024 | 119.1 | 2.27 | 176 | 927 | 1157 | 14 |
| R3 on stock | 2× | 25,956 | 2 | 3.595 | 3.538 | 138.6 | — | 170 | 815 | 944 | 0 |
| R3 spin=0 | 2× | 25,956 | 2 | 3.003 | 2.963 | 115.8 | — | 177 | 965 | 1227 | 0 |
| Stock spin=0 | 2× | 25,956 | 2 | 3.466 | 3.346 | 133.7 | 3.85 | 169 | 1042 | 1274 | 0 |
| Stock | 4× | 51,912 | 2 | 9.256 | 9.123 | 178.5 | — | 160 | 904 | 1108 | 0 |
| #138808 | 4× | 51,912 | 2 | 6.851 | 6.779 | 132.1 | — | 160 | 987 | 1356 | 0 |
| #139674 on | 4× | 51,912 | 2 | 8.512 | 8.358 | 164.2 | — | 163 | 1045 | 2362 | 306 |
| R3 | 4× | 51,912 | 2 | 6.389 | 6.333 | 123.2 | — | 177 | 1217 | 2475 | 20 |
| R3 on stock | 4× | 51,912 | 2 | 6.950 | 6.861 | 134.0 | 1.47 | 173 | 1124 | 1497 | 1 |
| R3 spin=0 | 4× | 51,912 | 2 | 6.021 | 5.943 | 116.1 | — | 183 | 1143 | 1847 | 2 |
| Stock spin=0 | 4× | 51,912 | 2 | 6.327 | 6.187 | 122.0 | — | 176 | 1136 | 1920 | 32 |
| Stock | 8× | 103,824 | 2 | 12.291 | 12.198 | 118.5 | — | 203 | 2600 | 4909 | 1663 |
| #138808 | 8× | 103,824 | 2 | 11.963 | 11.875 | 115.4 | 0.81 | 193 | 2348 | 4830 | 1712 |
| #139674 on | 8× | 103,824 | 2 | 12.241 | 12.140 | 118.0 | 0.82 | 203 | 2333 | 5750 | 1807 |
| R3 | 8× | 103,824 | 2 | 11.746 | 11.639 | 113.3 | — | 212 | 2188 | 3394 | 197 |
| R3 on stock | 8× | 103,824 | 2 | 12.021 | 11.860 | 115.9 | — | 230 | 2707 | 3760 | 76 |
| R3 spin=0 | 8× | 103,824 | 2 | 11.266 | 11.033 | 108.6 | — | 234 | 2536 | 6106 | 2547 |
| Stock spin=0 | 8× | 103,824 | 2 | 11.209 | 10.912 | 108.1 | 0.83 | 228 | 2558 | 4476 | 1119 |

## Net

[Controller rows](results-net.jsonl) · [Config](net.json) · [Plan checks](net-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 26 | 18,069,410 | 18,069,410 | 18,069,410 | 0 | 0 | 606,171 | 18,062,242 |
| queued | 42 | 10,443,720 | 10,443,720 | 10,443,720 | 0 | 0 | 972 | 10,443,282 |

Maximum driver and database usage were 2.90 and 1.52 CPUs. Client receive and transmit peaked at 960 and 3,395 Mbit/s over a window. The largest p99 producer delay was 11.5 µs.

The following window numbers warrant review for the reasons shown in parentheses. 38 (bandwidth), 45 (bandwidth), 46 (bandwidth), 58 (bandwidth), 59 (bandwidth), 72 (bandwidth), 84 (bandwidth), 85 (bandwidth), 98 (bandwidth), 111 (bandwidth), 124 (bandwidth), 137 (bandwidth).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 11,628 / 4.46 | 11,842 / 16.29 | 9,843 / 65.16 |
| R3 | 1 | 10,988 / 4.54 | 11,107 / 17.07 | 9,256 / 68.86 |
| Stock | 16 | 106,350 / 1.09 | 150,970 / 2.41 | 159,198 / 5.64 |
| R3 | 16 | 99,657 / 1.04 | 147,997 / 2.55 | 156,244 / 5.77 |
| Stock | Default | — | 146,529 / 2.35 | 154,769 / 5.84 |
| #138808 | Default | — | 154,984 / 2.21 | 155,950 / 5.95 |
| #139674 on | Default | — | 141,983 / 2.44 | 152,899 / 6.58 |
| R3 | Default | — | 151,378 / 2.38 | 163,610 / 5.42 |
| R3 on stock | Default | — | 144,934 / 2.53 | 158,673 / 5.56 |
| R3 spin=0 | Default | — | 141,925 / 2.75 | 157,650 / 5.61 |
| Stock spin=0 | Default | — | 145,082 / 2.49 | 154,927 / 5.91 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 2,960 | 1 | 1.195 | 1.191 | 404.2 | — | 222 | 267 | 677 | 0 |
| #138808 | 0.25× | 2,960 | 1 | 0.504 | 0.507 | 170.5 | — | 232 | 275 | 567 | 0 |
| #139674 on | 0.25× | 2,960 | 1 | 1.131 | 1.131 | 382.6 | 6.89 | 226 | 269 | 981 | 0 |
| R3 | 0.25× | 2,960 | 1 | 0.366 | 0.377 | 123.8 | 4.36 | 205 | 251 | 1191 | 0 |
| R3 on stock | 0.25× | 2,960 | 1 | 0.559 | 0.553 | 189.1 | — | 208 | 252 | 825 | 0 |
| R3 spin=0 | 0.25× | 2,960 | 1 | 0.343 | 0.355 | 116.0 | — | 211 | 258 | 809 | 0 |
| Stock spin=0 | 0.25× | 2,960 | 1 | 0.514 | 0.509 | 173.9 | — | 242 | 282 | 745 | 0 |
| Stock | 0.5× | 5,920 | 1 | 2.085 | 2.085 | 352.6 | — | 210 | 273 | 982 | 0 |
| #138808 | 0.5× | 5,920 | 1 | 1.019 | 1.042 | 172.3 | — | 223 | 279 | 1101 | 0 |
| #139674 on | 0.5× | 5,920 | 1 | 1.964 | 1.964 | 332.2 | — | 210 | 274 | 995 | 0 |
| R3 | 0.5× | 5,920 | 1 | 0.682 | 0.702 | 115.3 | — | 201 | 282 | 1098 | 0 |
| R3 on stock | 0.5× | 5,920 | 1 | 1.037 | 1.051 | 175.4 | — | 202 | 279 | 940 | 0 |
| R3 spin=0 | 0.5× | 5,920 | 1 | 0.650 | 0.673 | 109.9 | — | 207 | 288 | 856 | 0 |
| Stock spin=0 | 0.5× | 5,920 | 1 | 0.958 | 0.959 | 162.0 | — | 233 | 291 | 968 | 8 |
| Stock | 1× | 11,841 | 1 | 3.248 | 3.205 | 274.6 | — | 200 | 322 | 979 | 11 |
| #138808 | 1× | 11,841 | 1 | 1.965 | 1.918 | 166.2 | — | 220 | 329 | 955 | 0 |
| #139674 on | 1× | 11,841 | 1 | 3.106 | 3.054 | 262.6 | — | 203 | 318 | 888 | 20 |
| R3 | 1× | 11,841 | 1 | 1.431 | 1.431 | 121.0 | — | 222 | 347 | 966 | 0 |
| R3 on stock | 1× | 11,841 | 1 | 1.777 | 1.758 | 150.3 | — | 219 | 353 | 964 | 0 |
| R3 spin=0 | 1× | 11,841 | 1 | 1.343 | 1.341 | 113.5 | 3.74 | 227 | 384 | 1139 | 0 |
| Stock spin=0 | 1× | 11,841 | 1 | 1.695 | 1.622 | 143.3 | — | 227 | 385 | 945 | 0 |
| Stock | 2× | 23,682 | 1 | 5.104 | 5.046 | 215.8 | 3.64 | 213 | 1390 | 1600 | 0 |
| #138808 | 2× | 23,682 | 1 | 3.662 | 3.654 | 154.8 | 3.31 | 222 | 972 | 2098 | 37 |
| #139674 on | 2× | 23,682 | 1 | 5.025 | 4.994 | 212.4 | 3.50 | 216 | 913 | 1070 | 14 |
| R3 | 2× | 23,682 | 1 | 2.763 | 2.808 | 116.8 | — | 246 | 1006 | 1212 | 0 |
| R3 on stock | 2× | 23,682 | 1 | 3.581 | 3.591 | 151.4 | 2.74 | 240 | 906 | 1048 | 0 |
| R3 spin=0 | 2× | 23,682 | 1 | 2.614 | 2.638 | 110.5 | 3.23 | 249 | 821 | 1028 | 0 |
| Stock spin=0 | 2× | 23,682 | 1 | 3.080 | 3.041 | 130.2 | 4.62 | 238 | 1132 | 1501 | 0 |
| Stock | 4× | 47,364 | 1 | 8.421 | 8.340 | 178.0 | — | 247 | 1078 | 1355 | 0 |
| #138808 | 4× | 47,364 | 1 | 6.487 | 6.547 | 137.1 | 1.87 | 252 | 1136 | 1366 | 0 |
| #139674 on | 4× | 47,364 | 1 | 8.564 | 8.482 | 181.0 | 2.29 | 249 | 1205 | 2123 | 0 |
| R3 | 4× | 47,364 | 1 | 5.254 | 5.349 | 111.1 | 2.20 | 282 | 1096 | 1368 | 83 |
| R3 on stock | 4× | 47,364 | 1 | 6.693 | 6.711 | 141.5 | 1.98 | 270 | 1149 | 1430 | 0 |
| R3 spin=0 | 4× | 47,364 | 1 | 5.072 | 5.127 | 107.2 | — | 286 | 1412 | 1772 | 0 |
| Stock spin=0 | 4× | 47,364 | 1 | 5.459 | 5.501 | 115.4 | — | 271 | 1071 | 1377 | 2 |
| Stock | 8× | 94,728 | 1 | 11.527 | 11.390 | 121.8 | — | 298 | 1861 | 3521 | 125 |
| #138808 | 8× | 94,728 | 1 | 11.352 | 11.368 | 120.0 | — | 292 | 1908 | 3479 | 210 |
| #139674 on | 8× | 94,728 | 1 | 11.663 | 11.555 | 123.3 | — | 305 | 1794 | 2914 | 221 |
| R3 | 8× | 94,728 | 1 | 10.101 | 10.138 | 106.8 | 1.09 | 320 | 1676 | 2917 | 191 |
| R3 on stock | 8× | 94,728 | 1 | 11.280 | 11.093 | 119.2 | 0.98 | 320 | 2148 | 3175 | 42 |
| R3 spin=0 | 8× | 94,728 | 1 | 9.345 | 9.161 | 98.8 | 1.08 | 373 | 2328 | 3383 | 4 |
| Stock spin=0 | 8× | 94,728 | 1 | 9.395 | 9.083 | 99.3 | 1.13 | 373 | 2182 | 3137 | 4 |

## Recheck

[Controller rows](results-recheck.jsonl) · [Config](recheck.json) · [Plan checks](recheck-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 6 | 437,239 | 437,239 | 437,239 | 0 | 0 | 282,318 | 435,895 |

Maximum driver and database usage were 0.14 and 0.00 CPUs. Client receive and transmit peaked at 71 and 51 Mbit/s over a window. The largest p99 producer delay was 0.0 µs.

All windows passed the listed screening checks.

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 12,838 / 4.55 | 13,214 / 17.26 | 11,190 / 60.19 |
| R3 | 1 | 12,312 / 4.38 | 12,611 / 17.07 | 10,484 / 65.61 |

[Paired comparisons](paired.csv) match each scheduled window to stock on plan and block. Positive changes mean the candidate used more CPU or had higher p99. The kept column requires both windows to pass the screening checks.
