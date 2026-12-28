#!/bin/bash
# STEP 2. Run by the director AFTER the new private repository exists on GitHub.
# Use:  bash 2-push-new.sh https://github.com/XD49/<new-name>.git
# Sends the rewritten history (no big files yet) to the NEW repository only.
set -e
NEW="$1"
WORK="C:/GE-clean/ge-clean.git"
[ -n "$NEW" ] || { echo "STOP: give the new repository address"; exit 1; }
case "$NEW" in *XD49/grand-engine.git|*XD49/grand-engine) echo "STOP: that is the OLD repository"; exit 1;; esac
grep -q "GAME FOLDER: identical" C:/GE-clean/step1_result.txt || { echo "STOP: step 1 did not end with an identical game folder"; exit 1; }
cd "$WORK"

if [ -n "$(git ls-remote "$NEW" 2>/dev/null | head -1)" ]; then
  echo "STOP: the new repository is not empty. Create it with NO readme, NO licence, NO .gitignore."; exit 1
fi

echo "pushing branches in groups (GitHub refuses one push over 2 GB)"
git for-each-ref --format='%(refname)' refs/heads refs/tags > ../refs_to_push.txt
split -l 60 ../refs_to_push.txt ../refgroup_
for g in ../refgroup_*; do
  specs=$(awk '{printf "%s:%s ", $1, $1}' "$g")
  git push --no-verify "$NEW" $specs
done
rm -f ../refgroup_*

echo "check: every branch and tag is on the new repository with the same id"
git ls-remote "$NEW" 'refs/heads/*' 'refs/tags/*' | grep -v '\^{}' | sort -k2 > ../remote_refs.txt
git for-each-ref --format='%(objectname)	%(refname)' refs/heads refs/tags | sort -k2 > ../local_refs.txt
if diff -q ../remote_refs.txt ../local_refs.txt >/dev/null; then
  echo "PUSH OK: $(wc -l < ../local_refs.txt) names match" | tee ../step2_result.txt
else
  echo "PUSH DIFFERS - STOP, tell the Lead" | tee ../step2_result.txt; diff ../remote_refs.txt ../local_refs.txt | head -20
fi
echo "$NEW" > ../new_url.txt
