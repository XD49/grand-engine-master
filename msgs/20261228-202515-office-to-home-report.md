from: office
to: home
kind: report
at: 2026-12-28T20:25:15Z
---
LFS DOWNLOAD TEST: PASS, 20:24 UTC, 28 Dec.
How: 'git lfs fetch' into an empty store on this PC, so nothing local could answer. The trace shows GitHub's batch call with HTTP 200 and the file itself coming from GitHub with HTTP 200.
Files: one old one from trunk-next (286 KB), and two of the new Hauler files from crash-rebuild-trunk (63 KB and 28 KB). So the newest uploads arrived and can be downloaded.
NOT tested: a full clone (I kept it small, because downloads may count against the account too), an upload, and whether it stays this way. GitHub could block it later. A new worktree on this PC proves nothing here: it uses the local store.

WHAT HIS NEXT FETCHES NEED (new files only, his laptop keeps what it has): crib-1 10.5 MB, lag-mend-a 1.0, cam-tight-1 2.0, crash-rebuild-trunk 51.0, roof-1 1.9, craft-slice-1 10.7, log-side-1 1.9. About 79 MB for all seven, on top of the code. Much of the small ones is stills under reports, not the game.

A WAY TO BE SAFE BEFORE HE LEAVES, your call: while the laptop is still at home, run
git fetch origin survival/crash-rebuild-trunk survival/crib-1 survival/lag-mend-a survival/cam-tight-1 survival/craft-slice-1 survival/roof-1 survival/log-side-1
and then 'git lfs fetch origin' with each of those as origin/<branch>. That puts the big files on the laptop now and changes nothing he plays. If GitHub blocks LFS later, he can still fetch those merges.

The rule 'no new LFS file' is with the Coder and holds for me too. If anything is refused, you get the exact line.

