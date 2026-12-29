# Build and plan identities

The same service archive went to both architectures. The [outer archive digests](artifacts.sha256) identify the private bundles. Inside each bundle, [the x86 manifest](SHA256SUMS-b2-x64.txt) and [the Arm manifest](SHA256SUMS-b2-arm64.txt) cover the driver, TCP stub, CoreLibs and shared native code. All the included CoreLibs were installed, including development versions that were never used in a measurement. Only variants appearing in a run row have data. Compare each pair’s `server-hashes.txt` and `client-info.txt` against these manifests. The directory name `roots/VARIANT` identifies each runtime. Only the enabled draft uses a distinct native support library.

Check [the study inputs](inputs.sha256) with `shasum -c -a 256 threadpool-study/results/web-round2/build/inputs.sha256` at the repository root. The [measurement notes](../../../websvc/aws/ROUND2.md) describe the procedure.

## Crush Test checks

The offline Crush Test Dev MCP v0.2.0 reference checks below are provided to distinguish the bundled examples from the measured service. The quick estimate covers the reference application only.

| Reference | Scheduled arrivals | SHA-256 |
|---|---:|---|
| Steady | 100,000 | `9561723d405c84dee9a3a74cbf56bc06266ce721055043b21dccfff433b092db` |
| Burst | 100,000 | `8f08ca2bdfa6bd07b8fef138ebc225fc92d0bb3516a8a4233f5800eebcac3242` |
| Capacity | Closed loop | `db0f589a226bbd646bdd8b7514e961cbb0f37831e708ffe74d683136d712a651` |
| Quick estimate | 32 windows | `074b1b91e45063bd117b845e3c50c17388ab46bf29147f1463e8c3c4ba9d05d5` |

Each pair’s `*-plans.json` contains the actual custom driver plan parameters, fixture size and verified SHA-256. Insert the contents of the matching `routes-*.json` in the routes field and remove record and sha256 before checking a plan. A capacity plan has zero scheduled arrivals by design. The HTTP driver still records every attempted request. No AWS identifiers are needed to reproduce a plan check.

## Revision 4

Use [the rebuild instructions](../../../websvc/aws/ROUND2.md#rebuilding-the-candidate) to generate the managed patch. Its SHA-256 is `1160b16bcaeaf20a1f1feb93749217dbef29031a44923bd44c42123553864fb5`. The builder reports the resulting Git tree after applying it to the same base as the original bundles. The validation bundles add the candidate and a separate rebuild of stock. Only the original stock variant is used in the comparison.

* The x86 [archive](bundle-x64.sha), [library hashes](SHA256SUMS-b4-x64.txt), [source tree](trees-b4-x64.txt) and [toolchain](BUILD-INFO-b4-x64.txt) show the inputs to the validation pair. Both stock builds have the same digest, and the 14 original entries still match.

## Combined revisions 4 and 5

The [rebuild instructions](../../../websvc/aws/ROUND2.md#rebuilding-the-candidate) specify the two independent patches. The revision 5 patch SHA-256 is `759beff009cbae5a630bfec2a4102a1ce0b68bc141f2ffca54158f4d3b43d7f3`. The second x86 build used both patches, each applied separately to the original base. The combined bundle preserves all 16 hashes in the earlier revision 4 manifest.

* The x86 [archive](bundle-b5-x64.sha), [library hashes](SHA256SUMS-b5-x64.txt), [source trees](trees-b5-x64.txt) and [toolchain](BUILD-INFO-b5-x64.txt) correspond to x5.
* The Arm [archive](bundle-b5-arm64.sha), [library hashes](SHA256SUMS-b5-arm64.txt), [source trees](trees-b5-arm64.txt) and [toolchain](BUILD-INFO-b5-arm64.txt) cover a4 and a5. Both revisions were built together for Arm, each on the same unmodified base. The rebuilt stock binary matched the original, all 14 entries in the first manifest were preserved, and both source trees matched the x86 builds.
