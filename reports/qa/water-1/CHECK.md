# Check: WATER-1 step B, the jump check mended (Coder 4)

**The page and the check are right now. Step B is 1 RED on seed 2, and the jump is still open.**

Checked at `ced075038` (`survival/water-1b`), 27 December, park read to add 526. I read the changed gate, the page's changes and both new outputs. I did not open the fourteen new stills. I ran no Unity.

- Counts: seed 1 45 ok, no red. Seed 2 38 ok, 1 red. No exception.
- The check goes by the number against his place, limit 35 cm. Both numbers are printed for every leg.
- Seed 2, walking in: 48 cm against his place, 0 cm in the world, his place 48 cm up in that frame. With the clips off: 46, 0 and 46.
- So the two swim clips are not the cause. The page says this, and says it is not traced.
- The 17 cm and 18 cm between the clips match the outputs.

**I correct my own note below.** I wrote that the camera hangs on his place, so the body jumps in the picture. That holds on plain ground. In a climb the camera rides his body instead, and it is eased (`MixBody.cs` 291 to 302). This walk in seems to touch a climb: the older run `4fb5d5f3f` names the pose "climb wall up" on the same leg. So it is not known if the player would see this jump. The page's line "the picture should jump" came from me and needs the same limit.

**What would settle it:** in the frame of the jump, print if he is climbing, if he stands on the ground, and how far the camera itself moved. One run on the play branch without step B would tell if the jump is older.

**For the Lead:** your rule in add 524 stands. The jump is measured now, but it has no known cause and no owner yet.

---

## Older check

### Check: WATER-1 step B, second pass on the play branch (Coder 4)

**PASS WITH NOTES. My earlier notes are answered, and the 2 s of safe ice is now proved. But the changed jump check can hide the very jump the player would see.**

Checked at `9314fbfa6` (`survival/water-1b`), 27 December, park read to add 523. I read the page, the changed code and the gate outputs, recounted the gates, and opened all fourteen stills. I ran no Unity.

1. **The new jump rule rests on a wrong reason.** The gate's comment says that when only his place drops, "nothing jumps on the screen". But the camera hangs on his place, with no easing in height on land (`MixBody.cs` 291, `FollowCamera.cs` 94). If his place drops and the body lags, the camera drops at once and the body jumps in the picture. So "against his place" is the measure closest to what the player sees. The new check takes the smaller of the two measures (`CwProbeSwimB.cs` 54). This is read in the code, not seen in a run.
2. **The 42 cm on seed 2 is hidden by the check, not explained.** Hips, in the Idle pose, at the steep bank (`red_stepB_seed2_097643e61.txt` 22). No game code changed after that run. The green run prints 25 cm for the same leg, and that is only the smaller number. The output never prints both, so nobody can see if the 42 cm is still there. "The body follows softly" has no line behind it.
3. **The same rule now covers every clip leg.** "No hand, foot or head moves more than 16 cm" is also the smaller of the two measures. The page does not say so there.
4. **The hips jump is in the open list nowhere.** It stands only among the reds, as the gate's fault. It belongs in the weak points until it is seen in a picture or measured both ways. It can be older than step B: he was still in a land pose.

**Asked of Coder 4:** print both numbers for each leg, let the check go by the one against his place, and name the 42 cm as open. No new game code is needed for that.

**My earlier notes**

- **1, safe ice: closed.** Same ice, 5.5 cm, same place within 0.1 m. First crack 2.30 s with the rule, 0.30 s without, on both seeds.
- **2, the stop at 0.90 m: closed.** The page and the gate line say it now.
- **3, the merge: closed.** The core's take holds both rules: not while swimming, and CORE-F-1's crosshair (`SwarmSleeper.cs` 376 to 380). The hold gate ran again on `652fde25b`, 157 ok. On paper the branch now merges with the play branch and with `survival/gun-keepout-1` without a clash.
- **4, F held: closed.** Pressed and held take 0. The control takes 1.
- **5, swim clips: closed.** Two are wired. The six gaps are named, with Coder 5 as owner.
- **6 and 7, the floating core's call and the breaker: closed as said.** Both are still untested, and the page says so.
- **8, no river sweeps him: unchanged.** The page says it in weak point 2.

**Holds up**

- Counts: step B 45 and 39 ok, swimming 91 and 42, ice 26, hold 157, restart and raid 78, night 7, rifle 20. No red and no exception in them.
- The reds are 1, 4, 1, 1, 1 and one stop by an exception, as the page says.
- After `097643e61` only gate files and pages changed.
- What was forced stands on all fourteen stills. On `3_under` the end of the line is cut off, as the page says.

**Not proved**

- Seed 2 for the ice, hold, restart, night and rifle gates. The page says "not run".
- A raid with a river between, a window run, sound. The page says so.
- The join with GUN-KEEPOUT-1. That needs its own gates.

**For the Lead**

- Nothing here breaks a decision. The jump should be known before this goes into the play branch.
- Still open from before: a core lost in a still lake (director), the owner of the land's steps in the water, and deeper rivers or a lower sweep limit.

---

## Older check

### Check: WATER-1 step B, strength, current and carried things (Coder 4)

**PASS WITH NOTES. The rules are in the code and the counts are right. One green line proves nothing: the 2 s of safe ice. The merge with the play branch clashes at the core's F.**

Checked at `aac7fd0d2` (`survival/water-1b`), 28 December, park read to add 512. I read the game code, the changed gates, all outputs and all six stills. I tried the merge on paper only. I ran no Unity.

**The three changed checks**

- **Strength back to 100 at every start: fair.** Each leg prints its lowest strength. The lowest on seed 1 is 77, so no leg hides a drowning.
- **Still water for one leg on seed 1: fair as a gate, but the fault stays in the game.** With the lake's own flow he floats at 1.17 m, not 1.30 m, pressed against a steep side. The page tells this only among the reds. It belongs in the weak points.
- **The river check that leaves lakes out: fair.** The steps in the land are counted apart. On seed 2 it proves little: the slope there is 0.000, so he meets only the lowest flow, 0.30 m/s. The climb is 0.05 m, just at the limit. Seed 1 is the real proof: 1.98 m/s, downhill all the way.

**Findings**

1. **"Ice he just climbed onto holds for 2 s" is not shown.** On seed 2 the ice under him reads 0.0 cm, so nothing could crack. On seed 1 it reads 5.9 cm, which must crack once the 2 s are over. It did not crack in 4 s. So something else kept it whole, and the line would be green without the rule. The rule is in the code (`ThinIce.cs`, `SafeIceUntil`). A run with it off, which cracks, is missing.
2. **He does not stop at the chest on seed 1.** The log says 0.90 m and 0.91 m. His chest is 1.30 m and his waist 0.99 m. The rule looks at least 0.35 m ahead, and the bed is steep there. The gate only asks for less than 1.30 m. The page and the gate line both say "at the chest".
3. **The merge with the play branch clashes in two files.** I tried it against `da0fae0c1`: `SwarmSleeper.cs` (two places) and the test probe `CwProbe.cs`. One place is the rule for taking the core. The joined line needs both the new "not while swimming" and CORE-F-1's crosshair rule. The hold gate must run again after it.
4. **Holding F while swimming is not looked at.** The new stop is in `TapF`, a short press. On the play branch a long press also dips a stick in a fire (`LoopInventory.cs`, `DipStart`). This branch has no test for a long press in the water.
5. **The swim clips are not waiting for me.** Weak point 7 says they are. SWIM-CLIPS-1 passed with notes (`81a200861`), and add 500 gives the wiring to step B. So that part of the order is still open.
6. **A floating core that calls the machines after it is not tested.** The code renews the call after each 5 m. No gate line reads it. The page does not say so.
7. **"The flow does not move the breaker" is read from the code, not run.** The page states it as a fact. It follows Systems' table.
8. **Two rules of the director have no place in today's rivers.** "Past the waist it can take him off his feet" works only with a forced flow. The page says this well, and the counts agree with the log.

**Holds up**

- Counts: step B 37 and 31 ok, swimming 91 and 42, ice 26, restart and raid 76, night 6, rifle 19. No red and no exception in any of them. The reds are 1, 6, 1, 5 and 1, as the page says.
- After `72d5f5e35` only gates and two read-outs in `ValleyMap.cs` changed. So all gates ran the same game code.
- Strength 1.00 a second, still or moving. Drowned 8.0 s after going under. Pushed 0.62 m/s at 1.15 m where the rule says 0.61.
- Logs go at 0.74 m/s in a flow of 0.8, metal at 0.17, a dead small machine at 0.58.
- The river table and the table of steps match the output for all three seeds.
- All six stills say what was forced. On `12_afloat` the last words are cut to fit, and on `3_under` they run off the edge.

**Not proved**

- Anything on the play branch: this branch has neither CORE-F-1 nor HANG-PORT-1.
- A raid with a river between, seed 3, a window run, sound. The page says so.

**For the Lead**

- A core that stops in the middle of a still lake is lost for good. This follows from two rules together: he cannot take while swimming, and still water moves nothing. It should be on the card for the director beside "does a core float".
- The land's steps in the water need an owner. The worst near the crash is on seed 2: 1.60 m, about 190 m away.
- Who picks: deeper rivers, or a lower limit for being swept away?

---

## Older check

### Check: WATER-1 on the join, the page's mends re-read (Coder 4)

**PASS WITH NOTES. The three mends are right. One new open question: he dies much sooner on the join, and nobody knows why.**

Checked at `61e4582e7` (`coder4/join9-gates`), 27 December, park read to add 486. I read the page and the raw lines. I ran no Unity.

1. **The cause of death is now shown.** The machines killed him before WATER-1 and on the join. On WATER-1 alone he froze. I had written that he could have frozen on the join too: he did not.
2. **He dies 0.8 s after he takes the tree on the join, against 12.4 s and 16.9 s.** The stamps give the same numbers. With one run on each commit this can be chance. The page says so and has not traced it.
3. **I correct my own check below.** I wrote that no run has got as far as his way home. That is true for cw30 only. The swim gate does the same crossing on the join: out on dry ground after 30.8 s, all four of its lines ok. The gate puts him there, and he does not carry the core.
4. **WATER-1 alone cannot make cw30 green.** The deaths come before the way home, and one was there before WATER-1. I agree with Coder 4 on that.

**For the Lead**

- The question stands: is this red enough for the play branch? The crossing itself is now shown by the swim gate. The whole walk home with the core is not.

---

## Older check

### Check: WATER-1 step A on the join `343d49fe9` (Coder 4)

**PASS WITH NOTES. I found no fault that the join brings to WATER-1. The swim gate passes on both seeds. cw30 is still red, so the Lead must say if that is enough.**

Checked at `8d0aadadb` (`coder4/join9-gates`), 27 December, park read to add 486. I compared the three logs line by line with the runs before the join, and the join's files with `df697dd3f`. I ran no Unity.

1. **cw30 is not green, and add 485 asks for green.** Lines 5 and 6 are red, as on both older commits. The gate cannot judge the way home on any of the three. By this run alone it does not go against the join, but the condition as written is not met.
2. **The cause of death is not in any of the files.** The page says that machines kill him here and on the commit before WATER-1, and that he froze on `37435edc8`. All three cw30 files say only "the world started over during the walk". His warmth was 11 when he reached the sleeper, and then he felled a tree for 43 s. So freezing is possible here too. The page needs the line from the raw log for each run.
3. **"As before the join" is true for the two red lines, not for when he dies.** He dies 5 s after he takes the tree, 37.1 m from the fire. Before it was 22 s and 27 s, at 20.3 m and 15.0 m. One run each.
4. **The 26 restarts are not in the file either.** The file has only the TIMEOUT line.
5. **The odd speed at 180 s is still there:** 9.7 m/s, on all three commits. It is an old open question, not the join's.

**Holds up**

- Swim gate: seed 1 has 91 lines ok and none red, seed 2 has 42 and none red. Against the runs before the join only three lines differ, each by one frame.
- cw30's walk out: 399 m in 230 s, warmth 11 at the end, wettest 0.03, the same as before. Up to the red lines, the three files differ only in rounding.
- The merge: every game file that WATER-1 changed is the same in the join as in `df697dd3f`. Only the test probe `CwProbe.cs` was joined by hand. I read it: both sides are kept.

**Not proved**

- His way home from the sleeper, which may become a swim. No run has got that far.
- The Legs, Loop, ice and climb gates were not run on the join. The climb gate never finished on step A either.
- One seed for cw30, at noon, with the rifle forced into his hands.

**For the Lead**

- Is a red cw30 enough for the play branch, when it is red at the same two lines without WATER-1? If the way home must be shown first, the gate needs a run where he lives long enough.
- The climb fault in the hull's mouth and the other mends before the first play are not in this join.

---

## Older check

### Check: WATER-1 step A, final pass after the Legs repeats (Coder 4)

**PASS WITH NOTES. Step A may be merged into the play branch.** The low ends of the slopes are not steady on the new code. The merged build itself still needs its own gate run.

Checked at `ce7ce5f74`, 27 December, park read to add 474: the page and the six full Legs logs, all 70 "he went up" lines compared by my own script. No game code changed since `37435edc8`, the commit the gates ran on. I ran no Unity.

1. **The merged build is not tested by any of this.** All gates ran on the base `3c907c0f7`. The play branch is now at `395e1f927`. No game file was changed on both sides; only the test probe `CwProbe.cs` clashes, and it is resolved by hand. Owed on the merged commit: the swim gate on both seeds, and cw30, which walks this lake.
2. **p13 "on" is an open fault without a cause.** Once in six runs he stayed held on the wall at 0.64 m, on a slope of 41 degrees that he got up five times. That run was on the new code. It does not show that step A did it.
3. **New run 1 stands out, and the page does not say it in one sentence.** Five of the six low slopes and the wheel line have a low end there. New 3 has no low end at all, and new 2 has p01 "on" and p03 "on". So something about that one run may have differed. What it was is not known.
4. **Old run 3 is a failed gate.** Its log ends "GATE FAILED", with the timeout as the only line. The page's table says it timed out. Four lines are missing: p23 and p24, each "off" and "on".
5. **The knee and toe lines were not compared,** as the page says. So this gate says nothing yet on how his legs look on the two commits.

**Holds up:** both tables, value by value; no line outside them differs by more than 15 cm or in its end word; no slope ends low on all three new runs. p03 "on" ends at 2.65 m on new 1 and 2, and on two old runs too. So the page's "no low end came back on the new code" is a little too wide: p03's did come back once.

**Not proved:** that the chance of a low end is the same on both commits; a river, night, a blizzard, a full pack, a log or a sledge in the water; a fall onto ice.

---

## Older check

### Check: WATER-1 step A, the tree 3 m short (Coder 4)

**My note 5 of the last check is withdrawn. The tree that stops 3 m short is a fault of the tester, already mended. It is not an open fault of the game. Step A still waits for the Legs repeats.**

Checked 27 Dec: the Loop logs of `37435edc8` runs 2 and 3, `older_reds.txt` and `PIT-DROP-1.md` at `5dfacad17`, the gate at `37435edc8`, the change in `8f6e23c48`. I ran no Unity.

- The gate at `37435edc8` presses F to let the tree go (`LoopGate.cs:520`). In a world with the bag only Q lets go.
- In both runs the log says "dragged thin tree" at every take of the far end. So the tester still held the tree.
- An older run in Coder 2's list shows the same 3.05 m, and 16.09 m for the next tree.
- `8f6e23c48` (GATES-3) presses Q. It is on neither commit compared here. Coder 2's five finished runs with it have no such red.

**What follows:** in these Loop runs the drag check after a take says nothing about step A. It never tested letting the tree go.

**Still open:** the Legs repeats and the six slopes; why Q once left the twig in his hand.

---

## Older check

### Check: WATER-1 step A, the Loop repeats (af309a888) (Coder 4)

**The Loop gate is no longer a reason to hold step A. This is not the final pass: the Legs repeats are still open.**

Checked at `af309a888`, 27 Dec, park read to add 457: the page, the six full Loop logs, every changed line of game code from `3c907c0f7` to `37435edc8`. I ran no Unity.

1. **The claim holds: step A's swim, slope and fall code does nothing in the Loop gate.** The line "ONE player" is in none of the six Loop logs and in every Legs log. Only `PlayerRig.cs:73` sets `Player.CanSwim` true. Every changed line in the walker, the body, the acts and the climber is behind `CanSwim` or `Swimming`, or sits in the new body's rig. With it off, the slope rule returns the same height as before.
2. **"The swim is not in that scene" is the wrong word.** Loop and Legs load the same scene file, `Survival_Loop.unity`. What differs is the player: Loop runs without the one-player switch (`WorldPlayer.cs`). Please write "the old body stands in it".
3. **So this gate can't clear step A either.** It says nothing about the player he will play with. Legs, the swim gate and the crash-world runs carry that.
4. **The focus idea is weaker than the page says.** The fist check is not the last reading before the tree. The axe check comes about half a minute later. In new 3 and old 1 it reads 29 of 29 and 59 of 59 frames without focus, and both runs still took a tree later. In new 3 F took it at 0, missed at 110, and took it at -110. Focus may come and go; one reading minutes earlier can't show it. Put the axe row in the table, or drop the sentence.
5. **The tree that stops 3 m short at bearing 0 did so in both new runs that took it (3.05 and 3.04 m).** That is a steady miss, not chance. No old run took the tree there, so it has no comparison. Notes 1 and 2 say it is not step A. It is an open fault of the gate or of the old body, with no owner.

**Holds up:** the table of six runs, row by row, against the full logs: twig, F at three bearings, groove, fist frames.

**Not proved:** why Q once left the twig in his hand; the 3 m; the six slopes that end lower (Legs).

---

## Older check

### Check: WATER-1 step A, the six answers and the changed demand (Coder 4)

**PASS WITH NOTES, not ready to merge.** The hanging is mended and shown. The changed demand at the old bank is fair. The old gates are still running.

Checked 26 Dec at `d718c69b5` (game code `1e82b7274`, gate `37435edc8`), park read to add 409: the code and gate changes since `ac76b3526`, both passing logs, the red seed 2 run on `1e82b7274`, the old bank's lines in the earlier red runs, two of the stills. I ran no Unity.

**The question: was it right to change the demand at the old bank?** Yes.
- The old demand was "ends swimming". He ends in water 0.9 m deep. He swims only from 1.3 m. So it could not go green there, whatever the code did.
- The printed depths show this on three lines side by side, and the red run's own profile shows the same 0.9 m.
- The page says that the demand was changed and why, and the red run is kept.

1. **The new demand at that bank catches little.** In the earlier red runs (`8228bc814`, `aa724dad1`) he also got about 22 m on, so "22 m on" would have passed then too. Only the new line "never held for 1 s" could catch the old fault, and it was never run on the old code. The real proof that the hanging is mended is the 3 m drop on seed 2, not this bank.
2. **The new "held too high" line has a blind spot.** It counts only when his feet are more than 5 cm under the surface. The mend has the same limit (`Walker.cs`, `q.y < level - 0.05f`). If something holds him with his feet at the surface over deep water, he does not slip off and the gate does not see it. No run shows this happening.
3. **Weak point 9 is too narrow.** It says he stands too high when he drops in at the steep side of an ice edge. The logs show the same at open banks: seed 2 sides 30 and 120 for 0.57 s, seed 1's west bank for 0.50 s.
4. **The hole at the old bank is deeper than the page says.** The page has "up to 1.6 m deep on his line". The log of the same walk says 2.30 m at the deepest under him.
5. **For a moment he moves in the water at up to 1.98 m/s.** The page gives 0.8 m/s. The logs print more than that on 6 of 12 sides on seed 1 and on 4 on seed 2, and the page does not mention it. It was the same before this mend. It may be speed carried in from the edge; no line says so.

**My old notes:**
- 1 (the hanging): settled. On seed 2 he is held for 0.43 s after the drop, then floats at 1.30 m with no key. W away ends at 1.30 m, W toward the edge takes him out. On seed 1 he was not held at all after the drop, so seed 1 does not test the mend there.
- 2 (the forced start): settled. Only seed 2's sides 60 and 90 are allowed; a third goes red.
- 3 (the log's words): settled. 10 by himself, 2 put.
- 4 (the fall rule): mended in the code, as he says. A fall onto the ice's top or onto something over water is not tested, and the page says so.
- 5 (the wide claim): gone. The logs show four falls the water took on seed 1 and one on seed 2.
- 6 (the clash with `b9b50e217`): still there, in `CwProbe.cs` only. It merges cleanly into `3c907c0f7`.

**Holds up:** head and camera under water in 0 frames on both seeds; 12 of 12 sides out on both; no health lost; the longest hold 0.63 s on each seed.

**Not proved:** the old gates before and after, the water level test, a fall onto ice or onto something over water, a river, night, a full pack, a log, a sledge, the core in his hands.

---

## Older check

### Check: WATER-1 step A, the mends and seed 2 (Coder 4)

**PASS WITH NOTES, not ready to merge.** The fall mend works and both seeds pass. One of the new mends is not shown to work at the place that needed it, and the old gates are still running.

Checked 26 Dec at `ac76b3526` (game code `07ca85fa6`, gate `80839018b`), park read to add 406: the game code since `fcd68c07d`, the swim gate's changes, both passing logs, the seed 2 run with swimming off, the four red seed 2 runs, all ten stills. I ran no Unity.

1. **"Now he swims off it" (fault 4) is not shown.** The mend marks him as swimming when his feet catch on the steep side of the ice. No passing run shows him leave a place where he was caught like that.
   - In seed 2's 3 m drop he counts as swimming for 45 frames. His head never comes lower than 1.47 m over the water. A swimmer's head is at 0.50 m. So his feet hang about 0.33 m under the surface, the same depth as in the fault.
   - The gate passes this, because it asks only "swimming True". No key is pressed there.
   - The red runs failed at another place, a bank where he ended at (-96.4, 23). The gate now picks a different bank, (-101.0, 5.8). The old one was not walked again on the mended code, and the page does not say the bank changed.
   - Owed: at the drop place on seed 2, hold W away from the ice, then W toward it. Both must end at the normal depth or out. Also walk the old bank once more.
2. **The forced start on the two banks can hide a later fault.** It is fair for these two sides: the refusal is real, it is the same with swimming off, and it is printed. But it runs for any dry side where the slope rule refuses him, on any seed. If a later change made every bank refuse him, the gate would still pass. It should name the two sides, or go red on a third.
3. **The log's words on those two sides are wrong.** They say "in after 0.6 s with 14 Space at a bank too steep for W", and the total says "went in over his chest on 12". He was placed in the water on two. The page has it right.
4. **The fall rule asks only how deep the water is, not what he landed on.** Read from the code: a fall onto anything that stands over water deeper than 1 m, or onto the ice within one grid step of open water, also costs nothing. No run covers it.
5. **"Proved by going in on every side" is too wide.** The 12 sides print no count of falls, and most of the Office's walks print 0, on ground and in water. The proof is four falls the water took on seed 1 (Space off the edge, the south channel, the way home, the 3 m drop) and one on seed 2 (the 3 m drop). That is enough for the claim.
6. **It clashes with Coder 3's mends.** `survival/water-1` merges cleanly into `3c907c0f7`. Against `b9b50e217` it has one clash, in the gate file `CwProbe.cs`.

**My old notes:**
- 1 and 2 (the fall, the climb-down): mended. The Space jump off the ice edge, my own case, costs no health.
- 3 (the landing thud): the page is corrected. By the code no landing is sent, so no thud and no dip. Nobody has listened.
- 4 (the Office's list): answered. Rows 20 and 21 are map only. Row 1's turns are not walked, and the page says so. The way home was walked without the core.
- 5 (cw30, cw39): on the list, still running.
- 6 and 7 (game time, forced things on the stills): mended. All ten stills carry the line.

**Holds up:** head and camera under water in 0 frames on both seeds. Seed 1: 12 of 12 sides in and out. Seed 2: 12 of 12 out, 10 walked in. No health lost. The flicker of fault 5 is gone in the drop: 22 counted falls became 1. The slope change does not touch dry land away from water.

**Not proved:** the old gates before and after, the new water level test, a river, night, a full pack, a log, a sledge, the core in his hands.

---

## Older check

### Check: WATER-1 step A, he swims and never walks under water

**PASS WITH NOTES, not ready to merge.** The swimming does what the Lead ordered on seed 1. Note 1 is a bug to mend first, and four old gates are still running.

Checked 26 Dec at `fcd68c07d` (game code as run `4a13d73cd`), park read to add 388. I read all the game code that changed, the swim gate, and its four logs, and opened the four stills. Nothing was run by me.

1. **A fall into deep water still hurts him like a fall on hard ground.** This is read from the code, not run.
   - `MoveBody.Step` calls `FallStep` before it asks whether he swims. The first swimming frame counts as a landing, and the drop is measured to his feet, 1.3 m under the surface.
   - The gate's drops were about 1.34 m. A drop is free up to 1.5 m, so the gate could not show it.
   - A jump with Space off the same ice edge adds 0.51 m: about 1.85 m, about 7 health.
   - Walking off a bank 1 m over the water: about 2.3 m, about 13 health.
   - SYS-WATER-1 line 127 says: "Falling into water deeper than the waist does no fall damage. My rule." That is Systems' rule, not yet the director's.
2. **The climb-down now leaves him to that fall.** `DropFloor` counts an edge down to the water's top, so under 1.5 m he walks off. His fall is counted 1.3 m deeper. Mending note 1 mends this too.
3. **"No splash, no sound" is not right.** By the same code, a drop of 1 m or more plays the landing thud on snow and dips the view (`FallHurt.Landed`). So he should hear a snow thud as he goes into the water.
4. **The Office's list of 22 places is not answered.** The page does not name it. By my own measuring, the gate went in or out within about 3 m of rows 1, 7 to 9, 13 and 15 to 17, and crossed row 12. Not touched:
   - rows 2 to 6, the south channel
   - rows 18 and 19, the way home with the core
   - rows 20 to 22, seed 2
5. **cw30 and cw39 are not on the page's list of gates still owed.** cw30's old pass walked 58 s on this lake's bed, so its way home must be walked again on this code.
6. **"Froze to death after about 71 s" is time on the PC's clock.** It comes from the log's time stamps. The gate runs at a fixed 30 frames a game second, so the game's own time may differ. The page does not list the fixed 30 frames as forced.
7. **The stills do not say on them that noon and the start place were forced.** The page does.

**The two changes Coder 4 asked about:**
- **`SlopeAt`:** I found no fault. Only a body that can swim reads it, so machines are untouched. Water under 0.25 m reads the bed as before, and from 0.5 m it reads the surface. On dry land it changes only what lies within reach of deep open water: he no longer slides off a flat edge. The legs and trail gates must still show that.
- **`LetGo`:** I found no fault. It runs only when no climb is on. The climber already set `Player.Held` every frame, and the only other holder is a vehicle seat, which is left out. With full hands it also clears a slowed walk that could have stayed on before.

**Holds up:** 26.1 s over the line, 0 of 784 frames under, 12 of 12 sides, 8 ice edges and 4 banks, lowest camera 0.47 m and lowest head 0.50 m over the water. The two red runs are shown, and each has its mend in the code. The rifle fires.

**Not proved:** the old gates and their "before" runs, the red `WorldDriftTests`, the new water level test (compiled, not run), another lake, a river, night, wood in his hands, a sledge.
