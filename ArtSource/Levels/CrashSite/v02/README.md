# CRASH-1 crash site grey-box v02 (Level Designer, 20 Dec 2026)

This version follows the director's changes to v01, sent by the Lead:
- The game starts at night (20:00) and the fires are stepping stones.
- Fallen logs lie ready to drag to a fire.
- The tail locker holds ammo and one weapon part. The first weapon is made at the bench.
- The stills are night pictures.

The layout is the same as v01 (`../v01/README.md`), apart from the changes listed at the end.

## Files
- `CrashSite_v02.fbx` and `CrashSite_v02.blend`:
  - New: `MRK_Log_01..06` and `PT_Log_01..06`.
  - Renamed: `MRK_Tail_ArmsLocker` is now `MRK_Tail_AmmoLocker`.
- `CrashSite_v02_plan.png`:
  - The plan with dashed fire-to-fire hops.
  - A hop table (distance and whether the next fire can be seen).
  - A log table.
- `CrashSite_v02_night_A.png`: wake view from the spawn, looking east.
- `CrashSite_v02_night_trail.png`: from inside the trail, 7 m south of the hold, looking south.
- `points.json`: every point (logs carry `length`), plus `hops` with the line-of-sight results.
- Scripts:
  - `tools/blender/make_ld_crashsite_v02.py` (`-- all|export|plan|stills`)
  - `tools/level/ld_crashsite_v02_sheet.py`

## Cons first
1. **The line-of-sight check is only a sketch of the real test.**
   - **How it was tested:** one ray per flame height (0.9 m and 1.8 m), from a person standing 1.5 m from fire A at eye height 1.7 m towards fire B.
   - **What counts:** hulls, berms, debris and stand-ins block the ray. Trees do not count, so a real trunk could still hide a fire. Neither does terrain, which is flat here.
   - **On real ground:** the seed 1 slopes could hide a fire behind a rise. The hops must be checked again once the wreck sits on real ground.
2. **F5 to F8 is 28.5 m.** That is under 30 m, but at about 38 m of fog the fire is faint. F8 is also the smallest fire (size 0.5). If it reads weak in Unity, move F8 about 5 m north or make it bigger.
3. **The night fog in the picture is brighter than the real fog may be.** Blender's fog lights up warm round each fire. Unity's fog may not scatter fire light like this, so the "run to the glow" read could be weaker in the game. Check it in Unity early; a glow sprite or volume per fire may be needed.
4. **The wake view is only fire-lit.** The axe and C1 read because they are 4-7 m from F1. Anything further than about 10 m from a fire is black. That includes the bench at 12 m, which sits in the hull's shadow. The bench may need its own small light, such as a burning crate.
5. **Two fires moved to keep the chain unbroken:**
   - F2 moved 2 m further out under the wing stub, because the hold blocked it from F1.
   - F6 moved from the trail to the east side of the hold front, because the hold blocked it from F2.
   - Both new spots follow from the line-of-sight check, not from the director's words.
6. **Fires that go out break the chain.** The plan says the fires burn out one by one over the first hour. A fire that dies early breaks its hop. A suggested burn-out order is in the next section; it is my guess.
7. **Log weight is not set.** The logs are 4-8 m long and their weight in the game is not set. An 8 m log may be too heavy to drag.
8. All v01 cons still hold: the flat-ground check, clearing the world trees, the tilted-hull gaps, the tight camera in the nose and the mesh colliders.

## Fires as stepping stones

| Hop | Distance | Next fire seen? |
|---|---|---|
| spawn to F1 | 7.6 m | yes (in front of him on waking) |
| F1 to F2 | 9.8 m | yes |
| F2 to F6 | 17.1 m | yes |
| F6 to F7 (nose) | 18.0 m | yes |
| F1 to F3 | 18.0 m | yes |
| F3 to F4 | 14.6 m | yes |
| F3 to F5 (tail) | 14.2 m | yes |
| F5 to F8 (impact) | 28.5 m | yes |

No hop is over 30 m.
- **North chain:** spawn, F1, F2, F6, F7 (nose).
- **South chain:** F1, F3, then F4 or F5 (tail), then F8 (impact, where most logs lie).

**Suggested burn-out order (my guess):** go out from the ends inwards, so the way home stays lit longest: F8 first, then F4, F7, F6, F5, F3, F2, and F1 last.

## Fallen logs (dead trees the plane snapped)

| Point | Length | Where |
|---|---|---|
| PT_Log_01 | 4.0 m | 9 m from F1, west of C1: the first drag |
| PT_Log_02 | 5.5 m | west of the torn engine F3, 10 m from it |
| PT_Log_03 | 7.0 m | impact end, 13 m from F8 |
| PT_Log_04 | 6.0 m | impact end, 12 m from F8 |
| PT_Log_05 | 8.0 m | impact end, 9.5 m from F8 |
| PT_Log_06 | 5.0 m | impact end, 11 m from F8 |

## Where the eye goes on waking (night, facing east)
1. F1 at the hold's mouth, 8 m away. It is the only light, and the inside of the hold mouth glows with it.
2. The axe, 4 m away, in F1's light, with the body C1 beside it.
3. The next fires. F2 shows behind F1, 10 m past it under the wing. F4 glows faintly 30 m to the south-east. F3 (18 m south) shows once he turns right.
4. Log W1, 9 m from F1. He meets it as he turns from the fire. This is the first drag.

## Changed from v01
- **Tail locker L1:** holds ammo and one weapon part, not a gun. The bench point is labelled "first craft = the first weapon".
- **Fires moved:** F2 is 2 m further out under the wing stub; F6 is now east of the hold front.
- **Logs added:** six, one near F1, one near F3 and four at the impact end.
- **Stills:** the day stills are replaced by two night stills (no moon; the fires are the only light).

## Points

The coordinates below are Unity coordinates: x = east, y = up, z = north, in metres from the spawn.

| Point | What | x | y | z |
|---|---|---|---|---|
| PT_Spawn | wake point, facing east (+x) | 0.0 | 0.0 | 0.0 |
| PT_Axe | axe | 3.6 | 0.0 | -1.9 |
| PT_Bench | bench: first craft = the first weapon | 10.6 | 0.0 | 6.0 |
| PT_Fire_01 | F1 mouth of the hold (biggest) | 7.2 | 0.0 | -2.4 |
| PT_Fire_02 | F2 under the wing stub | 16.9 | 0.0 | -3.8 |
| PT_Fire_03 | F3 torn engine | 10.8 | 0.0 | -20.0 |
| PT_Fire_04 | F4 wing fuel | 25.0 | 0.0 | -16.5 |
| PT_Fire_05 | F5 tail break | 19.0 | 0.0 | -31.6 |
| PT_Fire_06 | F6 fuel pool east of the hold | 27.0 | 0.0 | 10.0 |
| PT_Fire_07 | F7 nose break | 24.2 | 0.0 | 27.8 |
| PT_Fire_08 | F8 impact scar | 17.0 | 0.0 | -60.0 |
| PT_Crew_01 | C1 thrown clear, by the axe | 5.6 | 0.0 | -4.2 |
| PT_Crew_02 | C2 strapped in, hold | 10.8 | 0.4 | 3.2 |
| PT_Crew_03 | C3 strapped in, hold | 16.4 | 0.6 | 3.0 |
| PT_Crew_04 | C4 by the torn engine | 13.0 | 0.0 | -18.5 |
| PT_Crew_05 | C5 under the wing edge | 23.0 | 0.0 | -9.5 |
| PT_Crew_06 | C6 pilot, flight deck | 22.8 | 1.1 | 38.0 |
| PT_Crew_07 | C7 radio operator, corridor | 23.3 | -0.1 | 36.1 |
| PT_Log_01..06 | logs | see the table above | | |
| PT_Loot_Tail | L1 ammo + one weapon part (no gun) | 15.6 | 1.0 | -42.5 |
| PT_Loot_Mid | L2 supply locker (my pick) | 17.4 | 0.0 | 6.9 |
| PT_Loot_Nose | L3 flight deck (my pick) | 23.6 | 0.2 | 38.5 |

The log points in Unity coordinates (x, z) are W1 (1.5, -9.5), W2 (4.0, -27.0), W3 (9.5, -71.0), W4 (25.5, -68.0), W5 (9.0, -61.5) and W6 (26.5, -57.0). All of them have y = 0.

**For later (Lead's note):** the parts will be placed by rules from the seed, with the area round the spawn fixed. So every part stays a separate object, and every point stays in `points.json`.
