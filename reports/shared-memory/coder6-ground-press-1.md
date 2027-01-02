---
name: coder6-ground-press-1
description: "Coder 6, 2 Jan 2027: GROUND-PRESS-1 (foundation shapes the land) built, switch OFF; newest state at the bottom; loophole closed"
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

**Floor rules 2, 2 Jan 2027:** pushed on survival/ground-press-1. press_up_m 1.1; a square with 3 sides of floor goes in level (cut to 2 m), else it steps 1 m up (director's own correction: NOT refused). No office file touched. Gate GroundPressRule; picture `stills/floor_20deg_new_rules.png`.
**Why it is narrow:** every block also needs the land flat 0.5 m round it, so a neighbour in an edge row already asks for the same cut. The rule fills lone cubes, never an edge row. A full level floor on a slope = begin at the UPHILL edge.
**How to apply:** open items: tree check red 7-8 cm (from 1.1 m), press time 8.3 ms needs a run alone, second player at one square seems to lose 2 stones (read, not tested). To test other numbers swap numbers.csv: -mySwitches ignores press_up_m.

**Director, 2 Jan 2027 (through the Lead): "Step up for now."** An edge block never cuts deeper than 1 m; it goes one level higher. No exception to the three-sides rule. "For now" = may be asked again; nothing to build.

## Office beam work beside this branch (Lead, 2 Jan 2027)
- Office builds the beam on `office/beam-1` from c342aa704, without ground press.
- Keep GROUND-PRESS-1 off: GridColumns.cs, GridHammer.cs, Frame/FrameSheetRows.cs; GridBuild.cs Piece enum, AimFloorPiece call near line 624 and one ghost call; GridSave.cs const at line 19, one Capture call, one Restore call after line 77.
- Piece save kinds: 0-5 taken, 6 = beam, 7 = brace. Never use 6 or 7.
- A small clash at GridSave 19 is expected and mended by hand at the merge.
- If a mend needs one of the office's lines, tell the Lead before writing.
- Open, only on the Lead's word: timing run alone (announce it), red tree check, three-sides loophole, bank steepness. grid.press stays OFF.

## Beam mouse walk (Lead, 2 Jan 2027, DONE: 14ae27264 pushed; verdict NO until the load loss is mended)
- Worktree coder6-freeclimb-0f9443, branch `survival/beam-walk-1` from 82b5edfbc. New file only: Hud/Editor/HudBeamWalk.cs (gate `HudGate.BeamWalk`, `-beamBlock` for stone blocks).
- Stills and results: notes folder `beam-walk-1/`. No office file changes; faults go to the Lead; the report ends with "may the director play the beam, yes or no".
- After it: timing run of GroundPressRule and GroundPress alone, announced to the Lead first.
- Main fault: on stone blocks a load drops a beam held by a brace whose foot is on the ground (GridSave.cs:79 SetFloor counts before FoundCells at line 83). Office's to mend; then rerun `BeamWalk -beamBlock`.

## Timing and bank, 2 Jan 2027 (DONE, pushed 5927ea064 on survival/ground-press-1, switch OFF)
- Timing alone: dearest press 7.8 ms (limit 8, thin), dearest whole placing call 20.7 ms.
- Bank of a deep block (cut over 1 m) eases out over 4 m, row `grid.press_blend_deep_m` (stand-in): 62 -> 50 degrees; gate `GroundPressBank`; picture `stills/bank_2m_cut_before_after.png`.
- Three-sides loophole CLOSED in 33c58da43 (2 Jan, the Lead's and the office's yes): one line in GridFoundLift.cs FoundLoad calls GridBuild.PressNeeds; silent with grid.press OFF. Small gap left: of two deep blocks side by side one can be taken.
- Open: tree red 7 cm; wood 7 cm red in GroundPressRule "steps last" (new since the timing run; also red with blend_deep 2, so not the 4 m; one end of the stick hangs 14-18 cm); snow lies over the edge blocks when a floor is taken up and laid again in the same place (both blends); snow cones hang in the air on trees far from the player until he comes near (DeadForestView FeetFollow looks only at the 9 tiles round him; Coder 4's file).
**Learned:** in a gate that lays two floors in one place, only the first one's picture is clean.
**Learned:** the gate `FoundationLift` presses ALT+F5 into the REAL save and then the next start stops on "continue the last save?"; move that file aside after a run. Its red "two floor squares on wall pieces" is older than the loophole mend.

## Second beam walk (Lead, 2 Jan 2027, DONE: verdict NO until one line is mended)
- Pushed 07476ecf9 on `survival/beam-walk-2` (office/beam-1 84e422aad + my two check files HudBeamWalk.cs and HudBeamHand.cs; gates `HudGate.BeamWalk`, `HudGate.BeamHand`, each with `-beamBlock`). No office file changed.
- The one fault: a row cannot go on past the far end of a 1 m beam (GridBeamSet.cs:57, K1 == K0 when Len is 1, so "far" is never true). Red on purpose: 4 lines slab, 3 block. After the office's mend rerun BeamWalk slab and block: all must be green.
- Way round that works: take the 1 m beam down, lay 2 m.
- Mended and proved: faults 1-5, 7-9. Fault 6 left out by agreement.
- Notes folder `beam-walk-2/`. Run scripts in the scratchpad: beam2.sh, hand.sh.

## Third beam walk (Lead, 2 Jan 2027, IN PROGRESS)
- Office mend f61f06519 on `office/beam-1`. My branch `survival/beam-walk-3` = that + my checks, new file HudBeamOne.cs (gate `HudGate.BeamOne`, `-beamBlock`), not committed yet.
- Six runs in the background: scratchpad one3.sh, walk3.sh, hand3.sh (each `slab block`); stills in notes `beam-walk-3/`; reports in reports/hud1/beam_{one,walk,hand}_{slab,block}.txt.
- Report owed: YES or NO, faults first, three stills (room frame, cross, bridge).
- Lead's addition: one YES/NO per tip. After the rerun on f61f06519, commit, then merge 52deb7a07 ("floor beside a beam") into survival/beam-walk-3 and run the new check: scratchpad HudBeamSide.cs (copy into Hud/Editor with a .meta), run script side3.sh.
- RESULT tip f61f06519: walk, hand, one all green on slab and blocks (reports in notes beam-walk-3/), EXCEPT one new fault seen on slab: right mouse on the middle of a floor lying on a beam took the BEAM (AimedBeam tie: floor top and beam top are the same plane). Same code in 52deb7a07. Clean stills: beam-walk-3/hand_block/a2_room_frame, hand_block/c2_cross, block/b3b_bridge.
- Tip 52deb7a07 merged into survival/beam-walk-3 (1abe2d6c3, not pushed); 8 runs going (side4, one4, hand4, walk4), stills beam-walk-3/tip2_*. HudBeamSide.cs not committed yet.
- Tip 52deb7a07 so far: walk + hand green on both grounds (notes beam-walk-3/tip2_reports). Floor beside: near 6/6 both grounds; from 4 m blocks 6/6, slab 0/6 (green ON the beam instead); snow under it from the far side on slab: always the square on his own side. Right mouse on a floor lying on a beam, eye above it: takes the beam 13 of 16 at the floor's middle (slab). Rerunning side4 + one4 for: standing on floors, two levels, the right mouse on blocks. Then commit HudBeamSide, push, report.
- REAL FAULT, both tips (same code): right mouse held on the middle of a floor lying on a beam, eye above it, took the BEAM in 2 of 4 real clicks (slab 1 of 2, blocks 1 of 2); standing on floors blocks 3 of 8 looks, slab 6 of 8. Cause: AimedBeam in GridBeamSet.cs, both tops in one plane; mend = the floor wins a tie. Last rerun side4+one4 going; then commit, push, report.
- My slab red in one_slab (1 m beam gone) = my BwPick right tap read as a hold on a slow frame; BwPick now looks at the sky first.
- THIRD WALK DONE, reported 2 Jan: NO for both tips, only because of the right mouse taking the beam under a floor; with that mended (floor wins the tie in AimedBeam), 52deb7a07 = YES after rerunning HudGate.BeamSide on both grounds. survival/beam-walk-3 pushed. Show stills: notes beam-walk-3/show/.
- FOURTH WALK 2 Jan, tip afadeacc5 merged on survival/beam-walk-3; new HudBeamRight.cs (real clicks); scripts side5.sh one5.sh (stills beam-walk-3/tip3_*). Report YES/NO to Lead. Found: office row I standing check is swallowed by a // comment.
- FOURTH WALK DONE: YES for afadeacc5 (38 of 38 real clicks per ground). Pushed on survival/beam-walk-3.
- NEW JOB 2 Jan PLAY-FIX-17: branch survival/play-fix-17 from origin/office/joint-17-play; 1 floor take-up (wall refuses -> take its floor), 3 Q put-down near fire (reproduce first; body falls and rolls, no jump, no freeze), 2 any number of benches (plan first if > 1 day). Order 1,3,2; each behind a switch ON for play sets; don't touch BuildKeep or fire rules; list office files in report; stills/clip for 1 and 3.
- PLAY-FIX-17 state 2 Jan ~23:40: mend 1 written (GridFloorOnWall.cs, GridBuild.Right; switch grid.take_floor_on_wall), gate HudFloorTake (needs GridBuild.GateLocked = true in batch, else no click arrives); gate HudFireQ = reproduction of Q by a fire (run BEFORE any mend). Reading: crash feedLays is off in effect (freeFedWood true); strongest suspect = Q HELD 0.5 s within 1.6 m -> WoodFireHold.FeedAll places + freezes the armful. Nothing committed yet.
- PLAY-FIX-17: f1d541a09 committed (not pushed). Scratch has the next two mends READY TO APPLY from the worktree root: j3/patch.py + HoldLetsGo.cs (Hold) + WoodFireLetGo.cs (FireScene) = Q mend, switch hold.q_lets_go; j2/patch.py + CraftBenches.cs (CrashWatch) = any number of benches, switch bench.any_number (also WindowMake.Stations must yield every CraftSlice.Benches). Apply only after the FireQ 'before' run.
- 2 Jan late: mend 1 PUSHED (survival/play-fix-17 a01ba945c). Mend 3 applied in the tree, uncommitted: 18 of 20 put-downs without a jump, the round's 20 cm pop mended by OnTheLand, FireQ run again (fireq_after2), then BenchPiece on the OLD bench code to get an old one-bench save. NEXT: commit mend 3 (rows in play set, SWITCHES.md, numbers.csv rows), then j2: CraftBenches.cs + patch.py + WindowMake.Stations, gate j2/HudBenchMany.cs (copy old with.sav to bench_many_gate/old_one_bench.sav), push, report. Tell the Lead: ground-press-1's CraftSlice.LandRode must loop over benches.
- 2 Jan 24h: mends 2 + 3 both applied in the tree and compiling, uncommitted; three.sh runs FireQ (fireq_after3), BenchMany (pf17b.csv), BenchPiece (switch off). If green: play-set rows hold.q_lets_go,1 + bench.any_number,1; numbers.csv rows hold.q_still_ms/q_move_max_s/q_roll_keep; SWITCHES.md; commit by path; push; report.
- 3 Jan: PLAY-FIX-17 DONE, all three mends pushed on survival/play-fix-17 (85a757640), reported to the Lead. Nothing open but the Lead's word.
- 3 Jan: Lead asks (a) fire feed proof: gate HudFireFeed.cs (uncommitted), runs feed2.sh -> scratch feed_new.txt/feed_old.txt, pictures N/play-fix-17/feed_new, feed_old -> labelled q_sheet; no fire rule change, numbers + proposal. (b) NEXT: ledge climb with Space onto built walls (1 and 2 blocks): diagnose table by piece, mend behind climb.ledge_on_built (OFF; ON in joint-17 set), don't raise limits or touch climb.from_deg, proof 10 real Space each + labelled stills.
- 3 Jan, later: new Q feeds: 80 of 80 caught (scratch feed_new.txt); old Q still running. LEDGE cause found in code: LedgeFind minDepth 0.4 m, but a straight built wall's arm is 0.375 thick ("too thin"); alone post 0.5 fails the 0.5-in stand check; column 0.3 fails both. Limit 3.2 m, so 1 and 2 (even 3) blocks are within it. No beams on play-fix-17. Mend plan: thin rule for IBreakCell tops in LedgeFind + end him on the wall's middle line (ClimbShift, MixClimber.Finish); gate HudLedgeBuilt.cs (diagnose first with switch off).
- 3 Jan JOB 3 (after fire feed + ledge climb; PLAN ONLY, no code): director DECIDED "Wreck ground B.. the wreck ground can be shaped too and the wreck pices sink or sit with it". On survival/ground-press-1 33c58da43, GridPress.PressFree must no longer hold wreck ground. Plan must answer: (1) what PressFree protects + why; (2) how each wreck piece kind follows (hull, props, logs, burning fire, storage, EVERY bench via LandRode, player builds on it); (3) what cannot follow (big hull) with my pick; (4) saves/co-op ids; (5) cost + files not mine; plus what is owed before grid.press can be ON (rows: press_up_m 1.1, >1 m only with 3 of 4 sides on foundation else one level higher, edge block steps up). Weak points first.
- Ledge job fact: also a 2nd check (top firm at 0.3-0.5 m in); stairs 45 deg, no built piece in the 60-75 gap; don't touch climb.from_deg. Mend + gate are in scratch led/ (patch.py, LedgeOnBuilt.cs, HudLedgeBuilt.cs).
- 3 Jan: JOB 3 plan page WRITTEN: notes ground-press-1/PLAN-WRECK.md (pick: whole hulls stay, land shaped up to their side; small pieces + drawn trunks sink/rise; nothing saved). No code until the Lead's yes. Finding: joint-17 has no press code at all; engine/fin/propeller/wing end float today with press ON. Report it together with the fire feed or ledge report.
- 3 Jan DIRECTOR DECIDED (via Lead) whole hull: NEVER tilts, never follows a cut; stands while ANY ground point under its footprint touches, even one vertex; only when ALL ground under it is cut away it drops straight down, no rotation, onto the highest ground left, then same rule again; shelter, fire, everything fixed moves down with it. Small pieces/trunks/benches as in my plan. ADD TO PLAN-WRECK.md before code: touch test + tolerance row, drop look (Lead's pick 0.5 s, thud, snow puff; what if he is under), fire + loot in the drop, save (one drop height per hull, lasting id), raising under a hull refused in words (Lead's pick). Queue: fire-feed sheet, ledge climb, then this.
- 3 Jan: PLAN-WRECK.md updated with the hull drop rule (touch = earth cut <= crash.hull_touch_m 0.05, snow ignored; drop = smallest cut; drop saved per hull). Waiting for the Lead's yes; fire-feed sheet and ledge climb come first.
- 3 Jan DIRECTOR CORRECTED (via Lead): "raising ground is allow.. but the wreck wont move up with it.. so it's sink with it". Raising under/against a hull is ALLOWED, never refused; the hull never moves up, earth rises into it. Fixed things stay with the hull, loose things ride the ground up. PLAN-WRECK.md section 3 holds it.
- 3 Jan: fire feed DONE, pushed: new Q 80/80, old Q 74/80 (6 rounds rolled 75-213 cm off on a tap); sheets N/play-fix-17/q_sheet_round.png + q_sheet_splitlog.png. NOW ledge climb: HudLedgeBuilt.cs copied in, diagnosis run 'led_before' first, then led/patch.py.
- climb diagnosis done (S/led_before.txt, stills N/play-fix-17/led_before): walls+columns 0/10 too thin/narrow, floor edge 8-9/10 (rays 12 cm apart miss the 8 cm slab). Mend applied in tree (LedgeOnBuilt.cs, LedgeFind/MixClimberWorld/MixClimber), run led_after on S/play18.csv.
- led_after: bare walls 1+2 high 20/20, 3 high 9/10, columns 19/20, floor edges still 8-9/10 (cause unknown, log run led_probe -> S/led_probe.txt). S/p4.py = carry so front foot lands on the thin top: apply after the run, then final run led_after2, sheet, switches row+SWITCHES.md, push.
