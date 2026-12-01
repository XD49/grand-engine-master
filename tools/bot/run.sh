#!/usr/bin/env bash
# Run one check against the open Unity editor (GrandEngine project, Unity 6000.6.10f1).
# Usage (Git Bash, from the repo root):  ./tools/bot/run.sh tutorial
#                                        ./tools/bot/run.sh bot [minutes] [speed]
# Logs land in reports/playtest/<date>_<check>.txt / .jsonl
set -e
here="$(cd "$(dirname "$0")" && pwd)"
root="$(cd "$here/../.." && pwd)"
check="${1:-tutorial}"
case "$check" in
  tutorial) src="$(cat "$here/tutorial.cs")"; tmo=120 ;;
  bot)      m="${2:-20}"; s="${3:-8}"
            src="$(sed "s/const float MINUTES = 20f, SPEED = 8f;/const float MINUTES = ${m}f, SPEED = ${s}f;/" "$here/bot_run.cs")"
            tmo=$(( m * 60 / s * 3 + 180 )) ;;
  *) echo "unknown check: $check (tutorial | bot)"; exit 1 ;;
esac
cd "$root/GrandEngine"
unity recompile . >/dev/null
unity command editor.playmode stop >/dev/null 2>&1 || true
unity command editor.playmode start >/dev/null
unity command script eval "$src" --timeout "$tmo"
unity command editor.playmode stop >/dev/null 2>&1 || true
