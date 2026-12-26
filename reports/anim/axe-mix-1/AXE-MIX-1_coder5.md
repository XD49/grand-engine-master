# AXE-MIX-1: the axe cuts on Mixamo clips, both hands (Coder 5)

State: both cuts are on two-handed Mixamo clips and pass the test. The Lead watches the films before the director does.

## Weak points first

### Round 4 (26 December): the enemy beside a far tree, the slide looks behind him, rebased on Coder 3's tip

Branch `survival/axe-mix-1-r3` = `survival/sleeper-1` at `fbb1c412a` + round 3 + this round. Lines: `axe_world_gate_lines.txt` (usual stand, GATE PASSED), `axe_world_gate_lines_near_stand.txt` (asked 0.6 m, GATE PASSED), `gun_bench_gate_lines.txt`.

Weak points of this round first:

1. **In the crash world the axe hurts no enemy at all.** The gun rig is switched off whenever the axe is in his hand (`CrashWatchPatrol`), so its enemy test never runs there. That is older than this job and not mine. So the Checker's bug (an enemy in the arc, the crosshair on a far tree, no swing) could only happen on the gun bench, where the gun rig's own axe frame is live. Whether the axe should hurt enemies in the one world is not decided here.
2. **The mend is proved on the gun bench only.** New step 5d in the gun bench's gate: tree 2.30 m off (reach 1.50), an enemy 1.36 m off in the arc: 1 swing started, 1 taken by the enemy, the press held back in 0 frames, no blow on the tree. With the mend taken out the same step is red: 0 swings, the press held back in 90 frames.
3. **The gun bench's gate is red on four other lines**: no rifle shot heard, the Alt+M ammo line, the Alt+R rush line, and an "index out of range" exception at its end. The same four are red on Coder 3's bare tip without my change, so they are older. None is about the axe. They are for the gun bench's owner.
4. **I changed two lines in `Loop/GunPlay/LoopGun.cs`**, which is not my file: it hands the dig rig one question ("is an enemy in the axe's arc now?"). And `Loop/Editor/GunPlayTools.cs` got step 5d.
5. **The slide's look behind is asked of the rule, not walked.** Three checks call the rule at three places: level ground (0.70 m of 0.7 free), a place where the ground is 79 cm lower 0.6 m behind him (0.30 m free, "an edge"), and 1.0 m in front of a flaming piece of the hull fire (0.40 m free, "a fire"). No cut was made with an edge or a fire at his back.
6. **An edge means the ground's own height.** A drop off a rock, a wreck or a built floor is not seen. Limit: 50 cm lower. He is kept 50 cm from a flame. Embers and hot wood do not stop him. Both numbers are mine.
7. **When the slide is cut short, or a wall stops him, the head misses the wood again and the blow still counts** (the Lead's ruling: the blow counts). Not mended; I see no way to mend it without moving him the other way or refusing the blow.
8. **Padcarry and the sleeper gate are red on Coder 3's tip itself**, the same lines with and without my code (run on the bare tip: `survival/trail-pack-2`). Padcarry: the log's end is not aimed ("EndAimed False") and 3 strikes split nothing; it is green on `18079f1c6` and still red with the hull camera's room rule switched off, and the axe's files are the same on both. So it came in with the tip's newer work, not with the axe or the camera. Sleeper: seven rifle lines (the rifle now lies in the hull and his hands are empty at the start). Both are for Coder 3.
9. **The old Loop gate** (`loop_gate_lines_round4.txt`) ends red on the same lines as on round 3 (hands only, fog, stick on the snow top, the old swing line, soft rim, the catch lines, cobbles, timeout), and one fewer (the twig set down). Nothing new.
10. The 0.7 m cap is the Lead's pick while the director is away (26 December). It is the director's number to change: `standBackMaxM` in `Loop/LoopSwing.cs`.

After the Checker's check (main d9f2d9816) and Coder 4's report:

11. **The old Loop gate's axe line is green again, by a change to the gate, not to the game.** It was red since the reach went from 2.6 to 1.5 m: the gate's walk stops up to 0.8 m short of its stand, so he stood up to 1.9 m from the tree and no swing started (he said "too far" every frame). `LoopScene/Editor/LoopGate.cs` now closes in to 1.2 m first and prints where he stands: 1.16 m, 4 contacts, the tree falls, 3 of 3 at the hit pose (`loop_gate_lines_round4.txt`). I did not print the distance in a red run, so "up to 1.9 m" is from reading the walk, not measured. The gate's other reds are as before, less one: the older file also had the thrown stick red and this run does not (the Checker's note on round 4).
12. **At the fire the two runs differ**: 0.40 m free in the usual run, 0.00 m in the near-stand run (the flame search found another spot). Both stop short of the flame.
13. The logs asked for are on the branch now: `bare_tip_padcarry_lines.txt`, `bare_tip_sleeper_lines.txt`, `round4_padcarry_lines.txt`, `round4_sleeper_lines.txt`, `gun_bench_gate_lines_mend_out.txt` (5d red), `bare_tip_gun_bench_gate_lines.txt`. The bare tip's padcarry run has one more red than mine (the wind switch line), in that run only.
14. Coder 3 (26 December): the sleeper gate's rifle reds are because the rifle now lies at the hull's mouth and his hands start empty; the gate must take the rifle first. Not mended here; whose gate that is to mend is the Lead's word.

15. **Padcarry's red is not from Coder 3's tip; point 8 above was wrong in that.** Eight runs with the gate printing its aim at the log's end (`padcarry_end_aim_eight_runs.txt`; pc1 and pc2 are the gate as it is, pc1 on the tip and pc2 on `18079f1c6`; pc3 to pc8 are tries with another stand, not kept):
    - He stands equally far from both ends of the log, and which end the gate takes flips from run to run. "Green on `18079f1c6`" was the luck of two runs.
    - From 0.7 m the gate's own aim helper (`GateInput.LookAt`) spins the view and misses the end at one end, and passes at the other by luck. That is the gate, not his camera.
    - From 1.0 m the aim is right, and on slightly higher ground the axe is silent: 0 swings, the press held back about 58 frames in each 2 s. The log is out of reach there (1.39 m from his chest; reach 1.3 m).
    - **That part is the game, and it is from this job.** The reach to a lying piece is counted from his chest 1.2 m up, so a log on the ground is in reach only up to about 0.8 m from his feet on level ground (my sum from the numbers, not measured). Beyond that, by the quiet rule, holding the mouse does nothing and says nothing.
    - **What the director would see:** to split or cut a log lying on the ground he must stand almost over it. From one full step away the axe does nothing at all, with no word why.
    - I did not change the reach or the quiet rule: the reach is where the head lands (the Lead, 12-25) and the quiet is the Lead's ruling. I found no stand for the gate that works at both ends, so padcarry stays a coin flip. Not mended. (Mended in point 16.)
16. **Padcarry, the Lead's ruling of 26 December: the gate now stands him within the axe's reach and is green at both ends, five runs of five (`padcarry_both_ends_five_runs.txt`; the runs were made on the working tree that became `d10a55f80`, the file now says so).** Only the gate changed (`Loop/Editor/BuildPlayTools.cs`), nothing in the game.
    - **Weak point: at one end the view still sits on the camera's 70 degree limit.** The gate's aim prints "not there after 300 frames (pitch 70.0)" at end B in all three runs. The crosshair is on the log's end all the same (EndAimed True, 16 sticks), but with no room to spare. **So end B could turn red with nothing wrong in the axe** (the Checker's note 4): a little less room for the camera and the crosshair misses the end. At end A it settles at 68.3 degrees.
    - **Weak point: "the wind switch" line was red once more today**, in one run of a try that is not kept (the stand straight beside the end; run pcA, its lines are in `padcarry_red_wind_switch_run.txt`). It is the same line as in point 13 and is not about the axe. Not in the five kept runs.
    - The stand: 0.7 m off the log's side as before, and now 0.9 m in from the end. Chest to bark 1.17 and 1.18 m (reach 1.3 m); the gate prints it. Straight beside the end the aim point is 0.7 m from his feet and the camera would have to look steeper than its limit.
    - The end: it was "the nearer end" with both ends equally far, a coin flip. It is a named end now; `BP_END=B` takes the other one, to prove both.
    - The aim: the gate's helper steered from the camera's own place and spun the view when the point lay inside the circle the camera swings on. The new helper (`AimClose`, in the gate) steers the yaw from where he stands.
    - **The swing that reaches nothing (the Lead's point 2).** With the crosshair on snow, air or a thing that is not wood he does swing, and the game says "the axe bites only wood" with the refusal sound (further down this page, "Outside the reach the game still speaks", and run pc7; corrected, the page said pc6). **With the crosshair on wood that is out of reach the press is silent: no swing, no sound, no word.** That is the quiet rule of 12-25 (`Dig2Rig`, `AxeTooFarHolds`). On a lying log it starts at about 0.87 m from the log's middle line on level ground (reach 1.3 m from a chest 1.2 m up; my sum, and 1.39 m chest to bark was silent in run pc6). **This is the bug to name: the director would hold the mouse on a log one step away and nothing at all would happen.** Not mended here, by the ruling.
    - **The same bug has a second half (the Checker's check, main `134061e55`): the guide shows on a log that is out of reach.** `Loop/LoopWood.cs` lines 201 to 205 fall back to the aimed piece with no reach check. So the split line and the words "strike the end: SPLIT" can show while the press is silent. Run pc6 fits: end aimed True, 0 swings, 58 frames held back. The Lead's ruling of 25 December says the prompt is not there outside the reach. By the scene files this is in the playgrounds only, not in `Survival_Loop` (the Checker's reading; I did not check the scenes). Not mended: the Checker has asked the Lead which ruling holds.
    - Not run again on this change: the other gates. The change touches only this gate's file.

What changed: `LoopScene/Editor/LoopGate.cs` (the gate's stand at the tree), `Dig2/Dig2Rig.cs` (the far-wood rule waits for "nothing else to hit"), `Loop/GunPlay/LoopGun.cs` (answers that), `FireScene/WoodAxe.cs` (`FlameAt`), `Loop/LoopSwing.cs` (`BackFree`, `backDropM`, `backFlameM`), the two gates.

### Round 3: the Lead's three rulings of 12-25 (too near, quiet outside the reach, the overhead feet)

Weak points of this round first:

A. **The slide's cap is 0.7 m, not the "about 0.4 m" of the ruling.** With 0.4 m the first blow from the nearest stand is 34 cm off the wood (40 cm tree, run with the cap set to 0.4). The nearest he can stand is 0.31 to 0.36 m from the drawn bark, and the clip's blow lands 1.0 m from it, so the first swing needs up to 0.69 m. It is one number, `standBackMaxM` in Loop/LoopSwing.cs. The slide runs over the wind-up; how fast that looks is not judged here, and no film was made.
B. **On the 40 cm tree the axe's head is inside the drawn trunk away from the hit: 51 to 57 frames in 24 blows, also from a good stand.** The gate line is red there. I think the sideways arc meets the side of a fat trunk before it reaches the aimed point on the front; that is not proved. On the 20 cm tree it is 0 frames from the usual stand; the two sliding runs in the file show 0 and 2 frames (I wrote "1 to 3" first, from earlier runs not in the file). This line now uses the drawn radius (the Checker's note 5); with the old half radius it read 0.
C. **An enemy beside a far tree: a real bug by the code (the Checker, check 6dd5f3665).** The dig rig asks "wood too far" first (Dig2Rig.cs:406), the axe's test looks 30 m far, and the gun rig's enemy test (LoopGun.cs, not my file) comes only later. So an enemy in the axe's arc with the crosshair past him on a tree within 30 m means no swing at all. Not run, not mended; the Lead has it as open before the merge.
C2. **The slide does not look behind him.** It does not look for an edge, a fire or anything else at his back; the gate ran on one flat spot.
C3. **With something solid behind him the slide stops short** (it goes through the character's own collision), and then the head should miss again while the blow still counts. That is the Checker's reading of the code and mine; not run.
D. A second line had to be silenced too: "nothing to cut there" with the refusal sound, from Loop/LoopCraft.cs (a press that starts no swing). It stays for a press at something that is not wood.
E. The asked stands 0.6, 0.9 and 1.3 m became 0.56 to 0.73, 0.73 and 1.16 m: he cannot get nearer than his body and the trunk allow, and the walk stops a little early. On the 40 cm tree "0.6" and "0.9" are the same place (0.71 and 0.73 m).
F. In the runs asked at 1.3 m the overhead part is red: that stand is outside the lying wood's reach, so no blow is made. It is the test's stand, not a fault. The overhead cut from too near was not changed (its head was on the wood from 0.68 m on in the old sweep).
G. The overhead feet: the cause is found only in part (below).
H. The old Loop gate, padcarry and the sleeper gate were not run again on this round's code. No films or stills of this round.

What changed:
- Dig2/Dig2Rig.cs (not my file; the Lead's word): a new hook `AxeWoodTooFar`. With the axe out and the hook true, a press starts no swing: no air swing, no words, no sound.
- FireScene/WoodAxe.cs: `WoodTooFar()`: he has no wood in reach and the crosshair lies straight on a standing tree, or on a lying piece the axe could cut.
- Loop/LoopCraft.cs: "nothing to cut there" is not said for such a press.
- Loop/LoopSwing.cs: a sideways swing begun nearer than 1.0 m from the drawn bark (`sideStandM`) moves him back to it over the wind-up, through the character's own collision (no jump through things), at most `standBackMaxM`.
- Loop/Editor/AxeWorldGate.cs: the two "outside the reach" lines now also need no swing started, no new line on the screen, no refusal sound; the tree's size and the slide's cap can be set; the trunk line uses the drawn radius; a feet line.

Too near, the head to the wood in the frame of every hit (limit 10 cm; axe_too_near_tree_series.txt):

| tree (drawn) | he stood, from the middle / from the bark | he went back | head to wood, furthest | blows |
|---|---|---|---|---|
| 20 cm (40) | 0.56 / 0.36 m | 0.64 m | 7 cm | 6 of 6 |
| 20 cm (40) | 0.73 / 0.53 m | 0.47 m | 7 cm | 6 of 6 |
| 20 cm (40) | 1.16 / 0.96 m | 0.04 m | 0 cm | 6 of 6 |
| 40 cm (80) | 0.71 / 0.31 m | 0.69 m | 0 cm | 24 of 24 |
| 40 cm (80) | 0.73 / 0.33 m | 0.67 m | 8 cm | 24 of 24 |
| 40 cm (80) | 1.16 / 0.76 m | 0.24 m | 0 cm | 24 of 24 |
| 40 cm (80), cap 0.4 m | 0.71 / 0.31 m | 0.69 m over the blows | 34 cm | 24 of 24 |

Before the slide the same stands gave 24 to 44 cm (20 cm tree). The blow counts and the tree's fall are unchanged.

Outside the reach (both lines green in the main file): at 1.58 m from the tree and with his chest 1.53 m from the log's bark, 3 s of the cut held start 0 swings, put no new line on the screen and play no refusal sound; the dig rig held the press back in 90 frames.

The overhead feet (32 x 32 cm against 15 x 7):
- The box in the gate is drawn along the world's axes round the feet's world places. So it grows when he turns, and it reads differently by which way he happens to face. It is a poor measure and I had not said so.
- His body's own place does not move in the overhead cut: 0 x 0 cm.
- Against his body the left foot moves 17 cm sideways, 8 cm forward and back, 3 cm up; furthest 18 cm, after the fourth blow. That is the clip's own step.
- So the rest of the 31 cm is his body turning on the spot with the feet carried round. I think it turns to the next cut point after a round comes off; that is not proved.
- The big box shows only when he stands 0.8 to 0.9 m from the log (also on the old reach: 33 and 32 cm at 0.81 and 0.90 m, 12 to 17 cm elsewhere). One run gave 32 x 32; four others at the same stand gave about 31 x 10. I do not know why that one differs.

### Rounds 1 and 2 (as checked)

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
