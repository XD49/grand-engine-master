#!/usr/bin/env bash
# REWORK-1 1a: compare two thing dumps (Items/Editor/ThingDump.cs). Green only when every thing value reads the same.
#   tools/studio/thing-dump-compare.sh BEFORE AFTER [IGNORE-REGEX]
#   IGNORE-REGEX drops lines a commit changes on purpose (named in its report), e.g. 'axeDurability'.
set -u; A="$1"; B="$2"; X="${3:-}"
[ -s "$A" ] && [ -s "$B" ] || { echo "RED   thing-dump: a dump is missing or empty ($A, $B)"; exit 1; }
keep() { tr -d '\r' < "$1" | { if [ -n "$X" ]; then grep -Ev -- "$X"; else cat; fi; }; }
na=$(keep "$A" | grep -c .); nb=$(keep "$B" | grep -c .); d=$(diff <(keep "$A") <(keep "$B"))
if [ -z "$d" ]; then echo "GREEN thing-dump: all $na lines read the same before and after${X:+ (left out on purpose: $X)}"; exit 0; fi
echo "RED   thing-dump: $(echo "$d" | grep -c '^[<>]') lines differ ($na before, $nb after):"; echo "$d" | grep '^[<>]' | sed 's/^</  before:/; s/^>/  after: /' | head -40; exit 1
