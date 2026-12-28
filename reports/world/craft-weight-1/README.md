# CRAFT-WEIGHT-1: crafting by weight, unlocks, processing

Branch `survival/craft-weight-1`, cut from `survival/craft-slice-1` 8ac2f858c, with `survival/haul-weight-1` 5043cf75e merged in.
This page is step A: what the slice has, what this order adds, and the contract with hauling. Nothing is built yet.
All of it is read from the code and the orders; nothing was run for this page.

## Weak points first

1. **The contract is proposed, not agreed.** My message went to Coder 6 on 29 Dec; its answer has not come. I build against my five signatures behind a thin adapter until it does.
2. **The contract needs one call more than the order names.** Processing gives a bulk piece, and crafting may not build pieces. So crafting must also ask hauling to "put one piece of X with N kg here". See call 5.
3. **Hauling by weight does not exist yet.** Coder 6's branch holds its page only. Until its pieces are up, my gate runs on a data-only stand-in for hauling. A playground start with real logs, rock and a sledge waits for that branch.
4. **The playground does not read numbers.csv today.** My pick: crafting reads its own `craft.*` rows from the file with the sheet's existing parser, in any world. The sheet reader itself is not changed.
5. **The slice lives in the crash folder, which this order closes.** My pick: all new code goes into a new folder `_Survival/Craft/` of mine. The slice's files stay as they are, behind `craft.on`.
6. **Open from the slice, parked by the Lead:** F picks up nothing on seed 2; the let-go toss of wood at the bench; the two mouse clicks never proved in batch.

## What the slice has (craft.on, crash world)

| Thing | How it works | Where |
|---|---|---|
| Ground loot | Scrap metal, cloth, powder tins as plain data, drawn in 16 m squares. No body, no per-frame work | `CrashWatch/CraftSlice.cs` |
| Pick up | F tap takes the one under the crosshair, hold F takes all near | same |
| Plates | Big scrap broken by the axe into small scrap | same, through `Dig2Rig.AxeAlso` |
| Bench | Built by hand from 6 scrap metal, within 5 m of the crash's reserved spot. Rises, sounds, words | same, through `LoopCraft.ByHandBench` |
| Menu | Left click on the bench: a list with name, cost, have / need, MAKE | same |
| Recipes | Warm clothes (cloth + metal), rifle ammo (powder + metal = 45 rounds) | same |
| Reach | The pack plus what lies within 5 m of the bench | same |
| Numbers | `craft.*` rows in numbers.csv | `CrashWatchSheet.cs`, `CrashWatchSettings.cs` |
| Gate | Play-through on seeds 1 to 3, restart and death | `CrashWatch/Editor/CwProbeCraft.cs` |

All of it counts items. Nothing has a weight.

## What this order adds

1. **Recipes in kilos and counts.** Bulk (logs, rock, ore, metal, planks, plate) in kg. Loot (sticks, cloth, the coat, components) in counts. One table of recipe rows, all stand-ins.
2. **Order of making.** Axe by hand (stick + rock). Bench by hand (30 kg logs + 10 kg metal). At the bench: clothes (the dead man's coat + 4 cloth, no metal), then ammo.
3. **Reach.** What lies within 5 m of the bench counts, on the ground or on the sledge. The menu reads "22 / 30 kg logs", "3 / 4 cloth".
4. **Unlocks.** A recipe is hidden until its key material first comes within the bench's reach. Then it appears with a sign, seen and heard. Bench level 2 costs 80 kg logs and opens the next group. The state is saved.
5. **Processing, as one rule.** A place takes kg of input and time, and gives kg of output with a loss share. Two first rows:
   - sawing place: logs into planks, 80 %;
   - plate: scrap heated at a burning fire, then worked at the bench, 10 kg gives 7 kg.
   A smelter or a kiln later is one more row.
6. **The switch.** `craft.on` = 0 in the play world gives today's numbers. The playground runs it on.

## The contract with hauling (proposed)

Crafting asks; it never reads a piece. One static class that Coder 6 owns, `GE.Survival.Haul.HaulStock`:

| # | Call | Meaning |
|---|---|---|
| 1 | `float KgNear(string material, Vector3 at, float r)` | kg of that bulk material within r metres, flat distance: ground, piles, a sledge standing there. Not what he holds |
| 2 | `int CountNear(string item, Vector3 at, float r)` and `int PiecesNear(string material, Vector3 at, float r)` | counted items lying there; and the number of bulk pieces, for "5 logs, 35 kg" |
| 3 | `float TakeKg(string material, float kg, Vector3 at, float r)` | takes whole pieces, nearest first, until at least kg; returns the kg taken. Too little there: takes nothing, returns 0 |
| 4 | `int TakeCount(string item, int n, Vector3 at, float r)` | the same for counted items, all or nothing |
| 5 | `void Put(string material, float kg, Vector3 at)` | **my addition:** one bulk piece of that weight lying at the point, for processing output |

Ids: bulk `log`, `rock`, `ore`, `metal`, `plank`, `plate`; counted `stick`, `cloth`.
Counted items in his pack I read from the pack and add myself.
Cost asked of hauling: about 6 calls a second near the bench, one per menu row per frame while the menu is open, no allocation.

## What I build next, in order

1. The recipe table and the rule "enough of every line, then take, then make", with a gate on a data-only stand-in for hauling.
2. Unlocks and bench levels, saved.
3. The one processing rule with its two rows.
4. The menu lines and the unlock sign, in the slice's look.
5. The playground start, once Coder 6's pieces are on its branch.

## Open, with my pick

- **Takes more than it needs.** Whole pieces are taken, so 30 kg of logs may eat 35 kg. My pick: the surplus is lost for now and the menu says what it will take. A later step could leave an off-cut.
- **What "heated" means for plate.** My pick: the scrap lies within 2 m of a burning fire for the heating time, then within the bench's reach it is worked. Wood and fire rules are not touched; I only ask whether a fire burns there.
