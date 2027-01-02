# Web service measurements on a3

See [all windows](windows.csv) for timing phases, per-window delivery, driver usage and trace digests. These tables retain flagged windows. The checks flag incorrect or dropped replies, scheduled delivery below 99%, one-second goodput CV over 3%, connection changes, client CPU over 80%, traffic over 3,125 Mbit/s in one direction and missing or exceeded ENA counters. The link threshold screens against half the lower baseline across the two instance types.

After the service stopped, eight parallel TCP flows measured burst throughput in each direction. These are medians of three samples in Gbit/s. The allowance counters here cover only the link test. They are separate from the counters recorded during the HTTP runs.

| Observer | Toward server | Toward client | Allowance counter increase |
| --- | ---: | ---: | ---: |
| [server](link-server.json) | 14.91 | 14.93 | 88678 |
| [client](link-client.json) | 14.95 | 14.90 | 46224 |

## File

[Controller rows](results-file.jsonl) · [Config](file.json) · [Plan checks](file-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 48 | 19,095,546 | 19,095,546 | 19,095,546 | 0 | 0 | 3,279,912 | 19,079,899 |
| queued | 109 | 12,585,966 | 12,585,966 | 12,585,966 | 0 | 0 | 79,579 | 12,585,357 |

Maximum driver and database usage were 1.97 and 0.00 CPUs. Client receive and transmit peaked at 885 and 644 Mbit/s over a window. The largest p99 producer delay was 4.5 µs.

The following window numbers warrant review for the reasons shown in parentheses. 250 (CV), 278 (CV).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 12,767 / 4.63 | 13,090 / 17.21 | 11,162 / 58.38 |
| #138808 | 1 | 12,304 / 4.67 | 12,556 / 17.99 | 10,570 / 61.42 |
| R3 spin=0 | 1 | 12,283 / 4.39 | 12,488 / 16.89 | 10,551 / 64.76 |
| Stock | 2 | 22,154 / 3.98 | 22,467 / 10.09 | 21,332 / 33.46 |
| #138808 | 2 | 23,013 / 2.87 | 23,445 / 9.84 | 21,730 / 31.60 |
| R3 spin=0 | 2 | 21,292 / 3.27 | 22,072 / 9.95 | 20,806 / 34.01 |
| Stock | 4 | 40,508 / 2.54 | 43,789 / 4.96 | 42,931 / 17.56 |
| #138808 | 4 | 41,424 / 2.41 | 45,203 / 5.51 | 43,468 / 16.60 |
| R3 spin=0 | 4 | 40,431 / 1.99 | 42,492 / 5.51 | 42,334 / 17.18 |
| Stock | Default | — | — | 152,626 / 6.35 |
| #138808 | Default | — | — | 152,778 / 6.84 |
| #139674 on | Default | — | — | 151,144 / 8.09 |
| R3 | Default | — | — | 155,592 / 6.27 |
| #138808 spin=0 | Default | — | — | 154,025 / 6.49 |
| R3 level=1 | Default | — | — | 155,704 / 6.42 |
| R3 spin=0 | Default | — | — | 151,543 / 6.40 |
| R3 spin=0 level=1 | Default | — | — | 154,635 / 6.58 |
| R3 spin=4 | Default | — | — | 149,886 / 6.51 |
| R3 us=10 | Default | — | — | 156,283 / 6.24 |
| R3 us=100 | Default | — | — | 155,606 / 6.58 |
| Stock max=1 min=1 spin=0 | Default | — | 13,845 / 9.76 | 12,121 / 45.05 |
| Stock max=2 min=2 spin=0 | Default | — | 27,674 / 5.22 | 28,176 / 18.96 |
| Stock max=4 min=1 spin=0 | Default | — | 44,391 / 4.96 | 46,297 / 13.34 |
| Stock spin=0 | Default | — | — | 145,707 / 6.47 |

### Closed loop with 8 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | Default | — | — | 161,648 / 5.98 |
| R3 | Default | — | — | 164,297 / 5.62 |
| R3 spin=0 | Default | — | — | 157,343 / 6.03 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 3,272 | 2 | 1.014 | 1.002 | 310.4 | — | 170 | 202 | 758 | 0 |
| #138808 | 0.25× | 3,272 | 2 | 0.569 | 0.552 | 174.2 | — | 179 | 205 | 768 | 0 |
| #139674 on | 0.25× | 3,272 | 2 | 0.858 | 0.846 | 262.7 | — | 172 | 198 | 807 | 0 |
| R3 | 0.25× | 3,272 | 2 | 0.384 | 0.379 | 117.4 | — | 154 | 188 | 824 | 0 |
| #138808 spin=0 | 0.25× | 3,272 | 1 | 0.501 | 0.489 | 153.4 | — | 177 | 208 | 745 | 0 |
| R3 level=1 | 0.25× | 3,272 | 2 | 0.382 | 0.377 | 116.9 | — | 153 | 187 | 859 | 0 |
| R3 spin=0 | 0.25× | 3,272 | 2 | 0.357 | 0.358 | 109.3 | — | 153 | 184 | 704 | 0 |
| R3 spin=0 level=1 | 0.25× | 3,272 | 1 | 0.366 | 0.364 | 112.0 | — | 154 | 185 | 790 | 0 |
| R3 spin=4 | 0.25× | 3,272 | 2 | 0.379 | 0.377 | 115.9 | — | 155 | 188 | 728 | 0 |
| R3 us=10 | 0.25× | 3,272 | 1 | 0.581 | 0.557 | 177.9 | — | 180 | 208 | 803 | 0 |
| R3 us=100 | 0.25× | 3,272 | 1 | 0.373 | 0.369 | 114.2 | — | 152 | 182 | 738 | 0 |
| Stock max=1 min=1 spin=0 | 0.25× | 3,272 | 1 | 0.360 | 0.361 | 110.2 | — | 156 | 567 | 1102 | 0 |
| Stock max=2 min=2 spin=0 | 0.25× | 3,272 | 1 | 0.479 | 0.461 | 146.6 | 5.86 | 172 | 291 | 1190 | 0 |
| Stock max=4 min=1 spin=0 | 0.25× | 3,272 | 1 | 0.524 | 0.501 | 160.4 | 6.71 | 183 | 209 | 773 | 0 |
| Stock spin=0 | 0.25× | 3,272 | 2 | 0.529 | 0.506 | 161.9 | — | 184 | 212 | 725 | 0 |
| Stock | 0.5× | 6,545 | 2 | 1.973 | 1.933 | 301.9 | — | 166 | 226 | 894 | 0 |
| #138808 | 0.5× | 6,545 | 2 | 1.126 | 1.082 | 172.2 | — | 174 | 226 | 823 | 0 |
| #139674 on | 0.5× | 6,545 | 2 | 1.647 | 1.611 | 252.0 | — | 167 | 225 | 789 | 0 |
| R3 | 0.5× | 6,545 | 2 | 0.738 | 0.713 | 112.9 | — | 149 | 193 | 845 | 0 |
| #138808 spin=0 | 0.5× | 6,545 | 1 | 0.978 | 0.920 | 149.7 | 6.09 | 174 | 227 | 867 | 0 |
| R3 level=1 | 0.5× | 6,545 | 2 | 0.734 | 0.702 | 112.4 | — | 148 | 189 | 868 | 0 |
| R3 spin=0 | 0.5× | 6,545 | 2 | 0.703 | 0.679 | 107.6 | — | 148 | 193 | 893 | 0 |
| R3 spin=0 level=1 | 0.5× | 6,545 | 1 | 0.705 | 0.677 | 107.9 | 2.18 | 149 | 191 | 792 | 0 |
| R3 spin=4 | 0.5× | 6,545 | 2 | 0.736 | 0.710 | 112.6 | — | 148 | 191 | 871 | 0 |
| R3 us=10 | 0.5× | 6,545 | 1 | 1.145 | 1.108 | 175.2 | — | 176 | 227 | 816 | 0 |
| R3 us=100 | 0.5× | 6,545 | 1 | 0.732 | 0.704 | 112.0 | — | 147 | 190 | 860 | 0 |
| Stock max=1 min=1 spin=0 | 0.5× | 6,545 | 1 | 0.689 | 0.679 | 105.4 | 1.96 | 151 | 1009 | 1219 | 0 |
| Stock max=2 min=2 spin=0 | 0.5× | 6,545 | 1 | 0.912 | 0.871 | 139.5 | 5.78 | 168 | 699 | 988 | 0 |
| Stock max=4 min=1 spin=0 | 0.5× | 6,545 | 1 | 0.994 | 0.927 | 152.1 | 6.24 | 176 | 754 | 1130 | 0 |
| Stock spin=0 | 0.5× | 6,545 | 2 | 1.026 | 0.966 | 157.0 | — | 177 | 229 | 842 | 0 |
| Stock | 1× | 13,090 | 2 | 3.095 | 2.989 | 236.8 | — | 154 | 541 | 846 | 0 |
| #138808 | 1× | 13,090 | 2 | 2.165 | 2.094 | 165.7 | — | 166 | 592 | 937 | 0 |
| #139674 on | 1× | 13,090 | 2 | 2.719 | 2.618 | 208.0 | — | 158 | 604 | 909 | 0 |
| R3 | 1× | 13,090 | 2 | 1.487 | 1.438 | 113.8 | — | 177 | 524 | 843 | 0 |
| #138808 spin=0 | 1× | 13,090 | 1 | 1.840 | 1.765 | 140.8 | — | 168 | 616 | 858 | 0 |
| R3 level=1 | 1× | 13,090 | 2 | 1.470 | 1.418 | 112.5 | — | 150 | 591 | 912 | 0 |
| R3 spin=0 | 1× | 13,090 | 2 | 1.401 | 1.359 | 107.2 | — | 175 | 655 | 988 | 0 |
| R3 spin=0 level=1 | 1× | 13,090 | 1 | 1.424 | 1.388 | 109.0 | — | 152 | 477 | 807 | 0 |
| R3 spin=4 | 1× | 13,090 | 2 | 1.479 | 1.423 | 113.2 | — | 174 | 611 | 1003 | 0 |
| R3 us=10 | 1× | 13,090 | 1 | 2.196 | 2.122 | 168.0 | — | 166 | 661 | 977 | 0 |
| R3 us=100 | 1× | 13,090 | 1 | 1.458 | 1.373 | 111.6 | — | 171 | 601 | 930 | 0 |
| Stock max=1 min=1 spin=0 | 1× | 13,090 | 1 | 1.053 | 1.058 | 80.7 | 0.90 | 18000 | 27691 | 29469 | 77870 |
| Stock max=2 min=2 spin=0 | 1× | 13,090 | 1 | 1.448 | 1.397 | 110.8 | 2.85 | 152 | 868 | 1040 | 0 |
| Stock max=4 min=1 spin=0 | 1× | 13,090 | 1 | 1.356 | 1.316 | 103.8 | 2.36 | 169 | 5539 | 6584 | 1709 |
| Stock spin=0 | 1× | 13,090 | 2 | 1.835 | 1.753 | 140.4 | — | 169 | 636 | 874 | 0 |
| Stock | 2× | 26,180 | 2 | 5.678 | 5.589 | 217.2 | — | 151 | 942 | 1139 | 0 |
| #138808 | 2× | 26,180 | 2 | 3.992 | 3.934 | 152.7 | 2.77 | 158 | 887 | 1042 | 0 |
| #139674 on | 2× | 26,180 | 2 | 4.929 | 4.837 | 188.6 | 2.44 | 151 | 832 | 958 | 0 |
| R3 | 2× | 26,180 | 2 | 3.144 | 3.123 | 120.3 | 2.25 | 177 | 862 | 991 | 0 |
| #138808 spin=0 | 2× | 26,180 | 1 | 3.488 | 3.393 | 133.4 | 3.96 | 169 | 864 | 1316 | 0 |
| R3 level=1 | 2× | 26,180 | 2 | 3.164 | 3.117 | 121.1 | — | 153 | 844 | 977 | 0 |
| R3 spin=0 | 2× | 26,180 | 2 | 2.962 | 2.925 | 113.3 | — | 176 | 1006 | 1184 | 0 |
| R3 spin=0 level=1 | 2× | 26,180 | 1 | 3.002 | 2.945 | 114.8 | 2.29 | 161 | 843 | 978 | 0 |
| R3 spin=4 | 2× | 26,180 | 2 | 3.058 | 3.016 | 117.0 | — | 175 | 989 | 1163 | 0 |
| R3 us=10 | 2× | 26,180 | 1 | 4.042 | 3.960 | 154.6 | 2.72 | 161 | 802 | 926 | 0 |
| R3 us=100 | 2× | 26,180 | 1 | 3.098 | 3.040 | 118.5 | 2.26 | 175 | 1056 | 1309 | 0 |
| Stock spin=0 | 2× | 26,180 | 2 | 3.433 | 3.340 | 131.3 | — | 168 | 825 | 952 | 0 |
| Stock | 4× | 52,360 | 2 | 9.312 | 9.177 | 178.1 | 2.09 | 158 | 1045 | 1339 | 0 |
| #138808 | 4× | 52,360 | 2 | 6.845 | 6.780 | 130.9 | 1.57 | 161 | 953 | 1260 | 0 |
| #139674 on | 4× | 52,360 | 2 | 8.429 | 8.286 | 161.2 | — | 165 | 975 | 1199 | 0 |
| R3 | 4× | 52,360 | 2 | 6.350 | 6.281 | 121.5 | — | 177 | 1117 | 1765 | 0 |
| #138808 spin=0 | 4× | 52,360 | 1 | 6.199 | 6.055 | 118.6 | 2.40 | 168 | 981 | 1351 | 0 |
| R3 level=1 | 4× | 52,360 | 2 | 6.226 | 6.170 | 119.1 | — | 165 | 1051 | 1804 | 0 |
| R3 spin=0 | 4× | 52,360 | 2 | 5.802 | 5.756 | 111.0 | 1.89 | 180 | 1013 | 1221 | 0 |
| R3 spin=0 level=1 | 4× | 52,360 | 1 | 6.082 | 5.982 | 116.3 | 1.91 | 174 | 1189 | 1865 | 0 |
| R3 spin=4 | 4× | 52,360 | 2 | 5.876 | 5.815 | 112.4 | 1.83 | 177 | 974 | 1166 | 0 |
| R3 us=10 | 4× | 52,360 | 1 | 7.002 | 6.929 | 134.0 | — | 165 | 962 | 1178 | 0 |
| R3 us=100 | 4× | 52,360 | 1 | 6.167 | 6.162 | 118.0 | — | 176 | 894 | 1080 | 0 |
| Stock spin=0 | 4× | 52,360 | 2 | 6.242 | 6.126 | 119.4 | — | 174 | 1147 | 1693 | 0 |

## Gc

[Controller rows](results-gc.jsonl) · [Config](gc.json) · [Plan checks](gc-plans.json)

All variants in this diagnostic used GC event tracing. The separate GCDynamicAdaptationMode=0 controls disable dynamic adaptation. The reference rate comes from the file scale run on this pair.

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| queued | 4 | 314,160 | 314,160 | 314,160 | 0 | 0 | 0 | 314,153 |

Maximum driver and database usage were 1.25 and 0.00 CPUs. Client receive and transmit peaked at 71 and 54 Mbit/s over a window. The largest p99 producer delay was 3.5 µs.

All windows passed the listed screening checks.

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 1× | 13,090 | 1 | 3.219 | 3.128 | 246.3 | 4.33 | 156 | 639 | 1287 | 0 |
| R3 | 1× | 13,090 | 1 | 1.449 | 1.379 | 110.9 | — | 169 | 561 | 1159 | 0 |
| R3 GCDynamicAdaptationMode=0 | 1× | 13,090 | 1 | 1.451 | 1.411 | 111.0 | — | 179 | 232 | 721 | 0 |
| Stock GCDynamicAdaptationMode=0 | 1× | 13,090 | 1 | 3.100 | 3.003 | 237.2 | — | 156 | 191 | 783 | 0 |

## Net

[Controller rows](results-net.jsonl) · [Config](net.json) · [Plan checks](net-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 13 | 9,599,989 | 9,599,989 | 9,599,989 | 0 | 0 | 554,961 | 9,594,197 |
| queued | 35 | 3,786,510 | 3,786,510 | 3,786,510 | 0 | 0 | 2 | 3,786,373 |

Maximum driver and database usage were 1.98 and 1.38 CPUs. Client receive and transmit peaked at 942 and 3,334 Mbit/s over a window. The largest p99 producer delay was 4.9 µs.

The following window numbers warrant review for the reasons shown in parentheses. 26 (bandwidth), 37 (bandwidth), 48 (bandwidth), 49 (bandwidth), 60 (bandwidth), 71 (bandwidth), 72 (bandwidth), 83 (bandwidth), 94 (bandwidth), 95 (bandwidth).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 11,492 / 4.38 | 11,633 / 16.46 | 9,558 / 67.75 |
| Stock | Default | — | — | 153,194 / 6.06 |
| #138808 | Default | — | — | 158,196 / 5.73 |
| #139674 on | Default | — | — | 154,181 / 6.51 |
| R3 | Default | — | — | 155,190 / 5.81 |
| R3 spin=0 | Default | — | — | 161,051 / 5.64 |
| R3 spin=4 | Default | — | — | 158,468 / 5.77 |
| Stock spin=0 | Default | — | — | 154,592 / 5.84 |

### Closed loop with 8 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | Default | — | — | 154,199 / 5.89 |
| R3 | Default | — | — | 156,543 / 5.80 |
| R3 spin=0 | Default | — | — | 160,736 / 5.67 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 2,908 | 1 | 1.191 | 1.180 | 410.2 | — | 218 | 258 | 825 | 0 |
| #138808 | 0.25× | 2,908 | 1 | 0.503 | 0.509 | 173.3 | — | 231 | 272 | 782 | 0 |
| #139674 on | 0.25× | 2,908 | 1 | 1.127 | 1.120 | 388.2 | 6.91 | 222 | 261 | 1108 | 0 |
| R3 | 0.25× | 2,908 | 1 | 0.378 | 0.386 | 130.2 | — | 207 | 246 | 1098 | 0 |
| R3 spin=0 | 0.25× | 2,908 | 1 | 0.328 | 0.348 | 113.0 | — | 201 | 249 | 1350 | 0 |
| R3 spin=4 | 0.25× | 2,908 | 1 | 0.368 | 0.376 | 126.8 | — | 206 | 249 | 636 | 0 |
| Stock spin=0 | 0.25× | 2,908 | 1 | 0.514 | 0.512 | 177.0 | — | 243 | 279 | 1103 | 0 |
| Stock | 0.5× | 5,816 | 1 | 2.130 | 2.120 | 366.8 | — | 208 | 267 | 1110 | 0 |
| #138808 | 0.5× | 5,816 | 1 | 0.975 | 0.965 | 167.9 | — | 223 | 271 | 901 | 0 |
| #139674 on | 0.5× | 5,816 | 1 | 1.949 | 1.957 | 335.7 | 6.04 | 212 | 275 | 1092 | 0 |
| R3 | 0.5× | 5,816 | 1 | 0.722 | 0.734 | 124.3 | 4.12 | 204 | 286 | 1224 | 0 |
| R3 spin=0 | 0.5× | 5,816 | 1 | 0.621 | 0.639 | 107.0 | — | 200 | 280 | 1038 | 0 |
| R3 spin=4 | 0.5× | 5,816 | 1 | 0.719 | 0.757 | 123.8 | — | 206 | 288 | 1093 | 0 |
| Stock spin=0 | 0.5× | 5,816 | 1 | 0.960 | 0.975 | 165.3 | 8.38 | 234 | 291 | 1013 | 0 |
| Stock | 1× | 11,633 | 1 | 3.210 | 3.158 | 276.4 | — | 202 | 299 | 897 | 0 |
| #138808 | 1× | 11,633 | 1 | 1.945 | 1.915 | 167.5 | — | 221 | 333 | 909 | 0 |
| #139674 on | 1× | 11,633 | 1 | 3.054 | 3.020 | 262.9 | — | 205 | 319 | 912 | 0 |
| R3 | 1× | 11,633 | 1 | 1.453 | 1.454 | 125.1 | — | 226 | 352 | 939 | 0 |
| R3 spin=0 | 1× | 11,633 | 1 | 1.250 | 1.241 | 107.6 | — | 222 | 337 | 989 | 0 |
| R3 spin=4 | 1× | 11,633 | 1 | 1.386 | 1.381 | 119.3 | — | 225 | 342 | 995 | 0 |
| Stock spin=0 | 1× | 11,633 | 1 | 1.661 | 1.607 | 143.0 | — | 229 | 328 | 941 | 0 |
| Stock | 2× | 23,266 | 1 | 5.108 | 5.043 | 219.9 | 3.72 | 210 | 865 | 1053 | 0 |
| #138808 | 2× | 23,266 | 1 | 3.619 | 3.609 | 155.8 | 3.40 | 222 | 729 | 1015 | 0 |
| #139674 on | 2× | 23,266 | 1 | 4.912 | 4.864 | 211.4 | — | 214 | 1033 | 1206 | 0 |
| R3 | 2× | 23,266 | 1 | 2.841 | 2.861 | 122.3 | 3.09 | 250 | 1012 | 1227 | 0 |
| R3 spin=0 | 2× | 23,266 | 1 | 2.474 | 2.511 | 106.5 | 3.29 | 246 | 820 | 1033 | 0 |
| R3 spin=4 | 2× | 23,266 | 1 | 2.684 | 2.741 | 115.5 | — | 248 | 919 | 1145 | 0 |
| Stock spin=0 | 2× | 23,266 | 1 | 3.037 | 3.335 | 130.7 | 4.58 | 240 | 1006 | 1781 | 0 |
| Stock | 4× | 46,532 | 1 | 8.477 | 8.397 | 182.4 | — | 243 | 1171 | 1516 | 0 |
| #138808 | 4× | 46,532 | 1 | 6.412 | 6.410 | 138.0 | 1.94 | 249 | 1110 | 1367 | 0 |
| #139674 on | 4× | 46,532 | 1 | 8.366 | 8.282 | 180.1 | 2.31 | 249 | 1376 | 1955 | 0 |
| R3 | 4× | 46,532 | 1 | 5.416 | 5.516 | 116.6 | 2.21 | 284 | 1156 | 1423 | 0 |
| R3 spin=0 | 4× | 46,532 | 1 | 4.839 | 4.985 | 104.2 | 2.41 | 282 | 1112 | 1380 | 2 |
| R3 spin=4 | 4× | 46,532 | 1 | 5.114 | 5.217 | 110.1 | 2.32 | 278 | 1213 | 1560 | 0 |
| Stock spin=0 | 4× | 46,532 | 1 | 5.462 | 5.508 | 117.6 | 2.78 | 275 | 1109 | 1464 | 0 |

[Paired comparisons](paired.csv) match each scheduled window to stock on plan and block. Positive changes mean the candidate used more CPU or had higher p99. The kept column requires both windows to pass the screening checks.
