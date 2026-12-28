#!/usr/bin/env bash
# TRUNK-GATE-1 (office Coder, 29 Dec 2026): the one gate every merge into survival/trunk-next must pass.
#   bash tools/studio/trunk-gate.sh                 run the gate on this checkout (batch, -nographics, no window)
#   bash tools/studio/trunk-gate.sh --steps FILE    run the steps listed in FILE instead (same format as STEPS below; used for the nightly list)
#   bash tools/studio/trunk-gate.sh --list          print the steps and exit
# Unity: $UNITY if set, else the version in GrandEngine/ProjectSettings/ProjectVersion.txt from the Unity Hub's usual places.
# Prints one line per step, ends GATE GREEN or GATE RED, exit 0 or 1, writes reports/gate/<commit>.txt.
# A step that did not start, timed out, left no log or no pass line is RED. Nothing here is written for one PC.
set -u
ROOT="$(git rev-parse --show-toplevel 2>/dev/null)" || { echo "GATE RED: not inside a git checkout"; exit 1; }
PROJ="$ROOT/GrandEngine"
STEPFILE=""; LISTONLY=0
while [ $# -gt 0 ]; do case "$1" in --steps) STEPFILE="$2"; shift 2;; --list) LISTONLY=1; shift;; *) echo "unknown argument $1"; exit 2;; esac; done

# ---- the steps: name | timeout seconds | batch arguments | the line that must be in the log for green ----
# compile: no method, Unity opens the project and quits; green = exit 0 and no compile error.
# Every other step: an existing batch entry of the play branch, exit code 0 and its own pass line.
read -r -d '' STEPS <<'EOF'
compile|900|-quit|
seed1-start|900|-executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cwSeed 1 -cw38 -cwQuiet15 -cwQuietStand -cwQuietMin 1|RESULT cwQuiet15 seed 1: PASS
plain-start-walk|600|-executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cwSeed 1 -cw31 -cw37|RESULT cw37 seed 1: PASS
player-rig|600|-executeMethod GE.Survival.Playground.EditorTools.PlayerRigGate.Gate|PLAYER RIG GATE PASSED
EOF
if [ -n "$STEPFILE" ]; then STEPS="$(tr -d '\r' < "$STEPFILE" | grep -v '^\s*#' | grep -v '^\s*$')"; fi
if [ "$LISTONLY" = 1 ]; then echo "$STEPS"; exit 0; fi

# ---- Unity ----
VER="$(sed -n 's/^m_EditorVersion: *//p' "$PROJ/ProjectSettings/ProjectVersion.txt" | tr -d '\r')"
find_unity() {
  if [ -n "${UNITY:-}" ]; then echo "$UNITY"; return; fi
  local c
  for c in "/c/Program Files/Unity/Hub/Editor/$VER/Editor/Unity.exe" "/d/Program Files/Unity/Hub/Editor/$VER/Editor/Unity.exe" \
           "${PROGRAMFILES:-/c/Program Files}/Unity/Hub/Editor/$VER/Editor/Unity.exe" \
           "/Applications/Unity/Hub/Editor/$VER/Unity.app/Contents/MacOS/Unity" "$HOME/Unity/Hub/Editor/$VER/Editor/Unity"; do
    [ -x "$c" ] && { echo "$c"; return; }
  done
  # the Hub's own other install folder, if one is set
  local sec="${APPDATA:-$HOME/.config}/UnityHub/secondaryInstallPath.json"
  if [ -f "$sec" ]; then c="$(tr -d '"\r\n' < "$sec")"; c="$(cygpath -u "$c" 2>/dev/null || echo "$c")/$VER/Editor/Unity.exe"; [ -x "$c" ] && { echo "$c"; return; }; fi
}
U="$(find_unity)"
COMMIT="$(git -C "$ROOT" rev-parse --short=9 HEAD)"
DIRTY="$(git -C "$ROOT" status --porcelain -- GrandEngine/Assets GrandEngine/ProjectSettings GrandEngine/Packages | head -1)"
[ -n "$DIRTY" ] && COMMIT="$COMMIT-dirty"
OUTDIR="$ROOT/reports/gate"; LOGDIR="$OUTDIR/logs/$COMMIT"; mkdir -p "$LOGDIR"
OUT="$OUTDIR/$COMMIT.txt"; : > "$OUT"
say() { echo "$1"; echo "$1" >> "$OUT"; }
say "TRUNK GATE $COMMIT on $(git -C "$ROOT" rev-parse --abbrev-ref HEAD), $(date '+%Y-%m-%d %H:%M'), Unity $VER"
if [ -z "$U" ] || [ ! -x "$U" ]; then say "RED   unity: Unity $VER not found (set UNITY to its path)"; say "GATE RED"; exit 1; fi
if [ -f "$PROJ/Temp/UnityLockfile" ] && ! rm -f "$PROJ/Temp/UnityLockfile" 2>/dev/null; then say "RED   unity: another Unity has this project open"; say "GATE RED"; exit 1; fi

# the checks write their own report files and some write game assets (the anim check rewrites AnimSettings.asset):
# remember what was already changed, put back after each step whatever a step changed (tracked files only)
BEFORE="$(git -C "$ROOT" status --porcelain --untracked-files=no | cut -c4-)"
put_back() {
  local f changed=""
  while IFS= read -r f; do [ -z "$f" ] && continue; printf '%s\n' "$BEFORE" | grep -qxF "$f" && continue; git -C "$ROOT" checkout -q -- "$f" 2>/dev/null && changed="$changed $f"; done <<< "$(git -C "$ROOT" status --porcelain --untracked-files=no | cut -c4-)"
  [ -n "$changed" ] && echo "      (put back what the step wrote:$(echo "$changed" | wc -w | tr -d ' ') files)" >> "$OUT"
}
RED=0; NOCODE=""; T_ALL=$SECONDS
while IFS='|' read -r NAME TMO ARGS PASS; do
  [ -z "$NAME" ] && continue
  LOG="$LOGDIR/$NAME.log"; rm -f "$LOG"; T0=$SECONDS
  if [ -n "$NOCODE" ]; then say "RED   $NAME (0 s): not run, $NOCODE"; RED=1; continue; fi
  # shellcheck disable=SC2086
  ( timeout -k 30 "$TMO" "$U" -batchmode -nographics -projectPath "$PROJ" -logFile "$LOG" $ARGS > /dev/null 2>&1 ) 2>/dev/null; CODE=$?
  DT=$((SECONDS - T0)); WHY=""
  if [ "$CODE" = 124 ] || [ "$CODE" = 137 ]; then WHY="timed out after ${TMO} s"
  elif [ "$CODE" = 139 ] || grep -q "Received signal SIGSEGV\|Crash!!!" "$LOG" 2>/dev/null; then WHY="Unity crashed$(grep -q 'Camera:Render' "$LOG" && echo ' in Camera.Render (this check needs graphics: it is not a -nographics check)')"
  elif [ ! -s "$LOG" ]; then WHY="no log (Unity did not start?)"
  elif grep -q "error CS[0-9]" "$LOG"; then WHY="compile error: $(grep -m1 'error CS[0-9]' "$LOG" | sed 's/^.*Assets[\\/]//' | cut -c1-220)"
  elif grep -q "Scripts have compiler errors" "$LOG"; then WHY="Scripts have compiler errors"
  elif grep -q "another Unity instance is running\|It looks like another Unity instance" "$LOG"; then WHY="another Unity has this project open"
  elif grep -q "^SHEET REFUSED" "$LOG"; then WHY="$(grep -m1 '^SHEET REFUSED' "$LOG" | cut -c1-200)"
  elif [ "$NAME" = seed1-start ] && grep -qE "^[A-Za-z0-9_.]*Exception: " "$LOG"; then WHY="exception: $(grep -m1 -E '^[A-Za-z0-9_.]*Exception: ' "$LOG" | cut -c1-200)"
  elif [ "$CODE" != 0 ]; then WHY="exit code $CODE$(grep -m1 -E '^(RESULT|.*FAILED)' "$LOG" | cut -c1-160 | sed 's/^/: /')"
  elif [ -n "$PASS" ] && ! grep -qF "$PASS" "$LOG"; then WHY="its pass line is missing ($PASS)"
  fi
  if [ -z "$WHY" ]; then say "GREEN $NAME (${DT} s)"; else say "RED   $NAME (${DT} s): $WHY"; RED=1; [ "$NAME" = compile ] && NOCODE="the compile step is red"; fi
  put_back
done <<< "$STEPS"
say "all steps: $((SECONDS - T_ALL)) s; logs in reports/gate/logs/$COMMIT/"
if [ "$RED" = 0 ]; then say "GATE GREEN"; exit 0; else say "GATE RED"; exit 1; fi
