#!/usr/bin/env bash
# Run one check against the open Unity editor (GrandEngine project, Unity 6000.6.10f1).
# Usage (Git Bash, from the repo root):  ./tools/bot/run.sh tutorial
#                                        ./tools/bot/run.sh bot [minutes] [speed] [knob=value ...]
#                                        ./tools/bot/run.sh tests   (domain reload, then the GrandEngine.Tests edit-mode tests)
# Logs land in reports/playtest/<date>_<check>.txt / .jsonl
set -e
here="$(cd "$(dirname "$0")" && pwd)"
root="${GE_ROOT:-$(cd "$here/../.." && pwd)}" # GE_ROOT: run a check in another checkout (stress night)
check="${1:-tutorial}"
# 12-05: play mode leaves statics behind (destroyed Sfx AudioSource on EngineView.OnIgnited, the Z2 tray layout), so edit-mode tests run
# right after a bot run failed 7 of 60. Reload the domain (and wait for the editor to come back) before tests and after each play run.
reload_domain() {
  unity command script eval "UnityEditor.EditorUtility.RequestScriptReload(); return 0;" >/dev/null 2>&1 || true
  for i in $(seq 1 60); do sleep 2; unity recompile . >/dev/null 2>&1 && return 0; done
  echo "domain reload: the editor did not come back in 120 s"; return 1
}
if [ "$check" = tests ]; then
  cd "$root/GrandEngine"
  unity command editor.playmode stop >/dev/null 2>&1 || true
  reload_domain
  out="$(unity command test run --mode editor --filter GrandEngine.Tests --timeout 600 2>&1 || true)"
  echo "$out" | grep " Failed " || true
  failed=$(echo "$out" | grep -c " Failed " || true)
  echo "tests: passed $(echo "$out" | grep -c " Passed ") failed $failed"
  [ "$failed" -eq 0 ] && exit 0; exit 1 # c4-d3 review item 8: a failed test makes the exit code non-zero
fi
case "$check" in
  tutorial) src="$(cat "$here/tutorial.cs")"; tmo=120 ;;
  bench)    src="$(cat "$here/factory_bench.cs")"; tmo=300 ;;
  views)    src="$(cat "$here/views.cs")"; tmo=150 ;; # rebuild step 1: screenshot pass of the split views (reports/playtest/<date>_views_*.png) # rebuild step 0: the fixed-tick factory bench (golden numbers)
  fight)    src="$(cat "$here/fight.cs")"; tmo=150 ;; # third person part 1: fight-mode smoke test (fight key, raid, shoot, leave, ToEngine)
  third)    src="$(cat "$here/third.cs")"; tmo=200 ;; # third person part 2: walk / build / fight / ignite pass with screenshots
  stress)   v="${2:-rebuild}"; k=R; [ "$v" = night ] && k=N # day 14 speed pass: the stress map; "night" for the step-0 game (GE_ROOT=its checkout)
            src="$(sed -e "s|^//$k ||" -e "/^\/\/[RN] /d" -e "s|const string VARIANT = \"?\";|const string VARIANT = \"$v\";|" -e "s|const float SIZE = -1f;|const float SIZE = ${3:--1}f;|" "$here/stress.cs")"; tmo=1800 ;; # M1 v2 C1-3: stress rebuild <size> (1, 5, 20; default the knob stress_size)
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
unity command editor.playmode start >/dev/null
unity command script eval "$src" --timeout "$tmo"
unity command editor.playmode stop >/dev/null 2>&1 || true
reload_domain || true
