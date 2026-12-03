---
name: rebuild-progress
description: "Sim/view split rebuild state - worktrees, per-day commit routine, Coder 2 part, golden runs (2026-12-03)"
metadata:
  node_type: memory
  type: project
  originSessionId: 6c835020-c222-46fa-acd8-26df0e8e825c
  modified: 2026-12-03T10:12:37.971Z
---

The rebuild runs on `coder1/sim-split` in the worktree D:/Game Dev/GE-rebuild. That worktree is a sparse checkout without reports/.
- Bots run in D:/Game Dev/GE-botrun, a detached worktree with its own editor, checked out at each committed sha.
- Coder 2 works in D:/Game Dev/GE-coder2 on the PC1 laptop, branch `coder2/sim-fight`.

**Day routine (director OK 2026-12-03):**
1. Coder 1 reports day N plus the bot results for day N-1, then doesn't touch the code until the Lead sends the sha.
2. The Lead commits in GE-rebuild and pushes.
3. The Lead copies the logs from GE-rebuild or GE-botrun reports/playtest into the main checkout and commits them on night.
4. The Lead sends the sha.

**Progress:** days 1-11 are done (day 10 = fd1b1b2, day 11 = a87867a BotPlayer onto commands; ee8dbe4 bot burn guard (day 11 flameouts); 3cf8aba engine split +3/+4 + views step). Base to plain data moved to right after the day 12 merge (it needs Coder 2's fight files). Day 10 bot 17-16 copper stall accepted as bot noise; Gather copper-pick fix parked until after the rebuild. Logs that clash on timestamp get a suffix (e.g. _day11check). Details are in reports/session-log/2026-12-03-rebuild-days-1-10.md.
- The API froze on day 9 (reports/explore/Coder 1 - Sim API for Coder 2.md).
- Base → plain data moves to the engine +3/+4 split.
- Day 12 merges Coder 2's part.

**Git lesson:** `git pull --rebase` after a local merge flattens it and re-hashes the merged commits, which caused conflicts later. After a merge, push right away; if the push is rejected, use `git pull --rebase=merges`.

**Golden numbers:** the bench must hold (B/D steady 3.24, the belt-rate lock). PC1's 10×/5× set decides which bot numbers are fixed and which are ranges. PC1 only starts runs on the director's own yes in its chat.

Related: [[pc1-bot-runs]], [[coder-split-and-merge-check]], [[valheim-world-size]].
