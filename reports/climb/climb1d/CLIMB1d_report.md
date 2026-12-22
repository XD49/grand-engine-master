# CLIMB-1d: calm camera on catches, hands on the ridge, cold and wind table (playground only)

Coder 6, 2026-12-22. Branch `claude/coder6-freeclimb-0f9443`, with ANIM-2c2 (a32813e84) merged in.
Only my own files were edited. All checks ran on the bot at a fixed 60 frames a second. Nobody has played it by hand.

## Gaps first

1. The gate is red on 5 lines. They are not the 4 lines of CLIMB-1c: those are all clear.
2. Three reds are new and come from the calmer camera. At three catches of face 90 his hips are out of the picture for 0.05 to 0.08 s. In CLIMB-1c this was 0. Following him faster would fix it and bring back some of the speed.
3. Two reds are hands on small rocks: one hand off for 0.52 s on the 1.6 m boulder and 0.35 s on generated land at 75,-60. The limit is 0.35 s.
4. I chose the new limits for hands over a top myself: both off for at most 0.25 s, one for at most 0.35 s.
5. When he goes over a thin rock onto ground, the last 40% of the way is not counted. He is standing up then and his hands let go.
6. The turn when he takes hold from the top still goes up to 194 deg/s and 12 cm a frame. It has its own gate limit of 200. I think it is Coder 5's view turn, but I did not trace it.
7. In a long fall the camera still moves about 20 cm a frame, because he falls that fast. The limit only stops a catch from making it faster.
8. The cold and wind multipliers do nothing in the playground. No weather reaches him there, and free climbing exists only there.

## 1. Merge of ANIM-2c2

Clean merge (0e66fefd3), compiles. The whole gate was red on the same 4 lines as before the merge, so it broke nothing.

## 2. Camera on catches

Proposed limits, now in the gate:

- The view turns round at most 140 deg/s (`turnDegS`), and gathers speed over about 0.3 s.
- While he takes hold, the camera goes no faster than 6 m/s (`catchCamMs`), or than it already went in the fall.

| Case | Turn before | Turn now | Camera while turning, before | Now | In the fall just before |
|---|---|---|---|---|---|
| Face 90, caught after 0.10 s | 600 deg/s, 0.6 s | 140 deg/s, 1.0 s | 35.5 cm a frame | 12.2 | 11.2 |
| Face 90, caught after 0.25 s | 600 | 140 | 36.0 | 16.1 | 15.2 |
| Face 90, caught after 0.40 s | 600 | 140 | 35.8 | 20.9 | 20.2 |
| Face 90, pressed too late, 0.55 s | 600, 0.6 s | 140, 1.9 s | 36.3 | 10.5 | 9.9 |
| Face 90, pressed too late, 0.70 s | 600 | 140 | 33.1 | 10.4 | 2.6 |

| Old red | Before | Now | Limit |
|---|---|---|---|
| Camera step, caught after 0.25 s | 8.0 cm | 5.8 cm | 8 |
| Camera step, pressed too late, 0.55 s | 8.7 cm | 5.8 cm | 8 |
| Ridge, foot out of the picture, both ways | 0.10 s | 0 | 0.05 |

Letting go and grabbing the same face again reached 32.5 cm a frame with no turn at all. It is now 21.5 cm, which is the speed of the fall.

## 3. Hands over the ridge

He now lies low over the top, and each hand holds the rock until the next hold is in reach.

| Where | Both hands off, before | Now | One hand off at most, before | Now |
|---|---|---|---|---|
| Sharp ridge, both ways | 2.13 s | 0.07 s | 2.13 s | 0.15 s |
| Tall boulder, left side | 1.50 s | 0 s | 1.83 s | 0.20 s |
| 1.6 m boulder, front | 1.42 s | 0.17 s | 1.42 s | 0.52 s |

The two boulder rows are not a like-for-like comparison: "before" counted the standing up at the end, "now" does not (gap 5).

See `sheet_ridge.png`, frames 7 to 10.

## 4. Cold and wind: prepared, switched off

**What the world already has.** `Walker.Env` carries it, filled by `Snow/SnowRig.cs` for walkers on the valley's ground:

| Value | Meaning |
|---|---|
| `FeltC` | what he feels, wind chill included |
| `ChillC` | how much of that is the wind |
| `AirC` | air where he stands, colder with height |
| `WindMs` | wind on him, after shelter |

`FreeClimber.Drain()` reads them. Cold counts from 0 to -30 C with the wind's share taken out, and wind counts from 5 to 15 m/s. Before, a blizzard would have counted the wind twice.

**6 m of face, share of a full bar.** I read your three numbers as what it feels like. For the blizzard that is air -15.8 C with 15 m/s wind. The multiplier is the same for cold and wind, at its full strength.

| Face | Weather | Off (now) | x1.25 | x1.5 | x2 |
|---|---|---|---|---|---|
| 65 deg | calm, -15 | 47 | 53 | 59 | 70 |
| 65 deg | evening, -17 | 47 | 54 | 60 | 73 |
| 65 deg | blizzard, -30 | 47 | 66 | 89 | falls at 4.4 m |
| 90 deg | calm, -15 | 35 | 39 | 43 | 52 |
| 90 deg | evening, -17 | 35 | 40 | 45 | 54 |
| 90 deg | blizzard, -30 | 35 | 49 | 66 | falls at 4.7 m |

**My pick is x1.5.** Calm cold costs about a quarter more. In a blizzard a 6 m face takes most of the bar but can still be done. The choice is the director's.

The 65 deg face costs more than the 90 deg one because the climb takes longer (7.2 s against 5.4 s).

To switch it on: `coldMul` and `windMul` in FreeClimbSettings. It will only be felt once free climbing is in the one world.

## Files

`climb1d_gate.txt` is the whole gate. `before_measures.txt` is the old behaviour under the new measures. The sheets are beside them.
