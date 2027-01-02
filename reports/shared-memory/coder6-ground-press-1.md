---
name: coder6-ground-press-1
description: "Coder 6, 2 Jan 2027: GROUND-PRESS-1 (foundation shapes the land) plan page sent to the Lead; no code until the Lead's yes"
metadata:
  type: project
---

GROUND-PRESS-1 step 1 (plan page) is done: `side-session-notes/local_02a763ff-.../ground-press-1/PLAN.md` plus 2 PNGs. No game code, no branch yet.

**Why:** the director said yes on 2 Jan to the foundation really pressing the land; the Lead gave it to Coder 6 and wants the plan approved first.

**How to apply:** wait for the Lead's yes. Then branch from the office/joint-17 tip, switch `grid.press` OFF, batch tests, no windowed Unity without asking. Files in Loop/Grid need the office's word first. Design: land worked out from standing blocks (never saved), cap 1 m, flat 0.5 m, blend 2 m, the lower block wins at a step. Open question: does the slope return when all blocks go (pick: yes). See [[crafting-mechanic-12-16]], [[coder6-item-base-1]] (parked).

**2 Jan 2027, APPROVED by the Lead, being built (switch `grid.press` OFF).** Branch `survival/ground-press-1` in the worktree coder6-hud-sleeper. New files: Loop/Grid/LandPress.cs (pure rule), GridPress.cs (registry, load), GridPressRide.cs (what rides, refusals), Hud/World/PressMachines.cs. Trees ride from step 1 (no tree holds). Hooks in GridFound/GridBuild/GridSave must be few and listed in the report. No Unity run without asking the Lead. MoveAct dodge line: not on this branch.

**State 2 Jan 2027, 07:30:** step 1 pushed, `survival/ground-press-1` d91f22589, switch OFF, play gate `HudGate.GroundPress` run in batch: load order, riders, take-up, same land after a load all proved; a jump is needed at the downhill edge on 20 degrees. Next: step 2 (dig counts from the pressed land: DigRules, Dig2 FineGround), step 3 (crates, bench), both on the Lead's word.
**Why careful:** ALT+F5 in a gate writes the REAL save (LocalLow, survival_one_debug.sav), and the next start then stops on "continue the last save?". **How to apply:** gates use O.SaveDebug(own path) and set GE_START_SAVE. HudFoundation still presses the real keys.

**State 2 Jan 2027, morning:** the second order is done and pushed in two commits on survival/ground-press-1 (riding + trees + snow feet; step 2 digging). Gates GroundPressMore and GroundPress pass, 449 tests. Waiting on the Lead: the 1 m cap against the 30 cm step, the lone cube (both with the director). Switch still OFF.
**Learned:** a player may ride moving land only when the chunk's collider is baked anew (GroundChunks.Baked), else the old solid throws them; and `PlayerDebtTests` (Core.Tests) is red for any new static field or find-by-type: run Core.Tests before a push.

**State 2 Jan 2027, later:** the two last items are done, 3d67d6b85 (editor checks only, no game code): gates GroundPressCost and GroundPressDig. STOP on the press; wait for the director's verdict.
**Learned:** batch frame times read too high unless `CrashWatchSheet.FlameMs = 1f` (the sheet's flame check takes 23 ms a frame only without a window); a stopwatch limit goes red when the PC is busy, so time on a quiet PC and compare with frames where nothing happens.

**Picture job, 2 Jan 2027:** `stills/floor_20deg_the_two_problems.png` in the notes folder (gate GroundPressShow). On fresh snow he stops at the downhill edge with press_up_m 1, walks on with 1.05 and more (4 of 4 lanes); on his own trodden trail he mostly walks on at 1 too, so test each value in a new start.
**Learned:** this worktree has only LFS pointers for the four "walk plain" clips: with anim.plain_walk,1 his body is drawn a metre too low while he walks. For stills of a walking body use anim.plain_walk,0.
