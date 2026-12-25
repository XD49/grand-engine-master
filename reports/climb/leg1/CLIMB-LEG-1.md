# CLIMB-LEG-1: "The leg keep shooting up when climb"

The director, 24 December, on the sleeper world. Coder 6, 25 December.

## Weak points first

1. **26 more slopes near his start can be climbed bare-handed: 31 now, 5 before, of 101 steep places.** No limit was changed. It is the director's rule of 22 December (60 degrees), which the fault was hiding. See "Which slopes change".
2. **Standing still with W held: explained in the 4 cases caught, not in the 2 old ones.** See "He takes hold and stands still".
3. **The 24 slopes in the table of numbers are not a fair sample.** They are the first 24 that he holds with the fix on. The count of all 101 is the honest one.
4. **The kick is not proved to be the very one the director saw.** I found it by walking the test round his start. It fits his words, and I found no kick on the 22 ledge climbs.
5. **One wheel (0.92 m) is still not climbed**, before or after. He walks further down past it now (-1.96 m, was -0.63 m). Not looked into.
6. **The full climb gate was red in 2 of 3 runs with the fix.** I read it as chance; the reasons are under Checks.

## What threw the leg up

- Not a clip, and not Coder 5's animation. The clip has the foot in the right place.
- The hold system keeps an unseen capsule round him ("body keep-out"). The enemies carry unseen boxes for the gun ("swarm hit").
- Physics lets him walk through both. The climb's own rays did not know that and read them as rock.
- So the climb saw rock over his foot and pushed the leg up out of it.
- The climb playground tells the climb to skip that capsule. The crash world never did, so the climb gate could not show the fault.

## The fix

- What physics lets him pass through is not rock to the climb: not for hands, feet, ledges, headroom or landing.
- It asks physics, not a list of names, so a new unseen body needs no new line here.
- Files: `LedgeFind.cs`, `MixClimberWorld.cs`, `FreeClimber.cs`, `FreeClimberPush.cs`, all in `Anim/Mix`. No clip or setting changed.

## Numbers (crash world, play build e8fe272f2, same place climbed with the fix off and on)

| | fix off | fix on |
|---|---|---|
| slopes he took hold of, of 24 | 5 | 24 |
| climbs with a toe over his hips | 5 of 5 | 0 of 24 |
| highest toe against his hips | +0.60 m | -0.32 m |
| middle climb's highest toe | +0.12 m (the run before: +0.48 m) | -0.36 m |

- Of the 22 ledge climbs, 18 go up the same height as before. Two differ by 4 cm or less. One panel (0.79 m) was refused and is climbed now. The last is the wheel in weak point 5.
- The ledges with the fix off are in `../runs/crash_ledges_fix_off.txt`, with it on in `crash_world_run.txt`.
- After 101 times put down, physics still let him through all 4 unseen bodies.

## Which slopes change

All 101 steep places within about 45 m of his start, tried with the fix off and on (`../runs/slopes_count_all101.txt`). The slope is the ground's, over 1.5 m; the face under his hands can be steeper.

| slope | places | held, fix off | held, fix on |
|---|---|---|---|
| under 42 degrees | 19 | 4 | 8 |
| 42 to 50 | 30 | 1 | 21 |
| 50 to 60 | 8 | 0 | 2 |
| 60 and over | 44 | 0 | 0 |

- The limits in the code: he walks to 42 degrees, bare hands hold to 60 (`bareTo`, with 1 to 2 degrees of slack), steeper needs the gear. The fix touches none of them.
- The steepest face he held at any moment: 61.0 degrees with the fix, 56.4 without.
- Why he was refused before: "too steep for bare hands (180 deg)". No slope is 180 degrees; it is the underside of the unseen capsule.

## He takes hold and stands still

Every slope that he holds, tried again and again from places a little beside it and turned a little: 4 cases in 443 tries (155 and 288).

- **2 cases are the 60 degree rule.** The face above him is 62 degrees, so he stops there and says so. Both are the same place. (`../runs/slopes_standing_still.txt`)
- **2 cases are a fault of the test.** The test held W, but the game was told no key. He went on when W was pressed again. Why the key was lost is not known; Unity had no focus at that moment.
- The two older cases (0.17 m up on 45 degrees in run 2, `../runs/crash_world_run2.txt`; 0.62 m up on 39 degrees in run 1, `../runs/crash_world_run1_first_fix.txt`) look like the lost key, for he gave no reason. Those runs did not write down the keys, so it is not proved.
- The sticking at small steps on Art's crag (CLIMB-ROCK-1) is another matter and is still open.

## The wrong speed number (the Lead's clue)

- It is real, but it is not the cause. On the free climb the walker says 10 to 17 m/s while he really moves 0.7 to 1.1 m/s.
- It says so with the fix off (10 to 13) and with the fix on (14 to 17). The kick is there only with the fix off.
- The climb places the legs from its own clips and rays, and does not read that number.
- **Corrected:** this page said that the camera's bob and the breath read it. In the crash world they do not; neither is there. The number is repaired now: see `../speed1/CLIMB-SPEED-1.md`.

## Pictures

The test's own camera jumps to his other side now and then. Those frames are left out, so the strips are not evenly spaced.

![44 degrees](before_after_44deg.png)
![41 degrees](before_after_41deg.png)

The full run is in `crash_world_run.txt`. The test is `HudGate.Legs`, on `survival/hud-sleeper-1`, because this branch has no crash world.

## Checks

- **Full climb gate with the fix: red (3 lines), red (3 lines), then PASSED.** The logs are in `../runs/climb_gate_leg_fix_run1.txt`, `_run2.txt` and `climb_gate_final.txt`. The passing run also has the room check for the jump's catch, which these lines do not use.
- Two of the red lines in run 2 and one in run 1 are the same place, the top of the 45 degree rock. The others differ from run to run.
- Why I read it as chance: in run 2 a temporary line in the code was to write to the log each time the new rule fired, and it wrote nothing. That line is gone and the log cannot show it, so this rests on my word. The slope part alone also went red once with the fix off (`../runs/climb_slope_down_fix_off.txt`) and passed once with it on (`_fix_on.txt`).
- What I did not do: a run of the full gate with the fix off next to these. The last one without the fix, on 7dc823476, PASSED.
- **The older climb gate (ANIM-2) is red with 65 lines**, the same 65 as before the fix, word for word (`../runs/anim2_gate_leg_fix.txt`).
- `HudGate.Legs` and `HudGate.Sleeper` PASSED in the crash world.
