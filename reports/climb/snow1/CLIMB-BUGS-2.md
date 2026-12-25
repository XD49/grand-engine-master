# CLIMB-BUGS-2: Space at an edge, the snow bank, the thrown legs

Coder 6, 26 December. Code: `survival/hud-sleeper-1` and the climb branch. Logs: `../runs/leg2_*.txt`.

## Weak points first

1. **The director's leg fault is not closed by this.** They were walking down the river with bare hands. The leg fixes here were not found there. That walk is the next job.
2. **Most gates ran before the last fix** (the gear fix, `FreeClimberFeet.cs`). After it I ran only the gap and landing part of ANIM-2 in the editor, and both branches through the C# compiler. On the climb branch the new code has not run in Unity.
3. **The full climb gate is red on the play branch: 582 lines and its own timeout.** That branch has an older copy of the gate, which may explain most of it. I have not run the old code for comparison, so I cannot say none of it is mine.
4. **Two of the leg causes are not shown by keys alone.** In tries where he is never moved by the test, old and new code are equal: 0 legs up in 24 (`leg2_leave.txt`).
5. **The near foot hangs a little when he stands pressed to a wall.** It is in the after stills too.
6. **One test limit was moved.** A leg counts as up from 0.20 m under the hips; it was 0.30. An ordinary high step up a snow slope comes to 0.26. The fault was 0.13 under to 0.12 over. At 0.30 the same 24 tries were red, 2 legs up on old code and 2 on new (`leg2_leave_first_red.txt`).

## What was wrong, and what it does now

| Fault | Before | Now |
|---|---|---|
| W + Space at the edge of a 42 to 60 degree slope, bare hands | jumps 29 of 32: 9 of 12 on seed 1, 20 of 20 on seed 2. The other three did nothing at all | jumps 32 of 32 |
| Seed 2, W up the snow bank at (41.9, -2.8, -111.9) | stops 9 of 15 | stops 0 of 15. Two tries (6 and 15) made only 5.4 and 5.3 of the 8 m before their 16 s ran out; the test counts that as going on |
| A foot left by his hip after a ledge, seed 2 | 2 of 22 | 0 of 22 |
| Gear on, down off a block, then the gap jump: his knee in one frame | 54 to 87 cm, 10 of 10 | 10 to 12 cm, 10 of 10 |

**The three leg causes, one sentence each**

- The free climb's own foot places stayed on after he had let go.
- A foot's pin was kept after he had been moved more than 1 m away from it.
- With gear on, after a climb down, his feet were eased home from their old places in the world, and a man who runs never comes near enough to them for that to end.

The third now moves with his hips and is over after 0.4 s at the latest.

## With gear on

- W over a slope edge turns him round and he holds on: 4 of 6 on seed 1, 10 of 10 on seed 2. This is wanted with gear: any angle is a climb. Log: `leg2_edge_fin_s*.txt`.
- Space at the edge jumps with gear too: 18 of 18 presses. In 14 more tries he never stood on the first steep step, so it was not pressed.
- **Only three of those 18 really changed**, all on seed 1: before, he took hold and did not rise. On seed 2 he already rose 0.48 to 0.49 m on all ten.
- The test's rule changed between the two runs. It now counts a jump that ends in a hold as a jump; before, it called seven of the ten on seed 2 "no jump".
- On seed 2, 8 of the 10 jumps end in a hold while W is held.

## The line outside my folder

`Anim/Mix/MixBody.cs`, `PinApply`: a let-go pin more than 1 m off is dropped at once. The Lead allowed it. It also covers a restart after death. The file belongs to the animation coder (Coder 2 by the ANIM pages; git does not tell the roles apart).

## Gates

| Gate | Result | Which code |
|---|---|---|
| Edge, seeds 1 and 2; bank, seed 2 | PASSED | play branch, before the gear fix |
| 8 ways, seeds 1 and 2 (`leg2_walk8_s*.txt`) | PASSED | play branch, before the gear fix |
| Legs, seeds 1 and 2 | PASSED | play branch, before the gear fix |
| HUD in the sleeper world | PASSED | play branch, before the gear fix |
| Walk and aim | FAILED, the same 21 lines as the old code (`leg2_base_mix.txt`, `leg2_new_mix_a.txt`) | play branch, before the gear fix |
| Crash world, aiming | FAILED, the same lines as the old code (`leg2_base_sworld.txt`, `leg2_fin_sworld.txt`) | play branch, before the gear fix |
| ANIM-2, whole | FAILED, 125 lines (`leg2_anim2_whole_new.txt`). The old code ran out of time. Of 860 cases both reached, 2 differ by more than 3 cm | play branch, before the gear fix |
| ANIM-2, gap and landing part | red: the 10 knee lines are gone; the 2.7 m side (toe 17 cm, camera; 3 lines) stays as it was. 3 more red lines are in cases I had added: "gear, down 2.2 m by W", left hand 16.1 cm in one frame, limit 15. The old rule gives the same | play branch, with the gear fix |
| Full climb gate | FAILED, 582 lines and a timeout | play branch, before the gear fix |

- **The crash world aim gate has a fault of its own.** The rifle never comes to his hands in it, on old or new code. So it says nothing about aiming. Not repaired, on the Lead's word.
- In `leg2_gear_gap_new_rule.txt` there are also 18 "gear, down" lines. They never showed the knee fault with the old rule either, so they prove nothing about it, and I took that test out again.
- **Still owed:** edge, bank, legs and HUD on the final code, and the full climb gate on the old code, to set against the 582 lines.

## Also in this commit, for Coder 3

- F says "take the rifle" when he can reach it.
- The help line about empty hands shows only when he has a rifle.

## Stills

`leg_before_after_test_stills.png`: the leg before and after, from the side. These are test stills; the test put him there.
