# ITEMS-1: ground items per sub-biome (second coder, PC1)

Approved by the director 16 Dec 2026. Design: reports/design/item-sheet/item_sheet_v02.html (read it first).

## Goal
The 11 first-build things appear in the valley by rule, as grey shapes, and can be picked up. Same seed = same things in the same places.

## Rules
- Branch: survival/items, cut from survival/oneworld at the commit the Lead names (the one with Coder 4's point call).
- New folder only: Assets/_Survival/Items/. Read the land ONLY through Coder 4's point call on Gen.
- Do not touch: Assets/_Survival/Terrain/*, GroundData.cs, GroundWindow.cs, GroundChunks.cs, FireScene/Editor/Biome1Stills.cs, Felt.cs, SnowRig.cs. Need a change there? Ask the Lead.
- Commit and push only to survival/items. The Lead merges. No mp4 in commits.
- Batch compile with 0 error CS before any windowed run. Never start Play or send keys while the director plays.

## Steps (report after each, cons first)
1. Rule table as data: thing, sub-biome, land fact, density, spacing (beat rule), grey shape. One row per thing in the sheet.
2. Placement from seed + position, per page, deterministic; a top-down proof picture per seed 1-4 with a count per thing.
3. Grey shapes in the world on the hand-built valley and on the river net (fromNet).
4. Pick-up: kindling sources become one counted item "kindling"; cobble and flake go to the pack; sticks, logs, trunks stay physical objects as today.
5. Picked-up stays picked up when the page unloads and loads (use the hook Coder 4 names; do not rewrite ground storage).
6. Edge rock: strike with a held cobble -> a flake drops.

## Not in this job
Work bench, axe recipe, charcoal, wet/dry wood, amounts tuning (the director's balance call), art.

## Addendum 15 Dec, late: the point call is in (Lead)
Base = survival/oneworld @ 92701b46. Merge it into survival/items first (the Lead checked: it merges clean with bceed7e9).
- Land read: `gen.Info(x, z, maxWaterM = 64)` returns a PointInfo: Sub, Height, SlopeDeg, WaterDist (signed, negative in the water, = maxWaterM when none), WaterSurface (NaN when none), Water (None / River / Creek / Pond / Lake / Oxbow / Beaver), Running, Bend (None / Straight / Inside / Outside), BendStrength 0-1, StreamSlope, WindExposure. Read-only, thread-safe, both valleys.
- Cost: about 0.29 ms a call (0.8 ms inside a pond). Fine per cell, not per object per frame. The one-cell-per-frame rule and the worst-frame proof stay.
- Trees: `TerrainTrees.TreeInCell(gen, cell, out TreeSpot)` and `TreesNear(gen, x, z, radius)`; TreeSpot = Pos, Kind, ButtCm, TopCm, HeightM. The tree view uses the same call. Drop the copied scatter. Today's rule has one kind ("dead tree") and no sub-biome rule; the tree kind for items still comes from the sub-biome at the tree.
- Drop the stand-ins for water edge, bend side, stream slope and trees. Re-run the proof counts on all five maps and report old against new. The cobble-on-wide-water check (hand-over item 7) is then done on the real call.
- Bank = WaterDist under the row's metres while Running is true.
- No snow depth in the call: keep the knoll stand-in for grass, marked STAND-IN.
- Not guaranteed: water narrower than about 1 m beside a pond can be missed.
- Pick-up memory (step 5): hooks GroundData.PageExported / PageImported, ids in Page.Extra["items"], Changed = true, save on Saving / Reloading; WoodFireFreeze.cs is the pattern. No ground file is touched.
