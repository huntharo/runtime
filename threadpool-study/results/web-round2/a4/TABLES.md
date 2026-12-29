# Web service measurements on a4

See [all windows](windows.csv) for timing phases, per-window delivery, driver usage and trace digests. These tables retain flagged windows. The checks flag incorrect or dropped replies, scheduled delivery below 99%, one-second goodput CV over 3%, connection changes, client CPU over 80%, traffic over 3,125 Mbit/s in one direction and missing or exceeded ENA counters. The link threshold screens against half the lower baseline across the two instance types.

After the service stopped, eight parallel TCP flows measured burst throughput in each direction. These are medians of three samples in Gbit/s. The allowance counters here cover only the link test. They are separate from the counters recorded during the HTTP runs.

| Observer | Toward server | Toward client | Allowance counter increase |
| --- | ---: | ---: | ---: |
| [server](link-server.json) | 14.91 | 14.94 | 44695 |
| [client](link-client.json) | 14.96 | 14.91 | 62759 |

## File

[Controller rows](results-file.jsonl) · [Config](file.json) · [Plan checks](file-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 58 | 22,398,743 | 22,398,743 | 22,398,743 | 0 | 0 | 3,650,915 | 22,384,791 |
| queued | 60 | 12,057,180 | 12,057,180 | 12,057,180 | 0 | 0 | 7,322 | 12,056,602 |

Maximum driver and database usage were 2.59 and 0.00 CPUs. Client receive and transmit peaked at 855 and 619 Mbit/s over a window. The largest p99 producer delay was 6.7 µs.

The following window numbers warrant review for the reasons shown in parentheses. 30 (CV).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 12,674 / 4.45 | 12,760 / 18.30 | 10,698 / 62.31 |
| #138808 | 1 | 12,810 / 4.45 | 13,017 / 17.79 | 10,806 / 59.12 |
| R3 | 1 | 12,016 / 4.44 | 12,162 / 17.61 | 10,139 / 60.04 |
| R4 | 1 | 12,627 / 4.52 | 12,889 / 17.61 | 10,755 / 62.44 |
| Stock | 2 | 22,200 / 3.22 | 22,176 / 9.97 | 21,355 / 30.68 |
| #138808 | 2 | 21,982 / 3.87 | 22,763 / 9.60 | 22,692 / 28.73 |
| R3 | 2 | 21,661 / 3.03 | 21,835 / 10.32 | 20,585 / 33.82 |
| R4 | 2 | 20,810 / 2.96 | 21,096 / 10.62 | 20,432 / 34.88 |
| Stock | 4 | 41,508 / 1.78 | 45,244 / 4.89 | 43,741 / 17.57 |
| #138808 | 4 | 41,409 / 2.27 | 43,002 / 5.12 | 44,132 / 17.51 |
| R3 | 4 | 42,155 / 2.06 | 42,990 / 5.77 | 43,898 / 17.34 |
| R4 | 4 | 41,064 / 2.05 | 42,643 / 6.05 | 43,121 / 17.69 |
| Stock | 8 | 75,828 / 1.21 | 83,336 / 3.80 | 84,956 / 9.82 |
| R4 | 8 | 73,738 / 1.23 | 81,705 / 3.99 | 82,867 / 10.06 |
| Stock | 16 | 118,352 / 1.01 | 144,701 / 2.90 | 157,284 / 6.41 |
| R4 | 16 | 115,984 / 1.29 | 142,444 / 2.94 | 159,088 / 6.28 |
| Stock | Default | — | 143,078 / 2.85 | 152,101 / 6.44 |
| #138808 | Default | — | 150,229 / 2.73 | 154,740 / 6.45 |
| #139674 on | Default | — | 142,242 / 3.08 | 152,272 / 7.99 |
| R3 | Default | — | 141,915 / 2.98 | 157,566 / 6.05 |
| R4 | Default | — | 141,113 / 3.00 | 157,414 / 5.84 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 3,189 | 2 | 0.992 | 0.984 | 311.4 | — | 190 | 224 | 854 | 0 |
| #138808 | 0.25× | 3,189 | 2 | 0.543 | 0.532 | 170.6 | — | 196 | 227 | 799 | 0 |
| #139674 on | 0.25× | 3,189 | 2 | 0.845 | 0.825 | 265.6 | — | 193 | 228 | 741 | 0 |
| R3 | 0.25× | 3,189 | 2 | 0.376 | 0.371 | 118.1 | — | 174 | 210 | 1015 | 0 |
| R4 | 0.25× | 3,189 | 2 | 0.377 | 0.373 | 118.4 | — | 173 | 208 | 816 | 0 |
| Stock | 0.5× | 6,379 | 2 | 1.921 | 1.898 | 301.6 | — | 183 | 236 | 865 | 0 |
| #138808 | 0.5× | 6,379 | 2 | 1.056 | 1.038 | 165.8 | — | 192 | 237 | 844 | 0 |
| #139674 on | 0.5× | 6,379 | 2 | 1.609 | 1.597 | 252.7 | 4.78 | 186 | 236 | 810 | 2 |
| R3 | 0.5× | 6,379 | 2 | 0.710 | 0.707 | 111.6 | — | 169 | 232 | 821 | 0 |
| R4 | 0.5× | 6,379 | 2 | 0.732 | 0.730 | 115.0 | — | 171 | 229 | 955 | 0 |
| Stock | 1× | 12,759 | 2 | 3.035 | 2.952 | 238.3 | — | 176 | 790 | 1192 | 0 |
| #138808 | 1× | 12,759 | 2 | 2.038 | 1.965 | 160.0 | — | 182 | 766 | 1121 | 0 |
| #139674 on | 1× | 12,759 | 2 | 2.587 | 2.508 | 203.1 | — | 177 | 564 | 889 | 0 |
| R3 | 1× | 12,759 | 2 | 1.391 | 1.351 | 109.2 | — | 183 | 662 | 911 | 0 |
| R4 | 1× | 12,759 | 2 | 1.345 | 1.312 | 105.6 | — | 188 | 616 | 982 | 0 |
| Stock | 2× | 25,518 | 2 | 5.592 | 5.499 | 219.5 | — | 171 | 913 | 1098 | 0 |
| #138808 | 2× | 25,518 | 2 | 3.840 | 3.785 | 150.7 | — | 176 | 842 | 989 | 0 |
| #139674 on | 2× | 25,518 | 2 | 4.802 | 4.713 | 188.5 | 2.48 | 171 | 876 | 1030 | 0 |
| R3 | 2× | 25,518 | 2 | 3.026 | 2.999 | 118.8 | — | 194 | 913 | 1031 | 0 |
| R4 | 2× | 25,518 | 2 | 2.904 | 2.869 | 114.0 | 2.38 | 194 | 963 | 1132 | 0 |
| Stock | 4× | 51,036 | 2 | 9.268 | 9.143 | 181.9 | — | 181 | 1277 | 1965 | 3 |
| #138808 | 4× | 51,036 | 2 | 6.677 | 6.613 | 131.0 | 1.62 | 178 | 961 | 1306 | 0 |
| #139674 on | 4× | 51,036 | 2 | 8.268 | 8.130 | 162.3 | — | 176 | 999 | 1213 | 28 |
| R3 | 4× | 51,036 | 2 | 6.012 | 5.967 | 118.0 | — | 193 | 1002 | 1406 | 0 |
| R4 | 4× | 51,036 | 2 | 5.684 | 5.626 | 111.5 | 1.96 | 196 | 979 | 1164 | 14 |
| Stock | 8× | 102,072 | 2 | 12.079 | 11.988 | 118.5 | — | 222 | 2424 | 6104 | 3230 |
| #138808 | 8× | 102,072 | 2 | 11.882 | 11.803 | 116.6 | 0.85 | 211 | 2304 | 3469 | 106 |
| #139674 on | 8× | 102,072 | 2 | 12.242 | 12.160 | 120.1 | 0.85 | 218 | 2746 | 4932 | 1445 |
| R3 | 8× | 102,072 | 2 | 11.623 | 11.541 | 114.1 | — | 221 | 2322 | 6178 | 2155 |
| R4 | 8× | 102,072 | 2 | 11.142 | 10.986 | 109.3 | — | 250 | 2556 | 4004 | 339 |

## Net

[Controller rows](results-net.jsonl) · [Config](net.json) · [Plan checks](net-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 22 | 14,129,570 | 14,129,570 | 14,129,570 | 0 | 0 | 527,522 | 14,123,682 |
| queued | 60 | 10,650,120 | 10,650,120 | 10,650,120 | 0 | 0 | 1,683 | 10,649,593 |

Maximum driver and database usage were 2.79 and 1.50 CPUs. Client receive and transmit peaked at 931 and 3,293 Mbit/s over a window. The largest p99 producer delay was 10.1 µs.

The following window numbers warrant review for the reasons shown in parentheses. 38 (bandwidth), 46 (bandwidth), 59 (bandwidth), 72 (bandwidth), 85 (bandwidth), 98 (bandwidth), 111 (bandwidth).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 11,210 / 4.47 | 11,270 / 17.20 | 9,090 / 70.48 |
| R4 | 1 | 11,132 / 5.29 | 11,162 / 17.03 | 9,239 / 69.86 |
| Stock | 16 | 98,214 / 1.19 | 147,736 / 2.40 | 158,544 / 5.83 |
| R4 | 16 | 82,018 / 1.43 | 143,016 / 2.57 | 154,182 / 5.84 |
| Stock | Default | — | 150,078 / 2.32 | 157,721 / 5.75 |
| #138808 | Default | — | 150,379 / 2.30 | 158,816 / 5.68 |
| #139674 on | Default | — | 141,787 / 2.52 | 151,141 / 6.45 |
| R3 | Default | — | 143,017 / 2.32 | 155,159 / 5.77 |
| R4 | Default | — | 142,710 / 2.59 | 156,325 / 5.66 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 2,817 | 2 | 1.138 | 1.137 | 404.5 | — | 252 | 291 | 719 | 0 |
| #138808 | 0.25× | 2,817 | 2 | 0.476 | 0.474 | 169.4 | — | 263 | 297 | 1116 | 0 |
| #139674 on | 0.25× | 2,817 | 2 | 1.083 | 1.081 | 384.9 | — | 261 | 299 | 1067 | 0 |
| R3 | 0.25× | 2,817 | 2 | 0.364 | 0.372 | 129.4 | — | 249 | 290 | 1135 | 0 |
| R4 | 0.25× | 2,817 | 2 | 0.357 | 0.359 | 127.1 | — | 246 | 284 | 869 | 0 |
| Stock | 0.5× | 5,635 | 2 | 1.953 | 1.970 | 347.2 | — | 242 | 300 | 1033 | 0 |
| #138808 | 0.5× | 5,635 | 2 | 0.938 | 0.972 | 166.6 | — | 260 | 322 | 1454 | 0 |
| #139674 on | 0.5× | 5,635 | 2 | 1.797 | 1.821 | 319.5 | — | 249 | 316 | 1138 | 0 |
| R3 | 0.5× | 5,635 | 2 | 0.707 | 0.839 | 125.7 | — | 247 | 331 | 1833 | 16 |
| R4 | 0.5× | 5,635 | 2 | 0.693 | 0.725 | 123.2 | 4.07 | 245 | 324 | 1061 | 0 |
| Stock | 1× | 11,270 | 2 | 3.101 | 3.046 | 275.7 | — | 235 | 333 | 1010 | 0 |
| #138808 | 1× | 11,270 | 2 | 1.859 | 1.831 | 165.2 | — | 255 | 350 | 950 | 0 |
| #139674 on | 1× | 11,270 | 2 | 3.010 | 2.985 | 267.5 | — | 238 | 353 | 1007 | 3 |
| R3 | 1× | 11,270 | 2 | 1.418 | 1.433 | 126.0 | — | 256 | 374 | 1212 | 0 |
| R4 | 1× | 11,270 | 2 | 1.289 | 1.313 | 114.6 | — | 249 | 361 | 962 | 0 |
| Stock | 2× | 22,540 | 2 | 4.934 | 4.880 | 219.2 | 3.80 | 246 | 841 | 1100 | 0 |
| #138808 | 2× | 22,540 | 2 | 3.492 | 3.490 | 155.2 | 3.59 | 255 | 945 | 1160 | 14 |
| #139674 on | 2× | 22,540 | 2 | 4.828 | 4.799 | 214.6 | 3.58 | 251 | 1147 | 1408 | 0 |
| R3 | 2× | 22,540 | 2 | 2.742 | 2.769 | 121.9 | 3.10 | 285 | 948 | 1244 | 0 |
| R4 | 2× | 22,540 | 2 | 2.508 | 2.565 | 111.5 | — | 284 | 995 | 1207 | 0 |
| Stock | 4× | 45,080 | 2 | 8.203 | 8.148 | 182.3 | — | 280 | 1214 | 1583 | 42 |
| #138808 | 4× | 45,080 | 2 | 6.216 | 6.269 | 138.1 | — | 282 | 1165 | 1446 | 0 |
| #139674 on | 4× | 45,080 | 2 | 8.226 | 8.189 | 182.8 | — | 282 | 1477 | 1868 | 61 |
| R3 | 4× | 45,080 | 2 | 5.273 | 5.370 | 117.2 | — | 318 | 1163 | 1460 | 0 |
| R4 | 4× | 45,080 | 2 | 4.931 | 5.038 | 109.5 | 2.49 | 316 | 1210 | 1499 | 0 |
| Stock | 8× | 90,160 | 2 | 11.593 | 11.445 | 128.8 | — | 326 | 2156 | 4858 | 1040 |
| #138808 | 8× | 90,160 | 2 | 10.976 | 11.036 | 121.9 | — | 325 | 1857 | 3220 | 301 |
| #139674 on | 8× | 90,160 | 2 | 11.608 | 11.511 | 128.9 | — | 332 | 1796 | 2551 | 0 |
| R3 | 8× | 90,160 | 2 | 10.093 | 10.233 | 112.1 | 1.13 | 362 | 1745 | 2466 | 1 |
| R4 | 8× | 90,160 | 2 | 9.044 | 8.921 | 100.5 | — | 398 | 2450 | 3827 | 205 |

## Recheck

[Controller rows](results-recheck.jsonl) · [Config](recheck.json) · [Plan checks](recheck-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 9 | 656,147 | 656,147 | 656,147 | 0 | 0 | 419,827 | 654,131 |

Maximum driver and database usage were 0.14 and 0.00 CPUs. Client receive and transmit peaked at 70 and 50 Mbit/s over a window. The largest p99 producer delay was 0.0 µs.

All windows passed the listed screening checks.

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 12,642 / 4.21 | 12,834 / 18.18 | 10,704 / 61.91 |
| #138808 | 1 | 12,680 / 4.41 | 12,870 / 17.50 | 10,719 / 62.72 |
| R4 | 1 | 12,669 / 4.58 | 12,954 / 17.61 | 10,950 / 64.78 |

[Paired comparisons](paired.csv) match each scheduled window to stock on plan and block. Positive changes mean the candidate used more CPU or had higher p99. The kept column requires both windows to pass the screening checks.
