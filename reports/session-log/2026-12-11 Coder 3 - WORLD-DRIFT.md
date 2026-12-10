# 2026-12-11 Coder 3 - WORLD-DRIFT checkpoint (part 1: the coarse whole-world drift in Survival_World)

Branch `survival/worlddrift` (trunk 840748fb merged in). Part 2 (the seam with Survival_One's fine window) is not started.

## Cons first

- **Stripes in the change map.** On the 4 m grid the sweep grows dune-like ripples of 8-20 m across the wind. Two fixes are in:
  - the coarse grid's windward speed-up is set to 0 (setting `windwardBoost`);
  - a new conservative "calm" step evens the change between neighbour cells after each pass (setting `calm` 0.2). It halves the roughness, down to the born snow's own level (0.294 → 0.142 m).
  The map at ±0.5 m full colour still shows softer stripes. In the 3D stills they read as gentle waves, not steps. Raising `calm` to 0.25 is the next knob; a real fix would be a coarse-grid rule set of its own.
- **Point-level conservation is approximate.** The coarse field itself is exact: 188142.7 → 188142.7 m³ over a day of wind. The ground points read it through a bilinear blend of a scale and an add per cell, which is within 2% in the tests.
- **The world's edge collects snow.** What blows out over the downwind edge of the 1 km square is put back on the edge cells, so nothing leaves (3.4 m³ in a day). That makes a slow drift against the world's edge, and the upwind edge scours.
- **Water and the square's rim are approximated.** Coarse cells average the non-water points; points outside the square are not drifted.
- **A change of wind direction costs one sort** of the coarse grid (a few ms, one frame). It is done at load for the prevailing wind.
- **Rare editor spikes.** The worst single frame is 0.68-0.86 ms. It is one ordinary unit interrupted by the editor (GC 180+ runs in the run, OS preemption): a redraw row that changed nothing measured 2.1 ms once. Not seen in the steady cost.
- **Pieces that are loaded are redrawn row by row.** This uses the existing MarkSnowChanged → the chunks rebuild their own snow. The chunk rebuild cost is inside the chunk system's own per-frame limit, not in the numbers below.

## What it is

- `Core/WorldDrift.cs`: a coarse `DriftGrid` (4 m cells, 250×250 over the 1 km born square).
  - Ground = mean ground + packed crust. Snow = mean loose snow. The packed crust never moves.
  - One pass is spread over frames in units within `budgetMs` (0.08 ms). The dearest phase (shelter, each cell looks upwind) is cut into 48-cell pieces.
  - Then the calm step, then a view published row by row: per cell a scale and an add on the loose snow. A gain is added; a loss scales the snow down, so the snow never goes below 0.
- **World pieces** made after a pass read the view (`WorldGen.MakePiece`). Loaded pieces are refreshed row by row within the same budget. `GroundData.RegenerateLoose` keeps the packed crust and the player's edits.
- **T key** in Survival_World: wind time ×1 / ×60 / ×1440 (a day in a minute). The HUD shows the drift line.
- **Check:** menu *Survival/Check world drift (a day of wind)*. It plays the check save slot, stands on the highest ridge near the start, and runs 24 game hours at ×1440. It writes the maps, the stills and the time-lapse frames.

## Numbers (home PC, editor Play, Survival_World, ×1440, 24 game h)

| | |
|---|---|
| loose snow | 188142.7 → 188142.7 m³ (exact) |
| cost per frame, drift + redraw | p50 0.10 ms, **p99 0.198 ms**, worst 0.84 ms |
| drift p99 / redraw p99 | 0.098 / 0.110 ms |
| a whole pass | ~40 ms of work, spread over frames |
| game frame | p50 2.2 ms, p99 20.9 ms (the editor) |

Before the fixes: p99 0.46 ms and a 3.1 ms worst frame. The shelter rows (0.1-0.19 ms each) were bigger than the budget.

## Also checked (the Lead's asks)

- **SMOOTH-1 in Survival_World.**
  - All World materials (ground, things, water, far land) use GroundVertexLit.
  - The pieces carry the cover in uv0 through ChunkArrays, so the new soft edge draws.
  - The far land has no uv0 and keeps its vertex colour (as designed).
  - The snow colour matches the shader default.
  - Fixed: `Settings/WorldSettings.asset` still had the old near-black ground colours. They are now SMOOTH-1's grey-brown (frozen soil 0.66/0.6/0.53, rubble 0.67/0.64/0.6, rock 0.6/0.58/0.55).

## Files

- New: `Core/WorldDrift.cs`, `Core/Tests/WorldDriftTests.cs` (5 tests: conservation, lee gains / crest loses, view = born at first and keeps the volume, packed crust untouched + a player's change kept, budget), `World/Editor/WorldDriftTools.cs`.
- Changed:
  - `Core/DriftRules.cs`: PrepareOrder; ShelterCellsPerUnit, which is 0 by default, so the fine window is unchanged.
  - `Core/GroundData.cs`: RegenerateLoose, GeneratedLooseAt.
  - `World/BornSnow.cs`, `World/WorldGen.cs`, `World/SurvivalWorld.cs`, `World/WorldSettings.cs`, `Settings/WorldSettings.asset`.
- Output in `reports/playtest/2026-12-11_worlddrift/`: `0_depth_before.png`, `1_depth_after_24h.png`, `2_change_24h.png` (red = lost, blue = gained, full colour at 0.5 m), `before_lee.png` / `after_lee.png`, `worlddrift_day_timelapse.mp4` (69 frames, one every 20 game minutes).
