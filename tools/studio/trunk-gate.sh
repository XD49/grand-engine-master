#!/usr/bin/env bash
# TRUNK-GATE-1 (office Coder, 29 Dec 2026): the one gate every merge into survival/trunk-next must pass.
#   bash tools/studio/trunk-gate.sh                 run the gate on this checkout's last commit (batch, -nographics, no window)
#   bash tools/studio/trunk-gate.sh --steps FILE    run the steps listed in FILE instead (same format as STEPS below; used for the nightly list)
#   bash tools/studio/trunk-gate.sh --list          print the steps and exit
#   bash tools/studio/trunk-gate.sh --commit REV    test another commit, e.g. --commit origin/survival/sleeper-1 (the steps are this file's)
#   ... --tests "ASM;ASM" [--baseline FILE]          also run those EditMode test assemblies; the failed tests are listed in reports/gate/<commit>-tests.txt;
#                                                    with a baseline (such a list from the trunk) only a failure NOT in it is red, else every failure is red
# Unity: $UNITY if set, else the version in GrandEngine/ProjectSettings/ProjectVersion.txt from the Unity Hub's usual places.
# Prints one line per step, ends GATE GREEN or GATE RED, exit 0 or 1, writes reports/gate/<commit>.txt.
# A step that did not start, timed out, left no log or no pass line is RED. Nothing here is written for one PC.
# The gate never runs in your folder: it tests the COMMIT (HEAD) in its own checkout beside it, <this folder>-gate (or $TRUNK_GATE_DIR),
# made fresh at each run the way the director's laptop fetches (git checkout -f --detach <commit>, then every file git does not know
# is removed, except Unity's Library cache, kept so a run takes minutes). So a file that is not in git cannot make it green, a change
# you have not committed is not tested, and your own Unity can stay open.
set -u
ROOT="$(git rev-parse --show-toplevel 2>/dev/null)" || { echo "GATE RED: not inside a git checkout"; exit 1; }
PROJ="$ROOT/GrandEngine"
STEPFILE=""; LISTONLY=0; REV=HEAD; TESTS=""; BASE=""
while [ $# -gt 0 ]; do case "$1" in --steps) STEPFILE="$2"; shift 2;; --list) LISTONLY=1; shift;; --commit) REV="$2"; shift 2;; --tests) TESTS="$2"; shift 2;; --baseline) BASE="$2"; shift 2;; *) echo "unknown argument $1"; exit 2;; esac; done

# ---- the steps: name | timeout seconds | batch arguments | the line that must be in the log for green ----
# compile: no method, Unity opens the project and quits; green = exit 0 and no compile error.
# Every other step: an existing batch entry of the play branch, exit code 0 and its own pass line.
read -r -d '' STEPS <<'EOF'
compile|900|-quit|
seed1-start|900|-executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cwSeed 1 -cw38 -cwQuiet15 -cwQuietStand -cwQuietMin 1|RESULT cwQuiet15 seed 1: PASS
plain-start-walk|600|-executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cwSeed 1 -cw31 -cw37|RESULT cw37 seed 1: PASS
warmth-rays|600|-executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cwSeed 1 -cw32|RESULT cw32 seed 1:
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
COMMIT="$(git -C "$ROOT" rev-parse --short=9 "$REV^{commit}" 2>/dev/null)" || { echo "GATE RED: no commit $REV"; exit 1; }
LEFT="$(git -C "$ROOT" status --porcelain -- GrandEngine | grep -v 'GrandEngine/\.vsconfig\|GrandEngine/GrandEngine\.slnx' | wc -l | tr -d ' ')"
OUTDIR="$ROOT/reports/gate"; LOGDIR="$OUTDIR/logs/$COMMIT"; mkdir -p "$LOGDIR"
OUT="$OUTDIR/$COMMIT.txt"; : > "$OUT"
say() { echo "$1"; echo "$1" >> "$OUT"; }
say "TRUNK GATE $COMMIT ($(git -C "$ROOT" log -1 --format=%s "$COMMIT" | cut -c1-70)), $(date '+%Y-%m-%d %H:%M'), Unity $VER"
[ "$LEFT" != 0 ] && [ "$REV" = HEAD ] && say "      note: $LEFT changed or new files under GrandEngine in your folder are NOT tested (only the commit is)"
if [ -z "$U" ] || [ ! -x "$U" ]; then say "RED   unity: Unity $VER not found (set UNITY to its path)"; say "GATE RED"; exit 1; fi

# ---- the gate's own fresh checkout of the commit ----
GW="${TRUNK_GATE_DIR:-$(dirname "$ROOT")/$(basename "$ROOT")-gate}"; T0=$SECONDS
if ! git -C "$GW" rev-parse --git-dir > /dev/null 2>&1; then
  git -C "$ROOT" worktree add -q --detach "$GW" "$COMMIT" > /dev/null 2>&1 || { say "RED   fresh-checkout: could not make the gate's checkout at $GW"; say "GATE RED"; exit 1; }
  [ -d "$PROJ/Library" ] && cp -r "$PROJ/Library" "$GW/GrandEngine/Library"   # first time only: a warm start for Unity's cache (it is rebuilt from the files anyway)
fi
WHYC=""
git -C "$GW" checkout -q -f --detach "$COMMIT" > /dev/null 2>&1 || WHYC="git checkout -f --detach $COMMIT failed"
[ -z "$WHYC" ] && { git -C "$GW" clean -q -ffdx -e /GrandEngine/Library/ > /dev/null 2>&1 || WHYC="git clean failed"; }
[ -z "$WHYC" ] && [ "$(git -C "$GW" rev-parse --short=9 HEAD)" != "$COMMIT" ] && WHYC="the gate's checkout is not at $COMMIT"
[ -z "$WHYC" ] && [ -n "$(git -C "$GW" status --porcelain --ignored | grep -v '^!! GrandEngine/Library/$' | head -1)" ] && WHYC="files git does not know are left: $(git -C "$GW" status --porcelain --ignored | grep -v '^!! GrandEngine/Library/$' | head -3 | tr '\n' ' ')"
if [ -n "$WHYC" ]; then say "RED   fresh-checkout ($((SECONDS - T0)) s): $WHYC"; say "GATE RED"; exit 1; fi
say "GREEN fresh-checkout ($((SECONDS - T0)) s): $COMMIT checked out alone, nothing but git's files and Unity's Library cache"
PROJ="$GW/GrandEngine"
RED=0
# SWITCHES.md and the game's own list of the director's switches (the Sw rows each area registers, SHEET-READER-1) must name the same switches
SWMD="$GW/reports/gate/SWITCHES.md"
if [ -f "$SWMD" ]; then
  A="$(tr -d '\r' < "$SWMD" | grep -o 'Its name in the file:\*\* `[^`]*`' | sed 's/.*`\(.*\)`/\1/' | sort -u)"
  B="$(find "$GW/GrandEngine/Assets" -name '*.cs' -not -path '*/Tests/*' -exec cat {} + | tr -d '\r' | grep -o 'Sw\(<[^>]*>\|Static\)("[^"]*"' | sed 's/.*("\(.*\)"/\1/' | sort -u)"
  if [ "$A" = "$B" ]; then say "GREEN switches-list (0 s): SWITCHES.md and the game name the same $(echo "$B" | grep -c .) switches"
  else say "RED   switches-list (0 s): SWITCHES.md and the game's list differ: only on the page: $(comm -23 <(echo "$A") <(echo "$B") | tr '\n' ' ')only in the game: $(comm -13 <(echo "$A") <(echo "$B") | tr '\n' ' ')"; RED=1; fi
fi
# every sheet the game reads: each row has as many fields as its first line, no name twice, none empty (a text with a comma in it makes the game refuse the whole file)
SHN=0; SHBAD=""
for F in "$GW/GrandEngine/Assets/StreamingAssets/Balance/numbers.csv" "$GW/GrandEngine/Assets/StreamingAssets/Tables/"*.csv; do
  if [ ! -s "$F" ]; then SHBAD="$SHBAD$(basename "$F") is not there or empty; "; continue; fi
  SHN=$((SHN + 1)); SHBAD="$SHBAD$(tr -d '\r' < "$F" | awk -v f="$(basename "$F")" '
    { if (open) line = line " " $0; else { line = $0; at = NR }
      t = line; open = (f != "numbers.csv" && gsub(/"/, "\"", t) % 2); if (open) next
      if (f != "numbers.csv") gsub(/"[^"]*"/, "q", line)          # the tables may put a text in quotes, numbers.csv may not
      if (line ~ /^[ \t]*$/) next
      n = split(line, c, ","); if (!w) { w = n; next }
      if (n != w) { printf "%s line %d has %d fields, not %d; ", f, at, n, w; next }
      k = c[1]; gsub(/^[ \t]+|[ \t]+$/, "", k); if (k in s) printf "%s line %d: %s is there twice; ", f, at, k; s[k] = 1 }
    END { if (open) printf "%s line %d: a quote is never closed; ", f, at; if (!w) printf "%s is empty; ", f }')"
done
if [ -z "$SHBAD" ]; then say "GREEN sheet-rows (0 s): $SHN sheets, every row has the right number of fields"
else say "RED   sheet-rows (0 s): $(echo "$SHBAD" | cut -c1-600)"; RED=1; fi
if [ -f "$PROJ/Temp/UnityLockfile" ] && ! rm -f "$PROJ/Temp/UnityLockfile" 2>/dev/null; then say "RED   unity: another Unity has the gate's checkout open"; say "GATE RED"; exit 1; fi

NOCODE=""; T_ALL=$SECONDS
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
  elif grep -qE "^TABLE [^ ]+ refused" "$LOG"; then WHY="$(grep -m1 -E '^TABLE [^ ]+ refused' "$LOG" | cut -c1-200)"
  elif [ "$NAME" = seed1-start ] && ! grep -qE "^SHEET .* loaded" "$LOG"; then WHY="the game never said it loaded numbers.csv"
  elif [ "$NAME" = seed1-start ] && grep -qE "^[A-Za-z0-9_.]*Exception: " "$LOG"; then WHY="exception: $(grep -m1 -E '^[A-Za-z0-9_.]*Exception: ' "$LOG" | cut -c1-200)"
  elif [ "$CODE" != 0 ]; then WHY="exit code $CODE$(grep -m1 -E '^(RESULT|.*FAILED)' "$LOG" | cut -c1-160 | sed 's/^/: /')"
  elif [ -n "$PASS" ] && ! grep -qF "$PASS" "$LOG"; then WHY="its pass line is missing ($PASS)"
  fi
  if [ -z "$WHY" ]; then say "GREEN $NAME (${DT} s)"; else say "RED   $NAME (${DT} s): $WHY"; RED=1; [ "$NAME" = compile ] && NOCODE="the compile step is red"
    grep -E "^(CWPROBE |RIGGATE )?.{0,12}(FAIL|FAILED)" "$LOG" 2>/dev/null | head -4 | cut -c1-200 | sed 's/^/      fail line: /' >> "$OUT"; fi
done <<< "$STEPS"
if [ -n "$TESTS" ]; then
  T0=$SECONDS; XML="$LOGDIR/tests.xml"; TL="$OUTDIR/$COMMIT-tests.txt"; rm -f "$XML"
  if [ -n "$NOCODE" ]; then say "RED   tests (0 s): not run, $NOCODE"; RED=1
  else
    ( timeout -k 30 3600 "$U" -batchmode -nographics -projectPath "$PROJ" -logFile "$LOGDIR/tests.log" -runTests -testPlatform EditMode -assemblyNames "$TESTS" -testResults "$XML" > /dev/null 2>&1 ) 2>/dev/null; CODE=$?
    if [ ! -s "$XML" ]; then say "RED   tests ($((SECONDS - T0)) s): no results file (exit $CODE)"; RED=1
    else
      tr -d '\r' < "$XML" | grep -o '<test-case [^>]*' | grep 'result="Failed"' | sed 's/.*fullname="\([^"]*\)".*/\1/' | sort -u > "$TL"
      NT="$(tr -d '\r' < "$XML" | grep -o '<test-run [^>]*' | sed 's/.*total="\([0-9]*\)".*passed="\([0-9]*\)".*failed="\([0-9]*\)".*/\1 run, \2 passed, \3 failed/')"
      if [ -n "$BASE" ]; then NEW="$(tr -d '\r' < "$BASE" | sort -u | comm -13 - "$TL")"; else NEW="$(cat "$TL")"; fi
      if [ -z "$NEW" ]; then say "GREEN tests ($((SECONDS - T0)) s): $NT${BASE:+, no failure that the baseline does not have}"
      else say "RED   tests ($((SECONDS - T0)) s): $NT; new failures: $(echo "$NEW" | wc -l | tr -d ' ')"; echo "$NEW" | head -10 | sed 's/^/      failed: /' >> "$OUT"; echo "$NEW" | head -10 | sed 's/^/      failed: /'; RED=1; fi
    fi
  fi
fi
say "all steps: $((SECONDS - T_ALL)) s; logs in reports/gate/logs/$COMMIT/"
if [ "$RED" = 0 ]; then say "GATE GREEN"; exit 0; else say "GATE RED"; exit 1; fi
