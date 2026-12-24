# AXE-MIX-1: the axe cuts on Mixamo clips (Coder 5)

State: the mechanism is done and passes its test. The clips in it are a stand-in. Not for the director yet.

## Weak points first

1. The clips are one-handed. The Lead's order says both hands on the axe. The only Mixamo axe pack on disk (Melee Axe Pack) is one-handed. The two-handed pack (Great Sword Pack, free) needs the director's sign-in at mixamo.com. Until then his left hand is not on the handle.
2. In the sideways clip his left foot steps 29 cm forward and back in every swing. The order says feet planted. The two-handed clips must be checked for this too.
3. The sideways blow lands low on the trunk, about shin height. That is where the game's own cut point is; the clip was not made for it.
4. The old Loop gate's swing lines (LoopScene/Editor/LoopGate.cs) got a clip case, but that gate was not run.
5. Two older gates were run as a cross-check and both are red. The first night gate (sleeper): one red line, the rifle 18 degrees off while walking, which is the fault fixed on survival/turn-aim-1 and not yet in this branch. The playground gate (padcarry): one red line, "the wind switch: 1.2 -> on 7.2 -> off 1.2 m/s"; its axe lines (the split in 3 strikes) are green. I did not run that gate on the branch's start, so I cannot say the wind line was red before my change.
6. The test plants its own tree 160 m from the wake spot, because the crash keeps its own ground free of trees he can fell.

## What changed

- The swing's clock, the hit frame and the damage are untouched (Dig2Rig, WoodAxe). The test counts: the tree fell at its own 6 blows, blow to blow 1.53 s for a 1.50 s swing.
- Each frame Loop/LoopSwing.cs tells the body which moment of the clip to show: wind-up, strike and way back of the clock are laid on three stretches of the clip. So the frame of the hit always shows the clip's hit.
- Anim/Mix/MixBodyChop.cs and four new layers in Mannequin_v03.controller: the cut on the upper body, on all of him (off while he walks), and two seam layers that fade the last swing's end pose out over 0.25 s, so held chopping has no jump.
- Loop/LoopGrip.cs: from the strike on, the axe keeps the point it was going for. Before, the blow that felled the tree lost its target in the hit frame and the hand sat 19 cm higher than in the other blows.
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

The old fault (he stood up straight in the fourth blow) is not there: all blows show the same pose.

## Films (not in git)

reports/anim/axe-mix-1/films/: axe_sideways_side, axe_sideways_play, axe_overhead_side, axe_overhead_play (each "_onehand_scaffold.mp4", game speed, first blow to the fall or the cut).
Stills here: one swing of each cut from the side, and blows 1 and 4 of each.
