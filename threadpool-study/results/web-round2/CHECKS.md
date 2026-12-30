# Round 2 checks

Each row covers one pair of guests. Counts include smoke tests, diagnostic sessions and rechecks. The last two columns count windows that raised one or more screening flags. The linked tables give the reasons and retain the observations.

| Pair | Sessions | Windows | Offered | Correct | Dropped | Errors | Flagged capacity | Flagged scheduled |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [x2](x2/TABLES.md) | 5 | 206 | 99,053,716 | 99,053,715 | 1 | 0 | 12 | 1 |
| [a2](a2/TABLES.md) | 5 | 206 | 75,314,538 | 75,314,538 | 0 | 0 | 12 | 0 |
| [x3](x3/TABLES.md) | 5 | 213 | 63,115,043 | 63,115,043 | 0 | 0 | 14 | 0 |
| [a3](a3/TABLES.md) | 5 | 213 | 45,414,171 | 45,414,171 | 0 | 0 | 12 | 0 |
| [x4](x4/TABLES.md) | 5 | 210 | 80,374,623 | 80,374,623 | 0 | 0 | 11 | 0 |
| [a4](a4/TABLES.md) | 5 | 213 | 59,923,760 | 59,923,760 | 0 | 0 | 8 | 0 |
| [x5](x5/TABLES.md) | 5 | 210 | 80,015,279 | 80,015,279 | 0 | 0 | 11 | 0 |
| [a5](a5/TABLES.md) | 5 | 210 | 59,501,611 | 59,501,611 | 0 | 0 | 5 | 0 |
| [x6](x6/TABLES.md) | 4 | 104 | 48,879,482 | 48,879,482 | 0 | 0 | 15 | 0 |
| [a6](a6/TABLES.md) | 4 | 104 | 33,807,004 | 33,807,004 | 0 | 0 | 2 | 0 |
| [x7](x7/TABLES.md) | 4 | 132 | 63,324,024 | 63,324,024 | 0 | 0 | 17 | 0 |
| [a7](a7/TABLES.md) | 4 | 132 | 46,987,633 | 46,987,633 | 0 | 0 | 3 | 0 |
| Total | 56 | 2,153 | 755,710,884 | 755,710,883 | 1 | 0 | 122 | 1 |

The [offline check](../../websvc/aws/overview.py) compares the installed binary receipts with the build manifests and checks the common service and database digests, session boundaries, step order, driver plans, unique trace digests, counts and latency breakdowns. It cannot replay the private traces.

## Direction of change through 4×

Count each block and offered rate once. Keep a window only if stock, #138808 and the named candidate all passed the checks on identical plans in that block. The last five columns count comparisons among those kept. A higher p99 means slower replies. The 100 µs column shows the size of some increases. It does not define an acceptable loss. Blocks share guests and process history, so these counts are descriptive. The primary and validation tables require a common sample across more variants.

| Pair | Mode | Revision | Kept | Excluded | CPU below stock | CPU below #138808 | p99 above stock | By >100 µs | p99 above #138808 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [x2](x2/TABLES.md) | file | R3 | 9 | 1 | 9 | 9 | 4 | 1 | 7 |
| [x2](x2/TABLES.md) | socket | R3 | 5 | 0 | 5 | 5 | 2 | 0 | 1 |
| [a2](a2/TABLES.md) | file | R3 | 10 | 0 | 10 | 10 | 4 | 3 | 4 |
| [a2](a2/TABLES.md) | socket | R3 | 5 | 0 | 5 | 5 | 3 | 0 | 3 |
| [x3](x3/TABLES.md) | file | R3 | 10 | 0 | 10 | 10 | 8 | 3 | 6 |
| [x3](x3/TABLES.md) | socket | R3 | 5 | 0 | 5 | 5 | 4 | 0 | 3 |
| [a3](a3/TABLES.md) | file | R3 | 10 | 0 | 10 | 10 | 1 | 1 | 2 |
| [a3](a3/TABLES.md) | socket | R3 | 5 | 0 | 5 | 5 | 3 | 1 | 4 |
| [x4](x4/TABLES.md) | file | R3 | 10 | 0 | 10 | 10 | 5 | 1 | 5 |
| [x4](x4/TABLES.md) | file | R4 | 10 | 0 | 10 | 10 | 4 | 1 | 1 |
| [x4](x4/TABLES.md) | socket | R3 | 10 | 0 | 10 | 10 | 6 | 2 | 8 |
| [x4](x4/TABLES.md) | socket | R4 | 10 | 0 | 10 | 10 | 9 | 2 | 7 |
| [a4](a4/TABLES.md) | file | R3 | 10 | 0 | 10 | 10 | 1 | 0 | 5 |
| [a4](a4/TABLES.md) | file | R4 | 10 | 0 | 10 | 10 | 2 | 1 | 3 |
| [a4](a4/TABLES.md) | socket | R3 | 10 | 0 | 10 | 10 | 8 | 1 | 6 |
| [a4](a4/TABLES.md) | socket | R4 | 10 | 0 | 10 | 10 | 7 | 2 | 7 |
| [x5](x5/TABLES.md) | file | R4 | 10 | 0 | 10 | 10 | 5 | 1 | 5 |
| [x5](x5/TABLES.md) | file | R5 | 10 | 0 | 10 | 10 | 6 | 1 | 6 |
| [x5](x5/TABLES.md) | socket | R4 | 10 | 0 | 10 | 10 | 6 | 4 | 8 |
| [x5](x5/TABLES.md) | socket | R5 | 10 | 0 | 10 | 10 | 7 | 4 | 8 |
| [a5](a5/TABLES.md) | file | R4 | 10 | 0 | 10 | 10 | 4 | 3 | 3 |
| [a5](a5/TABLES.md) | file | R5 | 10 | 0 | 10 | 10 | 4 | 3 | 4 |
| [a5](a5/TABLES.md) | socket | R4 | 10 | 0 | 10 | 10 | 8 | 2 | 7 |
| [a5](a5/TABLES.md) | socket | R5 | 10 | 0 | 10 | 9 | 8 | 0 | 3 |
| [x6](x6/TABLES.md) | file | R5 | 6 | 0 | 6 | 6 | 4 | 2 | 4 |
| [x6](x6/TABLES.md) | socket | R5 | 6 | 0 | 6 | 6 | 5 | 1 | 4 |
| [a6](a6/TABLES.md) | file | R5 | 6 | 0 | 6 | 6 | 5 | 1 | 3 |
| [a6](a6/TABLES.md) | socket | R5 | 6 | 0 | 6 | 6 | 6 | 2 | 5 |
| [x7](x7/TABLES.md) | file | R5 | 10 | 0 | 10 | 10 | 0 | 0 | 0 |
| [x7](x7/TABLES.md) | file | R5 on stock | 10 | 0 | 10 | 8 | 3 | 1 | 5 |
| [x7](x7/TABLES.md) | socket | R5 | 10 | 0 | 10 | 10 | 10 | 3 | 4 |
| [x7](x7/TABLES.md) | socket | R5 on stock | 10 | 0 | 10 | 6 | 6 | 1 | 2 |
| [a7](a7/TABLES.md) | file | R5 | 10 | 0 | 10 | 10 | 1 | 0 | 3 |
| [a7](a7/TABLES.md) | file | R5 on stock | 10 | 0 | 10 | 10 | 1 | 0 | 3 |
| [a7](a7/TABLES.md) | socket | R5 | 10 | 0 | 10 | 8 | 8 | 1 | 6 |
| [a7](a7/TABLES.md) | socket | R5 on stock | 10 | 0 | 10 | 6 | 9 | 3 | 4 |
