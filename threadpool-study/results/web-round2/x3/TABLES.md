# Web service measurements on x3

See [all windows](windows.csv) for timing phases, per-window delivery, driver usage and trace digests. These tables retain flagged windows. The checks flag incorrect or dropped replies, scheduled delivery below 99%, one-second goodput CV over 3%, connection changes, client CPU over 80%, traffic over 3,125 Mbit/s in one direction and missing or exceeded ENA counters. The link threshold screens against half the lower baseline across the two instance types.

After the service stopped, eight parallel TCP flows measured burst throughput in each direction. These are medians of three samples in Gbit/s. The allowance counters here cover only the link test. They are separate from the counters recorded during the HTTP runs.

| Observer | Toward server | Toward client | Allowance counter increase |
| --- | ---: | ---: | ---: |
| [server](link-server.json) | 12.42 | 12.28 | 82683 |
| [client](link-client.json) | 12.45 | 12.25 | 76415 |

## File

[Controller rows](results-file.jsonl) · [Config](file.json) · [Plan checks](file-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 48 | 26,919,432 | 26,919,432 | 26,919,432 | 0 | 0 | 3,654,341 | 26,903,784 |
| queued | 109 | 18,371,208 | 18,371,208 | 18,371,208 | 0 | 0 | 294 | 18,370,757 |

Maximum driver and database usage were 2.62 and 0.00 CPUs. Client receive and transmit peaked at 1,192 and 866 Mbit/s over a window. The largest p99 producer delay was 6.4 µs.

The following window numbers warrant review for the reasons shown in parentheses. 169 (CV), 277 (CV), 278 (CV), 300 (CV).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 19,075 / 2.99 | 19,108 / 11.52 | 18,245 / 40.05 |
| #138808 | 1 | 19,020 / 3.17 | 19,221 / 11.27 | 18,212 / 38.55 |
| R3 spin=0 | 1 | 18,635 / 2.85 | 18,672 / 10.98 | 17,911 / 45.92 |
| Stock | 2 | 34,624 / 1.77 | 35,004 / 6.28 | 33,642 / 20.51 |
| #138808 | 2 | 34,802 / 1.89 | 35,843 / 6.50 | 34,593 / 20.83 |
| R3 spin=0 | 2 | 32,858 / 1.99 | 33,098 / 6.56 | 32,269 / 21.17 |
| Stock | 4 | 66,463 / 1.29 | 71,078 / 3.85 | 70,841 / 11.10 |
| #138808 | 4 | 68,416 / 1.06 | 72,081 / 3.64 | 70,146 / 11.83 |
| R3 spin=0 | 4 | 67,974 / 1.14 | 67,791 / 3.13 | 70,091 / 10.74 |
| Stock | Default | — | — | 204,010 / 5.15 |
| #138808 | Default | — | — | 198,230 / 6.69 |
| #139674 on | Default | — | — | 197,203 / 6.32 |
| R3 | Default | — | — | 207,950 / 4.90 |
| #138808 spin=0 | Default | — | — | 210,394 / 5.00 |
| R3 level=1 | Default | — | — | 218,216 / 4.46 |
| R3 spin=0 | Default | — | — | 211,256 / 4.91 |
| R3 spin=0 level=1 | Default | — | — | 211,106 / 5.10 |
| R3 spin=4 | Default | — | — | 210,055 / 5.01 |
| R3 us=10 | Default | — | — | 198,939 / 5.23 |
| R3 us=100 | Default | — | — | 217,377 / 4.82 |
| Stock max=1 min=1 spin=0 | Default | — | 21,686 / 6.63 | 20,322 / 26.07 |
| Stock max=2 min=2 spin=0 | Default | — | 40,075 / 3.56 | 39,360 / 13.79 |
| Stock max=4 min=1 spin=0 | Default | — | 55,106 / 6.04 | 67,860 / 9.45 |
| Stock spin=0 | Default | — | — | 212,434 / 4.99 |

### Closed loop with 8 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | Default | — | — | 206,594 / 5.02 |
| R3 | Default | — | — | 221,268 / 4.47 |
| R3 spin=0 | Default | — | — | 214,810 / 4.71 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 4,776 | 2 | 1.072 | 1.069 | 224.8 | — | 154 | 194 | 760 | 0 |
| #138808 | 0.25× | 4,776 | 2 | 0.546 | 0.608 | 114.5 | — | 162 | 205 | 849 | 0 |
| #139674 on | 0.25× | 4,776 | 2 | 0.992 | 1.001 | 208.2 | — | 160 | 202 | 759 | 0 |
| R3 | 0.25× | 4,776 | 2 | 0.371 | 0.384 | 77.9 | — | 151 | 195 | 863 | 0 |
| #138808 spin=0 | 0.25× | 4,776 | 1 | 0.428 | 0.431 | 89.8 | — | 158 | 206 | 808 | 0 |
| R3 level=1 | 0.25× | 4,776 | 2 | 0.380 | 0.395 | 79.6 | — | 150 | 197 | 1219 | 0 |
| R3 spin=0 | 0.25× | 4,776 | 2 | 0.344 | 0.340 | 72.0 | — | 148 | 190 | 810 | 0 |
| R3 spin=0 level=1 | 0.25× | 4,776 | 1 | 0.359 | 0.366 | 75.3 | — | 154 | 199 | 1045 | 0 |
| R3 spin=4 | 0.25× | 4,776 | 2 | 0.371 | 0.383 | 77.8 | — | 150 | 195 | 1203 | 2 |
| R3 us=10 | 0.25× | 4,776 | 1 | 0.541 | 0.534 | 113.5 | 4.60 | 163 | 206 | 768 | 0 |
| R3 us=100 | 0.25× | 4,776 | 1 | 0.373 | 0.388 | 78.2 | — | 148 | 189 | 1034 | 0 |
| Stock max=1 min=1 spin=0 | 0.25× | 4,776 | 1 | 0.318 | 0.330 | 66.7 | — | 148 | 477 | 1282 | 0 |
| Stock max=2 min=2 spin=0 | 0.25× | 4,776 | 1 | 0.478 | 0.479 | 100.2 | 5.21 | 161 | 463 | 1180 | 0 |
| Stock max=4 min=1 spin=0 | 0.25× | 4,776 | 1 | 0.469 | 0.466 | 98.3 | 5.38 | 161 | 208 | 878 | 0 |
| Stock spin=0 | 0.25× | 4,776 | 2 | 0.470 | 0.463 | 98.5 | — | 160 | 204 | 749 | 0 |
| Stock | 0.5× | 9,553 | 2 | 2.066 | 1.979 | 216.6 | 5.42 | 148 | 209 | 806 | 0 |
| #138808 | 0.5× | 9,553 | 2 | 0.976 | 1.006 | 102.3 | — | 151 | 248 | 878 | 0 |
| #139674 on | 0.5× | 9,553 | 2 | 1.896 | 1.853 | 198.8 | — | 150 | 217 | 734 | 0 |
| R3 | 0.5× | 9,553 | 2 | 0.686 | 0.662 | 71.9 | — | 143 | 298 | 838 | 0 |
| #138808 spin=0 | 0.5× | 9,553 | 1 | 0.814 | 0.739 | 85.4 | — | 150 | 292 | 805 | 0 |
| R3 level=1 | 0.5× | 9,553 | 2 | 0.681 | 0.658 | 71.4 | — | 144 | 273 | 761 | 0 |
| R3 spin=0 | 0.5× | 9,553 | 2 | 0.633 | 0.609 | 66.4 | — | 143 | 239 | 752 | 0 |
| R3 spin=0 level=1 | 0.5× | 9,553 | 1 | 0.649 | 0.616 | 68.1 | — | 144 | 246 | 773 | 0 |
| R3 spin=4 | 0.5× | 9,553 | 2 | 0.690 | 0.666 | 72.3 | 2.11 | 143 | 381 | 907 | 0 |
| R3 us=10 | 0.5× | 9,553 | 1 | 0.987 | 0.922 | 103.5 | 4.47 | 153 | 235 | 730 | 0 |
| R3 us=100 | 0.5× | 9,553 | 1 | 0.677 | 0.652 | 71.0 | 2.11 | 144 | 222 | 783 | 0 |
| Stock max=1 min=1 spin=0 | 0.5× | 9,553 | 1 | 0.561 | 0.541 | 58.8 | 1.97 | 140 | 601 | 750 | 0 |
| Stock max=2 min=2 spin=0 | 0.5× | 9,553 | 1 | 0.875 | 0.817 | 91.7 | 5.26 | 155 | 529 | 674 | 0 |
| Stock max=4 min=1 spin=0 | 0.5× | 9,553 | 1 | 0.840 | 0.767 | 88.0 | 5.68 | 152 | 461 | 701 | 0 |
| Stock spin=0 | 0.5× | 9,553 | 2 | 0.879 | 0.820 | 92.2 | — | 154 | 234 | 798 | 0 |
| Stock | 1× | 19,107 | 2 | 3.469 | 3.357 | 181.8 | — | 140 | 494 | 698 | 0 |
| #138808 | 1× | 19,107 | 2 | 1.907 | 1.837 | 100.0 | — | 143 | 500 | 625 | 0 |
| #139674 on | 1× | 19,107 | 2 | 2.617 | 2.508 | 137.2 | — | 139 | 561 | 714 | 0 |
| R3 | 1× | 19,107 | 2 | 1.351 | 1.329 | 70.8 | — | 132 | 674 | 817 | 0 |
| #138808 spin=0 | 1× | 19,107 | 1 | 1.631 | 1.539 | 85.5 | — | 147 | 502 | 635 | 0 |
| R3 level=1 | 1× | 19,107 | 2 | 1.403 | 1.351 | 73.5 | — | 135 | 639 | 892 | 0 |
| R3 spin=0 | 1× | 19,107 | 2 | 1.293 | 1.251 | 67.8 | — | 140 | 528 | 648 | 0 |
| R3 spin=0 level=1 | 1× | 19,107 | 1 | 1.305 | 1.266 | 68.4 | — | 137 | 518 | 645 | 0 |
| R3 spin=4 | 1× | 19,107 | 2 | 1.316 | 1.265 | 69.0 | — | 137 | 518 | 683 | 0 |
| R3 us=10 | 1× | 19,107 | 1 | 1.908 | 1.842 | 100.0 | — | 144 | 526 | 649 | 0 |
| R3 us=100 | 1× | 19,107 | 1 | 1.346 | 1.294 | 70.6 | — | 133 | 607 | 752 | 0 |
| Stock max=1 min=1 spin=0 | 1× | 19,107 | 1 | 1.104 | 1.099 | 57.9 | 1.16 | 201 | 1878 | 4567 | 34 |
| Stock max=2 min=2 spin=0 | 1× | 19,107 | 1 | 1.458 | 1.400 | 76.4 | 3.35 | 142 | 732 | 866 | 0 |
| Stock max=4 min=1 spin=0 | 1× | 19,107 | 1 | 1.243 | 1.213 | 65.1 | 2.21 | 142 | 994 | 1173 | 0 |
| Stock spin=0 | 1× | 19,107 | 2 | 1.617 | 1.529 | 84.7 | — | 146 | 471 | 617 | 0 |
| Stock | 2× | 38,214 | 2 | 6.137 | 6.028 | 160.9 | — | 143 | 678 | 937 | 0 |
| #138808 | 2× | 38,214 | 2 | 3.767 | 3.888 | 98.7 | 2.54 | 145 | 811 | 1673 | 0 |
| #139674 on | 2× | 38,214 | 2 | 4.863 | 4.760 | 127.5 | 2.34 | 143 | 610 | 752 | 0 |
| R3 | 2× | 38,214 | 2 | 2.933 | 2.889 | 76.9 | 2.11 | 155 | 695 | 1194 | 0 |
| #138808 spin=0 | 2× | 38,214 | 1 | 3.243 | 3.158 | 85.0 | 3.43 | 150 | 1081 | 1300 | 0 |
| R3 level=1 | 2× | 38,214 | 2 | 3.002 | 2.982 | 78.7 | — | 141 | 746 | 1028 | 0 |
| R3 spin=0 | 2× | 38,214 | 2 | 2.744 | 2.710 | 71.9 | 2.18 | 155 | 699 | 1394 | 7 |
| R3 spin=0 level=1 | 2× | 38,214 | 1 | 2.717 | 2.696 | 71.2 | 2.12 | 145 | 676 | 781 | 0 |
| R3 spin=4 | 2× | 38,214 | 2 | 2.808 | 2.771 | 73.6 | 2.15 | 155 | 604 | 709 | 0 |
| R3 us=10 | 2× | 38,214 | 1 | 3.777 | 3.729 | 99.0 | 2.51 | 144 | 694 | 841 | 0 |
| R3 us=100 | 2× | 38,214 | 1 | 2.880 | 2.849 | 75.5 | 2.10 | 156 | 594 | 775 | 2 |
| Stock spin=0 | 2× | 38,214 | 2 | 3.122 | 3.035 | 81.8 | 3.51 | 147 | 736 | 1219 | 2 |
| Stock | 4× | 76,428 | 2 | 9.674 | 9.567 | 126.8 | 1.58 | 158 | 788 | 1837 | 0 |
| #138808 | 4× | 76,428 | 2 | 6.692 | 6.755 | 87.7 | — | 153 | 824 | 1282 | 4 |
| #139674 on | 4× | 76,428 | 2 | 8.633 | 8.528 | 113.1 | 1.50 | 155 | 830 | 1469 | 0 |
| R3 | 4× | 76,428 | 2 | 5.886 | 5.880 | 77.1 | 1.42 | 161 | 960 | 1851 | 3 |
| #138808 spin=0 | 4× | 76,428 | 1 | 5.727 | 5.644 | 75.1 | 1.94 | 160 | 876 | 1658 | 2 |
| R3 level=1 | 4× | 76,428 | 2 | 5.973 | 6.007 | 78.3 | — | 159 | 899 | 1605 | 0 |
| R3 spin=0 | 4× | 76,428 | 2 | 5.431 | 5.415 | 71.2 | — | 167 | 909 | 2223 | 72 |
| R3 spin=0 level=1 | 4× | 76,428 | 1 | 5.564 | 5.543 | 72.9 | 1.63 | 165 | 956 | 1858 | 5 |
| R3 spin=4 | 4× | 76,428 | 2 | 5.752 | 5.771 | 75.4 | — | 165 | 1177 | 2044 | 15 |
| R3 us=10 | 4× | 76,428 | 1 | 6.757 | 6.732 | 88.6 | — | 159 | 954 | 1645 | 0 |
| R3 us=100 | 4× | 76,428 | 1 | 6.002 | 5.990 | 78.7 | — | 164 | 1232 | 2549 | 24 |
| Stock spin=0 | 4× | 76,428 | 2 | 5.828 | 5.766 | 76.4 | — | 164 | 1208 | 3026 | 122 |

## Gc

[Controller rows](results-gc.jsonl) · [Config](gc.json) · [Plan checks](gc-plans.json)

All variants in this diagnostic used GC event tracing. The separate GCDynamicAdaptationMode=0 controls disable dynamic adaptation. The reference rate comes from the file scale run on this pair.

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| queued | 4 | 458,568 | 458,568 | 458,568 | 0 | 0 | 0 | 458,560 |

Maximum driver and database usage were 1.41 and 0.00 CPUs. Client receive and transmit peaked at 105 and 83 Mbit/s over a window. The largest p99 producer delay was 4.1 µs.

All windows passed the listed screening checks.

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 1× | 19,107 | 1 | 3.545 | 3.451 | 185.8 | 3.81 | 142 | 555 | 990 | 0 |
| R3 | 1× | 19,107 | 1 | 1.356 | 1.329 | 71.1 | — | 132 | 589 | 1034 | 0 |
| R3 GCDynamicAdaptationMode=0 | 1× | 19,107 | 1 | 1.298 | 1.254 | 68.1 | — | 133 | 212 | 1883 | 0 |
| Stock GCDynamicAdaptationMode=0 | 1× | 19,107 | 1 | 3.334 | 3.218 | 174.8 | — | 140 | 193 | 516 | 0 |

## Net

[Controller rows](results-net.jsonl) · [Config](net.json) · [Plan checks](net-plans.json)

| Workload | Windows | Offered | Admitted | Correct | Dropped | Errors | >5 ms | In window |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| capacity | 13 | 11,946,537 | 11,946,537 | 11,946,537 | 0 | 0 | 280,169 | 11,940,745 |
| queued | 35 | 5,387,298 | 5,387,298 | 5,387,298 | 0 | 0 | 57 | 5,387,062 |

Maximum driver and database usage were 2.69 and 2.33 CPUs. Client receive and transmit peaked at 1,166 and 4,126 Mbit/s over a window. The largest p99 producer delay was 10.0 µs.

The following window numbers warrant review for the reasons shown in parentheses. 26 (bandwidth), 37 (bandwidth), 48 (bandwidth), 49 (bandwidth), 60 (bandwidth), 71 (bandwidth), 72 (CV, bandwidth), 83 (bandwidth), 94 (bandwidth), 95 (bandwidth).

### Closed loop with 12 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | 1 | 16,551 / 3.30 | 16,455 / 11.43 | 15,300 / 44.65 |
| Stock | Default | — | — | 191,097 / 5.00 |
| #138808 | Default | — | — | 193,354 / 4.91 |
| #139674 on | Default | — | — | 196,907 / 5.07 |
| R3 | Default | — | — | 196,342 / 4.83 |
| R3 spin=0 | Default | — | — | 187,962 / 4.93 |
| R3 spin=4 | Default | — | — | 199,322 / 4.65 |
| Stock spin=0 | Default | — | — | 196,705 / 4.74 |

### Closed loop with 8 driver workers

Each cell gives validated replies/s and p99 in ms. Default means unrestricted affinity. A dash marks an unmeasured combination.

| Runtime | CPUs | 32 lanes | 128 lanes | 512 lanes |
| --- | ---: | ---: | ---: | ---: |
| Stock | Default | — | — | 188,805 / 5.05 |
| R3 | Default | — | — | 198,940 / 4.69 |
| R3 spin=0 | Default | — | — | 192,384 / 4.78 |

### Matched scheduled arrivals

CPU and latency columns use the median of window values. The last column counts late validated replies across all windows in the cell. Latency starts at the scheduled arrival. Switches estimate voluntary service context switches per reply. Live-thread counters can lose counts on thread exit. Negative deltas suppress the switch estimate for that cell. CPU comes from separate process counters.

| Runtime | Load | Offered/s | Windows | Service CPUs | Host CPUs | CPU µs/reply | Switches | p50 µs | p99 µs | p99.9 µs | >5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Stock | 0.25× | 4,137 | 1 | 1.168 | 1.173 | 282.8 | — | 234 | 286 | 776 | 0 |
| #138808 | 0.25× | 4,137 | 1 | 0.443 | 0.448 | 107.3 | 6.02 | 238 | 292 | 1002 | 0 |
| #139674 on | 0.25× | 4,137 | 1 | 1.146 | 1.128 | 277.5 | 7.19 | 235 | 285 | 689 | 0 |
| R3 | 0.25× | 4,137 | 1 | 0.349 | 0.351 | 84.5 | 4.25 | 232 | 294 | 920 | 0 |
| R3 spin=0 | 0.25× | 4,137 | 1 | 0.309 | 0.311 | 74.8 | 4.25 | 232 | 284 | 814 | 0 |
| R3 spin=4 | 0.25× | 4,137 | 1 | 0.351 | 0.383 | 85.0 | — | 232 | 292 | 808 | 0 |
| Stock spin=0 | 0.25× | 4,137 | 1 | 0.424 | 0.409 | 102.7 | 7.54 | 240 | 295 | 1007 | 0 |
| Stock | 0.5× | 8,275 | 1 | 1.912 | 1.862 | 231.4 | — | 232 | 306 | 950 | 0 |
| #138808 | 0.5× | 8,275 | 1 | 0.903 | 0.809 | 109.3 | — | 247 | 317 | 888 | 0 |
| #139674 on | 0.5× | 8,275 | 1 | 1.867 | 1.812 | 226.0 | — | 234 | 321 | 926 | 0 |
| R3 | 0.5× | 8,275 | 1 | 0.770 | 0.734 | 93.2 | — | 257 | 331 | 1003 | 0 |
| R3 spin=0 | 0.5× | 8,275 | 1 | 0.692 | 0.644 | 83.8 | — | 255 | 349 | 1210 | 0 |
| R3 spin=4 | 0.5× | 8,275 | 1 | 0.759 | 0.725 | 91.9 | 4.27 | 255 | 324 | 1007 | 0 |
| Stock spin=0 | 0.5× | 8,275 | 1 | 0.784 | 0.712 | 94.9 | — | 242 | 322 | 861 | 0 |
| Stock | 1× | 16,551 | 1 | 3.308 | 3.256 | 200.2 | 4.72 | 222 | 472 | 924 | 0 |
| #138808 | 1× | 16,551 | 1 | 1.767 | 1.709 | 106.9 | — | 230 | 496 | 811 | 0 |
| #139674 on | 1× | 16,551 | 1 | 3.091 | 3.018 | 187.1 | — | 220 | 460 | 891 | 0 |
| R3 | 1× | 16,551 | 1 | 1.448 | 1.438 | 87.6 | — | 246 | 431 | 952 | 0 |
| R3 spin=0 | 1× | 16,551 | 1 | 1.276 | 1.263 | 77.2 | — | 247 | 420 | 821 | 0 |
| R3 spin=4 | 1× | 16,551 | 1 | 1.341 | 1.336 | 81.2 | — | 244 | 550 | 845 | 0 |
| Stock spin=0 | 1× | 16,551 | 1 | 1.461 | 1.401 | 88.4 | — | 235 | 526 | 817 | 0 |
| Stock | 2× | 33,102 | 1 | 5.536 | 5.502 | 167.5 | — | 242 | 751 | 868 | 0 |
| #138808 | 2× | 33,102 | 1 | 3.571 | 3.592 | 108.1 | — | 249 | 759 | 882 | 0 |
| #139674 on | 2× | 33,102 | 1 | 5.247 | 5.248 | 158.7 | 3.16 | 238 | 709 | 898 | 0 |
| R3 | 2× | 33,102 | 1 | 2.691 | 2.712 | 81.4 | 2.81 | 260 | 822 | 950 | 0 |
| R3 spin=0 | 2× | 33,102 | 1 | 2.421 | 2.451 | 73.3 | 3.04 | 266 | 729 | 901 | 0 |
| R3 spin=4 | 2× | 33,102 | 1 | 2.544 | 2.602 | 77.0 | 2.90 | 265 | 819 | 943 | 0 |
| Stock spin=0 | 2× | 33,102 | 1 | 2.727 | 2.744 | 82.5 | — | 256 | 837 | 976 | 0 |
| Stock | 4× | 66,204 | 1 | 8.941 | 9.015 | 135.3 | — | 275 | 966 | 2174 | 0 |
| #138808 | 4× | 66,204 | 1 | 6.400 | 6.682 | 96.8 | 1.50 | 277 | 1004 | 2195 | 1 |
| #139674 on | 4× | 66,204 | 1 | 8.806 | 8.911 | 133.2 | 1.78 | 279 | 1039 | 1494 | 0 |
| R3 | 4× | 66,204 | 1 | 5.201 | 5.481 | 78.7 | 1.71 | 296 | 993 | 2056 | 0 |
| R3 spin=0 | 4× | 66,204 | 1 | 4.704 | 4.969 | 71.2 | 2.00 | 299 | 1013 | 1694 | 0 |
| R3 spin=4 | 4× | 66,204 | 1 | 4.910 | 5.202 | 74.3 | 1.89 | 299 | 1086 | 2778 | 53 |
| Stock spin=0 | 4× | 66,204 | 1 | 4.862 | 5.089 | 73.6 | 2.29 | 292 | 1046 | 1923 | 3 |

[Paired comparisons](paired.csv) match each scheduled window to stock on plan and block. Positive changes mean the candidate used more CPU or had higher p99. The kept column requires both windows to pass the screening checks.
