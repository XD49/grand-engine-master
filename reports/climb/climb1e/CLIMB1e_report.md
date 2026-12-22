# CLIMB-1e: Coder 2's gaps (playground only)

Coder 6, 2026-12-22. Branch `claude/coder6-freeclimb-0f9443`, on top of CLIMB-1d (f42696e46).
Only my own files were edited. All checks ran on the bot at a fixed 60 frames a second. Nobody has played it by hand.

## Gaps first

**Red lines: 5 before, 8 now, and not the same 5.** All five old reds are gone. The gate now also measures hands off the rock and toes or knees in the rock. With those new measures the old behaviour was red on 88 lines.

The 8 lines are 6 places:

1. Tall boulder, left side: both hands are off the rock for 0.37 s at the start of going over the top (limit 0.25). **This is worse than in CLIMB-1d, where it was 0 s.** One attempt to fix it did not help, and I took it out.
2. Sharp ridge, both ways (2 lines): one hand is off for 0.38 s (limit 0.35). It was 0.15 s in CLIMB-1d.
3. Generated land at 83,-63: the left hand is off for 0.75 s just after he takes hold, 13 cm out.
4. Generated land at 99,-72: a knee goes 11 cm into the edge for 0.07 s while he stands up on top.
5. Face 65, dropped beside it, caught, then let go (2 lines): he lands hard on the slope at the foot, bends forward, and his head goes into it. The landing motion is not mine. I did not fix it.
6. Face 90, run at it, then S to the ground: one hand is off for 0.60 s, on the limit.

Limits I chose myself:

- One hand off the rock while climbing: at most 0.6 s. I started at 0.5 and raised it, because many catches sit at 0.57 s. Coder 2's own complaints start at 0.58 s.
- Toe or knee in the rock: at most 10 cm, for at most 0.05 s.
- With the mouse swung by hand, the speed of the view and the camera jump are not judged. Only the picture is.

## 1. Taking hold from the top

**Who owned the turn:** Coder 5's `ViewTick` in `MixClimberWorld.cs`. It ties a 180 degree turn to the clock of the motion. That clock jumps from 0 to 0.17 s in one frame, which gave the 194 deg/s, and the turn stopped 32 degrees short. While he takes hold with the gear, my own turn now replaces it. Coder 5's file is unchanged.

| | Before | Now |
|---|---|---|
| Fastest turn | 194 deg/s | 140 deg/s |
| Space to being on face 55 | not measured | 1.50 s |
| Face 65 | not measured | 1.58 s |
| Face 75 | not measured | 1.75 s |
| Face 85 | not measured | 1.92 s |
| Face 90 | 2.73 s | 1.92 s |
| Block between him and the camera | see-through | 0.00 s, solid |
| View at the end | 32 deg off | 1 deg off |

He can climb about 0.6 s after he is on the face.

**Shortest honest time: about 1.5 to 1.9 s, which is what it is now.** It is 0.35 s to blend in, then the recorded motion at 1.2 times its speed. Faster than that and he looks sped up.

See `sheet_from_top_90.png` and `sheet_from_top_65.png`.

## 2. Hands off the rock

| Where | Before | Now |
|---|---|---|
| 65 crest | 1.03 s | 0.30 s at most on the whole climb |
| Face 90, caught after 0.10 s | 1.03 s here, 2.28 s in Coder 2's run | 0.57 s |
| 1.6 m boulder, front | 0.52 s here, 0.58 to 0.65 s in Coder 2's run | 0.30 s |
| Tall boulder, left side, before the top | 0.67 s here, 0.80 s in Coder 2's run | 0.28 s |

I never reproduced the 2.28 s itself.

Two causes. The climb motion started on a reach, so a hand went out right after every take-hold; it now starts where both hands hold. And a hand over an edge found no rock in front of it; it now looks down and to the side.

He also takes hold a little lower when he is close to a top, so both hands have rock.

## 3. Toes and knees in the rock

| Where | Before | Now |
|---|---|---|
| Top-out of face 75, knees | 14 to 16 cm | under the limit |
| 65 crest, left toe | 24 cm | under the limit |
| Ridge, toe and knee | 25 and 18 cm | toe 10 cm for 0.02 s |
| Taking hold, toe | 7 to 13 cm | at most 10 cm for 0.02 s |
| After pushing off face 65, toes | 19 to 22 cm | under the limit |

A toe in the rock is moved to the surface, and a knee is turned outward. The largest left is a toe at 13 cm for 0.03 s, on generated land at 89,-66.

## 4. C on the wall

C now lets go and takes him back to the start from the wall too. The hand-over says so.

## 5. W and Space at once

It takes hold now, checked on faces 65 and 90.

## 6. Out of the picture

| Case | Before | Now |
|---|---|---|
| Toes at the start of the turn at a top | 0.37 s | about 0.07 s |
| Mouse swung 130 deg off the face, both ways | feet 0.50 and 1.08 s, head 0.50 s | 0 s |
| Hips, three catches of face 90 | 0.05 to 0.08 s | 0 s |

The hip reds came from a view turn that stayed on after the hold ended, so the next face stopped the camera.

With the mouse swung past 33 degrees off the face, the camera may go into the rock behind him. That rock is not drawn.

## 7. Catch test on face 65

The gate drops him 0.9 m beside the face, from 4.5 m and from 3.0 m, and presses W later.

| W after | Fallen | Result |
|---|---|---|
| 0.10 s | 0.12 m | caught, 13 stamina |
| 0.25 s | 0.67 m | caught, 18 stamina |
| 0.40 s | 1.41 m | already sliding on the face, W takes hold, no catch cost |

## Files

`climb1e_gate.txt` is the whole gate. The sheets are beside it, and so is the updated `LAPTOP_HANDOVER_coder2.md`.
