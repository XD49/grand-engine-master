# STAND-1: he stands still at the hull's mouth with W held

Coder 6, 27 Dec. Game code: HANG-PORT-1's, 7867422a0. Nothing in the game is changed here. Page, logs and test only.

## Weak points first

1. **No mend is built.** The one I propose belongs in `Core/Walker.cs`, which is not my file. I have asked for leave.
2. **The mends were tried on his body alone**, moved by the test at the three stuck spots with the walker off. None has been tried in a walk.
3. **The jam came in 3 of 70 walks in** on snow trodden both ways, all on seed 1. The mouth walks of HANG-PORT-1 had it more often (18 of 100 with the hang mend). I do not know why it differs.
4. **It is shown at one corner only.** Any tight corner of ramp and steel could do it. I have not looked for others.
5. **The 13 stands of seed 2 are not explained by this.** They never came back.
6. **A second kind of stand came once and is not explained** (below).
7. The ways off were tried at three jams, but only the first held him again when he was put back. So the key table rests on one place.
8. I did not try walking on with no key first, so I cannot say how much of "into the hull afterwards" is owed to the key and how much to steering back onto the path.

## What holds him

His body jams in the corner between the snow ramp and the steel: `COL_BERM_Wedge_Nose_Open` under his feet (24 degrees) and `HULL_Nose` beside him (74 to 75 degrees). His body's slope limit is 55.

| | Place 1 | Place 2 | Place 3 |
|---|---|---|---|
| Where | (-19.320, 17.710, -154.098) | (-19.258, 17.748, -153.950) | (-19.260, 17.747, -153.955) |
| Wanted / real speed | 2.86 / 0.00 | 2.76 / 0.00 | 2.76 / 0.00 |
| Sprint asked / allowed | yes / yes | yes / yes | yes / yes |
| Stamina | 21 | 12 | 39 |
| Slope along his way | 1.5 deg | 6.3 deg | 6.3 deg |
| Climb or hang mend at work | no | no | no |
| Way in 1 s with the ramp taken away | 2.45 m | 2.59 m | 2.59 m |
| Way in 1 s with the steel taken away | 2.60 m | 2.60 m | 2.60 m |
| Fastest tried speed that still moved him | 0.6 m/s | 1.6 m/s | 1.6 m/s |

**The step of one frame decides.** At places 2 and 3 he goes when a frame's step is about 3 cm or less, and jams above it. At place 1 the limit is between 1.0 and 1.7 cm. A faster walk or fewer frames a second make the step longer. This fits letting go of Shift freeing him only sometimes.

## The Lead's questions

- **Does wanted speed go to 0 when sprint is asked but not allowed?** Not in the jam. It stays at 2.8 to 2.9 m/s.
- **Open ground:** 0 stands in 81 walks on rises of 19 to 29 degrees, 30 m and more from the hull, sprint held. Seeds 1 and 3 had 12 rises, seed 2 only 3. His stamina ran out in 54 of them; he went on, at about 0.25 to 0.35 m/s on most. So the walker does fall back to walking.
- **The mend's slower walks:** not this stand in small. See HANG-PORT-1.md, the walk times.

## Ways off, at place 1

| Key, 6 s at most | Result |
|---|---|
| S, D, W with a jump, W with the view 45 degrees right | 1 m away after 0.5 to 1.2 s |
| W, W and Shift, A, Ctrl then W, W with the view 45 degrees left | still there |
| W and Shift at 30, 120 and uneven frames a second | still there |

S for half a second, 1 s or 2 s, D for 1 s or A for 1 s, then on along his way: in the hull after 7.7 to 9.1 s, 7 tries of 7, no health lost.

**S is not a sure way off at all three.** At places 2 and 3, S alone left him there after 6 s (0.63 and 0.62 m moved). Only D, a jump with W, and W with the view 45 degrees right took him 1 m off at all three.

**Only place 1 is shown to hold him longer than 1.5 s**, because the test ends the walk there. Put back at places 2 and 3, he walked off with W in 0.5 to 0.7 s.

**A small turn is enough at places 2 and 3:** 5 degrees to the right frees his body (0.00 m straight on, 2.60 m at 5 degrees). At place 1, 30 degrees gives only 0.17 m; 60 degrees gives the full 2.60 m.

## Three mends tried on his body

Each acts only in a frame where he got under a tenth of the way he wanted. Nine ways from -90 to +90 degrees off his look, at 60 and 30 frames a second, 2.6 m/s.

| Mend | Frees him in every way the plain move was stuck in? | Highest it lifted him where the plain move did not rise |
|---|---|---|
| Same way again in 20 mm steps | no | 0.00 m |
| in 10 mm steps | no | 0.00 m |
| **in 5 mm steps** | **yes, all three places, both frame rates, 1 to 3 frames of work** | **0.00 m** |
| Slope limit 75 for that frame | yes | 0.48 m |
| 5 cm up, then on | yes | 0.17 m |

**I propose the 5 mm steps.** The other two free him as well, but they also carry him up the steel a little, which is a new way up. The 5 mm steps did not.

**What it would cost:** pushing against a real wall also counts as a blocked frame, so there it would do 9 small moves a frame at 60 frames a second, 18 at 30. The time that takes is not measured. One count exists: at place 1, 90 degrees left of his look, the 5 mm steps worked in 41 of 60 frames and gained nothing (0.50 m with and without).

**Proof it would need:** the jam red before and green after at these three places; the mouth walks on seed 1; no gain in height against steep faces and walls; nothing passed through; my legs, edge and climb gates; the frame time while pushing at a wall.

## The second kind of stand, once

Walk 18 of the third run, on the way in, at (-20.474, 16.260, -151.719). He was worn out (stamina 0) and came off the wall. With W held his **wanted speed was 0.00**, he was not counted as standing on the ground, and he crept about 5 cm in 1.5 s. My test stopped there, so I do not know how long it lasts. Put back at the place he walked off with every key. It is not the jam, and the 5 mm steps would not touch it.

## The gap rule that is already there

`NoseOff` in `CrashWatchRig.cs` can close a gap between the same two pieces, about 5 m from here. It was switched off because it shut ground inside the nose. I do not propose switching it on.

## Logs

- `runs/stand1_1_in_only_and_open_s1.txt`, `stand1_1_open_s2.txt`, `stand1_1_open_s3.txt`: 48 walks in only (no stand), then open ground.
- `runs/stand1_2_both_ways_s1.txt`: 80 walks out and in, the three jams, every frame, the keys.
- `runs/stand1_3_mends_s1.txt`: the mends at the three places, then 60 walks with the one other stand.
- `test/LegStand.cs.txt`: the test as last run. The first two runs used earlier versions of it.
