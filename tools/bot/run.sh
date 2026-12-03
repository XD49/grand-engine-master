#!/usr/bin/env bash
# Run one check against the open Unity editor (GrandEngine project, Unity 6000.6.10f1).
# Usage (Git Bash, from the repo root):  ./tools/bot/run.sh tutorial
#                                        ./tools/bot/run.sh bot [minutes] [speed] [knob=value ...]
# Logs land in reports/playtest/<date>_<check>.txt / .jsonl
set -e
here="$(cd "$(dirname "$0")" && pwd)"
root="$(cd "$here/../.." && pwd)"
check="${1:-tutorial}"
case "$check" in
  tutorial) src="$(cat "$here/tutorial.cs")"; tmo=120 ;;
  bench)    src="$(cat "$here/factory_bench.cs")"; tmo=300 ;;
  views)    src="$(cat "$here/views.cs")"; tmo=150 ;; # rebuild step 1: screenshot pass of the split views (reports/playtest/<date>_views_*.png) # rebuild step 0: the fixed-tick factory bench (golden numbers)
  bot)      shift; m=20; s=8; sets=""; tag=""; n=0
            # positional: [minutes] [speed]; any key=value sets a knob for this run (live knobs only: raid, bot and fight knobs;
            # world-build knobs such as frozen_slots or world_seed need knobs.csv, the world is built before the bot starts)
            for a in "$@"; do
              case "$a" in
                *=*) k="${a%%=*}"; v="${a#*=}"; sets="${sets}GrandEngine.Knobs.Set(\"$k\", ${v}f); "; tag="${tag}_${k}-${v}" ;;
                *) n=$((n+1)); if [ $n -eq 1 ]; then m="$a"; else s="$a"; fi ;;
              esac
            done
            src="$(sed -e "s/const float MINUTES = 20f, SPEED = 8f;/const float MINUTES = ${m}f, SPEED = ${s}f;/" -e "s|// KNOBS|${sets}|" -e "s|const string TAG = \"\";|const string TAG = \"${tag}\";|" "$here/bot_run.cs")"
            tmo=$(( m * 60 / s * 3 + 180 )) ;;
  *) echo "unknown check: $check (tutorial | bench | views | bot)"; exit 1 ;;
esac
cd "$root/GrandEngine"
unity recompile . >/dev/null
unity command editor.playmode stop >/dev/null 2>&1 || true
unity command editor.playmode start >/dev/null
unity command script eval "$src" --timeout "$tmo"
unity command editor.playmode stop >/dev/null 2>&1 || true
