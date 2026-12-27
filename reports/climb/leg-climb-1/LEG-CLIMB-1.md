# LEG-CLIMB-1: the leg on the river walk

Play branch code `fa3e69eb4`. Mend `survival/leg-climb-1`. Empty hands, no climbing gear, batch, 60 frames a second.

## Red and open first
- Today's play branch does not repeat the full fault. My earlier test saw a leg up by his hips 4 times on the build the director played (`4a89f59e5`, most 36 cm in a frame). The same test gives 0 on `fa3e69eb4`. The odd climb on the bank is still there.
- That this is what the director saw is my reading. He has not been shown the stills.
- The mend has a cost: on banks of 60 degrees and more he now slides down on his feet, and his drawn body drops 30 cm in one frame. See "Cost".
- The mend does nothing at Coder 4's seed 2 place. He climbs up there, not down.
- The long river walks are not finished: see "Not proved".

## Stills
Every second frame. Side view over play view. Red border: over 15 cm against the hips, 20 cm of hips, or 20 cm of the walker, in one frame.
1. `stills/1_crash_bank_play_branch.jpg`: seed 1, the bank by the crash, W only. He turns round, goes on hands and feet, one knee near his hip, one shin under the snow, then stands up again.
2. `stills/2_crash_bank_with_the_mend.jpg`: the same walk with the mend. He walks down.
3. `stills/3_seed2_coder4_place_play_branch.jpg`: Coder 4's place, seed 2.
4. `stills/4_seed2_steep_run_with_the_mend_body_drop.jpg`: the cost, seed 2, running.

## Causes
| What | File and line (`fa3e69eb4`) | Is it drawn? |
|---|---|---|
| He takes hold of a bank he walks down | `FreeClimber.cs:241`, by `Under` in `FreeClimberSlope.cs:235`, or `Brink` | Yes. This is the odd leg |
| His place jumps 41 to 49 cm when the climb ends | `FreeClimber.cs:309` "walks on", into `Stand`, line 428 | No: hips 5 cm at most, a leg joint 11 cm at most over the walk |
| His body drops 30 cm in one frame on a steep slide | `MixBody.cs`, end of the height part: `if (!OnGround \|\| busy) smoothY = wy;` | Yes |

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
- Edge gate, seed 1: 3 red lines on the play branch, 2 with the mend. The line that went green: "W alone over 6 drops, he takes the slope from its top 6 times (never wanted)". The two left are Space at the top of a slope, red on both (bare hands 2 jumps of 6 presses before, 9 of 12 after; gear 3 of 6 on both).
- Edge gate, seeds 2 and 3: red on both builds alike, with 0 presses. It found no place to test there, so it proves nothing on those seeds.
- Seed 3 river ledge walk with the mend: 0 frames over 30 cm, 0 holds, a toe up by his hips once (11 cm under them), in the ledge climb down. The mend does not touch that climb.

## Cost
Walks with the drawn hips moving over 20 cm in one frame: seed 1, 0 before and 2 after; seed 2, 2 before and 9 after. The fault is old: the play branch does it where he already slides (seed 2, way 7). The mend sends him down more such slopes on his feet. Part of the difference is my test: it stopped a held walk after 3.5 s, so the play branch did not slide as far. His body is drawn up to 30 cm over his place while he slides, and goes back at once when he is off the ground for 0.1 s.

He also goes further down: seed 2, way 2, running, 10.2 m down where the climb had held him at 3.2 m when my test stopped.

It can hurt him. Of 38 walks with the mend two runs cost health on seed 2: 11 (way 3), and at least 4 (way 6). My test keeps his health at 85 or more, so losses after way 6 on seed 2 would not show. No walk killed him. The play branch was not measured for this.

Small mend for it, not built: ease that height back over about 0.15 s. It is in `MixBody.cs`, which is not my file.

## Seen, not mended
- Stops with W held 4 s, on his feet (x, height, z), seed 1: (131.3, 13.1, -54.9) on the way out, walking and running; river bank foot, right side: (230.9, 26.8, 189.5), (257.9, 22.4, 160.2), (267.7, 20.1, 143.1).
- After he lets go with Left Ctrl he stays crouched. Seen in the log on seed 2; the cause is not traced.

## Not proved
- The director's whole logged walk, the bank crossings, and the river lines on seeds 2 and 3. Seed 1 was stopped part way: out to the river and its middle line, no leg up; it took hold only at the crash bank.
- The gear with this mend on this base. The night, death and raid gates.
- The rock stills.

Logs: `runs/`.
