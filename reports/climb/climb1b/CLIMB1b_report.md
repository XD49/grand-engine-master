# CLIMB-1b: thin tops, hold from the top, catch in the air (playground only)

Coder 6, 2026-12-22. Branch `claude/coder6-freeclimb-0f9443`, with ANIM-2c (d6c35f49e) merged in.
Only my own files were edited. Nothing in `Core/`, `Move/` or Coder 5's files.
All checks ran on the bot at a fixed 60 frames a second, with a virtual keyboard. Nobody has played it by hand.

## Gaps first

1. The gate is red: 20 lines (listed below).
2. When he falls with his back to a face and catches it, head or hips leave the picture for up to 0.45 s. The camera starts between him and the face, and the view needs that time to turn round.
3. The same happens for about 0.3 s when he backs onto a face from the ground.
4. The camera's step changes by up to 11.3 cm in one frame at such a catch.
5. In the hold from the top his hands are in the air over the edge for a moment, not on it (frames 9 and 10 of the sheets). I hold his body off the face there, because the clip swung his hips into it.
6. Crossing a sharp ridge onto its far side is built, but no shape in the yard needs it. It is untested.
7. The "no top here" sign (a failed hand reach and a head shake) is built, but no shape in the yard ends in it any more. It is untested.
8. He does not sit astride a ridge. There is no clip for it.
9. One generated cliff (89,-66) still does not hold him. He steps onto a 0.7 m ledge in front of it and stays there.
10. The 1.6 m rock's back cannot be climbed when W is held against it, with the gear on or off. That is the bare-hands finder.
11. A walk off the 75 deg face is not a catch: he drops 1 m, rests on the slope and takes the hold from there.
12. The normal standing camera always cuts his feet. So the gate counts feet and hands only from 0.6 s on the wall, and during climbs.
13. At a fast fall a catch is generous: up to 0.4 s after walking off a 6 m face. Only stamina limits it, as you asked.

## What is still red (20 lines)

| Where | Lines | What |
|---|---|---|
| Hold from the top, faces 55, 65, 75, 90 | 6 | feet or hands out 0.05 to 0.15 s; camera step 8.3 and 8.4 cm on two |
| Face 90, catch or miss with his back to it | 9 | out of the picture 0.10 to 0.45 s; camera step 8.1 to 11.3 cm |
| Stamina out on face 65 | 3 | camera step 9.4 cm as he reaches the ground |
| Built wall, 3 levels | 1 | camera step 8.6 cm |
| Gap lunge to the right | 1 | one foot out 0.20 s |

The camera limits are the same as in CLIMB-1: a step may change by 8 cm in a climb and 12 cm after it.

## The eight items

**1. Thin tops.** He no longer hangs stuck on any shape in the yard.

| Shape | Now |
|---|---|
| 1.6 m rock, front | over it, to ground 0.8 m on |
| Tall rock, left side | over it, to ground 1.3 m on |
| Cliffs 83,-63 and 75,-60 | over, 0.5 and 0.6 m on |
| Cliffs 99,-72 and 95,-69 | he moves 0.9 and 0.2 m sideways by himself, then tops out |

Low faces were tried with W held and then Space, gear off and on. None is worse with the gear on. The waist rock's right side now works with it. In this test bare hands did not find that ledge.

**2. Hold from the top and catch.** W at the edge + Space turns him round onto all five lane faces and onto the 2.4 and 3.2 m blocks. Blocks of 1.0 and 1.8 m use the bare-hands way down. In the air, pressing toward the face catches it. A catch costs 8 stamina plus 2 for each m/s of fall (14 to 33 in the tests). Too tired, or W never released after letting go, means he falls.

**3. First 0.35 s.** Space, D + Space and a tap of D pressed 0.05 to 0.20 s after the hold are all kept and done.

**4. Picture.** Feet and hands are in the gate. The three generated cliffs are clean on the wall and after it. One (60,-54) still loses him for 0.33 s before he takes hold. The landing steps of 13.4 and 15.1 cm are gone: let go and lunge pass at all 68 moments, and the worst moment of each kind lands at 6.5 cm or less. `Core/` was not needed.

**5. Rifle.** It lies across his back, clear of his head on the wall. It comes back to his hands when he stands up or lets go.

**6. Fall height.** It counts from where he let go. Tested: 2.01, 1.58, 2.00 and 4.01 m real, 2.01, 1.58, 2.00 and 4.00 m counted.

**7. Real keys.** The gate presses N, Space, Left Ctrl, WASD and Shift through the Input System. W held from 3 m away, through the hold and over the top works on faces 65 and 90, with one attach.

**8. Cold, wind, stamina.** Cost of a 6 m face, out of 100:

| Condition | Face 65 | Face 90 |
|---|---|---|
| mild, still | 58 | 43 |
| cold x1.5 | 87 | 64 |
| cold x2 | falls near the top | 86 |
| 15 m/s wind x1.5 | 87 | 64 |
| 15 m/s wind x2 | falls near the top | 86 |
| both x1.5 | falls near the top | 96 |
| both x2 | falls half way | falls half way |

A face of 65 deg costs more than 90 because he goes over the top by hand there. On 90 the shared top-out does the last part for free.

What a full bar buys:

| Tuning | move / hold / lunge | up | sideways | lunges | 6 m with side trip and gap |
|---|---|---|---|---|---|
| now | 8 / 2.5 / 15 | 10.5 m | 6.9 m | 5.4 | 92 |
| A | 6.5 / 2 / 12 | 12.9 m | 8.5 m | 6.7 | 75 |
| B | 5 / 1.5 / 10 | 16.8 m | 11.0 m | 8.2 | 58 |
| C | 4 / 1 / 15 | 21.0 m | 13.7 m | 6.0 | 54 |

I suggest A. A 6 m face with a detour leaves a quarter of the bar, and cold or wind still matters. B suits cliffs of 10 m and more. C makes the lunge the expensive choice. The settings still hold "now".

## ANIM-2c

- No public method I call changed.
- The full gate was run after the merge.
- Its new refusals sit in the bare-hands climb, so with the gear on I decide about thin tops myself.
- It now hands every drop with a wall under it to the braced drop. The hold from the top uses its own copy of those rules for that one moment and gives the shared ones back.

## Settings added

`catchCost` 8, `catchPerMs` 2, `catchMaxMs` 16, `catchReach` 1.1, `asideMax` 2.2, `overMs` 1.3, `stowPos`, `stowLean` 48, `camFill` 0.9, `camBackMax` 1.8, `camFrameS` 0.3.

## Files

- `climb1b_gate.txt`: the full log.
- `sheet_thin_*`: item 1. `sheet_from_top_65`, `sheet_from_top_90` and `sheet_catch`: item 2.
- `sheet1` to `sheet5`: the CLIMB-1 sheets again.
- After the full run I changed only the on-screen help text and added one slider. Then the fall part was run again and passed.
