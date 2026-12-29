# Web service measurements on a5

See [all windows](windows.csv) for timing phases, per-window delivery, driver usage and trace digests. These tables retain flagged windows. The checks flag incorrect or dropped replies, scheduled delivery below 99%, one-second goodput CV over 3%, connection changes, client CPU over 80%, traffic over 3,125 Mbit/s in one direction and missing or exceeded ENA counters. The link threshold screens against half the lower baseline across the two instance types.

After the service stopped, eight parallel TCP flows measured burst throughput in each direction. These are medians of three samples in Gbit/s. The allowance counters here cover only the link test. They are separate from the counters recorded during the HTTP runs.

| Observer | Toward server | Toward client | Allowance counter increase |
| --- | ---: | ---: | ---: |
| [server](link-server.json) | 14.91 | 14.81 | 43570 |
| [client](link-client.json) | 14.96 | 14.75 | 56296 |

## File

[Controller rows](results-file.jsonl) · [Config](file.json) · [Plan checks](file-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 58 | 22,067,173 | 22,067,173 | 22,067,173 | 0 | 0 | 3,686,477 | 22,053,222 |
| queued | 60 | 11,952,360 | 11,952,360 | 11,952,360 | 0 | 0 | 3,754 | 11,951,614 |

Maximum driver and database usage were 2.60 and 0.00 CPUs. Client receive and transmit peaked at 833 and 606 Mbit/s over a window. The largest p99 producer delay was 5.7 µs.

All windows passed the listed screening checks.

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 12,649 / 4.53 | 12,552 / 17.85 | 10,549 / 63.61 |
| #138808 | 1 | 12,509 / 4.48 | 12,677 / 17.57 | 10,393 / 65.29 |
| R4 | 1 | 12,607 / 4.30 | 12,737 / 18.27 | 10,681 / 63.93 |
| R5 | 1 | 12,692 / 4.40 | 12,779 / 18.24 | 10,690 / 63.10 |
| Stock | 2 | 22,300 / 3.14 | 22,608 / 9.77 | 21,053 / 33.85 |
| #138808 | 2 | 22,477 / 3.12 | 22,671 / 8.74 | 21,357 / 32.83 |
| R4 | 2 | 21,940 / 3.74 | 22,661 / 9.38 | 20,698 / 35.32 |
| R5 | 2 | 21,516 / 3.13 | 22,106 / 9.83 | 20,678 / 33.62 |
| Stock | 4 | 41,191 / 2.22 | 43,391 / 5.89 | 43,635 / 17.18 |
| #138808 | 4 | 40,812 / 1.88 | 41,675 / 5.89 | 43,283 / 17.72 |
| R4 | 4 | 41,777 / 1.79 | 42,753 / 5.46 | 43,407 / 16.78 |
| R5 | 4 | 40,976 / 2.20 | 44,359 / 5.06 | 43,440 / 16.75 |
| Stock | 8 | 77,519 / 1.16 | 85,311 / 3.65 | 84,425 / 10.09 |
| R5 | 8 | 71,326 / 1.27 | 79,018 / 3.94 | 82,312 / 10.24 |
| Stock | 16 | 111,014 / 1.00 | 142,976 / 2.81 | 154,537 / 6.33 |
| R5 | 16 | 102,739 / 1.03 | 144,068 / 2.86 | 153,132 / 6.35 |
| Stock | Default | — | 138,796 / 2.84 | 146,698 / 6.57 |
| #138808 | Default | — | 146,431 / 2.72 | 153,513 / 6.22 |
| #139674 on | Default | — | 144,260 / 2.96 | 153,157 / 7.90 |
| R4 | Default | — | 146,274 / 2.75 | 144,222 / 6.31 |
| R5 | Default | — | 145,615 / 2.78 | 151,916 / 6.13 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 3,162 | 2 | 0.995 | 1.002 | 315.2 | — | 228 | 268 | 930 | 0 |
| #138808 | 0.25× | 3,162 | 2 | 0.556 | 0.544 | 176.3 | — | 236 | 272 | 844 | 0 |
| #139674 on | 0.25× | 3,162 | 2 | 0.830 | 0.813 | 263.0 | — | 232 | 272 | 823 | 0 |
| R4 | 0.25× | 3,162 | 2 | 0.382 | 0.380 | 121.0 | — | 211 | 253 | 1015 | 0 |
| R5 | 0.25× | 3,162 | 2 | 0.375 | 0.371 | 118.8 | 2.34 | 211 | 251 | 838 | 0 |
| Stock | 0.5× | 6,324 | 2 | 1.926 | 1.933 | 305.1 | — | 226 | 274 | 850 | 0 |
| #138808 | 0.5× | 6,324 | 2 | 1.105 | 1.098 | 175.1 | — | 233 | 285 | 1038 | 0 |
| #139674 on | 0.5× | 6,324 | 2 | 1.601 | 1.603 | 253.5 | — | 226 | 272 | 849 | 0 |
| R4 | 0.5× | 6,324 | 2 | 0.731 | 0.750 | 115.8 | — | 208 | 266 | 1031 | 0 |
| R5 | 0.5× | 6,324 | 2 | 0.731 | 0.758 | 115.8 | — | 210 | 259 | 907 | 0 |
| Stock | 1× | 12,648 | 2 | 3.037 | 3.008 | 240.5 | — | 214 | 556 | 886 | 0 |
| #138808 | 1× | 12,648 | 2 | 2.110 | 2.069 | 167.1 | — | 222 | 670 | 1039 | 0 |
| #139674 on | 1× | 12,648 | 2 | 2.584 | 2.537 | 204.6 | — | 216 | 617 | 931 | 0 |
| R4 | 1× | 12,648 | 2 | 1.386 | 1.356 | 109.8 | — | 235 | 633 | 937 | 0 |
| R5 | 1× | 12,648 | 2 | 1.379 | 1.349 | 109.2 | — | 233 | 698 | 1018 | 0 |
| Stock | 2× | 25,296 | 2 | 5.583 | 5.537 | 221.1 | 3.36 | 209 | 934 | 1096 | 0 |
| #138808 | 2× | 25,296 | 2 | 3.909 | 3.904 | 154.8 | — | 214 | 900 | 1030 | 0 |
| #139674 on | 2× | 25,296 | 2 | 4.771 | 4.734 | 188.9 | — | 208 | 1017 | 1508 | 0 |
| R4 | 2× | 25,296 | 2 | 2.915 | 2.939 | 115.4 | — | 234 | 1046 | 1223 | 0 |
| R5 | 2× | 25,296 | 2 | 2.923 | 2.938 | 115.7 | — | 233 | 1207 | 1407 | 0 |
| Stock | 4× | 50,592 | 2 | 9.205 | 9.145 | 182.2 | — | 217 | 1101 | 2003 | 0 |
| #138808 | 4× | 50,592 | 2 | 6.831 | 6.859 | 135.2 | — | 219 | 1133 | 1780 | 17 |
| #139674 on | 4× | 50,592 | 2 | 8.188 | 8.125 | 162.1 | — | 214 | 1018 | 1230 | 0 |
| R4 | 4× | 50,592 | 2 | 5.771 | 5.835 | 114.3 | 1.89 | 236 | 1152 | 1643 | 1 |
| R5 | 4× | 50,592 | 2 | 5.713 | 5.784 | 113.1 | — | 235 | 1022 | 1200 | 0 |
| Stock | 8× | 101,184 | 2 | 12.243 | 12.194 | 121.2 | 0.84 | 259 | 2459 | 4522 | 868 |
| #138808 | 8× | 101,184 | 2 | 11.893 | 11.901 | 117.7 | — | 247 | 2430 | 4694 | 1524 |
| #139674 on | 8× | 101,184 | 2 | 12.210 | 12.156 | 120.9 | 0.86 | 253 | 2286 | 3877 | 224 |
| R4 | 8× | 101,184 | 2 | 11.013 | 10.920 | 109.0 | — | 292 | 2477 | 3471 | 43 |
| R5 | 8× | 101,184 | 2 | 10.985 | 10.890 | 108.7 | 0.88 | 280 | 2410 | 4781 | 1077 |

## Net

[Controller rows](results-net.jsonl) · [Config](net.json) · [Plan checks](net-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 22 | 13,933,670 | 13,933,670 | 13,933,670 | 0 | 0 | 620,945 | 13,927,785 |
| queued | 60 | 11,084,820 | 11,084,820 | 11,084,820 | 0 | 0 | 981 | 11,084,072 |

Maximum driver and database usage were 2.85 and 1.64 CPUs. Client receive and transmit peaked at 935 and 3,309 Mbit/s over a window. The largest p99 producer delay was 10.0 µs.

The following window numbers warrant review for the reasons shown in parentheses. 58 (bandwidth), 59 (bandwidth), 72 (bandwidth), 85 (bandwidth), 98 (bandwidth).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 11,730 / 4.46 | 11,591 / 15.98 | 9,561 / 65.81 |
| R5 | 1 | 11,676 / 4.43 | 11,498 / 16.92 | 9,557 / 65.40 |
| Stock | 16 | 82,188 / 1.14 | 145,190 / 2.28 | 149,427 / 6.12 |
| R5 | 16 | 73,532 / 1.19 | 142,864 / 2.45 | 145,007 / 6.18 |
| Stock | Default | — | 144,160 / 2.39 | 153,782 / 5.81 |
| #138808 | Default | — | 159,598 / 1.92 | 159,206 / 5.64 |
| #139674 on | Default | — | 144,479 / 2.33 | 153,267 / 6.45 |
| R4 | Default | — | 145,388 / 2.28 | 149,884 / 6.07 |
| R5 | Default | — | 150,656 / 2.32 | 157,053 / 5.70 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 2,932 | 2 | 1.196 | 1.211 | 408.8 | — | 331 | 384 | 1184 | 1 |
| #138808 | 0.25× | 2,932 | 2 | 0.506 | 0.520 | 172.7 | — | 341 | 393 | 1167 | 0 |
| #139674 on | 0.25× | 2,932 | 2 | 1.105 | 1.111 | 377.3 | — | 332 | 380 | 888 | 0 |
| R4 | 0.25× | 2,932 | 2 | 0.376 | 0.399 | 128.5 | 4.36 | 319 | 371 | 1278 | 0 |
| R5 | 0.25× | 2,932 | 2 | 0.502 | 0.510 | 171.4 | — | 337 | 388 | 1267 | 0 |
| Stock | 0.5× | 5,865 | 2 | 1.822 | 1.863 | 311.2 | — | 328 | 399 | 1145 | 0 |
| #138808 | 0.5× | 5,865 | 2 | 1.006 | 1.048 | 171.8 | — | 343 | 420 | 1106 | 0 |
| #139674 on | 0.5× | 5,865 | 2 | 1.808 | 1.849 | 308.9 | — | 324 | 398 | 1203 | 0 |
| R4 | 0.5× | 5,865 | 2 | 0.750 | 0.808 | 128.0 | — | 354 | 424 | 1130 | 0 |
| R5 | 0.5× | 5,865 | 2 | 0.822 | 0.853 | 140.3 | — | 347 | 422 | 1218 | 0 |
| Stock | 1× | 11,730 | 2 | 3.088 | 3.096 | 263.8 | — | 311 | 417 | 1065 | 0 |
| #138808 | 1× | 11,730 | 2 | 1.927 | 1.924 | 164.6 | — | 325 | 436 | 1107 | 0 |
| #139674 on | 1× | 11,730 | 2 | 2.999 | 3.001 | 256.1 | — | 309 | 410 | 1131 | 0 |
| R4 | 1× | 11,730 | 2 | 1.379 | 1.409 | 117.8 | — | 344 | 457 | 1112 | 0 |
| R5 | 1× | 11,730 | 2 | 1.506 | 1.519 | 128.6 | — | 336 | 443 | 1160 | 0 |
| Stock | 2× | 23,460 | 2 | 5.086 | 5.123 | 217.2 | 3.70 | 321 | 980 | 1169 | 0 |
| #138808 | 2× | 23,460 | 2 | 3.655 | 3.734 | 156.1 | 3.40 | 334 | 1058 | 1217 | 0 |
| #139674 on | 2× | 23,460 | 2 | 4.987 | 5.014 | 212.9 | — | 325 | 1012 | 1251 | 0 |
| R4 | 2× | 23,460 | 2 | 2.601 | 2.701 | 111.1 | 3.15 | 359 | 1131 | 1307 | 0 |
| R5 | 2× | 23,460 | 2 | 2.754 | 2.832 | 117.6 | — | 355 | 992 | 1221 | 0 |
| Stock | 4× | 46,920 | 2 | 8.364 | 8.405 | 178.5 | — | 356 | 1263 | 1684 | 0 |
| #138808 | 4× | 46,920 | 2 | 6.494 | 6.659 | 138.6 | 1.90 | 364 | 1283 | 1743 | 0 |
| #139674 on | 4× | 46,920 | 2 | 8.392 | 8.448 | 179.2 | — | 360 | 1284 | 1719 | 0 |
| R4 | 4× | 46,920 | 2 | 5.055 | 5.309 | 107.9 | — | 391 | 1281 | 1843 | 0 |
| R5 | 4× | 46,920 | 2 | 5.223 | 5.476 | 111.5 | — | 387 | 1298 | 1642 | 0 |
| Stock | 8× | 93,840 | 2 | 11.491 | 11.421 | 122.7 | — | 409 | 2157 | 3727 | 105 |
| #138808 | 8× | 93,840 | 2 | 11.213 | 11.373 | 119.7 | — | 402 | 1771 | 2577 | 2 |
| #139674 on | 8× | 93,840 | 2 | 11.498 | 11.430 | 122.7 | — | 413 | 2090 | 3358 | 89 |
| R4 | 8× | 93,840 | 2 | 9.176 | 9.029 | 97.9 | 1.05 | 524 | 2712 | 3848 | 176 |
| R5 | 8× | 93,840 | 2 | 9.248 | 9.123 | 98.7 | 1.07 | 497 | 2825 | 4555 | 608 |

## Recheck

[Controller rows](results-recheck.jsonl) · [Config](recheck.json) · [Plan checks](recheck-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 6 | 431,588 | 431,588 | 431,588 | 0 | 0 | 275,633 | 430,244 |

Maximum driver and database usage were 0.14 and 0.00 CPUs. Client receive and transmit peaked at 69 and 50 Mbit/s over a window. The largest p99 producer delay was 0.0 µs.

All windows passed the listed screening checks.

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 12,888 / 4.48 | 12,886 / 17.55 | 10,818 / 60.79 |
| R5 | 1 | 12,354 / 4.30 | 12,354 / 18.58 | 10,407 / 63.18 |

[Paired comparisons](paired.csv) match each scheduled window to stock on plan and block. Positive changes mean the candidate used more CPU or had higher p99. The kept column requires both windows to pass the screening checks.
