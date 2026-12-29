# ENEMY-GROUND-1 step B: what was built (29 Dec 2026, Enemy Coder)

Branch `office/enemy-ground-2`, on trunk 9a46e28b2. Step A (how the machines met the ground before) is in [README.md](README.md). **With every switch off, the game plays as today.** All runs: seed 1, no window, no graphics card.

## What it is

- **One shared ground call** (`Swarm/SwarmGround.cs`): "is this spot closed to a machine, and how slow is it there". The swarm machines and the charger both ask it. A machine type says what it is in numbers (`GroundFeet`); no type is named in the code. It reads the land only through the land's own calls.
- **Scenes hand over their solids** (`SwarmSolids.Hand`). No scene does yet: the crash site still answers through its old hook, which keeps working.
- **Four switches, all OFF**, in `reports/gate/SWITCHES.md`: `enemy.slope_every_frame`, `enemy.slope_stretch`, `enemy.trail_reread`, `enemy.water_closes`.
- **Two number rows, both 0 (today)** in `numbers.csv`: `enemy.charger_snow_share`, `enemy.charger_slope_share`.

## Proven by the gate

`gate.txt` (passed) and `gate_red_ground_off.txt` (the run with planted faults: 5 checks failed, as they must).

| check | result |
|---|---|
| OFF equals today, the map: old formulas against the new call | 0 of 16,384 cells differ (closed, height, snow cost) |
| OFF equals today, the speeds | snow 0 of 2,231 differ; uphill 0 of 200 rises differ |
| The charger's rule at shares 1, against the version before | rounding only: 0.0000001 at most |
| The crash site's solids handed over, against its own rule | 0 of 16,384 cells differ (729 closed); at the rocks themselves 0 of 253 places differ (173 closed) |
| Deep snow slows a machine by its share | speed ratio measured 0.877, rule 0.877 |
| A machine goes round a drift bank | 0 frames inside it, 6.0 m off the straight line |
| No SHEET REFUSED line | none |

**The unfinished walks were the check's fault, not the game's.** The gate never ran the walk routine at all. Mended.

## Measured, not judged

- **Charger over 12 m of 20 cm snow:** 5.5 s today, 7.6 s with its shares at 1.
- **Run-in to him from 45 m:** 38.3 s on average with the four switches off, 40.4 s with all four on (one run each, 5 machines of 6). These machines only run. **Bite times were not measured.**
- **Open water on seed 1:** none on the patrol's map. So `enemy.water_closes` changes nothing there, and closing water has not been seen working in a run.

## A fault found in today's game (nothing changed)

**A machine can get stuck at a wing piece of the wreck.** Sent from (-23.4, -109.2), one of six stood at (-23.4, -122.1), 32 m from him, for the rest of the 75 s, still trying to run. Same with the switches off and on.
- **Seen:** the solid there is `WING_Piece`. The machines' map calls the cell open. The crash site's body rule had pushed a machine sideways 20,662 times by then.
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
- `enemy.trail_reread`: is it good that they come along his own trail?
- The charger's shares at 1: does it still feel like a threat in deep snow?

## Not proven

- How any of it looks or feels. Only seed 1 was run.
- `enemy.trail_reread`, `enemy.slope_stretch` and `enemy.slope_every_frame` were run together only, for the time above. None has its own check that it does what it says.
- The trunk gate has not been run on this branch.
