# ITEMS-1: item 7 and step 3 (Coder 2, 15 Dec 2026)

Branch survival/items. Base: survival/oneworld @ 92701b46 (merged as 23efb7ef), then 44e4fad3 (POINT-2 + HANG-1, merged as 9992ce47). Land read through Coder 4's point call only.

## Cons first

1. **POINT-2 makes the call cost about 2 ms more per cell on the worker.** 0.60 ms a call (was 0.29).
   - Calls per cell: 0.9-2.1 on average, at most 39 in one cell (about 23 ms; the proof's slowest cells are 140-180 ms with the land's first-use grids).
   - All of it is on the worker; the main thread does not call it.
   - Before POINT-2 cobble and log jam were held down by the dry-side WaterDist bug (3-6 m too far). That is fixed and the "low" marks are gone.
2. **The worst-frame proof (ruling 4) is not made: the batchmode walk is too noisy.** Net seed 1 walk gate, two pairs. Every run fails the 50 ms gate, items off as well:

   | run | frames over 50 ms | worst | top five (ms) | 99% calm | items' own most in a frame |
   |---|---|---|---|---|---|
   | pair 1, off | 29 of 57744 | 66 | 60 63 63 66 66 | 32 | - |
   | pair 1, on | 35 of 56532 | 80 | 75 79 79 80 80 | 33 | 4.58 ms (one log jam) |
   | pair 2, on | 67 of 54885 | 429 | 75 77 77 133 133 | 34 | 1.81 ms |
   | pair 2, off | 22 of 60734 | 88 | 60 75 75 88 88 | 31 | - |

   - The slow frames are the ground's (chunk ring and flush, prints). In the 133 ms frame the logged markers add up to about 34 ms; the 429 ms frame has no note at all.
   - What is measured: the items' own main-thread time is at most 4.58 ms in any frame (12-15 frames over 1 ms of about 2250 busy ones). These walks ran before POINT-2; the call is on the worker only, so the main-thread share should not change. The walks were not re-run after POINT-2.
   - The on runs do have more frames over 50 ms (35 and 67, against 29 and 22). I can't tell from batchmode whether that is noise or the items' draw/physics cost.
   - Needs a windowed pair on Coder 4's setup, or a free editor, before step 3 counts as proven on cost. I did not run windowed (the director's editor and the GrandEngine editor are not mine).
3. **One thing can take 3.6-4.5 ms to make once in a while.** Seen on a log jam (walk) and a twig (scene run after POINT-2, while it teleports for the stills).
   - A twig is 3 cylinders, so this looks like a hitch (GC or the like) that lands inside a make, not the thing's own cost.
   - The 2 ms budget is checked between things, not inside one. The scene checks pass (2.03 / 2.15 ms in the checked part).
4. **Stills**: net seed 1 has no reeds or grass within 500 m of the spawn (9 of 11 things). The hand-built valley has all 11; dead trees are TerrainTrees' own.
5. **Tree kind**: the call has one kind ("dead tree"). The item's tree kind comes from the sub-biome at the tree, read through ValleyMap.Sub, the same one gen.Info reads. Spruce as islands is not built yet; nothing here assumes where spruce is.
6. **Tree things moved on seeds 2-4**: TreeInCell seeds from gen.Seed; the old copied rule used TerrainTrees' own `seed = 1`. Seed 1 is unchanged.
7. The knoll test for grass (thin snow) is still a STAND-IN (no snow depth in the call).
8. Bank densities (perBankM 0.06 / 0.05 / 0.02) are guesses. Boulder and machine amounts are Lead placeholders. Bank counts moved with POINT-2 and HANG-1 and will move again with the river water; nothing is tuned to today's water. Cobble is now higher than on my old march (net 1: 352 against 214), because the call's edge is exact.
9. Small things (twigs, boughs, bark, reeds, grass) have no collider yet (pick-up is step 4). Masses are big but follow the rule: boulder 14.4 t, edge rock 0.94 t, log jam 4.1 t.
10. Dead trees are TerrainTrees' own trees (no own mesh), as before.
11. The worker's slowest cell is 205 ms (off the main thread). That includes making the land facts and the call's first-use grid.

## Item 7 (on the old march, then the real call)

- Old march: wide-river banks were classed Still, because the running test reached `rHalf + min(4, rHalf)` and the water reaches `rHalf + min(6, rHalf)`. Fixed in c941fe10, then replaced by the point call.
- Real call before POINT-2: running/still and the bend side were right on the banks (net 1, half width 8-12: 392 of 422 probes running; inside 155, outside 158), but the dry-side edge read 3-6 m too far (cobble 0).
- Real call after POINT-2: WaterDist 1.5 m past the marched edge reads 1.5 m minus 0.1-0.4 (median per class, all five maps); probes in cobble's band are 392 of 396 (net 1, half width 8-12).
- Edge rock lands: inside the water the call marches across the stream to the real edge.
- Per width class, 1 km round the spawn, net seed 1 (POINT-2):
  - cobble: 106 / 106 / 106 per km (rHalf < 4 / 8-12 / 12-20)
  - edge rock: 24 / 20 / 28 per km
  - wide water gets its cobble.
  - Diag: `ItemsDiag.Widths` (`-widthsValley` for the hand-built valley).

## Proof counts, 1 km round the spawn: stand-in march (b2cdc0ae) -> call before POINT-2 -> call with POINT-2 (now)

| thing | net1 | net2 | net3 | net4 | valley1 |
|---|---|---|---|---|---|
| cobble | 214 -> 0 -> 352 | 111 -> 3 -> 171 | 162 -> 3 -> 270 | 79 -> 7 -> 194 | 22 -> 0 -> 77 |
| edge rock | 88 -> 73 -> 73 | 49 -> 46 -> 44 | 73 -> 60 -> 54 | 46 -> 47 -> 43 | 30 -> 29 -> 29 |
| log jam | 8 -> 7 -> 10 | 6 -> 6 -> 7 | 7 -> 5 -> 6 | 4 -> 3 -> 4 | 2 -> 3 -> 4 |
| reeds | 0 -> 0 -> 0 | 9 -> 0 -> 0 | 12 -> 12 -> 5 | 5 -> 4 -> 0 | 20 -> 20 -> 20 |
| twigs | 117 -> 116 -> 122 | 71 -> 68 -> 68 | 131 -> 65 -> 65 | 82 -> 75 -> 75 | 110 -> 110 -> 110 |
| boughs | 45 -> 45 -> 47 | 26 -> 27 -> 27 | 50 -> 25 -> 25 | 32 -> 29 -> 29 | 47 -> 47 -> 47 |
| dead tree | 80 -> 80 -> 79 | 63 -> 57 -> 57 | 87 -> 69 -> 69 | 55 -> 38 -> 38 | 82 -> 82 -> 82 |
| charred bark | 55 -> 55 -> 54 | 37 -> 36 -> 36 | 56 -> 46 -> 46 | 34 -> 22 -> 22 | 56 -> 56 -> 56 |
| grass (knoll STAND-IN) | 0 -> 0 -> 0 | 0 -> 0 -> 0 | 23 -> 23 -> 23 | 0 -> 0 -> 0 | 14 -> 14 -> 14 |
| machine (Lead placeholder) | 1 -> 1 -> 1 | 2 -> 2 -> 2 | 2 -> 1 -> 1 | 2 -> 2 -> 1 | 4 -> 4 -> 4 |
| boulder (Lead placeholder) | 22 -> 22 -> 22 | 9 -> 12 -> 12 | 18 -> 18 -> 18 | 18 -> 17 -> 17 | 30 -> 30 -> 30 |

- Reeds dropped on nets 3 and 4 with HANG-1: still water near the line shrank. Twigs and boughs moved a little on net 1 because trees moved with the wet edge.
- Placement with POINT-2: 4.3 / 3.3 / 3.3 / 2.3 / 0.8 ms a cell. Point calls a cell 2.0 / 1.1 / 1.6 / 1.0 / 0.9; most in one cell 34 / 20 / 39 / 38 / 20.
- Reverse cell order gives the same things on all five maps. Boulders >= 3 and machines >= 1 hold on all five.
- Page: reports/playtest/2026-12-15_items1/proof.html (stand-in march -> now in each cell).

## Step 3: grey shapes in the world

- `ItemsRig` installs itself on every TerrainOne (child "Items (ITEMS-1)"); `-noItems` switches it off.
  - One worker thread (below normal) places cells nearest the player first.
  - The main thread makes the shapes of at most one cell a frame, within 2 ms, sliced.
  - Radius 192 m; cells past it are dropped.
- Shapes: `ItemShapes`, primitives, one instanced URP Lit material per grey. Things sit on the walked surface (snow or ice top inside the ground window).
  - Boughs and bark are fixed to the trunk.
  - Boulder, edge rock and log jam get a kinematic Rigidbody plus a BoxCollider, mass = volume x 2600 kg/m3 (logs 700).
  - `Warm` pays the physics' first use on the land's make frame (was a 6 ms spike at the first edge rock).
- Batch Play check `ItemsScene.RunAndQuit` (`-itemsValley` for the hand-built valley):

  | check | net seed 1 | valley seed 1 |
  |---|---|---|
  | main thread most in a frame (checked part) | 2.03 ms | 2.15 ms |
  | point calls (most in one cell) | 149 (36) | 108 (22) |
  | made round the spawn | 129 things, cobble 61 | 113 things, cobble 31 |
  | trees, scene vs TreeInCell: both / differ | 103 / 0 | 107 / 0 |
  | tree things with no standing tree | 0 | 0 |
  | real objects, wrong | 0 | 0 |
  | verdict | PASS | PASS |

- Stills (eye height, 1600x900): reports/playtest/2026-12-15_items1/step3/ (scene_net_seed1.html, scene_valley_seed1.html).
- Tests: Items 9/9. Full EditMode suite after the POINT-2 merge 524: 514 passed, 1 failed (ForestStandTests.CostOfABurningStand, the known timing one), 9 skipped.

## Where

- `Items/LandFacts.cs`: ValleyLandFacts on gen.Info and TerrainTrees.TreeInCell.
- `Items/ItemPlacer.cs`, `Items/ItemsRig.cs`, `Items/ItemShapes.cs`.
- `Items/Editor/ItemsScene.cs`, `ItemsDiag.cs`, `ItemsTools.cs`.
