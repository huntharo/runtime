#!/usr/bin/env bash
# Functional checks, one process per setting. Run after building a test runtime with worker request deferral.
set -euo pipefail
cd "$(dirname "$0")"
arms=${ARMS:-"$(cd ../.. && pwd)/artifacts/tp-arms"}
runtime="$arms/${1:?Specify a runtime with worker request deferral}/dotnet"
test -x "$runtime"
dotnet build -c Release >&2
for mode in default 0 1 2; do
    if [[ $mode == default ]]; then
        unset DOTNET_ThreadPool_WorkerRequestDeferral
    else
        export DOTNET_ThreadPool_WorkerRequestDeferral="$mode"
    fi
    for n in 1 2 16; do
        expected=$mode
        if [[ $mode == default ]]; then
            if [[ $n == 1 ]]; then expected=0; else expected=2; fi
        fi
        printf 'requested=%s\t' "$mode"
        DOTNET_PROCESSOR_COUNT="$n" perl -e 'alarm 30; exec @ARGV' "$runtime" \
            bin/Release/net8.0/deferral-check.dll "$n" "$expected"
    done
done
