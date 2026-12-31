# KEPT-2: made and laid things in the one store, in shadow (31 Dec 2026)

Switch `kept.made` (works only with `kept.store`), both OFF. With them off there is no store, no id and no byte in the save.

## What is in

- Every wood piece gets a made id and a row the moment the fire makes it (`Fire/WoodFire.cs` calls `MadeHook`; `Kept/Wood/KeptWood.cs`).
- Things laid by hand get rows too (`Items/ItemsKept.cs`).
- The store runs in shadow: the game still reads today's lists only. The rows are compared at every save.

## The red of 31 Dec and its mend (9c99d5095)

The check `kept-made` was red on seeds 1 and 2: the save had 48 wood rows for 52 pieces.

- Cause: the fire makes its wood before the items name the land. `KeptWorld.For` then began an empty store. The wood's rows went and their ids were given out a second time, so 4 wood pieces took the rows of laid things.
- Mend: a store that has no land yet takes the name and keeps its rows. Another land tells its users to forget their ids. A wood piece keeps only a row that is a wood row with its own number.
- One new test: `Wood_made_before_the_land_is_named_keeps_its_rows_and_another_land_forgets_the_ids`.

## What was checked (c1717f9c8 = the mend with trunk f06ea541b merged in)

| Step | Result |
|---|---|
| compile | green |
| kept-made, seeds 1 and 2 | green: first look "same 42, lost 0"; after the load 52 of 52 by number; save, load, save gives the same section |
| kept-off | green |
| kept-scene, seeds 1 and 2 | green |
| tests (Kept, Items, Fire) | 183 run, 182 passed, 0 failed, 1 left out |

The one test left out is `The_fires_own_fingerprint_holds_with_the_hook_set`: it runs the fire's fingerprint tests of HEAT-1, which are not in the trunk yet.

Earlier, on the branch before the trunk merge: `kept-long` on seeds 1 and 2 green (1 of 12 stops passed with nothing taken; the pack refused a boulder).

## Weak points

- `kept-long` was not run again after the mend and the trunk merge.
- With `kept.store` on and `kept.made` off, a save's section read before the items name the land is now kept, where before the store began empty. Not checked by its own step; the Kept tests pass.
- The fingerprint test with the hook set has never run on the trunk (it waits for HEAT-1).
- Nothing in Play sets who made a thing (`KeptWorld.MakerNow`): one player, maker 0.

## Not yet seen by him

Nothing to see: the store is in shadow. With both switches on (`kept.store,1` and `kept.made,1` in `my-switches.csv`) the game must play exactly as with them off.
