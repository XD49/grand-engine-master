#!/bin/bash
# For the LAPTOP and the OFFICE PC, after the home PC is switched.
# Use, from inside the main clone:  bash 5-switch-other-pc.sh https://github.com/XD49/<new-name>.git
# Needs: every commit was pushed before the freeze (so each local branch has the same name on the server).
# No file on disk is changed or deleted: only git's pointers move.
set -e
NEW="$1"
[ -n "$NEW" ] || { echo "STOP: give the new repository address"; exit 1; }
{ git for-each-ref --format='ref %(refname) %(objectname)' refs/heads
  git worktree list --porcelain | awk '/^worktree /{w=substr($0,10)} /^HEAD /{print "worktree "$2" "w}'; } > ../switch_restore_$(date +%Y%m%d-%H%M%S).txt
git remote set-url origin "$NEW"
GIT_LFS_SKIP_SMUDGE=1 git fetch --prune origin '+refs/heads/*:refs/remotes/origin/*'

git worktree list --porcelain | awk '/^worktree /{print substr($0,10)}' | while read -r w; do
  [ -d "$w" ] || continue
  b=$(git -C "$w" symbolic-ref -q --short HEAD || true)
  if [ -n "$b" ] && git rev-parse -q --verify "refs/remotes/origin/$b" >/dev/null; then
    git -C "$w" reset -q "origin/$b" && echo "moved: $w ($b)"
  else
    echo "NOT MOVED (no branch of that name on the server, or detached): $w"
  fi
done
git for-each-ref --format='%(refname:short)' refs/heads | while read -r b; do
  if git rev-parse -q --verify "refs/remotes/origin/$b" >/dev/null; then
    if [ "$(git rev-parse "$b")" != "$(git rev-parse "origin/$b")" ]; then git update-ref "refs/heads/$b" "origin/$b" 2>/dev/null || echo "left (checked out): $b"; fi
  else
    echo "NOT MOVED branch (not on the server): $b"
  fi
done
echo "DONE. Mail the NOT MOVED lines to the home Lead. Do not pull big files until the Lead says step 4 is done."
