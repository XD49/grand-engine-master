#!/bin/bash
# STEP 3. Run by the director on the HOME PC after step 2 said PUSH OK.
# Moves D:\Game Dev\Dopamine Factory and all its work folders onto the rewritten history.
# No file on disk is changed or deleted: only git's pointers move. Unity Library folders stay.
# Everything it changes is written first to $CLEAN/home_restore.txt so it can be put back.
set -e
CLEAN="${CLEAN:-C:/GE-clean}"
HOME_REPO="${HOME_REPO:-D:/Game Dev/Dopamine Factory}"
WORK="${WORK:-$CLEAN/ge-clean.git}"
MAP="$WORK/filter-repo/commit-map"
NEW="$(cat "$CLEAN/new_url.txt")"
grep -q "PUSH OK" $CLEAN/step2_result.txt || { echo "STOP: step 2 did not say PUSH OK"; exit 1; }
[ -f "$MAP" ] || { echo "STOP: commit map not found"; exit 1; }
cd "$HOME_REPO"

echo "1/5 save the way back"
{ git for-each-ref --format='ref %(refname) %(objectname)' refs/heads
  git worktree list --porcelain | awk '/^worktree /{w=substr($0,10)} /^HEAD /{print "worktree "$2" "w}'; } > $CLEAN/home_restore.txt
git remote get-url origin > $CLEAN/home_old_url.txt

echo "2/5 point origin at the new repository and take the rewritten history from the local copy (fast)"
git remote set-url origin "$NEW"
git fetch --no-tags --prune "$WORK" '+refs/heads/*:refs/remotes/origin/*'

newof() { awk -v h="$1" '$1==h{print $2; exit}' "$MAP"; }
ZERO=0000000000000000000000000000000000000000
: > $CLEAN/home_unmapped.txt

echo "3/5 move every work folder (files on disk stay as they are)"
git worktree list --porcelain | awk '/^worktree /{print substr($0,10)}' | while read -r w; do
  [ -d "$w" ] || { echo "skip (folder gone): $w"; continue; }
  old=$(git -C "$w" rev-parse HEAD); new=$(newof "$old")
  if [ -z "$new" ] || [ "$new" = "$ZERO" ]; then echo "worktree $w $old" >> $CLEAN/home_unmapped.txt; echo "NOT MOVED: $w"; continue; fi
  git -C "$w" reset -q "$new" && echo "moved: $w"
done

echo "4/5 move every other local branch"
git for-each-ref --format='%(refname) %(objectname)' refs/heads | while read -r r old; do
  new=$(newof "$old")
  if [ -z "$new" ]; then
    # already moved in step 3 (its id is a rewritten one)?
    git cat-file -e "$old^{commit}" 2>/dev/null && awk -v h="$old" '$2==h{f=1} END{exit !f}' "$MAP" && continue
    echo "branch $r $old" >> $CLEAN/home_unmapped.txt; continue
  fi
  [ "$new" = "$ZERO" ] && { echo "branch $r $old (emptied)" >> $CLEAN/home_unmapped.txt; continue; }
  if [ "$new" != "$old" ]; then git update-ref "$r" "$new" "$old"; fi
done

echo "5/5 result"
{
  echo "work folders: $(git worktree list | wc -l)   local branches: $(git for-each-ref refs/heads | wc -l)"
  echo "not moved (still on the old history): $(wc -l < $CLEAN/home_unmapped.txt)"
  cat $CLEAN/home_unmapped.txt
  echo "main folder now: $(git rev-parse --short HEAD) on $(git rev-parse --abbrev-ref HEAD), origin = $(git remote get-url origin)"
  echo "the 2 stashes stay on the old history (kept, not moved)"
} | tee $CLEAN/step3_result.txt
echo "DONE. Tell the Lead; the Lead checks each folder before any coder works again."
