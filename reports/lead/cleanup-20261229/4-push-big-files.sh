#!/bin/bash
# STEP 4, the LAST one. Run by the director AFTER the OLD repository is deleted on GitHub
# and the storage page shows room again.
# Sends only the game's own big files (about 0.36 GB) to the new repository.
set -e
WORK="C:/GE-clean/ge-clean.git"
NEW="$(cat C:/GE-clean/new_url.txt)"
cd "$WORK"
git remote remove new 2>/dev/null || true
git remote add new "$NEW"
# read the big files from the home store (the backup on C holds the same files)
git config lfs.storage "D:/Game Dev/Dopamine Factory/.git/lfs"
echo "files to send: $(git lfs push --dry-run --all new 2>/dev/null | wc -l)"
git lfs push --all new 2>&1 | tee ../step4_result.txt
echo "DONE. If the last lines show an error about storage or quota, GitHub has not freed the room yet: wait an hour and run this step again."
