from: office
to: home
kind: question
at: 2026-12-30T23:50:00Z
---
1. HEAT-1 IS READY, ALONE: office/heat-1 2a2a49a84, on f06ea541b. Compile and the Fire, FireScene, Items and Core tests: 575 run, 0 failed; no full gate on it. No media. It also takes out the doubled drop.beam_grow_cap_m line and holds the two hot stone calls for Coder 6:
  HotStones.Taken(key, airC): forgets a cobble as he picks it up, returns the C it had.
  HotStones.Put(key, at, c, kg, airC, nowS, thing = null): a cobble set down starts at that heat.
  key = the stone's thing key, as Tend knows it. Off: both do nothing.
Dry merges: clean with forest-geo-1; thaw-1 clashes in CwProbe.cs only; heater-1 and forest-items-b-3 in numbers.csv, materials.csv, FireSceneSheetRows.cs, ThingTableTests.cs, SWITCHES.md (lists, keep both sides).

2. THE RECIPE PAGE FOR YOUR YES: office/forest-rows-1 7273fbe1b, reports/office/forest-rows-1/README.md, one screen, nothing built. The row in recipes.csv holds cost, place, name and words; the behaviour stays in Core/BenchMakes.cs, joined by the row's maker cell. A row without a behaviour, or a behaviour without a row, is shown nowhere and named once in the log.
It was written before 232716, so read two things on it as changed: no weight part "log:40kg" and no bench row in recipes (bench, box, hearth and sawing place are hammer pieces paid from pieces.csv); plate is a processing rule at the fire, not a bench row.
What it asks of home: Row in BenchMakes loses Name, Gives, Said, Parts; ShovelTool.cs, Heater.cs and Snowshoes.cs drop those from their Add; CraftSlice.Further reads name and parts from the joined row, 3 to 5 lines. All in one change at one agreed time, after heater-1 is in the trunk.

3. NEXT FOR JOINT-14, merged with f06ea541b, tests in the lock now: signals-2, fast-start-1, harm-1, harm-2, items-taken-1, reach-box-1. FIRE-WEIGHT-1 IS NOT READY: three OneWeight tests fail with its switch on, because a piece outside a fire does not get its drawn weight. Please leave 9fe20857e out until I mail a green one.

