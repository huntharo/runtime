# Web service measurements on a7

See [all windows](windows.csv) for timing phases, per-window delivery, driver usage and trace digests. These tables retain flagged windows. The checks flag incorrect or dropped replies, scheduled delivery below 99%, one-second goodput CV over 3%, connection changes, client CPU over 80%, traffic over 3,125 Mbit/s in one direction and missing or exceeded ENA counters. The link threshold screens against half the lower baseline across the two instance types.

After the service stopped, eight parallel TCP flows measured burst throughput in each direction. These are medians of three samples in Gbit/s. The allowance counters here cover only the link test. They are separate from the counters recorded during the HTTP runs.

| Observer | Toward server | Toward client | Allowance counter increase |
| --- | ---: | ---: | ---: |
| [server](link-server.json) | 14.91 | 14.95 | 45619 |
| [client](link-client.json) | 14.95 | 14.90 | 88112 |

## File

[Controller rows](results-file.jsonl) · [Config](file.json) · [Plan checks](file-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 16 | 14,649,517 | 14,649,517 | 14,649,517 | 0 | 0 | 319,814 | 14,644,399 |
| queued | 48 | 9,561,888 | 9,561,888 | 9,561,888 | 0 | 0 | 2,614 | 9,561,325 |

Maximum driver and database usage were 2.63 and 0.00 CPUs. Client receive and transmit peaked at 880 and 641 Mbit/s over a window. The largest p99 producer delay was 8.1 µs.

All windows passed the listed screening checks.

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | Default | — | 144,205 / 2.89 | 156,214 / 6.14 |
| #138808 | Default | — | 145,614 / 2.83 | 157,382 / 6.10 |
| R5 | Default | — | 147,703 / 2.81 | 157,554 / 6.00 |
| R5 on stock | Default | — | 149,437 / 2.91 | 162,258 / 5.77 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 3,162 | 2 | 0.998 | 0.984 | 316.1 | — | 170 | 201 | 815 | 0 |
| #138808 | 0.25× | 3,162 | 2 | 0.548 | 0.534 | 173.8 | — | 174 | 207 | 756 | 0 |
| R5 | 0.25× | 3,162 | 2 | 0.366 | 0.360 | 116.1 | — | 149 | 183 | 803 | 0 |
| R5 on stock | 0.25× | 3,162 | 2 | 0.471 | 0.444 | 149.2 | — | 150 | 181 | 767 | 0 |
| Stock | 0.5× | 6,324 | 2 | 1.933 | 1.911 | 306.2 | — | 165 | 224 | 838 | 0 |
| #138808 | 0.5× | 6,324 | 2 | 1.074 | 1.047 | 170.0 | — | 172 | 230 | 789 | 0 |
| R5 | 0.5× | 6,324 | 2 | 0.697 | 0.699 | 110.4 | — | 145 | 196 | 730 | 0 |
| R5 on stock | 0.5× | 6,324 | 2 | 0.902 | 0.881 | 142.9 | — | 145 | 191 | 783 | 0 |
| Stock | 1× | 12,648 | 2 | 3.041 | 2.938 | 240.8 | — | 152 | 558 | 898 | 0 |
| #138808 | 1× | 12,648 | 2 | 2.056 | 1.969 | 162.8 | — | 158 | 585 | 967 | 0 |
| R5 | 1× | 12,648 | 2 | 1.249 | 1.215 | 98.9 | — | 145 | 451 | 724 | 0 |
| R5 on stock | 1× | 12,648 | 2 | 1.224 | 1.200 | 97.0 | — | 147 | 482 | 764 | 0 |
| Stock | 2× | 25,296 | 2 | 5.630 | 5.524 | 222.9 | 3.38 | 149 | 918 | 1108 | 0 |
| #138808 | 2× | 25,296 | 2 | 3.859 | 3.784 | 152.8 | 2.88 | 152 | 767 | 923 | 0 |
| R5 | 2× | 25,296 | 2 | 2.827 | 2.771 | 111.9 | 2.40 | 171 | 899 | 1087 | 0 |
| R5 on stock | 2× | 25,296 | 2 | 2.678 | 2.605 | 106.0 | — | 169 | 822 | 1031 | 0 |
| Stock | 4× | 50,592 | 2 | 9.277 | 9.130 | 183.6 | — | 160 | 1085 | 1904 | 37 |
| #138808 | 4× | 50,592 | 2 | 6.685 | 6.623 | 132.3 | — | 153 | 966 | 1365 | 0 |
| R5 | 4× | 50,592 | 2 | 5.649 | 5.589 | 111.8 | — | 173 | 965 | 1441 | 0 |
| R5 on stock | 4× | 50,592 | 2 | 5.421 | 5.366 | 107.3 | 1.72 | 173 | 973 | 1315 | 0 |
| Stock | 8× | 101,184 | 2 | 12.213 | 12.101 | 120.9 | — | 198 | 2458 | 3758 | 198 |
| #138808 | 8× | 101,184 | 2 | 11.877 | 11.817 | 117.6 | — | 187 | 2104 | 4187 | 612 |
| R5 | 8× | 101,184 | 2 | 11.059 | 10.866 | 109.5 | — | 221 | 2508 | 5787 | 1591 |
| R5 on stock | 8× | 101,184 | 2 | 10.887 | 10.663 | 107.8 | — | 207 | 2225 | 3434 | 176 |

## Net

[Controller rows](results-net.jsonl) · [Config](net.json) · [Plan checks](net-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 16 | 13,876,372 | 13,876,372 | 13,876,372 | 0 | 0 | 563,447 | 13,871,252 |
| queued | 48 | 8,867,856 | 8,867,856 | 8,867,856 | 0 | 0 | 4,255 | 8,867,403 |

Maximum driver and database usage were 2.88 and 1.43 CPUs. Client receive and transmit peaked at 941 and 3,328 Mbit/s over a window. The largest p99 producer delay was 11.0 µs.

The following window numbers warrant review for the reasons shown in parentheses. 13 (bandwidth), 26 (bandwidth), 39 (bandwidth).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | Default | — | 146,135 / 2.52 | 147,304 / 6.13 |
| #138808 | Default | — | 142,929 / 2.48 | 149,909 / 6.00 |
| R5 | Default | — | 142,060 / 2.60 | 146,801 / 6.15 |
| R5 on stock | Default | — | 141,346 / 2.80 | 139,454 / 6.51 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 2,932 | 2 | 1.185 | 1.159 | 404.9 | — | 210 | 256 | 725 | 0 |
| #138808 | 0.25× | 2,932 | 2 | 0.516 | 0.516 | 176.5 | — | 224 | 264 | 890 | 0 |
| R5 | 0.25× | 2,932 | 2 | 0.527 | 0.511 | 180.1 | — | 226 | 266 | 1186 | 5 |
| R5 on stock | 0.25× | 2,932 | 2 | 0.859 | 0.828 | 293.3 | — | 217 | 258 | 1029 | 0 |
| Stock | 0.5× | 5,865 | 2 | 2.143 | 2.130 | 366.0 | — | 201 | 264 | 1126 | 0 |
| #138808 | 0.5× | 5,865 | 2 | 1.006 | 0.987 | 171.8 | — | 218 | 271 | 1071 | 0 |
| R5 | 0.5× | 5,865 | 2 | 0.889 | 0.873 | 151.8 | — | 212 | 274 | 1142 | 0 |
| R5 on stock | 0.5× | 5,865 | 2 | 1.056 | 1.048 | 180.5 | — | 193 | 270 | 1032 | 0 |
| Stock | 1× | 11,730 | 2 | 3.247 | 3.127 | 277.3 | — | 190 | 276 | 976 | 0 |
| #138808 | 1× | 11,730 | 2 | 1.993 | 1.925 | 170.2 | — | 215 | 315 | 1020 | 0 |
| R5 | 1× | 11,730 | 2 | 1.576 | 1.522 | 134.6 | — | 219 | 327 | 965 | 0 |
| R5 on stock | 1× | 11,730 | 2 | 1.619 | 1.575 | 138.3 | — | 215 | 349 | 1205 | 0 |
| Stock | 2× | 23,460 | 2 | 5.163 | 5.013 | 220.4 | 3.80 | 202 | 925 | 1164 | 0 |
| #138808 | 2× | 23,460 | 2 | 3.734 | 3.663 | 159.4 | — | 211 | 860 | 1093 | 0 |
| R5 | 2× | 23,460 | 2 | 2.888 | 2.858 | 123.3 | — | 237 | 926 | 1093 | 0 |
| R5 on stock | 2× | 23,460 | 2 | 2.817 | 2.801 | 120.3 | — | 234 | 881 | 1135 | 0 |
| Stock | 4× | 46,920 | 2 | 8.518 | 8.364 | 181.9 | 2.40 | 235 | 1132 | 1491 | 0 |
| #138808 | 4× | 46,920 | 2 | 6.619 | 6.615 | 141.3 | 1.92 | 237 | 1181 | 1506 | 0 |
| R5 | 4× | 46,920 | 2 | 5.522 | 5.509 | 117.9 | 2.64 | 274 | 1173 | 1748 | 0 |
| R5 on stock | 4× | 46,920 | 2 | 5.366 | 5.343 | 114.6 | — | 268 | 1359 | 1823 | 0 |
| Stock | 8× | 93,840 | 2 | 11.532 | 11.380 | 123.1 | 1.07 | 287 | 2145 | 4033 | 511 |
| #138808 | 8× | 93,840 | 2 | 11.338 | 11.382 | 121.0 | — | 284 | 1918 | 3509 | 507 |
| R5 | 8× | 93,840 | 2 | 9.880 | 9.545 | 105.5 | 1.01 | 406 | 2890 | 7024 | 2667 |
| R5 on stock | 8× | 93,840 | 2 | 9.800 | 9.479 | 104.6 | — | 396 | 2923 | 4371 | 565 |

[Paired comparisons](paired.csv) match each scheduled window to stock on plan and block. Positive changes mean the candidate used more CPU or had higher p99. The kept column requires both windows to pass the screening checks.
