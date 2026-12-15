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
