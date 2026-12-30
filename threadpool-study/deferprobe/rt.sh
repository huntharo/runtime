#!/bin/bash
# rt.sh ARM TESTNAME [args] : run a built library test assembly on the test runtime $ARMS/ARM (ARMS defaults to artifacts/tp-arms)
R=$(cd "$(dirname "$0")/../.." && pwd); : "${ARMS:=$R/artifacts/tp-arms}"
arm=$1; t=$2; shift 2; cd "$R"/artifacts/bin/$t/Release/net12.0* || exit 9
exec "$ARMS/$arm/dotnet" exec --runtimeconfig $t.runtimeconfig.json --depsfile $t.deps.json "$HOME/.nuget/packages/xunit.runner.console/2.9.3/tools/netcoreapp2.0/xunit.console.dll" $t.dll -nologo -nocolor -notrait category=failing -notrait category=OuterLoop "$@"
