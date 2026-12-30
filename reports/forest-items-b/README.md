# FOREST-ITEMS-B: what home asks of the office

Coder 6, 31 Dec 2026. Code: survival/forest-items-b-3, commit ee17f7ed4. Nothing in b-3 has run in Unity yet. All numbers are stand-ins.

The new rows in things.csv, materials.csv, foods.csv, hot_carry.csv and bushes.csv are already on the branch. The office adds none of those.

## The berry bush, the hot stone and the embers tin

1. Placement row for the bush. Id `berry_bush`. As its square is made: `LoopBushes.Put("berry_bush", spot, turn, placedId, back_days)` (GE.Survival.Loop). It finds the height itself and gives null with the switch `item.berry_bush` off. As its square goes: `LoopBushes.TakeAway(bush)`. back_days = 20, from the office's row; there is no such number in home's code.
2. Kept store, picked bush. `LoopBushes.I.Picks.All` is placed id -> the time picked (ground PlayTime, seconds). After a load: `LoopBushes.I.Picks.Set(placedId, time)`. A bush whose berries are back leaves the list by itself.
3. Kept store, a carried thing's heat. The object in the bag's place is a `HotThing`: its kind's id, C now, FirstC. For the embers tin and the hot stone alike. Not saved today.
4. HotStones.cs, two small calls:
   - Taken(key): forget a stone's number as it is picked up. Today it goes on giving warmth at the empty place while it cools (FeltC sums every kept number).
   - Put(key or thing, C, kg, now): a stone set down hot starts at that heat. Then a hot stone can be laid in a ring again.

## The item table

5. `empty_tin` needs a row in ItemTable.asset, so it can lie at his feet when the pack is full. It is never placed by rule. Without the row the empty tin is lost when the pack is full.

The berries need no ItemTable row and no ground pickup of their own: they come from the bush. An earlier note asked for one; that is dropped.

## The build mode's hook for the stone hearth

6. `build-hook.patch` in this folder changes `Loop/Grid/GridBuild.cs`. Key B then offers what `BuildExtras.All` holds, after the big slab. With `item.hearth` off that list is empty and B is as today. It is not on the branch, and it has not run in Unity.
