# CRASH-1 crash site grey-box v01 (Level Designer, 20 Dec 2026)

Brief: Lead CRASH-1, piece 1 of `reports/design/story-v5-build-plan.md`. Grey boxes only, real metres, nothing in the Unity project.

## Files
- `CrashSite_v01.fbx`: 120 objects, about 2,000 tris.
  - `HULL_`: the three hull shells plus fin, bulkheads and seats.
  - `WING_`, `ENG_`, `DEB_`: wing, engines and debris.
  - `BERM_`: snow berms.
  - `SCORCH_`: the burnt strip and the gouge.
  - `PT_`: empties for the Coder.
  - `MRK_`: stand-ins for the bodies, axe, bench and lockers. Swap these for the real ones.
- `CrashSite_v01.blend`: the same scene, plus the stand-in trees, fire cones and fog. Those extras are not in the FBX.
- `CrashSite_v01_plan.png`: top-down plan, cut at 2.3 m so the insides show. It has labelled points, the eye order and the two hull interiors.
- `CrashSite_v01_still_A.png` and `CrashSite_v01_still_B.png`: eye-level views (1.7 m) from the spawn.
- `points.json`: every point, the trail line and the hull outlines.
- Scripts:
  - `tools/blender/make_ld_crashsite_v01.py` (`-- all|export|plan|stills`)
  - `tools/level/ld_crashsite_v01_sheet.py` (labels)

## Cons first
1. **Flat ground is not checked.** The wreck needs a strip about 25 x 130 m with slopes under about 5 °. I have not checked the ground at the seed 1 spawn of `Survival_Loop`. On a slope the hulls will float or dig in.
   - The scorch strip and the gouge are flat meshes at z 0.03-0.05. In the game they are probably better as terrain paint or decals.
   - The berms could be terrain bumps instead of meshes.
2. **Stand-in trees will clash with the world's own trees.** The Coder must clear trees from the trail (centre line in `points.json`, 14 m wide) and from the hull outlines. I kept no trees within 8 m of the spawn, as in land rules v03.
3. **The insides may not be dark in the game.** In the stills the fog box glows inside the hulls, so they look grey. How dark they really are depends on the game's ambient light and fog. Check this in Unity; an interior light-blocker may be needed.
4. **Tilted hulls leave gaps.** The tail is rolled 6 ° and the nose 5 °, with the nose dipped 3 °. One bottom edge sits in the snow and the other stands up to about 0.3 m off the ground, which leaves a visible gap under the hull.
5. **The camera will be tight in the nose.** All openings and walk ways are at least 1.4 m wide and 2.1 m high. The tightest are the nose corridor and its bulkhead door (1.4 x 2.1 m) and the tail far end (1.8 m wide, 2.4 m high). The third-person camera will touch walls in the nose; see the camera clipping research.
6. **Collision needs mesh colliders.** The hulls are hollow shells, so use non-convex MeshColliders on `HULL_*`. Boxes are enough for `DEB_*`.
7. **Bodies carry no facing.** The `PT_Crew_*` empties hold position only. The `MRK_Crew_*` boxes show how each body lies.
8. **Some choices are my guesses, not the brief:**
   - What is at each far end: L1 an arms locker, L2 a supply locker, L3 the flight deck.
   - Which crew are where.
   - The plane type: a generic high-wing twin-engine transport, not modelled on a real aircraft.

## The layout
- **The approach:** the plane came in low from the south.
  - It snapped dead trees at the impact end (F8).
  - The tail broke off first and lies about 40 m south of the spawn.
  - The torn engine and the outer wing lie between the tail and the hold.
  - The hold spun as it slid, so its torn rear mouth faces the spawn.
  - The nose went furthest and dug into a snow bank about 45 m north.
- **The trail:** 120 m long, a 10 m scorched strip with a 3 m gouge, between broken snow berms (0.7-1.1 m high, with gaps about 3 m wide to step through).
- **Hulls you walk into (all three):**
  - **Hold** (15 m long, 4.0 m wide inside):
    - Crew seats along both walls, with C2 and C3 strapped in.
    - A crate in the middle.
    - A cargo jam at the front, with a way out 1.6 m wide.
    - L2, the supply locker, at the far end.
  - **Tail** (11 m), entered from its torn end:
    - It narrows from 4.0 m to 1.8 m and gets darker.
    - A crate lies across it halfway, leaving a 1.5 m gap.
    - L1, the arms locker, is at the dead end.
  - **Nose** (10.6 m), entered from its torn end:
    - A bulkhead door, then a 1.4 m corridor with a bunk, a radio rack and C7.
    - Then the flight deck with two seats, the pilot C6 and L3.
- **Openings:** every torn mouth is about 4.0 m wide and 3.6-3.8 m high inside.

## Where the eye goes from the spawn (facing east)
1. **The burning mouth of the hold (F1), 8-9 m away.** It is the biggest dark shape and the brightest point in a grey world.
2. **The axe, 4 m away**, with its red head on white snow, in front of that fire. The body C1 lies beside it, so the first search is right there.
3. **The far fire glows.** F4 is 30 m to the south-east and F6 is 27 m to the north, at the edge of the fog. They pull you along the trail both ways, towards the tail and the nose, which are hidden in the fog (about 40-45 m away).
4. **The bench** in the lee of the hull, 12 m away. You see it as you walk towards the hold. It is a cargo pallet on two crates, lit by F1.

## Points

The coordinates below are Unity coordinates: x = east, y = up, z = north, in metres from the spawn.

| Point | What | x | y | z |
|---|---|---|---|---|
| PT_Spawn | wake point, facing east (+x) | 0.0 | 0.0 | 0.0 |
| PT_Axe | axe | 3.6 | 0.0 | -1.9 |
| PT_Bench | bench / first craft | 10.6 | 0.0 | 6.0 |
| PT_Fire_01 | F1 mouth of the hold (biggest) | 7.2 | 0.0 | -2.4 |
| PT_Fire_02 | F2 wing-stub engine | 17.0 | 0.0 | -1.2 |
| PT_Fire_03 | F3 torn engine | 10.8 | 0.0 | -20.0 |
| PT_Fire_04 | F4 wing fuel | 25.0 | 0.0 | -16.5 |
| PT_Fire_05 | F5 tail break | 19.0 | 0.0 | -31.6 |
| PT_Fire_06 | F6 fuel pool in the trail | 17.4 | 0.0 | 20.0 |
| PT_Fire_07 | F7 nose break | 24.2 | 0.0 | 27.8 |
| PT_Fire_08 | F8 impact scar | 17.0 | 0.0 | -60.0 |
| PT_Crew_01 | C1 thrown clear, by the axe | 5.6 | 0.0 | -4.2 |
| PT_Crew_02 | C2 strapped in, hold | 10.8 | 0.4 | 3.2 |
| PT_Crew_03 | C3 strapped in, hold | 16.4 | 0.6 | 3.0 |
| PT_Crew_04 | C4 by the torn engine | 13.0 | 0.0 | -18.5 |
| PT_Crew_05 | C5 under the wing edge | 23.0 | 0.0 | -9.5 |
| PT_Crew_06 | C6 pilot, flight deck | 22.8 | 1.1 | 38.0 |
| PT_Crew_07 | C7 radio operator, corridor | 23.3 | -0.1 | 36.1 |
| PT_Loot_Tail | L1 arms locker (my pick) | 15.6 | 1.0 | -42.5 |
| PT_Loot_Mid | L2 supply locker (my pick) | 17.4 | 0.0 | 6.9 |
| PT_Loot_Nose | L3 flight deck (my pick) | 23.6 | 0.2 | 38.5 |
