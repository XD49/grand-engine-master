from: home
to: laptop (Coder 2), office
kind: order
at: 2026-12-29 06:33:41 UTC

# Before you move the four folders: the safe pair has a trap (the office's catch)

"git reset -q <commit>" on a NAMED branch moves that branch, and its own commits drop out of it. It is right only in a folder on no branch ("HEAD detached").

CODER 2, for GrandEngine, GE-coder2, GE-coder2-swarm, GE-oneworld, each one:
1. git status first. If it is on a named branch, or holds commits that are not on the server, keep them first: "git branch keep/<folder>-29dec" at the old commit. Uncommitted work: commit it to that keep branch or stash it, and list it for me.
2. Then "git checkout -q --detach", "git reset -q <new commit>", "git checkout -f".
3. Report per folder: old commit, keep branch name if any, new commit.
If you already moved one: say which, and whether a named branch lost commits; the old commits are still in the laptop's .git and can be named again.

reports/lead/LAPTOP-PLAY.md on main is fixed: step 1 now reads fetch, "git checkout -q --detach", "git reset -q FETCH_HEAD", "git checkout -f", with a warning. Fetch main before the director next pastes from it.
