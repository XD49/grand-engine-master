#!/bin/bash
# OFFICE-RETEST-4 batch: one Unity at a time, a new Unity start each run. Restores the old test saves before each run.
R="/d/Game Dev/Grand Engine Master/office-runs"; P="/d/Game Dev/Grand Engine Master/GE-play-office"
A="$R/aside/saves-before-ft3"; U="C:/Users/<user>/AppData/LocalLow/DefaultCompany/Grand Engine (graybox)"
one() { # tag seed mode full fps flags...
  local tag=$1 seed=$2 mode=$3 full=$4 fps=$5; shift 5
  while tasklist //FI "IMAGENAME eq Unity.exe" | grep -qi unity.exe; do sleep 10; done
  rm -rf "$P/GrandEngine/Temp/__Backupscenes" "$P/GrandEngine/Temp/UnityLockfile"
  cp "$A/survival_one_debug.sav" "$U/"; cp "$A/world_seed1.sav" "$U/Survival/"
  echo "$(date +%T) start $tag" >> "$R/retest4/batch.txt"
  powershell -NoProfile -Command "\$env:CW61_MODE='$mode'; \$env:CW61_FULL='$full'; \$env:CW61_FPS='$fps'; & 'D:/Game Dev/Grand Engine Master/office-runs/run61.ps1' $tag $seed $*" >> "$R/retest4/batch_out.txt" 2>&1
  echo "$(date +%T) end $tag" >> "$R/retest4/batch.txt"
}
for s in $SEEDS; do
  if [ -n "$ONLY" ]; then one $ONLY $s none 1 0 -cw61; continue; fi
  one s${s}_full $s none 1 0 -cw61
  one s${s}_wm1 $s wmouse 0 0 -cw61
  one s${s}_wm2 $s wmouse 0 0 -cw61
done
if [ "$GATES" = 1 ]; then
  for n in 1 2 3; do one cw30_r$n 1 none 0 1 -cw30 -cwSleeper 1 -cwRun $n; done
  for n in 1 2 3; do one cw39_r$n 1 none 0 1 -cw31 -cw39; done
fi
echo "$(date +%T) BATCH DONE" >> "$R/retest4/batch.txt"
