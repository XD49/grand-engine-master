#!/usr/bin/env bash
# Mirror the home Lead's memory into git (reports/shared-memory/) so the office can read it.
# One-way: home memory -> git. The office reads it and never edits it (it mails corrections instead).
# Redacts e-mail addresses. Usage: bash tools/studio/sync-memory.sh   (then commit + push)
set -euo pipefail
SRC="$HOME/.claude/projects/D--Game-Dev-Dopamine-Factory/memory"
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
DST="$ROOT/reports/shared-memory"
mkdir -p "$DST"
# remove mirrored files whose memory was deleted (keep README.md)
for f in "$DST"/*.md; do
  [ -e "$f" ] || continue
  b="$(basename "$f")"
  [ "$b" = "README.md" ] && continue
  [ -e "$SRC/$b" ] || rm -f "$f"
done
for f in "$SRC"/*.md; do
  sed -E 's/[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}/[email removed]/g' "$f" > "$DST/$(basename "$f")"
done
echo "mirrored $(ls "$SRC"/*.md | wc -l) memory files to reports/shared-memory/"
