# WALLS-STEP-1: the floor step is at most 0.3 m

Branch `coder4/walls-cw-patrol`. Not in `survival/sleeper-1`. The Checker checked `e69c0f701`. This page is repaired after that check, and the lost shelter is traced. No game code or number changed since `e69c0f701`, only the gate.

**Later:** the lost shelter inside has a repair behind a switch, off by default: [CLOSED-BOX.md](CLOSED-BOX.md). This page is as it was before it.

## Weak points first

- **On 20 degrees, a box begun downhill gives his body almost no shelter when the wind blows up the slope.** Inside, standing on the snow, 4 of 5 places give 0.00. 1 m above the box it is 0.00 too. Seed 3 and seed 1 are the same. **A fire fails there too:** inside it gets 0.11, 0.23, 0.12, 0.59 and 0.00, and 1 m above the box 0.00 (0.59 without the cap). The old gate never measured this box. See the next part. Not repaired.
- **Machines can climb these walls.** By their rule they climb any wall up to 1.5 m (`SwarmRig.cs:35`). The lowest wall top is 0.55 to 0.60 m over the snow, and 0.79 to 0.81 m without the cap. Both can be climbed.
- **He walks on something he cannot see.** Hidden ramps lie at each step between floors. Without them he slid along a 0.3 m step when he came at it slantwise, and fell off.
- **Begun uphill on 20 degrees, the stair looks odd.** It stands on a tall block, its lowest step 2.10 m over the snow. He gets up on an unseen ramp in the air.
- **Begun downhill, there are slits between the rows** at each step (picture 2). He sees out through them. Whether wind or shots pass through them is not tested.
- On seed 1 at 20 degrees, 1 or 2 of 16 walls are refused when the box is built a second time, begun uphill: "too steep here". That is the older 0.7 m rule for one cell. Without the cap 1 is refused.
- Two boxes begun apart and then joined at very different heights were not tested. The cap may not hold there.
- Not tested: slopes over 20 degrees, walking down corner to corner, these cases with the crash patrol on, night, a floor laid by hand, seed 1 begun uphill on 10 degrees.

## The lost shelter

The numbers are the share of the wind stopped for his body. The wind blows up the slope. It is the only wind measured on this first box. The bare slope gives 0.00. Everything here is measured on the first box, on snow nobody has touched, before the floor is laid.

| Slope, begun | Seed | Wall top over his snow, 1 m above the box | Shelter there | Shelter in five places inside |
|---|---|---|---|---|
| 20 deg, downhill | 3 | 0.23 m | **0.00** | **0.00, 0.00, 0.00, 0.00**, 0.59 |
| 20 deg, downhill | 1 | 0.21 m | **0.00** | **0.00, 0.00, 0.00, 0.00**, 0.59 |
| 20 deg, uphill | 3 | 0.52 m | 0.59 | 0.56 to 0.98 |
| 20 deg, uphill | 1 | 0.56 m | 0.59 | 0.56 to 0.98 |
| 10 deg, downhill | 3 | 0.64 m | 0.59 | **0.00**, 0.11, 0.57, 0.58, 0.59 |
| 10 deg, downhill | 1 | 0.65 m | 0.59 | **0.00**, 0.11, 0.57, 0.58, 0.59 |
| 10 deg, uphill | 3 | 0.69 m | 0.59 | 0.56 to 0.98 |

**Why.** His body has a low wind ray 0.5 m over his feet and a high one at 1.3 m. A wall counts only if its top is higher than a ray. The gate moved the low ray up and down, and the shelter ends at the height of the wall top. So the Checker's reading is right. A fire's low ray is at 0.25 m, so it meets lower walls, but on 20 degrees begun downhill that is not enough either (first weak point).

**Two things make a box begun downhill low:**

- **The slope.** Each row stands lower than the snow behind it. With the cap off he still gets 0.00 at 1 m, and four of the five places inside give 0.00 to 0.12.
- **The cap.** The ground rises about 0.36 m for each wall, and the walls may step only 0.30 m. Each row sinks a little more. The uphill wall ends 0.22 to 0.24 m lower than without the cap. This takes his shelter at 0.6 and 0.8 m from the wall, where he has 0.59 without the cap.

**For a box begun uphill the cap helps inside.** On seed 3 four of the five places give 0.00 to 0.20 without it, and 0.56 to 0.98 with it.

**The red line in the gate** (5c, wind 1) is a box begun uphill that the gate builds a second time, after the walks, the digging and the attack. Its wall top is 0.47 m (seed 3) and 0.49 m (seed 1), just under the ray. On untouched snow the same box gives 0.59, by 2 and 6 cm. The centimetres go only with the cap on: with the cap off both boxes have the same top (seed 3: 0.52 and 0.52 m), with the cap at 0.3 or 0.4 m the second one has 0.47 m, and on 10 degrees it goes from 0.69 to 0.63 m. So the walks, the digging and the attack alone do not take them. How the cap takes them is not traced.

## Two repairs tried, in the gate only

| Tried on 20 degrees | 1 m above a box begun downhill | Inside a box begun downhill | What it costs |
|---|---|---|---|
| Cap 0.4 m | still 0.00; at 0.6 and 0.8 m it is 0.59 again | 0.00, 0.00, 0.00, 0.12, 0.59 | the 0.3 m rule. He still walks over the floors with W only, on the hidden ramps |
| Low ray at 0.35 m | still 0.00 | 0.00, 0.00, 0.12, 0.12, 0.59 | the cold changes everywhere in the game |
| Both | 0.59 | 0.00, 0.00, 0.12, 0.12, 0.59 | both costs |

With the cap at 0.4 m the red line 5c stays red in all three runs. With the low ray at 0.35 m that place gets 0.59 in the trace.

With the cap at 0.4 m the gate also marks one downhill walk red (seed 3, begun uphill): he reached the last floor's middle within 0.25 m, still on the ramp, 0.25 m over it. My limit is 0.2 m.

Neither helps inside. Not tried: a rule that a closed box always shelters him, a second row of walls on top, levelling the ground with the dig.

## What the cap does

He crosses the 5 x 5 floor holding W only: uphill, downhill, across, and up from corner to corner. This holds in all seven cases. A walk ends 0.25 m from the middle of the last floor. On 20 degrees downhill he is then on the last hidden ramp, 0.15 m over that floor.

| Slope, begun | Seed | Biggest step without cap | Now | Uphill walk without cap | Now | Foot in sight now | Lowest wall top over the snow now |
|---|---|---|---|---|---|---|---|
| 20 deg, uphill | 3 | 1.41 m | 0.30 m | stops 3.9 m short | 4.1 s | 1.23 m | 0.88 m |
| 20 deg, downhill | 3 | 0.44 m | 0.30 m | stops 2.9 m short | 4.1 s | 0.04 m | 0.60 m |
| 10 deg, uphill | 3 | not run | 0.00 m | not run | 3.1 s | 0.75 m | 0.87 m |
| 10 deg, downhill | 3 | 0.41 m | 0.30 m | stops 0.9 m short | 3.1 s | 0.01 m | 0.64 m |
| 20 deg, uphill | 1 | 1.46 m | 0.30 m | stops 2.9 m short | 4.1 s | 1.18 m | 0.90 m |
| 20 deg, downhill | 1 | 0.47 m | 0.30 m | stops 2.9 m short | 4.1 s | 0.04 m | 0.55 m |
| 10 deg, downhill | 1 | not run | 0.30 m | not run | 3.1 s | 0.01 m | 0.63 m |

## The attack

16 machines came to the box in every run. Nobody bit him through a whole box. In the runs filed here the first bite came after 18 to 26 s with the cap, and 19 to 31 s without it. The times change from run to run, so the difference proves nothing.

## What 20 degrees looks like

- **Begun downhill: a wide staircase.** Every row of floor is one step of 0.30 m. It follows the hill.
- **Begun uphill: one level deck**, with one step of 0.30 m at the downhill row. Its foot shows 1.2 m downhill. The open gap of before is gone.

![before and now](step_cap_before_after.png)
![the slits](step_cap_20_slits.png)
![the stair on its block](step_cap_20_up_stair.png)

## Gates

Each file holds all gate lines of one run and names its log.

| Case | With the cap | Cap off |
|---|---|---|
| Seed 3, 20 downhill | [red: the shelter](step_cap_gate_s3_20_down.txt) | [red](step_cap_gate_capoff_s3_20_down.txt) |
| Seed 3, 20 uphill | [red: the shelter](step_cap_gate_s3_20_up.txt) | [red](step_cap_gate_capoff_s3_20_up.txt) |
| Seed 3, 10 downhill | [passed](step_cap_gate_s3_10_down.txt) | [red](step_cap_gate_capoff_s3_10_down.txt), older run |
| Seed 3, 10 uphill | [passed](step_cap_gate_s3_10_up.txt) | not run |
| Seed 1, 20 downhill | [red: the shelter, a refused wall, no second building place 25 m off](step_cap_gate_s1_20_down.txt) | [red](step_cap_gate_capoff_s1_20_down.txt) |
| Seed 1, 20 uphill | [red: the same three](step_cap_gate_s1_20_up.txt) | [red](step_cap_gate_capoff_s1_20_up.txt), older run |
| Seed 1, 10 downhill | [passed](step_cap_gate_s1_10_down.txt) | not run |

- Cap at 0.4 m: [seed 3 downhill](step_cap_gate_cap04_s3_20_down.txt), [seed 1 downhill](step_cap_gate_cap04_s1_20_down.txt), [seed 3 uphill](step_cap_gate_cap04_s3_20_up.txt).
- The gate prints the shelter of the first box, but no check goes red for it yet. A 10 degree "passed" does not cover the 0.00 inside.
- 0 exceptions in the new runs.
- `WallsWorldTwice` (two Plays), `FloorGate`, `StairGate` passed at `e69c0f701`. Not run again.
- The bot placed the walls and floors by code. The walks use the real W key. The crash patrol was off.
- Live panel row: "biggest step in walls and floors, m (0 off)". It is kept between Plays.
