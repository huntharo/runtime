# Web service measurements on a6

See [all windows](windows.csv) for timing phases, per-window delivery, driver usage and trace digests. These tables retain flagged windows. The checks flag incorrect or dropped replies, scheduled delivery below 99%, one-second goodput CV over 3%, connection changes, client CPU over 80%, traffic over 3,125 Mbit/s in one direction and missing or exceeded ENA counters. The link threshold screens against half the lower baseline across the two instance types.

After the service stopped, eight parallel TCP flows measured burst throughput in each direction. These are medians of three samples in Gbit/s. The allowance counters here cover only the link test. They are separate from the counters recorded during the HTTP runs.

| Observer | Toward server | Toward client | Allowance counter increase |
| --- | ---: | ---: | ---: |
| [server](link-server.json) | 14.91 | 14.96 | 66716 |
| [client](link-client.json) | 14.96 | 14.91 | 75090 |

## File

[Controller rows](results-file.jsonl) · [Config](file.json) · [Plan checks](file-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 30 | 14,721,460 | 14,721,460 | 14,721,460 | 0 | 0 | 3,811,724 | 14,714,740 |
| queued | 30 | 5,312,160 | 5,312,160 | 5,312,160 | 0 | 0 | 0 | 5,311,908 |

Maximum driver and database usage were 1.95 and 0.00 CPUs. Client receive and transmit peaked at 485 and 351 Mbit/s over a window. The largest p99 producer delay was 4.5 µs.

All windows passed the listed screening checks.

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 8 | 78,184 / 1.12 | 84,682 / 3.71 | 85,993 / 9.71 |
| #138808 | 8 | 76,529 / 1.14 | 81,932 / 3.77 | 85,494 / 9.87 |
| R5 | 8 | 74,800 / 1.24 | 83,290 / 3.94 | 86,587 / 10.20 |
| R5 spin=0 | 8 | 75,707 / 1.19 | 81,010 / 3.94 | 87,066 / 9.97 |
| Stock spin=0 | 8 | 75,705 / 1.17 | 83,773 / 3.74 | 85,477 / 10.10 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 1× | 12,648 | 2 | 2.933 | 2.877 | 232.2 | 4.38 | 173 | 346 | 901 | 0 |
| #138808 | 1× | 12,648 | 2 | 2.109 | 2.054 | 167.0 | 4.46 | 184 | 393 | 940 | 0 |
| R5 | 1× | 12,648 | 2 | 1.298 | 1.269 | 102.8 | — | 183 | 340 | 860 | 0 |
| R5 spin=0 | 1× | 12,648 | 2 | 1.333 | 1.325 | 105.6 | 2.38 | 189 | 385 | 965 | 0 |
| Stock spin=0 | 1× | 12,648 | 2 | 1.760 | 1.691 | 139.4 | 5.06 | 185 | 328 | 866 | 0 |
| Stock | 2× | 25,296 | 2 | 5.558 | 5.517 | 220.1 | — | 168 | 796 | 937 | 0 |
| #138808 | 2× | 25,296 | 2 | 3.968 | 3.931 | 157.1 | 2.76 | 175 | 887 | 1049 | 0 |
| R5 | 2× | 25,296 | 2 | 2.887 | 2.902 | 114.3 | — | 195 | 855 | 996 | 0 |
| R5 spin=0 | 2× | 25,296 | 2 | 2.897 | 2.913 | 114.7 | — | 194 | 893 | 1033 | 0 |
| Stock spin=0 | 2× | 25,296 | 2 | 3.394 | 3.353 | 134.4 | — | 186 | 1006 | 1144 | 0 |
| Stock | 4× | 50,592 | 2 | 8.988 | 8.956 | 177.9 | — | 175 | 1023 | 1324 | 0 |
| #138808 | 4× | 50,592 | 2 | 6.832 | 6.861 | 135.3 | — | 179 | 1022 | 1473 | 0 |
| R5 | 4× | 50,592 | 2 | 5.858 | 5.929 | 116.0 | — | 199 | 1263 | 1807 | 0 |
| R5 spin=0 | 4× | 50,592 | 2 | 5.800 | 5.861 | 114.8 | — | 197 | 1256 | 2013 | 0 |
| Stock spin=0 | 4× | 50,592 | 2 | 6.066 | 6.066 | 120.1 | — | 193 | 947 | 1303 | 0 |

## Net

[Controller rows](results-net.jsonl) · [Config](net.json) · [Plan checks](net-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 10 | 8,814,784 | 8,814,784 | 8,814,784 | 0 | 0 | 5,916 | 8,813,504 |
| queued | 30 | 4,926,600 | 4,926,600 | 4,926,600 | 0 | 0 | 120 | 4,926,346 |

Maximum driver and database usage were 2.05 and 1.32 CPUs. Client receive and transmit peaked at 892 and 3,157 Mbit/s over a window. The largest p99 producer delay was 6.6 µs.

The following window numbers warrant review for the reasons shown in parentheses. 45 (bandwidth), 81 (bandwidth).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | Default | — | 146,147 / 2.44 | — |
| #138808 | Default | — | 148,361 / 2.39 | — |
| R5 | Default | — | 144,980 / 2.51 | — |
| R5 spin=0 | Default | — | 147,512 / 2.41 | — |
| Stock spin=0 | Default | — | 147,460 / 2.49 | — |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 1× | 11,730 | 2 | 3.203 | 3.192 | 273.5 | — | 232 | 326 | 1018 | 0 |
| #138808 | 1× | 11,730 | 2 | 1.990 | 1.960 | 169.9 | — | 253 | 338 | 1138 | 0 |
| R5 | 1× | 11,730 | 2 | 1.476 | 1.481 | 126.0 | — | 257 | 356 | 1111 | 0 |
| R5 spin=0 | 1× | 11,730 | 2 | 1.414 | 1.387 | 120.8 | — | 257 | 350 | 1141 | 0 |
| Stock spin=0 | 1× | 11,730 | 2 | 1.648 | 1.599 | 140.7 | — | 259 | 344 | 1026 | 0 |
| Stock | 2× | 23,460 | 2 | 5.079 | 5.099 | 216.9 | — | 243 | 784 | 1067 | 0 |
| #138808 | 2× | 23,460 | 2 | 3.664 | 3.717 | 156.4 | — | 255 | 862 | 1146 | 0 |
| R5 | 2× | 23,460 | 2 | 2.753 | 2.839 | 117.6 | — | 281 | 871 | 1116 | 0 |
| R5 spin=0 | 2× | 23,460 | 2 | 2.734 | 2.777 | 116.7 | — | 280 | 856 | 1087 | 0 |
| Stock spin=0 | 2× | 23,460 | 2 | 2.971 | 3.119 | 126.9 | — | 270 | 892 | 1152 | 0 |
| Stock | 4× | 46,920 | 2 | 8.364 | 8.457 | 178.6 | — | 282 | 1097 | 1383 | 0 |
| #138808 | 4× | 46,920 | 2 | 6.445 | 6.617 | 137.6 | — | 281 | 1179 | 2275 | 120 |
| R5 | 4× | 46,920 | 2 | 5.182 | 5.403 | 110.6 | — | 312 | 1198 | 1478 | 0 |
| R5 spin=0 | 4× | 46,920 | 2 | 5.157 | 5.300 | 110.1 | — | 314 | 1128 | 1363 | 0 |
| Stock spin=0 | 4× | 46,920 | 2 | 5.270 | 5.427 | 112.5 | — | 305 | 1123 | 1369 | 0 |

[Paired comparisons](paired.csv) match each scheduled window to stock on plan and block. Positive changes mean the candidate used more CPU or had higher p99. The kept column requires both windows to pass the screening checks.
