# AXE-MIX-1: the axe cuts on Mixamo clips, both hands (Coder 5)

State: both cuts are on two-handed Mixamo clips and pass the test. The Lead watches the films before the director does.

## Weak points first

0. NEW, the biggest: the axe does not reach wood the game lets him cut. The game counts a blow on a tree up to 2.6 m and a log up to 2.4 m from his chest (WoodAxe.cs:32). His arms and the axe reach about 1.4 m. The Checker asked for the same test from further away. The damage counted every time; the head was short:

| he stands | sideways: head to the wood | overhead: head to the wood |
|---|---|---|
| 1.34 m / 1.04 m (the main run) | 0 cm | 0 to 5 cm |
| 1.58 m | 6 to 10 cm | 21 to 22 cm |
| 2.07 m | 56 to 58 cm | 67 to 71 cm |
| 2.55 m | 100 cm | 103 cm |

   So from about 1.5 m on he chops the air and the tree still falls. The reach numbers are the director's, and a step toward the wood is a design choice; I changed neither. Lines: axe_world_gate_lines_at_1.5m_red.txt, 2.0m, 2.5m (all three GATE FAILED on this one line per cut). I did not measure the old script swing at these distances.
0b. NEW: after each sideways hit the clip's follow-through swept the axe head through the trunk at chest height (the Checker saw it, frames 76 to 80). Mended: the axe now comes back the way it went in (the sideways clip's end is set before its hit). New gate line: 0 frames with the head inside the trunk away from the hit. In the side film the head still passes close to the trunk's edge on the way up. I did not prove the new line would have caught the old sweep.
1. At the hit the arms are mostly mine, not the clip's. The clips are sword and heavy-weapon swings, not wood cuts, so their hit does not end on our wood. From the strike on, both arms carry the hands to bring the axe head onto the aimed wood: 29 to 34 cm in the sideways cut, 79 to 92 cm in the overhead cut. The wind-up and the body are the clip's. In the overhead side stills the arms are folded, with the end of the handle at his neck (the Checker; my first wording, "stretched far forward", was wrong).
2. "Palm to handle 0.0 cm" and "hand turned 0 deg" are zero by how it is built, not by luck. The handle is laid through his two wrists, and the hands are never turned. So those two gate lines can no longer fail on a two-handed clip. They still guard the one-handed path.
3. The handle runs through the wrists, not the palms. The body has no finger bones, so the palm's place is not known. Seen close, the handle sits in the wrist, about 8 cm from where a palm would be. Not measured.
4. "Hand bent off the forearm" is not measured on two hands (the line prints -1). Same cause: no finger bones.
5. Feet. Sideways: left foot moves in a box of 5 x 4 cm, right 6 x 3 cm. Overhead: left 15 x 7 cm, right 27 x 9 cm. The overhead clip takes a small step with the right foot in every swing. The order says feet planted. The 29 cm left step of the stand-in is gone.
6. The sideways clip is a diagonal cut from over the right shoulder down to the left, not a flat sideways cut. A flat two-handed clip played on our body put the axe 128 cm from the tree, because its swing lives in a 1 m lunge. The blow meets the trunk about 57 cm up.
7. The way back is played fast. The clock gives 0.45 s to the return, and the clips' returns are 0.33 s (sideways) and 1.2 s (overhead) long.
8. The overhead film from the play view shows him leaning far over the log (chest 43 deg), close to it.
9. The films carry no words on them (my film tool cannot draw text). The test placed the tree, the lying trunk and the axe; see point 14.
10. Two changes reach beyond the axe. Both are in the body (Anim/Mix), and both act only while a chop clip plays.
   - MixBodyRifle.cs: the "arms hang by his sides" pose for a rifle kept on the back is now off during a chop. It was laid over the chop clip at full weight, so the clip's arms never showed, in the stand-in round too. Measured: wrists 0.66 m apart under the grip where the clip has them 0.25 m apart.
   - MixBody.cs: during a chop the hips turn to the wood (the walker's facing), and the torso does not bend to the view. Before, the hips followed the view only loosely: 57 deg off the wood in the overhead cut, so the clip swung past it.
11. The 116 degree hand turn in the fourth overhead blow. It is gone: the turn is 0 in all ten blows. The cause, as far as I found it: the old grip guessed the handle's line from the forearm, because the body has no finger bones. Why the fourth blow alone differed from the first three is still not known; I did not chase it once the guess was removed.
12. The old Loop gate was run once after the change. Its swing lines are green on the old script swing (that scene's body has no clips). The gate as a whole is red with the same 11 red lines as before this work, none about the swing. Lines: loop_gate_swing_and_red_lines.txt. This run ended without a verdict line after 1515 s; I read the red lines from its log.
13. The first night gate (sleeper) is red on this branch with one line: the rifle 18 degrees off while walking. That is the fault fixed on survival/turn-aim-1, which is not in this branch. It was red with the same number before this round. The playground gate (padcarry) is green.
14. What the test placed, not the world: the tree (20 cm, 6 m, planted 160 m from the wake spot), the lying trunk (20 cm, 3 m), the axe in his bar, and him put 6 m from the tree.
15. Not proved: cutting while he walks (MixBody now turns his hips to the wood in every chop, also when he walks), slow frames, the cuts on a slope, the cuts with the rifle in his hands, a tree thicker than 20 cm, and how it looks to the director.

## The clips

- Sideways: Mixamo "Great Sword Slash" from the Great Sword Pack, 1.3 s. Used: 0.40 s start, 0.53 s wound back, 0.67 s hit, 1.00 s end. Whole body from the clip.
- Overhead: Mixamo "Heavy Weapon Swing", 5.2 s. Used: 1.87 s start, 2.45 s top, 2.73 s hit, 3.93 s end.
- Both free. Nothing was changed on the account.

## What changed in this round

- Loop/LoopGrip.cs: on a two-handed clip the axe lies through the clip's two wrists (left at the butt, right nearer the head). The hands are not turned. From the strike on, both arms carry the hands by what the head lacks to the aimed wood. The one-handed path is unchanged and still runs for bodies or clips without it.
- Loop/LoopSwing.cs: the eight clip times; a switch for whether the sideways cut takes its legs from the clip (it does).
- Anim/Mix/MixBodyRifle.cs and MixBody.cs: see weak point 10.
- Anim/Mix/Editor/MixImport.cs: a tool that writes each chop clip's bones to a text file, used to pick the clips.
- Loop/Editor/AxeWorldGate.cs: new lines for the hand's turn from blow to blow (the Checker asked), the left hand on the handle, and how far the arms carried the hands.
- The swing's clock, the hit frame and the damage are untouched (Dig2Rig, WoodAxe).

## The test (Loop/Editor/AxeWorldGate.cs, crash world, real mouse held)

GATE PASSED, 0 errors (axe_world_gate_lines.txt). Batch compile clean.

| | sideways, standing tree | overhead, lying wood |
|---|---|---|
| blows | 6, the tree fell at its own 6 | 4, one round off |
| blow to blow | 1.50 s, furthest off 0.03 s | 1.50 s, furthest off 0.03 s |
| every blow the right clip, hit frame on the clip's hit | 6 of 6 | 4 of 4 |
| hips from blow to blow | within 0.0 cm | within 0.0 cm |
| one swing into the next, hand / hips in that frame | 1 cm / 0.8 cm | 0 cm / 0.4 cm |
| axe head to the aimed wood at the hit | 0 cm in 6 of 6 | 0 to 5 cm in 4 of 4 |
| the grip's turn of his right hand | 0 deg (by build) | 0 deg (by build) |
| arms carried the hands | 29 to 34 cm | 79 to 92 cm |
| wrists apart at the hit (new line, limit 40; 66 before) | at most 18 cm | at most 25 cm |
| hips off the wood at the hit (new line, limit 15; 57 before) | 0 deg | 0 deg |
| head inside the trunk away from the hit (new line) | 0 frames | not measured |

## Stills and films

- Every still has written on it what the test placed.
- Stills of every hit, side view and play view: reports/anim/axe-mix-1/*_blow_N_{side,play}.jpg (from this run, two-handed).
- Films, at game speed, not in git: reports/anim/axe-mix-1/films/axe_sideways_side_twohand.mp4, axe_sideways_play_twohand.mp4, axe_overhead_side_twohand.mp4, axe_overhead_play_twohand.mp4. The sideways film runs from the first blow to the sixth, the blow that fells the tree.
- The older films named "onehand_scaffold" show the stand-in.
