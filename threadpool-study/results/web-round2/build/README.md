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

## R5 on stock

The [standalone patch](../../../websvc/aws/patches3/defer5-base.patch) has SHA-256 `2d3cceaf6d00fa4547ab743df549b4d32391027be4d97b0210e729969c796a1f`. Applying it directly to stock gives Git tree `3173df944eacfddbdcff9dbb24c07daa1562c490`. This port takes the standalone R3 hooks, adds the same conditional parking decision as R4 and adds R5’s check for work done after enqueue. It preserves stock’s semaphore, backoff and spin configuration. The worker may still call the existing `WaitNoSpin` for an individual wait. The port needs eight CoreLib files because stock lacks hooks that #138808 supplies to the four-file stacked version.

The [source table](../../../REPORT-web.md#evidence-and-reproducibility) identifies all four trees. Each b7 bundle uses four new Linux Release CoreLibs, the original b5 native runtime and shared frameworks, the same service archive, the same driver and the same TCP data stub. Only the CoreLib changes within each pair.

* x86 has an [archive digest](bundle-b7-x64.sha) and [manifest](SHA256SUMS-b7-x64.txt).
* Arm has an [archive digest](bundle-b7-arm64.sha) and [manifest](SHA256SUMS-b7-arm64.txt).

We cross-compiled all four controls for each target on an Arm Mac using the existing Release Crossgen2, JIT and JIT interface from this runtime. The host libraries went into the target's `artifacts/bin/coreclr/linux.$arch.Release/arm64/` directory. The target architectures were `x64` and `arm64`. The trim directory was padded so the absolute PDB filename matched the length used in the previous Linux builds, 122 bytes on x64 and 124 on Arm. For each source tree the build command was

```sh
./build.sh clr.corelib+clr.nativecorelib -os linux -arch "$arch" -rc Release -lc Release \
    "/p:ILLinkTrimOutputPath=$trim_dir" /m:8 /nr:false
```

The [byte comparison](corelib-parity.json) records independent hashes for all six controls with previous Linux builds. Each matched its earlier copy except for 171–174 bytes of PE and CodeView timestamps, PDB identifiers, paths and hashes, perf map IDs and the module version ID. Every other byte, including the compiled instructions, matched. The [verifier](../../../websvc/aws/compare_corelib.py) reads the debug directory and metadata streams directly and fails on any difference outside those fields. It does not edit the images. There was no previous standalone R5 binary.

```sh
python3 aws/compare_corelib.py local-state/bundles5 local-state/bundles7
```

The [functional checks](standalone-checks.txt) ran on the Mac. The only failing library test was the same starvation case at 36 simulated processors seen with stock and the other builds. All 12 mode and blocking checks completed. No local timings enter these comparisons.
