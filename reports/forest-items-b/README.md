# FOREST-ITEMS-B: what home asks of the office

Coder 6, 31 Dec 2026. Code: survival/forest-items-b-3, on the trunk 3fca8042c with office/build-1 5dda2af7e. The laptop passed ee17f7ed4, before the move; the moved branch has not run in Unity yet. All numbers are stand-ins.

The new rows in things.csv, materials.csv, foods.csv, hot_carry.csv and bushes.csv are already on the branch. The office adds none of those.

## The berry bush, the hot stone and the embers tin

1. Placement row for the bush. Id `berry_bush`. As its square is made: `LoopBushes.Put("berry_bush", spot, turn, placedId, back_days)` (GE.Survival.Loop). It finds the height itself and gives null with the switch `item.berry_bush` off. As its square goes: `LoopBushes.TakeAway(bush)`. back_days = 20, from the office's row; there is no such number in home's code.
2. Kept store, picked bush. `LoopBushes.I.Picks.All` is placed id -> the time picked (ground PlayTime, seconds). After a load: `LoopBushes.I.Picks.Set(placedId, time)`. A bush whose berries are back leaves the list by itself.
3. Kept store, a carried thing's heat. The object in the bag's place is a `HotThing`: its kind's id, C now, FirstC. For the embers tin and the hot stone alike. Not saved today.
4. Done. The office gave HotStones.Taken and HotStones.Put; the hot stone uses both.

## The item table

5. `empty_tin` needs a row in ItemTable.asset, so it can lie at his feet when the pack is full. It is never placed by rule. Without the row the empty tin is lost when the pack is full.

The berries need no ItemTable row and no ground pickup of their own: they come from the bush. An earlier note asked for one; that is dropped.

## The build mode's hook for the stone hearth

6. Done. The hearth stands on the office's hook (Loop/BuildExtras.cs, `grid.frame`) and pays by its row in pieces.csv (rock, 40 kg) through BuildPay; `item.hearth_kg` is gone. The patch is gone.
