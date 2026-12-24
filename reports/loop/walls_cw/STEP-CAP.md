# WALLS-STEP-1: the floor step is at most 0.3 m

Branch `coder4/walls-cw-patrol`. Not in `survival/sleeper-1`.

## Weak points first

- **On 20 degrees, seed 3, standing 1 m above the box, his body gets no shelter from a wind up the slope.** With the cap it fails in all 3 of the last runs (0.00). Without the cap it held in both (0.59). Two earlier runs with the cap, before the hidden ramps, also held. So it sits on an edge, and I have not proven the cause. The wall top is 0.49 m over his ground there, against 0.52 m without the cap. On seed 1 it holds with the cap (0.59). The gate stays red on this check; I did not loosen it.
- **Begun downhill on 20 degrees, the uphill wall is low:** 0.60 m over the snow, 0.81 m without the cap. I did not test if machines step over it.
- **He walks on something he cannot see.** Hidden ramps lie at each step between floors. Without them he slid along a 0.3 m step when he came at it slantwise, and fell off.
- **Begun uphill on 20 degrees, the stair looks odd.** It stands on a tall block, its lowest step 2.10 m over the snow. He gets up on an unseen ramp in the air.
- **Begun downhill, he sees out between the rows**, through the slits at each step (picture 2).
- On seed 1 at 20 degrees, 2 of 16 walls are refused when the box is begun uphill: "too steep here". That is the older 0.7 m rule for one cell. Without the cap 1 is refused.
- Two boxes begun apart and then joined at very different heights were not tested. The cap may not hold there.
- Not tested: slopes over 20 degrees, walking down corner to corner, begun uphill on 10 degrees on seed 1.

## What it does now

He crosses the whole 5 x 5 floor holding W only: uphill, downhill, across, and up from corner to corner. This holds in all six cases.

| Slope, begun | Seed | Biggest step before | Now | Uphill walk before | Now | Foot in sight now | Lowest wall top over the snow now |
|---|---|---|---|---|---|---|---|
| 20 deg, uphill | 3 | 1.41 m | 0.30 m | stops 3.9 m short | 3.8 s | 1.23 m | 0.88 m |
| 20 deg, downhill | 3 | 0.44 m | 0.30 m | stops 2.9 m short | 3.8 s | 0.04 m | 0.60 m |
| 10 deg, uphill | 3 | not run | 0.00 m | not run | 2.9 s | 0.75 m | 0.87 m |
| 10 deg, downhill | 3 | 0.41 m | 0.30 m | stops 0.9 m short | 2.9 s | 0.01 m | 0.64 m |
| 20 deg, uphill | 1 | 1.46 m | 0.30 m | stops 2.9 m short | 3.8 s | 1.18 m | 0.90 m |
| 10 deg, downhill | 1 | not run | 0.30 m | not run | 2.9 s | 0.01 m | 0.63 m |

"Before" is the same build with the cap set to 0.

## What 20 degrees looks like

- **Begun downhill: a wide staircase.** Every row of floor is one step of 0.30 m. It follows the hill.
- **Begun uphill: one level deck**, with one step of 0.30 m at the downhill row. Its foot shows 1.2 m downhill. The open gap of before is gone.

![before and now](step_cap_before_after.png)
![the slits](step_cap_20_slits.png)
![the stair on its block](step_cap_20_up_stair.png)

## Gates

- `WallsWorldGate`: 10 degrees passes (seed 3 both ways, seed 1 downhill). 20 degrees is red: seed 3 on the wind check above; seed 1 on the refused walls, and because no second building place was found 25 m off (also without the cap).
- `WallsWorldTwice` (two Plays), `FloorGate`, `StairGate`: pass. 0 errors in all of these.
- The bot placed the walls and floors by code. The walks use the real W key. The crash patrol was off.
- Live panel row: "biggest step in walls and floors, m (0 off)". It is kept between Plays.
