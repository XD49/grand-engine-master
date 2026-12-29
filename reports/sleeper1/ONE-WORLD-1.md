# ONE-WORLD-1, step a: the build the combined world is merged onto

Branch `survival/sleeper-1`. Coder 3. 2026-12-25. Seed 1. Gate results are at the end.
Nothing here is merged from another coder yet. The HUD merge (UI-BUILD-1) is the next step, by the Lead's word.

## Weak points first

1. **Debug text is NOT hidden by this push.** Item 1 of the job is not done here. Coder 6's HUD branch already has the one switch (`OldHud.Tests`, key F12, off at the start) on the same lines the Lead granted me. The Lead ruled: one switch, Coder 6's. So I took my own switch out again. `Core/ViewOptions.cs`, `Loop/GunPlay/LoopGun.cs`, `WatchBeam/WatchBeamRig.cs`, `WatchGaze/GazeRig.cs`, `CrashWatch/CrashWatchPanel.cs` are untouched by this push. Until the HUD merge the rifle line, the GAZE line and the Watcher button still show.
2. **The restart key does not restart the sleeper world.** Measured in cw31: `OneRig.StartOver` (what Alt+R calls) lays no new start in this world. It only sets the clock back: 13:40 became 08:57. He does not move. So a director who presses it gets a morning and nothing else, and my noon start is not applied again. I changed nothing: the call is in `One/OneRig.cs`, not mine. The Lead must say what a restart should be here.
3. **"A new start gives the same world" passes only with two FORCED steps.** The gate's new start is the gate's own `Relay`, not a key. And the gate sets him on his start place first. Reason: the night scene takes the new start place from where he stands (`FireScene/Night/NightScene.cs` line 91). 1.33 m off his place gave a start fire 1.33 m off. I did not touch that file. No path in real play calls it today (see point 2), so it costs nothing now. It will, the day a real restart exists.
4. **CORRECTED 12-25 (the Checker's find): my "fire alone" night was not a test of a fire, and what I wrote here from it was wrong.** I wrote that hull alone and fire alone die within a minute of each other. The fire-alone run was void: the crash's own rule that holds the hull fire's wood where it lies (CW-19, in after 22 Dec) pulled the probe's wood back into the hull every step, 58 m from him. Fire heat read +0.0 all night; he sat beside nothing. The same fault is in `night/night_bank_off_open.txt` and `night/night_nobank_open.txt`; both are void. The game is not at fault; the probe was. Fixed: the probe switches that rule off for this run (FORCED, written in the facts) and every warmth line now says how far the nearest counted fire is. The valid run, `night/night_nobank_open_FIXED_with_trace.txt`: fire heat +31 to +32 in the calm evening, +17 to +22 in the blizzard from midnight; warmth 0 first at 01:15; **dead at 02:02** (22 Dec: 02:14). 4 laths fed, 0 exceptions. So the three nights are: hull alone dead 22:06; fire alone dead 02:02; hull + fed fire alive, lowest warmth 85. What still stands: the hull alone gives almost nothing on a calm evening (dead 22:06 at -11 to -17 C, wind 0.5 m/s). The hull + fire night and the hull-alone night never moved that wood and are not touched by this fault.
5. **The first hull + fire night was a weak pass, and it is on this page on purpose.** Warmth at 0 for 27 game minutes, lowest health 33, the bot stuck 27 times and was put home twice. The cause was the bot. The clean run is below. The first run's own file was overwritten by the second; its numbers stand here and in my message to the Lead.
6. **The NaN guard in ColdBody is a guard, not a cure.** (My local commit title says "cure". It is wrong.) If a bad number came every frame, his cold would stand still: he would neither cool nor warm. One red log line would say so every 5 s. The real cure is the SnowRig fix below. The guard stays as the second line, as the Lead ordered.
7. **The cover rocks look again 2, 6 and 15 s after the lay.** A group on whose spot something of the world now stands is taken away. On seed 1 that is one group of 3 rocks that lay on a dead tree. So seed 1 now has 70 cover rocks, not 73. A thing that comes later than 15 s is not seen. Bodies and things with a rigid body are not counted, so he or a machine cannot delete a rock group by standing there. **Added 12-25 (the Checker's notes 3 and 4):** the gate cw28 passed on 73 rocks, not 70: it runs the old night start, where no dead tree comes to that spot, so the late look takes nothing away there. In the sleeper start (the world the director plays, and cw31) the dead tree comes and the group goes at the first look, 2 s after the lay: 70 rocks. cw28 has not been run in the sleeper start. Whether he can see the group vanish: I do not know yet; the log did not say how far the group stood from him. The log line now says it; the number comes with the next cw31 run. If it is in sight, 2 s after the start is still inside the first moments of the picture.
8. **Plain Play starting the sleeper world is compiled, not tried in a windowed editor by hand.**
9. **Not done from the Checker's notes on SLEEPER-FIX-1:** the frame time for reading rocks onto the swarm's map (note 5); a real-key walk that uses the ammo box and a still of the box clear of the ice (note 7). Still owed.
10. **Alt test keys ask no switch** (the Checker's list: `OneRig.cs` 170-190, `TerrainOne.cs` 202-212, `LoopGun.cs` 415-416, `ColdBody.cs` 100). Not my files. A gap for the HUD merge.

## What was found

### The NaN's source (the black screen of the first play)

- File: `Snow/SnowRig.cs`, `Rays()`, lines 343 and 349. Both took `Mathf.Sqrt(1f - hit / f.rayReach)`.
- The physics can give a hit on a mesh wall a hair PAST the 24 m reach. Then the number under the root is negative and the root is NaN. Max, Clamp01, the wind, the chill and the felt number all pass it on. The warmth kept it for good.
- Probe cw32, seed 1 (`reports/sleeper1/nan/facts32nan_seed1.txt`):
  - one ray at one hull wall from a ray's length away: 20606 of 88733 hits lie past the reach; each gives NaN.
  - the game's own shelter rule at those places: NaN 363 of 400.
  - plain places he can walk (every 0.25 m within 30 m of the wake spot, 12 winds each): NaN 6 of 696972.
- So it is rare, one frame long, and needs a hull wall just 24 m upwind. That fits his log.
- The cure (Lead grant, two lines): `Mathf.Sqrt(Mathf.Max(0f, …))` on both. No number changes: a hit at the very end of the reach shelters 0.
- Test `Snow/Tests/RayReachEdgeTests.cs`: 7200 asks at a leaning, scaled mesh wall; 838 hits past the reach (the farthest 0.147 mm); NaN 0. GREEN on the new rule, RED with NaN on the old rule. Both results: `reports/sleeper1/nan/`.
- cw31 check 3 now forces NaN through the cold rule itself for 3 frames (FORCED) and reads the guard's own count.

### The hull night without the camp's rock bank (seed 1)

| night | result | lowest warmth | lowest health | file |
|---|---|---|---|---|
| hull + fed fire, first run (bot stuck) | alive, WEAK | 0 for 27 min (from 03:34) | 33 | overwritten; numbers here |
| hull + fed fire, clean run | alive at 07:12 | 85 (at 04:08) | 100 | `night/night_nobank_worked.txt` |
| hull alone, no fire | DEAD 22:06 | 0 at 21:22 | - | `night/night_nobank_alone.txt` |
| fire alone, open ground (valid run, 12-25; the hold rule FORCED off) | DEAD 02:02 | 0 at 01:15 | 3 | `night/night_nobank_open_FIXED_with_trace.txt` |
| ~~fire alone, open ground~~ VOID (no fire beside him, weak point 4) | ~~DEAD 22:05~~ | - | - | `night/night_nobank_open.txt`, void |

- Clean run: 5 trips of 9 to 10 s (11 to 12 game minutes), stuck 0 times, helped 0 times. The worst trip cost 15 warmth at -29.4 felt in the blizzard. 5 of 5 laths on the fire and caught. 3 of 8 left at morning. Never shivering.
- The bank held nothing up: it stood 40 m from the hull spot. His shelter in the hull is 0.89 without it.
- No balance number changed. 0 exceptions and 0 NaN lines in every night.
- Before any of these, with the way search still broken (no way found at all), the very first hull + fire night ended DEAD at 05:25: `night/night_bank_off_worked.txt` (and `night_bank_off_open.txt`, fire alone: VOID, the same fault as weak point 4). So three hull + fire runs in all: dead (bot found no way), weak (bot stuck on the way home), clean.
- The valid fire-alone run was made with a trace version of the probe: its lines carry a longer bracket (the wood's own felt heat, the groups, the pieces' places) than the pushed probe prints. The pushed probe prints only "the nearest fire the game counts is N m from him".
- The office gate fixes ran on seed 1 only here. The office runs cw24, cw25 and cw28 on eb6c80a9f for seeds 1, 2, 3, 7 and 13 (the Office Lead's word, 12-25); not run by me.
- The bank-kept nights were not run. With the bank 40 m off there is nothing to compare.

### Why the bot stuck (the Checker asked for this by itself)

- Probe cw33, `reports/world/crash-watcher/facts33way_seed1.txt`, stills `way_seed1_*.png`.
- The straight line from his hull place to the pile (5.9 m) goes through `HULL_Nose_Rack`, `HULL_Nose_BulkR` and the hull wall `HULL_Nose`.
- My way search (`CrashWatchRig.WayOnFoot`) took the solid snow banks (`COL_BERM_*`, solid since the art fix) for walls, and stood him on the bare ground under them. It found no way and the bot walked the straight line into the wall.
- With the hull cells' own standing rule (a bank is ground, the steel floor is floor) a way exists: 11.7 m.
- Second fault: on the way home the bot started from the nearest point of the way out. That point could lie behind the hull wall. Now it plans the way home from where it took the lath.
- All of this is the bot and the probe. Nothing in the game moved him or the pile.
- New live switch `CrashWatchRig.HullSpotMustBeWalked` (ON): his hull place is only taken where a standing body can walk to it from the way out. On seed 1 it picks the same place as before.

### A new start that was not the same world (69 rocks for 73, sleepers 1.2 m off)

Two causes, both shown by cw31 check 7:
1. The night scene takes the start place from where he stands. The crash world hung on that place. Now the crash world keeps the first start place of its seed (`CrashWatchRig.LayStart`): the wake spot and the sleepers moved 0.00 m.
2. The first lay put its rocks down before the dead trees stood; a new start saw a tree and refused one group. Now the first lay looks again (weak point 7): 70 for 70.

## Every file this push changes outside my folders

| file | lines | what |
|---|---|---|
| `FireScene/ColdBody.cs` | 96, 121 | `NanSeen`; a rate that is not a number is not taken (Lead grant) |
| `Snow/SnowRig.cs` | 343, 349 | `Mathf.Max(0f, …)` under the two roots (Lead grant) |
| `Snow/Tests/RayReachEdgeTests.cs` | new | the test the Lead ordered |

Granted and NOT used (withdrawn by the Lead): `Core/ViewOptions.cs`, `Loop/GunPlay/LoopGun.cs`, `WatchBeam/WatchBeamRig.cs`.

In my folders: `CrashWatch/CrashWatchRig.cs` (NanGuard without reflection, the standing rule, WayOnFoot, the hull place must be walked, the pinned start place, a probe switch to keep the bank), `CrashWatch/CrashWatchRocks.cs` (the late look), `CrashWatch/CrashWatchPatrol.cs` (the ammo box's teal stand-in light, where the box is made; not OnGUI), `CrashWatch/Editor/CwPlainPlay.cs` (new), `CrashWatch/Editor/CwProbe*.cs` (cw31 check 3 and 7, cw32, cw33, the night bot's way).

## For the other coders

- **Plain Play starts the sleeper world** from `CrashWatch/Editor/CwPlainPlay.cs`. Menu tick: **GE / Plain Play starts the sleeper world**. Untick it to get the scene's own start back. It does nothing in batch mode or with `-executeMethod`, so gates are not touched.
- **The test-panels key is F12** and it is Coder 6's switch (`OldHud.Tests`), after the HUD merge. Not F8: F8 is the fog step in `Terrain/TerrainOne.cs`.
- **The ammo box at a sleeper** has a low teal light, the same stand-in as other finds. No new art.

## Gates on seed 1

Run on the working tree of this commit, 12-25, one Unity at a time. Full output: `reports/sleeper1/gates_one_world_1a.txt`.

| gate | result | note |
|---|---|---|
| cw31 (SLEEPER-FIX-1, now 7 checks) | PASS | check 7 new; check 3 rewritten; 0 exceptions. `reports/world/crash-watcher/facts31fix1_seed1.txt` |
| cw22 | PASS | |
| cw24 | PASS | |
| cw25, cw26 (siege field) | PASS, PASS | |
| cw28 | PASS | |
| cw29 | PASS | |
| cw32 (the NaN's source) | source SHOWN | run BEFORE the fix, on purpose, with the bank kept (FORCED) |
| cw33 (his way to the pile) | measured | |
| EditMode, all | 595 pass, 1 FAIL, 9 skipped of 605 | the fail is `ForestStandTests.CostOfABurningStand` |
| SleeperWorldGate | RED, 1 check | the rifle 18 deg off the view walking and aiming (limit 12). Known; with Coder 5 through the Lead |
| walk gate cw30, 1 run | RED: DEAD | the machines tore him down while he carried wood to the sleeper's fire; and "F takes a piece of the felled tree" failed. Noted, not tuned, as the Lead ruled |

Three reds, said plainly:
- **The burning-stand cost test is still red when run alone: 0.206 ms against the limit 0.200** (0.212 in the full run). The Lead asked me to run it once alone to see if it was the load. I ran it alone from my side, but 7 other Unity processes of other sessions were open on this PC, so I cannot say it was the load and I cannot say it was not. I did not touch the forest code. `reports/sleeper1/editmode_burning_stand_alone.xml`.
- **The rifle line** is not from this push; it was red on 70c76666c.
- **The walk gate** died to the patrol as before. This run also failed "F takes a piece of the felled tree"; I have not looked at why.

Not run for this push: the bank-kept nights; any seed but 1; a windowed hand try of plain Play; a director-build still.
The "exceptions" counts 4 and 12 in the two windowed runs are the editor's own UI render lines (`UIElements.UIR`), not game code.

## Step 1: the HUD is merged (12-25, after eb6c80a9f)

Two merges of Coder 6's `survival/hud-sleeper-1`: 3d7343f1c, then fad7346c7 (the Alt test keys behind F12; Alt+R, Alt+F5, Alt+F9 stay live). No conflict in either. On the Lead's word. The Checker had passed UI-BUILD-1 merged; **the Checker had not read fad7346c7 when I merged it.**

Weak points first:
- **The walk gate still ends DEAD**, this time on the run home with the core (the machines tore him down). 0 checks failed, stuck 0, 583 m walked. "F takes a piece of the felled tree" passed in this run; in the run before the merge it failed. The office traced that failure to the bot's aim (the crosshair meets the long trunk 2.6 m off); one case is untested (F on the top log when the wanted log lies under it). Not settled.
- **The burning-stand cost test is red again: 0.230 ms against 0.200**, in the full EditMode run with other Unity processes open. Still not run on a quiet machine.
- **SleeperWorldGate is red on the one known rifle line** (18 deg, limit 12). Coder 5's.
- cw28 still runs the old night start (73 rocks). Not run in the sleeper start.
- Not run on the merge: the three hull nights, cw32, cw33, any seed but 1. Not tried by hand: F12, plain Play.
- The "exceptions" counts in the three windowed runs (4, 16, 8) are the editor's own UI render lines (`UIElements.UIR`), as before.

| gate, seed 1, on the merged world | result |
|---|---|
| cw31 (7 checks) | PASS |
| cw22 | PASS |
| cw24 | PASS |
| cw25, cw26 | PASS, PASS |
| cw28 | PASS (73 rocks, old night start) |
| cw29 | PASS |
| EditMode, all | 595 pass, 1 FAIL (burning-stand cost 0.230 ms), 9 skipped of 605 |
| SleeperWorldGate | RED, the rifle line only |
| walk gate cw30, 1 run (the clock FORCED from 20:00 to 12:00 by the gate) | DEAD on the run home with the core; 0 checks failed |
| HudGate.Sleeper | PASSED |

Full output: `reports/sleeper1/gates_hud_merge.txt`, `reports/sleeper1/editmode_hud_merge.xml`.

The rock group that goes 2 s after the start (the Checker's note 4): it stood **410 m from the wake spot** (cw31 log). The fog and the distance hide it; I did not take a still to prove that.

Repairs after the Checker's read of 4488e786a (12-25):
- **The fire's words came in with the HUD merge and were ON** (`FireLastSettings.on = true`), while FIRE-STATUS-1 is still sent back by the Checker. I did not say so above. Lead ruling 12-25: off in the director's play, behind F12, until FIRE-STATUS-1 passes. Done in the next push: one line, `FireScene/WoodFireLast.cs` 159 (not my file; on the Lead's word). The setting itself is untouched.
- The 410 m line and every "Exception" line of the windowed runs are now in a pushed file: `reports/sleeper1/gates_clothes_merge_log_lines.txt` (from the clothes-merge runs; the same lines).
- The Checker has since read fad7346c7: pass.

## Step 2: CLOTHES-CRAFT-1 is merged (12-25)

Coder 4's `coder4/clothes-craft-1` at 3b6b05bcb, on the Lead's word after the Checker's pass. No conflict. The price (coat + 3 cloth) is as built. One line of mine on top, as Coder 4 asked: `CrashWatch/ClothesTeach.cs` OnGUI draws only behind F12.

Weak points first:
- **The walk gate is red again in the old place**: DEAD while carrying wood to the sleeper's fire, and check 5 failed ("he carries it 38 m to the sleeper's fire ... it lies 33.0 m from the fire spot": he died with the tree 33 m short). In the run on the HUD merge the same gate got through that part and died later. One run each time; I cannot say the clothes merge changed anything. The clock is FORCED from 20:00 to 12:00 by the gate.
- **With the fire's words behind F12, `Loop/Editor/FireStatusGate.cs` will read no words** unless it switches the test text on. Not my file; not run; told to the Lead.
- Burning-stand cost red in the full EditMode run, machine not quiet. Rifle line red as known.
- After the fire-words line only HudGate.Sleeper was run again (PASSED). The other gates below ran just before that line.
- Not run: the hull nights, any seed but 1. Not tried by hand: F12, plain Play, making the clothes.

| gate, seed 1, on the clothes merge | result |
|---|---|
| cw40 (Coder 4's clothes gate) | clothes made at 235 s, red lines 0, stuck 0 |
| cw31 | PASS |
| cw22, cw24, cw25, cw26, cw28, cw29 | PASS, all six |
| EditMode, all | 595 pass, 1 FAIL (burning-stand cost), 9 skipped of 605 |
| SleeperWorldGate | RED, the rifle line only |
| walk gate cw30, 1 run (clock FORCED to 12:00) | DEAD carrying wood to the fire; 1 check failed (5) |
| HudGate.Sleeper (before and after the fire-words line) | PASSED, PASSED |

Full output: `reports/sleeper1/gates_clothes_merge.txt`, `editmode_clothes_merge.xml`, `gates_clothes_merge_log_lines.txt`.

## The walk gate series (12-25): 10 of 10 died, on both commits

Seed 1, noon start (clock FORCED from 20:00), real keys, nothing keeps him alive. Facts: `reports/sleeper1/walk/series/`.

| commit | runs | died | step | cause said | F took no piece |
|---|---|---|---|---|---|
| e8fe272f2 (clothes merged) | 5 | 5 | carrying wood to the fire | the machines, 5 of 5 | 3 of 5 |
| 4488e786a (before the clothes merge) | 5 | 5 | carrying wood to the fire | the machines 4, froze 1 | 2 of 5 |

- It is not a flaky bot and it is not the clothes merge. The same death comes on the commit before.
- Where: about 333 m from the crash, 30 to 34 m from the sleeper, by the felled tree (8, 204). One froze 12 m from the sleeper. Two runs print the crash as the place; that is read after the game moved him back, not where he died.
- What kills him: cold first, then the patrol. He leaves with warmth 100 at 12:01 and reaches the sleeper with warmth 9 to 11 at 14:33, coat on. The play log has his warmth at 0 from about 280 s, while he fells the tree. The three patrol machines followed him the 360 m (0 fights on the way) and stand 3 m from him when he dies. Their bite is 8 health each 1.1 s. He carries the tree with the rifle on his back.
- The bot's part: it does not light a fire at the sleeper before it fells, and it does not shoot while it carries. So the gate does not prove a player dies here. It proves a walk with no fire stop ends at warmth 0.
- The bot's aim: in 5 of 10 runs F took no piece of the felled tree ("the crosshair is on nothing", or the thin tree 1.6 to 2.1 m out of reach). Still open: bot aim or game.
- Not explained: one earlier run on 4488e786a passed this step and died later, on the run home with the core. Five of five now die earlier on the same commit.
- No balance number was changed.

Owed notes from the Checker's pass on the clothes merge:
- The walk gate wears the coat only, never the new clothes. No run makes the clothes and then walks.
- The burning-stand cost read 0.292 ms (0.230 on the HUD merge, limit 0.200). One run on a quiet machine is still owed.
- HudGate.Sleeper only logs what the fire says. It does not fail if words show with F12 off. Its PASSED does not prove the fire-words line.

## The first night gate cw34 (12-25): RED, work in progress

- 20:00 start, seed 1. He did not reach his place in the hull on his own feet: 26 m off after 90 s, about 0.09 m/s for 80 s near (1.5, -135.7). Cause not found yet. FORCED: placed at the hull.
- After that he lived to the morning: fed 5 of 5 laths himself, lowest warmth 7, lowest health 35. FORCED: the probe shot the 3 patrol machines.
- The start hour is a menu tick, noon by default until this gate passes.

### Corrections to the walk gate series, after the Checker's pass (12-25)

- The bot changed at aefe24ade: since then `CwProbeWalk.cs` always searches the wreck for matches, 12 s more. The Checker counted: before that edit 6 of 9 runs passed the carrying step, since then 1 of 13. So the series compares the game with a slower bot, not with the bot of the earlier green runs.
- The Checker's count over the 20 runs with a log: with 2 fights while he fells the tree he reached the raid, 6 of 6. With 0 or 1 he died carrying wood, 14 of 14. Likely he now meets the patrol at another moment. Not proved: other game code changed too. One run with the match search off, same commit, is owed.
- "Cold first, then the patrol" is NOT split by number. The play log has no health column. It rests on warmth 0 from about 280 s and on the cause line the game prints. Health by cause is being added.
- The lines those claims rest on are pushed now: `reports/sleeper1/walk/series/log_lines.txt` (patrol lines, fights, the game's own words, compile count, exception kinds, warmth rows) and the ten play logs beside it (`*_playlog.csv`).
- The patrol "following the whole 360 m" rests on: 0 fights on the way, "3 alive" at the sleeper, and the nearest machine 3.0 m off at the death. No line logs their path. Marked as read from those three, not seen.
- Exceptions in the ten runs, read now: only the UIElements render lines (UIRenderDevice / RenderChainCommand), as in earlier runs.
- e8fe272f2 is 6 deaths of 6, not 5 of 5: the 02:31 run on the clothes merge died at the same step.
- The full log of the one 4488e786a run that passed this step is gone: the next run 1 wrote over `cw30_1_1.log`. Nobody can count its fights.
- "No fire first": the Office's five day walks light the sleeper's fire first, and all five got home with the core (eb6c80a9f). The Lead has now said the gate's bot may do the same, and shoot the patrol inside 10 m, with the old bot kept behind a switch.

### Second corrections, after the Checker's pass on 850446b76 (12-25)

- "F took no piece: still open, bot aim or game" is WRONG as written. In all five of those runs he was already dead in that step: the game says "the machines tore you down" before it answers F (e8fe272f2 runs 12, 13, 15; 4488e786a runs 22, 24). They prove no fault in the bot's aim and none in the game. The standing-still run with the crosshair ray printed is still to be done, on the Lead's order.
- "He carries the tree with the rifle on his back" is true of 4 runs only: e8fe272f2 run 14, 4488e786a runs 21, 23, 25. In the other six he died at the felled tree before he had it (run 11 took it after the death line).
- The exception lines in `log_lines.txt` name where they come from (the UIElements render chain), not what the error is. The error's own text is not on the page yet.

## The hull creep (12-25): WRONG as first written ("NOT a game bug"). It WAS a game bug: see the correction in the last section

**Read this section as history. The boulders were the old test's maze, now removed.**

- Proof: `reports/sleeper1/hull_creep_readout.txt` (three stuck points, seed 1, 20:00 start). At (1.5, -135.7), 8 m from the wake spot, the ground 0.2 m ahead of his feet reads +2.18 m on a collider named 'boulder'. Loose snow 0.20 m, slope 10 to 11 degrees, no climb, aim, slide or refuse state, speed 0.00 m/s.
- Cause: the bots' route rule (`CrashWatchRig.WayOnFoot`) knew only the wreck's own colliders. It drew the way through a lone world boulder. He pushed against it for 80 s.
- Change, in `CrashWatch/CrashWatchRig.cs` only: the route also goes round the world's fixed things. Left out: the ground, loose pieces under 200 kg that are not fixed, his own body. Only the night probe uses this rule. No game rule and no balance number changed.
- Two wrong tries came first (the rocks have a fixed physics body, and they are meshes under the terrain); both took the old route again.
- A player sees the boulder and walks round it. Not tried by hand.

## The first night gate cw34 (12-25): PASS on seed 1, one run

Facts: `reports/world/crash-watcher/facts34night_seed1.txt`.

| check | result |
|---|---|
| 1 the world starts at 20:00 | ok, he woke at 20:01 |
| 2 he reaches his place in the hull on his own feet | ok: 42.0 m in 17 s, stuck 0 times |
| 3 alive in the morning | ok: lowest warmth 84, lowest health 100 |
| 4 the probe never put him at his place | ok: helped 0, put back 0 |
| 5 he fed the fire from the pile himself | ok: 5 laths, 0 missed, 5 of 5 on the fire |

- FORCED: the probe shot the 3 patrol machines for him. He does not aim or fire in this gate.
- The Watcher found him 0 times and locked 0 times all night. Whether it should find a man at a fire in the hull is a design fact for the director, not checked here.
- 0 exception lines in the log.
- One seed, one run. The earlier lowest warmth of 7 and health 35 came from the stuck walk, not from the night.
- The start hour is still a menu tick, noon by default. The Lead decides when 20:00 becomes the default.

## Merge: the office's cw24 relock rule (office/relock-1 at 1ab6ccb21), on the Lead's word

- One test file, `CwProbeGaze.cs`. No conflict. Compile 0 errors.
- cw24 seed 1 after the merge: PASS.

## 12-25, the bug list and the joins (pushed at e355da9f3)

### Weak points first
- **Seed 2 is red on the night gate, check 4.** With the maze out he reaches the hull, but there is no standing way from his place to the wood pile (7 m). He sticks 3.5 m short on every trip. The probe put him back 4 times; warmth 0, health 6, 4 feeds. Cause not found. `cw34_seed2_maze_out.txt`.
- **The sheet-loader coder reports a seed 1 red on their build** (1f88dd04e plus their loader): stuck between the hull nose and the snow bank, coming back with a lath. It is the same spot as my own red run named in the next point: 1 of 9 full seed 1 nights in my logs. Open bug.
- **OPEN BUG, seed 1, cause unknown: he can stick between the hull nose and the snow bank, coming back from the wood pile with a lath.** My own run cw34_1e (seed 1, no loader, before the maze fix): stuck 11 times at (-22.8, -151.7) going toward (-22.6, -152.3); the probe put him at his place. That is 1 of 9 full seed 1 nights in my logs. The loader coder's red run is the same spot and leg (their lines name COL_BERM_Wedge_Nose_Open and HULL_Nose within 0.7 m, and the lath he carries). The loader coder gives the nearest boulder as 12.4 m off (their note `cw34_seed1_stuck_at_the_pile.txt` in the shared notes folder; their measure, not mine), so the maze does not explain it. The Checker found the match; I had not listed it. A forced run carrying a lath through that gap is owed.
- **Seed 2's stick is a different place:** about (21.9, -131.6), on the way OUT to the pile, hands empty.
- **No plain Play has printed the "boulders taken out" line.** Only bot runs show it. The Lead's hand gate will be the first.
- **The gate result lines for e355da9f3 are in `gates_e355da9f3.txt`**, with the edit-mode result line (598 passed, 1 failed of 608, 9 skipped).
- **The F key has one open case.** See below.
- **No picture proves the rock bank and the maze are never drawn.** The proof is the frame number: frame 5 and frame 4 after the scene loads.
- **Coder 6's merge was pushed before its gates ran.** They ran after and are green.
- **The snow fix came in as a copy of the one commit** (cherry-pick of 129d2f449), not as a merge commit.
- **The night gate had no check that the morning came.** All full runs named here end at 07:12. Check 6 is added after this push.
- A hand walk is still not done by me. The Lead gates by hand.

### Correction: the hull creep WAS a game bug
The section above that says "NOT a game bug" is wrong. The Checker doubted it and was right.
- The boulders in his way are the old PULL-1 test's maze (`Camp/Expedition.cs`, `Maze`: up to 16 boulders set by hand, members 970000 and up). It does not ask where the wreck lies. The office found it on seed 2.
- Seed 1, old route rule, the readout seeing everything but his own body: 18 stuck points, a boulder at chest height at all 18. The old 44.2 m way crosses the boxes of two boulders: 4.9 x 4.6 m, 2.4 m high, 10 m from the wake spot; 7.0 x 7.4 m, 3.3 m high, 16 m from it. `hull_creep_old_route_seed1.txt`. The run printed the wrong label for the route rule; the line is corrected in the file and says so.
- He crept about 8 m in 90 s. He did not push one boulder for 80 s.
- My earlier words "two wrong tries, the third works" were wrong: the second change already passed.
- One red run before the fix (cw34_1e) also had him stuck 11 times coming back with lath 1. Not on the page before. Cause not named. It is the open nose-and-bank bug in the weak points above.
- **The fix:** `CrashWatchSettings.startMazeOff` (on). `CrashWatchRig.MazeOffTick` takes the maze's boulders out, the same way as the rock bank. The old worlds are unchanged. `-cwMaze` leaves it standing for a test (FORCED).
- **Proof.** Seed 1, OLD route rule, maze out: hull in 18 s, stuck 0 (`cw34_seed1_walk_old_route_maze_out.txt`). Seed 2, maze left: no way, stuck 30 times, 2.0 m short (`cw34_seed2_walk_maze_left.txt`). Seed 2, maze out: hull in 12 s, stuck 0.
- **What the director no longer sees on seed 1:** a group of 14 grey boulders with snow caps round (4, -148), about 20 m from where he wakes, toward the hull. On seed 2: 12 boulders round (28, -132), in and against the wreck.
- The route rule that goes round the world's fixed things stays in the bot. It is no longer what makes the walk pass.

### Exceptions, read line by line: NOT a bug
- Every "Exception" line in the ten walk logs is a stack line of one URP warning: the shadow resolution of the extra lights is lowered so the shadow maps fit the atlas. 76 times in ten logs.
- No real exception heads (no NullReference, no line starting with an exception name, no failed assertion).
- The batch gates count 0.
- The windowed gates count 4 (sleeper world), 46 (trail), 8 (HUD), 24 (legs) and 12 (walk) lines with the word. The Checker read the five logs: all are stack lines of the UI drawing code, none a real exception.

### The F key taking nothing: NOT a bug, one open case
One run, seed 1, the bot standing still beside each kind of piece (cw35). FORCED: the probe shot the patrol and kept warmth and health full. `f_key_standing_still_seed1.txt`.
- Kindling and sticks: F puts them into the pack and says so, 4 of 4 tries where he had arrived.
- The trunk (6.4 m, 138 kg): the game aims at it and F says "the trunk's end is out of reach: walk to its end". It is dragged by its end.
- The thin tree: taken into his arms 2 of 3.
- **Open:** the third try, half a second after he dropped that same piece: the crosshair ray was on it, the game said he aimed at nothing and "nothing there to take". Not proved either way. One repeat is owed.
- Two tries were the bot's: not arrived, and the crosshair 1.85 m off.
- **The file's own summary line is wrong** ("8 tries where the game did not answer"): the probe did not count pack takes or the trunk's words as answers. The counting is corrected in the code; the file is as the run wrote it.
- In the walk series the five "F took nothing" runs had him already dead (said above).

### 20:00 is the default start
- `CrashWatchRig.DayStartHour` is 0 (the crash's own 20:00). Noon: the menu tick "GE/Sleeper world starts at noon (tests)", off by default, or `-cwNoon` on a gate's command line.
- **No gate had to move to the tick.** cw31 and cw32 set noon themselves. The walk gate forces its clock to noon and says FORCED. The HUD gate, the sleeper world gate, the trail gate and the legs gate pass at 20:00. The clothes gate started at 20:00 already and is not rerun.
- The HUD gate went red once at 20:00: its Alt key check counted the patrol's 3 machines walking in. Coder 6 mended the check (6f02d3a2f).

### The rock bank by the start fire
It was looked for every 30th frame. Now every frame, and once more before the frame is drawn, until the first one is out. In the run: out in frame 5, 1.02 s after the scene loaded. The setting's meaning is unchanged.

### The Watcher at the hull fire: 0 finds in every night run. A fact, no change
The code intends it. The gaze is called only by a sleeper core's beat: `WatchGaze/GazeCalls.cs`, line 10, "It listens to SwarmSleeper.Beat", and `Beat()` at line 25 is the only way out of Wandering (`GazeRig.Call`). Nothing at the crash or its fire beats. So he is safe from the Watcher at the hull all night until he thaws a sleeper.

### Joins, each on the Checker's pass and the Lead's word
| What | Commit | Kind |
|---|---|---|
| Office: snow reload fix | 129d2f449, here 1f88dd04e (copy) | `Terrain/GroundWindow.cs`, one function, and its test |
| Coder 5: foot prints | 4d639d942 | `Loop/WorldFeet.cs`, one line in `Loop/WorldPlayer.cs`, TrailWorldGate |
| Coder 5: rifle turn fix | f217a6bc5 | one line in `Anim/Mix/MixBody.cs`, the sleeper world gate |
| Office: late relock test, mended | b56298f25, 3874548f5 | test only (`CwProbeGaze.cs`) |
| Coder 6: climbing leg fix | 430eaab07 | `LedgeFind.cs`, `MixClimberWorld.cs`, `FreeClimber.cs`, `FreeClimberPush.cs`, HudGate.Legs. The jump catch is NOT in |
| Coder 6: Alt key check mended | 6f02d3a2f | test only |

### Gates on e355da9f3, seed 1
| Gate | Result |
|---|---|
| cw22, cw24 (with the late case), cw25, cw26, cw28, cw29, cw31 | PASS, 0 exception lines each |
| cw34, the first night, 20:00 | PASS 5 of 5; hull in 18 s, stuck 0; lowest warmth 86, health 100; 5 feeds, 0 missed; morning 07:12 |
| Sleeper world gate | PASSED. The rifle line is green with the turn fix |
| Trail gate, HUD gate at 20:00, Legs gate | PASSED |
| Edit-mode | 598 passed, 1 failed, 9 skipped. The red one is `CostOfABurningStand`: 0.234 ms against 0.20. A timing test; the machine was busy |
| Walk gate | dead: froze carrying wood, 33 m from the sleeper. Not a blocker by the director's word |

What changed colour or number on the way:
- **cw29 was red once** on the join before the maze fix: 45 of 53 reached (84.9 %, limit 85 %). Green in 3 runs since (57 of 58, 55 of 57, and this one). The facts files of the red run and the two repeats: `cw29_join/`. Spread, not the maze: that raid is 350 m from it.
- **The night gate's feeds come earlier with the foot prints:** the last at 06:12, was 06:23. None missed.
- The snow fix changed no gate's colour. Stills of the crash site before and after it: `reports/sleeper1/snow_fix/`.

### Facts for the director, no fix
- Walk gate, noon, FORCED clock: he arrives at the sleeper with warmth 9 to 11 after 360 m; he dies carrying wood, by the patrol or the cold.
- Seed 2 night: with 4 feeds and four stuck trips his warmth was 0 for 40 game minutes; he lived with health 6.

## 12-25, the fresh restart on death, the seed 7 wreck turn, the W walk (step 2, first half)

The rifle in the hull and the magazines in the pack are NOT in this push. They are the second half of step 2.

### Weak points first
- OPEN BUG, seen by my gate (cw37, seed 1, the director's start, new body, 20:00 and noon, the same both times): W alone from where he wakes (7.0, 17.6, -130.1) toward (21, -123). After 14.2 m, at (19.7, 15.9, -123.7), on the edge of a snow drop of about 2 m (48 to 52 degrees), the free climb takes hold: "climb wall up". He goes down the drop in the climb for about 3 s, his feet 0.46 m UNDER the snow top, then lets go by himself with W held ("down on the ground") and walks on. In my run he is not held for good; Coder 2 reports that he is. Logs: reports/sleeper1/restart/cw37_n2.txt, cw37_d2.txt. The fix is Coder 6's (the climb), not mine.
- The same walk with the OLD body (cw31's test start) has no climb: 40 m in 22 s. So it is the new body's free climb.
- The restart takes 12.1 to 13.4 real seconds (the scene is loaded again). The Lead said "a few seconds". A black screen reads "Starting again ..." meanwhile. I know no quicker honest way.
- The restart runs every start-up method of the game again by reflection (33 static clears, 2 + 17 start-up methods). A new system that keeps state somewhere else would not be cleared. The gate's "same facts" checks are the guard.
- The seed 7 fault lives on in one sense: the lay still picks by live snow on the FIRST lay. Only later lays in the same Play take the first lay's turn and places. A new Play is a fresh first lay, as before.
- No plain hand play of the restart yet. The gate presses Alt+R through the input system.

### The restart (bug: "a restart that is not fresh") — FIXED, gated
- In the sleeper world Alt+R loads the scene again with the same seed. Other worlds keep the old start-over (One/OneRig.cs: one hook, `RestartHook`, 2 lines).
- On death the world stops 2.2 game seconds after the death and one line shows: "You died (cause). Press Alt+R to start again." The old wake-up at the wake spot does not come any more in the sleeper world.
- New gate: -cw36 with -cw31 (restart, then cw31's checks in the restarted world) or with -cw29 (restart, then the thaw, the Watcher's lock and the raid).
- The gate: FORCED he is moved 25 m, the clock turned on, warmth 35, health 60, then killed by a call. Then: stopped in 2.22 s; the line; still stopped and dead 4 real seconds later; Alt+R; the same facts as at the first start (place, clock 20:09, warmth 100, health 100, 3 matches in the pack, 3 sleepers, 70 cover rocks, 96 wood pieces, the start fire, no machines, the patrol clock, nothing doubled).
- New check (Lead): the wreck's turn and place, his hull place, the hull fire, the wood pile and all 9 fires are equal before and after: 0.000 m, 15.0 degrees on seed 1; 240.0 on seed 7.
- Also fixed on the way: two counters (rock bank, NaN) were not reset by a new start; the rock bank would have been looked for only every 30th frame after a restart.

| run | result | exception lines |
|---|---|---|
| seed 1, -cw31 -cw36 | PASS (2 restarts: after death, and alive) | 0 |
| seed 1, -cw29 -cw36 | PASS (thaw, lock, raid after the restart) | 0 |
| seed 7, -cw31 -cw36 | PASS | 0 |
| seed 7, -cw31 | PASS | 0 |
| seed 1, -cw34 (night) | PASS: 5 laths, stuck 0, helped 0, lowest warmth 86, morning 07:12 | 0 |

Logs: reports/sleeper1/restart/.

### Seed 7: the wreck turned 240 then 225 after a new start in the same Play (office) — BUG, mine, FIXED
- Cause: LayCrash picks the flattest of 24 turns by the ground WITH its live snow. By a later start the snow has changed, and a near tie flips. The log now prints it: "the ground as it lies now would have picked 225".
- His hull place (2.62 m), the hull fire (3.16 m) and the wood pile (5.4 m) moved for the same reason.
- Fix: the first lay's turn, hull place, hull fire and pile are kept per seed and wake spot; later lays in the same Play use them. cw31's check 7 now compares them (it compared only places and counts before, so it stayed green).

### Not done here
- cw34 seed 2 red (no way from his hull place to the pile): the office found their search reaches the pile. Likely my search's area (the box of the two points + 5 m) is too small. Their tester checks; then I widen it (step 4).

## 12-25, death restarts by itself, the rifle in the hull, the magazines in the pack (step 2, whole)

### Weak points first
- The W walk bug is still open (cw37, seed 1, rerun on this build: he starts "climb wall up" 14.2 m out on the snow drop). Coder 6's leg fix 430eaab07 IS in this build, and the snow climb still starts. Coder 6 has it.
- The three windowed gates outside my folders (SleeperWorldGate, TrailWorldGate, HudGate) are NOT rerun on this build. They use the director's start, so they now find him with empty hands, and Coder 6's Alt+R check must change first. Expect reds there until they are mended.
- The rifle on the hull floor is a stand-in: a copy of the body's own grey-box rifle with a teal find light, as the ammo boxes have. Its muzzle end touches the seat beside it on seed 1. Picture: reports/world/crash-watcher/rifle_seed1_1b_the_rifle_from_the_side.png.
- The rifle was checked on seed 1 only. Other seeds lay the hull elsewhere; the spot is 0.6 m from his hull place toward the freest side, not hand-placed.
- With no rifle the body's own rifle is hidden by turning its drawing off from my code (the body always draws one on his back). If the body's code turns it on again some day, it shows again. The gate checks it.
- From the death line to a body that stands in the laid crash site: 15.0 to 17.2 real seconds (3 s the line, 11.9 to 14.9 s the scene, the rest the lay). The Lead accepted 12 to 13 s with "Starting again ..." for this play; no work on speed now.
- The restart gate's first death is still in a lightly used world (moved 25 m, clock, warmth, health, 7.5 m of prints). The second death, in the -cw29 run, comes after a full thaw, the Watcher's lock and a raid, and wakes fresh too. Not covered: clothes on, things built, an opened box before the death.
- The prints check reads the snow top on a 7 m by 2.25 m strip (252 cells). It is not the whole trail, and after the second death he had not walked that strip again.
- In the editor a second Play kept the first Play's wreck places (the Checker's find): mended, the kept lays are now forgotten at the start of every Play. Proven only by the code path (the method runs at Play start); no two-Play editor run was made.
- No plain hand play yet of any of this.

### Death restarts by itself (the Lead's change) — done, gated
- On death the world stops after 2.2 game seconds and reads "You died (cause)." No key is named.
- 3 real seconds later the same reload as Alt+R comes by itself. Alt+R still works, dead or alive.
- Gate (cw36): die, press nothing. The line stands 2 s later; the restart begins at 3.0 s; then the same facts as at the first start, the wreck and fires at 0.000 m, and the snow strip he walked reads as at the first start (0 of 252 cells differ by more than 2 cm; his walk had changed 117 of them by up to 6.6 cm).

### The rifle in the hull (the director's ruling) — done, gated on seed 1
- He wakes with empty hands. The trigger does nothing. No rifle is drawn on his back.
- The rifle lies on the hull floor 0.6 m from his hull place. Within 1.6 m the line "a rifle: F to take" shows. One tap of F: it is in his hands with its 45 rounds, and 1 magazine goes into the pack.
- Switch `CrashWatchPatrol.RifleInHull`, ON. My older gates start with the rifle in hand, written FORCED in their logs.

### Magazines in the pack — done, gated on seed 1
- Spare magazines are a pack item, "magazine", 6 to a place. The gun's own spare counter is now only a mirror of the pack, so the HUD's number is the pack's count. Loop/GunPlay is not edited.
- Reload takes one from the pack. No magazine in the pack: no reload.
- A tap of F at an ammo case or a sleeper's box tops the pack up to 6 and stops. Holding F takes more, one each 0.4 s, as far as the pack has room. Then "no room in the pack".
- Live numbers: top-up 6 (`spareMagsMax`), stack 6 (`magStack`), both in CrashWatchSettings. Switch for holding F: `HoldFTakesMore`, ON.
- Gate cw38 (-cw31 -cw38): 7 checks, PASS. Pack 1 after the pick-up; 6 at the box in 1 place; 11 after holding F, in 2 places; reload 39 -> 45 and pack 11 -> 10; empty pack, no reload; a full pack takes only what the open stack holds and says "no room in the pack".

### Gates changed
- cw36: no key after death; prints; time to a standing body; a second death after the raid in the -cw29 run.
- cw31 check 4: reads the top-up from my settings, not the gun's cap.
- cw31, cw29, cw34, cw37 and the older ones: rifle in hand FORCED at the start.
- New: cw38. My asmdef now references GE.Survival.Rig and GE.Survival.AnimMix (to reach the body's rifle).

| run, seed 1 unless said | result | exception lines |
|---|---|---|
| -cw31 -cw36 | PASS (died, no key; then Alt+R alive; cw31 in the restarted world) | 0 |
| -cw29 -cw36 | PASS (died, no key; thaw, lock, raid; died again, no key, fresh) | 0 |
| seed 7, -cw31 -cw36 | PASS | 0 |
| -cw34 (night) | PASS: 5 laths, stuck 0, helped 0, lowest warmth 85, morning 07:12 | 0 |
| -cw31 -cw38 (rifle, magazines) | PASS | 0 |
| -cw31 | PASS | 0 |
| -cw31 -cw37 (W walk) | 1 FAILED, the open climb bug above | 0 |

Logs: reports/sleeper1/restart/ (cw36_d, cw36_raid3, cw36_s7b, cw34_r2) and reports/sleeper1/rifle/. The cw36, cw29 and cw34 runs were made before the rifle's back-drawing and floor-lay fix; cw38 and cw31 after it. Those two fixes touch only the lying rifle and the body's drawing.

### Seed 1, the hull nose and the snow bank: measured by Coder 6 (not mended yet)
- Real W, empty hands: he stops at (-22.76, 15.81, -151.74) touching HULL_Nose and COL_BERM_Wedge_Nose_Open. The gap takes a body 0.70 m wide; he is 0.78 m. So it needs no wood in his hands. He is not trapped: every other way is free.
- The mend is in the map (the bank further from the hull, or the gap closed). It is step 4.

## 12-25, the rifle's look (sent back), the raid sound SND-PULSE-2 and "the blast is the last beat" (step 3)

### Weak points first
- **From his own camera inside the hull the rifle still does not read.** Still: `reports/world/crash-watcher/rifle_seed1_0_his_own_camera_coming_in.png` (his camera, the game's light, 20:04, he set down by teleport 2.3 m before the rifle on his way in). The camera sits tilted inside the hull's walls there, and his own body stands between it and the floor. From 12 turns of the camera the rifle's place was in the picture with nothing between in 0 of 12. The camera is not my code. The rifle itself is mended (below); whether he sees it in play I cannot show with a still.
- The rifle now lies on his way in (the walked way from the wood pile to his hull place), 1.1 m from his place on seed 1, not 0.6 m beside it. Seed 1 only.
- **A shared file is changed: `Core/Sfx.cs`** (the Lead's grant). Three new numbers: `World`, `Group` (the gun's and the machines' ids), `LowHz`. At 1, 1, 0 every volume is `vol * Master` as before and no filter is made. Unit tests: `Core/Tests/SfxWorldTests.cs` (3 tests). Run in the edit-mode test runner: 3 of 3 pass.
- The gun-and-machine ids are picked by the start of the name (`rifle_ reload_ bullet_ blast_small swarm_ breaker_ machine_ wave_cue bite core_ body_thrown_land`). A gun sound that falls back to a stand-in clip of another name (LoopGun's `Snd(id, standIn)`) is silent like the wind in the 8 s. `rifle_shot_heavy` exists, so the shot itself is covered.
- Two sounds do not go through `Sfx` and are untouched in the silence: his gasps (wanted so by the page) and **the wall breaker's wind-up whine (`SwarmBreaker.cs:116`), which the page counts as a machine (P5). It plays at full volume in the silence.** That file is not in my grant.
- The far swarm loops (`loop swarm far N`) carry their own low-pass; mine leaves them alone. They get the quarter volume, not the 350 Hz.
- The breath starts 3.00 s before the blast, not 3.02, and the hush 0.10 s before, not 0.12: both are taken on a frame (0.033 s at the gate's frame rate). The pulse files start 0.12 and 0.22 to 0.23 s before their beat (wanted 0.12 and 0.25) for the same reason.
- The last-beat rule was run on seed 1 only, with the thaw FORCED to 0.80 and 0.975 and the face held at 80 C. A whole thaw from 0 with a real fire is in the raid gates below, not in cw39.
- Gates outside my folders that read `Thawed`: `Loop/Editor/SiegePlayTools.cs:313` and `Swarm/Editor/SwarmGateFirstRaid` (waits 20 s). `Thawed` now means "the ice is off", which with the blast on comes up to one beat (3.5 to 4.7 s) after the thaw is full. Their owners should rerun them; I did not.
- The licensed wav files are in the repo under `CrashWatch/Resources/RaidSound/` (git LFS), so they are in any build. They stay inside the studio, by the Lead's word.
- The clip is not in git: `reports/sleeper1/clips/raid_sound_last_20s_blast_silence_seed1.mp4` in my folder (40 s: the last 26 s of a thaw, the blast, the silence, the world back). Picture and the engine's own mix, written frame by frame. FORCED: thaw set to 0.80, face 80 C, he kept alive, noon.

### The rifle's look (the Lead's and the Checker's send-back) — mended, gated on seed 1 (cw38, 9 checks PASS)
- Pale steel, the magazines' own colour (0.66, 0.67, 0.63), no shadow cast. The find light is 0.25 strong with 1.2 m reach, 0.3 m over it (was 1.2 and 3.5 m, 0.5 m over).
- The whole rifle lies free: the standing test at its middle and both ends. No seat under the muzzle.
- A rifle was drawn on his back in the first honest still although my flag said hidden: the body's code turned the renderers on again. Now `forceRenderingOff`, and the gate reads the renderers themselves (0 drawn before the pick-up, 7 after).
- After a death and the restart by itself the rifle lies in the hull again at the same spot (0.000 m), hands and pack empty (check 8, new).
- Every gate that starts with the rifle in his hands now writes "FORCED in this gate: the rifle is in his hands at the start" as its first line (the Checker's note 5).
- "FORCED: set down by teleport" on the stills is drawn by the gate's own still code (`CwProbe.Shot`) and by nothing else. It cannot show in a plain Play.
- NOT mine, asked of Coder 6: the line "F take the rifle" in the new HUD (`WorldHud.cs:272`; my own line stops when the old HUD is off), and the help line at `WorldHud.cs:350` that speaks of "the rifle out" before he has one. F itself works.

### The raid sound — wired from SND-PULSE-2 (main df1027972), gated on seed 1 (cw39, PASS, 0 exception lines)
- In: the pulse (two files taking turns, each started so its hit lands on the beat), the endless rise (in place of the siren), the core's energy growing with the thaw, the breath in, the blast `core_blast_big`, the ringing, the world silent 8 s and back muffled by 13.5 s. Own sound players for all of them.
- The rule "the blast is the last beat" (`SwarmSleeper.cs`): at each beat the next one is looked at; if the thaw will be full by then, that beat is the blast, at its fixed time. The ice holds till then and the core cannot be taken.
- Proof, seed 1, cw39 (`reports/sleeper1/sound/cw39_b.txt`): beats at 0.03, 9.23, 16.33, 21.73 s; the blast at 25.83 s, 4.10 s after the last beat, fixed 4.07 s after it at beat 4; no beat between. The thaw was full 1.80 s before the blast and the ice held. F held the whole way: the core did not come out. After the blast the take works.
- Called off: the fire put out 3.2 s before a fixed blast at thaw 0.984: no blast, the ice on, no beat for 6 s. Lit again: the first beat plays `pulse_3_big` on the beat and the blast comes 4.0 s later.
- The silence: world volume 0.00 at 1 s and 7.8 s, 0.22 through 1102 Hz at 10 s, whole at 14 s. A step plays at 0.00, a shot at 0.15 (0.60 in a whole world). The beats go on 10.0 s after the blast.
- Death 2 s into the silence: the world's sound whole 0.8 real s later, the ringing stopped; whole after the restart. The restart gate's "same facts" now has a line for it.
- Unchanged: the stun 2 s (`blastDownS`), the quiet 10 s (`blastQuietS`). `lastBlast` off: all as before.

### Sound's proposals, behind one switch (`RaidSound.Proposals`, on) — for the director to judge
- P1: the volume with distance for all these sounds but the blast (full to 20 m, 0.45 at 160 m).
- P2: no ice cracks at the blast.
- P3: the dying machine sound stays when the blast kills one (nothing built).
- P4: the rise fades out in 2 s when the fire goes out, and in again with the next beat.
- P5: his own gun and the machines at a quarter of their volume, through the same low-pass, while his ears ring. Off: silent like the wind. The breaker's whine is not covered (above).
- P6: the ringing can be turned off (`RaidSound.Ringing`, on). No menu entry for it yet.
- Sound's own numbers that he has not heard as numbers: rise 0.20, ringing 0.162, energy top 0.614, the 2.2 s fade of the last pulse.

### The seed 1 gates after the sound (this build)
- cw39 (the sound and the last beat): PASS. cw38 (the rifle, 9 checks): PASS. cw29 + cw36 (die, restart, then the whole thaw, the lock and the raid in the restarted world; a real fire, 9 beats, the blast 4.09 s after beat 9 at its fixed time): PASS. 0 exception lines in each.
- cw30 (the windowed walk, real keys, nothing keeps him alive), two runs: he DIED both times while carrying wood to the sleeper's fire, torn down by the machines, 33 to 34 m from the sleeper. A death, for the director to judge; no fix. Run 91: stuck 0 times, walked 462 m.
- **A gate fault of mine found by run 90:** the walk gate's death part still read the sleeper of the dead world after the restart by itself (since 0b3b40d4e) and threw an exception. Mended in the gate; run 91 is clean of it. The game itself threw nothing.
- cw30 run 91, check 5: "the thin tree is out of reach (2.2 m): step up to it". The bot stood too far; F answered with words. Not a bug.
- NOT rerun on this build: cw31, cw34 (the night), cw37, seeds other than 1, and the three windowed gates outside my folders.

## 12-25, the narrow gaps round the hull closed by rule, the way search with his real body (the Lead's order; the office's and Coder 6's find)

### Weak points first
- **The look is a stand-in and it shows: round white eggs of snow, 1.1 m wide.** Still: `reports/world/crash-watcher/gaps_seed1_1_the_closed_gap_nearest_the_pile.png`. They read as a wall, not as a drift. The first try drew thin spikes. Art or the Lead must judge this before the director sees it.
- **The exact spot Coder 6 measured on seed 1, (-23.2, -151.6) between HULL_Nose and COL_BERM_Wedge_Nose_Open, is NOT closed.** My test reads that gap 0.3 m above his feet, where it is 0.78 to 0.90 m; at his feet it is 0.70 m. Tried reading at his feet (0.12 m up): 670 cells closed and his way into the nose shut. Tried closing under 1.2 m: his way into the nose shut too. Both taken out. What is done instead: the way search now takes a way 1.0 m wide all along (12.0 m on seed 1, 0.3 m longer), so the bot no longer goes through that spot. A hand player can still walk into it and must back out.
- The gate reads a 0.25 m grid. A gap between 1.0 and about 1.2 m can read as open or as a gap by where the grid falls.
- Spots within 1.0 m of his place, the hull fire, the pile, a case or a search spot are never closed (0 to 2 gap cells left open so on these seeds).
- The five seeds' gap gate and the seed 1 night gate ran with the first look (the spikes); the solid boxes are the same, only the drawn heap changed. Seed 1's gap gate ran again with the eggs: PASS.
- Not rerun after this change: cw29, cw36, cw38, cw39, cw30, the night gate on seeds other than 1 (seed 2's red among them), the windowed gates.
- The rifle's place can move with this (it lies on the searched way in). Not rerun.

### What is in
- `CrashWatchRig.BodyFree`: his real body, 0.39 m round (0.35 + 0.04 skin), stepping 0.30 m; a bank counts like any wreck part from his step height up, so a bank side steeper than about 55 degrees is a wall. The old test took 0.30 m and every bank for ground.
- `WayOnFoot`: first a way 1.0 m wide all along, else his real body's way; the box 4 m wider each way.
- `NarrowGaps` and `LayPlugs`, at every lay after the pile is placed: a gap cell has a wall on both sides across it within 1.0 m and a way on along it both ways. Each gets a solid box 1.6 m high named `PLUG_snow`. A bank's crest (a drop on both sides) is not a gap.
- Gate cw44 (`-cw31 -cw44 -cw19`), files `reports/sleeper1/gaps_cw44_seed<N>.txt`:

| seed | cells closed | gap cells left | way pile to his place: old search / real body / 1.0 m wide |
|---|---|---|---|
| 1 | 22 | 0 | 11.9 / 11.7 / 12.0 m |
| 2 | 46 | 0 (2 guarded) | none / 20.6 / 21.2 m |
| 3 | 9 | 0 (1 guarded) | 13.4 / 14.5 / 14.3 m |
| 7 | 39 | 0 | 18.4 / 17.8 / 18.0 m |
| 13 | 17 | 0 | 11.9 / 11.7 / 12.0 m |

- Closing costs at most 0.9 m of way (seed 2: 19.7 m before the plugs, 20.6 m after). Under the Lead's 3 m, so nothing was opened.
- Seed 2: the old search found NO way in its box; the new one finds 20.6 m. Whether it passes the office's held spot between DEB_Mid_Jam1 and COL_BERM_Wedge_Mid_Front is not checked: the night gate on seed 2 is not rerun yet.
- cw34 seed 1 (the night): PASS, stuck 0 times, 5 laths fetched, he ends 0.10 m from his place.

### The gates on 819bd9abf (run after the push)
- Seed 1: cw38 (the rifle) PASS, the rifle lies where it lay (1.1 m from his place); cw39 (the sound) PASS; cw29 + cw36 (restart, then thaw, lock and raid) PASS. 0 exception lines in each.
- **Seed 2, cw34 (the night), red before: PASS.** He walked 192 m on his own feet, stuck 0 times, 5 of 5 laths on the fire; the way from his place to the pile 21.2 m (the straight line 7.1 m). `reports/sleeper1/night_cw34_seed2.txt`.
- Still open: the seed 1 pinch at (-23.2, -151.6) itself (the office: the director walks with W and does not follow the search). Not rerun: cw30, the night gate on seeds 3, 7, 13, the windowed gates.

## 12-25 late, the Lead's five points on 819bd9abf and the Checker's send-backs (044c93a59, 819bd9abf)

### Weak points first
- **The snow in the gaps is still a stand-in look.** The eggs are gone. Each closed cell now lifts ONE drift mesh, in the ground's snow material and with the bank's own snow marks. It reads as snow stumps beside the wreck, not as two banks joined. Stills: `reports/world/crash-watcher/gaps_seed1_1_the_closed_gap_nearest_the_pile_day.png` and `_2000.png`, `gaps_seed1_2_the_closed_gap_farthest_from_it_day.png` and `_2000.png` (his own camera; FORCED: he is set down 3 to 5 m from the gap, the hour is set).
- **Why the surface itself is not raised.** The ground is the terrain (Core/, not mine to edit). The banks are Art's models. On seed 1, 13 of the 22 closed cells lie under wreck steel (inside the hull or under a part): no bank is there to raise. A true drift needs Art's piece or a terrain rule.
- **The drift has no collider.** With one, its skirt (1.0 m round each cell) stood in the way the search gave him: cw34 on seed 2 went red, stuck 10.7 m from the pile about 30 times. The solid boxes of the cells stay the collision. So his feet can stand in the skirt's snow.
- **Heaps stand inside the hull too** (still `gaps_seed1_2`, 4.6 m from his place).
- **Gaps that open after the lay are NOT closed.** Charred stumps and snags near the hull are made after the hull lay. On seed 2 they and DEB_PropBlade_33 open 7 cells: (22.8, -135.3) (22.8, -135.0) (16.3, -127.0) (19.0, -119.5) (19.3, -119.5) (18.8, -119.3) (19.0, -119.3). The rig reads again 3 s and 8 s after the lay and logs them. The gate lists them and walks into them (held 0). Closing them late was tried once while the drift still had its collider, and that collider itself shut his way; it is not tried again since. On seed 1 one late cell by HULL_Nose_BulkR and HULL_Nose_Rack shows in some runs and not in others.
- **The gap reading changes with where he stands.** With him at the wake spot and then near the hull at the end of the walks, the open cells read: seed 1: 0 and 6; seed 2: 7 and 14; seed 3: 0 and 156 (him 4.7 m from his place); seed 7: 0 and 4; seed 13: 0 and 9. Why is not found (my guess, not proven: the fine snow near him changes the ground heights the grid reads). The rule is laid with him at the wake spot. What proves the bug question is the walk test below, not the grid.
- **The grid reads 0.3 m above his feet.** The nose spot (0.70 m at his feet) is not found by it: seed 1 at (-23.2, -151.6) and seed 13 at (30.8, -160.7), the same place on the wreck. Both stay open.
- **cw39 check 4 failed once** on this machine: the breath began 2.947 s before the blast (the gate wants within 45 ms of 3.02 s; one frame was 73 ms). The rerun on the final build passed (3.020 s). A slow frame can turn this check red; the sound itself starts on the first frame after its time.
- **I broke my own rule once today:** I edited files while my own cw34 run was still going. That run was thrown away and every gate below was run again after a clean compile.
- **The rifle outside is not readable as a rifle at 20:00.** In the honest still it is a teal glow on the snow about 3 m ahead of him, before the hull's mouth. No rifle shape can be read, and the glow is teal, not pale. His camera has it in the picture with nothing between in 5 of 12 turns. So the place is mended; the look is not.
- The F line for the rifle and the help line are Coder 6's (`Hud/WorldHud.cs`); cw38 tests the distance only and now says so.
- Not rerun on this build: cw30, the night gate on seeds 3, 7, 13, the windowed gates.

### 1. The gaps: one drift surface, no separate objects
- `CrashWatchRig.PlugMesh`: one mesh on a 0.125 m grid; each closed cell lifts the snow 1.1 m with a smooth fall over 1.0 m; the ground's snow material and property block; uv, uv2 and vertex colours copied from a bank, so it shades like the bank.
- `LayPlugs` runs at the hull lay and again after the search spots lie (the Checker, point 2: the spots were empty at the first reading). Guarded: within 1.0 m of his place, the fire, the pile, a case, a search spot.
- Gate cw44 now tests the reading at gate time (`GapsOpenNow`), names the open and the guarded cells, and counts the search spots (8 on every seed).

### 2. The seed 1 pinch: he is never held
- The gate walks him with W for 6 s into each place from both sides of the way, then S for 4 s. Held = S moves him under 0.5 m.
- Places on seed 1: the way's tightest place (-23.2, -151.6); the two held places that stand, (-22.8, -151.7) Coder 6 and (-23.2, -151.6) the office's walk 10; the office's three unproven ones; the first and last closed gap. **13 walks, held 0.**
- FORCED for the walks: 13:00, health and warmth set to 100 before each walk. A run without that ended with him torn down by the machines after walk 9, and the world started over (the gate then threw; mended, it now ends with a plain line).
- A dead end he backs out of: at (-24.6, -152.9) from the pile side W took him 2.1 m and S took him 7.6 m back.

### 3. Cover rocks: the same lay on every first start
- `CrashWatchRocks.cs`: the lay check skips the collider named "marker" (the rifle pole by a frozen body; `Camp/FrozenDead.cs` removes its collider at the end of the frame, so the rock lay could still see it).
- A new log line 15 s after the lay gives the count, the sum of the places and a code of all places.
- Seed 1, final build: **6 first starts and 2 restarts, all 8: 70 rocks in 30 groups; sum (3299.52, -5658.81); code -214361739348241997** (the runs cw44, cw39, cw34, cw38, cw22, cw29 + cw36).
- After a restart: the same line.

### 4. The 10 wood parts more after a restart: the cause, and mended in my own file
- They are my charred stand. `CrashWatchRig.TreeZoneTick` turns every tree within 90 m of the wake spot, a model fire or the hull fire into a charred part.
- After a restart the camp plants its 2 big trees and 3 burnt trees TWICE: "CAMP planted" prints at 0.5 s and at 1.0 s; at a first start once.
- Why: `Camp/CampRig.cs:105` plants when `Loop/LoopRig.NewForest` (LoopRig.cs:168) says the forest is new, and that test is "the first tree in the axe's list changed". My clearing takes trees out of that list. At a first start the camp plants after my clearing of the dead trees (0.4 s); after a restart it plants before it, my clearing then takes the list's first tree, and the camp plants again.
- Each of the two lays was charred: 5 charred parts and their 5 stems more. That is the office's 10.
- Mend, in my file only: a tree laid again at a charred place is taken away with no second charred part. Log line "CW charred stand settled": first start 48 parts, after restart 1 and restart 2 48 parts, 5 second lays taken away each time.
- Owner of the double planting itself: Camp (`CampRig.cs`) with Loop's `NewForest`. Not touched. Whether the camp's second planting doubles anything else of the camp's (stones) is not checked.

### 5. Owed from 044c93a59
- **The rifle lies outside**, on the open ground at the hull's mouth, on his way in from the wake spot, by rule for every seed (`CrashWatchMags.cs`): 1 to 2 m before the first inside step (then 2 to 3.5 m, then 0.5 to 1 m), free for his body, not within 1.5 m of a closed gap. Seed 1: (-18.6, 17.8, -153.6), 6.4 m from his hull place, 36 m from where he wakes. Still `reports/world/crash-watcher/rifle_seed1_0_his_own_camera_coming_in.png`, his own camera 2.9 m before it at 20:00, FORCED: the set-down and the hour only.
- The older stills: `rifle_seed1_1_the_rifle_in_the_hull` shows dark walls and no rifle; in `1b` the rifle is teal, not pale. They are from the old place and prove nothing now.
- **What is loud 9 s after the blast in the clip:** beat 5. The quiet after the blast is 10.0 s (blast at 28.60 s, beat 5 at 38.60 s, file pulse_3_big at volume x1.00). The pulse's volume is the distance x the master x its own hush (`SwarmSleeper.cs`, about line 596). It does NOT go through the world factor, so it plays full while the world is still at 0.22. It is the raid's own next beat, not a sound escaping the fade. Not mended. If the Lead wants it under the ringing, it is one factor.
- **Breaker whine:** `Swarm/SwarmBreaker.cs:116` only: the whine's player is registered with the machine group (`Sfx.Own`).
- **The Checker's 1, the second sleeper's core sound:** `Swarm/SwarmSleeper.cs` (about line 642): when the next sleeper thaws and the sound has no owner or the last one's energy is done, it takes the sound over and the done flags clear.
- **The Checker's 2, his held fire silent in the ringing:** `Core/Sfx.cs`: a loop whose owner writes its volume directly (the gun's held fire, the breaker's whine) is now scaled by the factor instead of paused. `Sfx.Own(source, id)` registers such a loop. cw39 does not fire the gun: not shown by a gate.
- **The Checker's 3:** in cw29 + cw36 the thaw is not by a real fire to the end. The real fire takes the thaw to 0.618; then the warmth is FORCED at 80 C to the end.
- **Shared files changed** (granted lines only): `Core/Sfx.cs`, `Swarm/SwarmBreaker.cs:116`, `Swarm/SwarmSleeper.cs`.
- **Licensed wavs in Resources:** they stay for the studio's own play; they must not go into any build or branch that leaves the studio until the licence is settled.

### The gates on the final build (all after one clean compile, 0 errors; 0 exception lines in each log)

| gate | seed | result | file |
|---|---|---|---|
| cw44 gaps + W in, S out | 1 | PASS; 22 cells closed; 0 open; 13 walks, held 0 | `reports/sleeper1/gaps_cw44_seed1.txt` |
| cw44 | 2 | PASS; 46 closed; 7 late cells open and listed, 3 guarded; 8 walks, held 0 | `gaps_cw44_seed2.txt` |
| cw44 | 3 | PASS; 9 closed; 0 open, 1 guarded; 4 walks, held 0 | `gaps_cw44_seed3.txt` |
| cw44 | 7 | PASS; 39 closed; 0 open, 1 guarded; 6 walks, held 0 | `gaps_cw44_seed7.txt` |
| cw44 | 13 | PASS; 17 closed; 0 open; 4 walks, held 0 | `gaps_cw44_seed13.txt` |
| cw34 the night | 1 | PASS; 98 m on his own feet, stuck 0, 5 of 5 laths | `night_cw34_seed1.txt` |
| cw34 the night | 2 | PASS; 191 m, stuck 0, 5 of 5 laths | `night_cw34_seed2.txt` |
| cw22 the finds | 1 | PASS | `finds_cw22_seed1.txt` |
| cw38 the rifle | 1 | PASS; outside at (-18.6, 17.8, -153.6) | `rifle_cw38_seed1.txt` |
| cw39 the sound | 1 | PASS (red once before on check 4, see above) | `sound_cw39_seed1.txt` |
| cw29 + cw36 restart, thaw, lock, raid | 1 | PASS; 48 charred parts at the first start and after both restarts | `restart_thaw_raid_cw29_cw36_seed1.txt` |
| Sfx unit tests (SfxWorldTests) | - | 3 of 3 passed | `sfx_unit_tests.txt` |

- cw44's gap check now reads: every open cell at gate time is one that opened after the lay and is listed. It is not "no gap anywhere": the nose spot and the cells that read open with him near are outside it.
- The last change after the long chain was the wording of two log lines; cw44 on seed 2 was run again after it (PASS). The other gates ran one compile before that wording change.
- Others' gates that read `Thawed` (owners to rerun, not mine): `Loop/Editor/SiegePlayTools.cs` 218, 307, 313; `Swarm/Editor/SwarmGate.cs` 317, 1347, 1373, 1465, 1477; `Swarm/Editor/SwarmGateFirstRaid.cs` 341, 343, 443; `Swarm/Editor/SwarmGateTwoPlays.cs` 100.

## 12-25 evening, the office's first-ten-minutes bugs on 16c32a84f and the nose gap (the Lead's list)

Weak points first.

- **The nose gap is NOT closed.** Two tries, both dropped by the Lead's rule ("if it shuts his ways or needs a second round, drop it"). Try 1, every nose wedge against every wreck piece at his feet: 10 cells on seed 1, the grid then closed 9 more beside them and his way from the pile to his place was lost. Try 2, only `COL_BERM_Wedge_Nose_Open` against `HULL_Nose`: 7 cells, his way kept (12.1 to 12.2 m), but 1.8 m2 of ground inside the nose then lay behind a narrow gap and 7 new gap cells read beside the closed ones. The rule stays in the code switched off (`CrashWatchRig.NoseOff`). He was held 0 times in 21 walks with it on and in 13 with it off. What would mend it: Art moves the wedge, or the hull's collider at that foot.
- **The first-picture still is from a gate that puts the rifle in his hands (FORCED by cw31).** It proves the fire and the light, not his empty hands. The camera's picture only: no HUD is in it; the gauge's value is printed (felt 26.2).
- **The black screen stays about 7 real s longer** (6.0 to 7.4 s in 4 restarts). The world runs under it: the clock reads 20:01 at the first picture, not 20:00.
- **W after a restart is tested 8 s after the scene came in**, not on the first picture itself (the gate compares the untouched snow first). 0.2 real s.
- **Prompts while dead: only mine are off** (the search line, the ammo case). The HUD's other prompts (core, build, tree, rifle) are drawn by `Hud/World/WorldHud.cs`; one line at the top of its prompt method would switch all off. Not mine.
- **Test keys I and F3 are NOT put behind F12.** They are in `Loop/LoopInventory.cs` 103-104 and `FireScene/WoodFireRig.cs` 338-339, not my files. Asked the Lead for the one-line grant; no answer yet.
- **I edited files once more while my own run was going** (a diagnostic run I thought had ended; it was still in its cw31 part). That run was stopped and thrown away; every result here is from runs after a clean compile.
- Not rerun on this build: cw44 on seeds 2, 3, 7, 13 (the gap code is unchanged with the nose rule off), cw34, cw22, cw38, cw39, cw29 + cw36, cw30, the windowed gates.

### 1. The dark first picture after a death: BUG, mended (my file)

- Cause: the black "Starting again ..." screen went the moment the scene was in. The fire rig was not set up yet, so no fire, a near black world and the gauge on the bare night. It is the same path as Alt+R; Alt+R only looked right when the machine was faster.
- Now the black stays until the world is ready for 20 frames: the world rig ready, the crash and the hull's night laid, the hull fire over 0.5 kW, his body there, the rifle handed out or laid. Longest wait 20 s, then it goes with a "NOT ready" line in the log.
- Proof: `reports/sleeper1/restart_cw31_cw36_seed1.txt` (PASS). At the first picture after a death: hull fire 9.07 kW, felt 26.2. Still: `reports/world/crash-watcher/restart_seed1_1_first_picture_after_a_death.png`.

### 2. Test caption on the screen: BUG, mended from my file

- `FireScene/Night/NightScene.cs` 116 says "(test caption) ..." at every lay. With F12 off my rig now takes any top line that starts with "(test caption)" off in the same frame. Gate: the top line reads '' after the restart, 1 taken off in that world.
- Others of its kind in play code: none found ("test caption" appears only there).

### 3. Search prompt beside the death line: BUG, my part mended

- From the moment he falls the search aims at nothing and no ammo case is in reach (`CrashWatchDeath.Down`). Gate: checked while he lies dead. See the weak point for the HUD's own prompts.

### 4. The word "magazine" in the pack: mended with a stand-in picture

- A 64 px picture drawn in code (a bent box magazine, steel, a brass round on top), given to every pack view only where the HUD's own look has no picture for it. Art's picture replaces it by adding "magazine" to the HUD look's things. I have not looked at it on the pack itself: batch gates draw no HUD.

### 5. Answers, no change

- **"1.0 / 500 kg":** 500 is the default `limitKg` in `Inventory/View/CarrySettings.cs` 32, a balance number, not mine. The text is drawn by `Hud/World/WorldHud.cs` 142 (Coder 6). Hiding the number is a one-line change there.
- **Bare test keys with F12 off, found by reading (not pressed):** I and F3 and H in `Loop/LoopInventory.cs` 103-105; I, F3, H in `FireScene/WoodFireRig.cs` 338-340; Insert and P in `Camp/PlayLog.cs` 73-74; H in `One/OneRig.cs` 180; F3 in `Hold/HoldRig.cs` 576. The terrain's F1 F2 F3 F8, the weather keys and my own panel keys already ask for Alt or F12.
- **The flat panel at (22.5, -154.9):** not known. My first suspect is my own "Watcher gaze landing glow" (a flat quad with no fog, `CrashWatchRig.cs` 1324); the second the "Day edge haze" quads (`Weather/Look/DayLook.cs` 94). I wait for the object's name.
- **Steep ground's look:** the ground shader already shows bare rock by slope (from 36 degrees, full at 46, `LoopTerrainSettings` rockOn, `Core/Shaders/GroundVertexLit.shader`). My reading, not measured: a face only 0.5 m high is smaller than the drawn ground's cells, so its drawn slope stays under 36 degrees. Showing it needs a finer rule in the terrain, no Art.

### Gates on this build (0 exception lines, 0 compile errors)

| gate | seed | result | file |
|---|---|---|---|
| cw31 + cw36 restart (death by itself, Alt+R) | 1 | PASS; black held 7.4 s and 6.8 s; W 0.2 s | `restart_cw31_cw36_seed1.txt` |
| cw44 gaps, W in / S out | 1 | PASS; 22 closed, 13 walks, held 0 (nose rule off) | `gaps_cw44_seed1.txt` |

## 12-25 night, the Lead's rulings on db08a6aed and his list on 4596b995b; the Checker's notes on both

Build: the commit after 4596b995b on survival/sleeper-1. Seed 1. All runs in the editor on the home PC.

### Weak points first

1. **The night gate cw34 on seed 1 FAILS one check on this build** (`night_cw34_seed1.txt`). On one of five wood trips (23:22) he pushed 45 s into the nose pinch at (-22.7, -151.8), "stuck" 13 times, and the probe set him at his place once. The other four trips, the fire, the warmth (lowest 84) and the wood are as before. It is the same pinch the office found on db08a6aed (W stops between COL_BERM_Wedge_Nose_Open and HULL_Nose) and the Lead passed to Art. The last cw34 pass was on db08a6aed; I do not know which change since then sent the way search's way into the pinch. I took back one suspect (loose wood left out of the way search) and it failed the same. A person backs out with S (cw44: held 0). Reported as: a known pinch, now also on a way the search picks. Not mended.
2. **The sound gate cw39 failed one timing check on the last run** (`sound_cw39_seed1.txt`): one pulse file started 0.19 s before its beat, wanted 0.25 (a frame is 0.033 s). The two runs before it on this evening's builds passed the same check (0.245; `sound_cw39_seed1_earlier_run_pass.txt`). The only code change between them is in the restart's first frames. I read it as frame timing under load, not proved. A rerun is in the reruns below.
3. **The drift stand-in is still several humps, not one bank, where closed cells lie apart.** Seed 1: 6 low banks over 9 cells. Cells that touch are joined; cells a metre apart are not. No tall stumps are left (0.75 m high, 3 m wide, the rim sunk 0.3 m). Stills `gaps_seed1_*_day.png`.
4. **Inside the hull the stand-in is dark box struts.** 13 cells on seed 1. No white is left in the hull. They read as boxes, not as wreckage. Still `gaps_seed1_2_..._2000.png`. Art's piece swaps in through one hook (`CrashWatchRig.DriftArt`).
5. **The rifle lies in a crash fire's light, not the hull fire's.** No free place within 9 m of the hull fire with a clear line was found; the place found is 5.4 m from a crash fire, 7.6 m from the hull fire. At 20:00 from his own camera the pale beam and the name "RIFLE" read clearly; the rifle itself on its dark plate is still hard to make out (`rifle_seed1_0b_...png`). The beam's colour is my stand-in: the drop cards' colours are not in this branch.
6. **The first start of a Play has no black screen and no first-picture check.** Not tested (the Checker's note 2). The gate cw38 checks empty hands at the start, some seconds in, and after a restart.
7. **Empty hands on the first picture after a restart is not checked in the restart gate.** That gate has the rifle FORCED into his hands; it now prints "NOT CHECKED" in place of the old "ok" that proved nothing (the Checker's note 3). cw38's point 8 checks it after a forced death: empty hands, nothing drawn on his back.
8. **No gate has a second sleeper thaw** (the Checker). That mend is only read in code.
9. **The words before the load are not seen by a gate.** The code now sends three whole frames with the black and "Starting again ..." before the old scene is taken away. My first try (WaitForEndOfFrame) broke the restart outright in the gates: no restart came, three gates failed. It never left my machine. The mended one passes cw36. Whether the words are really on screen through the frozen 10 to 15 s needs the office's eye. An async load with a moving sign is not tried. I have no built game to time the load in.
10. **The gap grid still reads differently with him near, for two real reasons I did not mend** (see point 8 of the list below).
11. My slips this evening: one build went through a gate chain with a broken restart (above). Runs of earlier builds were stopped part way three times when the build changed; only what is listed under "runs" counts.

### The Lead's rulings and list

1. **Drift look.** Outside: one low rounded bank per run of touching closed cells, wider than tall, ends sunk. Under the wreck's steel: no snow, dark struts in the hull's material. The collision is unchanged (the thin boxes), so cw44 holds as before. Swappable: `DriftArt`.
2. **Rifle at night.** The teal glow is gone. A pale beam 3.2 m high and the name over it, a dark flat plate under it, laid in a fire's light when a free place is found.
3. **The pulse over the ringing.** The raid pulse's volume now goes through the world factor (two lines, Swarm/SwarmSleeper.cs). cw39: the world is silent 1 s and 7.8 s after the blast.
4. **The camp planted its trees twice after a restart.** Cause: my tree-zone clearing removes the first tree, and the camp read "a new first tree" as "a new forest" (LoopRig.NewForest, four callers). Mend at the source: the axe counts its builds (FireScene/WoodAxe.cs) and NewForest asks for a new build (Loop/LoopRig.cs 168). "CAMP planted", stones, lying tree and the frozen dead now print once per start (4 starts, 4 lines each in the restart runs). Nothing else of the camp was found doubling.
5. **Test keys behind F12** (OldHud.Tests; live in the benches where the old HUD is on). I and F3 and H: Loop/LoopInventory.cs 103-105 (Loop's). I, F3, H: FireScene/WoodFireRig.cs 338-340 (FireScene's). Insert and P: Camp/PlayLog.cs 73-74 (Camp's). H: One/OneRig.cs 180 (One's). F3: Hold/HoldRig.cs 576 (Hold's). The night scene's test caption: FireScene/Night/NightScene.cs 116. Only Alt+R, Alt+F5, Alt+F9 are meant to stay; I did not search every file for other bare keys.
   **The two HUD lines** (Hud/World/WorldHud.cs, Coder 6's, by the Lead's word): no prompt while he lies dead; the pack's weight reads "1.0 kg", the "/ 500 kg" only with F12.
   **The black screen.** It now also waits for the fire beside him (the Checker's note 1): 22.7 kW at the first picture, hull fire 9.08 kW. "Starting again ..." is drawn before the load starts; the death line is bold, white, larger and on the top layer.
6. **The gap grid that changes with where he stands: the cause is found, by a cell-by-cell compare** (`GridSnap` at the lay, `GridDiff` at the gate's second reading; the gate prints it). Three causes. (a) The patrol's machines: their hit boxes and eyes were read as walls when they stood near the hull (60 cells on seed 1). Mended: they are left out. Seed 1 now differs by 1 gap cell with him near, was 7. (b) The terrain's edge rocks (edge_rock under Terrain1b) exist only near him: 121 cells on seed 2. Not mended: they are real, and they are not there when the rule is laid. (c) Loose wood he moves, and standing height changing by up to 0.21 m at 27 cells near him (the snow under him). Not mended. So the rule is still laid on a world that is not yet whole near the hull. The mend would be to lay it again when he first comes near; that was tried once before with the old collider and shut his way, so I did not do it unasked.
7. **The panel near (22.5, -154.9)**: dropped, Coder 2's. **The nose gap rule**: off, with Art.

### The Checker's notes

- db08a6aed 1, 2: the walks now set him down 1.5 to 2.5 m from each place itself, on two opposite sides where his body has room, and print a place walked from one side or not at all. Seed 1: 14 walks, 0 one-sided, 0 not walked, held 0. Seed 2: 14 walks, held 0 (the run before the restart-words change).
- 3: cw22's 150 kg is the gate's own rule set from outside, not the game's limit; the gate now says so.
- 4: the old words "in the hull" about the rifle are gone from the gates.
- 5: above, weak point 8.
- 4596b995b 6: the whole wait after a death, from the death line to a ready world, was 26.4 s in that build's run; this page gave only the extra black. This build: 3 s line, the load, then 5.9 s black more. 7: the result file reads 20:02; two of the four restarts were in local logs only. This build's file has both restarts of one run.

### Files that are not mine, changed by the Lead's word

Loop/LoopInventory.cs, Loop/LoopRig.cs (Loop). FireScene/WoodFireRig.cs, FireScene/WoodAxe.cs, FireScene/Night/NightScene.cs (FireScene). Camp/PlayLog.cs (Camp). One/OneRig.cs (One). Hold/HoldRig.cs (Hold). Hud/World/WorldHud.cs (Coder 6). Swarm/SwarmSleeper.cs (Swarm). No balance number is changed.

### Runs on this build (seed 1, 0 exception lines in each)

- cw31 + cw36 restart: PASS, 2 restarts (`restart_cw31_cw36_seed1.txt`).
- cw38 rifle: PASS (`rifle_cw38_seed1.txt`).
- cw44 gaps: PASS, on the build one change earlier (the restart's first frames) (`gaps_cw44_seed1.txt`).
- cw22 finds: PASS, same earlier build (`finds_cw22_seed1.txt`).
- cw39 sound: 1 FAILED (weak point 2). cw34 night: 1 FAILED (weak point 1).
- Still running when this was written: cw44 on seeds 2, 3, 7, 13, cw34 on seed 2, cw29 + cw36, cw30, the Sfx unit tests. Not run: cw34 on seeds 3, 7, 13, any windowed run.

### Waiting, not taken in

Coder 5's hull camera a880f94e0 (survival/hull-cam-1), passed by the Checker; it is not on the Lead's take-in list, so it waits for his word. Coder 2's e383e694a, Coder 5's axe, Coder 6's climb: none has said ready to me yet.

## 12-25 late night, the Lead's whole list on 498873ce1: four take-ins, the office's bugs, the nose swap

Build: the commit that adds this section, on survival/sleeper-1. All runs in batch on the home PC. Logs named in brackets are in GrandEngine/Logs; the txt files are in this folder.

### Weak points first

1. **The nose swap moved his hull place, his fire and the pile by more than 0.3 m on seeds 1, 2 and 3.** Old models against new (`gaps_cw44_seedN_old_nose_models.txt` against `gaps_cw44_seedN.txt`):

   | seed | hull place old -> new | moved | fire moved | pile moved |
   |---|---|---|---|---|
   | 1 | (-23.35, -157.81) -> (-23.34, -154.06) | 3.8 m | 3.6 m | 2.8 m |
   | 2 | (25.14, -127.68) -> (39.39, -104.32) | 27.4 m | 29.2 m | 40.6 m |
   | 3 | (39.26, -102.23) -> (37.00, -103.22) | 2.5 m | 3.1 m | 5.4 m |
   | 7 | (47.48, -131.58) -> (47.48, -131.59) | 0.01 m | 0.0 m | 0.0 m |

   Seed 2 is a different place altogether. I did not find out why it chose another floor. No still of the three places was made on the old models.
2. **Seed 7: the new nose plus the gap rule shut his only way from the pile to his hull place.** A bug, found by cw44 and cw34 (`gaps_cw44_seed7_before_the_mend.txt`; stuck 64 times in cw34). With the rule off the way exists, 16.3 m (`gaps_cw44_seed7_rule_off.txt`). Mended in the rule: a round of snow that shuts the way from the pile is taken back and relaid cell by cell, and a cell that shuts it stays open. Seed 7 now: 8 cells left open round (44.1, -133.2), the way is 21.3 m, cw34 PASS, stuck 2 times. **Left over: his way in on seed 7 is 0.78 m wide at (43.0, -133.5), and cw44 still fails its "no ground behind a narrow gap" check there (8.3 m2, his hull place).** That is the price of the mend. A fact for the Lead.
3. **Seed 2 fails the same cw44 check**: 1.8 m2 round (40.4, -113.9) behind a gap of 0.5 to 1.0 m, his body gets in, held 0 times in 6 walks. The rule is laid once per life at the lift with him about 41 m away; the edge rocks near the hull are not there yet, so the gap is not seen. Laying once per life was the order; this is what it costs.
4. **The walk gate cw30 was NOT run on this build.** Its three runs tonight were in batch, where the cursor cannot lock, so his view never turned ("after the gate's click: cursor None, taken False, batch True"; `walk_cw30_seed1_batch_invalid.txt`). They prove nothing either way. The run that passed at noon was windowed. A windowed run needs the screen; not done tonight.
5. **The full-white words and "No cameras rendering" are not proved by me.** Screen pictures of the game's words are not written in batch. The code changes are in (below). The office's windowed run must show it.
6. **cw39 failed one run of three before the last change** (`sound_cw39_seed1_failed_run_8fps.txt`): two pulse starts 0.20 and 0.09 s early, the breath 2.77 s for 3.02. That run drew about 8 frames a second (a pulse playing in 133 frames over 16 s; 746 in a passing run). Starts are decided once a frame, so they slip by a frame. Not mended; the mend would be starts on the sound clock in Swarm/SwarmSleeper.cs. Runs on this build: 1, PASS.
7. **In-hull cells with a collider and no picture (the Lead asked for the cells).** Seed 1, 12 cells: (-25.50, -161.75) (-25.75, -161.50) (-25.50, -161.50) (-25.25, -161.25) (-25.00, -161.25) (-25.25, -161.00) (-23.50, -159.50) (-23.25, -159.50) (-25.75, -159.25) (-25.50, -159.25) (-25.50, -159.00) (-25.25, -158.25). Seed 2: 17. Seed 3: 13 to 15. Seed 7: 17. Seed 13: 9. Each list is in the "CW drift look" line of that seed's gaps file. These are walls he cannot see until Art's piece is on the hook.
8. **The rifle beam is raised on seed 1, my choice.** From the wake spot the ground hid the 3.2 m beam. It now rises in 0.5 m steps until its upper part is in a clear line from his camera at the lift: 8.2 m on seed 1, 3.2 m as laid on seeds 2 and 3. It also widens with distance past 8 m. In the stills it is a thin pale line; small, not strong. The beam's material is still asked for by shader name (Sprites/Default): a BUILD-1 matter for Coder 2.
9. **The two 20:00 stills at the plate places are almost black.** They show no white plate, and little else.
10. **The first-start black waits for a fire within 8 m of him.** A gate that moved him during the black held it the whole 90 s. Keys during the black are not shut off; a player who walks off in the black would get the same. Not checked further.
11. **"Q let go" is changed in code only** (FireScene/WoodFireRig.cs:382). No still: no gate takes the felled trunk. The only other "F lets go" is the rope (Loop/LoopHaul.cs:254), which is right.
12. The Checker's stop on seed 2 at (29.5, -124.8) was not looked at: his hull place on seed 2 is elsewhere now.

### What is in

- **Take-ins**, each merged without a conflict: hull camera a880f94e0; snow plate 4ba53a4e1; Art's ART-NOSE-2 v05 over the game's two crash files; the axe 18079f1c6. What each could break: the camera in the hull and under roofs; footprints and the print sheets; the hull's walls, floor and every place picked from it (weak points 1, 2); the axe's reach (my cw16 and cw17 pieces moved in to 0.35 m; `collect_cw16_cw17_seed1.txt`, 8 of 8 cut).
- **Death line and "Starting again ..."**: the GUI depth is set before the Repaint return in both.
- **First start**: black from the first hook on the menu Play path, until the world is ready; nothing in his hands at the first picture (cw38: hands empty, fire beside him about 22 kW). The gates set Play on later, so the very first frames are not gate-proved.
- **One black camera** through the load on the restart and the first start; it goes with the black.
- **Nothing is drawn inside the hull.** Outside banks stay.
- **Gap rule once per life**, at the lift; never when he comes near. Two early lays remain behind the black.
- **cw39 reads the pulse sources themselves**: a pulse played in 746 frames after the blast, 414 of them with the world factor under 0.5, never louder than the factor.
- **cw34 with the new nose**: seeds 1, 2, 3, 13 PASS with stuck 0; seed 7 PASS with stuck 2 after the mend. Seed 1 no longer sticks at the nose.

### The Checker's notes on 498873ce1

1 done (above). 2: the 57.7 s load was in the slow run; this page said 10 to 15 s and that was a normal run only. 3: the comment no longer blames loose wood for the pinch. 4, 5: each file below names its build. 6: seed 2 open cells, weak point 3. 7: the rifle's spot is dark on seed 1; "in the light of a crash fire" was wrong for that seed. 8: the words and the still's name are changed. 9: nothing changed there.

### Runs

| gate | seed | result | build | file |
|---|---|---|---|---|
| cw44 | 1, 3, 13 | PASS | this | `gaps_cw44_seedN.txt` |
| cw44 | 2 | 1 FAILED (weak point 3) | this | `gaps_cw44_seed2.txt` |
| cw44 | 7 | 1 FAILED (weak point 2) | this | `gaps_cw44_seed7.txt` |
| cw34 | 1, 7 | PASS | this | `night_cw34_seedN.txt` |
| cw34 | 2, 3, 13 | PASS | before the seed 7 mend | (z_34_N) |
| cw38 | 1 | PASS | this | `rifle_cw38_seed1.txt` |
| cw38 | 2, 3 | PASS | before the seed 7 mend | `rifle_cw38_seedN.txt` |
| cw31 + cw36 | 1 | PASS, 2 restarts | this | `restart_cw31_cw36_seed1.txt` |
| cw39 | 1 | PASS (1 of 3 failed earlier, weak point 6) | this | `sound_cw39_seed1.txt` |
| cw16 + cw17 | 1 | done, 0 exception lines | this | `collect_cw16_cw17_seed1.txt` |
| cw22, cw29 + cw36, Sfx tests 3 of 3 | 1 | PASS | before the seed 7 mend | (z_22, z_2936) |
| cw30 | 1 | NOT RUN validly (weak point 4) | | |

Files not mine, changed by the Lead's word: FireScene/WoodFireRig.cs line 382; Swarm/SwarmSleeper.cs (one read-only value for the gate).

## 12-26, the Lead's rulings on 55bfdd8e6, the Checker's send-back and the office's retest 4

Weak points first.

1. **Seed 7, the way in from the pile: the night bot still sticks there.** cw34 seed 7 fails one check: stuck 14 times (16 in the run before), the probe put him at his place once. The places are all on one line, (43.4 to 46.1, -133.2), between Art's bank COL_BERM_Wedge_Nose_Open and the rule's snow. The gap gate passes there: a body 1.0 m wide gets through on the grid, the narrowest place on the way reads 0.90 m, 5 walks with W, held 0. He was never held in the gate's sense (S always freed him). Not mended. With the pushed build the same gate passed with 2 sticks, so this is not better than before.
2. **The old-against-new proof on seed 1 does not show the mend.** The office's cw43 is a windowed test (W and the mouse) on office/first-ten; it is not in this branch and I may not run windowed. I ran my own batch walks instead: cw44 with a pile branch carried (`-cwLath`, FORCED), 14 walks at the four reported spots. Held 0 with Art's new nose and held 0 with the old nose. So my walks do not repeat the office's hold, and prove nothing about the mend. The office's cw43 on both models is still the proof.
3. **The black start scene is not seen in a window.** A Play with the crash switch on now starts in an empty scene (`CrashWatch/CwBlackStart.unity`), draws 3 frames of black with the words, then loads the world's scene the way a restart does. In batch: "3 frames of black were drawn, then the world's scene came in after 12 to 17 s". Whether the editor window shows black for those seconds, and no "No cameras rendering", only a windowed run can say. Editor only; a build is not changed. Off with `-cwNoBlackStart`.
4. **The scar's bands are saw-toothed.** The flat black shape of Coder 2's build stills is the model's burn scar (SCORCH_Strip, SCORCH_Gouge), drawn as one black cut-out. It now goes from char in the middle to soot at the edge in four bands of its own 1 m faces. The band edges are jagged teeth. A stand-in. Still: `reports/world/crash-watcher/rifle_seed1_9_mouth_a_day.png`.
5. **The beam on seed 2 is still lost in the fire glow from the wake spot.** A ridge hides all but its top, and the top stands right behind the hull fire's flames, which wash it to a pale orange tip. The raised beam now keeps its top wide and bright; it did not help there. Seeds 1 and 3 read as teal at once. Stills: `rifle_seed{1,2,3}_0a_the_beam_from_the_wake_spot.png` (the clock is the start's own 20:00). Also: no still of mine shows the word RIFLE beside the beam (the gate's stills are taken too far or from above); the office's window has to confirm the F is clear.
6. **A shared file changed outside my grants:** `FireScene/WoodFireRig.cs`, Keys(): one line and one static (`KeysOff`). The wood's keys are dead while he lies dead and while the black is up. Not Cull().
7. **One run of the thaw-and-raid restart gate failed, the next passed.** In the failed run he lay 1.15 m from where he fell 2 s after dying at the end of the raid (the machines moved the body). `thaw_raid_cw29_cw36_seed1_failed_run.txt`.
8. Not in this push: hull camera round 2 (6cdc88a51) and axe round 3 (13658d52a). I took a880f94e0 and 18079f1c6. The Checker asked the Lead; I wait for the word.
9. Not mine to mend: the prompt "F take kindling, dry" while a tree is dragged (WorldHud.cs:317, the office).
10. The film `reports/sleeper1/clips/raid_sound_last_20s_blast_silence_seed1.mp4` is in the branch's history at c23b52a16 and out of the tree since 55bfdd8e6. The branch is not rewritten (the Lead). sleeper-1 goes to main as one squashed commit, so the film never reaches main.

### The rulings

| # | Ruling | What was done | Proof |
|---|---|---|---|
| 10 | Keys dead in the first-start black | The walker's input script is off and his move is zero until the black lifts; the wood's keys too | cw38 check 0, seeds 1, 2, 3: W held from the gate's first frame (not the Play's first frame), he moved 0.00 m; the black stayed 32 to 46 s in batch, never 90 |
| 7 | No invisible walls | Every closed cell under the wreck's steel has a dark leaning strut again | "cells with a collider and no picture: 0" on seeds 1, 2, 3, 7, 13 |
| 3 | Seed 2 pocket | The rule's grid and the gate's read the same cells far and near; they measured differently. The rule now fills wide ground behind a gap under 1.0 m (the gate's own measure, the gate's own grid), at the life's last reading | cw44 PASS on seeds 1, 2, 3, 7, 13; seed 2: 29 cells filled |
| 1 | Seed 2 place jumped 27 m | Cause: the pick tries the nose first and falls back to the other hull parts when the nose has no floor. The old nose had none on seed 2 (HULL_Mid, 33 cm); Art's nose has (HULL_Nose, 43 cm). Now all five seeds sit in the nose. Not a shaky pick. Not changed | Stills `place_seed{1,2,3,7,13}_{1,2,3}_*_{day,2000}.png`; `oldnose_place_seed1_*` for seed 1 with the old models |
| 2 | Seed 7 way in | The way is kept for a body 1.0 m wide where one exists (9 of the round's 12 cells left open) | cw44 seed 7 PASS; the night bot: see weak point 1 |
| 8 | Beam | The ammo boxes' teal, four times as thick, a soft wider line round it and a soft round glow at its foot, a slow pulse (2.6 s). All on Sprites/Default, no keyword, no emission. The word RIFLE stands beside it | The stills above; `rifle_seed1_9_mouth_a_day.png` |
| 6 | cw39 at 8 fps | The sound gate runs on a fixed step of 1/30 s | 4 runs, 4 PASS |
| 9 | The mp4 | Weak point 10 | |
| + | Black plate | Weak point 4 | |
| + | Black camera from the first frame | Weak point 3 | |
| + | Word clear of the beam | The word stands on his right of the beam's glow | The stills |

### The Checker's notes on 55bfdd8e6

- 3: seed 2 with Art's nose, not said on the page before: wake spot to hull place 18.3 -> 41.3 m, gap cells 50 -> 206, banks 12 -> 36.
- 4: the "no 89 degree limit" order: the slope limit is not raised; nothing in this push touches it.
- 6: the seed 7 mend guards the way pile -> hull place only, not wake spot -> hull place. Still so.
- 7: the pulse frames 746 / 414 were from z_39a; the file named said 1162 / 836. My fault in the page.
- 8: all cw30 batch logs end on the gate's own exception (camera destroyed, CwProbeWalk.cs:165) besides the cursor. The page named only the cursor.
- 9: the old-nose run on seed 3 failed one check. Not said before.
- DriftArt hook (ART-DRIFT-2): the hull's cells are now listed before Art's hook is called. `HullPlugCells` holds every closed cell under the steel again; the count of cells without a picture is its own number.

### The office's retest 4

- "Starting ..." is full white now (the skin's label colour was 230).
- The gate's exception after a restart (CwProbeWalk.cs:353): the walk gate stops with a FAIL line when the world started over under it.
- A dead man took a tree: the wood's keys are dead from the moment he falls.

### Runs on this build (batch, home PC)

| Gate | Seeds | Result |
|---|---|---|
| cw44 gaps | 1, 2, 3, 7, 13 | PASS, held 0 |
| cw44 with a branch carried | 1 (new nose, old nose) | PASS, held 0 both |
| cw34 night | 1, 2, 3, 13 | PASS, stuck 0 on the trips |
| cw34 night | 7 | 1 FAILED (weak point 1) |
| cw38 rifle | 1, 2, 3 | PASS |
| cw31 + cw36 restart | 1 | PASS, 2 restarts; the black after a restart 8.2 s |
| cw29 + cw36 thaw and raid | 1 | PASS (one run before failed, weak point 7) |
| cw22 finds | 1 | PASS |
| cw39 sound | 1 | PASS, 4 of 4 |
| cw16 + cw17 collecting | 1 | done, no exception |
| cw30 walk | - | not run: windowed only, the office's |

The black after a restart: filling the pockets at every reading made it about twice as long (seed 2: 10 s -> 22 s, and the gate's "ready" check failed once). The fill now runs at the life's last reading only: seed 2 12.8 s, seed 1 8.2 s.

## 12-26 late: the four blockers on fbb1c412a, the two merges (the full round follows)

Weak points first.

- The rifle gate (cw38) failed on seeds 2 and 3 in this round, on time only. Five Unity editors ran on the PC; one frame took up to 1.4 s. Seed 2: the first-start black stayed 92.7 s, every part read ready, but 20 ready frames were not held before the 90 s limit. Seed 3: the black stayed 74.2 s and my gate's own limit is 60 s; he moved 0.00 m and the world was ready. Seed 1 passed. I rerun both when the PC is quieter. It is a bug to name: on a very slow PC the black can lift as "not ready".
- Seed 2's beam: it is teal and bright, but in the wake-spot still only its upper part shows, at the top edge of the frame above the ridge. Seeds 1 and 3 read as a tall teal column at once. The Lead judges seed 2.
- The mouse turn cannot be proven in batch (no cursor lock). The mouse's move, wheel and buttons are zeroed at the same place as the keys; the window must show it.
- Seed 7 at night: not held. S backs him out 5.8 m; the bot sidesteps and gets through. But W straight through the tightest place (45.7, -133.0) does not pass (0.2 m in 6 s), and it is worse than on 55bfdd8e6 (2 sticks then, 14 now). My last page said "not better"; the Checker is right, it is worse.
- The body 1.15 m from where he fell (one run of the thaw-raid gate): the log shows no cause. "The machines moved it" was my guess, not shown.
- Coder 5 reports four reds on the bare tip fbb1c412a (padcarry gate, sleeper gate's rifle lines, a 52 m fall after the trail gate's own load, the camera probe's stale places) and that the axe hurts no enemy in the crash world (CrashWatchPatrol turns the gun rig off). I answered the three I know (rifle now lies at the hull's mouth; wait for the lift before placing him; read the places live). Padcarry and the axe are not looked into.

The blockers.

1. Walking and looking in the black: mended. After a death and after Alt+R, with W, F, 1, 2, 3, Space, Q, C, E, Tab, the left mouse button and the mouse moving held: he stood 0.00 m from where he stood after the first start, the camera turned 0.00 degrees. Seeds 1, 2, 3 PASS (final_cw36_seed1..3.txt).
2. The beam: stands 14 m as the black lifts, drawn after the fire's glow, top kept wide. Stills rifle_seed{1,2,3}_0a_the_beam_from_the_wake_spot.png. See the weak point on seed 2.
3. The false take prompt while he drags a tree: gone (WorldHud.cs:317, the one condition, by the Lead's grant).
4. Input dead while dead: one switch, CrashWatchRestart.KeysDead. It is true from the frame his body starts to die (ColdBody.Dying), through the death line and every black, until ready. Only Alt, R, F5, F9 pass. It is done in the input system's event: the event's own state is rewritten before the game reads it. (Marking the event "handled" was tried first; in this input system that no longer hides the state, and F, 1, 2, 3 came through.) Proof, seeds 1 to 3: 2 s after the fall, all those keys held from its first frame, the pack and hands read the same as before the fall, and the game read a key down in 0 frames.

Other changes.

- CrashWatch's asmdef now allows unsafe code (the event's bytes are written in place).
- HoldMaxS 20 -> 45 s: the longest the restart black waits. A timing number, not balance.
- WoodFireRig.KeysOff is taken out again; the file is as before for this. The switch covers the pack and gun keys too (the Checker's note 4).
- reports/hud1/legs_before*: Coder 6's "before" readings, swept in by my add; out of the tree again, left on disk.
- The Checker's note 6: rifle_seed1_9_mouth_a_day.png does show RIFLE beside the beam. My page was wrong.
- Merges, each its own commit: 809d9662a = hull camera round 2 (6cdc88a51), 27bf719d1 = axe round 3 (13658d52a). These are the commits the Checker passed, not Coder 5's rebased tips (13a6185e2, f72687bc9), which reached me after. Axe round 4 and the trail gate have no Checker pass known to me and are out.
- Coder 6's d0b677cf0 is not in (waits for the Lead's word).

Runs on this code so far: cw36 seeds 1, 2, 3 PASS; cw38 seed 1 PASS, seeds 2 and 3 failed on time as above; cw44 seed 1 PASS. Owed, running now in one round: cw44 and cw34 on seeds 1, 2, 3, 7, 13, cw22, cw39, cw16+17, the thaw-raid restart gate five times on seeds 1 to 3.

## 12-26 night: the Lead's rulings and the Checker's send-back on 3427b01ba

Weak points first.

- The full round on this code is not finished. Done and PASS: the restart gate (cw36) and the rifle gate (cw38) on seeds 1, 2, 3; cw44 seed 1. Still running: cw44 + cw34 on seeds 2, 3, 7, 13 (cw34 seed 1 too), cw19, cw22, cw39, cw16+17, the thaw-raid restart gate five times on seeds 1 to 3.
- My last page left out that seed 2's RESTART lifted as "not ready" (hull night not laid, hull fire 0.00 kW, the rifle's parts drawn on him with no rifle). The Checker found it. "Every part read ready" was true of the first start only.
- The false take prompt while he drags a tree has no batch proof. It is on the Office's window list.
- The axe proof is FORCED in two places: the gate asks for the swing (LoopCraft.GateChop stands in for the left mouse, which needs a locked cursor) and turns the camera to the machine. The swing, its hit moment and the hit are the game's own.
- Seed 2's beam: no mend. A taller column does not help, the frame's top edge already cuts it. The wake camera a few degrees up would; not done, the Lead's to say.
- Alt+F5 saves while he falls (the Office saw it). What a load of that save gives is not tested by me.
- Padcarry gate: Coder 5 says the red is not from this tip (the gate's pick of the log's end flips run to run; the axe is silent beyond about 0.8 m from his feet). The Lead's to rule.

What changed.

1. The black never lifts as "not ready" (the Lead). Past the limit (first start 90 s, restart 45 s) it stays black and waits, said once in the log. Alt+R stays live. The gates' own waits are longer now, and the rifle gate's 60 s limit on the first-start black is gone.
2. The axe hurts machines in the crash world (the Lead: a bug, my file). With the axe in hand the rifle's script is off here, and the axe's hit on a machine lived in that script. CrashWatchPatrol now asks for the hit itself, with the gun's own reach, cone and axe damage (no new numbers), before the wood rule. Proof, seed 1: one small machine 1.8 m off, one swing, its health 20 -> 0 (final_cw19_seed1_axe.txt). The CrashWatch asmdef now references Dig2.
3. R, F5, F9 are live only WITH Alt while he is dead (the Checker: R alone reloads the rifle).
4. Keys down BEFORE the fall (the Checker): the gate walks him with W and R down, kills him, the keys stay down. Seeds 1 to 3: pack and hands unchanged 2 s after, key read down in 0 frames. The dead keys in the gate are now W, R, F5, F9 (no Alt), F, 1, 2, 3, Space, Q, C, E, Tab, the left mouse and the mouse moving.
5. Seed 7 at (45.7, -133.0): not a bug. Where W does not move him he pushes into the hull's own wall: 'CrashSite_v02/HULL_Nose' 0.11 m ahead, its face 71 degrees. The still is filled by the dark hull panel (gaps_seed7_3_where_w_does_not_move_him_1.png). By hand: W with A moves him 5.5 m, W with D 9.9 m. The night bot's 14 sticks are its route; not changed.
6. Hull camera round 2 is OUT (the Lead, after the Checker's send-back): revert b12c5e765 of merge 809d9662a, its own commit.
7. Axe round 4 (0f1b95144) is in as merge fa647477d. Round 3 was in already by other hashes, so six files conflicted; they are taken as Coder 5 has them (mine were round 3 unchanged). The trail gate (11a00edb4) is in as merge fcde25bb2.

Runs on this code (seeds 1, 2, 3): cw36 PASS, PASS, PASS; cw38 PASS, PASS, PASS. Files: final_cw36_seed1..3.txt, final_cw38_seed1..3.txt.

## 12-26 last: the full round on 3c907c0f7, the rifle prompt, six mends (one push)

Weak points first.

- Not proved by a run of mine: the real cursor lock (a batch run has no cursor; the gate proves only that the lock is asked for, and the log says "it reads None"). If the Editor refuses a lock without a click into the Game view, that one click is for the Editor only. The office proves it in a window.
- Not proved by a run of mine: mend 4 with far wood under the crosshair (the gate reads the hook only), and mend 5 (no dive is staged). The office showed the fault of mend 4 on 3c907c0f7, 3 of 3, with the rifle still lying.
- Mend 4, one frame: when the gun's script goes off it clears its own answer and mine takes over the next frame. A swing in that frame could still be refused.
- The axe gate on seed 3 is red (2 lines): the machine the gate called in stayed 17.4 m off for 60 s, so no swing could land. Seeds 1 and 2 pass. Why it did not come is not looked at.
- Night gate, seed 7: red as before (the bot stuck 11 times at the hull wall, put at his place once). Accepted by the Lead as not a bug.
- The word RIFLE stands over the lying rifle (my line) beside the F prompt. The Lead's pick.
- The load writes no health or warmth: after Alt+F9 he keeps what he had. A fact, not judged.

### The full round on 3c907c0f7 (files final_*)

37 runs, 2 red.
- Restart (cw36) seeds 1, 2, 3 PASS. Rifle (cw38) seeds 1, 2, 3 PASS. Seed 3's first black once stayed 95.1 s and lifted ready.
- Gaps and walks (cw44): seeds 1, 3, 7, 13 PASS; seed 2 RED: one gap cell left open at (41.3, -112.0) (235 closed, 1 left). He was not held (5 walks). A bug of mine since 3427b01ba: the pockets were filled at the last reading only, and their snow made a new gap cell with no reading after it. On fbb1c412a it was 236 closed, 0 left. Mend 6.
- Night (cw34): seeds 1, 2, 3, 13 PASS; seed 7 red as above.
- Finds and axe (cw19) seed 1 PASS. This axe run and final_cw19_seed1_axe.txt in 3c907c0f7 were made on the working tree before 0a146ddc0; the axe code did not change after.
- cw22 PASS, sound (cw39) PASS, cw16+17 done, thaw-raid-death-restart (cw29+cw36) 15 of 15 on seeds 1 to 3.

### The commits after 3c907c0f7, each its own

- 7e0ea244c: merge of Coder 6's 82b3feb19 (the F prompt at the rifle, drawn when F would take it). The Checker passed it. I wrote nothing in WorldHud.cs.
- a29764709, mend 1: Alt+R while the restart's black waits for the world starts the restart over.
- c318205a3, mend 2: when no hull spot has room, the hull night is given up, the black lifts, and he plays from where he wakes with the rifle in his hands. The patrol's and the search's waits also end.
- 3f86df650, mend 3: as the black lifts the cursor lock is asked for again: after a death or Alt+R if it was locked as he fell or the key was pressed; at the first start if the game has focus. Never with the test panel open. Esc frees it as before. No clicks in the black are counted.
- c4e870d08, mend 4: with the gun's script off, a machine in the axe's arc is named to the dig rig, so "wood too far" does not refuse the swing.
- 6476046e8, mend 5: an axe strike on a machine that comes due while he dives or is down is swallowed, as the gun's script does. Before, his own hit landed in the dive, in his favour.
- 891d1b5a7, mend 6: the gap rounds run once more after the pockets are filled.
- f08fc003f and the last commit: gate checks only (CrashWatch/Editor) and these files.

Files not mine touched: none. CrashWatch/Editor's asmdef now also names GE.Survival.Dig2 (the gate reads the dig rig's hook).

### The gates on the mends (files mends_*)

- Restart (cw36) seeds 1, 2, 3 PASS, with: Alt+R pressed again in the first frames of the restart's black starts it over (1 time, 2 scene loads); the lock read at the fall and asked for at the lift; with the cursor free at Alt+R it is left free. The first run was red on seeds 1 and 2 by the gate's own fault: it pressed 1 s after the scene came in, and in batch the black had lifted by then (files *_first_run_red).
- Rifle (cw38) seeds 1, 2, 3 PASS, with: in the frame before the tap the HUD's words hold "F" and "take the rifle"; 0.5 s after they are gone. Read from the HUD's text parts. Seed 3's first run was red by the gate's staging: the F hold took 4 of 5 magazines, and the box's own top-up then gave him its last one in the "empty pack" step, as the game's rule says. The gate now empties the box for that step (FORCED) and puts it back.
- Axe (cw19): seeds 1 and 2 PASS, with the hook of mend 4 answering true while the machine stood in the arc. Seed 3 red as above.
- Gaps (cw44): seeds 1, 2, 3, 7, 13 PASS. Seed 2: 0 left.
- No hull spot (-cw38 -cwNoHull), seeds 1 and 2 PASS: the black lifts ready, the hull night given up, the rifle in his hands, W walks him 5 m, Alt+R lifts again. FORCED by CrashWatchRig.ProbeNoHullSpot (static, off by default). Only the gate's command line sets it; there is no key or panel. A tester sets it with one line in its own test code before Play.
- The save made during the fall (-cw38 -cwFallSave, seed 1) PASS, not a bug: Alt+F5 0.5 s into the fall writes a save; Alt+F9 after he wakes and after a fresh start puts him where he fell, alive, no line, no black, and he walks. In case 1 the gate had walked him into the start fire before the kill: after each load he stood in it and burned 10 a second (100 to 66 in 3 s; falls counted 0). In case 2, saved away from the fire: 100 for 3 s. The office's window agrees (17 of 17 loads lose nothing).

### The Checker's notes on b9b50e217 (PASS WITH NOTES), and the axe trace on seed 3

- Note 1, a small bug, open (waits for the Lead's word, no code changed): after Alt+R in the FIRST start's black the lock is not asked for at the lift. The lock is read only when the keys go dead and not in the first start; there they are dead already. One left click cures it.
- Note 2: no gate presses Alt+R in the first start's black. No result file holds "a restart took the black over". That path of mend 1 is read, not run.
- Note 3: Alt+R while he plays with a locked mouse is not run either. The gate runs Alt+R with the cursor free (left free) and a death with the lock FORCED on.
- Note 4, open (waits for the Lead's word): mend 5 swallows a strike in a dive only with a machine in the arc. A wood strike already under way still lands. The gun's script swallows all.
- Note 5: the axe gate's two red lines on seed 3 said nothing about mends 4 and 5, since the machine never came near. Traced after: the machine was not stuck. It appears 80.7 m from him at (81.9, -162.1) and walks in at 1.6 to 1.9 m/s without a stop (65 m at 10 s, 50 at 20, 39 at 30, 25 at 40, 7 at 50), round HULL_Mid, to 1.8 m; the swing lands, its health 20 to 0. The gate had waited 60 s only. It now waits up to 150 s and logs the walk. Seed 3 then passes, both lines. There was no earlier seed 3 axe run to compare with.
- Note 6: the long first blacks. The page named one (95.1 s). The mends_* files hold five of 15 first or restart blacks over 90 s, the longest 111.8 s. All lifted ready. In batch; the office times it in a window.

### The Lead's rulings on the notes, and the five reruns on the mends (927b9fd23, files rerun_*)

The Lead 12-26: notes 1 and 4 are mended in one follow-up commit after this push, with its own gates, as its own merge. Note 6 stays as a fact.

927b9fd23 is b9b50e217 plus the axe gate's longer wait (CrashWatch/Editor only). No game code differs.

- Axe (cw19) seed 3: PASS. The swing landed on 1 machine.
- Night (cw34) seeds 1, 2, 3, 13: PASS. Seed 7: RED, one line: "the probe never had to put him at his place (helped 1, put back 0)". This is the bot at the hull wall, accepted as not a bug. Nothing else is red there: 4 laths fetched, 4 of 4 on the fire, feeds missed 0, lowest health 77, not dead.
- cw22 seed 1: PASS. Sound (cw39) seed 1: PASS. cw16+17 seed 1: readings only, done, exit 0.
- Thaw, raid, death, restart (cw29 + cw36), five times on seeds 1, 2, 3: 13 of 15 PASS. Two red, both in slow runs while other Unity runs worked on this PC:
  - Seed 1 run 2, 4 red lines, the gate's timing: a frame after the death was so long that the restart began 3.9 s after the line (set: 3). The gate's checks "2 s after the fall" ran after the new world was in, so they read the new world (he "lies 26.06 m from where he fell"). All checks after the restart pass. Not a bug of the game.
  - Seed 3 run 4, 2 red lines: after the second death the restart began at 3.0 s, and the scene came in after 619.9 s. The gate's wait had run out. The same step took 13 to 77 s in the other 29 restarts of this round. In that run the terrain took 27 to 34 s to make (9 to 10 s in the quiet runs) and the items rig's slowest cell took 19 s on its worker. Two Unity runs of other coders started at 21:49 and 21:52, inside that load. NOT PROVED that the PC's load is the whole of the ten minutes; the log has no clock times inside the load. Seed 3's next run (run 5) passed with 26.0 s and 13.8 s.
- My batch Unity hung once in its own shutdown, after cw16+17 had written its result and "exit 0" (the editor's licence lines were the last in the log). The round stood still from 15:05 to 19:58 until I stopped that process. The editor, not the game.

First and restart blacks in this round (batch): 61 read. Over 90 s: 106.1, 119.9, 131.0 and 179.5 s, all first starts, all in the slow runs. Two are over 120 s (131.0 s seed 1 run 2; 179.5 s seed 3 run 1). All lifted ready. The restart blacks: 9.0 to 57.2 s after the scene was in.

### The push, and the Checker's notes on 321f8f238 (PASS WITH NOTES)

survival/sleeper-1 on origin is 321f8f238 since 12-26 night. This is the play commit.

The Checker's notes, answered:

- Note 2: in seed 3 run 4 (the 619.9 s load) the second fresh start was NOT checked at all. 57 checks passed there, against 78 in a green run. The gate's wait ran out before the scene was in, and it ended.
- Note 3: one of that run's two red lines came BEFORE the restart: he lay 0.94 m from where he fell, and the gate allows 0.5. In the other deaths read in time the most is 0.44 m. NOT explained. That run's frames were long (the PC was loaded), and W was held 2.40 m into the fall against 0.8 to 1.4 m elsewhere. I do not call it a bug or clear it; the timed runs below read the same line again.
- Note 4: the axe walk on this page (65 m at 10 s, 50 at 20, 39 at 30, 25 at 40, 7 at 50) is from the first trace run, kept now as mends_cw19_seed3_trace_run.txt. The rerun's file rerun_cw19_seed3.txt is another run of the same seed: 53.6 m at 20 s, 32.0, 19.8, and 5.3 m at 60 s. Both walk in without a stop; the times differ by the run.
- Note 5: the count of blacks was wrong. The rerun files hold 50: 15 first and 29 restart blacks in the thaw-raid runs, 6 first blacks in night and sound.
- Note 6: exceptions. The result files hold the CW lines only. Counted in the full logs of the round: 0 lines with "Exception" in each of the 24 runs.

### The follow-up: mend 7 (branch survival/sleeper-1-mend7; 042a4f729 the two mends, 5a60d68f4 the gate code)

Two places only, by the Lead's ruling on the Checker's notes 1 and 4.

- Note 1, CrashWatchRestart.cs: a restart begun in the FIRST start's black asks for the cursor lock at its lift by the first start's rule (the game has focus, no test panel open). Before, it asked only if the cursor had been read as locked, and in the first black it never had been.
- Note 4, CrashWatchPatrol.cs: an axe strike that comes due while he dives, lies or is knocked down is swallowed, wood or machine. Before, a strike on wood alone still landed.

Gates, seeds 1 to 3, all PASS, 0 exceptions (files mend7_firstblack_seed{1,2,3}.txt, mend7_cw19_seed{1,2,3}.txt):

- Alt+R in the first start's black: the log prints "a restart took the black over; the first wait ends"; one scene load; the black lifts once, as ready; the lock is asked for with no click.
- The view after that lift: 48.0 degrees in 10 frames of mouse with no button down; 0.0 without the lock.
- Alt+R while he plays with a locked mouse: the lock is read as the key is pressed and asked for again at the lift.
- The axe on wood: standing, the strike lands (control). In a real dive by Left Ctrl + W, the strike comes due 0.56 to 0.57 s after the swing began, while he lies: swallowed. Knocked down: swallowed.

FORCED, said plainly:

- A batch run has no cursor and no focus. "The game has focus" is CrashWatchRestart.ProbeFocus (off by default, only the gate sets it). "Locked" is the game's batch switch CursorGate.Driven. That the editor grants the asked lock with no click is the office's to prove in a window. Until then note 1 is mended by the code's reading, not proved.
- The knock-down is set by the gate (MoveAct.KnockedUntil). The wood piece in front of him is laid by the gate; the crosshair and the left mouse are the wood rig's AimTest and LoopCraft.GateChop.

The death gate now reads its facts on the restart's own event (every frame until the restart begins; the last reading is checked), not after a fixed 2 s. This was the cause of the red gate-timing lines on seed 1 run 2.

### The 619.9 s load: timed runs on seed 3 (thaw-raid-death-restart, Unity's -timestamps on every log line)

Run 1 (mend7_load_seed3_run1_loaded_pc.txt): NOT a quiet PC. Two other Unity processes worked; one used 542 s of CPU in my 13 minutes. All 78 checks pass. The long load did not show.

| | scene in after | the silent step before the world's first lines | black after the scene was in |
|---|---|---|---|
| first start | 48.0 s | 36.5 s | 96.9 s (61.4 s of it one silent step in the crash site's lay) |
| restart 1 | 51.4 s | 47.1 s | 34.0 s (12.3 s that same step) |
| restart 2 | 36.2 s | 32.6 s | 38.2 s (14.7 s that same step) |

The silent step lies between the old scene's unload and the lines TERRAIN / BIOME / WATER, which come together at its end (on restart 2: terrain 22.9 s, biome map 17.6 s, river 4.1 s by their own count). From "scene loaded" to "the scene is in again" is about 2 s. So the scene load is the land being made, not my restart code. In the 619.9 s run those three counted about 52 s; the other 530 s have no clock time and stay unexplained until a timed run catches it.

### The Checker's notes on mend 7 (67556663d, PASS WITH NOTES), answered

1. The timed load files now keep the clock time of every line and the TERRAIN, BIOME, WATER, ITEMS and "Loaded scene" lines: load_seed3_run1_timed_loaded_pc.txt, load_seed3_run2_timed.txt, load_seed3_run3_timed_red_old_wakeup.txt. The first file without clock times is taken out.
2. My sentence "W held 2.40 m against 0.8 to 1.4 elsewhere" was WRONG. Other deaths have W held 2.85, 3.73, 3.83 and 4.36 m and lie 0.00 m from the fall. It explains nothing. The 0.94 m line stays unexplained.
3. mend7_firstblack_seed1.txt came from the gate one step before the committed one (its line says "begun within 60.93 s"; the committed gate says "the frames of the key took"). The game code was the same. Seed 1 is run again on the committed gate; see below.
4. Not said before: in the first-black gate the first black was past its 90 s mark on seeds 1 and 2 when Alt+R came. On seed 1 the second restart took 39.1 s to load and 64.7 s more of black, past its 45 s mark. Both lifted ready. Other Unity worked on the PC.
5. The dive strike came due while he was PRONE in all three seeds (0.56 to 0.57 s after the swing began), never in the air. The dive takes 0.45 s, so a strike in the air needs a swing begun before it by more than the strike time; the gate does not stage that. The gate's comment said 1.05 s; the logs say 0.56 to 0.57 s. The comment was wrong.
6. Not run on 67556663d: the night, rifle, sound and gaps gates.

### The timed load runs on seed 3, five runs (12-26 23:00 to 12-27 00:24), and a bug they caught

The PC was never quiet: other coders' Unity worked in every run (the process list and its CPU seconds are read at the start and end of each run). So none of these is one of the five quiet runs the Lead asked for. The 619.9 s load did not show in any.

| run | other Unity at work (CPU s used meanwhile) | scene in after (first, restart 1, restart 2) | first black in all | checks |
|---|---|---|---|---|
| 1 | one, 542 s | 48.0, 51.4, 36.2 s | 143.8 s | 78 ok |
| 2 | three, about 950 s together | 15.2, 16.5, 15.1 s | 28.7 s | 78 ok |
| 3 | one, about 1000 s | 52.0, 41.5, 45.3 s | 121.5 s | 75 ok, 3 red |
| 4 | three, about 1600 s together | 74.5, 75.0, 25.7 s | 120.6 s | 72 ok, 6 red |
| 5 | one, 857 s | 33.8, 48.1, 27.6 s | 132.3 s | 78 ok |

Which step eats the time (the same in all 15 loads): one silent step between the old scene's unload and the lines TERRAIN, BIOME and WATER, 12.5 to 66.1 s. It is the land being made. From "Loaded scene" to "the scene is in again" is 1 to 2 s. After the scene is in, the black waits for the crash site's lay and the hull fire; one silent step there, just before the drift-look line, took 12 to 61 s.

Run 4, restart 1: the black stayed 146.2 s after the scene was in (56.8 s of it Unity's own import worker timing out as it connects to the editor, an editor matter). The gate's wait ran out before the lift, so three of its six red lines are the gate's (the first picture, the held keys, the cursor at the lift were read before the black lifted).

THE BUG (runs 3 and 4, three red lines each; 2 of 5 runs on a loaded PC): the old wake-up by the fire came BEFORE my death stop. The world stopped 2.56 game s after the fall; the old wake-up comes at 2.5. He was moved 25.8 m to the wake spot, his pack went from 4 things to 1 and one death was counted, then the world stood and the line showed. The restart 3 s later gave a fresh start as it should, so nothing of it outlives the black. What he would see: about 3 s at the wake spot under "You died".

Why: my stop counted 2.2 s on my own clock, which began a frame or two after his fall's clock, and one frame may count for 0.33 game s. On long frames the two clocks were up to 0.67 s apart, more than the 0.3 s between the stop and the wake-up.

Mend 8 (branch survival/sleeper-1-mend8, CrashWatchRestart.cs only): the stop reads his fall's own clock (ColdBody's private dieT, read by reflection, never written; ColdBody is not edited), and while he falls no frame counts for more than 0.1 game s; the engine's own limit is put back as the world stops. The seen fall stays 2.2 s. No balance number changed.

Mend 8's gate (992426945 the mend, 882317b0d the gate; files mend8_death_seed{1,2,3}_timed.txt, clock times kept): thaw-raid-death-restart on seeds 1, 2 and 3, two deaths each. FORCED: the gate sleeps 0.5 real s in every frame of the fall from 1.2 game s on (10 frames), the loaded PC that broke it. All six deaths: the world stops at 2.20 to 2.23 s of his fall's own clock, before 2.5; no frame of the fall counts for more than 0.100 game s; deaths counted 0; the engine's own frame limit is back (0.333 s). 78 of 78 checks on each seed, 0 exceptions. Other Unity worked on the PC in all three.

### Mends 7 and 8 are in (origin/survival/sleeper-1 = 395e1f927), the seed 1 gates on the join, and the notes on mend 8

Both joins were passed by the Checker with notes (CHECK.md on main 3148162b0 and afd75242d).

The seed 1 gates were run ONCE, on the mend 8 code (the mend 7 join plus the one change in CrashWatchRestart.cs), not on the mend 7 join's own tree; the Lead ruled that fine. Files join8_*_seed1.txt:

| gate | result |
|---|---|
| first black (-cw38 -cwFirstBlack), on the committed gate | PASS, 4 of 4 |
| night (-cw34) | PASS, 6 of 6 |
| rifle (-cw31 -cw38 -cw19) | PASS, 20 of 20 |
| sound (-cw31 -cw39 -cw19) | PASS, 20 of 20 |
| gaps (-cw31 -cw44 -cw19) | PASS, 4 of 4 |
| axe (-cw19) | 1 RED of 20: the dive strike was not staged |
| thaw-raid-death-restart (-cw29 -cw36 -cw19), seeds 1 to 3 | PASS, 78 of 78 each |

Exceptions: 0 in each, but the night run's log has 2 lines with "Exception" from Unity's script compiler service (Grpc, "The request stream was aborted") while it compiled. Not the game's.

The red axe line (join8_cw19_red_dive_not_staged_seed1.txt): in this run no strike came due at all in 2.4 s. The dive came 0.23 s after the swing began (0.05 to 0.09 s in the three green runs, mend7_cw19 seeds 1 to 3), the frames were long, and the strike's moment passed while he was still in the air, before the gate's wood lay in reach. Nothing landed on the wood (the wood rule counted 0). So the game did what the rule asks, and the gate could not show the swallow. The gate now prints that case as NOT STAGED (not a pass of the swallow, not a red line) and stays red for a strike that lands. This is the Checker's note 5 on mend 7 from the other side: the gate does not stage a strike in the air.

The Checker's notes on mend 8, answered:

1. Right: the fall back was NOT safe. My own count can begin up to 0.67 s late and the fall back took off 0.25 s, so with the field renamed the stop could come at 2.6 to 2.7 s, after the old wake-up. Changed (the Lead's condition too): no silent fall back. With no clock to read, one error line goes to the log ("ColdBody's fall clock ... was NOT FOUND") and the world stops the moment he falls. He would lose the sight of his fall, never his pack.
2. The gate now ASKS for "the clock was read: True"; a rename turns it red.
3. The forced long frames begin 1.2 game s after the death. A long frame in the fall's first moment was not forced.
4. Two clocks for the black, and I mixed them. The game's own line ("the black screen stayed N real s more") counts from "the scene is in again" to the lift's decision. My tables counted from "the scene is in again" to that line's clock time in the log, which is written about 20 frames later, after the ready frames and the lift's own work. So run 4, restart 1 is 124.6 s by the game's line and 146.2 s by the log's clock; run 1, restart 1 is 28.6 and 34.0. The game's line is the one that says how long he looks at black; the tables above use the log's clock and read 5 to 22 s long.

OWED after he has played: a read-only fall clock in ColdBody (not my file), in place of the reflection.

Whether another Unity ran during the three mend 8 runs (loads 13.8 to 16.3 s, first blacks 24.8 to 34.3 s): YES in all three. Seed 3: one, about 750 CPU s meanwhile. Seed 1: two, about 860 s together. Seed 2: two, about 1300 s together. So those fast loads were NOT on a quiet PC either, and the long loads do not simply follow the other processes' CPU.

The two silent steps of the black, what they do:

- Step 1 (12.5 to 66.1 s): inside the scene load, before any of the world's lines. The terrain (1024 x 1024 points), the biome map (512 x 512) and the river surface are made there; their own counts are printed together at its end. Not my code.
- Step 2 (5.5 s in a fast run, 12 to 61 s in the slow ones): ONE frame of my own crash-site lay, between "the boulder maze is taken out" and "CW drift look": the hull night lay and the gap rule's sweeps round his hull place.
- A sign of life: neither can show one as built. Each is one stretch on the main thread, and nothing is drawn meanwhile; the black and its words stand still. It would need the work spread over frames (step 2 is mine and could be) or moved off the main thread (step 1). Nothing is built for it.

## 12-27 early: the follow-up to mend 8 (the fall clock fails loud), the Checker's notes on the seed 1 gates

Weak points first.

1. The error path itself has NOT been run. If ColdBody's private field dieT is not found, CrashWatchDeath writes one error line ("CW death: ColdBody's fall clock (the private field dieT) was NOT FOUND") and stops the world the moment he falls. That is right by reading only. The death gate now asks that the clock was read, so a miss is a red line.
2. Axe on a small machine, seed 1, is red twice in a row (follow8_cw19_seed1_red_machine_never_came.txt): 2 FAILED, 1 NOT STAGED. The patrol machine came from 80.7 m to 40.5 m in 46 s, turned away, and stood still 89.2 m off from about 106 s to the end of the gate's 150 s wait. It was never following him. In the green run on the join it walked straight in. I do not know why it turned. It is the gate that relies on a patrol finding him; whether a patrol that passes at 40 m and then stands is as meant is not mine to say. OPEN.
3. One red line in one run, not seen again: on seed 1, on a heavily loaded PC, after the second death "no old prints or packed trail" read 37 of 252 cells differing by more than 2 cm, the most 5.5 cm. The next three runs of the same gate (seeds 1, 2, 3) are green on it. UNEXPLAINED.
4. No quiet run. The quiet watch ran 45 min (04:18 to 05:03); all Unity processes together never used less than 2 CPU s in 30 s, mostly 100 to 220. Run not made.
5. The night run on seed 1 had a first black of 135.2 s (over 120 s; loaded PC).
6. The first frame of the fall is not capped. The limit on frame length comes on a frame after the death. On a long frame he walks on for that frame (W is held, his legs stop a frame later): he lay 0.65 m off in one loaded run, 0.50 m in the next. I read the old 0.94 m line as the same thing; not proved. The gate now allows 0.5 m plus 2.2 m/s for that first frame, and measures the forced frames apart from it.

What changed (game): CrashWatchRestart.cs, FallS() only. No balance number.
What changed (gates): the death gate needs FallClockRead; the axe gate prints NOT STAGED only when the dig rig itself said "nothing in reach: the swing misses" and nothing landed, and the RESULT line counts it ("PASS, 1 NOT STAGED" or "2 FAILED, 1 NOT STAGED").

Runs on this code (other Unity at work in all of them):

| gate | seed 1 | seed 2 | seed 3 |
|---|---|---|---|
| death, thaw, raid, restart (FORCED long frames) | 78 of 78 | 78 of 78 | 78 of 78 |
| world stops at (set 2.2 s, old wake-up 2.5 s) | 2.24 and 2.23 s | 2.20 and 2.27 s | 2.23 and 2.24 s |
| he lies from where he fell | 0.50 and 0.11 m | 0.32 and 0.15 m | 0.14 and 0.00 m |
| night | (join8, on mend 8) | 6 of 6 | 6 of 6 |
| rifle | (join8) | 20 of 20 | 20 of 20 |
| sound | (join8) | 20 of 20 | 20 of 20 |
| gaps | (join8) | 4 of 4 | 4 of 4 |
| axe | 17 ok, 2 red, 1 NOT STAGED | not run | not run |

Exceptions: 0 in all eleven logs. Files: follow8_*.txt.

The Checker's notes on the seed 1 gates:
- Note 1 and 2 (NOT STAGED): done as above.
- Note 3: three green runs of the dive line, not four. Corrected above.
- Note 5: the two Exception lines are now at the end of join8_cw34_seed1.txt.
- Note 6: seeds 2 and 3 of night, rifle, sound and gaps are in the table. The quiet run is still owed.

## 12-27 morning: the join of SHEET-LOAD-1 and WATER-1 step A on a side branch (343d49fe9), not on the play branch yet

Side branch survival/sleeper-1-join9: 4ec04a121, then SHEET-LOAD-1 57c64e8d6 (3efc606f4), then WATER-1 step A df697dd3f (343d49fe9). One round of gates on the join of both, by the Lead's yes.

Weak points first.

1. One seed only for my gates (seed 1).
2. The first walk into the hull, seed 1: he stuck on every night on the join: 1, 2, 1 and 3 times (25, 29, 25, 31 s), always 1.7 to 2.2 m before his hull place, at about (-21.3, -153.6). Without the join: 0, 0 and 1 time (the 1 on fbb1c412a, at the same spot, before the loader was written). Coder 6 found the cause: the free climb takes hold of the snow bank at the hull's mouth; 5 of 5 on Coder 6's own base. Coder 6 mends it (HANG-PORT-1, not in yet). My numbers alone would read "more often with the join" (4 of 4 against 1 of 3); they are few and from loaded and quiet moments mixed. The night gate passes each time: it does not count this walk (the loader's author adds that check).
3. cw30 (Coder 4's run on the join) is red at 5 and 6, as before the join: the machines kill him after he picks up the felled tree. His way home was not reached, so whether it becomes a swim is not known.
4. The timed run (join9_load_seed3_run6_timed_one_other_unity.txt) was not quiet: one other Unity used about 760 CPU s in its 7.5 min. Loads 21.8, 18.1, 15.3 s; black after the load 19.2, 16.5, 17.4 s. The first start is at 41 s to the first picture. The quiet run is still owed.
5. CwProbe.cs clashed in both merges. SHEET-LOAD-1: two places (the gate list and the facts file name), both gates kept. WATER-1: four places, my side kept and CwSwim put in all four; Coder 4 read them and found them right.

What the join changes for the player: the game reads the balance sheet's numbers.csv at start (SHEET-LOAD-1); he swims in open water (WATER-1 step A). No balance number changed by me.

Gates on 343d49fe9, seed 1, 0 exceptions in all:

| gate | result | file |
|---|---|---|
| first black | 4 of 4 | join9_firstblack_seed1.txt |
| death, thaw, raid, restart (FORCED long frames) | 78 of 78 | join9_death_seed1_timed.txt |
| night | 6 of 6 | join9_cw34_seed1.txt |
| rifle | 20 of 20 | join9_cw38_seed1.txt |
| sound | 20 of 20 | join9_cw39_seed1.txt |
| gaps | 4 of 4 | join9_cw44_seed1.txt |
| axe | 20 of 20 | join9_cw19_seed1.txt |
| swim, seeds 1 and 2 (Coder 4) | pass | coder4/join9-gates 8d0aadadb, reports/water1/join9/ |
| cw30 (Coder 4) | red at 5 and 6, as before | the same |

First blacks in this round: CORRECTED 12-27 (the Checker). I wrote "8.7 to 16.0 s". That was wrong. Those were the "s more" lines, counted from a later moment, and restarts; 8.7 is in no file. By the game's own first-start line the black screen stayed 28.3 to 35.1 s in seven runs (four nights, rifle, sound, death) and 11.1 s in the gap run. The world's scene itself came in after 16.5 to 19.5 s.

### 12-27 morning: the join is on the play branch (6b1f8b485), and what the page did not say

The Checker passed the join with notes (main e68d55009). survival/sleeper-1 = 6b1f8b485 since then, a fast-forward.

Weak points first.

- cw41, the loader's own gate, was NOT run on the join. None of my nine files holds a line from the loader, so nothing here shows that numbers.csv was read on this build. The code is the same as where cw41 passed. Owed: cw41 with today's file, run together with the ten walks below.
- The first walk into the hull sticks more often with the loader's code. All first walks on seed 1 that the loader's author and I have: 10 of 12 with the loader's code, 2 of 6 without. A hint only. The Lead's test: with Coder 6's climb mend on top of the join, 0 sticks in 10 walks, half at a sprint with the rifle out. If he sticks with the join and not without it, the join comes apart.
- cw34's check 7 (survival/sheet-load-1 f8db1673c, it fails on one stick in the first walk) is not in the join. It comes with the next join. With it cw34 on seed 1 will be red on some runs until the climb mend is in.
- Coder 4's cw30 on the join is red at checks 5 and 6, as before the join. Check 5: he carries the tree 38 m to the sleeper's fire and sets it down there. Check 6: the walk reached the sleeper in the world it began in. Both are Coder 4's gate (the tree carry to the sleeper), not mine. He dies on the way in both builds. On the join the machines kill him 0.8 s after he takes the tree; before WATER-1 it was 12.4 s; on WATER-1 alone he froze after 16.9 s. One run on each commit. None of my gates measures how soon the patrol reaches him, so I can not say if the join brings it. Coder 4's files: coder4/join9-gates 61e4582e7.
- No run of mine in the join's round was on a fully quiet PC. Which were which:

| run | other Unity working | first black |
|---|---|---|
| the seven gates on the join, seed 1 | one, lightly (the PC "nearly quiet", not measured) | 28.3 to 35.1 s, gap run 11.1 s |
| timed load run 6 on the join, seed 3 | one, about 760 CPU s in 7.5 min (measured) | 40.9 s at the first start |
| the follow8 round on 4ec04a121 | several, loaded | up to 246.7 s |
| timed runs 1 to 5 (before the join) | see their own rows above; none proven quiet | |

The Lead gives the quiet 15 minutes once, when the play branch is final.

## 12-27 morning: found, the patrol machines stand blind after midnight (old, 23 Dec; the mend follows in its own commit)

The red axe lines on seed 1 (follow8_cw19_seed1_red_machine_never_came.txt): the gate's machine set out at 23:04 and the patrol's own rule sent it off at midnight: "CW-17 patrol: 1 still alive lose him and walk off at 00:00". That part is a race in my gate.
What it showed is a game fault: CrashWatchPatrol.cs:406 gives the swarm a target 150 m beyond the route's start. The swarm's flow map is a window 128 m wide round the wake spot. A target outside it is put into the nearest map cell (SwarmRig.cs:201, the Checker's reading), so the machine walks to the map's edge and stands: it stood at (-54.9, -192.6), the corner cell, speed 0.00, for the rest of the gate. With Lost set it sees nothing. Every patrol machine alive at midnight does this (3 were alive at 00:06 in the green runs). The old gate line ("they lose him and walk off: chasing 0") is green on it.
The Lead's ruling: mended in my line before the first play; SwarmRig.cs is not touched. OWED to the swarm's owner: bodies that walk on outside the window.

Corrections from the Checker's notes on 4ec04a121:
- Longer first blacks than the 135.2 s named above are in the follow8 files: 246.7 s (cw34 seed 2), 158.2 s (cw38 seed 2), 156.0 s (cw34 seed 3), 128.7 s (death seed 3). All on a loaded PC.
- The red run with the 37 snow cells has no file: its log was overwritten by the next run. From now on the file of every red run is kept.
- The axe files now keep the "CW-17 patrol" lines.

## 12-27 noon: mend 9, the walked-off patrol machines are taken out unseen; the fail-loud run; five restart runs

Game code: CrashWatch/CrashWatchPatrol.cs (the rule), CrashWatch/CrashWatchRestart.cs (a test-only switch). Gate: CrashWatch/Editor/CwProbe.cs. SwarmRig.cs is not touched. All runs on seed 1, batch, on the join (6b1f8b485) plus this mend. 0 exceptions in all eight logs.

Weak points first.

- "One he can see stays" is proved only on a staged case. In the night's own fog (63 % at 10 m, 100 % at 30 m) the machines reach the map's edge on their way and are taken out there, unseen, before one ever stands near him. To get one in front of him the gate holds the rule off (FORCED) until one has stood 3 s, then switches it on. The second try's red file shows the case without that.
- The gate was red twice by its own fault before it was right. First try: its "seen" asked the camera's frame and not the fog. Second try: none stood near him. Both red files are kept: mend9_first_try_*.txt, mend9_second_try_*.txt.
- A machine that he can see at the edge stands there until he can not. It can not walk on: outside the swarm's window nothing steers it well. OWED to the swarm's owner: bodies that walk on outside the window. Then this rule can go.
- "Seen" does not ask the ground or a rock. A machine behind a rock, inside the camera's frame and under 98 % fog, counts as seen and stays.
- The marks are dropped when a raid begins or a new group is made. A walked-off machine that lives through a raid is then not taken out by this rule and can stand again. Not run.
- In clear air by day this was not run. The walk-off is at midnight, so the night's fog is the real case.
- Two of the three do not stop at the edge even on the old code: they leave the map and walk on straight at the far point (the Checker's case, SwarmRig.cs:466). Only one stood, at (-54.9, -192.6), speed 0.00.

The rule. At the walk-off each living patrol machine is marked (never one a raid sent, never one made later). A marked one is taken out with SwarmRig.Remove when it is within 3 m of the map's edge, or off the map, or has stood under 0.2 m/s for 5 s, and only while he can not see it. He can not see it when it is outside the camera's frame (10 % margin kept as seen), beyond the far plane, or the fog at its distance is 98 % or more.

Does anything count it as a kill? No. Remove leaves no body and no scrap and fires no Died event. The swarm's kill count did not move in any run (0). There is no brute count of one in five in this branch. The pack gets nothing.

| run | file | result |
|---|---|---|
| the code as it was (switch -cwWalkedOld) | mend9_cw19_seed1_code_as_it_was_all_stand.txt | PASS. 60 s after the walk-off 3 of 3 still in the world. Case 2: one stood 9.4 m from him, speed 0.00, still there 15 s after he looked away |
| with the mend | mend9_cw19_seed1_with_the_mend.txt | PASS. Case 1: none of 3 left, 3 taken out, kills 0. Case 2: the one he sees stays 10 s with the rule on (the rule read 'seen' in 1223 of 1223 frames), gone 0.0 s after he looks away; the other two went at 39.7 and 82.5 m in 100 % fog; gone while the gate read them as seen: 0 |

The gate's other changes. The axe on a machine: the clock is set to 22:00 first (FORCED, said in the line), so the machine never meets midnight on its way; that was the race behind the red of 12-27 early. NOT STAGED on the dive now needs the miss words to be new since the swing began (the Checker's note 6). The old midnight line now also passes when the machines were taken out in those 12 s, and says how many.

### The fail-loud path, run once (the Lead)

Switch -cwWrongClock: the death code asks for a field name that is not there. File: mend9_death_seed1_wrong_clock_name_red_as_wanted.txt.

- The error line, once: "CW death: ColdBody's fall clock (the private field dieT) was NOT FOUND. The death stop cannot be timed; the world stops the moment he falls. Mend CrashWatchDeath or give ColdBody a read-only clock".
- The gate is red: 2 FAILED, both on "the world stops as he falls" with "the clock was read: False". The "stopped at 2.20 s" in those lines is the rule's own stand-in number, not a time: the world stopped at once.
- What he would see: he dies and the picture freezes at that moment, without the fall. The restart with Alt+R works; that part of the gate passed, and so did the thaw and the raid after it (cw29 PASS). He loses the sight of his fall, never his pack.
- The player build does the same. The error goes to the player's log only; nothing is drawn on screen for it.

### Five more restart runs for the 37 snow cells (the Lead)

Files: mend9_restart_seed1_run1.txt to run5.txt. Each run has two restarts with the line "no old prints or packed trail".

In all ten lines 0 of 252 cells differ by more than 2 cm; the most is 0.3 cm. All five runs PASS in every part. The 37 cells did not show again. By the Lead's rule it stays on the page as seen once, with no file from that run.

### Mend 9: the Checker's notes (PASS WITH NOTES, main 18024280c), page only, no code changed

1. How close it goes. When he turned away, the machine was 8.0 m from his camera (9.4 m from him) in 47 % fog, and it went in the same moment. The rule has no least distance. Raid machines that leave need 40 m and out of his picture (SwarmLeave.cs, goneM). Whether 40 m should hold here too is with the Lead; the code stays as it is until he answers.
2. OPEN: why the rule took 3 of 3 in "clear air" in my first try. The gate's fault there was only that its own "seen" was the camera's frame. That does not explain the rule. In that run the rule's own reading was "not seen" for machines 89 to 165 m off with clear air forced (the first try's old-code file says so on each one). Two causes are possible and I have not told them apart: the fog share at that distance is still 98 % or more in the "clear" fog mode (SetFog(2)), or they were beyond the camera's far plane. So "clear air" was not clear at those distances for the rule. Not run again. It means: how the rule behaves on a truly clear day is not known.
3. NOT RUN: the map's move. Within 90 m of a sleeper the swarm's map moves there (PatrolTick). By the code a marked machine is then off the map and goes if unseen, and one still on it gets the sleeper's fire as its goal.
4. Corrected: on the old code in case 1 all three had left the map and none stood. "Two of the three leave, one stands" is case 2 only.
5. Exception counts, lines with 'Exception' in each run's full Unity log: m9_new_1 (with the mend) 0; m9_old_1 (code as it was) 0; m9_wrongclock_1 0; m9_restart_1 to m9_restart_5: 0, 0, 0, 0, 0.

The Lead's rulings on mend 9: the staged proof of "a seen one stays" is accepted. Owed, not now: "seen" does not ask ground or rock; marks dropped at a raid's start, to be run once when a raid gate next runs.

## 12-27 afternoon: join 10, the sheet's red band (survival/sheet-proof-1 60ca67b09) on top of mend 9; the seed 1 round on it

Merge 8c5edb5b3: clean, no clash. It brings CrashWatchSheet.cs, Editor/CwProbeSheet.cs and a new Editor/CwTrace.cs. Nothing of mend 9 is touched. cw34's check 7 (f8db1673c) is NOT in it; it comes next.

Weak points first.

- The band on screen is NOT proved on the merged commit. cw41's band check counts draws inside OnGUI, and a batch run draws none; I can not run windowed on this desktop. File: join10_cw41_seed1_broken_file_no_last_good_band_check_red_in_batch.txt ("the red band is not on the screen, the file was refused"). The refusal itself is loud in the log ("SHEET REFUSED ... swarm.health is WRONG", "no last good file ... the game keeps its own numbers"). OWED by the loader's author: a batch-capable check (it exists at 053e49364, waits for the Checker); then one run of it on the play branch. The Lead ruled the push does not wait for it.
- The death gate was red once: join10_death_seed1_timed_red_thrown_by_a_breaker_as_he_died.txt. After the raid he lay 3.54 m from where he fell (limit 0.54 m). The log says why: "BREAKER hit the player: -45, thrown 4 m, down 1.8 s" in the moment the gate killed him. The Lead's ruling: a machine throwing him as he dies is not a bug. The rerun on the same commit is green, 78 of 78 (join10_death_seed1_timed_rerun.txt; he lay 0.14 and 0.31 m).
- What the red file can and can not say about that thrown body (the Lead's three points). The restart works: it began by itself 3.0 s after the line, the scene was in 15.1 s later, he stood on his wake spot, nothing doubled, W moved him. Alt+R itself is not pressed in that case. Whether the body came to rest on the ground (not under it, in the air, in rock or the hull): the log does not say; the gate reads only the flat distance. Whether the death camera followed it: the log does not say. OWED, later: teach the gate the throw case with those three checks in place of the 0.5 m.
- Two other Unity were working during the round. Not a quiet round.

| gate, seed 1 | file | result | first black |
|---|---|---|---|
| cw41, today's file | join10_cw41_seed1_good_file.txt | PASS; 101 numbers loaded; no band | |
| cw41, broken file, no last good | join10_cw41_seed1_broken_file_no_last_good_band_check_red_in_batch.txt | 1 FAILED (the band's draw count, see above) | |
| first black | join10_firstblack_seed1.txt | PASS, 4 ok | |
| death, thaw, raid, restart | the red file, then join10_death_seed1_timed_rerun.txt | 77 ok and 1 FAILED, then PASS 78 of 78 | 23.2 s |
| night cw34 | join10_cw34_seed1.txt | PASS, 6 ok; stuck 0 times on the first walk | 26.0 s |
| rifle cw38 | join10_cw38_seed1.txt | PASS, 20 ok | 25.1 s |
| sound cw39 | join10_cw39_seed1.txt | PASS, 20 ok | 26.0 s |
| gaps cw44 | join10_cw44_seed1.txt | PASS, 4 ok | 9.6 s |
| axe cw19, with mend 9's lines | join10_cw19_seed1.txt | PASS, 23 ok | |

Lines with 'Exception' in each run's full Unity log: 0 in all ten (two cw41, seven gates, the rerun).

## 12-27 afternoon: join 11, cw34's check 7 (survival/sheet-load-1 f8db1673c), a gate only

Merge d4d40abe8. One clash in Editor/CwProbe.cs, one line: the play branch's line kept (it is theirs plus CwSwim, compared by script). Against the play branch the merge changes Editor/CwProbeNight.cs only. No game code.

One night run on seed 1: join11_cw34_seed1_red_check7_stuck_once_known_fault.txt. RED as expected, 1 FAILED: "7: he never sticks on the first walk into the hull (stuck 1 times)". He was at his place after 41.9 m in 25 s. The other six checks are ok; on the five trips he stuck 0 times. 0 lines with 'Exception'.

This is the known fault at the hull's mouth (Coder 6's free climb takes hold of the snow bank). cw34 on seed 1 stays red on some runs until HANG-PORT-1 with the climb mend is in. The Lead's test then: 0 sticks in 10 walks, half at a sprint with the rifle out.

## 12-27 evening: mend 9b (the Lead's order), NOT on the play branch, to the Checker first

Branch survival/sleeper-1-mend9b, on top of join 11. Files: CrashWatch/CrashWatchPatrol.cs, CrashWatch/Editor/CwProbe.cs. No balance number changed. The swarm's file is not touched.

The rule now, the same as for the raid's machines that leave (SwarmLeave):
- A walked-off patrol machine is taken out only when it is at least 40 m from him AND out of his picture, or 150 m from him.
- Until then it walks away from him. It uses the swarm's own way for one that leaves (its own point, 30 m on, straight at it), so it walks on past the map's edge. Nothing blocked this.
- Stuck against rock or a bank for 1.5 s: it tries round to the side for 3 s, as the raid's leavers do.
- Mend 9's two ways out (at the map's edge, or stood 5 s) are gone. The fog is no longer asked.

Weak points:
- No run shows a machine taken out while his camera stays on it at 40 to 150 m. In his picture it stays, even in 100 % fog where he cannot see it. All three went the moment the camera turned away.
- One player only. SwarmLeave asks every player; this asks the host's player. Owed for co-op.
- "Out of his picture" reads the camera as it stood the frame before (the patrol code runs before the camera moves). It has a margin of a tenth of the picture on each side.
- The Checker's open point on mend 9 (why SeesAt said "not seen" in clear air; SnowRig sets the far plane and the fog's distances each frame) is not answered. 9b no longer reads fog or far plane, so no rule rests on it. SeesAt is still in the file, used by nothing in the game.
- Not run: rock in the way (the side step), the marks dropped at a raid's start, the swarm's map moving near a sleeper.
- The gate's first staging was wrong and red: the machines were 45 to 48 m off and out of his picture, so the rule took all three at once, rightly. File kept: mend9b_first_try_cw19_seed1_red_all_went_at_once_45_m_off.txt.
- Only the axe gate (cw19) was run on 9b. The other seed 1 gates run when it joins the play branch.

Runs, seed 1, batch (mend9b_exception_counts.txt: 0 in all):
| run | result | what it reads |
|---|---|---|
| with the mend (mend9b_cw19_seed1_with_the_mend.txt) | PASS | 3 machines 28 to 32 m from him at the walk-off. Camera on them 22 s: none taken out. Taken out 3 of 3, 24.0 s after the walk-off, 69.3, 72.7 and 73.5 m from him, out of his picture. None stood (0.0 s). Kills counted 0. The older case (route's start): 3 of 3 taken out within 12 s. |
| mend switched off, FORCED (mend9b_cw19_seed1_code_as_it_was_one_stands.txt) | PASS | 90 s after the walk-off 3 of 3 still in the world; one stands at (-54.9, -192.6), speed 0.00, for 45.7 s; two walk on off the map. |

## 12-27 evening: join 12, the band's batch-capable check (survival/sheet-proof-1 053e49364, the Checker's pass on main 6147bca7d)

Merge d1d448c1d, no clash. Changes CrashWatch/CrashWatchSheet.cs (7 lines) and CrashWatch/Editor/CwProbeSheet.cs (13 lines), plus the author's report files. Compile: 0 errors.

Weak points:
- The band ON A SCREEN is still not proved on the play branch. Every run prints "SKIPPED in batch: BAND DRAW COUNT". The first look on a screen is the Lead's, in his own gate.
- Only the loader's gate was run on this join. The other seed 1 gates were not run again; the change is in the loader's two files only.
- The run with no last good file ends "cw41: 0 FAILED" with exit 1. That is the old quirk the Lead named; the band's line is ok.
- Not a quiet round.

Runs, seed 1, batch, the last good file on a scratch path (join12_exception_counts.txt: 0 in all):
| run | result | the band's line |
|---|---|---|
| refused file, a last good one (join12_cw41_seed1_refused_file_last_good.txt) | PASS | ok: the red band is on: "broken.csv is broken: swarm.health is WRONG / The game is running on the last good file, of 2026-12-25. New changes are NOT in." |
| the same, band switched off, FORCED (join12_cw41_seed1_band_off_red_as_wanted.txt) | 1 FAILED, as wanted | FAIL: the red band is off, its words "" |
| refused file, no last good one (join12_cw41_seed1_refused_file_no_last_good.txt) | 0 FAILED | ok: the red band is on: "... There is no last good file. The game is running on the numbers built into it." |
| today's file (join12_cw41_seed1_good_file.txt) | PASS | ok: the red band is off; the file was taken |

## 12-27 night: join 13, mend 9b on the play branch (the Checker's pass, main cb5667a19)

The Checker's notes, added to mend 9b's weak points:
- The 150 m way out also takes a machine that is in his picture. The raid's rule does the same. The Lead ruled (12-27): it stays; patrol and raid machines leave by one rule. Mode.Run below: the Lead ruled to leave it, a note only.
- SwarmLeave steers or takes out a machine only in Mode.Run (not one with a stick, not one hunting). 9b does not ask that. By reading only; no case after midnight is known.
- Not shown: a clear night or a day, where he could really see one walk away. The run's fog was 100 % from 30 m.
- Small: in join 12 the good file's result line carries the tag "join10" (the run was on join 12).

The seed 1 round on the merge (18c44119d), batch, files join13_*.txt, join13_exception_counts.txt: 0 in all seven logs:
| gate | result |
|---|---|
| first black | PASS, 4 ok |
| death, restart, thaw, raid (cw36 + cw29) | PASS, 78 ok |
| night (cw34) | PASS, 7 ok. Check 7 was GREEN in this one run: stuck 0 times on the first walk. The fault at the hull's mouth comes on some runs only (join 11: stuck once). It is not mended. |
| rifle (cw38) | PASS, 20 ok |
| sound (cw39) | PASS, 20 ok |
| gaps (cw44) | PASS, 4 ok |
| axe + the walk-off (cw19) | PASS, 22 ok |

Not a quiet round. HANG-PORT-1 (53f9a9a6b) stays out: Coder 6 asked, seed 2 stands still more often with it; the Lead rules.

## 12-27 night: join 14, LOOK-THROUGH-1 (survival/look-through-1 5710ee96d, the Checker's PASS, checked at 0c5f50e55)

Merge f2772354a, no clash. Game code: Anim/Mix/FreeClimb/FreeClimberMore.cs, 5 lines in Behind() (under a roof the wall behind him is not looked through). Gate: CrashWatch/Editor/CwProbeHullCam.cs, the hop probe (-cwCamHop). Compile: 0 errors.

Weak points:
- The hull camera hop probe is RED on seed 1: line H3, the camera out from under the roof in 2 of 8 turns. The author's own run after the mend reads the same 2 of 8 on seed 1 and calls H3 a weak line (the camera stands in the open mouth). Not checked by a still, by them or by me. H0, H1, H2 ok: he jumps 8 of 8, nothing looked through 0 of 8, no wall between head and camera 0 of 8.
- The night gate is RED: check 7, stuck 3 times on the first walk, at (-20.4, -153.1), (-21.3, -153.6), (-21.7, -153.6). The known fault at the hull's mouth; more times than before (join 11: once; join 13: 0). One run each, so I cannot say the merge made it worse. The merge changes Behind() only, which the camera asks.
- The author's own weak points, not run by me: two walls stay between head and camera after the mend (seed 2 0.81 s, seed 4 1.60 s); the mend does not end a look-through that is already on; a climb under a roof was not run.
- One run of each gate, seed 1 only, not a quiet round.

Seed 1 on the merge, batch (join14_*.txt, join14_exception_counts.txt: 0 in all eight logs):
| gate | result |
|---|---|
| hull camera hop probe | 1 FAILED (H3, as the author's own); 3 ok |
| first black | PASS, 4 ok |
| death, restart, thaw, raid | PASS, 78 ok |
| night (cw34) | 1 FAILED (check 7, stuck 3 times); 6 ok |
| rifle | PASS, 20 ok |
| sound | PASS, 20 ok |
| gaps | PASS, 4 ok |
| axe + the walk-off | PASS, 22 ok |

## 12-28: join 14, two lines from the Checker (main 1e9aef6c0), no new run

- H3 on seed 1 was 1 of 8 turns BEFORE the mend and 2 of 8 after it, in the author's own files. So "as the author's own" holds for after the mend only. The new one is turn 0: no roof over the camera for 0.00 s before, 2.37 s after in the author's run, 0.84 s in mine. On seeds 2, 4 and 5 the line got better. The Lead: H3 does not hold the play branch; Coder 5 sends a still of the two turns.
- What the three sticks cost in join 14's night run: the walk into the hull took 31 s, against 22 s in join 13 with none.

## 12-28: join 15, ICE-CRACK-1 (survival/ice-crack-1 48cf0894f, game code 88bbb87f0, the Checker's PASS WITH NOTES), taken before CORE-F-1 by the Lead's word

Merge cf19e4511. One clash, Editor/CwProbe.cs, four places: the play branch's lines kept and the ice gate's switch (CwIce) put into each by script; CwIce stands 7 times in the file, as in theirs. Compile: 0 errors.
Game code it brings: Terrain/ThinIce.cs (new), Core/GroundData.cs, Core/WaterSettings.cs, Terrain/TerrainOne.cs. Gates: Editor/CwProbeIce.cs (new), CwProbeSwim.cs, CwProbeWalk.cs.

Weak points:
- Nobody has played it or heard it; no window run, by the author's page or by me.
- The author's own limits stand and were not run by me: turning back at the crack is one try at one place per seed, in the very frame of the crack; saving and loading a hole in the game; the long walk gate's new last line.
- The night gate was green here (stuck 0 times, in the hull after 21 s). The fault at the hull's mouth is not mended; it comes on some runs only.
- One run of each gate. My seed 1 round does not walk on ice. Not a quiet round.
- The gates wrote their stills over the author's pictures in my working tree; those are NOT in this commit.

Runs on the merge, batch (join15_*.txt, join15_exception_counts.txt: 0 in all eleven logs):
| gate | seed 1 | seed 2 |
|---|---|---|
| ice (-cwIce) | PASS, 26 ok | PASS, 26 ok |
| swim (-cwSwim) | PASS, 91 ok | PASS, 42 ok |

The swim counts are the same as on the author's branch (91 and 42).
| seed 1 round | result |
|---|---|
| first black | PASS, 4 ok |
| death, restart, thaw, raid | PASS, 78 ok |
| night (cw34) | PASS, 7 ok; stuck 0 times |
| rifle | PASS, 20 ok |
| sound | PASS, 20 ok |
| gaps | PASS, 4 ok |
| axe + the walk-off | PASS, 22 ok |

One more line on join 15, from the Checker (main d9ab83b92): the ice's creak is a stand-in, made from the wood crack played lower. The ice has no sound of its own yet.

## 12-28: join 16, CORE-F-1 (coder4/core-f-1 650f915cf, game code ab4673bca; the Checker's PASS WITH NOTES at b94de069a, main 5eb42e3d9)

650f915cf against the passed b94de069a: four lines in the author's page, no code (compared). Merge 7cbfda8d7. One clash, Editor/CwProbe.cs, six places: the play branch's lines kept and the hold gate's switch (CwCoreF) put into each by script; CwCoreF stands 8 times in the file, as in theirs. Compile: 0 errors.
CrashWatchPatrol.cs was changed on both sides and merged by itself. Read by hand: theirs is the F key (the core owns F, the case and the boxes answer the crosshair), mend 9b is the walk-off; they do not meet.
Game code it brings: Swarm/SwarmSleeper.cs, Loop/LoopInventory.cs, Loop/LoopHaul.cs, FireScene/Structures/BuildRig.cs and WoodFireHands.cs, FireScene/WoodFireRig.cs, Hud/World/WorldHud.cs, Core/FKey.cs, CrashWatchPatrol.cs, CrashWatchMags.cs, CrashWatchSearch.cs.

Weak points:
- The night gate is RED: check 7, stuck 1 time at (-21.2, -153.5), 2.2 m to go, stamina 75; in the hull after 42.1 m in 25 s. The known fault at the hull's mouth; HANG-PORT-1 is next.
- The hold gate ran once, in batch. Its case 4 line reads "burning pieces at the fire 3", so the author's warned gate fault (0 pieces) did not come.
- No window run: nobody has held F by hand on this commit.
- The author runs three more hold gate cases on this commit in their own worktree; not mine.
- One run of each gate, seed 1 only, not a quiet round. My round has no gate for building or the sledge.

Seed 1 on the merge, batch (join16_*.txt, join16_exception_counts.txt: 0 in all eight logs):
| gate | result |
|---|---|
| the hold gate (-cwCoreF) | PASS, 106 ok, as on the author's branch |
| first black | PASS, 4 ok |
| death, restart, thaw, raid | PASS, 78 ok |
| night (cw34) | 1 FAILED (check 7, stuck 1 time); 6 ok |
| rifle | PASS, 20 ok |
| sound | PASS, 20 ok |
| gaps | PASS, 4 ok |
| axe + the walk-off | PASS, 22 ok |

## Join 17: HANG-PORT-1 (the free climb lets go of the snow bank at the hull's mouth), 12-27

survival/hang-port-1 a5667cf8a (code 7867422a0), released by the Lead after CORE-F-1. Merge a8cb3b053. No clash. It brings two game files, Anim/Mix/FreeClimb/FreeClimber.cs and FreeClimberSlope.cs, and the author's page. Compile: 0 errors.
Before it, 7651f2d35: a probe of my own, ten walks from where he wakes to his place in the hull (-cw34 -cwHull10, without the rifle -cwHullNoRifle; Editor/CwProbeHullWalks.cs). Check 7 of the night gate is not changed; its walk only gained a count of "on the wall".

Owed lines on join 16 (the Checker, main 6b663d145): the night gate's red point there, (-21.2, -153.5), is the same as in joins 9 and 11, so CORE-F-1 did not bring it. Not run by me or by the author: setting down a new bench, digging the buried box out, a frame he is still setting down.

Weak points:
- Walks 2 to 10 of the probe are FORCED: he is put back where he woke. Only walk 1 is the game's own first walk.
- The probe walks the way rule's line, sprinting or walking. It does not sprint in from the side, so it does not try Coder 6's STAND-1 place (-19.2, -153.9). Stands 0 here says nothing about that place.
- A hang is told from a stand by the free climber's own OnWall inside the 3 s. If the climber is wrong about itself, so is the probe.
- Putting him back does not refill stamina: walks 8 to 10 start at 100, 100 and 91 only because the walk before ended there. Printed per walk.
- "Half with the rifle" is run as two runs of ten: ten with the rifle in his hands, ten without. So 20 walks, 10 sprinting and 10 walking.
- One run of each, seed 1 only, batch, not a quiet round. No window run.

The ten walks, seed 1 (hull10_before_the_mend_rifle_seed1_red_13_hangs.txt, join17_hull10_*.txt):
| run | hangs | stands | arrived | time per walk |
|---|---|---|---|---|
| before the mend (743659fa7 + the probe), rifle in hand | 13, in 9 of 10 walks | 0 | 10 of 10 | 21 to 57 s |
| with the mend, rifle in hand | 0 | 0 | 10 of 10 | sprint 21 to 22 s, walk 30 s |
| with the mend, no rifle | 0 | 0 | 10 of 10 | sprint 21 to 22 s, walk 30 s |
Before the mend the hangs were at (-20.4, -153.1), (-21.3/-21.4, -153.6), (-21.7, -153.6); each over 8 s with W held, freed only after the probe pressed D. With the mend none of the three places stops him. Sprint stamina 100 -> 75 in every sprint walk.

Seed 1 on the merge, batch (join17_*.txt, join17_exception_counts.txt: 0 in all ten logs):
| gate | result |
|---|---|
| night (cw34) | PASS, 7 ok; check 7 green: 42.9 m in 22 s, stuck 0 times |
| the loader's gate (cw41) on today's file | PASS, 9 ok, band off (the run's tag still reads join10) |
| first black | PASS, 4 ok |
| death, restart, thaw, raid | PASS, 78 ok |
| rifle | PASS, 20 ok |
| sound | PASS, 20 ok |
| gaps | PASS, 4 ok |
| axe + the walk-off | PASS, 22 ok |

The Checker on join 17 (PASS WITH NOTES, main c71d0b376), corrections to the lines above:
- No climb was run on the merged code. The merge changes the climber's own two files, and the author's climbs were run on a branch cut before the ice and core F joins (Walker.cs, MoveAct.cs, MixClimberWorld.cs, FreeClimberMore.cs differ there). Coder 6's full climb gate on 108674581 would close this.
- The run without the rifle has no run before the mend. The 13 hangs are from the rifle run only.
- "No rifle" means not drawn: that log says "handed to him, not out". The gate's own line at 20:01 in that log still says "the rifle in his hands"; that line is wrong for that run.
- "Each over 8 s, freed only after the probe pressed D" holds for 12 of the 13. Walk 1's hang got the night gate's side step after 2.5 s.
- My stamina reason was wrong. The walks before 8, 9 and 10 ended at 100, 92 and 78, and those three started at 100, 100 and 91. He gets stamina back between walks (the 1 s wait and the 1.5 s after he is put back).

## Join 18: CORE-WORDS-1 (the line over the bar names the core while F is the core's), 12-27

coder4/core-words ea23c53a5 (game code 80c4246af), ordered by the Lead, Checker PASS WITH NOTES (main 98121986a). Merge abbd1b2a1. No clash. Compile: 0 errors.
Game code it brings: Core/FKey.cs, Swarm/SwarmSleeper.cs, Loop/LoopCraft.cs, Camp/Expedition.cs, Camp/FrozenDead.cs, CrashWatch/ClothesTeach.cs; and the newer hold gate (Editor/CwProbeCoreF.cs, 147 checks).
Added by me on the Lead's word: a check at the end of the hold gate (Editor/CwProbeCoreAfter.cs, one call line in CwProbeCoreF.cs before its result line). After a hold on the core is over and the crosshair is off it, the core's claim on F is off, the clothes teaching line comes and one craft line comes. Two holds: 0.6 s that takes nothing, and the whole hold that takes the core. Ten checks.

Weak points:
- The after-hold check's first run was RED by my check's fault (kept: join18_hold_gate_after_hold_first_try_red_by_my_check.txt). It judged the sleeper's own "aimed" mark, which the game does not write again once the core is taken. The claim asks "not taken" and "aimed this frame" beside it, and F was the core's for 0 frames. Mended: after a take only the claim is judged; the left-over mark is printed. I found nothing else in the game that reads the mark; said here in case someone later does.
- FORCED in that check: the bench ghost is put 1.5 m behind him by the gate; for the craft line its wood count is set to 0 and the setting down is started by the gate.
- "One craft line" is the bench's "left mouse or F: set the bench here" only. The dig, box and soldier lines after a hold are not run here.
- The seed 1 round ran on abbd1b2a1, before the after-hold check was added. The check adds gate code only; the hold gate was run again with it. The other seven gates were not.
- One run of each, seed 1, batch, not a quiet round. Nobody has looked at the lines on a screen.

Seed 1, batch (join18_*.txt, join18_exception_counts.txt: 0 in all):
| gate | result |
|---|---|
| the hold gate (-cwCoreF), as merged | PASS, 147 ok |
| the hold gate with the after-hold check | PASS, 157 ok |
| first black | PASS, 4 ok |
| death, restart, thaw, raid | PASS, 78 ok |
| night (cw34) | PASS, 7 ok; 42.4 m in 22 s, stuck 0 times |
| rifle | PASS, 20 ok |
| sound | PASS, 20 ok |
| gaps | PASS, 4 ok |
| axe + the walk-off | PASS, 22 ok |
After-hold lines, both holds: line over the bar "the bench: thin dead wood 1 / 4", then "left mouse or F: set the bench here"; F the core's for 0 frames.

The Checker on join 18 (PASS WITH NOTES, main 9b7bbf714), corrections to the lines above:
- "I found nothing else in the game that reads the mark" was wrong. Hud/World/WorldHud.cs line 264 reads the sleeper's Aimed too. It also asks "not taken", so the left-over mark does no harm there.
- The after-hold check has never been shown to catch a claim that stays on. Its one red came from the left-over mark, and there is no control run with the claim held on.
- The clothes line was read only with the forced bench ghost under his crosshair. It was not read without a bench in his aim.

## Join 19: GUN-KEEPOUT-1 (the round no longer stops on his own body keep-out capsule), 12-27

survival/gun-keepout-1 0553ec26b, released by the Lead, Checker PASS (main 7166c0819). Merge 8290b9fd8, on top of join 18. No clash. Compile: 0 errors.
Game code it brings: one condition in Loop/GunPlay/LoopGun.cs (Mine: a collider named "body keep-out" is his own). Gate code: the fired-round case in Editor/CwProbeHullCam.cs (-cwCamFire).
This round is the only proof of the three together (the play branch, CORE-WORDS-1, the gun mend); the Checker did not test them combined.

Weak points:
- The fired-round case on seed 2 read 0 turns with the aim point on the capsule. So with the mend the fault does not show; I did not run the case without the mend on my side to see it red here (the author's page has that: exit 1, 3 FAIL before).
- Seed 4 at 45, the other place named, was not run by me.
- The mend goes by the collider's name. Any other collider named "body keep-out" would be passed through by the round too; I know of one such, his own.
- In one hull turn the round ends 0.03 m from the gun's aim point but 31 m from what the eye has under the middle. The gate says that is the camera standing off his shoulder, another matter; it is not judged here.
- GunPlayGate (Coder 5's own gate) was not run by me.
- One run of each, batch, not a quiet round. No shot was fired by hand.

Batch (join19_*.txt, join19_exception_counts.txt: 0 in all nine logs):
| gate | result |
|---|---|
| rifle, seed 1 | PASS, 20 ok |
| fired rounds in the hull (-cw31 -cw38 -cwCam -cwCamFire), seed 2 | PASS, 3 ok; 12 rounds, ended on his capsule 0, the stand-in enemy hit in 6 of 6 |
| the hold gate with the after-hold check, seed 1 | PASS, 157 ok |
| first black, seed 1 | PASS, 4 ok |
| death, restart, thaw, raid, seed 1 | PASS, 78 ok |
| night (cw34), seed 1 | PASS, 7 ok; 41.8 m in 21 s, stuck 0 times |
| sound, seed 1 | PASS, 20 ok |
| gaps, seed 1 | PASS, 4 ok |
| axe + the walk-off, seed 1 | PASS, 22 ok |

The Checker on join 19 (PASS WITH NOTES, main 8efb372f9), corrections to the lines above:
- The hull turn with the 31 m is seed 2, turn 0. It is the known aim fault from the Checker's GUN-KEEPOUT-1 check; the Lead has put it with CAM-TIGHT-1 (add 525).
- "The stand-in enemy hit in 6 of 6": in that turn the gate set the enemy at 6.1 m, in front of the wall that stops the round. By the Checker's reading an enemy behind that wall would not be hit.
- Coder 5's later mend of GunPlayGate (09fea1c91, gate file only) is not in this join.
- The missing red run is a smaller gap than I wrote: seed 2 at 45 was red on Coder 5's branch before the mend, and here it aims at the wall the eye sees.

## The 15-minute load window on fa3e69eb4, seed 1, 12-27: a LOADED run, accepted by the Lead in place of the quiet window

Probe: Editor/CwProbeQuiet.cs (-cw38 -cwQuiet15), gate code only, on top of fa3e69eb4. Batch, 640 x 480. File: load15_loaded_run_seed1.txt.
The PC was never quiet in a 45-minute watch (15:38 to 16:24): other coders' Unity used 55 to 120 CPU s in every 30 s. During the run four other Unity processes were up and at least one worked (218 CPU s). So frame times and the first black are LOADED numbers and not to be quoted.

Weak points:
- FORCED: warmth and health held. W held on a turning view (a wide circle, 1044 m walked), standing every 4th minute. No fight, no fire fed, no thaw, no raid in the window.
- Batch at 640 x 480, not the window he plays in. Memory of the graphics driver would differ at his size.
- The process memory line read 0 (my reading failed); the Unity counters are given instead.
- The last minute's own line is not printed (14 of 15); it is in the whole-window line.
- One run.

Numbers:
- Exceptions: 0 in the run. No hang; the run ended by itself. He was alive at the end; the clock went 20:00 to about 10:00.
- Memory, start -> 5 min -> 10 min -> end: managed 128 -> 143 -> 149 -> 146 MB (after a collect). Unity allocated 726 -> 803 -> 826 -> 853 MB. Unity reserved 1533 MB, flat. Graphics driver 283 -> 551 -> 621 -> 756 MB.
- The graphics memory grew 473 MB in 15 minutes and was still growing at the end. Not explained here: new ground drawn as he walks, or something not given back. A fact for the Lead; not judged.
- Loaded, not to be quoted: first black 26.1 s from the rig's first frame (scene in after 15.6 s). Whole window: 63574 frames, mean 14.2 ms, middle 12.4, 95% 25.2, 99% 45.8 ms; over 100 ms 58 frames, over 500 ms 2.
- Two long frames: 3398 ms in minute 3 (about 23:38 on the clock, 27 m from the start) and 570 ms in minute 5. On a loaded PC; cause not read.
Not measured: a quiet PC; his window size; the raid, the fire, the fight; seeds other than 1; longer than 15 minutes.

## Memory after the load window, 12-27: a standing-still run and the walk again with counts by name (seed 1, batch)

The Lead's call: the growth does NOT hold the first play (about 0.45 GB of graphics memory per km of new ground, against a 16 GB card). The mend and the unnamed 380 MB are ordered after the first play.
The Checker's line on the load window (reports/qa/load-15/CHECK.md, PASS WITH NOTES): "0 exceptions" counts exceptions only. The probe does not count other error lines, and its PASS does not judge memory, long frames or the black.
Probe: Editor/CwProbeQuiet.cs. Standing: -cw38 -cwQuiet15 -cwQuietStand. Walk: -cw38 -cwQuiet15. Files: load15_standing_still_seed1.txt, load15_walk_by_name_seed1.txt.

Weak points:
- About 380 MB of the walk's graphics growth has NO named owner. Held meshes grew 89 MB; the graphics driver grew 473 MB. Textures are flat and no render texture is held as an object.
- No ceiling in MB is known. Not measured: whether the growth stops on ground he has fully walked.
- Standing has one step I cannot explain: graphics 283 -> 348 MB between minute 1 and 2, then flat.
- Standing, "Unity allocated" still crept 726 -> 754 MB (about 2 MB a minute). Not explained.
- Both runs on a loaded PC (another Unity used 930 and 645 CPU s). Frame times not to be quoted. One run each. Batch, 640 x 480.
- FORCED in both: warmth and health held. Standing only: the clock held at 20:02 (DayClock.Paused), the view still. The walk's clock ran (20:00 to about 10:00).
- No code changed. Core/SnowPrints.cs is not Coder 3's file.

Standing still, 15 minutes, start -> end:
- Graphics driver 283 -> 349 MB (flat at 348 to 349 from minute 2). Managed 128 -> 129 MB. Unity reserved 1533 MB flat.
- Textures 462 -> 462 (137 MB). Render textures 0 -> 0. Materials 285 -> 285. Meshes 727 -> 1047 (59 -> 64 MB).
- The meshes that came: 301 "Snow prints x,z" tiles (+3.6 MB), 19 "Snow prints sheet" (+1.6 MB). Nothing else grew by name.
- 0 exceptions, no hang. So no leak shows while he stands.

The walk again, 15 minutes, about 1 km, start -> end:
- Graphics driver 283 -> 756 MB; 551 and 621 MB at 5 and 10 minutes: the same as the first walk to the MB.
- Meshes 727 -> 4780 (59 -> 148 MB). "Snow prints x,z": +3751, +54.2 MB. "Snow prints sheet": +208, +24.5 MB. "Ground": +28, +7.7 MB. "Firm": +28, +2.7 MB.
- Game objects 5043 -> 13049: the print tiles, and sticks, twigs, wood segments and snow pads along the way.
- 0 exceptions, no hang.

By reading:
- Ground chunks are given back when they leave the ring (Core/GroundChunks.cs:75, Hide).
- Snow print tiles are not (Core/SnowPrints.cs:705 to 709): a tile gets its object and mesh at its first build; an emptied tile is cleared and switched off; it is destroyed only outside the map (line 93) or on Clear (line 140). Every tile ever touched stays. Ceiling in count: every tile of the map.
- Not a crash and not a leak per second: memory that only grows with ground covered.

Owed after the first play (the Lead):
- The mend, not made: free a tile's mesh and object when it is emptied and far from him.
- The measure that would name the 380 MB: Unity's Memory Profiler snapshot at the start and the end of the walk (package com.unity.memoryprofiler, compared by native object and graphics resource). It lists GPU buffers and textures that are not held as objects. A package is Coder 2's to add.
- A cheaper first cut, gate code only: the same walk with the print tiles' objects destroyed by the probe every minute (FORCED). If the graphics memory then stays near 349 MB, the 380 MB is the tiles' GPU side (vertex and index buffers, larger than their counted size). If it still grows, the owner is elsewhere.
- And the same walk held to one 60 m circle, to see whether old ground keeps growing.

## The Lead's hand gate at 0deec5f51, 12-27: three points from handgate2.log (page only, no code change)

Lines: handgate2_restart4_lines.txt.

Weak points:
- The log has no clock times (started without -timestamps). The order of things is read from frame numbers and game time.
- The play log's own sums do not add up: "paused 15.1 min" against a black of 651.2 s, and "active -13.0" minutes. The pause and resume lines are there; the sums are not to be trusted. Camp/PlayLog.cs is not Coder 3's file.
- Point 1 has no proof by a run. It is steps, and a mend that is not made.

1. The Game view's size. The size named in the Game view's bar ("HUD1 1920x1080") is kept by the editor per project folder, in its own settings, not in git and not set by the start. A gate with a fixed picture size left it there. The start (SleeperStart.Play) does not touch it. So today nothing makes sure; it is a step by hand:
   - In the Game view's bar pick "Free Aspect". Set "Play Mode" to "Maximized" (or press Shift+Space on the Game view). Check that the scale slider reads 1x.
   - Then GE > Play the sleeper world.
   - On the PC and in the project folder the director plays from, this must be done once before he plays; it stays until a gate changes it again.
   A mend that would make sure, NOT made (Loop/Editor/SleeperStart.cs is not Coder 3's file): the start sets the Game view to Free Aspect and maximized, and says the picture's size in the log.

2. Restart 4's long black: NOT a hang. The game was paused because the window had lost focus. That pause is the game's own (Camp/PlayLog.cs:56 to 58: on focus lost, Time.timeScale = 0, "pause (window lost focus)").
   - The editor kept drawing: the frame counter ran from 138852 to 209844 in that black (about 71000 frames) while the game time stood at 539.3 s.
   - At 45 s the black said: "hull night laid False, hull fire 0.00 kW, the rifle not handed out yet". Those steps wait on game time, and game time stood.
   - The play log of that play has "pause (window lost focus)" at its second 0 and "resume (window focus back)" after it; then the world came ready ("the black screen stayed 651.2 real s more ... ready").
   - The other four restarts of that log, with focus: scene in after 12.0 to 12.3 s, black 8.5 to 9.0 s more.
   - What he would see: if he clicks another window while the black is up, the black stays until he comes back. Then it lifts. A fact for the Lead, not judged.

3. The UIElements "ExecuteNonDrawMesh ... System.Exception&" lines: not exceptions and not a game fault. They are stack lines under a URP warning: "Reduced additional punctual light shadows resolution by 2 to make 12 shadow maps fit in the 2048x2048 shadow atlas" (also "6 shadow maps"). The words "System.Exception&" are a parameter type in the editor's own draw call. 14 such lines in handgate2.log, 0 exception lines.
   - The warning itself is the game's: more shadow lights than the atlas holds at full size, so their shadows are drawn at half size. Graphics settings are Coder 2's. Not a bug by itself.

Also in that log, as a fact: left alone at the wake-up spot he died five times, each about 2.3 minutes after the start ("You died (the machines tore you down)"), and the restart came by itself 3.0 s after the line each time.

## START-VIEW-1, 12-27: the start sets the Game view (Loop/Editor/SleeperStart.cs, the Lead's assignment for this one change)

Weak points:
- NOT SEEN. No windowed run was allowed. That the Game view goes to Free Aspect, 1x and maximized, and that the HUD then shows whole, is not proven. The first windowed start proves or breaks it; its log line says what was set.
- The Game view has no public way in. Each step goes by the editor's own names (selectedSizeIndex, enterPlayModeBehavior, m_ZoomArea.m_Scale). A Unity update can rename them. Then the start says "NOT set" in the log and plays as before.
- "Free Aspect" is taken to be size index 0 of the list. That is the editor's order for a PC build target; not checked in a window.
- Setting the scale field may not hold: the Game view can lay its zoom out again. With Free Aspect the editor's own least scale is 1x anyway.
- Only GE > Play the sleeper world (and the command line start) sets the view. The editor's own Play button with the tick "GE/Plain Play starts the sleeper world" (CwPlainPlay) does not.
- The change stays after the Play: the Game view is left at Free Aspect and maximized-on-Play. A HUD gate that wants a fixed size sets its own again.

What changed, editor code only:
- SleeperStart.Play calls View() before the Play: size index -> 0 (Free Aspect), Play Mode -> PlayMaximized (or maximizeOnPlay on an older editor), scale -> 1x. One log line "SLEEPER start: the Game view: ..." with what it was and what it is, or what was NOT set.
- About 30 editor ticks after the Play is up, one line: "SLEEPER start: the picture is W x H; the Game view's window W x H, maximized true/false".
- Batch: nothing is set (no Game view); one line says which of the names this Unity has.

Proof:
- Batch compile: exit 0, 0 "error CS".
- One batch start (start_view_1_batch_names.txt): "GameView True, selectedSizeIndex True, enterPlayModeBehavior True (PlayMaximized True), maximizeOnPlay True, m_ZoomArea True (m_Scale True)". 0 exceptions. So every name the windowed start goes by exists in Unity 6000.6.10f1.
- No gate was run again: gates do not call SleeperStart.Play, and no game code changed.

Known, left alone on the Lead's word:
- The URP warning "Reduced additional punctual light shadows resolution by 2 to make 12 shadow maps fit in the 2048x2048 shadow atlas": graphics settings are Coder 2's.
- Camp/PlayLog.cs sums: "paused" and "active" minutes come out wrong when the window loses focus (paused 15.1 min against a 651.2 s black; active -13.0).

## The Checker's lines on the memory runs and the hand gate log (de95b62b9: PASS WITH NOTES, main fc201d036, reports/qa/load-15/CHECK.md)

1. "Memory that only grows with ground covered" says more than the runs show. The standing run also held the clock and the view still; the walk's clock ran 14 hours and its view turned. The clock or the view could be part of the growth. A standing run with the clock running would settle the clock (not run; the Lead's call).
2. "About 0.45 GB per km of new ground" is per km WALKED, not per km of new ground: he walked loops and came back to 25 to 34 m from the start. The rate is not steady either: 268, 70 and 135 MB in the three thirds.
3. "Paused 15.1 min" does not clash with the 651.2 s black: that play has three more pauses after it. Only "active -13.0" is wrong: PlayLog.cs takes real-time idle (with the pauses in it) from game-time minutes, 2.3 less 15.3. So the sums are off in "active" only; my line "the sums are not to be trusted" was too wide.

## The Checker's lines on START-VIEW-1 (a4894d1f3: PASS WITH NOTES by reading, main 81962b7c3, reports/qa/start-view-1/CHECK.md)

Nobody has seen it in a window. No change asked; whether to mend 1 or 2 is the Lead's call.
1. The director pressed the editor's Play button first on 24 December. CwPlainPlay is on by default, so that button starts the right world WITHOUT setting the view, unless the menu start was used once before in that project folder.
2. By reading, older than START-VIEW-1: in an editor opened with -executeMethod, CwPlainPlay.UnderAGate stays true for as long as that editor is open. If someone stops the Play there and presses Play again, the sleeper switches stay off and the old camp plays. This is the way the hand gate's window was started.
3. SayPicture reads Screen.width from an editor tick, so its "the picture is W x H" may be another editor window's size and not the picture's. The second half of that line (the Game view's window size, maximized true/false) is the Game view's own.


## NIGHT-FIX-1 (27 Dec): wake at the hull, low wind in the starting zone, fire holds better in wind

Commits: parts 1+2 `7a047272c`, part 3 `354f311f3`, the mend after the Checker's first read (next commit). Batch -nographics only. Not seen in a window.

**Weak points first**
- RED: the death gate on seed 3 (`-cw29 -cw36`), 1 FAILED: "his prints are seen by the gate: W held 4 s, he walked 1.0 m; snow changed in 16 of 252 cells". The gate holds W from where he wakes. He now wakes inside the hull and is stopped after 1.0 m. Prints were made. On seed 1 the same check passes (4.5 m). My reading: the gate's walk, not the game. Not mended. File: `night-fix-1/RED_death_gate_seed3.txt`.
- A 24 kW crash fire (the Level Designer's heat stop) burns 3.9 m from his hull place on seed 1 (4.3 m seed 2, 6.6 m seed 3). So two fires are near him at the start: the 9 kW hull fire and that one. Nothing burns within 8 m of the old wake spot. The other crash fires still burn in the open until their hours.
- The axe still lies within 3 m of the OLD wake spot, 40 m from where he wakes.
- The clothes bench (ClothesTeach) is still placed round the old wake spot; its words say "by the fire". No fire burns there now. Not mine to change without word.
- The zone's wind goes by HIS place, not the fire's. A fire left at the hull gets the world's 6 m/s once he is past 600 m.
- Part 2 writes the zone's wind into the night scene's shared settings every frame (the night scene is not mine and has no hook). It is put back when the rig goes; the log says so at every restart and at the end of Play ("CW zone wind: the world's night wind is put back, 6.0 m/s").
- The zone is a distance from the crash (400 m, rising over 200 m more), because the game's land has no zones or tiers. Height is not used.
- He wakes facing the hull fire at 1.3 m. Holding W walks him at it.
- Before this fix he was ALREADY warm at the hull fire (the cut "before" night: feels +7 to +8, warmth 100, shelter 0.92). He died at the open fire 40 m away. Part 1 alone moves him to the warm place; parts 2 and 3 add margin.

**Numbers (Lead stand-in, director tunes; marked so in numbers.csv)**
- `zone.start.wind_night_ms` = 2 (new row; the world's `world.wind_night_ms` stays 6).
- `fire.wind_heat_ms` = 10 (was 6.2).
- In code settings, not in the sheet: the zone's reach 400 m and edge 200 m.

**The one "after" night**, seed 1, held at his hull place 1.3 m from the hull fire, fed one pile piece when the fire fell under 60% of its first heat (5 pieces in the night, 3 left of 8). FORCED: held in place, health held at 100. (Corrected 30 December: this said "patrol and search off". The probe set that switch too late, after both were laid, so the night patrol very likely came. The saved file keeps only the probe's own lines, so it cannot show it.)
- Open wind in the night phase 2.0 m/s (before 6.0). On him 0.4 m/s (before 1.3), shelter 0.92.
- Fire heat kept 0.96 (before 0.82).
- Feels-like in the night phase +8.7 to +18.2. Warmth 100 from 23:36 to 07:12. 0 exceptions.
- File: `night-fix-1/after_hullfire_fed_seed1.txt`.

**Start and restart** (`night-fix-1/gates_start_restart_seeds123.txt`)
- First black gate (`-cw38 -cwFirstBlack`, Alt+R twice): PASS on seeds 1, 2, 3. Every start and restart logs "he wakes at his hull place ... 1.3 m from the hull fire".
- Death gate seed 1: PASS (die, restart by itself, thaw, lock, raid). Seed 3: 1 FAILED (above).
- Hull gaps with him standing at the hull (the Checker's point 1): seed 1 +0 cells (24), seed 3 +1 (25), seed 2 +30 (236). Seed 2 gave the same +30 to 236 this morning with him 41 m away (j15_ice_2), so standing there adds none.
- HUD: no gate looked at the HUD after this change. Not checked.

**Not run** (the Lead cut the proof): the never-fed night, the "after" night at an open fire, the full "before" pair at the hull (one was cut at 05:00), seed 2 death gate, the gates that walk from the wake spot to the hull (cw34, cw30, cw44 and others).

**The Lead's rulings, built (27 Dec, late)**: the axe and the clothes bench follow the new wake spot; he faces his way out. Compile clean. File: `night-fix-1/after_move_start_and_clothes_seeds13.txt`.
- Axe: on his own way out of the hull, 1.4 m from where he wakes on seed 1 (at -22.8, -152.8), 1.5 m on seed 3 (at 36.3, -104.5), 4 deg off his first view, 2.6 m and 2.1 m from the hull fire.
- Bench: placed round his hull place under open sky. Seed 1: at (-24.1, -151.2), 3.0 m from where he wakes, 4.2 m from the hull fire. Seed 3: not seen (the bot froze before it had the cloth).
- Facing: his way out to the pile (the Lead's ruling: stays). Seed 1: 160 deg off the hull fire, so the fire is behind him. Seed 3: 95 deg off.
- Rifle and spare magazines already lie at the hull's mouth; not moved. Search places, cases and cloth are the wreck's own places; not moved.
- Start + Alt+R twice after the move: PASS on seeds 1 and 3, 0 exceptions.
- KNOWN, not for tonight (the Lead): on seed 3 a snow berm (COL_BERM_Wedge_Nose_Open) lies 0.87 m ahead of him at knee height on his way out. It is the likely stop of the red death gate check. After his play: the way out from the hull place must be clear of berms on every seed. Seed 1: the ground rises 1.53 m ahead at knee height; nothing at chest height within 4 m.
- Clothes gate (`-cw40`), seeds 1 and 3: RED, the bot froze (seed 1 while cutting the trunk for the bench, seed 3 while searching for cloth). A frozen bot is not a fault by itself. CORRECTED: an earlier run does exist, seed 1 on 25 Dec 01:53 (Logs/cw40_1.log): clothes on at 235 s, 0 FAILED, stuck 0 times, walked 245 m. Tonight on seed 1: froze, 3 FAILED, stuck 6 times, walked 813 m. Two days of merges lie between, so the wake move is one possible cause, not a shown one. Other reds besides the freeze: seed 1 "4: the cloth is on the standing tree" and "5a: the whole tree is at the bench in one trip"; seed 3 "3: the cloth on him is gone once taken (3 -> 3 marked)". Not rerun tonight (the Lead). Cloth on seed 1 lies in 4 places; the gate measures them from the OLD wake spot: 17, 32, 34 and 43 m ('nose: pilot'). From the hull place: not measured.
- Axe height (the Checker's send-back, mended): the axe is never laid under the fine ground. Seed 1 log: "0 cm above the ground" (was -35 cm). Start + Alt+R seed 1: PASS, 0 exceptions. No picture; whether a part of the axe model still sinks is not seen.
- Death gate seed 3 after the facing change: still 1 FAILED, "W held 4 s, he walked 1.0 m". Facing his way out did not free him; the berm 0.87 m ahead is the likely stop. Known, for after his play.
- Patrol (the Checker): the first patrol comes 45 s after he takes the axe or 75 s after waking. With the axe beside him it can come up to 30 s sooner than before.

## 28 Dec: the night of fast orders (the director's word: no Checker, no gates, no nights; compile clean, push, tell the ids)

Written after the fact, from the commit lines. Every line here is batch on the home PC, seed 1 unless said. Nothing here was seen in a window by me. Seeds 2 and 3 were not run for any of it.

**Weak points of the whole night, first**
- Most items had one seed 1 start run (start + Alt+R twice) and nothing more. PLAY-FIX-1 was compiled only.
- The gunshot search (OWN-JOB-1 part 2) is not proven end to end: each time the machines saw him on the way and attacked.
- The 'will not catch' mend is not seen in a run.
- Machines were shown to reach and bite him at the hull fire, F7, F6 and F3 only. F1, F2, F4, F5, F8, F9 were not tried.
- With every drift bank closed to machines they could not bite him at the hull fire. The cause is not found. Banks within 5 m of the hull fire are left open to them as the way round it.
- Raid machines were not run with the ground rules.
- F7 has no hull plate: its sticks still end under the soot sheets (Art's drawings; noted, nothing changed).
- F6 flung sticks (his play): a finding only, cause not shown.

**PLAY-FIX-1** (9eac8b902, f62ea9ed5, 4a175c503; compiled only, on the Lead's word)
- Hull fire wood laid on the surface he sees. Frost and ice drawn under the HUD. Dead trees and lying wood round his hull place by rule and seed (rows `zone.start.trees_*`, `lying_*`, Lead stand-ins).
- The wind where he stands, in whole knots, under the ring at the top centre.
- The starter weather's wind and air are set on the frame's blended values (through the 6 s dusk blend the open wind stood near -14 m/s and the air about 6 C too cold).

**PLAY-FIX-2** (14b747042): a crash fire with the drawn model over or beside it moves to open sky within 3 m, behind the black. Seed 1: F6 moved 1.5 m, F4 0.5 m. Start PASS.

**PLAY-FIX-3** (e33d8f9fa): the hull was solid already; what lay over the fire was soot sheets hanging up to 47 cm over the floor. Wood was laid on the top he sees. Start PASS. (The hold of fed wood was later taken out by FREE-WOOD-1.)

**PLAY-FIX-4** (bf2cc2666): soot sheets pressed to 3 cm over the solid and cut at the fires; start wood under a drawn face goes to open ground or onto the solid top. 0 of 83 under a face on the first start, 2 of 83 after a restart. Later runs: 3 to 5 of 83, changing from run to run.

**PLAY-FIX-5** (122b0f749): merge of STEP-OVER-1 (d0d9fbdb9): he walks slopes up to 60 degrees.

**PLAY-FIX-6** (0fcc33691, 3502bc03b)
- Longer start fires by start wood only: hull fire 9 game hours of flames, F6 8, the others 6 to 11 by seed.
- Patrol visits in the night: built and run with 2; set to 3 on the Lead's word, compiled only.
- Falling flakes die on the first solid (none under a roof). A long piece's prompt sits at its nearer end. Places to search within 40 m doubled by seed (seed 1: 4 to 8).

**NIGHT-DEATH-2** (2f69bbd4a, 02bea1483; logging only): 'CW fire log' every 10 s, a line when flames or the last ember die, a line per fed piece. The play log reads the fire nearest him.

**WARMTH-SWING-1** (aaa275072, ecfc93708): 'CW felt log' every 10 s with every part of the felt number. The mend: the wind stood one frame on the wanted wind and the next on the weather kind's own (15 m/s in the night's blizzard). After: dusk 0.5 m/s, night rising to 2.0 in 30 s and steady.

**FEED-LAG-1, FEED-LAG-2** (6af6b8659, cca43d9f0): working out a fed piece's place took 101 to 215 ms at the hull fire; after 5.18 ms. (Its aim-point rest and ease no longer run since FREE-WOOD-1; the faster read of the drawn model stays.)

**SLOW-SPOT-1** (86cc3db4e, 43738f3bd; measure and logging only): nothing mended. The Lead's rule stands: mend nothing until his rows are in.

**FREE-WOOD-1** (6c7cab6e4; the director: "Yes, free wood"): wood he lets go at any fire is a free body. No worked-out place, no turn, no ease, no hold. LOCKED as he played it on 87674aa49.

**FREE-WOOD-2** (87674aa49; the director: "rule 1 take out"): the hull fire's start wood is laid, then left free. The ember hold stays. Unfed night: flames died at clock 1657 free against 1693 held.

**OWN-JOB-1 part 1** (fb8bc17c5; the director: machines do their own job, attack only on sight): a seeded route round the crash; curious at a fire; attack only on sight after a 1.5 s stop and turn; back to the job after 10 s unseen. Numbers in `patrol.*`. Night run 0 exceptions.

**SHEET-FIX** (074187fb2): five of my new rows had a comma in the note. That made 6 cells and put the game on the last good file. My fault. Rule since: every row 5 cells, no comma in a note. The start check now FAILS on a refused sheet.

**HULL-SOLID-1 part 1** (5d7e8568c; "it walk through the hull wall", "Yes, add more"): the wreck's solids are closed ground on the machines' map. Patrol machines alive capped at 6 (`patrol.alive_max`). A floor fill under the hull plates is in but OFF: it did not keep the wood on the plate.

**HULL-SOLID-1 part 2** (14ba97dc9; "the stick seem to fall under the hull"; the Lead's grant for one hook in FireScene/WoodFireRig.cs line 184): the fire's rest rule knew only the terrain as floor. A scene can now name a solid floor over the ground. A plate lies over the ground at 2 of 10 fires (the hull fire, and the fire at (-2, -94)). Start sticks rest on the plate. A fed piece rests 3 cm from hot wood at the hull fire and at F7. Nothing is placed, held or lifted.

**ENEMY-GROUND-1** (e443c9555; "the enemy need to path find and sink in snow the same as player"; "yes machine go round banks for now")
- One switch, SwarmRig `groundRules` (off = as before). Snow leaves them 75 % of their speed on seed 1's start ground; drawn 20 cm sunk; 8713 cells cost more.
- Banks and berms are closed to them, except within 5 m of the hull fire.
- Health free at the hull fire: all banks closed 0 and 1 bites in a night; banks open within 5 m 15 bites, dead at 23:10.
- Swarm files touched under the narrow grant: Swarm/SwarmRig.cs only (settings, cell cost, step cost, speed on slope, the draw lowered).
- Four rows `enemy.*`. Systems' master sheet does not have them yet.

**Per-fire probe** (in 9b6482daa; `-cwAtFire <name>`, health free): F7 13 bites, dead 22:36. F6 14 bites, dead 22:50. F3 13 bites, dead 23:37. No rule change was needed.

**OWN-JOB-1 part 2** (9b6482daa; the Lead's structure rule): the search is ONE behaviour driven by points of interest. A new source is one line: `CrashWatchPatrol.Raise(kind, where)`; a kind carries its numbers. Fire and Shot are the two kinds. The fire search reads as before (5 of 5 places in 57 s). Nine rows `patrol.*`. Open: a seen point has no line-of-sight test and is noticed only at every second route point.

**START-FREEZE** (7e0de4f54; after Coder 2's LAG-1, reports/coder2/lag-1/README.md)
- One switch, `startBehindBlack` (on; off = as before).
- The black also waits for the work done 2 s after the hull night is laid and for the extra finds. The lift's own work runs two frames before the picture. The patrol's wreck read runs in those frames; its reach reading is spread over frames.
- Frames over 100 ms after the picture, batch: before 817, 313, 100, 164, 146, 143 ms; after none of mine.
- The black stays about 1.5 s longer. Same fires, same places, same wood groups.
- Not moved: the sheet's flame check (about 30 ms a frame for some time after the start).
- Not measured on the laptop. LayHullNight was already behind the black; if it was seen as a freeze there, that is not explained.
- Check line: 'CW long frame: N ms, T s after the black lifted'.

**Still owed**
- The seed 3 correction to an earlier line of this page: I no longer have which line. The Lead must name it.
- Clothes bench reach proof, seed 1. Seeds 2 and 3 for PLAY-FIX-3, 4 and 6.
