# Office answer to home briefs 10 and 11 (Office Lead, 2026-12-04)

All office work is stopped until home confirms each department is on track.

## A and C fixes (commits)
- Systems: A1 d304938d, A2 4bdf6122, A3 e130b53b, A4 5eaa0a36, A5 66424ac4 (office/systems)
- GM: A2 d7f92234 (Deadblock arc amendment); C11 b9ff266c (truth check v02 vs v03b), last commit 6259cb63 (office/gm)
- Art 3D: C9 4ad50207 (Smelter out, eye-height views of all 10 M1 grey boxes, World rules check lines); C12 Hoist + Gantry parked, no hours (office/art)
- UI: C10 not done. The UI session is stopped; its state file still says 11 kinds. It will be fixed when UI restarts.

## B proposals
- B6 and B8: Systems ba7ac348, 'explore/Systems - World rules fixes B and D v01.md'. B7: GM d7fe0122, 'GM - Rebuild camera co-op v01.md'. Home decided all three (mail 235650).
- D: travel line per ring, in Systems ba7ac348 (10 m/s tractor proposed); trains-60% flagged for phase 3.

## Brief 10: each department's understanding check
- Systems: 868bd80f, 'explore/Systems - World-scale rules check v01.md' §1
- GM: eb3e4279, 'explore/GM - World-scale rules check v01.md' §1
- Sound: 0d7ad6de, 'reports/Sound - World-scale rules check.md'
- Art 3D: f73838c0 (office/art)
- Art 2D: wt-art 'reports/art/Art 2D - brief 10 world-scale check.md' (uncommitted). Understands rules 1, 2, 7, 10, 4 and 6. Fix: every sheet gets an eye-height row (1.7 m, 4 m back) before iso; VFX tagged 'view-only, skip when far'. Question for home: should the Deadblock nest and outpost art be a reusable landmark kit?
- UI: no session ran brief 10.

## Detail notes
## Coder (message, 12-04)
- Understands all 10 rules and the order.
- Breaks today (fine for M1 on 240 m; flagged for the big world):
  - rule 6, single player: `Engineer.I` read in 26 files (Gleaner.Target, Nest.cs:81/144/245); `Fight` statics and `IsoCamera.Mode` are global.
  - rule 6, global pause: `Time.timeScale` 0 in Shift.cs:100, MarkUp, the Fight stop and the BotPlayer speed-up.
  - rule 2, borderline: Rigidbody debris in Ruin.cs:46, Surges.cs:226 and EngineView.cs:197/212. It's view-only VFX, so it's fine if it stays near a player.
  - rule 1, per frame: Fronts, Surges, Nest, Gleaner, Grid and EngineCore still run `Update()`; Fronts and nests need a far rule.
  - OK: belts and items are already plain data; BarDrop is view-only counts.
## Sound: office/sound 0d7ad6de, reports/Sound - World-scale rules check.md. 7 designs bend rules 1/3/4/6, all with fixes: per-player mix (fight duck, wind dip, warning side, down fade), shift cues only for the player at the lever, ranges clamped to the active zone, a far raid gives a HUD report cue (PROPOSED). Nothing needs the director.
## GM brief 10: office/gm eb3e4279, explore/GM - World-scale rules check v01.md. 13 rows. Needs the director: (1) Deadblock nest/expedition becomes a zone record; (5) rebuild cinematic per player, only the local raid timer held; (10) trains at tier 5+ are too late for 3 km, so early travel or close outposts. The rest are GM-ok fixes. For M1: rows 4, 5 and 7. Brief 11 items (A2, B7, C11) pending.
## Systems brief 10: office/systems 868bd80f, explore/Systems - World-scale rules check v01.md. 9 items. Needs the director (not M1): far raids (none / dice roll / full); co-op Strain (per player / shared); tier 4 outpost answer; early travel (tractor or hand rail by ~side 2, or first outposts within 500 m). Brief 11 A1-A5/B/D pending.
## GM brief 11: A2 d7f92234 (Deadblock = sim token on a zone route; far = impostor; the meeting-3 seize is a sim roll when nobody's home). B7 d7fe0122 'GM - Rebuild camera co-op v01.md', NEEDS THE DIRECTOR (camera only for the player who fired; others Hold V to watch; only the engine zone's raid clock holds). C11 b9ff266c truth check v02 vs v03b: T2 fixed, T3 ok; open for home/LD: T1 (v05 changes in grey box v08?), T4 (tray version in v08?), T5 (towers ship in M1: ch3 to update), T8 (stairs ch3 ±7.5/±2.75 vs v08 ±8.5/±3.18); T9 FCamCut top ~36 m (sent to Systems).
## Systems brief 11: A1 d304938d (no player within 150 m: raid = sim roll + report), A2 4bdf6122 (Deadblock token, 1 zone / 40 s, impostor), A3 e130b53b (freeze = engine zone 150 m only), A4 5eaa0a36 (every player down), A5 66424ac4 (Spill piles as counts). B6/B8/D + 5-line check: ba7ac348 'explore/Systems - World rules fixes B and D v01.md' (tractor 10 m/s proposed, before the side 2 expedition; trains-60% flagged for phase 3). State c5ba355f.
## Systems T9: 3c30409b. No M1, raid, tutorial or fight numbers change. Only the iso build view's hidden ground behind the engine grows from ~31 to ~44 m. The FCamCut top (~36 m) is a Coder setting.

World rules check: this is a report and touches no rule (n/a).
