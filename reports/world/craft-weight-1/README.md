# CRAFT-WEIGHT-1: crafting by weight, unlocks, processing

Branch `survival/craft-weight-1`, cut from `survival/craft-slice-1` 8ac2f858c, with `survival/haul-weight-1` 5043cf75e merged in.
This page says what the slice has, what this order adds, the contract with hauling, and how the rule is shaped.
The rules and their gate are written; the gate's result is in `gate_rules.txt` beside this page once it has run.

## Weak points first

1. **Hauling by weight is not on Coder 6's branch yet.** The contract is agreed (29 Dec), the class is not written. My gate runs on a data-only stand-in for hauling. A playground start with real logs, rock and a sledge waits for that class.
2. **The contract grew by two calls beyond the order's two questions.** `Put` (a bulk piece out of processing) and `PutItem` (a made thing lying at the bench). Coder 6 agreed to `Put`; `PutItem` and the id `glow_scrap` were sent on 29 Dec and are not answered.
3. **The playground does not read numbers.csv today.** My pick: crafting reads its own `craftw.*` rows from the same file itself, in any world. In the sheet reader I added one line that gives the rows a home, nothing else.
4. **The slice lives in the crash folder, which this order closes.** All new code is in a new folder `_Survival/Craft/` of mine, plus one small file `Core/CraftNumbers.cs`. The slice's files are not changed.
5. **The level 2 group needs something to open.** I put one stand-in recipe there, a pick from planks + plate. It is my invention, not in any order; say if it should go.
6. **Picking up the made clothes: not played yet.** My pick is to build it as ruled; I will say after the first playground run if it makes the clothes moment worse.
7. **Open from the slice, parked by the Lead:** F picks up nothing on seed 2; the let-go toss of wood at the bench; the two mouse clicks never proved in batch.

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
2. **Order of making.** Axe by hand (stick + rock). Bench by hand (30 kg logs + 10 kg metal). Sawing place by hand. At the bench: clothes (the dead man's coat + 4 cloth, no metal), then ammo.
3. **Reach.** What lies within 5 m of the bench counts, on the ground or on the sledge. The menu reads "22 / 30 kg logs", "3 / 4 cloth".
4. **Unlocks.** A recipe is hidden until its key material first comes within the bench's reach. Then it appears with a sign, seen and heard. Bench level 2 costs 40 kg planks and opens the next group. The state is saved.
5. **Processing, as one rule.** A place takes kg of input and time, and gives kg of output with a loss share. Two first rows:
   - sawing place: logs into planks, 80 %;
   - plate: scrap heated at a burning fire, then worked at the bench, 10 kg gives 7 kg.
   A smelter or a kiln later is one more row.
6. **The switch.** `craft.on` = 0 in the play world gives today's numbers. The playground runs it on.

## The contract with hauling (agreed with Coder 6, 29 Dec)

Crafting asks; it never reads a piece. One static class that Coder 6 owns, `GE.Survival.Loop.HaulStock` (file `Loop/HaulStock.cs`):

| # | Call | Meaning |
|---|---|---|
| 1 | `float KgNear(string material, Vector3 at, float r)` | kg of that bulk material within r metres, flat distance to the piece's middle: ground, piles, the load of a sledge standing there |
| 2 | `int PiecesNear(string material, Vector3 at, float r)` | the number of bulk pieces, for "5 logs, 35 kg" |
| 3 | `int CountNear(string item, Vector3 at, float r)` | counted items lying there. A bundle of sticks counts as its sticks |
| 4 | `float TakeKg(string material, float kg, Vector3 at, float r)` | takes whole pieces until at least kg; returns the kg taken. Too little there: takes nothing, returns 0 |
| 5 | `int TakeCount(string item, int n, Vector3 at, float r)` | the same for counted items, all or nothing |
| 6 | `void Put(string material, float kg, Vector3 at)` | one bulk piece of that weight lying at the point |
| 7 | `void PutItem(string item, int n, Vector3 at)` | **sent, not answered:** n counted items lying at the point, picked up like loot |

Coder 6's meanings:
- "log" is every wood piece bigger than a stick. A felled stem is one piece, so 30 kg of logs can use up a 200 kg stem. It takes a piece that alone fits first where it can.
- Burning, hot and ash wood never counts. Nor what he holds or drags, nor wood built into something.
- The pack is not included; I add its counted items myself.
- "plank" burns like wood, "plate" never burns. Their look is a stand-in.
- The sledge load counts only while `haul.by_weight` is on.
- The three asking calls make no garbage.

Ids: bulk `log`, `rock`, `ore`, `metal`, `plank`, `plate`, `glow_scrap`; counted `stick`, `kindling`, `cloth`, `coat`, `powder`, `axe`, `clothes`, `ammo_box`.

## How the processing rule covers later automation (director, 29 Dec)

1. **Place apart from worker.** A place is a row (input, output, share, time) with an input point and an output point. A worker only starts a batch, with one call. The player is the worker "hands"; a machine later makes the same call. The gate starts the saw once as "hands" and once as "a machine" and gets the same planks.
2. **Carriers.** A place takes from the stock at its input point and gives to the stock at its output point. The stock today is the ground, a pile or the sledge. A belt or a chest later answers the same calls.
3. **Fixed points.** Each place has one input point with a reach and one output point. The saw's are 2 m apart in the gate. The bench has an output point too, where plate and made things are set down.
4. **Sleep.** Only running batches are held, each with the time it ends. The gate adds 500 idle places and counts zero looks in 100 ticks. A fire's heating is looked at on a slow look while its scrap lies there, because the fire may die.
5. **A hauled thing as a key.** A recipe's key is any id: a material, a counted item or a big thing. The gate hauls a stand-in "stolen press" to 4 m from the bench and its recipe appears. No machine is built.
6. **Not built:** smelter, molten metal, any automation.

## The Lead's three rulings (29 Dec), as built

- **Every processed thing has a use.** Logs to planks to bench level 2 (40 kg planks). Scrap to plate to ammo (2 kg plate, plus 1 powder tin and 1 kg scrap).
- **The sawing place** is made by hand from 20 kg logs + 5 kg scrap and needs the axe, which is not used up.
- **Made things come out as items** at the bench's output point: the clothes, an ammo box. Putting them on or loading them is his second step. The +3 coat found at the wreck is not touched.
- The axe and the bench stay hand-made and are outside the automation rule.

## What I build next, in order

1. The recipe table and the rule "enough of every line, then take, then make", with a gate on a data-only stand-in for hauling.
2. Unlocks and bench levels, saved.
3. The one processing rule with its two rows.
4. The menu lines and the unlock sign, in the slice's look.
5. The playground start, once Coder 6's pieces are on its branch.

## Open, with my pick

- **Takes more than it needs.** Whole pieces are taken, so 30 kg of logs may eat 35 kg. My pick: the surplus is lost for now and the menu says what it will take. A later step could leave an off-cut.
- **What "heated" means for plate.** My pick: the scrap lies within 2 m of a burning fire for the heating time, then within the bench's reach it is worked. Wood and fire rules are not touched; I only ask whether a fire burns there.
