# CLOSED-BOX-1: a closed box always shelters inside

Branch `coder4/walls-cw-patrol`, on top of WALLS-STEP-1. One switch, **off by default**. Not merged anywhere. The step cap (0.3 m) and the wind ray (0.5 m) are unchanged. The director decides if this becomes a rule.

## The rule, in plain words

**Stand on the ground inside a ring of walls with no gap, and the wind is broken for you and your fire. On a slope too.**

Tested on 10 and 20 degrees, in eight wind directions, at five places inside. Flat ground was not run. How strong the wind is plays no part in the rule.

| Word | What counts |
|---|---|
| **Closed** | Every wall touches the next one, side to side, all the way round. The corners need a wall too. |
| **A gap** | One missing wall or one broken wall. Then the box counts for nothing. A wall that is damaged but still stands counts. |
| **Wall height** | One wall high (1 m) is enough. More gives nothing extra by this rule. |
| **Roof** | Not needed. |
| **Size** | Any size. The smallest is 8 walls round one cell (24 sticks): **not tested**, read from the code. Only rings of 16 walls were run. |
| **A stair** | Is not a wall. A stair standing in the ring is a gap: **not tested**, read from the code. |
| **Inside** | On the ground inside the ring, right up to the planks. Not on top of a wall, and not up on a floor. Under a floor counts: **not tested**, read from the code. |
| **How much** | What one wall gives close behind it on flat ground: 0.59 of full shelter for him, 0.98 for a fire. If the wind rays already give more, he keeps more. |

## Weak points first

- **It is a rule, not real wind.** On 20 degrees the lowest walls end about 0.2 m over the snow behind them, and he is still sheltered. He can see over the wall and feel no more wind than behind a tall one.
- **A very big ring shelters its whole inside.** 44 walls (132 sticks) make 10 x 10 m of calm ground. No limit is set. The director may want one.
- **A wall that is snowed under still counts** while it stands. Not tested.
- **The slits between rows on a steep slope do not count as gaps.** Neither does an open space under a wall.
- **There is no door.** A stair in the ring opens it. To get in he must climb over, or break the ring and close it behind him. How he gets in was not tested.
- **On a mild day it changes nothing he can feel.** At 1.3 m/s of wind it feels like -7 with the switch off and on. It matters at night.
- **1 m above the box he still gets 0.00** on 20 degrees. The Lead said this is fine. The old check 5c stays red for it.
- **The "Walls" button is hard to read.** It sits under the "Beam light" button at the top right. That is older than this job and not changed.
- **Only walls of this build grid count.** Hull parts, rocks and snow walls do not close a ring. Two rings begun apart do not join up.

## Before and after

The same box begun downhill on 20 degrees (seed 3), the same fire, the game's own night wind.

![off, on, with a gap](closed_box_before_after.png)

| | Wind on him | Shelter, him | Shelter, fire | Fire's heat on him | Feels like |
|---|---|---|---|---|---|
| Switch off | 6.4 m/s | 0.00 | 0.11 | +21 | **-10** |
| Switch on | 3.2 m/s | 0.59 | 0.98 | +28 | **0** |
| Switch on, one wall missing | 6.4 m/s | 0.00 | 0.34 | +20 | **-11** |

Forced by the test: his place, 23:00, the wind up the slope, a lit fire of 8 sticks. The numbers are the middle of 6 s.

His screen in the pictures says slope 34, 32 and 29 degrees, not 20. The 20 is the land over 10 m. The screen reads the snow surface right at his feet, over one ground cell to each side, so a local dip or bank changes it. Why it differs between the three pictures was not measured.

The fire was laid new for each picture.

## The five places inside

Box begun downhill on 20 degrees, wind up the slope, snow nobody has touched. The share of full shelter.

| Place, cells from the middle | Him: off | Him: on | Fire: off | Fire: on |
|---|---|---|---|---|
| the middle | 0.00 | 0.59 | 0.11 | 0.98 |
| one to the left | 0.00 | 0.59 | 0.23 | 0.98 |
| one to the right | 0.00 | 0.59 | 0.12 | 0.98 |
| one downhill | 0.59 | 0.59 | 0.59 | 0.98 |
| one uphill | 0.00 | 0.59 | 0.00 | 0.98 |

Seed 3. On seed 1 all these numbers are the same.

**The same on 10 degrees** (box begun downhill, seed 3). The switch changes a lot here too:

| Place, cells from the middle | Him: off | Him: on | Fire: off | Fire: on |
|---|---|---|---|---|
| the middle | 0.57 | 0.59 | 0.57 | 0.98 |
| one to the left | 0.58 | 0.59 | 0.65 | 0.98 |
| one to the right | 0.11 | 0.59 | 0.57 | 0.98 |
| one downhill | 0.59 | 0.59 | 0.98 | 0.98 |
| one uphill | 0.00 | 0.59 | 0.56 | 0.98 |

**A box with a gap does not shelter.** On 20 degrees, one wall taken out of the downhill side:

| Place | Him: off | Him: on | Fire: off | Fire: on |
|---|---|---|---|---|
| the middle | 0.00 | 0.00 | 0.23 | 0.23 |
| one to the left | 0.00 | 0.00 | 0.35 | 0.35 |
| one to the right | 0.00 | 0.00 | 0.23 | 0.23 |
| one downhill | 0.47 | 0.47 | 0.47 | 0.47 |
| one uphill | 0.00 | 0.00 | 0.00 | 0.00 |

What is left there is the wind rays alone, as before. One corner missing: the switch changes nothing either.

## What else was checked

- 225 points inside, up to the planks: none without shelter, for him or a fire.
- 864 points on the walls and outside: none changed by the switch.
- Eight wind directions, at the five places: the least is 0.59 for him, 0.98 for a fire.
- Break one wall of the whole box: it stops counting.
- The burning wood itself reads the same shelter as the fire (0.98).

## The gate

It now goes red when the first box gives less than 0.50 at any of the five places, for him or for a fire. With the switch off it is red on a box begun downhill, on 20 and on 10 degrees. It should be: that is the fault.

| Case | Switch on | Switch off (the default) |
|---|---|---|
| Seed 3, 20 downhill | [red: only 5c, the spot above the box](closed_box_on_s3_20_down.txt) | [red: 5c and the new check](closed_box_off_s3_20_down.txt) |
| Seed 1, 20 downhill | [red: 5c, and the two old ones: a refused wall, no second building place 25 m off](closed_box_on_s1_20_down.txt) | not run |
| Seed 3, 20 uphill | [red: only 5c](closed_box_on_s3_20_up.txt) | not run |
| Seed 3, 10 downhill | [passed](closed_box_on_s3_10_down.txt) | [red: the new check](closed_box_off_s3_10_down.txt) |

- The stills run: [closed_box_stills.txt](closed_box_stills.txt).
- [Two Plays in a row](closed_box_twice.txt), [the floor gate](closed_box_floor.txt) and [the stair gate](closed_box_stair.txt) passed, with the switch off.
- 0 exceptions in all runs. The game code was the same in every run. Between the runs only the gate changed: how it takes the stills, and which wall check 5d breaks. The 20 uphill, 10 degree and two-Plays runs are from before that change.
- The bot placed the walls by code and put him in the box. Nobody has walked into one by hand.

## How to try it

"Walls" button at the top right: "a closed box always shelters him and his fire". The code saves it between Plays. **Not tested:** the two-Plays gate checks other settings of this panel, not this switch.
