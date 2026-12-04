#!/usr/bin/env bash
# Run one check against the open Unity editor (GrandEngine project, Unity 6000.6.10f1).
# Usage (Git Bash, from the repo root):  ./tools/bot/run.sh tutorial
#                                        ./tools/bot/run.sh bot [minutes] [speed] [knob=value ...]
# Logs land in reports/playtest/<date>_<check>.txt / .jsonl
set -e
here="$(cd "$(dirname "$0")" && pwd)"
root="${GE_ROOT:-$(cd "$here/../.." && pwd)}" # GE_ROOT: run a check in another checkout (stress night)
check="${1:-tutorial}"
case "$check" in
  tutorial) src="$(cat "$here/tutorial.cs")"; tmo=120 ;;
  bench)    src="$(cat "$here/factory_bench.cs")"; tmo=300 ;;
  views)    src="$(cat "$here/views.cs")"; tmo=150 ;; # rebuild step 1: screenshot pass of the split views (reports/playtest/<date>_views_*.png) # rebuild step 0: the fixed-tick factory bench (golden numbers)
  fight)    src="$(cat "$here/fight.cs")"; tmo=150 ;; # third person part 1: fight-mode smoke test (fight key, raid, shoot, leave, ToEngine)
  third)    src="$(cat "$here/third.cs")"; tmo=200 ;; # third person part 2: walk / build / fight / ignite pass with screenshots
  greybox)  src="$(cat "$here/greybox.cs")"; tmo=200 ;; # office brief 12 item 3: the M1 grey boxes on every kind, iso + eye height (reports/playtest/<date>_greybox_*.png)
  sound12)  src="$(cat "$here/sound12.cs")"; tmo=90 ;; # brief 12c step 12: the raider sound hooks on set B (move-loop cap, steps, tell dip, wall break)
  m1t|m1r|m1f) exec bash "$here/m1.sh" "$@" ;; # brief 12c step 13: Systems M1 pack v01 section 5, M1-T / M1-R on 4 world seeds (report only)
  rigs)     src="$(cat "$here/rigs.cs")"; tmo=120 ;; # office brief 12 item 4: the Siphon / Glowplug rigs, each take pictured (reports/playtest/<date>_rigs_*.png)
  stress)   v="${2:-rebuild}"; k=R; [ "$v" = night ] && k=N # day 14 speed pass: the stress map; "night" for the step-0 game (GE_ROOT=its checkout)
            src="$(sed -e "s|^//$k ||" -e "/^\/\/[RN] /d" -e "s|const string VARIANT = \"?\";|const string VARIANT = \"$v\";|" "$here/stress.cs")"; tmo=600 ;;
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
  *) echo "unknown check: $check (tutorial | bench | views | fight | third | stress [rebuild|night] | bot)"; exit 1 ;;
esac
cd "$root/GrandEngine"
unity recompile . >/dev/null
unity command editor.playmode stop >/dev/null 2>&1 || true
# brief 12c: wait until Play mode has really stopped, so back-to-back runs start from a fresh world (a bot 20 x2 once carried on the first world)
for i in $(seq 60); do unity command editor.status 2>/dev/null | grep -q "playMode: stopped" && break; sleep 0.5; done
unity command editor.playmode start >/dev/null
for i in $(seq 60); do unity command editor.status 2>/dev/null | grep -q "playMode: playing" && break; sleep 0.5; done
unity command script eval "$src" --timeout "$tmo"
unity command editor.playmode stop >/dev/null 2>&1 || true
