# FINDS-REST-2: nothing the crash or the start lays is under the hull floor

Branch `office/finds-rest-2`, on play-fix-6 (207d20e7e). Batch Plays with real drawing, his 51 play rows, 1 January 02:40 to 03:04, the PC alone. No sheet refused, no exception.

## Weak points first
- **The new rule for the crash finds mended no fault I could see.** On seeds 1, 2 and 4 the 46 finds were already clean before it: 0 under or inside anything. It stays in as a guard.
- **The stones he met under the hull were two other kinds:** the start's loose stones, and on seed 4 the 4 cobbles the fire lays (`fire.rocks_at_start`). Those are mended.
- **The two mends have no switch of their own.** What shows that open ground is unchanged is the measured table below.
- The last code change (a cobble never lands in a crate) was run on seeds 4 and 1. Seed 2 and "seed 1 with the hull open" ran on the commit before it; the fire lays no cobbles that stay there.
- `grid.loose_stones` is 0 in the sheet, so the start's own 6 stones do not lie in his game today. Their mend compiles and uses the same call, but was not seen in a Play with the row on.
- Only seeds 1, 2 and 4 were read. Nobody has played it.

## What changed
| File | Change |
|---|---|
| `Tables/crash_finds.csv` | `sight_rocks` 0 -> 8: the 8 hand stones are back |
| `CrashWatch/CrashFinds.cs` | a find rests on the hull's floor or on open ground, never under or inside a part |
| `FireScene/FireRocks.cs` `LayAt` | the fire's cobbles lie on the floor where there is one; on a floor, a spot behind a crate or wall turns on by 9 degrees |
| `Loop/Grid/GridBuild.cs` `LayStones` | the same floor rule for the start's stones |
| `Core/SolidTop.cs` | the joint-16 file, unchanged |
| `Camp/CampRig.cs` `LayStones` | the camp's own 7 stones and reeds lie at the snow's height, not at the ground's under it (added 03:30) |
| `Hud/Editor/HudRest.cs` | the check: `HudGate.FindsRest` |

`fire.rocks_at_start` stays 4 and `grid.loose_stones` stays 0.

## Before and after
"Before" had `grid.loose_stones` set to 6 to show the old fault. "Bad" means under a floor or part, inside a body, in the ground or in the air.

| Seed | Crash finds bad | Hand stones bad | Start's stones bad, before | Fire's cobbles bad, before | Fire's cobbles bad, after |
|---|---|---|---|---|---|
| 1 | 0 of 46, before and after | 0 of 8 | 6 of 6 | none lie there | none lie there |
| 1, `crash.hull_open` on | 0 of 46, after only | 0 of 8 | not run | not run | none lie there |
| 2 | 0 of 46, before and after | 0 of 8 | 6 of 6 | none lie there | none lie there |
| 4 | 0 of 46, before and after | 0 of 8 | 6 of 6 | 4 of 4, floor 20 cm over them | 0 of 4 |

- **Open ground:** the game's own call laid 12 cobbles on open snow on each seed. All 36 places are the same before and after, to a tenth of a millimetre.
- **Found on the way:** the first mend put one of seed 4's cobbles inside the crate stack in the nose. The picture showed it. That is why the turn of 9 degrees is there, and the check now fails on such a stone.
- **Pictures** (on the office PC, not in git): `office-stills/finds-rest-1/after/seed4_near_1.png` shows a cobble on the floor with "take cobble"; `seed4_wake_1` to `3` are from where he wakes.

## The camp's own stones and reeds (3f5f2c0e3)
Runs 03:19 to 03:31, beside another Unity, his 51 rows, no sheet refused, no exception.

| Seed | Before: not resting right | Before: height | After: not resting right | After: height |
|---|---|---|---|---|
| 4 | 7 of 7 | 47 to 49 cm under the snow | 0 of 7 | 0 cm |
| 1 | 7 of 7 | 34 to 49 cm under (first round) | 0 of 7 | 0 cm |
| 2 | 7 of 7 | 34 to 49 cm under (first round) | 0 of 7 | 0 cm |

- Only the height changed: on seed 4 the 4 pieces whose places were written out stand at the same spot to a tenth of a millimetre. The finds, the fire's cobbles and the open ground read as before.
- The old code was run with this check on seed 4 only. Seeds 1 and 2 before are from the first round's positions.
- **Pictures:** `office-stills/finds-rest-1/before/seed4_camp_4_reeds.png` and the same name under `after/`; `after/seed1_camp_1_cobble.png` shows a cobble with "take cobble". It is night there, so they are very dark.
- **One read-out in the check is wrong:** its line "what F would take there" says "nothing" at every place, while two of the pictures show the F prompt. Trust the pictures. No pass or fail uses that line.

## Known, not mended here
1. **Which cobbles he gets depends on which of two things runs first.** `Camp/CampRig.cs:237` (`items.ClearByHand()`) clears every stone laid by hand and then lays the camp's own 7. On seeds 1 and 2 that is after the fire's cobbles, so they are gone; on seed 4 before, so they stay. For the list after 2 January.
2. **He is offered things that lie under the snow.** `ItemsRig.cs:325` (`Pickable`) asks how far and which way, never how high. The buried reeds on seed 4 showed "take reed heads" 49 cm under where they belong. Whatever gets buried next will be offered too. For the list after 2 January.
3. **Forest litter under wreck parts:** seed 4, 2 sticks and 1 twig under the nose, 8 m off; seed 2, 1 or 2 twigs under the engine part, 27 m off. `Camp/ForestLitter.cs:120` lays them at the ground's height and does not ask for the wreck.
4. **The older typed list** (`CrashWatchSearch.LayExtras`, `CrashWatchPatrol.LayCases`) runs only with `crash.finds_by_rule` off. It was left as it is.
