# 2026-12-15 Coder 2 - ITEMS-1 steps 1-2

Branch `survival/items`, cut from origin/survival/oneworld @ 3679cfce. New folder only: `GrandEngine/Assets/_Survival/Items/` (+ Editor, Tests).
No file from the brief's do-not-touch list is changed. Nothing is in the world yet (that is step 3); no Play was run.

## Cons first
1. **The sheet's "River bank" sub-biome does not exist on the land.** Within 20 m of the river line (net, seed 1), the land is tagged Spruce 116, Burned 4, Side 4, River 1, and the rest is water. So the bank rows (cobble, edge rock, log jam) have no sub-biome filter: the water fact (edge distance, bend side) decides. That is one data field per row; put River back once the land tags its banks.
2. **Trees are a STAND-IN.** It copies TerrainTrees' 40 m scatter. That is one dead tree per 40 m cell at a 35% chance, on all land including the valley sides, and its seed is the component's own (1), not the land's. The tree kind comes from the sub-biome at the tree (Spruce = live spruce, Burned = burned). There are no real spruce islands of trees yet, so twigs and boughs follow a sparse scatter. The test only checks that the copied numbers equal TerrainTrees' fields. The rule's code is copied and can't be run side by side in EditMode, so the "1000 points per seed" match isn't proven.
3. **The water facts are a STAND-IN for Coder 4's call.** The water edge is marched (16 directions, 1 m steps, then halved 4 times). The bend side is the river line's turn over ±max(20 m, 3 half widths). Running vs still means "is the water point in a river channel". It works on the net. On the hand-built valley, bank things are near zero (edge rock 1) and I haven't looked into why.
4. **Cost: 12-20 ms per 64 m cell on the net** (2-9 ms on the hand-built valley), almost all of it the water march for bank rows. That's fine for loading a page in a pass; it would need the real call or a cache before it runs per frame.
5. **Grass tufts are rare (0 on seeds 1, 2 and 4).** All open ground has wind share >= 1.2, so wind can't pick spots; the STAND-IN for thin snow is a small knoll (>= 5 cm above a 6 m ring). Machines and boulders are 0-2 per km2 under their rules (Open, flat, far from trees, spawn and spruce). Amounts are the director's call; every number is in the table.
6. Bank densities are per hectare of fitting land, so thin strips need high numbers (edge rock 300/ha = about one try per 30 m of bank). That reads oddly in the table; metres-of-bank would be clearer.

## What is done
- **Step 1, rule table as data:** `ItemTable` asset `Assets/_Survival/Items/Settings/ItemTable.asset`, 11 rows from sheet v02. Each row has: id, thing, sub-biomes, place rule (land fact + its metres), max slope, density (per ha or per tree), patch size, spacing, beat flag, grey shape + size + tone, how it is carried (kindling / pack / physical / fixed), and the sheet's "seen" and "gives". The beat is 25 m (the Lead's number), the cell 64 m.
- **ILandFacts** is the only read of the land: Sub, Height, SlopeDeg, WindShare (real: ValleyMap.Wind), Water (edge, level, kind, bend, stream slope), NearRunning, TreesIn, NearestTree, Spawn. `ValleyLandFacts` fills it from Gen and the valley today.
- **Step 2, placement:** `ItemPlacer`, from seed + 64 m cell + thing id (counter hash, no System.Random). Spacing doesn't depend on load order: each cell makes its candidate spots (pure), and a spot is kept only if no higher-ranked spot of the same thing (or any beat thing, within 25 m) is closer than the spacing. Key = `cx:cz:id:spot.member`, stable for step 5.
- The proof places every 1 km area twice, cells in opposite order on a fresh placer: the same things every time (309/309 ... 380/380).

## Counts per thing, 1 km square round the spawn
| thing | net 1 | net 2 | net 3 | net 4 | valley 1 |
|---|---|---|---|---|---|
| Cobble | 25 | 12 | 4 | 29 | 0 |
| Edge rock | 24 | 14 | 16 | 32 | 1 |
| Log jam | 2 | 1 | 1 | 2 | 0 |
| Reed heads | 0 | 9 | 12 | 5 | 69 |
| Dead twigs | 116 | 69 | 128 | 80 | 110 |
| Spruce boughs | 45 | 25 | 49 | 32 | 47 |
| Dead trees | 80 | 63 | 87 | 55 | 82 |
| Charred bark | 55 | 37 | 56 | 34 | 56 |
| Grass tufts | 0 | 0 | 23 | 0 | 14 |
| Dead machine | 0 | 1 | 0 | 0 | 1 |
| Lone boulder | 2 | 1 | 0 | 0 | 0 |

(Patch things count each member: a cobble spot holds 3-7 stones, reeds 5-12, grass 3-8.)

Proof: `reports/playtest/2026-12-15_items1/proof.html` (pictures net_seed1-4, valley_seed1; legend, counts, stand-ins). Made by `-executeMethod GE.Survival.Items.EditorTools.ItemsTools.Proof` (batch, no Play; about 15 s a net seed).

## Tests
- Items 7/7: the table has the 11 things; the same seed gives the same things whatever the cell order; keys are unique and come back from a cell alone; spacing and the beat hold; bank things keep to their side of the bend and the water line; tree things stay by their trees; the stand-in tree numbers equal TerrainTrees'.
- Full EditMode suite on this branch: 512 total, 502 passed, **1 failed**, 9 skipped. The failure is `GE.Survival.Fire.Tests.ForestStandTests.CostOfABurningStand`, a timing limit: 0.26 ms a tick against 0.20. It's not in code I touched.

## Next (step 3, after your go)
Grey shapes in the world on the hand-built valley and the net, through the same placer, made per page as the ground loads.

Context used: about 75%.
