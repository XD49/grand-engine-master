# LAND-KEEP-1: Alt+R does not make the same land again

Branch `survival/land-keep-1`. Switch: `TerrainSettings.keepLandOnRestart` (ON; off = made again each time, as before).

## Weak points
1. **The black screen is still 24 to 25 s.** The land was about 17 s of it. What is left is everything that must be new: the hull night, the cover rocks, the crash.
2. **The first start is not faster** (about 46 to 50 s): there is nothing to keep yet.
3. **The first version kept nothing.** It was written for the moving-window land; the game uses one fixed patch. The proof caught it. The moving window is kept too, but only a unit test has checked that, no play.
4. **Only seed 1, only Alt+R.** A death uses the same restart but was not run. "Another seed makes the land again" is shown by a unit test, not in play.
5. **The kept land stays in memory for the whole Play.** Memory in use after a restart was the same with the switch on and off (about 910 MB); the store's own size was not measured.
6. Nobody has played it.

## Times (black screen, laptop, one run each way)

| | first start | Alt+R 1 | Alt+R 2 | Alt+R 3 |
|---|---|---|---|---|
| made again (switch off) | 46.3 s | 42.2 s | 41.4 s | 40.9 s |
| kept (switch on) | 49.7 s | 24.7 s | 24.3 s | 24.3 s |

Ground 13 s to 0.02 to 0.05 s; far land 1.3 s to 0.1 s.

## Proof
Three restarts in a row. Before each: he walks, digs a 90 cm hole, fells a tree and burns it.
- **The land, before anything else touches it:** all 1,048,576 points equal to the first start's, exactly, in eight values each (ground, born snow, born crust, ice, water, loose snow, packed snow, kind). The far land and water sheets too.
- **The hole, his trail, the felled tree and its fire: gone** after all three. Trees 18 of 18, wood 295 of 295, the clock back at 1260.
- **3 s after the picture comes back** the live snow differs from the first start's at about 75,400 points, by up to 5.7 cm at a point. It does the same with the switch off (up to 7.6 cm), so it is not the keeping.
- 0 exceptions, 0 SHEET REFUSED. Terrain tests 27 of 27.
- Run again with b69caeab6 merged in: all checks pass, black screen 25.4, 24.8 and 24.7 s, land kept three times (`facts/kept_merged.txt`). The switch-off run and the stills are from before that merge.

## What is kept
The valley map, the base ground, the water sheets' meshes, the far land's vertices. Taken right after the land is made, before anything in the game can touch it, and copied into a new ground at the restart, never shared. Another seed, shape or setting, or a missing part: made as before. The keys that make the land again by hand (End, F6, Home) also make it as before.

## Touched lines (Coder 4's folder, `Terrain/`)
- `TerrainOne.cs` 96, 139-143, 145, 151, 157, 159, 161, 166, 176, 180-181, 191
- `TerrainSettings.cs` 72 (the switch)
- `TerrainGen.cs` 67, 105 (takes a ready valley map)
- `GroundWindow.cs` 52, 59, 67-81
- `FarLand.cs` 18, 22, 37-38, 42, 55, 63, 101-105
- `WaterSurfaces.cs` 24-41, 45-50
- New: `LandKeep.cs`, `Tests/LandKeepTests.cs`; probe `WatchBeam/Editor/LandProbe.cs` and its asmdef reference to Dig2

No ValleyMap, ValleyNet, walker, snow code or numbers.csv change.

## Stills
The game's own night, 3 s after the picture comes back, nothing forced. `land_cold_start.png` and `land_after_alt_r.png` (the third Alt+R).
