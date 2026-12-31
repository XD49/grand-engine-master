# LAND-12K-1: numbers tied to a fixed start place (read from code, not run)

Not mine (named, not edited):
- `CrashWatch/CrashWatchRig.cs:202` BadCrashSeeds: ten seeds refused because of the old point (8, -130). Without the rebuild, seeds 8 and 12 are still swapped for seed 1 on 12 km, where the reason no longer holds.
- `CrashWatch/Resources/CrashWatch/first_sleepers.txt`: offsets from the crash, counted on today's land round (8, -130), seeds 1 to 40. On 12 km they point at uncounted ground. Seed 1 already misses sleeper 2 there.
- `CrashWatch/CrashWatchRig.cs:2139`: the Watcher's mountain is the highest ground within searchRadiusM 4000 m, clamped by the old TerrainOne.EdgeM 5000 round the world's zero point, not the 12 km edge (TerrainOne.InsideEdge is right on both lands).
- `CrashWatch/CrashWatchRig.cs:2167`: the far land's inner hole is 960 m round the zero point, not round the crash. On 12 km the zero point is the start centre; a crash 200 m off still lies inside.
- `CrashWatch/Editor` CwLayerSheets 44 and 83, CwProbeLayout 17, CwProbeStamp 37, CwScan 34: read startSiteM, which is (8, -130) on both lands. They must call StartPlaceM(seed). CwProbeClothes 30 and 198 name (8, -130) itself.

Measured from SpawnAt: the calm zone (startZoneM 400 m + 200 m) and the patrols. SpawnAt is pinned to NightScene.StartAt (CrashWatchRig 254), the start centre, not the wake place of the new layout (Lay.Stand). So with the rebuild they can be up to 200 m off the crash. Camp/PlayLog measures "height above the first camp" from the same point.

Mine, changed in this commit: the cold's zero height (TerrainOne.ColdFloorY) and the fog's floor (DayFog) were read at the start centre. They now read TerrainGen.CrashAt when the crash's stamp maker sets it, else the start centre as before.
