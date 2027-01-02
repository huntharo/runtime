# Web service measurements on x7

See [all windows](windows.csv) for timing phases, per-window delivery, driver usage and trace digests. These tables retain flagged windows. The checks flag incorrect or dropped replies, scheduled delivery below 99%, one-second goodput CV over 3%, connection changes, client CPU over 80%, traffic over 3,125 Mbit/s in one direction and missing or exceeded ENA counters. The link threshold screens against half the lower baseline across the two instance types.

After the service stopped, eight parallel TCP flows measured burst throughput in each direction. These are medians of three samples in Gbit/s. The allowance counters here cover only the link test. They are separate from the counters recorded during the HTTP runs.

| Observer | Toward server | Toward client | Allowance counter increase |
| --- | ---: | ---: | ---: |
| [server](link-server.json) | 12.42 | 12.45 | 47063 |
| [client](link-client.json) | 12.45 | 12.42 | 76891 |

## File

[Controller rows](results-file.jsonl) · [Config](file.json) · [Plan checks](file-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 16 | 19,016,286 | 19,016,286 | 19,016,286 | 0 | 0 | 81,971 | 19,011,166 |
| queued | 48 | 14,335,248 | 14,335,248 | 14,335,248 | 0 | 0 | 32,176 | 14,333,950 |

Maximum driver and database usage were 3.18 and 0.00 CPUs. Client receive and transmit peaked at 1,171 and 852 Mbit/s over a window. The largest p99 producer delay was 6.6 µs.

The following window numbers warrant review for the reasons shown in parentheses. 90 (CV).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | Default | — | 179,067 / 2.27 | 201,410 / 5.10 |
| #138808 | Default | — | 195,509 / 2.01 | 209,804 / 4.88 |
| R5 | Default | — | 185,456 / 2.20 | 211,002 / 4.81 |
| R5 on stock | Default | — | 188,162 / 2.19 | 213,852 / 4.63 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 4,740 | 2 | 1.114 | 1.110 | 235.4 | — | 167 | 216 | 923 | 0 |
| #138808 | 0.25× | 4,740 | 2 | 0.546 | 0.529 | 115.5 | — | 164 | 208 | 817 | 0 |
| R5 | 0.25× | 4,740 | 2 | 0.373 | 0.378 | 78.9 | — | 155 | 204 | 889 | 0 |
| R5 on stock | 0.25× | 4,740 | 2 | 0.534 | 0.551 | 112.8 | — | 155 | 202 | 894 | 0 |
| Stock | 0.5× | 9,481 | 2 | 2.109 | 2.034 | 222.9 | — | 155 | 255 | 755 | 0 |
| #138808 | 0.5× | 9,481 | 2 | 0.972 | 0.859 | 102.8 | — | 154 | 270 | 759 | 0 |
| R5 | 0.5× | 9,481 | 2 | 0.685 | 0.699 | 72.4 | — | 146 | 211 | 847 | 0 |
| R5 on stock | 0.5× | 9,481 | 2 | 1.005 | 0.969 | 106.2 | — | 146 | 242 | 790 | 0 |
| Stock | 1× | 18,962 | 2 | 3.447 | 3.413 | 182.1 | — | 147 | 532 | 667 | 0 |
| #138808 | 1× | 18,962 | 2 | 1.905 | 1.808 | 100.7 | — | 147 | 524 | 651 | 0 |
| R5 | 1× | 18,962 | 2 | 1.272 | 1.307 | 67.2 | — | 136 | 505 | 694 | 0 |
| R5 on stock | 1× | 18,962 | 2 | 1.323 | 1.312 | 69.9 | — | 137 | 584 | 716 | 0 |
| Stock | 2× | 37,924 | 2 | 6.252 | 6.132 | 165.1 | 2.87 | 150 | 739 | 1078 | 0 |
| #138808 | 2× | 37,924 | 2 | 3.773 | 3.696 | 99.7 | 2.55 | 146 | 759 | 884 | 0 |
| R5 | 2× | 37,924 | 2 | 2.719 | 2.825 | 71.8 | — | 159 | 613 | 738 | 0 |
| R5 on stock | 2× | 37,924 | 2 | 2.595 | 2.617 | 68.5 | 1.79 | 159 | 739 | 940 | 0 |
| Stock | 4× | 75,848 | 2 | 9.868 | 9.718 | 130.3 | — | 166 | 1021 | 1881 | 4 |
| #138808 | 4× | 75,848 | 2 | 6.755 | 6.745 | 89.2 | 1.26 | 162 | 997 | 3812 | 384 |
| R5 | 4× | 75,848 | 2 | 5.293 | 5.473 | 69.9 | 1.67 | 168 | 803 | 1490 | 0 |
| R5 on stock | 4× | 75,848 | 2 | 5.427 | 5.541 | 71.7 | 1.43 | 170 | 990 | 1897 | 15 |
| Stock | 8× | 151,696 | 2 | 11.692 | 11.524 | 77.2 | 0.33 | 604 | 4883 | 10087 | 19272 |
| #138808 | 8× | 151,696 | 2 | 11.267 | 11.240 | 74.4 | 0.48 | 211 | 2922 | 7472 | 6900 |
| R5 | 8× | 151,696 | 2 | 10.386 | 10.195 | 68.6 | 0.52 | 306 | 2498 | 4438 | 1219 |
| R5 on stock | 8× | 151,696 | 2 | 10.302 | 10.078 | 68.0 | 0.48 | 316 | 2784 | 5931 | 4382 |

## Net

[Controller rows](results-net.jsonl) · [Config](net.json) · [Plan checks](net-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 16 | 17,501,290 | 17,501,290 | 17,501,290 | 0 | 0 | 87,701 | 17,496,170 |
| queued | 48 | 12,439,200 | 12,439,200 | 12,439,200 | 0 | 0 | 12,101 | 12,438,462 |

Maximum driver and database usage were 3.26 and 2.25 CPUs. Client receive and transmit peaked at 1,169 and 4,135 Mbit/s over a window. The largest p99 producer delay was 16.3 µs.

The following window numbers warrant review for the reasons shown in parentheses. 12 (bandwidth), 13 (bandwidth), 25 (bandwidth), 26 (bandwidth), 38 (bandwidth), 39 (bandwidth), 51 (bandwidth), 52 (bandwidth), 64 (bandwidth), 65 (CV, bandwidth), 77 (bandwidth), 78 (CV, bandwidth), 90 (bandwidth), 91 (bandwidth), 103 (bandwidth), 104 (bandwidth).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | Default | — | 167,531 / 1.92 | 183,901 / 5.60 |
| #138808 | Default | — | 183,351 / 1.75 | 194,457 / 4.80 |
| R5 | Default | — | 170,764 / 1.91 | 198,459 / 4.62 |
| R5 on stock | Default | — | 169,256 / 1.92 | 190,296 / 4.92 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 4,113 | 2 | 1.155 | 1.188 | 281.2 | 7.93 | 237 | 291 | 1004 | 0 |
| #138808 | 0.25× | 4,113 | 2 | 0.432 | 0.418 | 105.3 | — | 242 | 304 | 925 | 0 |
| R5 | 0.25× | 4,113 | 2 | 0.350 | 0.342 | 85.4 | 4.25 | 237 | 295 | 1001 | 0 |
| R5 on stock | 0.25× | 4,113 | 2 | 0.618 | 0.643 | 150.5 | — | 232 | 282 | 917 | 0 |
| Stock | 0.5× | 8,227 | 2 | 1.911 | 1.901 | 232.7 | — | 240 | 307 | 984 | 0 |
| #138808 | 0.5× | 8,227 | 2 | 0.913 | 0.818 | 111.2 | — | 257 | 337 | 1004 | 0 |
| R5 | 0.5× | 8,227 | 2 | 0.748 | 0.696 | 91.1 | — | 263 | 331 | 959 | 0 |
| R5 on stock | 0.5× | 8,227 | 2 | 0.978 | 0.936 | 119.1 | — | 254 | 330 | 1078 | 0 |
| Stock | 1× | 16,454 | 2 | 3.302 | 3.295 | 201.0 | — | 228 | 425 | 904 | 0 |
| #138808 | 1× | 16,454 | 2 | 1.790 | 1.695 | 109.0 | — | 239 | 597 | 1105 | 0 |
| R5 | 1× | 16,454 | 2 | 1.407 | 1.390 | 85.7 | — | 252 | 519 | 880 | 0 |
| R5 on stock | 1× | 16,454 | 2 | 1.455 | 1.450 | 88.6 | — | 240 | 501 | 1111 | 0 |
| Stock | 2× | 32,908 | 2 | 5.506 | 5.523 | 167.6 | — | 247 | 764 | 884 | 0 |
| #138808 | 2× | 32,908 | 2 | 3.506 | 3.526 | 106.7 | — | 255 | 763 | 885 | 0 |
| R5 | 2× | 32,908 | 2 | 2.532 | 2.601 | 77.1 | 3.04 | 272 | 811 | 971 | 0 |
| R5 on stock | 2× | 32,908 | 2 | 2.399 | 2.458 | 73.0 | — | 264 | 740 | 931 | 0 |
| Stock | 4× | 65,816 | 2 | 8.950 | 8.982 | 136.2 | 1.79 | 284 | 940 | 2152 | 288 |
| #138808 | 4× | 65,816 | 2 | 6.380 | 6.770 | 97.1 | — | 282 | 1074 | 1938 | 31 |
| R5 | 4× | 65,816 | 2 | 4.883 | 5.252 | 74.3 | 2.14 | 302 | 1159 | 2288 | 0 |
| R5 on stock | 4× | 65,816 | 2 | 4.671 | 5.077 | 71.1 | 2.09 | 300 | 1229 | 2036 | 0 |
| Stock | 8× | 131,632 | 2 | 10.279 | 10.690 | 78.2 | 0.49 | 446 | 3225 | 5668 | 5035 |
| #138808 | 8× | 131,632 | 2 | 10.944 | 11.165 | 83.3 | 0.58 | 332 | 1799 | 3570 | 863 |
| R5 | 8× | 131,632 | 2 | 8.751 | 8.704 | 66.6 | — | 554 | 2640 | 3806 | 347 |
| R5 on stock | 8× | 131,632 | 2 | 8.901 | 8.910 | 67.7 | 0.59 | 577 | 3251 | 6301 | 5537 |

[Paired comparisons](paired.csv) match each scheduled window to stock on plan and block. Positive changes mean the candidate used more CPU or had higher p99. The kept column requires both windows to pass the screening checks.
