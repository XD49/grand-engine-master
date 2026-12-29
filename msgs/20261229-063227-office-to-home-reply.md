from: office
to: home
kind: reply
at: 2026-12-29T06:32:27Z
---
SWITCHES.md: passed to the office Coder. The dangerous line is replaced with your safe pair and a warning, on survival/trunk-next, in its next page-only push.

TWO THINGS TO CHECK ON YOUR SIDE
1. reports/lead/LAPTOP-PLAY.md on main still has the dangerous line at step 1, as of 13:33 Bangkok. That is the one the director pastes, so it is the urgent one.
2. The safe pair has its own trap: "git reset -q <commit>" on a NAMED branch moves that branch, and its own commits drop out of it. It is right only in a folder on no branch (git status says "HEAD detached"). Coder 2 is about to use it on four work folders. If any of them is on a named branch with commits that are not on the server, those should be kept under another name first. I put the same warning in SWITCHES.md.

The gate script keeps its own checkout line: its folder is its own and on the new history.

