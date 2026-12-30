#!/bin/bash
# suites.sh ARM [OUTDIR] : the five library suites concurrently on one test runtime; one summary line per suite
H=$(cd "$(dirname "$0")" && pwd); O=${2:-$(mktemp -d)}; echo "logs in $O"
for t in System.Threading.ThreadPool.Tests System.Collections.Concurrent.Tests System.Threading.Tests System.Threading.Channels.Tests System.Threading.Tasks.Tests; do
 ( perl -e 'alarm 170; exec @ARGV' $H/rt.sh $1 $t -xml $O/$1-$t.xml > $O/$1-$t.log 2>&1; r=$?; echo "$1 $t rc=$r $(grep -E '  Total: ' $O/$1-$t.log | sed 's/.*Total/Total/')" ) & done; wait
