# AXE-MIX-1: the axe cuts on Mixamo clips (Coder 5)

State: the mechanism is done and passes its test. The clips in it are a stand-in. Not for the director yet.

## Weak points first

1. The clips are one-handed. The Lead's order says both hands on the axe. The only Mixamo axe pack on disk (Melee Axe Pack) is one-handed. The two-handed pack (Great Sword Pack, free) needs the director's sign-in at mixamo.com. Until then his left hand is not on the handle. This must be gone in the final clips.
2. In the sideways clip his left foot steps 29 cm forward and back in every swing. The order says feet planted. This must be gone in the final clips.
3. The axe head missed the wood in the first hand-in (the Checker found it in the overhead stills). Measured: 44 cm off in the sideways hit, 57 cm in the overhead hit. Mended in 85d39b9a9: 0 cm in all ten blows. The gate now reads it (limit 10 cm, the grip gate's own). How: in the strike the hand turns the handle onto the aimed point and the arm carries the fist the rest of the way. So at the hit the wrist and elbow are no longer the clip's own; the stills show the result.
3b. The price of that mend, measured at each hit after the step (the Checker asked). Sideways: the grip turns his hand 66 to 67 degrees from the clip's pose in all six blows. Overhead: 84 degrees in blows 1 to 3, and 116 degrees in blow 4 only, the blow that cuts the log through. Head, palm, hips, chest and reach are the same in all four, so one blow has a different hand and the gate does not see it ("stands the same in every blow" reads only hips and chest). The cause is not known. My guess, not checked: the round comes off in that frame, so the steps before mine (the shoulder's steering and the wrist's lay) run on a different target state and my step makes up the difference. To find in the round with the two-handed clips, with a gate line on the hand's turn from blow to blow.
The hand is bent 11 to 16 degrees off the forearm's line after the step. From that I work out, not measure, that most of the turn is twist about the forearm, more than a wrist can do: the bend in the clip before my step is not in the log. The stills do not show a broken wrist at this size, but it is not a real pose. It must be judged again with the two-handed clips. Palm to handle after the step: 0.9 cm in every blow.
4. The sideways blow meets the trunk at about knee height (my first page said shin height; that was wrong).
5. The old Loop gate (LoopScene/Editor/LoopGate.cs) was run once after the change. Its swing lines are green, on the old script swing: that scene's body has no clips, so my clip case in SwingCheck was not exercised there. The gate as a whole is red with 11 red lines, none about the swing (fog, the twig and stick on the snow top, the soft rim, the lying tree catching fire, cobbles, hands only, and a timeout after 25 min). I did not run it on the branch's start, so I cannot say which of those are older. Lines: loop_gate_swing_and_red_lines.txt.
6. The first night gate (sleeper) is red on this branch with one line: the rifle 18 degrees off while walking. That is the fault fixed on survival/turn-aim-1, which is not in this branch. Lines: sleeper_gate_lines_red_rifle_line.txt.
7. The playground gate (padcarry) was red once and green once on the same code. The red line was "the wind switch: 1.2 -> on 7.2 -> off 1.2 m/s" (first run); the second run passed with no change to anything it reads. So the wind line is not steady; I did not run it on the branch's start. Its axe lines (the split in 3 strikes) were green both times. Both runs' lines are here.
8. What the test placed, not the world: the tree (20 cm, 6 m, planted 160 m from the wake spot, because the crash keeps its own ground free of trees he can fell), the lying trunk (20 cm, 3 m), the axe in his bar, and him put 6 m from the tree. The stills and films show these.
9. Every still and film here shows the stand-in clips, not the final ones; each still has that written on it, with what the test placed. The films do not: only their file names say "onehand_scaffold" (my film tool cannot draw text), and they are from the run before the last one (same pose numbers).

## What changed

- The swing's clock, the hit frame and the damage are untouched (Dig2Rig, WoodAxe). The test counts: the tree fell at its own 6 blows, blow to blow 1.53 s for a 1.50 s swing.
- Each frame Loop/LoopSwing.cs tells the body which moment of the clip to show: wind-up, strike and way back of the clock are laid on three stretches of the clip. So the frame of the hit always shows the clip's hit.
- Anim/Mix/MixBodyChop.cs and four new layers in Mannequin_v03.controller: the cut on the upper body, on all of him (off while he walks), and two seam layers that fade the last swing's end pose out over 0.25 s, so held chopping has no jump.
- Loop/LoopGrip.cs: on a clip, in the strike, the hand turns the handle onto the aimed point and the arm carries the fist there (see weak point 3). Also: from the strike on, the axe keeps the point it was going for. Before, the blow that felled the tree lost its target in the hit frame and the hand sat 19 cm higher than in the other blows.
- Bodies without the clips keep the old script swing (Coder 2's smoothed one).
- The clip times are fields on LoopSwing (sideClip, overClip): swapping clips means two files and eight numbers.

## The test (Loop/Editor/AxeWorldGate.cs, crash world, real mouse held)

GATE PASSED, 0 errors (axe_world_gate_lines.txt).

| | sideways, standing tree | overhead, lying wood |
|---|---|---|
| blows | 6, the tree fell | 4, one round off |
| every blow a clip, hit frame on the clip's hit | 6 of 6 | 4 of 4 |
| hips from blow to blow | within 0.0 cm | within 0.0 cm |
| chest lean from blow to blow | within 0 deg | within 0 deg |
| one swing into the next, hand / hips in that frame | 0 cm / 0.1 cm | 0 cm / 0.2 cm |
| axe head to the aimed wood at the hit | 0 cm in 6 of 6 | 0 cm in 4 of 4 |

The old fault (he stood up straight in the fourth blow) is not there: all blows show the same pose.

## Films (not in git)

reports/anim/axe-mix-1/films/: axe_sideways_side, axe_sideways_play, axe_overhead_side, axe_overhead_play (each "_onehand_scaffold.mp4", game speed, first blow to the fall or the cut).
Stills here: one swing of each cut from the side, and blows 1 and 4 of each.
