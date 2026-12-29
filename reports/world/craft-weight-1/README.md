# CRAFT-WEIGHT-1: crafting by weight, unlocks, processing

Branch `survival/craft-weight-1`, with `survival/haul-weight-1` 6f40c9778 merged in. All numbers are stand-ins.

## Weak points first

1. **Nobody has played it.** The gate walks and clicks with made keys in batch. Feel is not judged.
2. **The gate helps itself.** It lays the logs, the sledge load, the fire and the last powder tin, and it carries the planks and the glowing scrap to the bench. Each line says so. The full haul by hand from start to end is not proved.
3. **Eight rows of the approved list are only rows or half rows.**
   - Fire, rock ring, hot food, sledge, shelter: the cost is in the sheet, nothing is made here. Their owners make them.
   - Pickaxe, flashbang, binoculars: made at the bench, but they come out as grey boxes with no use yet. The playground gate does not make them.
4. **No sleeper core lies in the playground,** so the flashbang row cannot open there.
5. **`craft.on` = 0 giving clothes.cloth 3 in the play world is not proved here.** This branch's sheet still has the slice's 1; the office sets 0 and 3 on the trunk.
6. **Planks look like one thick round log.** A wood piece is drawn round whatever its kind. That drawing is Coder 6's file; not changed.
7. **The menu stands in the middle and covers the thing he works at.** Kept, because the order said to use the slice's menu.
8. **The finished plate is hard to see:** a small dark piece on the dark ground plate.
9. **Everything is grey box:** bench, sawing place, plates on the ground.
10. **Still open from the slice:** F picks up nothing on seed 2 (next); the let-go toss at the bench; restart and death; seed 3.

## Results

| Check | Result |
|---|---|
| Rules gate (batch), 14 of 14 rows of the approved list | PASS, `gate_rules.txt` |
| Playground gate (batch, made keys), all sections | PASS twice, 0 errors, `gate_playground.txt` |
| Old playground gate with crafting off | 24 ok, 3 red: the free cursor at the old bench list, and two on setting a stone slab. The hauling page records the same three in batch on the trunk; I did not rerun the trunk myself |

- The bench is refused at 29 kg of logs and made at 30.
- Warm clothes are hidden, and appear with the sign only when the cloth is home.
- 26.0 kg of logs give 20.8 kg of planks (x 0.8).
- 11.0 kg of glowing scrap gives 7.7 kg of plate (x 0.7).
- The frozen player was the playground's second pack script; fixed by Coder 6, not here. No second cause was seen.

## Start in three lines

1. Open `Survival_Playground`, press Play, wait about 6 s: scrap, stones and a dead man's bundle are laid by the camp.
2. Tab, click BENCH: make the axe (stick + hand rock), then the bench (30 kg logs + 10 kg scrap), then the sawing place.
3. Bring cloth and coat to the bench for clothes; logs to the saw for planks; scrap to a burning fire, then the bench, for plate. Left click opens a place.

## My picks, to confirm

- Pickaxe, flashbang and binoculars need bench level 2.
- One core gives 4 flashbangs.
- The axe the playground used to give is taken back, because the axe is the first thing he makes.
- Picking the clothes up from the plate: one more F press. Built as ruled; whether it makes the moment worse needs a player.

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
2. **Order of making.** Axe by hand (stick + hand rock). Bench by hand (30 kg logs + 10 kg metal). Sawing place by hand. At the bench: clothes (the dead man's coat + 4 cloth, no metal), then ammo.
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
| 7 | `void PutItem(string item, int n, Vector3 at)` | n counted items lying at the point, picked up like loot |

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

- **Every processed thing has a use.** Logs to planks to bench level 2 (40 kg planks). Scrap to plate to ammo (2 kg plate + 1 powder tin).
- **The sawing place** is made by hand from 20 kg logs + 5 kg scrap and needs the axe, which is not used up.
- **Made things come out as items** at the bench's output point: the clothes, an ammo box. Putting them on or loading them is his second step. The +3 coat found at the wreck is not touched.
- The axe and the bench stay hand-made and are outside the automation rule.

## Open, with my pick

- **What "heated" means for plate.** The scrap lies within 2 m of a burning fire for the heating time, then it is worked at the bench. Fire rules are not touched.
