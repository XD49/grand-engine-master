#!/usr/bin/env bash
# M1 bot suite (Systems "M1 pack v01" section 5, office/systems 5eaa0a36): M1-T (the first 10 min) and M1-R (raid rhythm, 0-60 min).
# Usage: ./tools/bot/run.sh m1t [knob=value ...]   |   ./tools/bot/run.sh m1r [knob=value ...]
# Runs today's bot (tutorial off) once per world seed (SEEDS, default "1 2 3 4"; world_seed 0 means "a new world each start", so
# the pack's seeds 0-3 are world_seed 1-4 here). world_seed is a world-build knob: knobs.csv gets the seed for each run and is put
# back byte for byte afterwards (also on error). Report only: no tuning. Summary: reports/playtest/<date>_m1t.txt or _m1r.txt
set -e
here="$(cd "$(dirname "$0")" && pwd)"
root="${GE_ROOT:-$(cd "$here/../.." && pwd)}"
mode="$1"; shift
case "$mode" in m1t) min=10 ;; m1r) min=60 ;; m1f) min=40 ;; *) echo "m1.sh: m1t, m1r or m1f"; exit 1 ;; esac # m1f: fight length, downs, raids held (brief 12c step 14)
seeds="${SEEDS:-1 2 3 4}"
csv="$root/GrandEngine/Assets/_Game/Resources/Data/knobs.csv"
bak="$(mktemp)"; cp "$csv" "$bak"
trap 'cp "$bak" "$csv"; rm -f "$bak"' EXIT
files=()
for s in $seeds; do
  sed -i "s/^world_seed,[^,]*,/world_seed,$s,/" "$csv"
  out="$(bash "$here/run.sh" bot "$min" 8 "$@" "m1_seed=$s" 2>&1)"
  f="$(echo "$out" | grep -o "wrote .*\.txt" | tail -1 | sed -e 's/^wrote //' -e 's|\.txt$||')"
  echo "seed $s: $f"
  files+=("$f")
done
cp "$bak" "$csv"
stamp="$(date +%Y-%m-%d_%H-%M)"; tag="$(echo "$@" | tr " =" "_-")"
python "$here/m1_report.py" "$mode" "${files[@]}" | tee "$root/reports/playtest/${stamp}_${mode}${tag:+_$tag}.txt"
