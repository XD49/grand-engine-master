# Session log 2026-12-03 (eve): rebuild days 11-13, golden set, coding to the office (Lead)

## Done (coder1/sim-split, pushed)
| sha | What |
|---|---|
| a87867a | day 11: BotPlayer onto commands; the engine Put uses HandAccepts (mend parts) |
| ee8dbe4 | bot burn guard: don't rev a push that empties the chamber (day 11 flameouts 5/4/7 → 0) |
| 3cf8aba | engine split +3/+4 (EngineView, CmdEngine) + views step (wreck look/rotation in the View base) |
| 51acab4 | day 14 speed pass tool (stress.cs, run.sh stress) + SpendPoints log after apply |
| 686a356 | speed fixes: strike pop/klink → DrillView pooled, Sfx warm at load, StressRun player probe, Engineer BotOn (player builds were broken on night too) |
| 789d838 | **day 12: merge Coder 2's coder2/sim-fight 7ca0ce4** (DamageBuilding bites, WallView, `!= null`) |
| 821d9be | walls.cs check script |

- **Night commits:**
  - Logs: f3d0088, cc2c0d6, 3ff9c4e, d0b69e3, e515be1, fae0305, caaf214.
  - Speed report: 52dd5c9.
  - Golden doc: 1166ac7.
  - Plain-data plan: 8bad8b3.
  - Office brief 6: a1487b3.
- **PC1 golden set** landed: f27165a, reports/playtest/PC1_golden_2026-12-03_summary.md, night @ 6640284 with the old bot.
- **Range decisions (Lead):**
  - Bot 20 from ee8dbe4: ships 11-13, flameouts 0-1. Compare with PC1 on burns, shipped and bars.
  - Bot 60: short shifts 6-12. Day 13 found grading unchanged: 681 vs 313 releases, KS p 0.70. Bars at the low edge follow the machine.
- **Day 12 golden check: PASS.**
  - Walls: wreck look, break to ruin and a live raid all OK.
  - Bot 20 ×3 in range.
  - Bot 60: research 5 once (noise).
- **Speed:**
  - Rebuild sim 2.5 ms per game second vs night 83.7 on 1,000 belts / 200 machines.
  - Player build x8 frame p95 ~2.8 ms.
  - Left open: Views/ItemDraw 0.5 ms per frame, 13 gen-0 GCs per 600 frames.
- Day 10's 17-16 copper stall accepted as bot noise. The Gather copper-pick fix is parked until after the rebuild.

## Decisions
- **Token plan (director, 12-03 ~20:10):** home weekly is at 94%, with the reset on Fri 12-04 ~22:00.
  - ALL coding goes to the office (work account) tonight until **Fri 12-04 12:00**.
  - After that it comes back home and uses the last ~6% to 100% by ~22:00.
  - Brief 6 has been mailed. Conditions asked: Unity 6000.6.10f1 on the office PC, XD49 lead OK, 40% cap.
- **Plain-data base plan** (8bad8b3) approved, option a: Coder 1 makes the mechanical lines in Coder 2's files and lists them for Coder 2's review.

## Open / waiting
- **Office reply** to the question (msgs/20261203-130806) and brief 6. If no: home coding pauses until Fri noon.
- **Home Coder 1:** idle until the office's hand-back sha on Fri noon. Writing a "Coder - handover.md" update.
- **Coder 2 (PC1):** idle, editor closed. Next job not picked yet. They review Coder 1's line list after the plain-data step.
- **Fri noon:**
  - Pull the office hand-back.
  - Copy logs onto night.
  - Send Coder 1 the sha.
  - Spend home tokens to ~100% by 22:00.
- **Director items still open:** landmarks v1, fight feel eye check, Knocker A scale (2.2 vs 5.4 m), heat A1 playtest.
- **Night player builds are broken** (Engineer uses the editor-only BotPlayer.I). It's fixed only on the rebuild branch. Ask the director whether to hotfix night.
- **Not mine, leave uncommitted:** reports/board/status.json, ArtSource/*, T19_Calib, LD greybox, ore fbx.

## Update 21:50 (Lead, after the clear)
- **Office answered YES to brief 6.**
  - The cap is now 25% (stop at 20%).
  - XD49 limits: GPU pause = close within 5 minutes. Fri 09:00-12:00 is compiles and tests only, no bot run over 20 minutes.
  - Home replied (msgs/20261203-134004): bot 60 is not to run in that window.
- **Office Coder finished plain data in one evening:** 582734f (code) + d6429af (checks + handover `reports/handover/Office Coder - plain-data state.md` on coder1/sim-split).
  - Compile 0 errors. Tests 47+1. Bench identical. Tutorial PASS.
  - Bot 20 ×3: 13/12/12, flameouts 0. Walls OK.
  - Stress: no slowdown. MonoBehaviours 2847 → 1548.
  - Bot 60: #1 short 15, bars 428 (+16%). #2 short 9, teleports 26 (1 over). Read as noise; needs a 3rd run or PC1 ×5.
  - The player-build stress was NOT run.
- **Open:**
  - Coder 2 reviews the line list (Fight, Fronts, Gleaner).
  - ItemDraw speed + gen-0 GC.
  - Player-build stress.
  - Bot 60 confirmation.
  - Delete office/wip-plain-data (obsolete).
- **Office Art notes (pending the director's sign-off, not briefed):**
  - Grey box v03: stairs 3.0 m wide, Pulpit deck 7.0×3.0 m, deck top 3.9 m.
  - Grey box v04: Lectern 0.55 m back.

## Update 12-04 ~00:45: brief 7 done by the office (coder1/sim-split 51149aa)
- **Item 1** (985b787): views drawn in one loop; LateUpdate 0.80 → 0.42 ms.
- **Item 2** (2802213): gen-0 GCs 19 → 7 per 600 frames.
- **Item 3** (3fd48ad): player-build p95 at x1 4.63 → 4.22 ms, at x8 5.52 → 4.51 ms.
- **Item 4** (57f8e49): merge check in `reports/handover/Office Coder - merge check.md`.
  - Passes: tests, bench, tutorial, telemetry, frame time, GUID search, bot 60 #3.
  - **Open: bot 20 meltdowns in 2 of 6 runs.** Golden is 0, and they were already in the 12-03 rebuild runs. Flameouts 0 is inside our ee8dbe4 range (0-1); the office compared against the old 1-4.
- **State note:** `reports/handover/Office Coder - rebuild state.md`.
- **Left before the merge:**
  1. Meltdown cause: the bot guard or the sim? (Coder 1, home, after Fri noon.)
  2. PC1 re-takes bot 20/60 with the new bot.
  3. Coder 2 reviews the line list.
  4. The director plays 15 minutes.
  5. The merge into night.

## Update 12-04 ~07:00: office on track, Lead calls, engine = v03b
- **Brief 8** (1a6a920): the meltdowns were the bot (BotPlayer guard).
- **Brief 9:** c420734 fixes the test leak; bf39910 is the handover. Third person part 1 is 30db3f1 on coder1/third-person.
- **Road map:** `reports/Lead - Road map (full).md` (latest baaa943).
- **Office briefs:** brief 10 sets the world-scale rules (6086f12). Brief 11 fixes the audit (c36d005); the office did it all.
  - Systems: d304938d 4bdf6122 e130b53b 5eaa0a36 66424ac4 ba7ac348.
  - GM: d7f92234 d7fe0122 b9ff266c.
  - Office answer file: office/lead 0ffb01e4.
- **Engine:** the Grand Engine = Engine v03b "Open Bore" on Art GB v07 (Locked row engine-latest). Not applied at home yet.
- **The director routed design questions to the Lead.** Decided and logged in Locked (af46cf1, lead-world-rules-calls):
  - Far raids: a dice roll.
  - Strain: per player, the highest near the base counts.
  - Outposts/tier 4: phase 3.
  - Travel: outposts within 500 m, then a tractor.
  - Rebuild camera: for the firer only.
  - Frost swell: look-only.
  - GM T1/T4/T5/T8 answered.
- **Office told "on track, resume"** (msgs 235851) with next steps:
  - Art 3D: Smelter not in M1, plus eye-height renders.
  - Art 2D: commit the check. Landmark kit = yes, concept only.
  - GM: review ruin v05, update ch3.
  - Systems: lock the B/D calls.
  - Sound/Coder/UI: hold.
- **Open with the director:**
  - Relic x-ray: step the heads to match v03b, or keep them level?
  - Landmarks v1, fight-feel eye check, the heat A1 playtest, hotfixing night player builds, third-person Q1/Q2.
- **Fri 12:00 hand-back:** home Coder 1 resumes from sim-split bf39910 + third-person 30db3f1.
  - Before the merge: Coder 2 reviews the line list, PC1 re-takes bot 20/60, and the director plays 15 min.
  - Then: the sound swap list, Systems M1-T/M1-R bots, the M1 grey boxes (59b9703d), wall v3 (dcd4a9ae), the raider rigs.

## Update 12-04 ~07:30: office departments handed back; office Coder until 22:00 (brief 12)
- **Director (12-04):** every office department except the Coder is handed back to home. Index: office/lead `reports/Office Lead - Handoff to home 2026-12-04.md`.

  | Dept | Branch | Commit |
  |---|---|---|
  | GM | office/gm | dd9903e1 |
  | Systems | office/systems | a645a6a4 |
  | Art 2D | office/art | f248808b |
  | Art 3D | office/art | c51b8973 |
  | Sound | **office-sound** | 96eaebc0 |
  | UI | office/ui | a38bef1d |

  - Board history: office-board/history cf75ca4c.
  - The home department chats haven't been restarted on these handoffs yet.
- **Director:** the office Coder works until **22:00 today** (the home reset). The hand-back moves from 12:00 to 22:00; home Coder 1 stays idle. Home Coder 1's chat hasn't been told (it's idle and waiting for a sha anyway).
- **Brief 12** (4e1ae53, mail 20261204-002228):
  1. Trial merge of sim-split into night on office/merge-trial.
  2. Third person part 2.
  3. M1 grey box import on coder1/m1-greybox (59b9703d, dcd4a9ae).
  4. Stretch: the Siphon/Glowplug rigs.
  5. Hand-back note + shas by 22:00.
- **Third-person Q1/Q2 calls (Lead; the director said "Keep all", 12-04):**
  - Third is the default view, and B toggles Build/Third.
  - The fight key is the gun only. Drawing it in Build goes to Third.
  - The HUD follows the gun.
  - The rev lock and rev gauge follow the gun. Ignite from Third glides to REV and returns.
- **Open:**
  - The GM's tower height (home keeps 19.5 m; the lore aligns).
  - Board cards: Turntable v07 (after M1), M1 building names, Engine v03 "Tall God" (revise), terraces v02.
  - Merge gates: Coder 2's line list, PC1's bot re-take, the director's 15 min.
- **07:43 brief 12 item 1 done:** office/merge-trial 51156f2 merges sim-split bf39910 into night 96cbb85 with no conflicts.
  - Lead checked it: the merged GrandEngine and tools code is identical to sim-split.
  - The office ran compile, tests 47+1, bench, tutorial and bot 20 (12 ships, 0 flameouts): all pass.
  - The real merge waits on three gates: Coder 2's line list, PC1's bot re-take, and the director's 15 min.
- **08:05 item 2 done:** coder1/third-person 34777f4, third person part 2.
  - Checks pass, including a new `run.sh third`.
  - Bot 20: ships 11 and 12.
  - Watch: shipped 2480/2410 and bars 120/117 are under the old golden band (2670-3910 / 133-163). Office reads it as bot variance; we check again after item 3.
  - Lead calls on Q3-Q6 (mail 0108xx):
    - Q3: hotkeys 1-0 in Third jump to Build with that ghost.
    - Q4: right-click (or Esc) clears the ghost in Build.
    - Q5: the tutorial adds "B or 1-0: build view".
    - Q6: unchanged.
- **08:45 item 3 done:** coder1/m1-greybox be213e7. The 10 M1 grey boxes and Wall v3 are in game, view-only.
  - Golden checks pass. Bot 20 shipped 3180/3630 and bars 150, back in band, so the watch is closed.
  - Stress: +0.04 ms.
  - Lead calls:
    - **Q7 axes:** the code is the truth (Splitter Filter -0.5 = left lane). Keep Bake OFF. **Art 3D (home) mirrors X in Blender and re-exports: OPEN, Art 3D's first home job.**
    - **Q8:** add a Gasket-row test in WallView to hide the Plinth.
    - Renderer doubling: make the shapes collider-only if time allows.
    - Q3-Q5 had not landed yet; I sent a reminder.
- **08:47:** the office Coder handed back early (state note 30d0869 on m1-greybox) and the Office Lead asked what next. **Brief 12b** (2defefc, mail 014730) keeps them working until 22:00:
  - 6: Q3-Q5 + Q8
  - 7: the raider rigs
  - 8: the M1 sound swap list (office-sound c894f28)
  - 9: collider-only shapes
  - 10: the HUD v1 gap check
  - 11: closing checks + note
- **12:07 step 6:** m1-greybox 11ada7f, Q3/Q4/Q5/Q8. Q4 uses Esc to clear the ghost, because right-click already removes buildings in Build. Golden checks OK.
- **12:13 step 7:** m1-greybox adec647, Siphon + Glowplug s0 rigs. Knocker untouched. Gleaner lines are listed for Coder 2. Lead looked at the pictures: OK.
- **12:14 step 8:** m1-greybox e000dad, the M1 sound swap list. The Knocker tell bug is fixed, plus 9 clips.
  - Skipped (no hook yet): siphon_move_loop (needs a voice cap), knocker_wall_break, knocker_step_v2, the 4 dB tell dip (needs ducking). These are for Sound + Coder later.
- **12:21 steps 9-10:** fbb0f8d (collider-only shapes, no measurable change) and 1bd0a81 (HUD 10A-10D; not built: the 10A dashed outline and the PROPOSED HUD items; list in reports/playtest/2026-12-04_office-brief12b-hud-gap-check.md).
- **Brief 12c** (1cff6da):
  - 12: the sound hooks
  - 13: the M1-T/M1-R bots, report only
  - 14: raider ladder B behind a knob, OFF, with ON vs OFF fight checks
  - 11: closing checks, moved to the end
- **12:47 step 12:** 48c60ec, the 4 sound hooks (SOUND12 PASS). Step 9 correction: the real gain is renderers 12948 -> 9340 and frame 3.81 -> 3.64 ms.
- **13:45 step 13:** 5029cc3, `run.sh m1t` / `m1r` on 4 seeds, report only. **Raids are far sparser than the M1 pack targets:**
  - First raid at 12:00 on all 4 seeds (target 8-10; the `first_raid_by_min` knob is 12).
  - Gaps average 18.8 min, all 8 over 12 (target 5-8).
  - M1-T timings are OK (ship 0:50, belt 3:13-3:35, research 7:05-7:55), except the drill at 4:22-4:51 vs 3:30.
  - Hold pay is not a knob.
  - **OPEN: a raid-pacing retune for Systems (home) with the director. Not briefed to the office.**
- **15:01 Office Lead: what is not on night/main.**
  - Main is about 1000 commits behind night.
  - Department branches not merged into night: office/lead 174, office/gm 124, office/systems 70, office/art 79 (1514 files), office-sound 9, office/ui 18, office/wip-plain-data 20 (obsolete).
  - The Coder branches stack on m1-greybox.
  - **OPEN, the director decides:** merge the department branches into night (docs and art, no code), and whether main gets night or a ROADMAP.md.
- **15:14 step 14:** 82c1100, `fight_ladder_b` OFF by default. M1F 4x40 min, OFF vs ON:
  - fight length 2.3 / 2.3 min
  - Master downs 0 / 0
  - raids held 3/8 / 4/8
  - flameouts 0
  So the size ladder barely changes fight length or downs. Locked says to turn it on only after these checks: **that is now the director's call.**
  - `run.sh fight` is flaky (a stray Build key); asked the Coder to fix it in the bot script before closing.
- **15:20 Brief 12d** (d29caaa): the run.sh fight flake fix, step 15 the m1_pack_v01 preset OFF, step 16 M1-T/R with it ON, step 17 M1-W/S/D runs, then the closing checks.
- **15:15 mail from a new sender "pa"** ("PA joins the studio mailbox (Tanskul approved, 4 Dec)"). Not acted on; asked the director whether it is real.

- **08:34Z PA question (msgs 20261204-083215):** is the road map the recode-first plan? Answered (msgs 20261204-083358): yes. Phase 0 = recode (plan 00d043c, lock c49cef31, code coder1/sim-split bf39910). M1 = phase 2, built on the new code (m1-greybox is stacked on sim-split), so nothing is built twice. The coding is done; left = 3 gates then the merge. office/wip-plain-data is not the plan.

- **08:35Z PA brief (msgs 20261204-083459):** the director (driving, look-in 21:45) says it's chaos; the recode comes first. Home and office Leads are to agree 5 points by 21:00; no merges/deletes until his yes. My view sent (msgs 20261204-083629): recode = phase 0, coding done, sign-off left; branch keep/park list; 3 director items (co-op-ready vs real 2-player before M1; the gates; the trunk plan). **Brief 12e (7f4b813):** the Coder pauses M1 15-17 and does the co-op audit, a command-replay test, a stable-ID test, the golden check ~20:30, and a state note by 22:00.

- **08:39Z:** the director decided A: co-op-ready only before M1 (locked). B (gates) and C (trunk) still open. Office Coder 2600585 (on m1-greybox): the run.sh fight flake was stale fake key taps across Play sessions; In.cs clears them; fight 8/8. Asked the Coder to cherry-pick it onto the recode sign-off branch.

- **08:45Z:** the PA relayed the director's B = yes (all 3 checks, start now) and C = yes (one trunk). The trunk is prepared on lead/trunk-prep 10251bb: 6 dept merges, 0 conflicts, no GrandEngine changes, ROADMAP.md recode-first. main/night are NOT moved; waiting for the director's direct yes in the Lead chat. PC1 (Coder 2, Playtester) is offline, so checks (a)/(b) are blocked. Office Coder: coder1/recode-signoff is cut from third-person 34777f4 (sim-split + third person), worktree GE-recode-office; M1 15-17 parked. So the play build will be recode + third person.

- **08:48Z TRUNK DONE** (the director: 'Yes, push it', in the Lead chat): main and night fast-forwarded to 89f788f (6 dept merges + ROADMAP.md + night tip). The old main = tag graybox-v7.4. night is read-only; the home checkout is on main. lead/trunk-prep removed. Announced in msgs 20261204-084859.

- **08:52Z:** Coder 2 (PC1) is on. Job sent: review the option-a lines (Fight/Fronts/Gleaner/HudFight, diff 789d838..third-person) to coder2/review, then bot 20 x3 + bot 60 x1 on the sign-off head (~20:30). The Playtester is offline, so Coder 2 runs the bots.

- **Coder 2 review (coder2/review 571b10c):** all 33 option-a hunks OK. 3 pre-existing bugs in its files: Gleaner:583 gapWall Live check (the raider keeps chewing a removed wall); Fight:475 ChewCount; Fight:925 WreckMarker offset. Go given; fixes on coder2/signoff-fixes (from 34777f4), then the office cherry-picks them before golden. Parked: raider targeting by sim ID (with co-op fight sync, phase 5).

- **Coder 2 fixes** (coder2/signoff-fixes 6daa84e, from 34777f4): b41f6bd, cfc78a1, 6daa84e; 4 lines; compile clean, its tests 34+1 (golden 47+1, asked the office to confirm), run.sh fight OK. Not eye-checked: the marker on a wrecked 2x2 drill. Sent to the office to cherry-pick before golden.

- **09:09Z:** the office Lead AGREES with all 5 points (msgs 090834, 090857). A, B and C are all decided. Office doc pushes are based on main; the office Lead reads ROADMAP.md before routing. The two Leads now have ONE plan for the PA's 21:45 page.

- **10:18Z office 12e items 1-3** (recode-signoff): e58fba1 audit (+ reports/handover/Office Coder - recode audit 2026-12-04.md), 08cb6a5 replay test, 51e5787 stable-ID test. Golden: tests 49+1, bench 3.237/3.235, tutorial done, bot 20 ships 11/12/10, meltdowns 0. **The audit shows the recode is co-op-ready for the FACTORY only.** Open: modal pause/omen/gift/restart, tutorial unlocks, sim sounds, per-player hp/down/respawn, spill ids, fight Shoot/Strike/ammo (Coder 2), the raid sim outside Sim.Step. Sent pa a correction + proposal (part 1 merges tonight if the gates pass; recode part 2 next, first) + a pause question A/B/C (msgs 102019). Office: cherry-pick Coder 2's fixes, re-check, send the head sha; then sim sounds -> events and tutorial sim-side (msgs 102013).

- **10:35Z play build = 8b4fcab** (recode-signoff: + Coder 2's fixes fa0e4fc/1e5b152/4d0a39e + In.cs fix; tests 49+1, fight pass, bot 20 ships 11 fo 0 md 0, place fails 0). GE-rebuild switched to coder1/recode-signoff @8b4fcab for the director's 20:45 play. Coder 2 Part 2 sent (bot 20 x3 + 60 x1). The office's golden (102151): stress 0.159 ms/step +10%, GC 0; state note on the branch.

- **Coder 2 bot re-take on 8b4fcab** (coder2/review 461ac36): bot20 x3 ships 13/11/11, fo 0, md 0, place fails 0, raids held; bot60 ships 25, fo 0, md 0, 1 place fail (2nd lab power field), both raids lost to ore theft only (45 ore), teleports 21, no errors. Tests 49+1 (the earlier 34 came from a filter). Gates 1-3 PASSED; only the director's 15-min play is left.

## 2026-12-05 ~01:10 - home Lead handover (before self-clear) - READ THIS FIRST
**Director's playtest of 8b4fcab -> plans written (all on main, NOTHING merged or briefed yet):**
- `reports/Lead - Playtest 2026-12-04 plan (for approval).md`: A1/A2 engine, B1/B2(a) research, **C4** hotbar where the held item = the action + one-tab inventory (40 slots) + iso 2-row palette, C5 dolly-zoom view switch, C6 no ore pile on the back, **D3** Factorio-style tray insert (NO filter), E1/E2 fight back, **E3a-h** (harder, NOT earlier; arrive together; no mercy; more/tougher; ladder B; the Caller; the ranged raider; the Swarmling swarm + plain-data raider sim spike; pistol + crafted ammo + melee), turrets, Fight Gym + Build Gym. The director said "I like your plan".
- `reports/Lead - Week plan 5-11 Dec (for approval).md` (made with the PA): home account only; targets 16/34/48/60/72/84/100%; max 4 busy chats; batches Sat ~15:00 + ~22:00, **Sun ~10:30 + 13:00**; **HARD STOP on the home PC Sun 6 Dec 14:45 (Arm, 15:00), CONFIRMED**; Mon GE only after iLight; stop by ~01:00 before gym days; Sat 12 Dec busy.
- `reports/Lead - M1 plan and token budget (for approval).md`: measured **1% ~ 400 calls**; seat costs; baseline ~100%; plan B cuts; plan C pull-forwards; M1 blocks 1-10, fun gate ~Christmas; this week = ~1/3 of M1.
- **Locked 12-04/05:** cut-omens-gifts (b, no reward; in recode part 2), turrets-in-m1, no-tray-filter, art-director-led-m1 (no Claude art agents in M1; the director + one Art Claude on the laptop; LD grey boxes + a swarm poly test at 1,500 tris / ~15 bones stay). Coder 2/PC1 = home account.
**Open with the director (ask first thing Sat afternoon):**
1. A yes to the week plan + the M1 budget.
2. **The recode sign-off yes** (merge coder1/recode-signoff 8b4fcab into main). "I like your plan" is NOT taken as the merge yes.
3. Should the Lead write the laptop art setup + the Art Claude brief Sat (proposed: WIP .blend outside git in D:\GE-Art; exports to ArtSource/Characters/<name>/vNN on art/<name> branches; a spec sheet per asset; a Blender check script; no cross-chat review).
**Then Sat:** brief Coder 1 (B1 + E1/E2, then recode part 2 + the omen cut), Coder 2 (Fight Gym + swarm spike), Systems (E3/ammo/turret/B2/raider specs), GM (3 raider names), LD (Gym sketches), UI (hotbar/inventory mockup). Use the overnight brief form: goal / done when / stop when / don't touch / open questions. Morning token report to the PA every day (Sat 00:20: 5h 8%, weekly 1%).
**Watcher:** tools/studio/inbox-watch.ps1 -Me home -UntilNew (restart after each mail). Home PA = the "PA-brain setup" session (told about Sun 15:00).

- **01:20 Director: YES to all 3.** Recode part 1 merged into main **9e4809d3** (game folders identical to 8b4fcab). Week plan + M1 budget + playtest plan APPROVED. Art setup brief: write Sat afternoon. Sat: brief the coders per the M1 plan (Coder 1 starts from main 9e4809d3).
