# How much latency accompanied the CPU savings?

The first two percentages are reductions in service CPU relative to stock and #138808. Positive latency changes mean slower replies than stock. Each latency is a difference between medians of per-window percentiles, in microseconds. The last column counts validated replies taking more than 5 ms from the scheduled arrival, in the order **stock / #138808 / candidate**.

Within a row we require the same passing plan for all three builds in each block. The request count is per build. A row with no eligible block shows dashes. The process defaults apply to all three builds. The 5 ms threshold comes from the driver configuration. Its relevance depends on the service using these results.

The unit of repetition is the block. The many requests in one window cannot substitute for independent runs. Reference rates differ across pairs. Inspect the linked tables for actual rates and all six loads where tested.

## 1× the stock one-CPU rate

| Pair | Mode | Candidate | Blocks | Correct | Saved vs stock | Saved vs #138808 | Δp50 µs | Δp99 µs | Δp99.9 µs | Over 5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [x2](x2/TABLES.md#file) | file | R3 | 2 | 302,848 | 58.9% | 26.3% | -1 | +162 | +186 | 0 / 0 / 0 |
| [x2](x2/TABLES.md#net) | socket | R3 | 1 | 131,840 | 56.2% | 19.6% | +13 | -21 | +1 | 0 / 0 / 0 |
| [a2](a2/TABLES.md#file) | file | R3 | 2 | 207,648 | 52.0% | 30.9% | +22 | -115 | -213 | 0 / 0 / 0 |
| [a2](a2/TABLES.md#net) | socket | R3 | 1 | 94,728 | 55.9% | 27.2% | +23 | +25 | -13 | 11 / 0 / 0 |
| [x3](x3/TABLES.md#file) | file | R3 | 2 | 229,284 | 61.0% | 29.2% | -8 | +180 | +119 | 0 / 0 / 0 |
| [x3](x3/TABLES.md#net) | socket | R3 | 1 | 99,306 | 56.2% | 18.1% | +24 | -41 | +28 | 0 / 0 / 0 |
| [a3](a3/TABLES.md#file) | file | R3 | 2 | 157,080 | 51.9% | 31.3% | +23 | -18 | -3 | 0 / 0 / 0 |
| [a3](a3/TABLES.md#net) | socket | R3 | 1 | 69,798 | 54.7% | 25.3% | +24 | +53 | +42 | 0 / 0 / 0 |
| [x4](x4/TABLES.md#file) | file | R3 | 2 | 226,860 | 59.4% | 25.3% | +2 | -83 | -157 | 0 / 0 / 0 |
| [x4](x4/TABLES.md#file) | file | R4 | 2 | 226,860 | 62.9% | 31.7% | -3 | -45 | -76 | 0 / 0 / 0 |
| [x4](x4/TABLES.md#net) | socket | R3 | 2 | 199,260 | 56.7% | 19.9% | +14 | +33 | +85 | 0 / 0 / 0 |
| [x4](x4/TABLES.md#net) | socket | R4 | 2 | 199,260 | 58.9% | 24.0% | +18 | +132 | +266 | 0 / 0 / 0 |
| [a4](a4/TABLES.md#file) | file | R3 | 2 | 153,108 | 54.2% | 31.7% | +6 | -128 | -281 | 0 / 0 / 0 |
| [a4](a4/TABLES.md#file) | file | R4 | 2 | 153,108 | 55.7% | 34.0% | +12 | -174 | -211 | 0 / 0 / 0 |
| [a4](a4/TABLES.md#net) | socket | R3 | 2 | 135,240 | 54.3% | 23.7% | +21 | +41 | +202 | 0 / 0 / 0 |
| [a4](a4/TABLES.md#net) | socket | R4 | 2 | 135,240 | 58.4% | 30.6% | +14 | +28 | -48 | 0 / 0 / 0 |
| [x5](x5/TABLES.md#file) | file | R4 | 2 | 227,544 | 63.0% | 32.4% | -7 | -67 | -88 | 0 / 0 / 1 |
| [x5](x5/TABLES.md#file) | file | R5 | 2 | 227,544 | 63.2% | 32.9% | -6 | -69 | -111 | 0 / 0 / 0 |
| [x5](x5/TABLES.md#net) | socket | R4 | 2 | 197,448 | 57.6% | 21.0% | +17 | +125 | +129 | 1 / 0 / 0 |
| [x5](x5/TABLES.md#net) | socket | R5 | 2 | 197,448 | 58.5% | 22.6% | +15 | +159 | +6 | 1 / 0 / 0 |
| [a5](a5/TABLES.md#file) | file | R4 | 2 | 151,776 | 54.3% | 34.3% | +21 | +76 | +52 | 0 / 0 / 0 |
| [a5](a5/TABLES.md#file) | file | R5 | 2 | 151,776 | 54.6% | 34.7% | +19 | +142 | +132 | 0 / 0 / 0 |
| [a5](a5/TABLES.md#net) | socket | R4 | 2 | 140,760 | 55.4% | 28.5% | +34 | +40 | +47 | 0 / 0 / 0 |
| [a5](a5/TABLES.md#net) | socket | R5 | 2 | 140,760 | 51.3% | 21.9% | +25 | +26 | +95 | 0 / 0 / 0 |
| [x6](x6/TABLES.md#file) | file | R5 | 2 | 227,544 | 63.1% | 32.3% | -6 | -8 | -134 | 0 / 0 / 0 |
| [x6](x6/TABLES.md#net) | socket | R5 | 2 | 197,448 | 57.5% | 20.9% | +23 | +2 | -1355 | 41 / 0 / 0 |
| [a6](a6/TABLES.md#file) | file | R5 | 2 | 151,776 | 55.7% | 38.4% | +11 | -6 | -42 | 0 / 0 / 0 |
| [a6](a6/TABLES.md#net) | socket | R5 | 2 | 140,760 | 53.9% | 25.8% | +25 | +30 | +93 | 0 / 0 / 0 |

## 4× the stock one-CPU rate

| Pair | Mode | Candidate | Blocks | Correct | Saved vs stock | Saved vs #138808 | Δp50 µs | Δp99 µs | Δp99.9 µs | Over 5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [x2](x2/TABLES.md#file) | file | R3 | 2 | 1,211,392 | 39.7% | 13.8% | +4 | -215 | -53 | 42 / 25 / 132 |
| [x2](x2/TABLES.md#net) | socket | R3 | 1 | 527,360 | 40.9% | 16.7% | +20 | -59 | -238 | 1 / 2 / 0 |
| [a2](a2/TABLES.md#file) | file | R3 | 2 | 830,592 | 31.0% | 6.8% | +17 | +313 | +1367 | 0 / 0 / 20 |
| [a2](a2/TABLES.md#net) | socket | R3 | 1 | 378,912 | 37.6% | 19.0% | +36 | +17 | +13 | 0 / 0 / 83 |
| [x3](x3/TABLES.md#file) | file | R3 | 2 | 917,136 | 39.2% | 12.1% | +3 | +172 | +14 | 0 / 4 / 3 |
| [x3](x3/TABLES.md#net) | socket | R3 | 1 | 397,224 | 41.8% | 18.7% | +21 | +27 | -118 | 0 / 1 / 0 |
| [a3](a3/TABLES.md#file) | file | R3 | 2 | 628,320 | 31.8% | 7.2% | +19 | +72 | +426 | 0 / 0 / 0 |
| [a3](a3/TABLES.md#net) | socket | R3 | 1 | 279,192 | 36.1% | 15.5% | +41 | -16 | -92 | 0 / 0 / 0 |
| [x4](x4/TABLES.md#file) | file | R3 | 2 | 907,440 | 39.6% | 13.5% | +4 | +86 | -96 | 164 / 3 / 4 |
| [x4](x4/TABLES.md#file) | file | R4 | 2 | 907,440 | 45.9% | 22.6% | +4 | -133 | -651 | 164 / 3 / 0 |
| [x4](x4/TABLES.md#net) | socket | R3 | 2 | 797,040 | 41.6% | 18.4% | +22 | -99 | -632 | 71 / 0 / 1 |
| [x4](x4/TABLES.md#net) | socket | R4 | 2 | 797,040 | 46.5% | 25.1% | +26 | +142 | -558 | 71 / 0 / 1 |
| [a4](a4/TABLES.md#file) | file | R3 | 2 | 612,432 | 35.1% | 10.0% | +12 | -275 | -559 | 3 / 0 / 0 |
| [a4](a4/TABLES.md#file) | file | R4 | 2 | 612,432 | 38.7% | 14.9% | +15 | -298 | -800 | 3 / 0 / 14 |
| [a4](a4/TABLES.md#net) | socket | R3 | 2 | 540,960 | 35.7% | 15.2% | +38 | -51 | -123 | 42 / 0 / 0 |
| [a4](a4/TABLES.md#net) | socket | R4 | 2 | 540,960 | 39.9% | 20.7% | +36 | -4 | -84 | 42 / 0 / 0 |
| [x5](x5/TABLES.md#file) | file | R4 | 2 | 910,176 | 41.0% | 18.0% | +5 | +23 | +237 | 2 / 5 / 38 |
| [x5](x5/TABLES.md#file) | file | R5 | 2 | 910,176 | 43.4% | 21.3% | +3 | -149 | -385 | 2 / 5 / 0 |
| [x5](x5/TABLES.md#net) | socket | R4 | 2 | 789,792 | 45.6% | 27.3% | +29 | +672 | +648 | 0 / 93 / 0 |
| [x5](x5/TABLES.md#net) | socket | R5 | 2 | 789,792 | 44.9% | 26.4% | +24 | +681 | +625 | 0 / 93 / 0 |
| [a5](a5/TABLES.md#file) | file | R4 | 2 | 607,104 | 37.3% | 15.5% | +19 | +51 | -360 | 0 / 17 / 1 |
| [a5](a5/TABLES.md#file) | file | R5 | 2 | 607,104 | 37.9% | 16.4% | +18 | -79 | -803 | 0 / 17 / 0 |
| [a5](a5/TABLES.md#net) | socket | R4 | 2 | 563,040 | 39.6% | 22.2% | +35 | +18 | +159 | 0 / 0 / 0 |
| [a5](a5/TABLES.md#net) | socket | R5 | 2 | 563,040 | 37.5% | 19.6% | +31 | +35 | -42 | 0 / 0 / 0 |
| [x6](x6/TABLES.md#file) | file | R5 | 2 | 910,176 | 41.4% | 15.7% | +12 | +253 | +1085 | 0 / 35 / 184 |
| [x6](x6/TABLES.md#net) | socket | R5 | 2 | 789,792 | 44.9% | 22.4% | +23 | +124 | -502 | 222 / 1 / 0 |
| [a6](a6/TABLES.md#file) | file | R5 | 2 | 607,104 | 34.8% | 14.3% | +24 | +240 | +483 | 0 / 0 / 0 |
| [a6](a6/TABLES.md#net) | socket | R5 | 2 | 563,040 | 38.0% | 19.6% | +30 | +101 | +95 | 0 / 120 / 0 |

## 8× the stock one-CPU rate

| Pair | Mode | Candidate | Blocks | Correct | Saved vs stock | Saved vs #138808 | Δp50 µs | Δp99 µs | Δp99.9 µs | Over 5 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [x2](x2/TABLES.md#file) | file | R3 | 2 | 2,422,784 | 0.9% | 2.7% | -178 | -2261 | -4652 | 24,992 / 6,043 / 2,540 |
| [x2](x2/TABLES.md#net) | socket | R3 | 1 | 1,054,720 | -2.4% | 4.1% | -72 | +55 | +1717 | 153 / 2,676 / 1,292 |
| [a2](a2/TABLES.md#file) | file | R3 | 2 | 1,661,184 | 4.4% | 1.8% | +8 | -411 | -1515 | 1,663 / 1,712 / 197 |
| [a2](a2/TABLES.md#net) | socket | R3 | 1 | 757,824 | 12.4% | 11.0% | +22 | -185 | -605 | 125 / 210 / 191 |
| [x4](x4/TABLES.md#file) | file | R3 | 2 | 1,814,880 | 1.3% | 2.1% | -164 | -1697 | -5602 | 11,923 / 3,579 / 248 |
| [x4](x4/TABLES.md#file) | file | R4 | 2 | 1,814,880 | 9.4% | 10.2% | -95 | -1339 | -3212 | 11,923 / 3,579 / 3,888 |
| [x4](x4/TABLES.md#net) | socket | R3 | 2 | 1,594,080 | -1.6% | 5.4% | -50 | -426 | -2523 | 4,603 / 2,075 / 1,093 |
| [x4](x4/TABLES.md#net) | socket | R4 | 2 | 1,594,080 | 14.9% | 20.8% | +206 | +235 | -1171 | 4,603 / 2,075 / 3,699 |
| [a4](a4/TABLES.md#file) | file | R3 | 2 | 1,224,864 | 3.8% | 2.2% | -1 | -102 | +74 | 3,230 / 106 / 2,155 |
| [a4](a4/TABLES.md#file) | file | R4 | 2 | 1,224,864 | 7.8% | 6.2% | +28 | +131 | -2100 | 3,230 / 106 / 339 |
| [a4](a4/TABLES.md#net) | socket | R3 | 2 | 1,081,920 | 12.9% | 8.1% | +36 | -411 | -2392 | 1,040 / 301 / 1 |
| [a4](a4/TABLES.md#net) | socket | R4 | 2 | 1,081,920 | 22.0% | 17.6% | +72 | +293 | -1031 | 1,040 / 301 / 205 |
| [x5](x5/TABLES.md#file) | file | R4 | 2 | 1,820,352 | 8.4% | 8.5% | +3 | -1283 | -4472 | 10,768 / 2,120 / 401 |
| [x5](x5/TABLES.md#file) | file | R5 | 2 | 1,820,352 | 5.6% | 5.7% | +31 | -1006 | -3831 | 10,768 / 2,120 / 1,279 |
| [x5](x5/TABLES.md#net) | socket | R4 | 2 | 1,579,584 | 15.2% | 21.6% | +192 | -137 | -1241 | 3,516 / 6,710 / 1,580 |
| [x5](x5/TABLES.md#net) | socket | R5 | 2 | 1,579,584 | 14.4% | 20.9% | +225 | +391 | +366 | 3,516 / 6,710 / 5,043 |
| [a5](a5/TABLES.md#file) | file | R4 | 2 | 1,214,208 | 10.0% | 7.4% | +33 | +18 | -1050 | 868 / 1,524 / 43 |
| [a5](a5/TABLES.md#file) | file | R5 | 2 | 1,214,208 | 10.3% | 7.6% | +21 | -49 | +260 | 868 / 1,524 / 1,077 |
| [a5](a5/TABLES.md#net) | socket | R4 | 2 | 1,126,080 | 20.1% | 18.2% | +115 | +554 | +122 | 105 / 2 / 176 |
| [a5](a5/TABLES.md#net) | socket | R5 | 2 | 1,126,080 | 19.5% | 17.5% | +88 | +667 | +828 | 105 / 2 / 608 |
