#!/usr/bin/env bash
# The Lead rings the director's bell.
# Usage: bash tools/notify/ring.sh "3 cards wait for you: radar, sound, sheet"
# It writes one line to the small branch "notify" on GitHub, without touching
# the working files or the current branch. bell-watch.ps1 on his PC hears it.
set -e
msg="$1"
[ -z "$msg" ] && { echo "give the message as the first argument"; exit 2; }
cd "$(dirname "$0")/../.."
stamp="$(date '+%Y-%m-%d %H:%M')"
# Second word "board": the bell also opens the Approval Board, which reads the cards aloud.
mark=""; [ "$2" = "board" ] && mark="@board"
blob=$(printf '%s\n%s\n(%s)\n' "$msg" "$mark" "$stamp" | git hash-object -w --stdin)
tree=$(printf '100644 blob %s\tping.txt\n' "$blob" | git mktree)
commit=$(git commit-tree "$tree" -m "bell: $stamp")
git push -q -f origin "$commit:refs/heads/notify"
echo "rang: $msg"
