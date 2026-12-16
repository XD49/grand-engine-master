# ITEMS-1, step 4 (pick-up), with rulings 2 and 3: Coder 2, 16 Dec 2026

Branch survival/items:
- 73f21d8c: reeds/grass rule change, make cap, ItemsDiag.Holes
- **4ebfd3ba**: the FireRig hook, in its own commit
- **b4097425**: step 4 on the Items side

`git merge-tree` against origin/survival/oneworld: clean.

## Cons first
1. **Reverting the FireRig commit alone breaks the build.** ItemsRig sets `FireRig.ItemsCost` / `ItemsTake`. To drop pick-up, revert both 4ebfd3ba and b4097425. Items now references the FireScene assembly; FireScene does not reference Items, so there is no cycle.
2. **Net 2 has 0 grass within 500 m of the spawn** (the scene check). It has 65 in the 1 km proof square. Not tuned further, as ruled. Net 2 also has no machine within 500 m; that is the Lead's placeholder row.
3. **The frame budget can overshoot by one step.**
   - Worst frame over a whole run, teleports included: 2.06-3.44 ms (net 2: 3.44).
   - Worst single step: 0.65-0.75 ms on the five final runs; one 1.86 ms jitter in the 13 earlier runs.
   - One GC collection (3.76 ms) landed inside a step before closures were removed; 0 since, in 14 runs. GC cost belongs to the whole heap, and incremental GC is already on.
4. **Boughs go to the pack** (the table's Carry.Pack: bedding/roof), not to kindling. The brief does not name boughs. Say if they should be kindling.
5. **No HUD shows the pack yet.** A take is logged (`ITEMS took ... (pack: kindling 2, cobble 1)`). `ItemsRig.Pack` is the count, and the take still needs a HUD or a Say() line.
6. **Pick-up is not proven in a windowed Play** (no windowed run on the laptop, per the Lead's rule). The scene check drives the hook with the same calls TapF makes.
7. **Taken things stay gone only for the session.** `ItemsRig.Taken` holds their keys; page save is step 5.
8. **The small-thing trigger box is approximate.** It is built from the parts' local boxes; a rotated part counts as a cube of its longest side.

## Ruling 3: reeds and grass (Lead yes 12-15, done)
- Read-only diag: `ItemsDiag.Holes`.
  - Reeds died on "still water 0-15 m": Wet ground lies by running water, and the call names only the nearest water.
  - Grass died on the knoll stand-in: 0.05 m sat above the Open ground's p90.
- Change:
  - Reeds: `wetIsEnough`. Sub Wet counts by itself; River ground still needs still water 0-15 m.
  - Grass: knoll >= 0 m (STAND-IN); the wind test was removed, since wind >= 1.2 passed all Open ground.
  - Both rows carry a note in the table.

| 1 km square | reeds | grass |
|---|---|---|
| net1 | 0 -> 165 | 0 -> 61 |
| net2 | 0 -> 131 | 0 -> 65 |
| net3 | 5 -> 133 | 23 -> 151 |
| net4 | 0 -> 83 | 0 -> 55 |
| valley1 | 20 -> 189 | 14 -> 167 |

Within 500 m of the spawn (scene check):

| map | reeds | grass |
|---|---|---|
| net1 | 87 | 29 |
| net2 | 80 | **0** |
| net3 | 74 | 42 |
| net4 | 54 | 13 |
| valley1 | 184 | 39 |

## Ruling 2: one make is capped
- `ItemShapes.Make(row, it, y, local, steps)` makes only the root. Each part, and then the body (collider + Rigidbody, or the trigger box), goes into a list of struct `Step`s (no garbage).
- The rig runs one step at a time and checks its 2 ms budget between steps. A cell is finished when its steps are done.
- The log jam (5 parts) now spreads over frames.
- The scene check logs the slowest single step and fails above 2 ms. GC is noted per step and per frame.

## Step 4: pick-up
- **ItemsPack**: kindling rows (reeds, twigs, charred bark, grass) give one count "kindling". Pack rows (cobble, boughs) and "flake" (step 6) count by id. Physical and fixed rows are never taken.
  - `row.count` per take = 1, a placeholder.
- **ItemsRig.Pickable**:
  - searches the made things in the 3x3 cells round the body, within `reachM` 2 m
  - scores them with FireRig's own `AimCostOf` (degrees off the flat aim from the camera, + 5 per m from the body)
  - `Take` puts the thing into the pack, destroys it, and adds its key to `Taken`; `Make` skips taken keys.
- **FireRig hook (4ebfd3ba)**, 6 added lines:
  - FireRig.cs 703-706: `ItemsCost`, `ItemsTake`, `TapTakesItem(itemCost, endCost, pieceCost)`; an item is taken only when its cost is lower than both.
  - FireRig.cs 934-935 in `TapF`: the hook is asked after `Pickable`, before `TapTakesEnd`.
  - Null hook: cost MaxValue, so the tap is unchanged (test). A held trunk still returns first.
- **Colliders**: small things (kindling and pack rows) get a trigger BoxCollider round their parts, made as their last step. They are not walked into and can be hit by a ray.

## Checks
- Tests: Items 13/13. New tests:
  - KindlingSourcesBecomeOneCount...
  - TheFTapIsUnchangedWithNoItemsHook
  - SmallThingsGetATriggerBox...
  - MadeInStepsIsTheSameThingAsMadeAtOnce
- Full suite: 528 total, 518 passed, 1 failed (ForestStandTests.CostOfABurningStand, the known one), 9 skipped.
- Scene check (batch, nets 1-4 and valley1): all PASS.
  - The hook is set while the rig runs.
  - Twigs, reeds and cobble are taken through FireRig.ItemsCost / ItemsTake (aim cost 3.0): +1 each, gone from the world, key kept. The log jam stays.
  - Logs and pages: reports/playtest/2026-12-15_items1/step3/scene_*.

## Next (for whoever picks this up)
- **Step 5**: on page export/import, write and read `ItemsRig.Taken` keys in Page.Extra["items"].
  - Hooks: GroundData.PageExported / PageImported; set Changed = true; save on Saving / Reloading.
  - Pattern: WoodFireFreeze.cs.
  - Keys are `cx:cz:id:K.member` on 64 m item cells. Pages are the ground's own: map keys to pages by the thing's position.
- **Step 6**: an edge rock struck with a held cobble drops a flake (`ItemsPack.Flake`).
