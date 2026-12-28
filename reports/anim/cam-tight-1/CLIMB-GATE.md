# CAM-TIGHT-1: the old climb gate with the mended camera, and the merge answer

Coder 5, 28 Dec. For the Checker and the Lead. Weak points first.

## Weak points

1. **The gate is red with both cameras.** Mended camera: GATE FAILED, 604 red lines. Play camera, same build: GATE FAILED, 587 red lines. Most reds are old climb reds (limbs in the rock, feet out of the picture, the cut tables) and are the same in both runs.
2. **The mended camera adds a small camera jolt when he leaves the wall.** "The camera's step changed by more than 8 cm in a frame": 26 lines mended, 12 play. The 14 new ones are 8.2 to 10.6 cm, all at the moment he is off the wall (on the top or back on the ground). The play camera is 5.0 to 7.6 cm at the same cases. Cases: face 55, face 65 (also W held, also bare hands at 55), block 1.8 m and 2.4 m, built wall 2 and 3 levels, face 85 and 90 "from the top, down, up again", generated land at 95,-69 and 89,-66, top of 60 rock, two jump cases. I have not looked for the cause and have not mended it.
3. **He is out of the picture in four new cases.** Generated land at 99,-72 (77 deg): 0.58 s, play 0.00 s. Face 85 from the top: 0.10 s. Face 90 from the top: 0.03 s. Top of 60 rock: 0.02 s. One case went the other way (55 rock, jump 1.00 m from 1.0 m: play 0.03 s, mended clean). Total "out of the picture" lines: 25 mended, 22 play. The gate's limit is 0.01 s.
4. **The order said -nographics; the gate crashed that way.** The gate draws stills, and without a graphics device `Camera.Render()` crashed Unity (exit 139 after 228 s). I added a guard in `FreeClimbGate.Shot()`: without a graphics device the still is blank and the counts run as ever. So these two runs have no pictures. The numbers do not need pictures.
5. **One run each.** I cannot say how much of the difference is run-to-run noise. The cut tables differ by hundredths of a second between the two runs, in both directions.
6. **The old record cannot be used as a baseline.** The 26 Dec file (584 lines) is from an older build and ended by timeout. That is why I ran the play camera too (a new switch, `-climbCamPlay`, three switches off as in the probes). It is a second run the order did not name.
7. **The build stamp in both files says bfbe1017c.** The runs had two uncommitted edits on top: the tooltip and the gate's guard and switch. They are in this commit.
8. **The merge was checked as text only.** No compile of the merged tree was run.

## The overhang, ridge and spire part

| case | mended | play |
|---|---|---|
| overhang: up to the sign, down | feet out 0.00 s (clean); 2 old reds left | feet out 0.15 s (red); 3 reds |
| ridge 60, both ways | feet out 1.90 s and 1.90 s | 1.88 s and 1.90 s |
| spire | feet out 0.18 s | 0.18 s |

## Counts (red lines by kind)

| kind | mended | play |
|---|---|---|
| all red lines | 604 | 587 |
| the camera's step changed (> 8 cm) | 26 | 12 |
| out of the picture (> 0.01 s) | 25 | 22 |
| not the whole body in the picture | 101 | 101 |
| "after the climb worse than a bare-hands let-go" (camera) | 86 | 86 |

## View A is the default

`roomSlotDownMaxDeg` is 15 in the code (view A). Nothing in the play path sets it. View B is reached only by the probe's `-cwClip roomSlotDownMaxDeg=-1`. The tooltip now says so. 1.0 m stays a stand-in.

## Merge into the play branch

`git merge-tree` of this branch against `origin/survival/sleeper-1` at `e33d8f9fa` (PLAY-FIX-3, 28 Dec 00:32): clean, no clash. The merge base is `2325412b8`. The play branch has not changed `FollowCameraClip.cs` or `FreeClimbGate.cs` since then. No file of `MixBody.cs` is touched by this branch's camera work.

## Records

- `climb_gate_mended_nographics.txt`, `climb_gate_play_nographics.txt` (this folder): the two whole gate files.
- Runs: batch, -nographics, compile clean (0 errors) before each; queued behind the other coders' runs (waited 1100 s and 260 s). Mended 1935 s, play 2082 s, exceptions 0 in both.
