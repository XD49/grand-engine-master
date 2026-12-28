# LD-LAND-GAP-1: what differs between the game's land and the 8 km land

A brief for a later coder job. Read from Coder 3's branch on 24 Dec 2026, not run in Unity. Nothing here is needed for the first sleeper play.

## Weak points first

1. **Every place moves.** The same seed gives a different land. All crash, sleeper, wreck and Watcher places must be found again.
2. **Ice, water and banks are finer in the game than in most of my counts.** I counted on 9.8 m cells. On 1 m ground, seven of nine sleeper places failed.
3. **Not tested on 8 km:** frame time, loading time, memory, snow and saves.
4. **The storm wall at the edge is not made.** Its look and its cold are a job of their own.

## What differs

| | The game today | The 8 km land |
|---|---|---|
| Size | 5,000 m square, 512 cells | 8,000 m grid, 816 cells. The land is a rough circle of about 3,200 m radius, then it sinks to flat snow over 800 m |
| Edge | A rim of hills, one gap for the river | Low land all round, some hills near the edge |
| Rivers | All leave by one gap | One broad winding valley from gap to gap, and side valleys |
| Big mountain | None is set. The Watcher takes the highest ground within 4 km | One, 750 m high, 1,410 m in radius, 1,700 m from the middle. Its direction comes from the seed |
| Start | 400 m or more from the edge | 2,000 m or more from the flat snow, and 2,900 to 3,500 m from the mountain |
| Crash | 8 m east and 130 m south of the land's own start | At the land's own start |

## What must go into the game

1. **`ValleyNet.cs`:** the round rule. `tools/level/ld_gen8/make_round.py` writes the changed file. It adds 122 lines and changes 15. I ran it on Coder 3's file of today and it still fits. With `roundR` at 0 it must give today's land.
2. **The settings.** `netJson` in `LoopTerrainSettings.asset` is empty today. The 8 km land needs: `roundR=3200;worldM=8000;cells=816;startGiantMinM=2900;startGiantMaxM=3500;deepenK=0.5;giant=x,z,750,1410`.
3. **A little code for the mountain.** Its x and z depend on the seed, so they cannot stand in one fixed line. `patch/raid.cs.txt` shows the sum.
4. **`startSiteM` must go from (8, -130) to (0, 0).** If it stays, every place I counted is 130 m off.
5. **The hard stop.** `TerrainOne.EdgeM` stops him 5,000 m from the start. Check it against the new edge.
6. **Check again:** the Watcher's seat, the crash strip, the sleepers' rule, cover rocks, trees, the map and old saves.

**Not needed any more:** the ramps and the cliff line of LD-MAP8-1 and LD-CLIFF-1. The director wants no line, no gate and no planned way.

**Time:** LD-MAP8-1 guessed 4.5 days with the ramps, so about 3.5 without. That is my guess for a person; no coder has seen it.

**Good if:** seeds 1 to 3 show the same crash heights and lakes as my maps, and `roundR` 0 gives exactly today's land.

## Which of my pages stand on the 8 km land

The order is the order of work once the land is in the game.

| Page | When the land goes in |
|---|---|
| LD-SLEEPER-1, and the second table of LD-RAID-GROUND-1 | **Make the list again on 1 m ground.** Seven of the nine places fail or must move |
| LD-TRIP-UP-1 | Counted on 1 m ground already. Check seeds 1 to 3 against the game, then done |
| LD-CLIFF-FREE-1 | **Count the finds again on 1 m ground.** The rule stays. Its pilot and wreck places are replaced by LD-TRIP-UP-1 |
| LD-CLIFF-PATCH-1 | The heights came from the game's own code with this land. Its "small wreck" mark is out of date, the rock is not |
| LD-FAR-1, LD-FIRST-8, LD-MAP8-1 | Far views and maps. Compare the maps, no recount |
| LD-CLIFF-1 to 3, LD-CLIFF-TEST-1 to 3, LD-ABOVE-1 and 2, LD-MARK-1 to 4 | **No recount.** They stand on the cliff line and the planned ways, which the director dropped. The mast's place is in LD-TRIP-UP-1 now |

**On the game's land of today:** the first table of LD-RAID-GROUND-1. When the 8 km land goes in, that list is dead and `sleepers_game_land.json` must be replaced.

**Art's rock patch, seed 2 of LD-CLIFF-PATCH-1, is a real piece of the 8 km land.** It cannot be found in the game today.
