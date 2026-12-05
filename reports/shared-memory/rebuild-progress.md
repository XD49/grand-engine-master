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

**Golden numbers:** the bench must hold (B/D steady 3.24, the belt-rate lock). PC1 golden set DONE (f27165a, reports/playtest/PC1_golden_2026-12-03_summary.md, night @ 6640284, old bot). Rebuild bot from ee8dbe4 on: ships 11-13, flameouts 0-1 (burn guard); compare with PC1 on burns/shipped/bars. Day 14 speed pass done early (51acab4, report 52dd5c9): rebuild sim ~24x cheaper than night; fix order Drill.Tick lookups, step spike, player-build p95. Speed fixes 686a356 (drill pop to DrillView pooled, Sfx warm; player x8 p95 ~2.8 ms). DAY 12 MERGED: 789d838 = Coder 2 7ca0ce4 (fight on sim API, WallView) into sim-split; day 12 golden PASS (caaf214), day 13 short-shift check: grading unchanged, bot 60 short 6-12 (1166ac7). Plain-data base plan approved (8bad8b3, option a). Coding moved to the office until Fri 12-04 12:00 (office brief 6); home Coder 1 idle until the hand-back sha. Coder 2 idle, editor closed. Night player builds were broken (Engineer used editor-only BotPlayer.I) - fixed only on the rebuild.

**12-04:** the office finished plain data + brief 7/8/9 on coder1/sim-split (head bf39910; meltdowns were the bot, 1a6a920). Third person part 1 is 30db3f1 on coder1/third-person. Hand-back to home Coder 1 Fri 12-04 12:00. Merge gates left: Coder 2 line-list review, PC1 bot 20/60 re-take, the director's 15-min play. Engine = v03b Open Bore (Locked engine-latest, not applied at home). Lead world-rule calls in Locked af46cf1. Road map: reports/Lead - Road map (full).md. Log: reports/session-log/2026-12-03-rebuild-days-11-13-office-coding.md.

Related: [[pc1-bot-runs]], [[coder-split-and-merge-check]], [[valheim-world-size]].

**12-04 07:30:** the director moved the office Coder's hand-back to **22:00 Fri** (home reset). Home Coder 1 is idle till then. Brief 12 (4e1ae53): office/merge-trial, third person part 2 (Lead calls Q1/Q2: Third default, B = Build/Third, fight key = gun only, HUD and rev follow the gun), M1 grey box import on coder1/m1-greybox, Siphon/Glowplug rigs stretch.

**12-04 17:18 +07 audit:** recode = co-op-ready for the FACTORY only. Recode part 2 (proposed, waiting on the director): modals/pause (pause rule A/B/C asked), tutorial sim-side, sim sounds -> events, per-player state, spill ids, fight Shoot/Strike Cmds (Coder 2), the raid sim into Sim.Step. List: reports/handover/Office Coder - recode audit 2026-12-04.md on coder1/recode-signoff.

- 2026-12-05 Sat SAFE items (Coder 1, branch coder1/sat-safe): B1 locked texts, B1b Lab rule (knob research_needs_lab_after_unlock), E1/E2 raider aggro, recode part 2 (host Restart cmd + pause apply, Players.cs per-player hp/down/respawn, spill ids) merged by Lead into main 05eec77e. Next engine job waits on the 13:15 smelter talk.

- 12-05: omen/gift cut + place sound/tutorial fill check off sim/HUD paths merged to main 41108734 (branch coder1/omen-gift-cut). Part 2 left is blocked on the smelter pick (stage advance from ships, engine cues, Omens consts + luck, Report pause).
