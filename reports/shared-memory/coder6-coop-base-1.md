---
name: coder6-coop-base-1
description: Coder 6's co-op base order (1 Jan 2027) - the players type page is pushed, no code until the office answers it
metadata:
  type: project
---

CO-OP-BASE-1 (Lead, 1 Jan): page `reports/coop/PLAYERS-TYPE-1.md` on `survival/coop-base-1`, read at joint-16 276ea3144. Type: `PlayerHandle` + `PlayerParts` kept under the player's number + `Players` registry in Core. Step 1 = register + debt counter, step 3 = statics become forwards.

**Why:** the director approved steps 1 to 3 on 1 Jan ([[coop-plan]]); the office must agree the type first (29 Dec rule).
**Answered 1 Jan:** type and names yes; Players' reset must be a start-up reset method so CrashWatchRestart's list takes it (prove with two restarts in a row: clothes, heater, rifle clean); maker = id + 1 as an argument, seed-laid things 0; step 2 is the office's.
**How to apply:** order of work: final joint-16 (the Lead sends the sha) -> BUILD-READY-1 rebuild first ([[coder6-build-ready-1]], branch survival/build-ready-1, due 20:00 2 Jan) -> step 1 on survival/coop-base-1 -> joint-17 -> office's step 2 -> step 3. The answers are section 7 of the page. Worktree coder6-hud-sleeper stands on survival/coop-base-1.

**State 1 Jan, 14:00:** joint-16 is FINAL = 276ea3144. Step 1 written and pushed, f75d7d914 (compiled with csc outside Unity, 95 assemblies; not run). Build branch merged with joint-16: b95cb0a1c, rows now 59 (scratchpad switch59.csv). NO Unity until the Lead gives a slot; then `slotA.sh` (rebuild + proof, folder ready4) and `slotB.sh` (tests, HudGate.OnePlayer with two restarts, three gates before and after) in the scratchpad. Both due 20:00 2 Jan for joint-17. At the joint-17 merge player_debt.csv must be taken again (other branches add counts).
