# AXE-MIX-1: the axe cuts on Mixamo clips, both hands (Coder 5)

State: both cuts are on two-handed Mixamo clips and pass the test. The Lead watches the films before the director does.

## Weak points first

0. The reach, by the Lead's ruling of 12-25 ("a blow counts only where the head lands within 10 cm of the wood"; no arm stretching, no step-in). Changed in FireScene/WoodAxe.cs:

| | old | new | how it is measured |
|---|---|---|---|
| standing tree (`treeReach`) | 2.6 m | 1.5 m | flat, his chest to the tree's middle |
| lying wood (`pieceReach`) | 2.4 m | 1.3 m | his chest (1.2 m up) to the bark |

   Where the head lands, measured on the old reach with a 20 cm tree and a 20 cm log (axe_reach_sweep_old_reach.txt, 12 runs):

| he stands (tree / log) | sideways: head to the wood | overhead: head to the wood (chest to bark) |
|---|---|---|
| 0.67 / 0.68 m | 44 cm | 0 cm (1.05 m) |
| 0.85 / 0.81 m | 37 cm | 0 cm (1.14 m) |
| 0.97 / 0.90 m | 27 cm | 0 cm (1.20 m) |
| 1.04 / 1.02 m | 18 cm | 3 cm (1.28 m) |
| 1.10 / 1.08 m | 8 cm | 10 cm (1.33 m) |
| 1.16 / 1.08 m | 0 cm | 11 cm (1.33 m) |
| 1.28 / 1.21 m | 0 cm | 23 cm (1.43 m) |
| 1.34 / 1.28 m | 0 cm | 28 cm (1.48 m) |
| 1.46 / 1.46 m | 0 cm | 19 cm (1.64 m) |
| 1.58 / 1.58 m | 10 cm | 22 cm (1.74 m) |
| 1.64 / 1.65 m | 23 cm | 27 cm (1.79 m) |
| 1.76 / 1.77 m | 41 cm | 39 cm (1.90 m) |

   Weak points of this change:
   - **Too near, the sideways cut still misses, and I did not mend it.** Nearer than about 1.05 m from the tree's middle the head swings past the trunk: 18 cm off at 1.04 m, 44 cm at 0.67 m. The blow still counts there. A near limit or a step back is not in the ruling, so it is not built. It needs the Lead's word.
   - **He still swings the axe in the air from outside the reach.** Nothing is cut and the prompt is gone, but the swing itself plays (the dig rig starts it, Dig2Rig.cs, not my file; the same swing opens ice). The gate prints this as a fact: "he swings in the air all the same: True". The ruling says "he does nothing".
   - The tree's number is to its middle and was measured on a 20 cm tree only. On a thicker tree the bark is nearer, so 1.5 m to the middle should still land, but that is not measured. A thinner tree at 1.5 m is not measured either.
   - The log's number 1.3 m sits between a measured 3 cm (1.28 m) and a measured 10 cm (1.33 m). Its real edge is not measured more finely.
   - The overhead numbers do not rise evenly with distance (28 cm at 1.28 m, 19 cm at 1.46 m). I do not know why.
   - Three ways to count a blow went past the old reach and are now inside it: the tree under the crosshair (was a fixed 2.6 m to the hit point), a tree near the hit point, and the lying piece under the crosshair. Other callers of these are not searched beyond the gates run here. Coder 3's probe calls `axe.Hit(p.Mid)` directly (CwProbe.cs 792 and 878); if he stands more than 1.3 m from that piece it will now return false. Not run.
   - The playground gate (padcarry) stood 1.2 m to the side of the log's end, outside the new reach, and went red on the split. I moved its stand to 0.7 m (Loop/Editor/BuildPlayTools.cs, one line). It is not my file.
   - The films are from before the reach change (he stood 1.34 m and 1.04 m; the gate now stands him 1.16 m and 0.91 m). Not remade. The 20 stills are also from that run.
   - The three further-distance gate files are gone. In their place the gate has two new lines: from just outside the reach (1.58 m from the tree, chest 1.53 m from the log's bark) there is no prompt and 3 s of the cut held count 0 blows. Both green.
   The Checker's notes on eb1073323 (check 462cafeb2):
   - **Too near on thicker trees (the Checker's sum, not a run):** the table is for a 20 cm tree. The night scene's dead trees are 24 to 40 cm and wood is drawn at twice its number. Counted from the drawn bark, a 40 cm tree would be missed nearer than about 1.3 m from its middle. The near limit is with the Lead; nothing is built for it.
   - **Outside the reach the game still speaks.** While he aims at a tree out of reach (up to 4 m) and presses the cut, the game says "the axe bites only wood: aim at a tree, a trunk or a round" with the refusal sound (Dig2Rig.cs:433, LoopRig.cs:57, LoopSfx.cs). The gate's "no prompt" reads only the axe's label, not this line. The red padcarry run printed those words.
   - Coder 3's probe: the two direct calls (cw16 and cw17, now CwProbe.cs 796 and 882) will be out of reach on level floor, about 1.39 m and 1.56 m from his chest against 1.3. They only print facts, so they will not go red. CwProbe.cs:1248 (cw19) also calls the axe, on a tree from 1.3 m; it should still work. None of the three was run.
   - The gate line "the head stays out of the trunk" uses a 10 cm radius. The tree is drawn with 20 cm. So that line is weaker than it reads.
   - The axe gate on the squashed commit 840285b61: green, lines in axe_world_gate_lines_on_squashed_840285b61.txt. The squashed commit is not the same tree as eb1073323 (the bases differ); the change itself is the same.
0b. NEW: after each sideways hit the clip's follow-through swept the axe head through the trunk at chest height (the Checker saw it, frames 76 to 80). Mended: the axe now comes back the way it went in (the sideways clip's end is set before its hit). New gate line: 0 frames with the head inside the trunk away from the hit. In the side film the head still passes close to the trunk's edge on the way up. I did not prove the new line would have caught the old sweep.
1. At the hit the arms are mostly mine, not the clip's. The clips are sword and heavy-weapon swings, not wood cuts, so their hit does not end on our wood. From the strike on, both arms carry the hands to bring the axe head onto the aimed wood: 51 to 53 cm in the sideways cut, 68 to 89 cm in the overhead cut (the last run, at the new stand; 35 to 36 and 79 to 92 in the run before the reach change). The wind-up and the body are the clip's. In the overhead side stills the arms are folded, with the end of the handle at his neck (the Checker; my first wording, "stretched far forward", was wrong).
2. "Palm to handle 0.0 cm" and "hand turned 0 deg" are zero by how it is built, not by luck. The handle is laid through his two wrists, and the hands are never turned. So those two gate lines can no longer fail on a two-handed clip. They still guard the one-handed path.
3. The handle runs through the wrists, not the palms. The body has no finger bones, so the palm's place is not known. Seen close, the handle sits in the wrist, about 8 cm from where a palm would be. Not measured.
4. "Hand bent off the forearm" is not measured on two hands (the line prints -1). Same cause: no finger bones.
5. Feet. Sideways: left foot moves in a box of 5 x 4 cm, right 6 x 3 cm. Overhead: left 32 x 32 cm, right 34 x 31 cm in the last run at the new stand (15 x 7 and 27 x 9 in the run before the reach change; I have not found why the box grew, his body faces up to 6 deg off the wood there now). The overhead clip takes a small step with the right foot in every swing. The order says feet planted. The 29 cm left step of the stand-in is gone.
6. The sideways clip is a diagonal cut from over the right shoulder down to the left, not a flat sideways cut. A flat two-handed clip played on our body put the axe 128 cm from the tree, because its swing lives in a 1 m lunge. The blow meets the trunk about 57 cm up.
7. The way back is played fast. The clock gives 0.45 s to the return, and the clips' returns are 0.33 s (sideways) and 1.2 s (overhead) long.
8. The overhead film from the play view shows him leaning far over the log (chest 43 deg), close to it.
9. The films carry no words on them (my film tool cannot draw text). The test placed the tree, the lying trunk and the axe; see point 14.
10. Two changes reach beyond the axe. Both are in the body (Anim/Mix), and both act only while a chop clip plays.
   - MixBodyRifle.cs: the "arms hang by his sides" pose for a rifle kept on the back is now off during a chop. It was laid over the chop clip at full weight, so the clip's arms never showed, in the stand-in round too. Measured: wrists 0.66 m apart under the grip where the clip has them 0.25 m apart.
   - MixBody.cs: during a chop the hips turn to the wood (the walker's facing), and the torso does not bend to the view. Before, the hips followed the view only loosely: 57 deg off the wood in the overhead cut, so the clip swung past it.
11. The 116 degree hand turn in the fourth overhead blow. It is gone: the turn is 0 in all ten blows. The cause, as far as I found it: the old grip guessed the handle's line from the forearm, because the body has no finger bones. Why the fourth blow alone differed from the first three is still not known; I did not chase it once the guess was removed.
12. The other gates, run again on this commit's code (the Checker's notes 2 and 6):
   - Playground gate (padcarry): green (padcarry_gate_lines_new_reach_green.txt). It took three runs: red on the split before I moved its stand, then red on the wind line only (that line was red once before this work too and is not about the axe), then green. The two red runs: padcarry_gate_lines_new_reach_two_red_runs.txt.
   - First night gate (sleeper): red with one line, the rifle 18 degrees off while walking, the same number as before this work. That fault is fixed on survival/turn-aim-1, which is not in this branch. Lines: sleeper_gate_lines_new_reach_red_rifle_line.txt. The sleeper file that was in git before came from the one-handed round (ff6c51d4b); it is replaced by this run's.
   - Old Loop gate: run twice, red both times, and **its axe swing line was not measured in either run**: the editor had no focus (unfocused 496 of 496 and 80 of 80 frames; the fist line shows the same), so the held mouse never reached the game. In the run before the reach change it was green (4 contacts, the tree fell). So the old Loop gate does not prove the new reach. Its other red lines are the ones from before this work. Lines: loop_gate_swing_and_red_lines_new_reach.txt.
14. What the test placed, not the world: the tree (20 cm, 6 m, planted 160 m from the wake spot), the lying trunk (20 cm, 3 m), the axe in his bar, and him put 6 m from the tree.
15. Not proved: cutting while he walks (MixBody now turns his hips to the wood in every chop, also when he walks), slow frames, the cuts on a slope, the cuts with the rifle in his hands, a tree thicker than 20 cm, and how it looks to the director.

## The clips

- Sideways: Mixamo "Great Sword Slash" from the Great Sword Pack, 1.3 s. Used: 0.40 s start, 0.53 s wound back, 0.67 s hit, 0.58 s end (the axe comes back the way it went in; 1.00 s before that mend). Whole body from the clip.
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
| hips from blow to blow | within 0.0 cm | within 1.0 cm |
| one swing into the next, hand / hips in that frame | 1 cm / 0.8 cm | 0 cm / 0.4 cm |
| axe head to the aimed wood at the hit | 0 cm in 6 of 6 | 0 cm in 4 of 4 |
| he stands | 1.16 m from the tree's middle | 0.91 m from the log's middle (chest 1.21 m from the bark) |
| from just outside the reach (new lines) | no prompt, 0 blows counted | no prompt, 0 blows counted |
| the grip's turn of his right hand | 0 deg (by build) | 0 deg (by build) |
| arms carried the hands | 51 to 53 cm | 68 to 89 cm |
| wrists apart at the hit (new line, limit 40; 66 before) | at most 18 cm | at most 25 cm |
| which way his whole body faces, off the wood, at the hit (new line, limit 15; 57 before). This is NOT the hip bones: my code turns the whole body to the wood in every chop, so the line only shows that turn worked | 0 deg | at most 6 deg |
| head inside the trunk away from the hit (new line) | 0 frames | not measured |

## Stills and films

- Every still has written on it what the test placed.
- Stills of every hit, side view and play view: reports/anim/axe-mix-1/*_blow_N_{side,play}.jpg (from this run, two-handed).
- Films, at game speed, not in git: reports/anim/axe-mix-1/films/axe_sideways_side_twohand.mp4, axe_sideways_play_twohand.mp4, axe_overhead_side_twohand.mp4, axe_overhead_play_twohand.mp4. The sideways film runs from the first blow to the sixth, the blow that fells the tree.
- The older films named "onehand_scaffold" show the stand-in.
