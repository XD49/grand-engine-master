# ART-ROCK-1 in the crash world: the seven cover rocks, crouching, the sight check (Coder 3)

Branch `claude/coder3-crash-watcher-460f05`. Bot: `-cw28`, seeds 1, 2, 3. Facts: `reports/world/crash-watcher/facts28rocks_seedN.txt`. Stills: `reports/world/crash-watcher/rock_seedN_*.png` (21 per seed).

## Gaps first

1. **Crouching is forced by the bot.** The crash world keeps the old body, and it has no crouch key. The rule is in the game and reads the new body's crouch state, but no person can crouch in the crash world today.
2. **The placing is mine, not the Level Designer's rule.** One of each rock, 28 to 58 m from the wake spot, on gentle ground, 6 m clear of everything, only where the Watcher sees the spot. LD-ROCK-1 is not built.
3. **The sled road is not checked.** The placing does not know where the road is. On seed 1 rock B stands about 5 m from a marked band on the snow. I do not know if that band is the road.
4. **Under the overhangs of A and B he is still seen on a small part** (0.1 to 0.3 m2 of 0.6 to 1.6 m2 tried). Most of that is on the Watcher's side of the rock. The eye looks down at 27 degrees, so a shallow overhang on that side does not cover him. This is for Art.
5. **The sight check itself changed, for every scene with the gaze.** Three changes, listed below. The gaze bots pass after them, but the trees and the hull were not measured again one by one.
6. **The stills in the world's own light are almost black.** The crash night is that dark. The rocks are a faint shape. The noon stills (hour SET, marked FORCED on the picture) show the rocks.
7. **On some noon stills "from behind" he is not in view.** The camera stands to one side and the rock covers him.
8. **The slow "found" came again on the siege field: 7.2 s, not 5.** The log shows a turn of 1.0 degree that took 2.25 s and 504 frames. At 15 degrees a second it should take 0.07 s. So the turn code is slow at a high frame rate, not one long frame. Cause not found (Lead: no hunt now). The run after it turned the same 1.0 degree in 13 frames and 0.12 s and passed.
9. Not done: a person walking round the rocks, climbing on them, shots at them, tracks beside them.

## The Lead's gate

Real sight check, the real gaze called to him by a beat given by hand.

| Rock | Standing behind it | Stepped 4 m out to the side |
|---|---|---|
| A | not locked, seeds 1-3 | locked after 2.7 to 2.8 s |
| B | not locked, seeds 1-3 | locked after 2.7 to 2.8 s |
| C | not locked, seeds 1-3 | locked after 2.7 to 3.0 s |
| D | not locked, seeds 1-3 | locked after 2.7 to 2.9 s |

## E and the two 1.9 m rocks

Hidden ground behind each rock, m2, on a 0.5 m grid (standing / crouching), seeds 1, 2, 3:

| Rock | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| E (shows 2.7 m) | 2.5 / 5.5 | 6.0 / 10.5 | 2.5 / 4.8 |
| Low_A (shows 1.9 m) | 0.0 / 2.3 | 3.8 / 8.8 | 0.0 / 2.3 |
| Low_B (shows 1.9 m) | 2.8 / 7.0 | 0.3 / 2.3 | 0.5 / 3.0 |

- E hides a standing man, but on little ground. The slope decides how much.
- The 1.9 m rocks hide a standing man only where the ground falls away behind them. On flat ground they hide a crouching man only. That is the director's rule working.
- Where standing gave nothing, the gaze run was made crouching (forced): not locked behind the rock, locked after 2.8 to 2.9 s when he stepped out.
- All from the last run (seeds 1, 2, 3 PASS, 0 exceptions).

## What was built

1. `CrashWatch/CrashWatchRocks.cs`: lays the seven rocks once the crash and the Watcher are both there. Snowy side to the Watcher. A to E sunk 0.3 m, the low two at 0. Three dull materials (smoothness 0.05, no metal). Non-convex mesh colliders. Switch `coverRocks` in the crash settings (on, but the crash world's master switch stays off on disk).
2. Crouching (director 12-24): the two points the eye must see come down from 1.6 / 0.9 m to 1.1 / 0.6 m (settings `crouchHeadM`, `crouchBodyM`). The gaze reads the new body's crouch state. The gaze assembly now refers to the AnimMix assembly; nothing in `Anim/` was edited.
3. Sight check, three changes:
   - The line starts at him, not 0.4 m in front. In the first 0.4 m only a solid mesh of the world hides him.
   - A part of him with rock between it and his feet is not tested.
   - A point inside a rock no longer sees out through it.

## Checker's notes on 9a3eaa482, in this push

1. Hull floor measured again with no height limit: `facts27hull_seedN.txt`. Floor over the snow / more than 35 cm over, m2: seed 1 nose 6.1 / 2.1, mid 1.6 / 0.7, tail 12.8 / 6.4; seed 2 nose 13.9 / 8.8, mid 24.4 / 19.3, tail 14.9 / 1.8; seed 3 nose 5.6 / 0.0, mid 7.6 / 0.8, tail 11.3 / 2.5. Seed 2's middle hull is the worst, as the Checker saw. The "highest" figures of 3 to 4 m are not checked; I believe they are ledges of torn hull.
2. The still "bank he stands" is gone. The new still `bank_solid` says he is not on the bank.
3. FORCED is drawn on the stills themselves (orange line, top left).
4. The two wrong lines in the raid page are corrected where they stand; the 5 s against Systems' 10 s is written there as an open question.
