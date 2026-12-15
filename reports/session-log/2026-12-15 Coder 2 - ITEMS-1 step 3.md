# ITEMS-1: item 7 and step 3 (Coder 2, 15 Dec 2026)

Branch survival/items. Base: survival/oneworld @ 92701b46, merged in (clean) as 23efb7ef. Land read through Coder 4's point call only.

## Cons first

1. **Cobble and log jam are low because of a bug in the point call** (Lead ruling 12-15: marked "low: WaterDist bug", not an amount). On dry land, `ValleyMap.WaterNear` gives a river's `WaterDist` as distance to the line minus `rHalf` (hand-built valley: minus `channelFlatM`), but the water reaches about `rHalf + min(6, rHalf)`. At 1.5 m past the real edge the call says (median):
   - net seed 1, rHalf < 4: 4.8 m
   - net seed 1, half width 8-12: 6.7 m
   - net seed 1, half width 12-20: 7.1 m
   - hand-built valley: 7.0 m

   Cobble's band is 0-3 m, so it hardly ever fits. Routed to Coder 4 by the Lead. No stand-in and no band loosening (Lead ruling).
2. **The worst-frame proof (ruling 4) is not made: the batchmode walk is too noisy.** Net seed 1 walk gate, two pairs. Every run fails the 50 ms gate, items off as well:

   | run | frames over 50 ms | worst | top five (ms) | 99% calm | items' own most in a frame |
   |---|---|---|---|---|---|
   | pair 1, off | 29 of 57744 | 66 | 60 63 63 66 66 | 32 | - |
   | pair 1, on | 35 of 56532 | 80 | 75 79 79 80 80 | 33 | 4.58 ms (one log jam) |
   | pair 2, on | 67 of 54885 | 429 | 75 77 77 133 133 | 34 | 1.81 ms |
   | pair 2, off | 22 of 60734 | 88 | 60 75 75 88 88 | 31 | - |

   - The slow frames are the ground's (chunk ring and flush, prints). In the 133 ms frame the logged markers add up to about 34 ms; the 429 ms frame has no note at all.
   - What is measured: the items' own main-thread time is at most 4.58 ms in any frame (12-15 frames over 1 ms of about 2250 busy ones).
   - The on runs do have more frames over 50 ms (35 and 67, against 29 and 22). I can't tell from batchmode whether that is noise or the items' draw/physics cost.
   - Needs a windowed pair on Coder 4's setup, or a free editor, before step 3 counts as proven on cost. I did not run windowed (the director's editor and the GrandEngine editor are not mine).
3. **One thing can cost 4.5 ms to make** (a log jam: 4 cylinders + Rigidbody + BoxCollider). The 2 ms budget is checked between things, not inside one. The scene checks pass (2.15 ms), but the walk saw 4.58 ms once.
4. **Stills: no cobble anywhere** (the bug). Net seed 1 has no reeds or grass within 500 m of the spawn. The hand-built valley has all but cobble, so the two together show 10 of 11 things.
5. **Tree kind**: the call has one kind ("dead tree"). The item's tree kind comes from the sub-biome at the tree, read through ValleyMap.Sub, the same one gen.Info reads. Spruce as islands is not built yet; nothing here assumes where spruce is.
6. **Tree things moved on seeds 2-4**: TreeInCell seeds from gen.Seed; the old copied rule used TerrainTrees' own `seed = 1`. Seed 1 is unchanged.
7. The knoll test for grass (thin snow) is still a STAND-IN (no snow depth in the call).
8. Bank densities (perBankM 0.06 / 0.05 / 0.02) are guesses. Boulder and machine amounts are Lead placeholders. Coder 4 is changing the river water tonight, so bank counts will move; nothing is tuned to today's water.
9. Small things (twigs, boughs, bark, reeds, grass) have no collider yet (pick-up is step 4). Masses are big but follow the rule: boulder 14.4 t, edge rock 0.94 t, log jam 4.1 t.
10. Dead trees are TerrainTrees' own trees (no own mesh), as before.
11. The worker's slowest cell is 195 ms (off the main thread). That includes making the land facts and the call's first-use grid.

## Item 7 (on the old march, then the real call)

- Old march: wide-river banks were classed Still, because the running test reached `rHalf + min(4, rHalf)` and the water reaches `rHalf + min(6, rHalf)`. Fixed in c941fe10, then replaced by the point call.
- Real call: running/still and the bend side are right on the banks (net 1, half width 8-12: 392 of 422 probes running; inside 155, outside 158). The edge distance on the dry side is the bug in con 1.
- Edge rock lands: inside the water the call marches across the stream to the real edge.
- Per width class, 1 km round the spawn, net seed 1: edge rock 24/km (rHalf < 4), 21/km (8-12), 22/km (12-20); cobble 0. Diag: `ItemsDiag.Widths` (`-widthsValley` for the hand-built valley).

## Proof counts, old (stand-in march, b2cdc0ae) -> new (point call), 1 km round the spawn

| thing | net1 | net2 | net3 | net4 | valley1 |
|---|---|---|---|---|---|
| cobble (low: WaterDist bug) | 214 -> 0 | 111 -> 3 | 162 -> 3 | 79 -> 7 | 22 -> 0 |
| edge rock | 88 -> 73 | 49 -> 46 | 73 -> 60 | 46 -> 47 | 30 -> 29 |
| log jam (low: WaterDist bug) | 8 -> 7 | 6 -> 6 | 7 -> 5 | 4 -> 3 | 2 -> 3 |
| reeds | 0 -> 0 | 9 -> 0 | 12 -> 12 | 5 -> 4 | 20 -> 20 |
| twigs | 117 -> 116 | 71 -> 68 | 131 -> 65 | 82 -> 75 | 110 -> 110 |
| boughs | 45 -> 45 | 26 -> 27 | 50 -> 25 | 32 -> 29 | 47 -> 47 |
| dead tree | 80 -> 80 | 63 -> 57 | 87 -> 69 | 55 -> 38 | 82 -> 82 |
| charred bark | 55 -> 55 | 37 -> 36 | 56 -> 46 | 34 -> 22 | 56 -> 56 |
| grass (knoll STAND-IN) | 0 -> 0 | 0 -> 0 | 23 -> 23 | 0 -> 0 | 14 -> 14 |
| machine (Lead placeholder) | 1 -> 1 | 2 -> 2 | 2 -> 1 | 2 -> 2 | 4 -> 4 |
| boulder (Lead placeholder) | 22 -> 22 | 9 -> 12 | 18 -> 18 | 18 -> 17 | 30 -> 30 |

- Placement: 2.9 / 2.7 / 2.3 / 1.8 / 0.6 ms a cell. Reverse cell order gives the same things on all five maps.
- Boulders >= 3 and machines >= 1 hold on all five.
- Page: reports/playtest/2026-12-15_items1/proof.html (old -> new in each cell).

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
  | main thread most in a frame | 2.15 ms | 2.16 ms |
  | trees, scene vs TreeInCell: both / differ | 102 / 0 | 107 / 0 |
  | tree things with no standing tree | 0 of 85 | 0 |
  | real objects, wrong | 14, 0 | PASS |
  | verdict | PASS | PASS |

- Stills (eye height, 1600x900): reports/playtest/2026-12-15_items1/step3/ (scene_net_seed1.html, scene_valley_seed1.html).
- Tests: Items 9/9. Full EditMode suite 519: 509 passed, 1 failed (ForestStandTests.CostOfABurningStand, the known timing one), 9 skipped.

## Where

- `Items/LandFacts.cs`: ValleyLandFacts on gen.Info and TerrainTrees.TreeInCell.
- `Items/ItemPlacer.cs`, `Items/ItemsRig.cs`, `Items/ItemShapes.cs`.
- `Items/Editor/ItemsScene.cs`, `ItemsDiag.cs`, `ItemsTools.cs`.
