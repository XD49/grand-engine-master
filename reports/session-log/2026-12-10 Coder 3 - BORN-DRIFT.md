# 2026-12-10/11 Coder 3: BORN-DRIFT, born-drifted starting snow (S0-SNOW-MERGE step 2)

Branch `survival/borndrift`, off the trunk f5680018 (still the trunk tip when I finished, so there was nothing to merge). Code commit 08b0904a. Stills are in `reports/playtest/2026-12-10_borndrift/`.

**Full editor suite on 08b0904a (the same code as c2473c5e; that commit only re-encodes the depth map PNG, because GitHub LFS kept refusing the first one), after a forced domain reload in the open editor: 748 tests, 747 passed, 1 skipped (the old casino-words ignore), 0 failed.** This report is added in a docs-only commit after that.

## Cons first
- **The director has not looked yet.** The stills are taken with the game's fog switched off, so the drift shapes read further than in play (in play you see about 60 m).
- **The upwind edge of any drifted area is scoured bare.** No snow blows in from outside it. The world therefore works a 96 m margin around the square and throws it away. An edge feed is in the code (`feedUpwindEdge`), but it is off: it piled up without end and blew up.
- **About a third of the 1 km square is bare ground** (32-35%). About 17% of that is ground steeper than 45°, which held no snow even before. At 14 m/s for 8 h it was 51% bare, which was too much; I settled on 12 m/s for 4 h. The look is one setting pair (`bornSnow.windMs`, `bornSnow.drift.hours`) if the director wants more or less.
- **The slide rule strips snow off narrow tops** (a 2 m bank, a wall top) and tips it onto their foot. The live drift does the same, so this is the rule, not the born pass. The calm test skips the bank for this reason.
- **Cliff edges stay a little over the repose angle:** worst 9.8 cm; 4,035 of 5.7M points are 2 cm or more over. 400 point passes got this to 3.8 cm, but took 14 s, so they are capped at 30.
- **The Play start costs 7-8 s on a worker thread, then one rebuild pop.** The world comes up with the old flat snow, and the born map swaps in when it is ready (the 9 start pieces are rebuilt in about 0.2 s). Making it at generation time before the first frame would hide the pop, but would add 8 s to the load.
- **One prevailing wind only** (from 285°, WNW). There is no seasonal or local wind.
- **The world uses `DriftParams.Default`, not the Snow scene's tuned asset.** The defaults are the same numbers today, but a later tweak to the Snow asset will not reach the world.
- **Only a 1 km square around the start is drifted.** The 2 km world outside it keeps the old snow, blended over 32 m. The whole world would cost about 4x (an estimate, not measured).
- **Saved snow edits are stored on top of the base snow.** A save made with born snow, then loaded with flat snow (or the other way round), puts the edits onto a different base. Toggling with J is safe (it saves, then rebuilds), but an old save loads onto the new born base.

## What it does
1. **The drift rules moved into Core** (`Core/DriftRules.cs`: `DriftParams`, `DriftGrid`). `Snow/DriftSim.cs` is now a thin wrapper that calls them unchanged. The golden test numbers are identical to before the move (2967.8499181716106 / 328.18042146185326 / 53.8998375). Core does not reference Snow.
2. **`Core/BornDrift.Make`** is a pure function. It takes ground heights (a `float[,]` at 0.5 m, since Coder 4's cell layout had not appeared), the wind direction and strength, a snow amount (or a start cover), and the drift settings. It returns the starting depth at every point. How it works:
   - It runs the same drift rules as the live drift for N hours of prevailing wind, on a pyramid of grids: 4 m, then 2 m, then 1 m.
   - Each finer level only polishes, starting from the coarse result (the coarse level's change is added to the finer level).
   - Big steps are allowed, but any one step may drop at most 0.2 of a cell's width of snow.
   - After every step the snow total is put back exactly.
   - At the end, the snow surface is laid onto the 0.5 m points and slid to the repose angle.
3. **The result is scoured on windward faces and crests, and piled in the lee** of ridges and walls. Total snow is kept to the float (401,292.5 m³ in and out on the world square).
4. **In the world** (`World/BornSnow.cs`, `WorldGen.MakeBornSnow`): a 1 km square around the start, from the world's own ground and its slope, cold and ice snow rules.
   - It is made on a worker thread at Play start. **J** flips born drifted / flat, and the line under the HUD says which one is on.
   - The settings are in `WorldSettings.bornSnow`.

## Cost (the 1 km valley)
- **Survival_World square:** 1,000 m plus a 96 m margin, 2,385² = 5.7M points, 1.42M fine drift cells.
  - Heights: 0.9 s.
  - Born drift: 7.1-7.2 s (coarse 1.0 s, fine 2.4 s, points 3.4 s), 48 steps.
  - Depth 0 to 5.5 m, mean 0.30 m.
- **A plain 1 km Perlin test valley** (2,001² points): 3.5 s.
- **One drift step on 1M cells:** shelter 402 ms on one thread or 42 ms on 12 threads, sweep 56 ms, one slide pass 25 ms.

## Fixed-point check
After 30 live drift steps of 60 s in the same wind, the born field changes 4.50 cm on average. An even cover changes 21.49 cm under the same steps. The ratio is 0.21, and the test allows up to 0.35. So the born field is close to where the live drift wants to go, but not exactly there.

## Tests (`Snow/Tests/BornDriftTests.cs`, 7)
- The live drift is unchanged by the move (golden numbers).
- Snow is kept.
- The windward face and crest are scoured, and the lee is piled. On the test ground:
  - windward 0.00 m, crest 0.01 m, lee 2.42 m;
  - behind a 2.5 m bank 0.67 m, in front of it 0.01 m.
- The slope limit holds (worst under 2 cm on the test ground).
- With calm wind, the even cover is left as it was.
- The same input always gives the same snow.
- The born field is nearly a fixed point of the live drift.

## Stills (`Survival/Check born snow (stills)`, check save slot, 1600x900)
`0_depth_map.png` shows the born square at 2 m a pixel, north up:
- dark = bare ground, white = even cover, blue = deep drift;
- the red dot is the ridge the cameras stand on.

The ridge is at (232, 82, -887), near the start. Each view is taken with born snow (`born_*`), then again after J with flat snow (`flat_*`), from the same camera:
1. `1_ridge_downwind`: from the ridge looking into the lee.
2. `2_ridge_upwind`: from the ridge looking into the wind.
3. `3_across_the_lee`: low, across the lee slope.
4. `4_down_on_the_lee`: from 35 m up, looking down on the lee.

Born snow shows smooth lee pillows and bare scoured bands. Flat snow shows the old blocky patches.

## Files
- New:
  - `Core/DriftRules.cs`
  - `Core/BornDrift.cs`
  - `World/BornSnow.cs`
  - `World/Editor/BornSnowTools.cs`
  - `Snow/Tests/BornDriftTests.cs`
- Changed:
  - `Snow/DriftSim.cs` (wrapper)
  - `Snow/SnowTestSettings.cs` (defaults from `DriftParams.Default`)
  - `World/WorldGen.cs` (`Born`, `MakeBornSnow`, piece hook)
  - `World/WorldSettings.cs` and `Settings/WorldSettings.asset` (`bornSnow`)
  - `World/SurvivalWorld.cs` (worker, J key, HUD line)
- Not touched: Dig2.
