# ART-SLEEPER-ICE-1: the thaw as models, and the sleeper from far away

![sheet](sheet.jpg)

*Blender, not the game. The fire is a flat stand-in flame. The last four pictures are enlarged.*

**Corrected on 24 December, after the Checker:** cons 2 and 5, a new con 8, and the label of picture 3. The models are the same.

## Changed on the approved stand-in

- The long drift behind it is gone. A low one is left, 0.62 m at its highest.
- The snow now lies in separate pieces, so it can go with the ice.
- The whole ice is a little thicker at the top than before.
- The machine and the core are the same.

## Cons first

1. **It needs a few lines of new code.** The game resizes one box today. Swapping models cannot be done with no code at all.
2. **The far version is good from 130 m, not from 100 m.** At 100 m the change can be seen: up to 10.5 grey steps in the worst spot, and my limit is 3. In the first three stages it is over the limit from all 16 sides, in the last from 12 of 16. At 130 m it is 2.3 or less, in all four stages, from 16 sides.
3. **At 200 m in day fog he hardly sees it.** Both models are a faint smudge there. The dead trees show better.
4. **Four stages are four jumps.** The ice changes shape in one frame. Steam or a crack sound at each change would hide it. I made none.
5. **The core shows too early for the rule.** It looks out from the second stage on. The game lets him take it only when the thaw is complete (`SwarmSleeper.cs` line 249). The Lead decides whether it may be seen before that. If not, the ice of stages 2 to 4 must be made again to cover it.
6. **I tested walking only,** with steps of 0.3 and 0.5 m. Climbing by hand and jumping onto the roof are not tested.
7. **The ground is flat in my pictures.** Nothing was tried in Unity.
8. **It needs more free ground.** The drift's solid is 10.2 x 7.5 m. The old box is 3.6 x 2.8 m. The place needs that much free, even ground.

## The roof

| Highest place reached on foot | Before | Now |
|---|---|---|
| Him, 0.3 m steps | 1.60 m | **0.63 m** |
| A machine, 0.5 m steps | 2.68 m, the roof | **0.98 m** |

The steps for a machine are my guess, not a number from the game.

## Triangles

| Part | Whole | Three quarters | Half | Last crust |
|---|---|---|---|---|
| Ice | 305 | 329 | 353 | 310 |
| Snow on it | 165 | 129 | 91 | 77 |
| Machine, drift and core | 1,130 | 1,130 | 1,130 | 1,130 |
| **All** | **1,600** | **1,588** | **1,574** | **1,517** |

The far version has 341, and 50 more for its ice. The core adds 96 near and far.

## For the coder

Files: `ArtSource/Props/SleeperSite/v02/fbx/Sleeper1_v2.fbx` and `Sleeper1_Far.fbx`. Every part has the same pivot, so all go in at 0, 0, 0.

1. In `SwarmSleeper.Ice()`, take out the lines that resize and move the box.
2. Show one pair by `Thaw`: `Sleeper1_Ice_1` with `Sleeper1_IceSnow_1` from 0, pair 2 from 0.25, pair 3 from 0.5, pair 4 from 0.75. Hide all of them at `IceOff()`.
3. Keep the game's own ice material on them, so its fade still works.
4. Past 130 m show `Sleeper1_Far`, and `Sleeper1_Far_Ice` while pair 1 or 2 would show. Keep `Sleeper1_Core` on at every distance, because it glows.
5. Use `COL_Sleeper1` and `COL_Sleeper1_Drift` in place of the box. The ice has no collider of its own.
6. Make the `Inside()` test larger. It still has the old 3.2 x 2.4 m box, and the body is 5.0 x 4.2 m.
7. `CORE_`, `FIRE_` and `LOGPILE_Sleeper1` mark the same places as before. The fire, stones and logs are the game's own.

Rebuild: `sleeper_ice.py`. Pictures and counts: `render_ice.py`, both in `ArtSource/Props/SleeperSite/v02/`.
