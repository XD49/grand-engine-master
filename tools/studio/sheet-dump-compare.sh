#!/usr/bin/env bash
# SHEET-READER-1: compare two balance-sheet dumps (CrashWatch/Editor/SheetDump.cs). Green only when every row and switch reads the same value.
#   tools/studio/sheet-dump-compare.sh BEFORE AFTER
set -u; A="$1"; B="$2"
[ -s "$A" ] && [ -s "$B" ] || { echo "RED   sheet-dump: a dump is missing or empty ($A, $B)"; exit 1; }
na=$(grep -c . "$A"); nb=$(grep -c . "$B"); d=$(diff <(tr -d '\r' < "$A") <(tr -d '\r' < "$B"))
if [ -z "$d" ]; then echo "GREEN sheet-dump: all $na rows and switches read the same before and after"; exit 0; fi
echo "RED   sheet-dump: $(echo "$d" | grep -c '^[<>]') lines differ ($na before, $nb after):"; echo "$d" | grep '^[<>]' | sed 's/^</  before:/; s/^>/  after: /' | head -40; exit 1
