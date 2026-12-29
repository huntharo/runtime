# Web service measurements on x6

See [all windows](windows.csv) for timing phases, per-window delivery, driver usage and trace digests. These tables retain flagged windows. The checks flag incorrect or dropped replies, scheduled delivery below 99%, one-second goodput CV over 3%, connection changes, client CPU over 80%, traffic over 3,125 Mbit/s in one direction and missing or exceeded ENA counters. The link threshold screens against half the lower baseline across the two instance types.

After the service stopped, eight parallel TCP flows measured burst throughput in each direction. These are medians of three samples in Gbit/s. The allowance counters here cover only the link test. They are separate from the counters recorded during the HTTP runs.

| Observer | Toward server | Toward client | Allowance counter increase |
| --- | ---: | ---: | ---: |
| [server](link-server.json) | 12.39 | 12.45 | 81561 |
| [client](link-client.json) | 12.44 | 12.42 | 43098 |

## File

[Controller rows](results-file.jsonl) · [Config](file.json) · [Plan checks](file-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 30 | 23,691,178 | 23,691,178 | 23,691,178 | 0 | 0 | 827,208 | 23,684,458 |
| queued | 30 | 7,964,040 | 7,964,040 | 7,964,040 | 0 | 0 | 228 | 7,963,728 |

Maximum driver and database usage were 2.37 and 0.00 CPUs. Client receive and transmit peaked at 758 and 549 Mbit/s over a window. The largest p99 producer delay was 5.4 µs.

The following window numbers warrant review for the reasons shown in parentheses. 6 (CV), 24 (CV), 47 (CV), 49 (CV), 81 (CV).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 8 | 122,346 / 0.79 | 130,087 / 2.52 | 138,814 / 6.59 |
| #138808 | 8 | 129,368 / 0.71 | 135,276 / 2.32 | 135,689 / 6.79 |
| R5 | 8 | 129,207 / 0.73 | 132,986 / 2.35 | 132,070 / 6.52 |
| R5 spin=0 | 8 | 126,062 / 0.74 | 135,972 / 2.21 | 135,740 / 6.30 |
| Stock spin=0 | 8 | 123,480 / 0.77 | 132,428 / 2.44 | 134,182 / 7.04 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 1× | 18,962 | 2 | 3.502 | 3.401 | 185.0 | — | 140 | 482 | 907 | 0 |
| #138808 | 1× | 18,962 | 2 | 1.909 | 1.833 | 100.9 | — | 144 | 439 | 743 | 0 |
| R5 | 1× | 18,962 | 2 | 1.292 | 1.264 | 68.2 | — | 134 | 474 | 773 | 0 |
| R5 spin=0 | 1× | 18,962 | 2 | 1.320 | 1.271 | 69.7 | — | 140 | 509 | 831 | 0 |
| Stock spin=0 | 1× | 18,962 | 2 | 1.643 | 1.558 | 86.8 | — | 146 | 443 | 777 | 0 |
| Stock | 2× | 37,924 | 2 | 6.220 | 6.105 | 164.3 | — | 144 | 654 | 833 | 0 |
| #138808 | 2× | 37,924 | 2 | 3.730 | 3.711 | 98.5 | — | 144 | 668 | 1025 | 0 |
| R5 | 2× | 37,924 | 2 | 2.764 | 2.707 | 73.0 | — | 158 | 642 | 880 | 1 |
| R5 spin=0 | 2× | 37,924 | 2 | 2.751 | 2.710 | 72.7 | — | 158 | 721 | 897 | 2 |
| Stock spin=0 | 2× | 37,924 | 2 | 3.043 | 2.946 | 80.4 | — | 150 | 595 | 741 | 0 |
| Stock | 4× | 75,848 | 2 | 9.614 | 9.511 | 127.0 | — | 157 | 929 | 1902 | 0 |
| #138808 | 4× | 75,848 | 2 | 6.679 | 6.694 | 88.2 | — | 157 | 1038 | 2183 | 35 |
| R5 | 4× | 75,848 | 2 | 5.633 | 5.582 | 74.4 | — | 169 | 1183 | 2987 | 184 |
| R5 spin=0 | 4× | 75,848 | 2 | 5.534 | 5.614 | 73.1 | — | 170 | 975 | 1940 | 6 |
| Stock spin=0 | 4× | 75,848 | 2 | 5.723 | 5.651 | 75.6 | — | 166 | 1142 | 1972 | 0 |

## Net

[Controller rows](results-net.jsonl) · [Config](net.json) · [Plan checks](net-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 10 | 10,281,584 | 10,281,584 | 10,281,584 | 0 | 0 | 369 | 10,280,304 |
| queued | 30 | 6,910,680 | 6,910,680 | 6,910,680 | 0 | 0 | 279 | 6,910,362 |

Maximum driver and database usage were 2.61 and 2.00 CPUs. Client receive and transmit peaked at 1,075 and 3,801 Mbit/s over a window. The largest p99 producer delay was 10.2 µs.

The following window numbers warrant review for the reasons shown in parentheses. 9 (bandwidth), 18 (bandwidth), 27 (bandwidth), 36 (bandwidth), 45 (bandwidth), 54 (bandwidth), 63 (bandwidth), 72 (bandwidth), 81 (bandwidth), 90 (bandwidth).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | Default | — | 168,052 / 1.90 | — |
| #138808 | Default | — | 183,222 / 1.81 | — |
| R5 | Default | — | 166,877 / 1.92 | — |
| R5 spin=0 | Default | — | 168,407 / 1.95 | — |
| Stock spin=0 | Default | — | 170,133 / 1.94 | — |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 1× | 16,454 | 2 | 3.321 | 3.273 | 202.1 | — | 223 | 467 | 2406 | 41 |
| #138808 | 1× | 16,454 | 2 | 1.785 | 1.778 | 108.7 | — | 234 | 403 | 947 | 0 |
| R5 | 1× | 16,454 | 2 | 1.412 | 1.386 | 86.0 | — | 246 | 469 | 1051 | 0 |
| R5 spin=0 | 1× | 16,454 | 2 | 1.300 | 1.270 | 79.1 | — | 248 | 440 | 1102 | 15 |
| Stock spin=0 | 1× | 16,454 | 2 | 1.489 | 1.425 | 90.6 | — | 236 | 419 | 988 | 0 |
| Stock | 2× | 32,908 | 2 | 5.531 | 5.579 | 168.4 | 3.24 | 242 | 724 | 918 | 0 |
| #138808 | 2× | 32,908 | 2 | 3.543 | 3.555 | 107.8 | 2.99 | 249 | 769 | 943 | 0 |
| R5 | 2× | 32,908 | 2 | 2.517 | 2.593 | 76.6 | — | 265 | 779 | 961 | 0 |
| R5 spin=0 | 2× | 32,908 | 2 | 2.489 | 2.544 | 75.8 | — | 265 | 763 | 963 | 0 |
| Stock spin=0 | 2× | 32,908 | 2 | 2.692 | 2.688 | 81.9 | — | 256 | 749 | 1098 | 0 |
| Stock | 4× | 65,816 | 2 | 8.930 | 9.093 | 135.9 | 1.78 | 279 | 1078 | 2731 | 222 |
| #138808 | 4× | 65,816 | 2 | 6.347 | 6.644 | 96.6 | — | 281 | 1214 | 1945 | 1 |
| R5 | 4× | 65,816 | 2 | 4.922 | 5.248 | 74.9 | — | 302 | 1202 | 2229 | 0 |
| R5 spin=0 | 4× | 65,816 | 2 | 4.867 | 5.207 | 74.1 | — | 303 | 1160 | 2126 | 0 |
| Stock spin=0 | 4× | 65,816 | 2 | 4.799 | 5.036 | 73.0 | — | 297 | 1502 | 2722 | 0 |

[Paired comparisons](paired.csv) match each scheduled window to stock on plan and block. Positive changes mean the candidate used more CPU or had higher p99. The kept column requires both windows to pass the screening checks.
