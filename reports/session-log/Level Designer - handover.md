# Level Designer: handover (PARKED 2026-12-07, for the Art and Layout seat)

The seat is parked for the new Milestone 1 (ROADMAP.md, re-plan of 6-7 Dec). Layout work moves to the Art Director chat. The older rounds are in git history (this file before 2026-12-07).

**Superseded:** the Engine is no longer a smelter, so all of the Engine face layout is out of date. That covers the Z2 trays and hoppers (v04-v06b), the P2 bar shelf, the stairs-in, the deck D-in, the lever box placement, grey box v05-v08 and the clash checks. They live in `ArtSource/Environment/{Trays,EngineGreyBox}/` and the `tools/blender/make_ld_trays_*`, `make_ld_engine_greybox_s0.py` and `ld_greybox_clash.py` scripts. Use them only as a reference.

**May still be useful (all stage 0, check against the new ROADMAP first):**
- **Ground Shaft kit s0 v01** (committed 62606f99): `ArtSource/Buildings/GroundShaft/` (5 FBX + blend + sheet + `log.md`).
  - Scripts: `tools/blender/make_ld_groundshaft_s0.py`, `tools/level/ld_groundshaft_sheet.py`.
  - Origin = tile centre; tops at 0.6 m (hop); COL_ boxes; chaining empties.
  - Open in log.md: the face sockets (pick B, two per face at ±18..20; it was tied to the old trays), the Bevel height, the Shaft Tunnel / Long Shaft gantry, and the Workbench stills.
  - The log.md socket section is **uncommitted**.
- **Playtest A yard check v01** (committed): `reports/explore/level/LD - Playtest A yard check v01.{png,md}`, script `tools/level/ld_yard_check_a.py`. It is based on the old start layout, but the method (distances and walk seconds from code positions) can be reused.
- **Gun turret s0 v01 + pads:** `ArtSource/Buildings/Turret/`, `reports/explore/LD - Gun turret s0 + pads v01.md`. Turrets are now weapon + mount, so recheck it.
- **Caller + ranged raider s0 v01:** `ArtSource/Creatures/{Caller,Ranged}/`. The enemy redo is pending.
- **Gym sketches v01:** `ArtSource/Environment/Gyms/`, `reports/explore/LD - Gym sketches v01.md`.
- **Landmarks v1 / World map v03 + Final push arena v01:** `reports/Level Designer - Landmarks v1.md`, `reports/explore/level/`. Both predate the direction rethink.

**How the LD worked:**
- Blender 5.1 runs headless (`"C:/Program Files/Blender Foundation/Blender 5.1/blender.exe" -b --factory-startup --python <script>`).
- FBX export: axis_forward -Z, up Y, FBX_SCALE_ALL. Blender +Y = Unity +Z.
- When you parent, set `matrix_parent_inverse = parent.matrix_world.inverted()`.
- Sheets are made with matplotlib in `tools/level/`.
- Code facts: `Grid.ToTile` rounds (tile centres on whole metres); see `Layout.cs`, `Fight.EdgeFar`, `Data/knobs.csv`.

**Rules that held:** files go to ArtSource only (never GrandEngine/Assets); the Lead commits; Workbench or Eevee, never Cycles; no Blender on the home PC until the Lead says it is free.

**State:** parked. Nothing is in flight. The only uncommitted LD edits are this file, the LD line in `reports/board/status.json` and the socket section of `ArtSource/Buildings/GroundShaft/log.md`.

## 2026-12-14 LAND-RULES-1 (Lead job)
- reports/design/land-rules/land_rules_v01.html (SVG inside) + land_rules_p1_starter_v01.png + land_rules_p2_land_v01.png; script tools/level/ld_land_rules_v01.py (sketch generator: beat growth 22-28 m, 50 m gaps, tree patches; FFT-noise land with ranges, passes, tundra, path search for flat ways and climbs).

## 2026-12-15 LAND-RULES-2 (Lead job)
- Out: reports/design/land-rules/land_rules_v02.html, land_rules_v02_map.png, land_rules_v02_page.png.
- Script: tools/level/ld_land_rules_v02.py (+ _data.py = list rows and sub-biome rules). Map seeds 3 and 17.
- Beat left out on purpose; one note at the end of the page says where it could hook in.

## 2026-12-15 LAND-RULES-3 (Lead job)
- Out: reports/design/land-rules/land_rules_v03.html, land_rules_v03_map.png, land_rules_v03_closeup.png.
- Script: tools/level/ld_land_rules_v03.py (+ _data.py); builds on v02 (same valley, seeds 3 and 17).

## 2026-12-20 CRASH-1 (Lead job)
- Out: ArtSource/Levels/CrashSite/v01/ (CrashSite_v01.fbx + .blend, CrashSite_v01_plan.png, CrashSite_v01_still_A/B.png, points.json, README.md cons first).
- Scripts: tools/blender/make_ld_crashsite_v01.py (`-- all|export|plan|stills`; Eevee stills use a fog box, a world volume blocks the sun), tools/level/ld_crashsite_v01_sheet.py (labels).
- Origin = spawn. Three walk-in hulls (hold faces the spawn, tail 40 m south, nose 45 m north), 120 m trail, 8 fires, 7 crew, axe 4 m, bench 12 m.
- Open: seed-1 ground flatness not checked; far-end finds L1-L3 are my picks.

## 2026-12-20 CRASH-1 v02 (Lead job)
- Out: ArtSource/Levels/CrashSite/v02/ (FBX + blend, plan with hop table + log table, night_A + night_trail stills, points.json with hops, README cons first).
- Scripts: tools/blender/make_ld_crashsite_v02.py (ray-cast line of sight per fire hop), tools/level/ld_crashsite_v02_sheet.py.
- F2 and F6 moved to unblock hops; all 8 hops seen, longest F5-F8 28.5 m. Logs W1-W6 (W1 9 m from F1, four at the impact).

## 2026-12-22 LD-ROCK-1 (Lead job)
- Out: ArtSource/Levels/TraversePlayground/Rocks_v01/ (Rock_Waist/Mid/Tall.fbx, 432 tris each, closed; stills with 1.8 m figure; profiles; rocks.json; README cons first).
- Scripts: tools/blender/make_ld_rocks_v01.py (bent subdivided cube, measures angles), tools/level/ld_rocks_v01_sheet.py.

## 2026-12-22 LD-LEAD-1 (Lead job, proposal only)
- Out: reports/level/ld-lead-1/ (option A lamp / B ember trail / C wind+drifts+hatch sheets, compare sheet, README with pick B, cons first).
- Scripts: tools/blender/make_ld_lead1.py (rebuilds the v02 site into _raw, adds options, LOS check), tools/level/ld_lead1_sheet.py.
- Findings: wake faces east, nose 54 deg left (out of view); hold open both ends must count as exposed; stand-in tree on the line.

## 2026-12-22 LD-CRASH-3 (Lead job, proposal only)
- Out: reports/level/ld-crash-3/ (field plan, night-shrink sheet, two night stills, reach.json, README cons first).
- Scripts: tools/blender/make_ld_crash3.py (v02 scene with tail moved 22 m south, new pieces/fires, stumps, all-pairs fire LOS), tools/level/ld_crash3_sheet.py (placeholder budget 25 m, rings 2.5+3.5*size, sight <=45 m).
- Open: Coder 3's real warmth numbers will move every ring and gap; nose is 2 hops (via F6), hold cut off from the nose after 23:00.
- Update 2 (12-22): the two lessons. F2 removed; F1 = small low wake fire, out 20:20 unless fed; F6 moved onto the line to the nose (first hop 17 m cold); torn engine + F3 moved 8 m south. New sheet LD-CRASH-3_lessons.png; shiver at budget/2 and death at 2x budget are my guesses.
- Update 3 (12-22): director's correction, no staged fire death. Fires last 1.5-4.5 h, none all night; F1 out 23:30 (not feedable lesson). Lesson 2 = return from the tail ~22:00, F3 out 21:45, detour F5->F4 27 m cold (2 m over budget).
- Update 4 (12-22): Coder 3's real numbers (shiver 60-65 m evening, 50 s/game hour). V1 wide 290x310 m (hops 62-75 m) vs V2 tight (needs shiver 14 / danger 19 / empty 25 m, loss ~7.3/s). Pick V2. Script tools/level/ld_crash3_v4.py. Fire flame-ends now 21:30-00:00.


## 2026-12-22 LD-CRASH-3 update 5 (e89c9e6b7)
- Director: no rule/clock change; lesson = time in the open. Sheet LD-CRASH-3_v5_collect.png, script tools/level/ld_crash3_v5.py (simulates careful/greedy evenings; V5_POLICY=rate|fill).
- 54 things: 77 wood, 15 finds; 492 s handling vs ~100 s in the open. Careful 8 wood + 3 coats, 0 health; greedy 13 + 3, ~6 health.
- Asks: Coder 3 timings, health rate at 0, coat effect, carry limit, smallOutHours order; Art one kit-bag prop; decision on bag contents.
- Action add-on (a5fa57244): patrol 1 ~21:10 route A (NE past F7/F6, in wake view); maybe group 2 ~23:00 route B (F10) or C (skid trail); fight spot 1 hold roof (3 m guess, 10 m out of F1 ring), spot 2 behind torn engine (in F3 ring); 5 ammo spots. Careful now 4 wood + 6 finds, greedy 12 + 4, 6 hp.
- 12-22 Lead: update 5 accepted, shown to the director. NEXT PASS (wait for his comments) uses Coder 3 measured values:
  pick-up instant (count 1 s), set down 0.4-0.5 s, axe cut 3.0 s (2 swings) = 2 sticks, 10 sticks per armful, carrying does not slow;
  walk 1.8-2.0 m/s, run 3.0-3.2; frozen soldier search 1.5 s hold; exposure full bar to shivering 35 s @20:45, 32 @21:30, 29 @22:30, 28 @23:30; refill 31-41 s.
  Patrol: swarm machine, health 20 (two rifle body shots), bite 14 hp per 1.1 s, moves at his walk speed; patrol 1 = 4 units ~75 s after waking on route A; group 2 = 7 at 22:30 (off by default).
  Nothing searchable at the crash today: bodies, lockers, cases, kit bags all need building.

## 2026-12-23 LD-CRASH-3 update 6 (eb84f4886)
- Sheet: reports/level/ld-crash-3/LD-CRASH-3_v6_collect.png. Script: tools/level/ld_crash3_v6.py (run tools/blender/make_ld_crash3.py first). The v5 script no longer reproduces the update 5 sheet, because the plan under it changed.
- Director: wake stays 20:00; no lead to the hull (LD-LEAD-1 closed). No comment on the map itself yet.
- Plan corrected to the laid model: the tail is back at the model's place, F5 at (19.0, -31.6). Con: F5's ring overlaps F3's; 58 m dark to F8. Still only in my plan: the engine's new place, seat row, pallet spill, ramp, galley.
- Measured values in the script: walk 1.9 m/s, cut 3 s for 2 sticks, armful 10 sticks, body search 1.5 s, ammo tap 1 s, cold table from CW-16/17, blizzard 23:36 (180 s of play).
- Fight spots: the hold's roof is out (3.9-4.2 m). Spot 1 = bench stack by the hold (0.9 m). Spot 2 = the nose's snow bank (1.9 m, walk-up, on route A). Roof option: the outer wing leaned as a ramp (not advised).
- Systems proposal SYS-WRECK-1 not decided: if approved, the 6 kit-bag marks go and their finds move onto crew and ammo marks.
- Guesses still open: 6 sticks a crate, item positions, health lost a second at 0.


## 2026-12-24 LD-GEN-2 (3d3d612d1) and LD-CRASH-4 (a7cf453cc)
- LD-GEN-2: reports/level/ld-gen-2/README.md, seed1-3.png, step1_cover.png. Tools: tools/level/ld_gen2/ (dump.cs.txt is compiled with copies of ValleyNet.cs + Noise.cs by Unity's bundled Roslyn, outside Unity; the .py files read the dumps through LDGEN2_DATA).
- Findings: Watcher sees 76-77% of the land; no cliff closes anything; land is mirrored past the 5 km edge (903 m from the start on seed 1); the 8 km world is decided but not in the code. Watcher seats are typed in for seeds 1-3 only.
- Order proposed: 1 cover rocks (1 day), 2 8 km map, 3 sled roads, 4 cliff lines, 5 ice, 6 places + materials.
- LD-CRASH-4: reports/level/ld-crash-4/README.md, crash4_seed1.png, crash4_seeds2_3.png (sites.py, crash4.py). Sleeper 359-402 m out, first scout's line at 236-249 m, second scout about 380 m beyond the sleeper. Seed 2 needs one placed rock.
- Two questions each for the director at the end of the pages.
- Git: do not use --autostash in the shared folder while another session has open edits. It took Systems' vehicle files away for some seconds (nothing lost, they rewrote them; the copy is still in the stash as 7b814e904).


## 2026-12-24 LD-ROCK-1 cover rocks (abac0d082) and LD-CLIFF-1 (1ef72e45e)
- LD-ROCK-1: reports/level/ld-rock-1/README.md. tools/level/ld_gen2/rocks.py (rule), rocks_draw.py. Cover 22/20/27 -> 69/69/74% within 1 km. Every group needs a rock of 3 m or more; low rocks hide nobody (sight points 1.6 and 0.9 m, not lowered by crouch). One hand rock does not fix seed 2; a mending step (3-4 groups) does it on all seeds. 2.5 days (guess).
- LD-CLIFF-1: reports/level/ld-cliff-1/README.md. cliff.py (rule), cliff_more.py, cliff_draw.py, cliff_patch.py + cliff_still.py + cliff_still_label.py (Eevee still). Line round the lowest eighth of the land, 109-187 m from the crash, 25 m high, 3 gates, hand ways each 450 m. Gear hardly matters there; it matters at a second line (quarter of the land).
- Corrections to LD-GEN-2: climbing is 0.84 m/s (measured in CLIMB-1c), falls cost 10 at 2 m and +10 a metre, so shelves 6 m apart.
- If both are built, rocks are placed after the cliffs, so the rock numbers must be run again.
- Older job with the same name LD-ROCK-1 = the three climbing rocks (70ec6ef08).
- Questions for the director stand at the end of both pages.

## 2026-12-24 Correction pass (374f0870f)
- LD-ROCK-1 v2: groups are Lone rock (B + low), Two stones (C + E + low), Long wall (A + D). Only A, B or C lead. Hidden 9 / 11 / 16 m2, measured on the real models by rock_groups.py (Blender). Long side to the Watcher, within 30 degrees.
- Way home: 45 m now needs 6 / 6 / 5 added groups, not 3-4. They stand 21-40 m apart and break the 62 m spacing there. With 3-4 groups the runs are 45 / 50 / 51 m.
- First coal: on foot with the sledge, below the first cliff line (cliff_coal.py). Seed 2 has no such ground at the cliff's foot.
- LD-GEN-2 step 1 points to LD-ROCK-1. LD-CRASH-4: random raid side today, no hand-placed rock.
- Run: LDGEN2_DATA must point at the dump.cs output; it lives in a scratch folder and can be made again.
- LD-CLIFF-1 checked, PASS WITH NOTES, notes worked in (d488bef1f). Question 1 now asks whether a closed line may replace the open mountain foot he asked for on 14 Dec. If no: one broad open slope near the crash, then run cliff.py and cliff_more.py again.

## 2026-12-24 LD-MAP8-1 the round 8 km land and one ramp (938a7ddc5)
- Page: reports/level/ld-map8-1/README.md. Tools: tools/level/ld_gen8/. Sent to the Checker, no verdict yet.
- DECIDED by the director 24 Dec: rocks first, then the 8 km map; about 30% bare ground; short ramps ("The ramps need to looks natural okay"); first sleeper about 400 m out, first scout on the way; crouching hides; fields bare up to about 170 m from cover. LD-CLIFF-1 is NOT answered: do not build on the cliff line.
- Round rule: make_round.py patches a copy of ValleyNet.cs; roundR 0 gives today's land bit for bit (fingerprint 17980900390205314243, seed 1). roundR 3200, fade 800, edge +-300 m, one trunk valley, one 750 m giant. Dump: `dotnet dump.dll out m 3200 8000 816 750 1410 1700 1 2 3 4 5 6`, compiled with Unity's bundled Roslyn, then set LDGEN2_DATA to the out folder.
- Data and dump.dll are in this session's scratch folder (gen8/) and can be made again.
- Ramps are rubble fans: only add ground, 15 degrees at the top, 8 at the foot. Laid by fan.py after the land, not in the changed C# copy.
- Corrected: "he can walk any way for 3 km" (LD-GEN-2) was wrong; the storm is 1.7-2.2 km off on the nearest side.
- The rings on the giant are the game's shelfEveryM 50 rule, not mine.
- Next for LD: refit crash, sleeper, scouts, rocks (rocks.py has seats typed in for the old seeds 1-3; use check8.seat), after the Lead says go.
- Questions open: storm about 2 km from home on one side (my pick yes); one big mountain or more (my pick one).

## 2026-12-24 LD-CLIFF-2 the cliff line against Art's kit (94ba34d49)
- Page: reports/level/ld-cliff-2/README.md. Scripts: tools/level/ld_gen2/cliff_kit.py, cliff_kit2.py, cliff_kit3.py, cliff_kit_draw.py. Sent to the Checker, no verdict yet.
- Five changes: wander x0.25, top 24 m over the foot, hand ways only where a cone fits (10 m, 20 degrees), 45 degree bends are fine, cliff sinks into the hill at gates.
- With the cone only 6 / 8 / 11 hand ways fit. Seed 2: one within 1.5 km. A 4th gate only helps its far places; better a rubble fan for one hand way near the crash.
- Asked of Art through the page: a step piece, a far version, the cone's size.
- On the 8 km land: leave the sinking edge out of "the lowest eighth", and run everything again.
- Checker passed LD-ROCK-1, LD-GEN-2, LD-CRASH-4, LD-CLIFF-1 (436fa1a59); its four page notes are in (d4714dba7).
- LD-MAP8-1: Checker PASS WITH NOTES (94530be6c), all notes worked in. New first fault: on foot he stops half way up the big mountain (366-396 of about 760 m); bare hands reach the top on seeds 2, 3, 4 only. The game has no rule for the Watcher's distance: CrashWatchRig.Seat puts him up to 900 m down from the peak.
- LD-CLIFF-2: Checker PASS WITH NOTES (451856a9f), worked in. New first fault (cliff_kit4.py): with 45 degree turns only, 24% of the pieces are corners and the ground changes over 0.5 m under 70-77% of them, so lay the pieces first and shape the fine ground to them. Asked Art for a 15 degree wall. Hand ways on the calmer line: 6 / 6 / 8. LD-MAP8-1 is PASS.
- LD-CLIFF-2 is PASS (eaf3dfb69). The Checker's run with 15 degree turns: 0.8 m off the line, ground steps over 0.5 m on 39-48% instead of 71-77%. Waiting: director on LD-CLIFF-1, Lead's go for the refit to 8 km.
- LD-CLIFF-2 follows ART-CLIFF-1c and 3: plain walls may be buried 2 m, Ledge_4b (4.2 m up) and hand ways never; dip follows the notch (way A 2.2 m wide at the bottom, 5 m at the top; way B 2.5 and 4.5), full height again at the piece's edges; real cone sizes; shelves 1.0-1.9 m, not counted on to stop a fall.

## 2026-12-24 LD-CLIFF-3, LD-FIRST-8, LD-FAR-1: the refit to the round 8 km land
- Pages: reports/level/ld-cliff-3 (77cb4f67e), ld-first-8 (379e4bc5f), ld-far-1 (791ffe569). Sent to the Lead and the Checker together, no verdict yet.
- Scripts in tools/level/ld_gen8: cliff8.py (the line; writes cliff8_<seed>.pkl to LDGEN2_DATA), then cliff8_draw.py, first8.py, far1.py. The land data (m_1..6.bin and .edge) is in the session's scratch folder gen8/out and can be made again, see LD-MAP8-1.
- Line rule: lowest eighth only on land over 800 m inside the storm edge; straight out through the sinking strip; no gates or ways in the last 400 m; a hand way needs five straight pieces (10-15% of the line fits).
- Sled ramps of LD-MAP8-1 are not in the cliff numbers.
- The cliff hides land from the Watcher: always work out its sight with the 24 m on top (raised() in first8.py).
- Day fog is a low layer: it thins with height over the crash's ground. Use fog(distance, height) in first8.py, not the plain "90% at 135 m". Read from the Coder's branch, not on main, not measured.
- Open for the director: closed line or open foot (my pick closed); what waits above the cliff (my pick one small wreck with a roof, 3-5 min past the first gate); how he finds the first way up (my pick a 10 m broken mast beside the nearest hand way; does not work on seed 3).

## 2026-12-24 LD-CLIFF-TEST-1, and corrections to LD-FIRST-8 and LD-FAR-1
- LD-CLIFF-TEST-1 (f7179b17c): reports/level/ld-cliff-test-1. Two walls north of the crash, seed 1, gate between them. Scripts test1_cut.py (needs LDGEN2_DATA), then test1.py, test1_check.py, test1_still.py (Blender), test1_draw.py.
- Trick that saves earth: put the cliff's foot where the slope starts, not on the 25 m line.
- Banks must be round and 46 degrees. Two flat 45 degree faces meet in a ridge of 35 degrees, and he can walk up that.
- Raw FBX: the front looks to +Z, Art's page says -Z. The page has a one-piece test for the coder.
- If Art doubles the notch (ART-CLIFF-1e): only the dips change in shape() of test1.py; make a new ground.bin.
- LD-FIRST-8 was sent back and is corrected (53e16f2a2): the body was seen in the game's log at 300 m on seed 3 only, never at 820 m. 28-31 min to 300 m, 16-20 of them empty. New pick: a small wreck with a roof half way between the last gate and the Watcher. The old pick (3-5 min past the first gate) is withdrawn.
- LD-FAR-1: the mast is a test for Art first, not yet a question for the director.

## 2026-12-24 LD-MARK-1 version 2 and LD-ABOVE-1
- LD-MARK-1 (77df54e04) replaces 4c84a5017: version 1 marked ways on seeds 2 and 3 that lead away from the Watcher. The rule now asks that the way leads on. Seed 2 is weak (7.2 min out, unseen by day), seed 3 needs a second lamp.
- LD-ABOVE-1 (f70f5f4ce): wreck 6.4 / 5.4 / 11.8 min past the marked way, camp half way from there to 300 m. Scripts mark1.py, above1.py in tools/level/ld_gen8 (above1 about 1.5 min a seed).
- Open conflict: SYS-WRECK-2 version 5 puts the flight suit at the last gate. The marked way does not pass it. My pick: move the suit to the marked way. The cold on my way is not counted, that is for Systems.
- SYS-WRECK-2 version 5 asks the Level Designer, through the Lead: a lower way on seed 2, a shorter one on seed 1, and the torn wing seen from the gate. The marked way may answer the first two. The third is not started.
- Queue empty. Not verified in the game: all sight lines and walking times.

## 2026-12-24 LD-MARK-2 and LD-CLIFF-TEST-2
- LD-MARK-2 (5df39cfa9): the crash is chosen by the mast. Today's crash rules leave no place on seeds 2, 10, 11, 12. A little wider leaves only seed 11 without. Seed 2 passes on paper, but the walk to the Watcher grows from 30 to 41-44 min. My proposal: also at most 45 min in all.
- To repeat: spots.diff.txt (generator lines), mark2.py (13 min on 8 cores), mark2_read.py, mark2_draw.py in tools/level/ld_gen8.
- LD-CLIFF-TEST-2 (be5558a7c) replaces LD-CLIFF-TEST-1, whose ground had an opening at the step piece. Always run holes.py after a change to the ground or the pieces: thin rock needs the jump 0.7 m further back.
- Piece turns now differ (194 and 179). Read them from pieces.csv.
- LD-ABOVE-1 version 2 (cc37b1a1c) passed with notes. LD-ABOVE-2 is in the Lead's queue, not sent yet.
- Open for the director: closed cliff line or open slope (my pick closed), lamp on a mast (yes), build the test stretch first (yes).
- Queue empty. Nothing was checked in the game.

## 2026-12-24 LD-MARK-3 and LD-ABOVE-2
- LD-MARK-3 (c6abddf1f, wording ca60dd8ae) passed with notes. The Lead ruled: no hill cutting, the mast stands on a slope (ART-MAST-5), storm not nearer than 1.5 km. LD-MARK-4 must recount, and its list replaces "Good worlds".
- LD-ABOVE-2 (reports/level/ld-above-2): wreck places and finds on the 15 worlds of the OLD list. After LD-MARK-4 run above2.py again on the new places (30 s a world), then above2_draw.py.
- The land gives no cover from the Watcher up there. My pick: none on the first trip, build it for the later one.
- Order: LD-CLIFF-TEST-3, LD-MARK-4. The Lead sends them.

## 2026-12-24 LD-CLIFF-TEST-3, LD-MARK-4, LD-ABOVE-2 version 2
- LD-CLIFF-TEST-3 passed with notes; the four notes are on the page. Open with the Lead: hands reach the top of the end banks at 48 degrees or more.
- LD-MARK-4 (fb0e7a222): 32 of 40 worlds good without cutting. Out: 8, 14, 15, 16, 23, 27, 35, 39. Check still open.
- LD-ABOVE-2 version 2: 31 of the 32 have a wreck place, seed 17 has none in 14 min. On seeds 6, 21, 29, 32, 33 the wreck forces another crash place than LD-MARK-4: use places.json of LD-ABOVE-2.
- The pilot must sit on the dip's floor straight ahead of the climb. Beside the mast the notch hides him.
- To repeat: mark4b.py, then above3.py <mark4b.pkl> <outdir> <seeds> (STEEP=15 TRY=12 for seeds 5 26 29 31 36 40), then above3_draw.py. About 1 min a crash spot.
- The Watcher is never the goal of a trip (director, 24 Dec). Trips aim at the next thing higher up; its gaze is a danger on the way.
- LD-UP-1 and LD-WATCH-WAY-1 are cancelled: the first sleeper must be proven fun first.

## 2026-12-24 LD-SLEEPER-1, and the cliff decision
- READ FIRST: memory cliffs-free-loot-on-cliffs. The director rejected the closed cliff line, gates, planned hand ways and seed lists. Cold is the gate. Simple rules. Loot goes on cliffs. LD-MARK, LD-ABOVE and LD-CLIFF-TEST pages carry a VOID line.
- The snow drift at a marked way is stopped, so the LD-MARK-4 correction was not made.
- LD-SLEEPER-1 version 2 is on plain seeds: all 40 have a place, seed 37 a poor one. List: reports/level/ld-sleeper-1/sleepers.json.
- Next: LD-CLIFF-FREE-1 (cliffs where the land is steep, loot on cliffs, cold as gate, three seeds). Art's ART-CLIFF-FREE-1 waits for it. Then ask the Lead.

## 2026-12-24 LD-SLEEPER-1 version 3 and LD-CLIFF-FREE-1
- Director's answers: the sleeper may stand in the open, the Watcher may see him in the first raid, no marker, many sleepers, and they come back at a new place.
- LD-SLEEPER-1 version 3 (e5662d1ae): sleeper2.py gives all places on a seed. sleepers.json has proof_places, three per seed. Numbers per world and return times wait for the director.
- LD-CLIFF-FREE-1 (fa8f2efdd): free1.py (SQ=60), free2.py, free3.py, free1_draw.py. Rock is any land over 42 degrees. Three questions are with the Lead for the director: mast beside the pilot, first finds on open ground, seeds without near rock.
- Tried and dropped: breaking slopes into steps by noise. No more finds near the crash.
- For sight between two points use sees() in free3.py. seen() looks at the whole land and is slow.
- Next: ask the Lead.
- LD-SLEEPER-1 version 3.1 answers the Checker's four notes: the three proof places are the first three of the rule's own list, 150 m from the crash too, one easy place on every seed, and each place has a facing (down the slope).

## 2026-12-24 LD-CLIFF-PATCH-1 and LD-RAID-GROUND-1
- LD-CLIFF-PATCH-1 landed (91acbcf61). The game's land code runs outside Unity: tools/level/ld_gen8/patch.
- FAULT: the crash world runs the old land (start (8, -130) on the world's middle, no roundR). The 8 km land is only in my tools. Everything placed for it (sleepers, finds, patch, small wreck) does not fit the game yet.
- raid_game.cs.txt gives the game's own land; it matches Coder 3's logs. Use it for anything the director plays now. The Watcher's eye is 925 m over its seat and 65 m forward.
- v3.1 sleeper places were checked on 9.8 m cells and miss creeks and banks. Check places on 1 m ground.
- Pick: seed 1, place 1 (20, 360 from the crash). Reserve seed 2, place 1 (-290, 220).
- Next: LD-TRIP-UP-1, after the director's answers on the mast and the low finds.

## 2026-12-24 LD-TRIP-UP-1 and LD-LAND-GAP-1
- LD-TRIP-UP-1: crash, pilot, small wreck on the 8 km land. One day is enough on 8 of 40 seeds, seed 1 among them. With two pieces of wood on arrival and eight at 20:00 he lives through the night on all 36 seeds that work.
- Run trip1.py on the f3 finds (they match finds.json), not on f2 or f260.
- LD-LAND-GAP-1: what the 8 km land needs in the game. make_round.py still fits Coder 3's ValleyNet.cs of today.
- Corrected: "crash places 4,413 m apart" was wrong (two coordinate systems). LD-CLIFF-FREE-1 has the Checker's seven notes.
- Next: ask the Lead.
- LD-TRIP-UP-1 version 2 (Lead's order): counted on 1 m ground with land1m.py. All 40 seeds have a wreck place now, and one day is enough on 14. Version 1's numbers (8 seeds, 36 seeds, 29.6 min) are dead.
- Use walking ways only. The fastest way climbs up to 78 m by hand in one go.
- LD-RAID-GROUND-1 has the Checker's six notes. LD-LAND-GAP-1 lists which pages to recount.

## 2026-12-24 LD-PLAY-MAP-1, LD-SLEEPER-GAME-2, LD-WRECK-SEEN-1
- LD-PLAY-MAP-1 (8b79cc756): the map for the first sleeper play, seed 1, place 1. Game land.
- LD-SLEEPER-GAME-2 (40b23fdab): three places on each of 40 seeds, game land. No easy place on 6, 8, 12, 20, 35. Coder 3 has the commit.
- The game's start is one fixed point (8, -130). It is open water on seeds 12 and 20, and over 20 degrees on eight seeds. Told the Lead.
- LD-WRECK-SEEN-1 (8 km land, proposal): put the wreck at the good place soonest from the pilot; torn pieces where he still cannot see it; footprints as a second try.
- Art allows humps of 0.15 m under the wreck, not my 0.6. Only seeds 11, 15 and 34 have such a place. Waiting for the Lead: deeper snow foot or not.
- Next: ask the Lead.

## 2026-12-24, later: the Lead's four-job queue
- LD-SLEEPER-GAME-2: the rule takes places to avoid (`avoid=x,z`, `all`). 4 to 15 places per seed within 540 m. Beyond that a bigger land dump is needed.
- LD-WRECK-SEEN-1 version 2: three_ways.png from his eyes. My pick changed to the gunner's footprints, smoke second, torn pieces last.
- LD-TRIP-UP-3: the trip already used Systems' curve (0.05, 20 m, 1.5). Nothing moves. Curve not decided.
- LD-TRIP-UP-1 and LD-PLAY-MAP-1 have the Checker's notes.
- Humps under the wreck: keep 0.6 m as a guess until Art answers the Lead.

## 2026-12-24, night: the five-job queue, after the Checker
- LD-CRASH-PLACE-1 v2 (a6ea7ddf0): hull middles come from CrashSite_v02.fbx. Seed 1 stays at (8, -130) by the Lead's order, though it breaks two limits. Not for the game before the Checker passes it. The first play stays on seed 1.
- LD-PLAY-MAP-2: maps for seeds 7 and 13. Seed 7 needs the new crash place in the game.
- LD-BEAT-3 v2: 63 % mean on 40 seeds. No rocks in the rule. The wreck's fin (8.2 m) must stay in Art's next look.
- LD-CRAFT-CLOTHES-1 v2: coat at the crash, two soldiers in empty squares, parachute near the pilot. beat3.py places them.
- LD-TRIP-UP-3 v3: one day on 25 of 40 seeds (12 at today's place). Windy days counted.
- Open: burnt trees in the beat, 1 cloth at the crash (director); two days on every seed (Lead).

## 2026-12-24, late: only interesting things count
- LD-BEAT-PLACE-1 (acee20b1a): 110/51/71 placeholders on seeds 1 to 3, game land. For Coder 5.
- LD-BEAT-4 v2 (8 km land): 34 per square km for 65 %, 29 if 1 in 5 is lit from 150 m. In front of him only: twice as many. 24 kinds. Ordinary rocks and trees do not count (director).
- LD-SLEEPER-FAR-1 (game land): 1,685 more places out to 1,400 m on 40 seeds, all through the copy of the game's check. 682 fit in one day, 65 are easy.
- The game's camera is 70 degrees (OneValleySettings, fov). beat4.py and wreck_seen.py use it now. LD-BEAT-3 and LD-BEAT-PLACE-1 were counted with 60.
- LD-WRECK-SEEN-1 v3: no trail to the wreck. He sees it at once from the pilot on 4 of 40 seeds, not 9.
- The game's land is 5 km across (ValleyNet.worldM).
- Open: all round or in front (director), 1 cloth at the crash (director), two days on every seed: answered by the Lead, no, as the land gives it. LD-CRAFT-CLOTHES-1's soldiers must be laid again with LD-BEAT-4.
- Next: ask the Lead.
- The Checker has passed LD-BEAT-4 v2, LD-SLEEPER-FAR-1 and LD-WRECK-SEEN-1 v3. The last notes (captions with the 70 degree view) are worked in. Captions on the two wreck pictures were changed on the picture itself, not in the drawing scripts.
- The queue is empty. Resume with: "Read the Level Designer handover, then ask the Lead for the next job."
- LD-BEAT-PLACE-2 takes the place of LD-BEAT-PLACE-1: 155/137/121 things on seeds 1 to 3, 64 to 69 % in sight with 70 degrees, no glow counted. Script `beat_place2.py`; chosen on one set of walks, counted on another.
- The soldiers of LD-CRAFT-CLOTHES-1 are laid again only after the director's answers on 'in sight' and the cloth (Lead).
- LD-PLAY-MAP-3 (game land): the land files agree with the game; my list's 'ice on the way' is for the easiest way, not the straight line. 46 of 120 near places have open water on the straight line, 5 fail a 50 m dry-detour rule (10 in the list the game has today). Scripts dry1.py, dry_draw.py. Open with the Lead: new places for the five failing ones (seeds 2, 23, 26, 29, 33)?


## 24 Dec 2026: LD-SLEEPER-LIST-3 done, resting

- New list: reports/level/ld-sleeper-list-3/crash_and_sleepers_game_40_v3.txt (game land, new crash places; '#' lines are skipped by the game). Replaces the sleeper places of LD-CRASH-PLACE-1.
- Rules now: dry way at most 50 m longer (8 m from open water, ice 7.2 cm or more); place 1's straight line clear of open water; the game takes easy places first, so an easy place must not stand behind a place 1 that is not easy. Seed 1 never moves.
- LD-PLAY-MAP-3: the Checker's five notes are worked in (dry_far.py holds the far and beat check).
- Open with the Lead: a game picture at the bank of seed 1, scene (16, 20) looking north; 12 far places to leave out.


## 24 Dec 2026: LD-SLEEPER-LIST-4 done, resting

- List: reports/level/ld-sleeper-list-4/crash_and_sleepers_game_40_v4.txt. Not in the game; the Lead says when.
- New rule for place 1: at most 35 degrees along the straight line, 39 under it (game: hands from 42, refused over 50, packed snow slides from 39).
- Ice: the crash world carries him on 5 cm or more whatever he weighs; the weight rule (IceField.cs) runs only in the ice test scene.
- Open with the Lead: a least angle between the sleepers (seeds 15 and 35 are under 10 degrees); seed 1 after WATER-LOOK-1.


## 24 Dec 2026: LD-SLEEPER-LIST-5 done, queue empty

- List: reports/level/ld-sleeper-list-5/crash_and_sleepers_game_40_v5.txt. Not in the game; the Lead says when.
- Rule: the three sleepers at least 30 degrees apart. Seeds 8, 9 and 35 cannot (25, 24, 14 degrees). 21 far places drop out.
- The Lead sends the next job after the director's play tonight. Start nothing new.

- Checker's notes on list 4 are in the LIST-5 page: seeds 6, 8, 9 and 35 have no easy place; first sleeper of 8 and 35 lacks wood; steep ground 5 m beside the line on 19 and 23.
- LD-BEAT-PLACE-2 file repaired: four things on seed 2 moved out of the raid ground (places 49, 50, 63, 70). Seeds 1 and 3 unchanged. Coder 5 must copy the file again if it was already taken (goes through the Lead).

- Lead's ruling: seeds 8, 9 and 35 stay below 30 degrees. The Checker passed LIST-5 with notes (6dd358112); all are in. The list goes in after the director's sleeper verdict and the Lead's word. No new job until then.

- Lead's ruling: seeds 8 and 35 keep their places, marked "not for a first play: too little wood at sleeper 1". Seed 2 beat-file note goes to Coder 5 through the Lead.


## 25 Dec 2026: LD-TIERS-1 done, queue empty

- Page: reports/level/ld-tiers-1/README.md. The round 8 km land, seeds 1 to 5, and the game's land, seed 1. Scripts tiers.py, tiers_draw.py.
- Equal heights: tiers 1 to 3 hold 81 % of the land, tiers 5 to 8 hold 4 % (one mountain). Tiers 2 and 3 are open from everywhere, so a guardian at the way up cannot work there.
- On foot he stops at 368 to 390 m, with hands to 50 degrees at 383 to 429 m, to 60 degrees at 458 to 647 m. LD-MAP8-1's "hands reach the top on seeds 2 to 4" was wrong (coarse ground).
- The game cools 0.06 degrees per metre (OneSnowSettings, Coder 3's branch). 0.25 is only in the old snow test scene.
- The Lead shows the director. No card unless the Lead says.

- Items 8 and 9 added the same day (parts 8 and 9 of the page, 20 seeds, scripts cross.py, cross_count.py, cross_draw.py).
- A biome that needs distance AND height: steady on all 20 seeds with 1.5/3/4.5 km and 95/191/286 m. With 2/4/5.5 km and 120/240/360 m seed 3 has no tier 4. Tier 4 is always the Watcher's mountain.
- Walking distance is a poor ruler on the mountain. Straight-line steps 1/1.8/2.5 km gave the steadiest tier 4. If chance picks patches, always keep the largest.


## 25 Dec 2026: LD-TIERS-1 fixed, LD-GIANT-2 done, queue empty

- LD-TIERS-1: both Checker rounds are fixed in 4677bdbbf (new scripts gate_pool.py, hands50.py).
- LD-GIANT-2 page: reports/level/ld-giant-2/README.md. The massif is form 1 in tools/level/ld_gen8/make_massif.py. Form 0 gives the old land byte for byte. Forms 2 to 5 are the rough A, C, D1, D2.
- Counted on seeds 1 to 5 every 4 m: over 286 m 18.8 to 20.5 % (today 6.4 to 8.2 %); every tier has a flat place 146 m or wider.
- Known faults: less ground than today above 572 m; hands reach the top on all seeds, feet on 1, 3 and 4; basins have 2 to 8 ways in; a cliff band round the crown sits close to the 24 Dec "no cliff line" decision; same layout on every seed.
- Waiting for the director: is this the mountain, gear for the crown or not, basins harder to enter or not. If the shape changes, rerun nets, 4 m ground, giant_count.py, giant_seen.py, giant_draw.py.
- If accepted: round 8 km land first, then the form in ValleyNet.cs, then all place lists again (seed 1 start moves 3.8 km).


## 25 Dec 2026, later: LD-SIZE-1 and LD-BIOME-1 done, queue empty

- LD-SIZE-1 page: reports/level/ld-size-1/README.md (af4d58f1d). formScale in make_massif.py stretches only the back and the far wings of the massif. Scale 1 gives the LD-GIANT-2 file byte for byte on seed 1.
- Settings (roundR, worldM, cells, scale): 3200 8000 816 1; 5200 12000 1224 1.5; 7200 16000 1632 2. Giant 1700 m from the middle, start 2900 to 3500 m from it. Tried and dropped: stretching the front too (the mountain sinks out of sight), and moving the giant outward (no start sees it).
- Open fault: with all start rules on, 12 and 16 km find a start on only 2 of seeds 1 to 5. Seed 1 at 16 km was made with startSeesM 0.
- load8's 'v' is sight from the old 1000 m figure's eye, not from the mountain top. Use topseen() in sizes.py.
- LD-BIOME-1 page: reports/level/ld-biome-1/README.md. biomes.py counts, biomes_draw.py draws. Areas of 700 m, sub-biome by rank, so none can be missing.
- Known faults: over half of Valley floor is the outer rim; the tier 2 boss is nearer than the tier 1 boss on all 20 seeds; patches 0.9 to 3.3 km across, bigger than the 600 m to 1.5 km target; straight borders.
- Waiting for the director: boss order, rim as its own sub-biome, world size.


## 25 Dec 2026, evening: LD-GIANT-3 and LD-BIOME-1 at 12 km done, queue empty

- Director decided: the world is 12 km across. Tower on the summit, pocket opens toward the start.
- Pages: reports/level/ld-giant-3/README.md and reports/level/ld-biome-1/12km/README.md.
- Settings: roundR 5200, worldM 12000, cells 1224, giant 1700 m from the middle, formScale 1.5, formOpen 1, crownForm 1, startFrontTan 0.2 (widens to 0.9 by itself), start 2500 to 3500 m from the giant, startSeesM 170, startSeesPocket 0.15 (given up last, only seed 9), startLevelM 17. All off gives the 8 km land of seed 1 byte for byte.
- Tools in tools/level/ld_gen8: open_count.py, open_sight.py, open_draw.py, biomes12.py, biomes12_draw.py.
- The start of seed 1 moved between 4c64a8308 and the final pages (rule: sees 15 % of the pocket).
- Known faults: less high ground than the closed form; 19 of 20 starts are levelled ground; seed 9 sees 3 % of the pocket; storm coast is one ring; tier 4 is 2.0 to 7.9 km2; bosses 1 and 2 can be only 35 m apart in walk; straight borders.
- Waiting for the director: is this the mountain, gear for the crown, boss order (drawn: by distance), storm coast (drawn: yes). The game's land is not changed.


## 25 Dec 2026, night: LD-GIANT-3 and LD-BIOME-1 at 12 km, second version, queue empty

- The Lead said the first open mountain was too small. The crown is now drawn 1100 m, with a long wall and two wings behind the pocket. Settings as before, but startSeesM 300 (was 170).
- All 20 seeds: a start on the first land tried, pocket seen, bosses in order and on foot, no biome missing. With the new settings off, seed 1 at 8 and 12 km is the old file (ld-giant-3/starts.json).
- Sub-biomes: areas 480 m, bent borders, shares moved by the seed, 13 biomes. Bosses 3 and 4 within 3 km of the top.
- The Checker's notes on LD-SIZE-1, LD-BIOME-1 (both) and LD-GIANT-3 are worked in. The Valheim counter is tools/level/ld_gen8/valheim_count.js.
- Known faults: high ground is only 6.5 to 14.3 % of the land; wall tops look even; patches still over 600 m; six of 13 biomes are only counted, not safe by rule; rail to Valley floor steep on the worst seed.
- Waiting for the director: is this the mountain, gear for the crown. Open with the Lead: may the ground near the start differ from the 8 km land; may the mountain stay drawn by hand. The game's land is not changed.


## 25 Dec 2026, night: LD-BIOME-1 at 12 km, third version, and the before/after skylines

- The mountain is unchanged since f947e824e. Only the biomes changed, plus a picture of the first version against now (ld-giant-3/skyline_pairs.png).
- 14 biomes: tier 4 is split into High shelves (41) and Dark crown (42). Boss 4 stands in High shelves.
- Borders inside a tier: the longest straight run is 189 m on 20 seeds (12km/borders.json). Borders between tiers are not bent: up to 760 m.
- Bosses: each at least 1.5 times the walk of the one before, all on foot on 20 seeds.
- Known faults: 7 of 14 biomes are only counted, not safe by rule; seed 14 has no Dark crown patch of 28 ha; rail up to 20 % steep; high ground still 9.3 %.
- Next: the Lead's park note names LD-GIANT-4 (join the peak to the walls, break the level wall tops, high ground 15 % or more, all biomes by rule on 50 seeds, rail at most 6 %). Wait for the Lead's own message. open_draw.py is slow, about 1 minute for each land.

## 25 Dec 2026, night: LD-GIANT-4, and LD-BIOME-1 at 12 km, fourth version

- The mountain (4865b3b83, reports/level/ld-giant-4): shape OPEN=2 in make_massif.py. Ridges join the crown to the walls, two basins behind the ridge. High ground 16.0 to 21.0 % on 20 seeds. OPEN=1 still gives the LD-GIANT-3 lands byte for byte.
- Sub-biomes (reports/level/ld-biome-1/12km): ensure() in biomes12.py secures 1 km2 and one 28 ha patch for all 14. 50 of 50 seeds, plus 56 erase tests (biomes12_erase.py).
- Rail: railway() keeps 6 % on 50 seeds, with cuts and banks of 4 m at most (3.4 m on the first 20).
- Fault repaired: border_straight.py stopped a run at the first small step, so "189 m" was wrong (really 277 to 402 m). New measure checked against brute force and the Checker's numbers. The bending ran again: 189 m at most on 50 seeds.
- Known faults: gap right of the crown on seeds 1 and 5; the top lies in tier 3 on all 50 seeds; patches pass 64 ha about 36 times a seed; borders between tiers straight up to 851 m; some make an arc round home.
- Waiting for the director: is this the mountain, gear for the crown. Open with the Lead: may the tower stand in tier 3.
- One full run of 50 seeds takes about 15 minutes in 8 groups.

## 25 Dec 2026, late night: LD-GIANT-5, LD-BIOME-1 fifth version, LD-SIGHT-1

- LD-GIANT-5 (7e5cc7a9a, reports/level/ld-giant-5). Land settings: SADDLE=1 REFUSE=1 TRIES=5 on top of the LD-GIANT-4 ones; in make_massif.py formSaddle, startRefuse, saddleLower (0 = as ordered, 45 = the lower choice B).
- 50 of 50 seeds: crown tier 4 (highest 50 ha in one piece), saddle over half on both sides, start sees 15 to 36 % of the pocket floor, tier borders 390 m at most straight or evenly curved. Starts moved on seeds 5, 11, 34, 49.
- Not met: about 10 patches a seed over 64 ha, 6 of them in tier 4 (518 ha at worst). A third kind in tier 4 cures it (test on seeds 1 to 12).
- Two faults of the fourth biome version, found by the Checker, are repaired: far() starts at every point; the rail is searched with 16 directions, so a curve of 62 m fits in every corner. 6 % holds, but cuts and banks go to 12.6 m. The older "4 m" is wrong.
- LD-SIGHT-1 (reports/level/ld-sight-1): from the start he sees 6.6 % of the high ground, from the pocket mouth 5.0 %. Boss 4 is out of sight from both. Fog at 1 km leaves three sub-biomes in view.
- Open with the Lead: saddle depth A or B; third sub-biome in tier 4; rail cuts of 8 m.
- Waiting for the director: is this the mountain, gear for the crown.
- Slow tools: open_draw.py and sight1_draw.py take minutes for each view; run them alone.

## 26 Dec 2026: LD-GIANT-6, and LD-BIOME-1 sixth version (a4a77132a)

- Pages: reports/level/ld-giant-6 (summit, eight boss places, saddle A/B/C) and reports/level/ld-biome-1/12km (15 sub-biomes, rail).
- Land: saddle B, saddleLower 45, plus 5 a step until the lowest saddle is at most 49 % (only seed 13 needed 50).
- Codes in biomes12.py: 11 to 43 sub-biomes; 17/18, 27/28, 37/38, 47/48 boss places (7 = on the way out, 8 = off the path); 50 summit. Rules in eight.py, land kinds in landform.py.
- 50 of 50 seeds: 15 sub-biomes, eight places, summit. Seeds 23 and 31 need limits 15 % lower.
- Known faults: the cliff band has gaps, bare hands reach the top on every seed; the summit is nearer than place 7; 85 of 400 places show from under a quarter of the sides at 500 m; 1.7 patches a seed over 64 ha; rail over 8 m on seeds 25, 38, 46, 50.
- LANDS=<folder of pickles> only saves time. Without it the tool counts the land itself (seed 2 checked, same map).
- Do not start: regions, rare sub-biomes and long lines for tier 1. The Lead waits for the director's yes.
- Waiting for the director: what stops him at the summit; how large it is; saddle A, B or C; all eight bosses or one in each tier.


## 26 Dec 2026: LD-GIANT-6 third version (crown back, places walkable)

- Read reports/level/ld-giant-6/README.md. 44663d243 is replaced: it still had saddle B.
- The director chose the LD-GIANT-4 crown: clear peak with the dip. Do not fill the dip, do not flatten the top.
- Land: make_massif.py with OPEN=2, SADDLE off, REFUSE=1, TRIES=5. Same bytes as LD-GIANT-4 on 49 of 50 seeds (not 34).
- eight.py: WALK=.6 = the share of each place he can walk in as one piece. Two walks to the summit count for "off the path": the quickest (hands) and the one on foot.
- eight_check.py counts the finished maps with its own path search. Run it after every change of eight.py: it found three seeds the rule had missed.
- LD-FOUNDRY-1 is STOPPED by the director. foundry.py and foundry_draw.py lie uncommitted in tools/level/ld_gen8. Do not publish or continue without the Lead's word.
- Before each push, look for new CHECK.md files and the newest park lines in the memory. Messages do not always arrive.
- Waiting for the director: what stops him at the summit (a closed band would be an exception to two of his answers); how large it is; all eight bosses or one in each tier.


## 26 Dec 2026: LD-FOUNDRY-1 restarted and done as a study

- The director said "Lets put it on the map" (park add 305), so the stop above is over. Read reports/level/ld-foundry-1/README.md.
- foundry.py makes the places, foundry_draw.py draws (map, front, five). WORK=25 is the deepest cut and highest pylon used on the pictures.
- foundry.py still makes machine bases, relay posts, hot vents and a ring of pylons. Nobody has decided those. They are not on the pictures.
- The Lead accepted the crown (add 311). Next by the Lead's note: boss places hard to see from 500 m, then Long Spur.


## 26 Dec 2026: LD-REBUILD-1, the boss places built again on the Lead's picks

- Read reports/level/ld-rebuild-1/README.md. The Lead's picks (600 m, rail 25 %, cut flat step) are not the director's answers yet. They are at the top of eight.py (HOLD, SEEN500, SPUR) and RAIL=25 or 6 in foundry.py.
- eight.py bends the border before it judges a place. biomes12.py judges the finished map again and rebuilds it when a place fails ("made again").
- 9 of 400 places are hard to see (was 103); 59 sit exactly on the limit, so a small change of the land will move the count.
- The rail rule of 250 m from home is soft: seed 5 passes at 81 m.
- Straight borders over 190 m remain only round the summit, as before.
- The flat step is counted (gate50.py), not cut into the land.
- see500.py: a 45 m stack on the highest ground leaves 9 of the OLD 400 places hard to see. Not counted on the new ones.
- Waiting for the director: the three picks; all eight or one in each tier; what stops him at the summit.


## 26 Dec 2026: LD-REBUILD-2, the place keeps its ground and the daughter moves

- Read reports/level/ld-rebuild-2/README.md. The daughter's rule is `stand` and `beside` in eight.py. HOLD (600 m) is now for the daughter only.
- Great Step's edge is under 300 m from the mother's gate on 14 seeds (7 m on seed 4). If that is not wanted, the place needs its own smaller distance.
- 0 of 400 places are hard to see, 55 sit exactly on 6 of 24 sides. 6 of 24 is my own line.
- Art's daughter is 23 x 22 m, 12 m stack. My pick: level 40 m, keep 80 m free. How large a boss daughter should be is not decided.
- New tools: place_moved.py, sight_limit.py, daughter_fit.py, rail_side.py.
- The three Lead's picks (600 m, rail 25 %, cut flat step) still wait for the director.


## 26 Dec 2026: LD-REBUILD-3, 300 m for the place, and what marks a daughter

- Read reports/level/ld-rebuild-3/README.md. EDGE (300 m) is in `fit` in eight.py and covers all eight places.
- The rule makes a place worse on 14 of 50 seeds. Seed 20 needed four easing steps and has two places at 5 of 24 sides.
- A stack alone is not enough: 30 m gives 12 of 40 places seen from 12 sides, the worst place needs 229 m.
- My marker rule: 30 m stack, 30 m masts each 200 m, one mast on the highest ground he can walk to. 38 of 40 places. The mast sizes are my guesses.
- New tools: stack_height.py, stack_draw.py. Biome cache bio30 is in scratch and can be made again.
- Waiting for the director: 600 m, 300 m, rail 25 %, cut flat step, size of daughters.


## 26 Dec 2026: FOUNDRY-RULES-1, every placement rule in one table

- Read reports/level/foundry-rules-1/README.md. It replaces the three rebuild pages as the page the director answers.
- Rail was run on all 50 seeds for the first time: 144 of 400 lines need 25 %, 16 stop short on 12 seeds. The five seeds were lucky.
- Home and patrols: my pick is way C, home stays and the daughter moves. It is HOMEOUT=800 in eight.py, off by default. If yes, rebuild the 50 maps and draw the lines again.
- New tool: home_ring.py. Numbers for the other two ways are in numbers.json.
- The Checker's five notes on LD-REBUILD-3 are mended on that page.
- Waiting for the director: lines 8, 11, 15, 20 and 24 first.


## 26 Dec 2026: 900 m, daughters with only a mast line, and LD-HANDOVER-1

- Read reports/level/foundry-rules-1/README.md (the page the director answers, lines 4, 8, 11, 15, 20, 24 first) and reports/level/ld-handover-1/README.md (the build spec, paper only).
- HOMEOUT is 900 in eight.py, on. The daughter moves on 11 seeds. None is under 901 m from home. The price against 800 m is seed 12: her 80 m square climbs 24 m, not 17.7.
- foundry.py draws no short rail. 16 of 400 daughters on 12 seeds have only a mast line: tier 2: 3, tier 3: 7, tier 4: 6.
- The Checker's six notes on FOUNDRY-RULES-1 are mended.
- The placement is finished as a study. Do not rebuild until the director answers.
- Caches bio32 and fsn32 are in scratch and can be made again.
- Nothing is running. No order is open.


## 26 Dec 2026: LD-SOUND-LAND-1, the land's own faults (counts only, nothing mended)

- Read reports/level/ld-sound-land-1/README.md and section 8 of reports/level/ld-handover-1/README.md.
- Drain: 22 of 50 seeds have a dry hole at a river mouth, because the outlet cell lies on the land. 19 have a hollow by home after the levelling. Still Lake's daughter stands in a hole on seeds 3 and 7. The cut steps make none.
- A river of 25 ha or more touches 113 of 400 daughters' squares. No rule knows rivers.
- Edge: the grid cuts 2.9 to 6.6 km of coast straight on every seed. My pick is a larger grid, 1308 cells for 200 m.
- Same land: the game's code matches on .NET and Unity's Mono, mine does not. The cause is float steps without a cast, not the sine.
- New tools: drain50.py, edge50.py, two_runtimes.sh, sound_draw.py.
- Waiting for the Lead: may the outlet and home's hollows be mended, which margin, and do daughters keep off rivers.
- Nothing is running. No order is open.


## 26 Dec 2026, later: the Checker's notes on the build spec

- Mended: the mountain's axes with their signs, the 480 m, the 0.12, the 120 candidates, 20 degrees. The foundry page says its wall count is the top edge.
- Still open: whether the sleep rule, the five layers and "all eight" are decided. The Checker asked the Lead. Spec line 24 and foundry page lines 32, 65 and 154 wait for that answer.
- Nothing is running. No order is open.


## 26 Dec 2026, evening: LD-DAUGHTERS-24 and the mended land

- Decided by the director: three daughters of each of the eight types, 24 on a land. Page: reports/level/ld-daughters-24.
- Under the old rules 0 of 50 seeds hold 24, 45 of 50 hold 18. Bowls and long spurs run out first.
- My picks, reversible: 1200 m between daughters (1050, then 900), landform down to 40 % for the second and third. `AGAIN=0` in eight.py gives the old eight.
- The land is mended: outlet on the flat, hollows filled, 1308 cells. The C# change is patch/valley_mend.diff. Drain test and edge test are clean on 50 seeds.
- River rule (Lead): the levelled 40 m stay out of a river's bed. 277 of 1200 daughters move. A wider rule is line 31, a question for the director.
- FOUNDRY-RULES-1 has a list of every changed line. Its part "Why not move home" is still from the older maps, and says so.
- Not tested: the missing casts, two PCs, a built game, the mended land on Mono. Nobody has walked 24 daughters.
- Still open: whether the sleep rule and the five layers are decided. Spec line 24 and foundry page lines 32, 65 and 154 wait for that.
- Nothing is running. No order is open. The placement rests.


## 26 Dec 2026, later: LD-CROWN-1 and the answered cards

- The director answered ld-foundry-1 (yes to six) and ld-world-1 (yes to four). The pages FOUNDRY-RULES-1, LD-DAUGHTERS-24, LD-GIANT-6 and the build spec say Decided.
- Page: reports/level/ld-crown-1. Two views of the top with a closed cliff band, and dip B beside the deep dip. Tool: crown_draw.py.
- The band is in the picture only, tested on seed 1. When it goes into massif.md step 9, test bare hands on 50 seeds.
- Open: dip B (the card) or the deep dip (the director's words at 03:40). The 50 lands have the deep dip. B means a new build and a new count.
- Still open: the sleep rule and the five layers. Nothing is running. The placement rests.


## 26 Dec 2026, afternoon: LD-TIER-SPLIT-1 and the Checker's notes

- The director wants more daughters in tier 1, fewer high up. Page: reports/level/ld-tier-split-1. Tools: tier1_spots, tier_split, tier_split_all, tier_rail, tier_split_draw.
- No easing, on all 50 seeds: tier 1 holds 16, tier 2 holds 7, tiers 3 and 4 hold 2 each. All together 29. My pick is 14 / 6 / 2 / 2, new ones 2 km or more from home. It waits for the director. Nothing is on the rules page.
- The larger grid moved the land, because the coast is no longer cut straight. The river mend did not. Tool: land_change.py.
- On seed 33 the rail runs through home, 2 m. I had written 22 m.
- "Why not move home" on FOUNDRY-RULES-1 is counted again on the new land.
- Decided to be NOT decided (Lead): the sleep rule and the layers of the front. Build nothing on them.
- Still open: dip B or the deep dip. Nothing is running.


## 26 Dec 2026, 16:00: the split counted again, the rail rule, the low ledge

- The Checker was right: tier_split.py measured the spacing from the found spot. Now from the level square. No new daughter breaks it. 14/6/2/2 and 13/7/2/2 fit 50 seeds, 12/7/3/2 fits 46 (not 7, 8, 40, 49).
- foundry.py: RAILHOME=250, the rail never comes nearer to home. No daughter loses her rail. The 50 stored maps (fsn34) are from before; RAILHOME=0 lays the old way.
- Page reports/level/ld-ledge-1: a third kind of place in tier 1, no boss. 5/5/4 with 14/6/2/2, on all 50 seeds. THIRD=16 LEDGE=15 in tier_split_all.py.
- LD-CROWN-1: the cliff band does not close on the land's 9.8 m grid. It needs finer ground or cliff pieces there. Nobody has decided which.
- Open for the director: the split, and dip B or the deep dip. Nothing is running.


## 26 Dec 2026, evening: compound, rail steepness, third tier 1 landform

- LD-DAUGHTER-BIOME-1 (ld-daughter-biome-1): 24 compounds of 200 or 250 m fit on all 50 seeds with each split, 150 m does not. compound_fit.py, compound_draw.py. The director then decided 250 m, a wall round it, and a fortress for the higher daughters, so the cut steps on Lone Hill and Wind Gap in that page may be out.
- Director decided the deep dip.
- LD-LOOK-1 (ld-look-1): Rock Wall is the third tier 1 landform I propose. 45 of 50 seeds. Not counted together with 250 m compounds at The Cut and Still Lake.
- Trap: in the split files a pick is (code, level square z x, found spot z x). Test the level square, not the spot.
- Rail with 14/6/2/2 and the 250 m rule: worst grade stays 25 %.
- Open for the director: the split. Next: LD-FORTRESS-1, if the Lead's order stands. Nothing is running.

## 26 Dec 2026, night: LD-FORTRESS-1 and the mended daughter page

- One page: reports/level/ld-daughter-biome-1. A place counts only when a whole drawing of Art's stands on it, wall and rail yard included. daughter_place.py counts, the other daughter_*.py read its folder.
- 24 fit on all 50 seeds at 40 and 45 degrees with each split; at 35 on 38 / 41 / 49; level only on none. About 4 fortresses of 24, none in tier 4.
- My old "24 fit" was wrong. It counted plots in a circle.
- Everything stands on posts, nothing is dug. A fortress floor is one whole terrace, as in Art's fortress_v02.
- Trap: daughter_fit.py is an OLDER tool (LD-REBUILD-2). The new one is daughter_place.py.
- Deep dip and fortress are written on ld-crown-1, ld-crown-2 and foundry-rules-1. The tables of foundry-rules-1 are still the old count.
- Open for the director: the slope limit and the split. Nothing is running.
- LD-LOOK-1 mended: with Art's real compound Rock Wall gets its fair share on 39 of 50 seeds, not 45 (tier1_look_art.py).
- LD-FORTRESS-1 mended after the Checker: a terrace floor lies at the highest ground under the whole terrace. 24 still fit on all 50 seeds at 40 degrees. Counts, check, rail and pictures are now all for 40 degrees.

## 26 Dec, LD-DENSITY-1
- Page: reports/level/ld-density-1. Counted at 35 degrees and 14/6/2/2, both decided by the director. Seed 1 is out: it holds only 23.
- 24 daughters: 4.7 km2 each, 13 min walk to the next, 28 % of a walk inside a patrol circle. 32 fit on only 23 of 49 seeds.
- Layers: 12 running, 6 crippled, 6 dead, 10 natural, 8 nests, 6 rebel bases. All counts are stand-ins.
- Pick: keep 24. Send half of the nests and rebel bases to the empty parts. That half is not counted yet.
- Still old: the tables and maps of foundry-rules-1. They wait for the Lead's order.
- foundry-rules-1 is recounted at 35 degrees (rules_sum.py). FOUND: daughter_place.py ignores the old rule that The Cut lies 800 to 1400 m on foot from home (broken on 34 of 49 seeds) and the 1.5 times steps on the way out (42 seeds). Not mended: the placement rests until the Lead orders it.
- Seed 1 at 35 degrees would hold 24 as 15/5/2/2.

## 27 Dec, LD-DENSITY-1 round two and the FOUNDRY-RULES-1 maps
- FAULT, mended: density_count.routes() gave cells that need the hands the time 0, so walks jumped by up to 2.4 km (195 of 294). Every "on a walk" number of the first page (92106eb5e) was wrong. The tool now stops on a jump.
- density_place.py places by Art's drawings AND keeps lines 5 and 6 of the rules (The Cut 800 to 1400 m on foot, each step 1.5 times the last). 24 fit on all 49 seeds. 32 fit on 24.
- States follow the Lead's three rulings, the same steps as SYS-LANDMARKS-1 (states() in density_layers.py). The director has not seen the rulings.
- density_spread.py sends half of the nests and rebel bases and 7 of 10 natural landmarks to empty ground, and adds 12 old wrecks. Middle walk: longest stretch with nothing 24 -> 16 min. With 36 wrecks 11 min.
- Rules maps: places_map.png and rail_map.png (rules_draw.py). 39 daughters on 25 seeds have no rail.
- Order of the sums: density_sum.py writes numbers.json new, spread_sum.py adds to it.
- Still old counts on the rules page: masts, the mother's wall, the front, the 500 m view.

## 27 Dec, the Lead's four points after round two
- Line 5 holds whole now: density_place.py keeps 1 km between the way out and the four other types (beside(), offway()). Fifth argument = older folder, so only broken lands are placed again. Seeds 15, 30, 32, 40, 44 changed. 24 fit on all 49.
- No type loses its one running daughter. 13 types on 12 seeds, all tiers 3 and 4, run only by the mast exception.
- 27 walks got worse, 14 of them climbs: little room there and the spread rule follows trips. Nothing added. walk_why.py counts it.
- Fog row: within 135 m. 54 % of walks pass nothing in the first 15 minutes in fog (clear day 3 %).
- Spots folder with the .pkl files is sp24b in the scratchpad, not the foundry folder.

## 27 Dec, the tier order
- Rule (TIERS, ALL8, broken() in density_place.py): the nearest of both types of a tier is a shorter walk from home than the nearest of either type of the next. 4 -> 49 of 49 lands, also on running daughters only. 24 fit everywhere, nothing eased. Weaker ground 123 -> 147, no rail 39 -> 35.
- Weak: on 12 lands two tiers are less than 100 m apart on foot. The rule orders the first of each type only.
- density_place.py takes a sixth argument, the splits to place. 16 and 32 were NOT placed again with the order.
- New: order_sum.py (numbers.json, tier_order) and order_draw.py. density_spread.py now measures 'he passes a daughter' from her wall, so 'before' is 21 min, not 24.
- The climb gained nothing from the new spread (18 -> 18 min). Outward 21 -> 13.
- SYS-LANDMARKS-1 still stands on the older places.

## 30 Dec, BIOME-GEO-1
- Page: reports/level/biome-geo-1. Rule in geo.py, maps and counts in geo_draw.py. The kept version ld-biome-1 is untouched. Pictures are NOT in git, by order.
- Seed 1 cannot hold 14/6/2/2 at 35 degrees. Map D uses 15/5/2/2 (daughters_seed1.json, made by density_place.py with that split).
- Wind from the top left is my pick. The daughters and tiers still count from today's start.
- Only seeds 1, 2, 4, 19. No full count.

## 31 Dec, BIOME-LAYERS-1
- Page: reports/level/biome-layers-1. Rule in phenom.py, maps and counts in phenom_draw.py. Pictures are NOT in git.
- Rings count height: 100 m up = 1 km farther (my guess). Machines and tiers still count from today's start.
- Open: the first special place on seed 1 lies 280 m from the mother's gate, and a nest stands 320 m from the new start.

## 31 Dec, BIOME-LAYERS-2
- Page: reports/level/biome-layers-2. Map G is NOT in git. Kinds in machines.py, map and counts in machines_draw.py, start moved by new_start.py.
- Tiers, walks and daughters now count from the forest start (743, 575). Seed 1 holds 15/5/2/2 with all rules kept.
- Order to rebuild: new_start, biomes12, spots24, tier1_spots, density_place with 15 5 2 2, daughter_rail, machines_draw.
- Map B still needs the old land folder (heights from today's start). Do not run geo.py on the new-start land.
- No front line, no dead towns. War dead lie before every daughter's gate. Weak: rebels 3.7 km out, ritual places mostly high.

## 31 Dec, FOREST-RULE-1
- Pages: reports/level/forest-rule-1 (README = the forest rule for Coder 4, page2 = what stands in it). Map only on the home PC: reports/lead/forest-rule-1.
- Tools: forest_rule.py, forest_check.py, forest_marks.py, forest_draw.py. Nets come from forest_net.sh.
- Start is now cell (687, 586), 549 m from BIOME-LAYERS-2's. Wind 315 needs one setting in the game.
- Key items ease their limits until they fit; without that 8 of 50 seeds had no dead machine.
- Open: lanes of broken trees (my idea), first box always holds the lens, real walking speed in snow.

## 1 Jan 2027, OUTCROPS-1 and NEW-START-1
- Pages: reports/level/outcrops-1, reports/level/new-start-1. Pictures only on the home PC: reports/lead/outcrops-1, reports/lead/new-start-1.
- Tools: outcrops.py, outcrops_draw.py, outcrops_fog.py, low_start.py (new_start.py is the older BIOME-LAYERS-2 tool, keep it). All read the nets from forest_net.sh.
- An outcrop = joined ground of 42 degrees or more, 30 to 150 m long, 8 m high, in dead forest. The land has no rock under about 20 m; smaller ones are Art's cover rock models.
- Verdict: seed 2 stays. Seed 4 has the massif hidden by a near rise; on 50 seeds the top is hidden on 4, 5, 37 and 41.
- Open: which rocks the director meant; share of outcrops with a find (two in three is a stand-in); a sign at crate and soldier; lanes of broken trees (my idea).
- Fallen away: first crate always holds the lens. Speed in snow: half loss for snow and uphill, set 31 Dec.
