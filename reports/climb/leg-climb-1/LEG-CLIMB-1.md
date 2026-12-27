# LEG-CLIMB-1: the leg on the river walk

Play branch code `fa3e69eb4`. Mend `survival/leg-climb-1`. Empty hands, no climbing gear, batch, 60 frames a second.

## Red and open first
- Today's play branch does not repeat the full fault. My earlier test saw a leg up by his hips 4 times on the build the director played (`4a89f59e5`, most 36 cm in a frame). The same test gives 0 on `fa3e69eb4`. The odd climb on the bank is still there.
- That this is what the director saw is my reading. He has not been shown the stills.
- The mend has a cost: on banks of 60 degrees and more he now slides down on his feet, and his drawn body jumps 38 to 42 cm in one frame. See "Cost".
- The mend does nothing at Coder 4's seed 2 place. He climbs up there, not down.
- A second odd leg, on his feet, no climb: walking up or across a river bank his knee comes level with his hips or over them. The bank mend does not touch it. See "River walks".

## Stills
Every second frame. Side view over play view. Red border: over 15 cm against the hips, 20 cm of hips, or 20 cm of the walker, in one frame.
1. `stills/1_crash_bank_play_branch.jpg`: seed 1, the bank by the crash, W only. He turns round, goes on hands and feet, one knee near his hip, one shin under the snow, then stands up again.
2. `stills/2_crash_bank_with_the_mend.jpg`: with the mend, six stills. They are from nearly flat snow and do not show the bank, so they prove nothing about it. The proof there is the log: 0 holds in 3 walks.
3. `stills/3_seed2_coder4_place_play_branch.jpg`: Coder 4's place, seed 2.
4. `stills/4_seed2_steep_run_with_the_mend_body_drop.jpg`: the cost, seed 2, running.

## Causes
| What | File and line (`fa3e69eb4`) | Is it drawn? |
|---|---|---|
| He takes hold of a bank he walks down | `FreeClimber.cs:241`, by `Under` in `FreeClimberSlope.cs:235`, or `Brink` | Yes. This is the odd leg |
| His place jumps 41 to 49 cm when the climb ends | `FreeClimber.cs:309` "walks on", into `Stand`, line 428 | No: hips 5 cm at most, a leg joint 11 cm at most over the walk |
| His body jumps 38 to 42 cm in one frame on a steep slide (up to 30 cm of it is the height smoothing let go at once) | `MixBody.cs`, end of the height part: `if (!OnGround \|\| busy) smoothY = wy;` | Yes |

So the put-back Coder 4 measured is not the leg fault. At that place he starts at the water's edge and ends 1.8 m higher.

## The mend
`FreeClimberSlope.cs` only, +17 lines, the bank mend from the 26th on the new base. With bare hands he takes no hold when the key points down the slope. With the gear nothing changes. No speed, stamina or slope number changes. A blended put-back is not needed.

| Down a bank, walk and run | Play branch | Mend |
|---|---|---|
| Seed 1, 20 walks on 10 ways: took hold | 11 | 0 |
| Seed 2, 18 walks on 9 ways: took hold | 14 | 2 (both at Coder 4's place, going up) |
| Seed 3, the river ledge, 2 walks: took hold | 0 | 0 |
| Crash bank test, 3 walks: took hold | 3 (red) | 0 (green), with the rifle 0 |

Gates with the mend:
- Legs gate: passed on seeds 1, 2 and 3.
- Edge gate, seed 1: 3 red lines on the play branch, 2 with the mend. The line that went green: "W alone over 6 drops, he takes the slope from its top 6 times (never wanted)". The two left are Space at the top of a slope, red on both.
- That Space line with bare hands is not the same before and after: 2 jumps of 6 presses, then 9 of 12. The gate wants a jump at every press (`HudEdge.cs:42`), so by the gate this is better, not worse. But it is a change he will feel. Just before the edge: 2 of 6, then 3 of 6. At drop 4 he already rose 50 cm on the play branch, but the climb caught him; now he jumps free. On the first steep step: he never stood there on his feet before, now he does, and jumps 6 of 6.
- Cause: `AtSlope` (`FreeClimberSlope.cs`) blocks the jump, and it asks `Under` first. `Under` now says no when the key points down, so only the look ahead of him can still block it. That does so at drops 1 to 3 just before the edge, on both builds. Why the look ahead lets the jump go on the steep step itself is not traced.
- With the gear: 3 of 6 on both, the same places.
- Edge gate, seeds 2 and 3: red on both builds alike, with 0 presses. It found no place to test there, so it proves nothing on those seeds.
- Seed 3 river ledge walk with the mend: 0 frames over 30 cm, 0 holds, a toe up by his hips once (11 cm under them), in the ledge climb down. The mend does not touch that climb.

## Cost
Walks with the drawn hips moving over 20 cm in one frame: seed 1, 0 before and 2 after; seed 2, 2 before and 9 after. The fault is old: the play branch does it where he already slides (seed 2, way 7). The mend sends him down more such slopes on his feet. Part of the difference is my test: it stopped a held walk after 3.5 s, so the play branch did not slide as far. The jumps are 38 to 42 cm (seed 1: 39 and 40). His body is drawn up to 30 cm over his place while he slides, that is the clamp in `MixBody.cs`, and it goes back at once when he is off the ground for 0.1 s; the slide's own step in that frame comes on top.

He goes further down. While he holds W down a bank with bare hands he can no longer catch it: only letting go of W, or turning the key off the downhill way, lets the climb take hold (by reading the code, not run).

| Seed 2, height lost, m (walk / run) | Play branch | Mend |
|---|---|---|
| way 2 | 3.3 / 3.2 | 8.3 / 10.2 |
| way 3 | 2.7 / 2.8 | 5.8 / 5.8 |
| way 5 | 4.5 / 4.5 | 8.6 / 10.3 |
| way 6 | 2.4 / 2.4 | 7.6 / 7.7 |
| way 8 | 2.4 / 2.5 | 6.1 / 6.5 |
| way 9 | 4.0 / 4.1 | 6.5 / 6.1 |

Ways 4 and 7 are the same on both (2.7 and about 6.3 m). Way 1 goes up. On the play branch the held walks were stopped by my test after about 3.5 s, so those figures are where the climb had him then, not where he would have ended.

It can hurt him. Of 38 walks with the mend two runs cost health on seed 2: 11 (way 3), and at least 4 (way 6). My test keeps his health at 85 or more, so losses after way 6 on seed 2 would not show. No walk killed him. The play branch was not measured for this.

Small mend for it, not built: ease that height back over about 0.15 s. It is in `MixBody.cs`, which is not my file.

## River walks (play branch `fa3e69eb4`, no pictures)
Down the middle, both feet of the bank, both banks, and from bank to bank. Seeds 2 and 3 at a walk and with Shift. Seed 1 at a walk, then the director's own logged route.

| | Climb holds | A leg over 30 cm in a frame | Most a knee was over his hips |
|---|---|---|---|
| Seed 1, six river lines | 0 | 0 | 8 cm under |
| Seed 1, the director's route, first part | 3 | 0 | 4 cm over |
| Seed 2 | 0 | 0 | 1 cm over |
| Seed 3 | 0 | 0 | 11 cm over |

- The knee: seed 3 (-10.2, 14.8, -155.0) on 30 degree snow, with Shift. Seed 2 (-52.5, -27.9, -115.8). On the director's route by the crash, over his hips three times between (4.7, -141.2) and (4.0, -145.4), 24 to 30 degrees. He goes 0.8 to 1.3 m/s there. The leg does not jump: 2 to 3 cm in that frame. Still: not made.
- Cause, by reading: `MixBody.cs:957` lifts a foot by the height of the ground under it, 35 cm at most, on top of the step the clip already makes. In the high cases it was at 34 to 35 cm.
- The three holds on his route: (19.7, -120.9) the crash bank, (1.6, -126.2) and (-10.1, -139.4).
- The route did not finish. My test stopped by its own fault after 927 s of the first walk, when he was put at the next point (45 m/s in one frame, 48 cm of toe: the test, not the game). Shift and Space on that route were not walked.
- He was stopped with W held 16 times on that route; the log names them.

## Seen, not mended
- Stops with W held 4 s, on his feet (x, height, z), seed 1: (131.3, 13.1, -54.9) on the way out, walking and running; river bank foot, right side: (230.9, 26.8, 189.5), (257.9, 22.4, 160.2), (267.7, 20.1, 143.1).
- After he lets go with Left Ctrl he stays crouched. Seen in the log on seed 2; the cause is not traced.

## Not proved
- The rest of the director's logged route, see "River walks".
- The gear with this mend on this base. The night, death and raid gates.
- The rock stills.

Logs: `runs/`.
