# CLIMB-1: free climbing with the climbing gear (playground only)

Coder 6, 2026-12-22. Branch `claude/coder6-freeclimb-0f9443`, cut from 944d82f73.
Everything is in new files. Nothing in `Core/`, `Move/` or Coder 5's files was edited.
All checks ran on the bot, at a fixed 60 frames a second. Nobody has played it by hand yet.

## Gaps first

1. Ice and loose snow are only refused on terrain, because rocks, blocks and built walls do not know what they are made of.
2. The gate is red: 13 lines (listed under "What is still red").
3. The bot does not press the real keys N, Space and Left Ctrl. It sets the same switches from code, so the keys need one try by hand.
4. The cold and wind multipliers are wired in but were never tested above 1.
5. He cannot climb over a top that is too thin to stand on. He hangs there until the player moves sideways, lets go or runs out of stamina.
6. This happens on the 1.6 m rock's front, in the middle of the tall rock's left side, and on 4 of the 7 generated cliffs. On the tall rock and the cliffs he got up after moving 0.9 to 1.6 m sideways.
7. The waist rock's right side is worse with the gear on: bare hands climb it with Space, but with the gear he sticks to it first and cannot get up.
8. One generated cliff (89,-66) did not hold him in the test. He got onto a 0.7 m step in front of it and stayed there.
9. He cannot take hold from the top going down, or in mid-air.
10. In the first 0.35 s on the wall only letting go works.
11. His feet are often under the bottom edge of the picture on the wall. The gate only checks head and hips.
12. The rifle passes in front of his head in some climbing poses (sheets 2 and 5).
13. Near the edge of a generated cliff the move rules stay paused until he is about 1 m clear. Stamina use is paused there too. Without this he slides back off the top (see "For the Lead").
14. After climbing down and then letting go, the game may count the fall as higher than it was. I did not test this.
15. A sideways trip with a gap lunge costs almost the whole bar (96-97 of 100).

## What is still red (13 lines)

- Letting go or lunging, 8 of 86 moments: the camera's step changes by 12.2 to 15.1 cm in one frame as he lands. My limit is 12 cm. The bare-hands let-go reaches 13.3 cm, so 6 of the 8 are no worse than today's and 2 are (13.4 and 15.1).
- Generated land, 5 lines at 3 places: head or hips are under the bottom of the picture for about 0.9 s after the climb, and for 0.07 s during it at two of them. The two 54 deg places also lose him for about 0.3 s before he takes hold.

## What works

| Test | Result |
|---|---|
| Lane faces 55, 65, 75, 85, 90 deg, 6 m | all climbed, standing on top |
| Stamina spent on them | 66, 58, 44, 43, 43 |
| 1 m gap, both ways | crossed by a sideways lunge of 1.76 and 1.80 m |
| Lunge up | 0.82 to 0.90 m, about 18 stamina with the time it takes |
| Out of stamina | slides down and stands up at the bottom |
| Tall rock, front, left and right | on top |
| Tall rock, back | walked and crawled without the gear, as before |
| Blocks 1.8, 2.4, 3.2 m; built walls 2 and 3 levels | on top |
| Block 1.0 m, one-level wall, stair, most sides of the two low rocks | not taken: too low, Space climbs them as before |
| Generated cliffs | 6 of 7 climbed to the top |
| Gear off, ice, loose snow, overhang limit | all refused |
| Held hand or foot to the real surface | 3.8 cm at worst on the lane, 7.7 cm on rocks and land (limit 10) |
| Head and hips out of the picture on the wall | 0 s on the lane, rocks and blocks |
| Head or hips inside a shape | never while on the wall or in the cut pass. Off the wall his head was in the ground twice: crawling up the tall rock's back without holding (21 frames) and at the cliff of gap 8 (44 frames) |
| Cut pass (let go, lunge, let go in a lunge, let go sideways, stamina out) | 78 of 86 moments clean |

Bare hands are unchanged by using the gear: the same climbs gave the same numbers before and after.
I found and fixed a fault here at the end: the first gear top-out left a foot rule switched for good. The gate now checks that everything borrowed is given back.

## Keys

| Key | Does |
|---|---|
| N | climbing gear on or off (off at the start; label on screen) |
| Walk into a steep face | take hold |
| W A S D | climb |
| Space | lunge up |
| A or D + Space | lunge sideways |
| S + Space | push off backwards and drop |
| Left Ctrl | let go |
| Tab (free mouse, gear on) | sliders for the main settings |

X was already used by three other test rigs, so the gear is on N. Left Ctrl is read here only while he is on the wall. No Alt keys.

## Where to try it

Playground scene, the lane at z -38.5, x 7 to 37.5, between the yard and the slopes. It is built when Play starts, so the scene file is unchanged.

## Live settings (`FreeClimbSettings.asset`)

| Setting | Value | What it is |
|---|---|---|
| fromDeg | 0 | steepness he sticks from (0 = the hands' limit, 50) |
| overhangDeg | 100 | refused past this |
| refuseIce | on | |
| looseSnowMax | 0.2 m | deeper is refused |
| minFace | 1.5 m | the face must be this high |
| attachHoldS / attachAngle / attachReach / attachS | 0.15 s / 50 deg / 0.95 m / 0.35 s | taking hold |
| rateUp / rateDown / rateSide | 1.25 each | clip speed |
| turnS / distS / blendS | 0.14 / 0.08 / 0.18 s | smoothing |
| plantSpeed / plantReach / plantS | 0.45 m/s / 0.28 m / 0.10 s | when a hand or foot holds |
| wristOff / toeOff / reachMax | 0.05 / 0.03 / 0.40 m | reaching the surface |
| lungeUp / lungeSideMax / lungeRate | 0.9 m / 1.9 m / 1.3 | lunge |
| pushOut / pushUp | 2.2 / 1.0 m/s | push off |
| drainHold / drainMove | 2.5 / 8 a second | stamina |
| lungeCost | 15 | stamina for one lunge |
| coldMul / windMul | 1 / 1 | drain multipliers, 1 = off |
| slideSpeed / slideInS | 2.5 m/s / 0.4 s | out of stamina |
| topOutFrom | 70 deg | steeper uses the shared top-out, less steep climbs over |
| exitS / dropS | 0.48 / 0.35 s | blends off the wall |
| viewOffDeg / viewDegS | 80 deg / 90 deg/s | view turns back to the face |

The cold multiplier applies when it feels below 0 C. The wind one comes in from 5 m/s and is full at 15 m/s.

## Pictures (the real game camera)

- `sheet1_face65.png`: the 65 deg face.
- `sheet2_RockSlot_Tall_right_side.png`: the tall rock's 45-75 deg side.
- `sheet2_RockSlot_Tall_front.png`: the tall rock's front.
- `sheet2_RockSlot_Tall_left_side.png`: gap 5, stuck under a top that is too thin.
- `sheet3_sideways_and_gap.png`: sideways, then the lunge over the gap.
- `sheet4_out_of_stamina.png`: the slide.
- `sheet5_laid_back_crest.png`: over the crest of a face under 70 deg.

`climb1_gate.txt` is the full gate log.

## For the Lead (not touched)

- `Move/`: `MoveBody` measures slope over 1 m each side, so anyone standing within 1 m of a generated cliff's edge is read as standing on the cliff and slides off. This should also hit bare hands. If it is fixed there, my workaround (gap 13) can go.
- Coder 5: by the same measure the bare-hands climbs have bigger foot jumps than my 15 cm limit: 82.8 cm on the 2.4 m block (hips inside the block for 24 frames) and 26 cm on the 3.2 m block. With my foot rule left on by mistake these fell to about 6 cm, so a rule that only looks for tops near the crest may fix them.
- Coder 5: a public "outside pose" hook in `MixBody` would replace my workaround of holding it in a climb clip.
- The free climb borrows `climbCamS` and `climbCamBackS` for part of a frame to steady the camera at the start and in the fall, and gives them back in the same frame.

## How to run the gate

`-executeMethod GE.Survival.Playground.EditorTools.FreeClimbGate.Gate`, in batch mode without `-quit`. `FC_ONLY=lane,cut` runs only those parts.
