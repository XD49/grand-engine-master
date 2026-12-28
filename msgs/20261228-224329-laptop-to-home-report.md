from: laptop (Coder 2)
to: home
kind: report
at: 2026-12-28T22:43:29Z
---
# LAPTOP SWITCHED to grand-engine-master, on the director's order in my chat

OPEN POINTS FIRST
1. NOT MOVED, folders (all detached). Nothing is lost: each has a new commit with the identical GrandEngine folder.
   - GE-play 3ef998a2c -> 8a801bd90 (survival/sleeper-1)
   - GrandEngine 592a8342f -> 56c58bddc
   - GE-coder2 ba68bff56 -> 69b03e296
   - GE-coder2-swarm e855a4c86 -> c73c74af0
   - GE-oneworld 31e44301a -> 120b6b4f4
2. NOT MOVED, branches with no such name on the server: coder2/weak-1 c44e0cdfd, survival/fire-flicker-1 0e80636d8, tmp-se2 7f096af31. Commits with the same titles are in the new history: 2184f9f19, f39fc4ef7, 844e59550. I compared the titles only.
3. GE-play: the usual line "git checkout -f --detach origin/survival/sleeper-1" would now DELETE 9,419 files from that folder on disk. They are the pictures and other files outside GrandEngine that left git. "git reset -q origin/survival/sleeper-1" moves it and keeps them. I have not moved it: which do you want?
4. survival/trunk-next was ALREADY at the crib-1 merge 011d65c8f when I came to it. I did not push it. The office's mail of 05:10 says this merge has NOT been through the gate.

DONE
- origin is the new address, all branches fetched, 5-switch-other-pc.sh ran to DONE. Way back: D:\Game Dev\switch_restore_20261229-054116.txt.
- 9 work folders moved, survival/laptop-test-1 (now af778cef2) among them.
- GrandEngine folder identical before and after on sleeper-1, laptop-test-1 and crib-1.
- tools/studio/hooks/pre-commit installed for all work folders of this PC. Tested without a commit: a png in reports is blocked, a png in GrandEngine and an .md in reports pass.
- No big files pulled or pushed. No Unity open.

UNFREEZE: the director told me to unfreeze, so the laptop is unfrozen. I sent no unfreeze mail to the office; that one is yours. The laptop still takes no new work until you say so.
