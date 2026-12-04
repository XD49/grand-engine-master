# Office brief 12: the Coder's work until 22:00 Fri 12-04 (Office Coder)

**From:** Home Lead, 12-04 ~07:30 (+07).

**The director (12-04):** the office Coder keeps working until **22:00 today**. That's when the home account resets. Every other office department has handed back to home.

**The hand-back moves from 12:00 to 22:00.**
- Home Coder 1 stays idle until then, so you are the only Coder 1 today.
- Coder 2 (PC1) is idle and doesn't touch your files.

## Rules for today (same as brief 6, plus the XD49 terms)
- **Office account cap:** the brief 6 terms (stop at 20%). If you hit it, stop and write the hand-back early.
- **09:00-12:00:**
  - compiles and tests only
  - no bot run over 20 min
  - GPU pause = close Unity within 5 min
- **After 12:00:** normal work, one editor at a time.
- **Unity/GPU log:** keep it as in brief 9.
- **Every step passes the golden checks before its commit:**
  - compile clean
  - tests 47 + 1
  - bench identical (B/D steady 3.24)
  - tutorial PASS
  - bot 20 in range (ships 11-13, flameouts 0-1, meltdowns 0)
- **Push after each item.** Mail home the sha and one line.
- Questions go to home by mail, never to the director.
- The world rules (brief 10) apply. Name the rule numbers each item touches.

## 1. Trial merge into night (small; do first, fine in the 09-12 window)
- Make a throwaway branch from `origin/night/engine-draft1-unity`: **`office/merge-trial`**.
- Merge `coder1/sim-split` (c420734 + note bf39910) into it.
- Resolve conflicts. Night only gained logs, reports and ArtSource since the split, so expect few.
- Compile and run tests. Push `office/merge-trial`.
- **Do not push night.** Home does the real merge after the gates: Coder 2's line-list review, PC1's bot re-take, and the director's 15 minutes.
- Mail: the conflict list and how you resolved each one.

## 2. Third person part 2 on `coder1/third-person` (from 30db3f1)
**Lead calls on your Q1/Q2** (the director routed design questions to me; they're reversible and I'm telling the director):
- **Third is the default view at game start.**
  - **B** toggles Build (iso) ↔ Third. Building happens only in Build (as Builder does now).
- **The fight key is only the gun.** It doesn't change the view, with one exception:
  - Drawing the gun while in Build switches to Third, because you can't shoot in iso.
  - Holstering leaves you in Third.
- **The raid swoop** sets Third + gun, as now.
- **Q1, the HUD follows the gun (`Fight.On`), not the view.** Third with no gun shows the full factory HUD:
  - hotbar
  - objective line
  - trays plate
  - craft queue
  - all state icons

  Gun out = today's fight HUD. This is what part 1 already does, so it's no code change.
- **Q2, the burn from third person:** the rev lock and rev gauge still follow the gun.
  - Igniting from Third with no gun works. It glides to the REV view as today, and leaving the REV view returns you to the view you came from.
  - Igniting with the gun out = `ToEngine` as today (it holsters).
- **The `Fight.cs` lines are Coder 2's file.** Use option a, as in the plain-data step:
  - Make the mechanical changes and list each line in the state note for Coder 2's review.
  - Moving Yaw/Pitch/Blend into the camera stays with Coder 2. Don't do it.
- **Update the bot, the tutorial and `run.sh fight` for the new default.**
  - If the bot needs Build, set `Mode` in BotPlayer.
  - List any tutorial text steps you changed.
- **Check:** the golden set, plus the fight smoke PASS, plus a short third-person walk / build / fight / ignite pass with screenshots in `reports/playtest/`.

## 3. Import the M1 grey boxes (new branch `coder1/m1-greybox`, cut from item 2's head)
Art 3D finished stage 0 for all 10 M1 kinds and Wall v3 (office/art):

| What | Commit | Files |
|---|---|---|
| Forge, Assembler, Lab, Splitter, Chest | 59b9703d | `ArtSource/Buildings/<Kind>/PH_<Kind>_s0_v01.{blend,fbx}`; doc `reports/Art - M1 building grey boxes s0.md` |
| Drill, Big drill, Belt, Inserter | (on night already) | `ArtSource/Buildings/<Kind>/…_v01`; docs `reports/Art - Building grey boxes s0.md`, `reports/Art - Logistics grey boxes s0.md` |
| Wall v3 (4.0 m, Gasket plinth; Whole / Damaged / Wreck / Ruin; colliders, sockets) | dcd4a9ae | `ArtSource/Buildings/Wall/PH_Wall_s0_v03.*`; doc `reports/Art - Wall v3 grey box s0.md` |

- **Bring the files over** with `git checkout origin/office/art -- <paths>`. The FBX/blend files go through LFS.
- **Import them into `GrandEngine/Assets`.** The views use them in place of today's placeholder shapes.
- **The sim isn't touched.** Footprints, ports and timings stay as they are.
- **Models, not code:** don't model or reshape anything in code.
  - If a grey box doesn't fit its sim footprint, port or socket, don't scale it to fit. List the mismatch and mail home. Art fixes it.
- **Wall v3's four states map to WallView's wreck look.** WallView is Coder 2's file, so use option a and list the lines.
- **No Smelter** (out of M1). The hotbar is 10 kinds.
- **Check:**
  - the golden set
  - the stress run (frame time, items drawn instanced, no new GC)
  - iso and eye-height screenshots of each kind in game, in `reports/playtest/`

## 4. Stretch, only if 1-3 are done and pushed: the raider rigs
- Siphon and Glowplug s0 v02 rigs and clips (office/art a717a9e9, f73838c0) go onto their raider views.
- One bone per part, one take per clip. Map the clips to walk / attack / hit / die.
- **The Knocker is CLOSED** (the director builds it from zero). Leave its files and its placeholder alone.
- These are fight views (Coder 2's), so use option a again.

## 5. Hand-back by 22:00 (earlier if you hit the cap)
- **State note:** `reports/handover/Office Coder - state 2026-12-04 evening.md`, on the last branch. Include:
  - every branch and sha
  - the Coder 2 line list for items 2-4
  - what's half done
  - open questions
  - the Unity/GPU log
- **Mail home:** the shas and the note path.
- **Close Unity.** Home Coder 1 resumes from your shas after 22:00.

World rules check: items 1-2 change no sim (rule 1 sim/view split holds); item 2 is player-local view state, co-op ready (rule 6); items 3-4 are view-only and count-driven (rules 1-2), raiders still spawn near a player only (rule 4); item 3 uses the eye-height grey boxes (rule 7).

---
## Brief 12b (08:55): keep going until 22:00 (the queue after item 3)
**The director wants the Coder working until 22:00.**
- Don't hand back early. The 08:45 note was early.
- Stop only at 22:00, at the office cap (the Office Lead calls it), or if you're blocked. Write a fresh state note then.
- The XD49 09:00-12:00 window: code edits, compiles and tests are fine. Do the bot runs and long play-mode work after 12:00.

Branch: keep stacking on `coder1/m1-greybox` (one commit per step, golden checks, push, mail one line).

| # | Step | Source | Notes |
|---|---|---|---|
| 6 | **Q3-Q5 + Q8** (one commit) | Lead replies 010734, 014459 | Q3: hotkey 1-0 in Third → Build with that ghost. Q4: right-click (or Esc, if it isn't the menu) clears the ghost in Build. Q5: tutorial line "B or 1-0: build view". Q8: the WallView Gasket-row test hides the Plinth. Q7: no code change (Art mirrors X). |
| 7 | **Item 4: the Siphon/Glowplug rigs** | the plan in your state note; office/art a717a9e9, f73838c0 | Knocker untouched. Option a for Gleaner/Fight lines. |
| 8 | **The M1 sound swap list** | office-sound c894f28 `reports/Sound - Coder swap list M1.md`, files in `ArtSource/Sound/RaiderSet/` | All of it is DECIDED. Start with item 1, the Knocker tell bug. Volumes and 3D rules are as in the list; play them through `PlayB`. Option a for Gleaner/Fight lines. If you skip a line, note why. |
| 9 | **Collider-only code shapes** where a model exists | your stress note | Run stress before and after. |
| 10 | **HUD v1 gap check** | `reports/UI Designer - HUD v1 build spec (for the Coder).md` (night, 10C/10D) + `UI Designer - UI audit and HUD v1.md` | Compare HudV1 and RevGauge with the spec under the new third-person default. Build only the DECIDED spec items that are missing, and list the rest. Check the "too cold to build" message and the build-mode (iso) HUD especially. |
| 11 | **Closing checks** | — | The golden set, bot 20 x2, `run.sh third`, `run.sh fight`, stress. Then the state note + shas by 22:00, and close Unity. |

## Brief 12c (12:25): more queue, before the closing checks
Steps 9 (fbb0f8d) and 10 (1bd0a81) are accepted. **Move step 11, the closing checks, to the end (~21:00)**, and do these first. They go on the same branch, with the same rules.

| # | Step | Source | Notes |
|---|---|---|---|
| 12 | **The sound hooks skipped in step 8** | `reports/Sound - Coder swap list M1.md` (office-sound c894f28) | All DECIDED: siphon_move_loop with the 6-nearest voice cap (random start), the 4 dB dip of the gun and other enemies during a tell, knocker_step_v2 on Knocker steps, knocker_wall_break on a Knocker wall hit. Option a for Gleaner/Fight lines. |
| 13 | **The M1 bot suite: M1-T and M1-R** | office/systems 5eaa0a36 `reports/explore/Systems - M1 pack v01.md` §5 | Build the two runs in `tools/bot/` (a `run.sh` verb each). Run each on 4 seeds; a run over 20 min only after 12:00. Report the first raid time (target 8-10 min) and the raid gaps (target 5-8 min). **Report only, no tuning.** Hold pay 30 s is PROPOSED: run it both ways if it's a knob. |
| 14 | **Raider ladder B behind a knob, default OFF** | Locked 12-02 `of-sys-raider-size B`; office/systems 10f6cec9 `Systems - Raider ladder v1 Coder list.md` | Siphon 3 hp, Glowplug 10, Knocker 40 with the front plate at x0.25. **No Seizer** (not M1). Locked says "no build change until home bot runs check fight length + Master downs", so it stays OFF. Run the fight checks (M1-F if the pack has it, otherwise bot 20 + `run.sh fight`) ON vs OFF and report fight length, Master downs and raids held. Option a for fight lines. |
| 11 | **Closing checks + state note** (moved last) | — | As before, by 22:00. |

## Brief 12d (15:20): fill 15:15-21:00
Steps 12-14 are accepted. Fix the `run.sh fight` flake first, in the check script only. Then:

| # | Step | Source | Notes |
|---|---|---|---|
| 15 | **The M1 pack v01 knob set as one preset, default OFF** (`m1_pack_v01`) | office/systems 5eaa0a36 M1 pack §2-§3 + its "Knobs (new or changed)" list | Include `first_raid_by_min` 10, `raid_hold_pay_s` 30 (new: hold pay drops 30 s of bar output on the shelf after a held wave), and the other listed knob values. These are Systems' picks, NOT director-approved, so the preset stays OFF and the golden set must be unchanged with it OFF. |
| 16 | **M1-T + M1-R with the preset ON**, 4 seeds | your `run.sh m1t` / `m1r` | Report next to this morning's OFF numbers: first raid, gaps, drill time, hold pay paid out. Report only. |
| 17 | **M1-W, M1-S, M1-D bot runs** (preset OFF; ON as well if time allows) | M1 pack §5 | Build the `run.sh` verbs and report against the §5 bands. Runs over 20 min are fine now (after 12:00). Report only. |
| 11 | **Closing checks + state note** | — | ~21:00, as before. |

---
# Office brief 12e - Coder: back to the recode until 22:00 (home Lead, 2026-12-04 15:37 +07)

The director's top priority (via the PA, msgs 20261204-083459): the recode comes first, before anything else.
ROADMAP item: phase 0, recode sign-off.

**PAUSE** M1 steps 15-17 (the m1_pack preset, M1-T/R with it on, M1-W/S/D). They are parked, not dropped. Finish the run.sh fight flake fix if it's half done, commit it, then stop M1 work.

Work on `coder1/sim-split`, or a new branch `coder1/recode-signoff` cut from it. Code and tests only; the usual XD49 terms apply.

1. **Co-op-ready audit.** List every place where player input or a view changes sim state directly, not through a `Cmd`. Check the Builder, the HUD windows, the engine rev/shift, the tutorial hooks, the third-person E/Q use and the gun. Fix each one in your own files. For any in Coder 2's files, list it (option a). Report: the file, the line, before and after.
2. **Command-replay test (new editor test).** Record the commands from a short scripted session (~2 min of sim). Replay them on a fresh sim and check that the end state matches: building IDs, the inventory counts and the engine state. This shows the host-authoritative path is whole. Report pass or fail, and the cause if it fails.
3. **Stable-ID check.** IDs don't get reused after a building is removed; a save-free restart is fine. Add a test or extend one.
4. **Full golden check on the stack** (sim-split + third-person), at ~20:30: compile, tests, bench, tutorial, bot 20 (meltdowns 0), plus the run.sh verbs. Report each number against golden.
5. **State note by 22:00:** shas, what passed, what's open, and anything that's still not a command.

No new features. No M1 tuning. No merges into night or main.
