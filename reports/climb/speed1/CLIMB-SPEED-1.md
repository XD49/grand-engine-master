# CLIMB-SPEED-1: the false speed, and why he sticks at small steps on the crag

Coder 6, 25 December. Two bugs, one page. The first is repaired. The second is explained and not repaired.

## Weak points first

1. **One new red line in the animation gate: 66, before 65.** On the crash site hull, a 2.14 m rise with the key held, the right toe moves 15.3 cm in one frame. It was 14.7 and the limit is 15. The body now hears the true speed on a climb, and a few such numbers move a little both ways.
2. **I was wrong about the camera and the breath.** CLIMB-LEG-1 said that the camera bob and the breath read the false speed in the crash world. They do not: neither is in that world. The office tester was right.
3. **He still sticks on Art's crag.** Nothing in the game is changed for it. There are at least two causes; what comes next is at the end.
4. **The first cause is proved by a switch, not understood.** Turning one setting of Unity's controller off lets him move again in all five tries. What the controller does inside is closed to us.
5. **That switch alone does not get him up the crag.** With it off the find's ledge was reached in 2 of 6 tries from the front (3 of 6 before). He stuck at two other places instead (1.0 m and 7.5 m). I stopped that run after the front and one try from the left, so the left side and the lumps are not tried with it off.
6. **The sticking at 7.1 m on the lumps is not explained.** Put down there, he is pushed up to 7.6 m, so my test does not stand him where he stuck.
7. **I did not look for the sticking outside the crag.** It could happen on any uneven rock.

## 1. The speed

**Was it felt in the crash world?** Hardly. Who reads it there (`HudGate.Legs`, `LEGS_ONLY=speed`):

| Reader | In the crash world | What the false number did |
|---|---|---|
| Camera bob | not there | nothing |
| Breath and its step sounds | not there | nothing |
| Cold | there | called him "running" on the wall; no warmth, for that goes by the felt cold alone |
| The shown body | there | was told 14 m/s; the running arms stayed at 0. I did not compare the pictures |
| Foot prints in the snow (`Loop/WorldFeet.cs:71`) | there | missed in the first list, found by the Checker. Prints are made only on his feet, so only the half second after a climb could be wrong; that is read from the code, not measured |

**Where it came from.** Each frame the climb puts his body at the rock, partly inside it. Unity's controller pushes it out again and calls that push a speed. 13 to 14 of the 14 m/s point straight out of the face.

**The repair, in `Core/Walker.cs`.** When a climb puts him somewhere, his speed is now the way he really went. When he walks, it is the controller's own number as before. There is one number, `Walker.Velocity`, and everything in the game that read the controller directly now reads that. No feel number is changed.

| Average of 90 frames, m/s | Really | Said before | Says now |
|---|---|---|---|
| Walking | 1.92 | 1.92 | 1.92 |
| Running | 2.81 | 2.81 | 2.81 |
| Climbing, 8 slopes of 45 to 46 degrees | 1.05 to 1.08 | 14.0 to 14.2 | 1.05 to 1.07 |
| The half second after that, W still held | 0.68 to 0.69 | 18.7 to 19.0 | 0.72 to 0.73 |
| The first second after letting go | 0.00 | not measured | 0.00 |

- It is one frame late on the climb, so it reads 0.04 too high while he slows down.
- A jump of more than 1 m in one frame counts as being put somewhere, not as speed.
- On ledge climbs the walker said 0 before. By the code it now says his real speed there too. **That is not measured:** no gate line reads the speed on a ledge.
- Logs: `../runs/speed_before.txt`, `../runs/speed_after.txt`.

## 2. The sticking

I stood him at the places where he stuck, tried every side with W, then moved the bare controller in 3 cm steps with one of its settings changed at a time. Logs: `../runs/stick_on.txt` (as the game is) and `stick_off.txt` (the switch off).

**Cause 1: the controller's "overlap recovery" holds him still.** This is its own push out of things it touches.

- Five tries, at three spots: 0.3 m, 0.8 m (three tries within 10 cm of each other) and 0.9 m up.
- Many sides are free, even downhill, and his body lies 0.0 cm in the rock. Still he moves 0.00 m that way.
- The push down and the slope limit are not the cause: changed alone, they free no side. A thinner skin (1 cm for 4) frees three sides in one of the five tries.

Sides, of 8, on which the bare controller gets further than 0.3 m of the 0.6 m asked:

| Place | As the game is | Overlap recovery off | Steps up set to 0 |
|---|---|---|---|
| A, 0.3 m | 3 | 8 | 3 |
| B, 0.8 m | 1 | 6 | 5 |
| C, 0.9 m | 0 | 7 | 6 |
| D, 0.8 m | 0 | 7 | 6 |
| E, 0.8 m | 1 | 8 | 6 |

- Steps set to 0 is no way out: he could not walk up a step any more.
- **With W and the switch off, he reaches the next stone at A, C, D and E** (within 7 cm). As the game is, he reaches it only at E.
- **At B he does not reach it either way:** 0.57 m short with the switch off, 0.64 m with it on. He does get away on seven of eight sides there, against one.

**Cause 2: the test sends him through gaps that he does not fit.** He is 0.78 m wide. The test's search looks for a way 0.48 m wide.

- At 1.0 m up he moves 0.00 m to the next stone, with the switch on or off. Made 0.48 m wide, he goes 0.52 m.
- That is a fault of the test, not of the game. The crag's numbers in CLIMB-ROCK-1 are too hopeful about the ways there are, and too hard on him for not taking them.

**Not a bug: 7.5 m up.** The next stone is 0.8 m higher, and the game finds no ledge to hold there ("too thin", "too narrow"). His width makes no difference.

## What comes next

1. **Only when he is stuck:** he asks to walk, there is no wall climb, and the controller moves him nowhere. Then the same step is made once more with overlap recovery off for that one move. Everywhere else the walk stays as it is.
2. **Not: turn it off for the whole game.** It is what pushes him out of things. With it off, a body put inside the lumps stayed up to 11 cm in the rock.
3. **The test's search gets his real width.** Then the crag is run again, all three sides.

The Lead said go on 25 December. Steps 1 and 3 get their own page: a switch, off by default, on my own branches only. Nothing of it is in this commit.

## Checks

| Gate | Result | Log in `../runs/` |
|---|---|---|
| Animation (ANIM-2) | FAILED, 66 red lines (65 before the fix) | `anim2_gate_speed_fix.txt` |
| Full climb gate | PASSED, 0 errors | `climb_gate_speed_fix.txt` |
| Crash world, legs and speed | PASSED, 0 errors | `legs_gate_speed_fix.txt` |
| Crash world, HUD from start to night | PASSED, 0 errors | `sleeper_gate_speed_fix.txt` |

- The red lines before the fix are in `anim2_gate_leg_fix.txt`. Of those 65, four changed by 1.6 cm or less, and one more now names the left toe (15.7 cm) where it named the left hand (16.3 cm). The rest are the same.
- The crash world gates ran on survival/sleeper-1 at e355da9f3 plus this fix, not on the newer 69ea87f19. They passed again on 16c32a84f, together with CLIMB-SNOW-1.
- The fix is on `survival/hud-sleeper-1` (4f8944bd6, for the crash world) and on the climb branch (452a004c5).

