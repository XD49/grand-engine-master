#!/bin/bash
# STEP 1 of the storage clean-up. Run by the director.
# Works ONLY inside C:/GE-clean/ge-clean.git (a copy of the mirror).
# It does not touch GitHub, the backup mirror, or D:\Game Dev\Dopamine Factory.
set -e
SRC="C:/GE-backup-20261229/mirror-original.git"
WORK="C:/GE-clean/ge-clean.git"
TOOL="C:/GE-clean/tools/git_filter_repo.py"

[ -d "$SRC" ] || { echo "STOP: backup mirror not found at $SRC"; exit 1; }
[ -e "$WORK" ] && { echo "STOP: $WORK already exists. Rename or remove it first, then run again."; exit 1; }
[ -f "$TOOL" ] || { echo "STOP: rewrite tool not found at $TOOL"; exit 1; }

echo "1/4 copy the mirror (about 1 GB)"
cp -r "$SRC" "$WORK"
cd "$WORK"
case "$(pwd -W 2>/dev/null || pwd)" in *GE-clean/ge-clean.git) ;; *) echo "STOP: wrong folder"; exit 1;; esac
# GitHub's own pull-request names cannot be pushed to a new repository
git for-each-ref --format='delete %(refname)' refs/pull | git update-ref --stdin

echo "2/4 note the game folder before"
CHECK="survival/sleeper-1 main survival/crash-rebuild-trunk survival/trunk-next"
for b in $CHECK; do echo "$b $(git rev-parse refs/heads/$b:GrandEngine)"; done > ../before.txt
git rev-list --all --count > ../commits_before.txt
git for-each-ref refs/heads | wc -l > ../branches_before.txt

echo "3/4 rewrite history (pictures, models, sounds outside GrandEngine leave every commit)"
start=$(date +%s)
python "$TOOL" --force --filename-callback '
ext = filename.rsplit(b".",1)[-1].lower() if b"." in filename else b""
if not filename.startswith(b"GrandEngine/") and ext in (b"fbx",b"blend",b"obj",b"png",b"psd",b"tga",b"exr",b"jpg",b"wav",b"ogg",b"mp3",b"spp"):
    return None
return filename
'
end=$(date +%s)

echo "4/4 check"
for b in $CHECK; do echo "$b $(git rev-parse refs/heads/$b:GrandEngine)"; done > ../after.txt
{
  echo "rewrite seconds: $((end-start))"
  echo "commits before: $(cat ../commits_before.txt)  after: $(git rev-list --all --count)"
  echo "branches before: $(cat ../branches_before.txt)  after: $(git for-each-ref refs/heads | wc -l)"
  if diff -q ../before.txt ../after.txt >/dev/null; then echo "GAME FOLDER: identical on all four branches"; else echo "GAME FOLDER: DIFFERS - STOP, tell the Lead"; diff ../before.txt ../after.txt; fi
  echo "history size after: $(git count-objects -vH | grep size-pack)"
} | tee ../step1_result.txt
echo "DONE. Result saved in C:/GE-clean/step1_result.txt"
