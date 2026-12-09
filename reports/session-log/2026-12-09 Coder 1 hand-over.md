# Coder 1 hand-over — Wed 9 Dec 12:00

1. Worktree D:/Game Dev/GE-c5, Unity project GrandEngine, scene Assets/_Game/Graybox.unity. Always `export UNITY_PROJECT_PATH=...` and check isPlaying before recompile/tests/branch switch.
2. TUR-1 is PARKED (Lead may give it to another seat). Full plan: reports/session-log/2026-12-10 TUR-1 plan.md on branch coder1/tur-0 (tip b3478b3e). Nothing built.
3. Current job (12:00): PLAY-2 on branch coder1/play-2 from 2d6c3a57. Hand in what is done by 17:00; director plays again ~19:00.
4. PLAY-2 items, in order, each behind its own knob: (1) sleep bug at bunk, 30 min cap, report before fixing if a design gap; (2) field burner + mast placed through the Builder like buildings, knob ring1_place_as_building 1; (3) factory machines home-only, field circle = drill/belt/burner/mast only, text "Home only: carry it back", knob ring1_field_build_only 1; (4) pace: walk 60%, Shift run = today, stamina 100/-12 run/+8 after 1.5 s, half regen in cold, locked till 25, thin bar when not full, raider approach x0.75, knob ring1_pace_v2 1; (5) faint warm ring at each heat source edge, knob ring1_warm_ring 1.
5. NOT in PLAY-2: sack limits, crafting bench, pick-ups/trees, hunger.
6. Hand-in: suite green with count, knobs CR/dupe checks (see below), how-to-play lines per item, stills of 2, 4 (stamina bar), 5; frank about what wasn't play-checked; trip time to the field with the slower walk.
7. Checks before push: `cut -d, -f1 GrandEngine/Assets/_Game/Resources/Data/knobs.csv | sort | uniq -d` empty; `git cat-file blob HEAD:GrandEngine/Assets/_Game/Resources/Data/knobs.csv | tr -cd '\r' | wc -c` = 0.
8. knobs.csv is CRLF in the working copy, 0 CR in the blob; edit it with a Python bytes replace, then reimport (AssetDatabase.Refresh + ImportAsset ForceUpdate).
9. Edit .cs files keeping line ends (scratchpad kedit.py or the Edit tool); never sed -i on .cs.
10. After any Knobs.Set in Play, run GrandEngine.Knobs.Reload() before handing the editor back.
11. Stills scripts (Fun1eShot Clear/Pose) leave raider views inactive; restart Play before spawning. Fun1Shot.Run leaves timeScale 0.
12. Never commit ProjectSettings/TimeManager.asset; delete LocalLow/DefaultCompany/Grand Engine (graybox)/ring1_save.json after play tests.
13. Suite baseline on 2d6c3a57: 415 passed, 0 failed, 1 skipped.
14. Damage chain: Raider.Hit -> Sides.Hit -> Ring1Enemy.TakeHit (aggro only when by.Mobile). Coder 2 owns WEAK-1 in that path.
15. Replies to the Lead (local_02a763ff-...) start with my context %; commits end with Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>.

## 13:30 update (Coder 1, after PLAY-2, the play checks and GATHER-1)
- Trunk explore/frontier-ring1: 2ea7e485 = PLAY-2 + my compile fix; a6895a7f = INV-1 on top (tonight's tip, suite 483/0/1); f14c935f = ART-IN-1 on top.
- GATHER-1 pushed: branch coder1/gather-1, 88d084f3 (from a6895a7f). Suite on it 491/0/1 (8 new GatherTests). Knobs ship 0: ring1_gather_on, ring1_campfire_on.
  New files Ring1Gather.cs (scatter, Gather/Eat commands, GatherView + ration icon), Campfire.cs (Stove subclass + view).
  Touched: Stove.cs (FuelItem/Burns/BurnSOf/FuelRate/StaysOut virtuals; wood in coal stoves at ring1_wood_fuel_k 0.4), Ring1Hold (relight with wood),
  Engineer (gSpot/eat hold-E block after sleep), Cmd.cs (CmdKind Gather, Eat appended), Ring1Save (campfire + gatherN/gatherItems/ration), Ring1SetDown
  (campfire = pocket building), WarmthMeter (x Gather.DrainK), Ring1.cs (Gather.Reset after the home heat point), GameState (Wood, Ration, Campfire after Bench),
  Coder 4 files, one line each: Inv1.cs (bench + pick wood only when gather is on; campfire pick-up), HudWindows.cs (campfire make tile).
  Ring1SleepFade: Coder 3's two items (full black first, then fade out; wake-reason line).
- Not done in GATHER-1: no bot/telemetry pass of the scatter in a long run; a crate whose things do not fit keeps the rest (no drop);
  WeatherSleep's night coal sum counts wood stoves at coal time (small error); the snag/crate/chunk are grey boxes, no art.
- Open (Lead, later): the night jump before the fade (now fixed on gather-1: black first); EngineCore.R (static, 15) stays 23 after Play -> reset it in FreshStatics
  next time tests are touched; colour flash parked: the build ghost's three materials (Builder okMat/badMat/coldMat) are exactly red/green/teal.
- Blizzard at 30 m: home invisible and lethal (Lead -> Coder 3). Waking at the very start of dawn = dark for ~40 s (Lead -> Coder 3).
- Gotchas: `unity recompile` after a git ff does not import new files -> AssetDatabase.Refresh(ForceSynchronousImport) first; if it says
  "No Pipeline instance", wait for `unity status --until-ready` and run it again. Knobs.Set before Play is wiped at Play start: set dev knobs in the
  knobs.csv working copy (Python bytes edit + ImportAsset), then `git checkout` it. Never edit a .cs right before or during Play.
