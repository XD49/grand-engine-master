# ENEMY-GROUND-1 step B: what was built (29 Dec 2026, Enemy Coder)

Branch `office/enemy-ground-2`, on trunk 9a46e28b2. Step A (how the machines met the ground before) is in [README.md](README.md). **With every switch off, the game plays as today.** Runs: seed 1, and seed 19 for open water; no window, no graphics card.

## What it is

- **One shared ground call** (`Swarm/SwarmGround.cs`): "is this spot closed to a machine, and how slow is it there". The swarm machines and the charger both ask it. A machine type says what it is in numbers (`GroundFeet`); no type is named in the code. It reads the land only through the land's own calls.
- **Scenes hand over their solids** (`SwarmSolids.Hand`). No scene does yet: the crash site still answers through its old hook, which keeps working.
- **Five switches, all OFF**, in `reports/gate/SWITCHES.md`: `enemy.slope_every_frame`, `enemy.slope_stretch`, `enemy.trail_reread`, `enemy.water_closes`, `enemy.packs_snow`.
- **Four number rows** in `numbers.csv`: `enemy.charger_snow_share` and `enemy.charger_slope_share`, both 0 as today (the director, 29 Dec: snow does not slow the charger, so its snow share stays 0), and `enemy.charger_wade_m`, 0.6, used only with `enemy.water_closes` on. **0.6 m is a stand-in:** the height of its body's underside over its feet. The fourth is `enemy.charger_pack_share`, see "The charger's lane".

## Proven by the gate

`gate.txt` (passed) and `gate_red_ground_off.txt` (the run with planted faults: 11 checks failed, as they must).

| check | result |
|---|---|
| OFF equals today, the map: old formulas against the new call | 0 of 16,384 cells differ (closed, height, snow cost) |
| OFF equals today, the speeds | snow 0 of 2,231 differ; uphill 0 of 200 rises differ |
| The charger's rule at shares 1, against the version before | rounding only: 0.0000001 at most |
| The crash site's solids handed over, against its own rule | 0 of 16,384 cells differ (729 closed); at the rocks themselves 0 of 253 places differ (173 closed) |
| Deep snow slows a machine by its share | speed ratio measured 0.878, rule 0.877 |
| A machine goes round a drift bank | 0 frames inside it, 7.1 m off the straight line |
| No SHEET REFUSED line | none |

**The unfinished walks were the check's fault, not the game's.** The gate never ran the walk routine at all. Mended.

## Each switch on its own

One switch on, the other three off. Each has a planted fault: the same question asked with the switch left off, which must fail, and does.

| switch | what was asked | result |
|---|---|---|
| `enemy.slope_every_frame` | up a 20 degree hill it keeps to his slope rule all the way | 1.000 of the rule; switch off about twice as fast as the rule (10 m in 9.79 s, 4.92 s today) |
| `enemy.slope_stretch` | at the map's square edges the hill counts as less steep, by his stretch | 11 of 11 edges; switch off 0 of 11. **He will not see it on its own:** about 4.8 s against 4.9 s |
| `enemy.trail_reread` | see "Easier each pass" | |
| `enemy.water_closes` | see "Deep water" | |

### Easier each pass (`enemy.trail_reread`)

The machines' map counted snow in whole points, so a trail walked once, three times or six times all cost 0. With the switch on it counts in twelfths, and it asks the same ground call, with the same snow share, as the machine's own speed. Off, it is whole points as today.

Seed 1, 20 cm of loose snow, his own pack rule, the real shares. Time over 12 m:

| his passes | loose snow left | price on the map, a metre | from 2 m beside it | from 3.5 m beside it |
|---|---|---|---|---|
| 0 | 20.0 cm | 0.667 | 7.35 s | 7.35 s |
| 1 | 9.0 cm | 0.250 | 6.53 s | 7.34 s |
| 3 | 1.8 cm | 0.083 | 5.66 s | 5.66 s |
| 6 | 0.2 cm | 0 | 5.53 s | 5.53 s |

After 6 passes it saves 1.82 s of 7.35 s (25 %).


- **With the switch off** beside an 8-pass trail: 7.34 s from 2 m and from 3.5 m, nothing gained. With the switch off and the map only read again: 7.33 s. So the gain comes from the finer prices.
- **Where the steps run out:** one twelfth is the smallest price. Here 3 passes still cost one twelfth and 6 cost nothing, so every step down shows. After that more passes change nothing. In thinner snow the steps run out sooner. The check asks only that the price falls from 0 to 1 and from 1 to 3 passes, and never rises.
- **It can be 3 s behind:** the map reads the snow every 3 s. Away from his trail, near the crash site, a few squares had changed a little since the last reading (6 squares in this run, by 1 to 3 twelfths). Right after a reading every square is right. Loose snow was still dropping at two of them; **what lowers it there was not found.**
- **Not everywhere:** the map reads each 1 m square at its middle, so a machine can still walk along a trail's edge and gain little.
- **What it costs:** one whole rebuild of the way map takes 3.12 ms (3.18 at most) with the switch on, 2.68 ms (2.72 at most) with it off, spread over frames at 0.8 ms a frame at most.
- **Still two sources:** the map prices slopes and walls with its own numbers. Only the snow price is shared.

### Deep water (`enemy.water_closes`)

Seed 19, a 35 m line through a lake, deepest 0.68 m. (Seed 1 and seed 40 have no open water on the patrol's map.)

| | switch off | switch on |
|---|---|---|
| Swarm machine | through the deep part, there in 18.7 s | round it, there in 17.2 s; never in a square deeper than its belly (0.63 m) |
| Charger, walking | through, there in 39.6 s | round it, there in 46.5 s; never deeper than 0.60 m; 5 changes of turning side |
| Charger, he stands still in the deep part | comes at him after 2.4 s | stops at the edge 3.9 m from him, faces him, and stands still for the last 43.9 s of 45; no change of turning side |
| Charger, he then comes round to its side | | charges again after 2.4 s |
| Charger, a charge at the water | runs in | stops at the edge |
| Charger, a wall piece on dry ground | smashes it | smashes it |
| Charger, the switch turned on while it stands in 0.68 m | | walks out in 7.8 s |

- **Before this:** the charger asked the shared call only for its speed, never "is it closed", so it walked and charged along the bottom.
- **Now, with the switch on:** it asks the same water rule as the swarm. Walls, rocks and trees are still its own business, so it breaks walls as before.
- **Water in its way:** it looks once for a dry way within 24 m and walks it. If there is none it stops at the edge, turns to face him and waits.
- **When it looks again:** he has moved 2 m, or 10 s have gone by (ice may have closed the water). One look takes 2.0 ms at most, in one frame, never more than once a second.
- **It does not wind up at him across deep water**, so a lake between them keeps him safe from its charge.
- **What is left:** a lake that needs a longer way than 24 m stops it, even if a way exists. It also plans round water only, not round walls or rocks; if one holds it for 5 s on the way, it gives that way up.

### The charger's lane (`enemy.packs_snow`)

The director, 29 Dec: the charger is not slowed by snow, but it packs it for us. With the switch on it presses the snow where it walks and charges, with his own pressing code, in the one snow layer. A machine type says how hard it packs in one number (`GroundFeet.PackShare`); the swarm's is 0. The charger's is the row `enemy.charger_pack_share`, 0.9: the share of the loose snow one pass presses. **0.9 is a stand-in;** his own pass is 0.55.

One charge through 60 cm of loose snow (seed 1, `gate_lane_seed1.txt`; the snow set to 60 cm by the gate, 20 cm lies there):

| | switch off | switch on |
|---|---|---|
| Loose snow on its line, the first 22 m | 60 cm | 6 cm |
| The surface at the lane's middle | as it was | 32 cm lower; the drawn cut is 38 cm |
| His speed by his own snow rule (computed, not walked) | 0.82 m/s beside it | 2.01 m/s on it |
| A swarm machine sent 3 m beside it, `enemy.trail_reread` on, 12 m | 19.1 s | 7.0 s, it goes over to the lane |
| A frame during the charge, average (two charges with it on) | 4.8 ms | 5.2 and 5.6 ms |
| The worst frame | 11.1 ms | 18.0 and 19.1 ms |

- **The lane is about 2 m wide**, the width of its body.
- **What it costs:** 0.88 and 0.95 ms a frame more at 60 frames a second, in two charges (4.28 before 29 Dec, evening, when it pressed every frame). It now presses once 1.5 m lies behind it (`packEveryM` in its settings; 0 = every frame) and the rest when it stops, and draws fewer, wider-spaced discs. Most of the cost was the ground and the prints being drawn again each frame. One press takes about 6 ms in its own frame, so that frame is longer. No window, so the picture's own cost is not in it.
- **The gate measures the first 18 m of the lane.** Past about 22 m the snow it sets by code did not hold evenly (0 to 158 cm before any charge); why was not looked for.
- **Past 22 m** the gate's 60 cm did not hold: 0 to 158 cm lay there by the time of the charge. Why was not looked into. The gate's own average (58 to 5.8 cm) includes that stretch.
- **Saved:** after F5 and F9 the lane is there, its loose snow and its surface within 0.0 mm along 30 m (the gate saves, wipes and loads). F5 and F9 are the debug save of the loop scene (`One/OneRig.cs`).
- **The one 6 ms press is not spread over frames.** Every extra frame that presses also redraws the ground: at 1 m steps that is 1.26 ms a frame, at 0.4 m steps 1.90, against 0.88 now, and one small press alone still peaks at 3.9 ms.
- **Only the charge was measured.** Walking presses through the same call.

## Measured, not judged

- **Charger over 12 m of 20 cm snow:** 5.5 s today, 7.6 s with its shares at 1.
- **Run-in to him from 45 m:** 37.8 s on average with the four switches off, 40.2 s with all four on (one run each, 5 machines of 6). These machines only run. **Bite times were not measured.**
- **Open water on seed 1:** none on the patrol's map. So `enemy.water_closes` changes nothing there.

## A fault found in today's game (nothing changed)

**A machine can get stuck at a wing piece of the wreck.** Sent from (-23.4, -109.2), one of six stood at (-23.4, -122.1), 32 m from him, for the rest of the 75 s, still trying to run. Same with the switches off and on. In one earlier run a second machine also stopped 4.3 m from him, at the snow plug by the nose; not looked into.
- **Seen:** the solid there is `WING_Piece`. The machines' map calls the cell open. The crash site's body rule had pushed the machines sideways 43,929 times by then.
- **Likely cause, not proven:** the two rules read different heights. The map looks for a solid 0.35 to 0.95 m over the ground (`WreckAt`); the body rule looks from 0.20 to 1.15 m (`BodyIn`). A wing edge between those is open on the map but shut to the body.
- **Not known:** whether the real patrol frees itself. The gate's machines have no hunting or leaving behaviour.
- **Owner:** `CrashWatch/CrashWatchPatrol.cs`, Coder 3.

## For Coder 3: the lines that hand over the solids

In `CrashWatch/CrashWatchPatrol.cs`. The gate makes these same calls from outside; the file itself has not been changed or tried this way.

1. Where the wreck is read, just before `Swarm.SetSite(Swarm.Site)`:
   ```csharp
   SwarmSolids.Hand(this, "wreck", r.CrashRoot, null, SolidRule.Body, c => BankOpen(c) || c.name == "HULL_floor_fill");
   if (r.BenchSpotSet) SwarmSolids.HandCell(this, "bench", r.BenchSpotAt, 0.5f);
   ```
2. In `RocksTick`, just before its `Swarm.SetSite(Swarm.Site)`:
   ```csharp
   SwarmSolids.Hand(this, "rocks", null, rockCols.ToArray(), SolidRule.Rock);
   ```
3. In `MakeSwarm`, take out `Swarm.Blocked = RockAt;`. Keep `RockAt` itself: the reach and opening read-outs use it.
4. When the patrol is destroyed: `SwarmSolids.Drop(this);`

Note: the probe flags `WreckBlocks` and `RocksBlock` act inside `RockAt`, so they would no longer reach the map. If the bench spot can be set after the wreck is read, hand it over there too.

## For the director to look at

With one switch on at a time:
- `enemy.slope_every_frame`: do machines slowed on a hill look heavy, or stalled?
- `enemy.trail_reread`: is it good that they come along his own trail, sooner the more he has walked it?
- `enemy.water_closes`: does the charger look right, standing at a lake's edge and facing him? Is it good that deep water keeps him safe from it?
- `enemy.packs_snow`: does the lane read as made by something heavy? Is 0.9 right, and the width?

## Not proven

- How any of it looks or feels.
- The charger at other lakes than the one on seed 19, and at the edge of a hole in the ice.
- The trunk gate has not been run on this branch.
