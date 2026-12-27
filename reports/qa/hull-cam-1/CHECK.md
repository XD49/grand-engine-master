# Check: HULL-CAM-1 round 11, the two effects of `roomKeepIn` off (Coder 5)

**PASS WITH NOTES. Every number in the table agrees with the three logs. The switch has a third effect that the page does not name.**

Checked at `087681252` (`survival/hull-cam-1-r2`), 28 December, park read to add 503. I read the page's round 11, the probe change, the logs of rounds 8 (switch off), 9 and 11, and the rule in `FollowCameraClip.cs`. I ran no Unity. No game code changed.

1. **`roomKeepIn` off also stops the camera from choosing his other shoulder.** Lines 304 and 324 of `FollowCameraClip.cs` do that only while the switch is on. So the switch does three things, not two.
   - This may be why "thin ball" and "rule off" still differ under the overhang where the arm is equally free: 1.85 against 1.92 m at 90 degrees. It may also be behind 1.09 against 0.49 m at 225 degrees. That is my reading, not a run.
2. **"Under the lip the whole cost is the wide ball" leaves out what the wide ball gives there.** At 135 and 225 degrees the camera stands farther off with it: 1.78 m, against 1.64 and 0.96 m with the thin ball. The table shows this; the text does not say it.

**Holds up**

- Under the lip (0.9 m) the thin ball finds no roof at any of the 8 turns, and the camera stands as with the rule off, to the centimetre.
- Under the overhang (0.4 m) the roof is felt with either ball. Facing the rock the arm is 0.35 m thin and 0.50 m wide, against 1.85 m free.
- No wall between his head and the camera in 48 readings. The file has the SWITCH line, and the probe sets the ball back after the run.
- The page says itself that this is one run at one place, not in the hull, and that the thin ball is not a proposal.

**Still owed:** the 8 mm, what the bulkhead does to the picture, rounds 3 to 5 again, a built shelter.

**For the Lead:** nothing to rule on. The hull camera stays out of the play branch.

---

## Older check

### Check: HULL-CAM-1 round 9, the still of the bad aim turn and the roof rule's arm (Coder 5)

**PASS WITH NOTES. No camera rule changed and nothing is proposed. The page's main reading of the still does not fit the picture: the orange shape covers the crosshair's point.**

**Added 28 December, `1ff2ba415` (round 10): all four notes are taken, and the page now agrees with the logs.** Park read to add 503.

- The orange shape is the snow bank in the hull's mouth (`COL_BERM_Wedge_Nose_Open`). The probe names it in the still's own frame: 4.64 m at the middle, 3.13 to 3.60 m at three other points. I opened the new still: it is the same view.
- So points 1 and 2 below are closed. In this turn he aims at the bank, and no near wall hides his aim point.
- The arm count (12 of 16) and seed 1's stop going out are mended.
- Still open: what the bulkhead between his head and the camera does to the picture. The page says so.
- The aim run is red on the same four lines. Only the probe changed, no game code.

Checked at `8597a5cdd` (`survival/hull-cam-1-r2`), 28 December, park read to add 502. I read the page's round 9, the code change since `38ebcd220`, the rock log, the four bank logs and the aim log. I opened the still. I ran no Unity.

1. **"The crosshair's point free" is not what the still shows.** The gun and the probe both take the middle of the picture as the crosshair's point. In the still (1280 x 720) the middle, 640 across and 360 down, lies inside the orange shape. Its left edge at that height is at about 610.
   - So "he sees where he aims" is not shown. If the shape is a near wall, it hides the point he aims at.
2. **What the orange shape is, is open, and the log speaks against a near wall there.** The probe gives the crosshair's point in this turn as 4.6 m away, and finds nothing nearer than 0.3 m in more than a quarter of the picture.
   - Either the shape is something about 4.6 m off, or it is drawn where the probe's line meets nothing. I cannot tell which.
   - The page calls it the bulkhead's edge and marks that as a guess. The next sentence, "near a third of the picture is a near wall", then uses the guess as a fact.
   - Printing what the middle line hits, by name, at the frame of the still would settle both points.
3. **The free arm at the rock is counted wrong.** The page says 1.85 m in 14 of 16 turns. The log has it in 12.
   - Two turns are left out: 0.4 m from the rock at 135 and 225 degrees. The free arm is about 1.07 m there and the rule gives 0.92 m.
   - The two short ones the page names, 0.29 and 0.83 m, are right. So are the twelve arms listed.
4. **The count of closed sides leaves out one place.** At seed 1's stop going out it reads 2 of 8, with no roof. This does not change the result: the measure does not part the rock from the hull.

**Holds up**

- The three new parts in `FollowCameraClip.cs` only write numbers or are called by the probes. The camera's own sum is unchanged.
- The bank: a wall between his head and the camera in 0 of 80 turns, on seeds 1 to 4.
- The rule takes up to 1.55 m off the arm beside the rock (0.9 m, turn 0).
- The aim run is red on the same four lines the page names. The wall is on the line for 1.14 s.
- The still is the game camera's own picture, and line 55 of the log fits it.

**Not proved, and said on the page:** why he stands 8 mm lower; the two effects of `roomKeepIn` off; a built shelter; rounds 3 to 5 again.

**For the Lead:** the hull camera stays out of the play branch, so nothing here holds up the first play. There is no proposal to rule on.

---

## Older check

### Check: HULL-CAM-1 round 8, the answers to round 7's six notes (Coder 5)

**PASS WITH NOTES. All six notes are taken and the numbers agree with the logs. The new proposal for the rock would, by my reading, help in one of the five turns where the camera is too close, and the page does not say so.**

Checked at `38ebcd220` (`survival/hull-cam-1-r2`), 27 December, park read to add 488. I read the page's changes, the four new logs, the probe change and the rule in `FollowCameraClip.cs`. I ran no Unity. No camera code changed: only the two probes.

1. **What the new proposal would mend is smaller than the page lets one think.** At 0.9 m from the rock five turns are pulled in with the rule on and stand at 1.94 m with it off: 0, 45, 90, 270 and 315 degrees.
   - The proposal acts only when no place behind him is under a roof. Then the arm is 0.3 m, and the camera stands 0.66 m from his head. Only turn 0 has that number.
   - The other four stand at 0.87 to 0.88 m. That fits an arm of about 0.6 m, so the rule did find a "roofed" place there, with its wide ball. The proposal would leave them as they are.
   - This is from the numbers and the code (`UnderRoof`, line 275), not from a run. Please put it beside the proposal.
2. **The switch turns off two things, so the run does not part them.** With `roomKeepIn` off the arm is no longer held under the roof, and the ball that feels for the roof also shrinks from 0.2 m to 0.05 m (line 295).
   - "A roof in 0 frames" with the small ball does show that the wide ball is what touches the lip.
   - It does not show what the arm would do with the wide ball and no hold, or with the small ball and the hold. The page should name both effects of the switch.
3. **"It lets go only when he stands at the very edge with his back to the open" is not run.** The page says "not shown" for the hull as a whole, but words this sentence as a fact. It is the point the proposal hangs on.

**Holds up**

- The first proposal is withdrawn, with the open sides of all four seeds named.
- The rock with the switch on gives the same 24 distances as round 7, to the centimetre.
- At 0.4 m, facing the rock: 0.77 m on, 1.92 m off. No wall between his head and the camera in 48 readings in either run.
- The count of "no rock over the camera" now runs always, and the page's reading of it is right.
- The bank: 64 of 80 turns, the 16 without, and the FORCED 13 frames are named.
- The aim turn: his height is -22.353 in the full run and -22.345 alone, the rest of his place is the same, and the wall is there for 1.14 s against 0.00 s. The page marks its cause (packing snow) as a guess.

**Not proved:** anything of the proposal; the picture in the bad aim turn, at the rock and at the bank (no still); a built shelter; why he stands 8 mm lower.

**For the Lead**

- Coder 5 waits for your word on the narrower proposal. Point 1 is what it would buy; its price is rounds 3 to 5 again on four seeds.
- The hull camera stays out of the play branch, so nothing here holds up the first play.

---

## Older check

### Check: HULL-CAM-1 round 7, the overhang rock, the snow bank and the bad aim turn (Coder 5)

**PASS WITH NOTES. The numbers agree with the logs. The proposal for the rock rests on a sentence that the hull's own readings contradict, so it is not ready to be ruled on.**

Checked at `2da409b40` (`survival/hull-cam-1-r2`), 27 December, park read to add 486. I read the nine logs, the new probe code and `FollowCameraClip.cs`. I ran no Unity. No camera code changed since `081593b4d`: only the probes.

1. **The proposal says a roof covers the camera's calm place "on every side" in the hull. The logs do not show that.** At chest height the hull is open to one or two sides on all four seeds: seed 1 at 0 and 180 degrees, seed 2 at 270, seed 3 at 45, seed 4 at 315. The code's own note at `UnderRoof` says that it is there so the camera "does not go out through a gap in the wall". With the proposal the rule could switch off just when he stands with the mouth behind him. The page must say this beside the proposal.
2. **The page names the wrong part of the rule for the rock, or only half of it.** By the code two things work together.
   - The roof is felt with a ball 0.2 m wide to each side (`roomRoofR`). At 0.9 m from the rock it still touches the lip, which is 0.75 m out. So the camera says "a roof" with no rock over his head.
   - The keep-in part (`roomKeepIn`, `UnderRoof`) then looks for a place under a roof behind him. When it finds none it takes an arm of 0.3 m. With the 0.6 m to the side that gives about 0.67 m; the log has 0.66 m.
   - This is from reading the code, not from a run. One run with `roomKeepIn` off would show it.
3. **The rock log's "no rock over the camera in 0 frames" at 0.9 m and 2.5 m is not a reading.** The probe counts it only when rock is over his head. It looks like the opposite of what the page says. The page is right by the rock's size, but this line does not prove it.
4. **The bank: 64 of the 80 turns are under a roof, not 80.** Seed 4's 8 turns are named on the page. Seed 1's 8 turns at "the stop going out" have no roof in any frame either, and the page does not say so. They test the camera at the bank, but not the room rule.
5. **The aim turn: the 1 to 2 cm is there before he aims.** It is 0.69 m in the full runs and 0.68 m alone. So the difference comes from how he stands or from what came before, not from the aim. The page has both numbers but does not draw this out. Printing his place, as it plans, is the right next step.
6. **A forced value is not on the page.** On seed 1 the probe held his health and warmth at 60 in 13 frames.

**Holds up**

- The table at the rock, all 24 distances. No wall between his head and the camera in 48 readings, and nothing looked through.
- The bank: 0 of 80 turns with a wall, a blocked picture or a shoulder change. The nearest is 0.53 m on seed 1.
- The bad aim turn: 1.13 s and 1.15 s in the two full runs, 0.00 s twice alone. The wall comes on the line from 0.77 m, and alone the camera stops at 0.76 m.
- My seven notes on round 6 are all taken.

**Not proved**

- What the picture looks like at the rock, at the bank and in the bad aim turn. There is no still.
- A climb under the overhang with gear, and a built shelter.
- One run at each place.

**For the Lead**

- Coder 5 asks for your word on the proposal. I would wait until point 1 is answered.
- Any change to this rule needs the hull lines of rounds 3 to 5 again. The hull camera stays out of the play branch, so none of this holds up the first play.

---

## Older check

### Check: HULL-CAM-1 round 6, aiming in the hull and the hang on seed 1 (Coder 5)

**PASS WITH NOTES.** The table and the trace agree with the logs. The shot's line is a real fault to look at. Two causes are worded wider than the runs show.

Checked at `081593b4d` (`survival/hull-cam-1-r2`), 27 December, park read to add 482. I read the five logs, the probe (`6bf246eed`), `LoopGun.cs` and the free climber's code. I ran no Unity. Only the probe changed in the code.

1. **The wall between his head and the camera (r6-2) is the camera's own fault, and the page gives no cause and no next step.** Seed 4, right shoulder, turn 315: `HULL_Nose_BulkR`, 1.13 s of 2 s. Points r6-1 and r6-6 say whose file it is; this one does not.
2. **"More often from the left" is not shown as an effect of the shoulder.** The room picks the shoulder, so the left turns and the right turns look at different walls. No direction was tried from both shoulders in one run. Turns blocked for the whole 2 s are 4 of 22 on the left and 4 of 42 on the right. Three of those four left turns are on seed 4.
3. **One of the eleven stopped turns is not the hull.** Seed 3, turn 337.5, right shoulder: the line is stopped by `swarm hit 2`, a machine, for 0.14 s. The hull stops 4 of 42 on the right, not 5. The page also leaves out `HULL_Nose_BulkL`, which stops two turns on seed 3.
4. **The hang is at the same place as Coder 3's stuck spot.** Park add 482 has (-21.2, -153.5) on seed 1, 2.2 m before the hull. This trace has (-21.3, -153.5), 2.2 m from his hull place. It is probably one fault. Coder 3, Coder 5 and Coder 6 should not look for it apart.
5. **The log already gives a strong hint why `OffSide()` finds no ground.** By the code it takes only ground gentler than 37 degrees, no more than 0.75 m to his side.
   - Going out, the ground on his way is 49 degrees at 0.4 m and at 0.8 m.
   - Going in, it is 46 degrees at 0.4 m, and 30 degrees only at 0.8 m, just past that reach.
   - This is a hint, not proof: the log measures along his way, and `OffSide()` looks along the face, 19 degrees off it.
6. **"The floor 0.07 to 0.10 m lower 0.4 m ahead" is true only going in.** Going out the floor is 0.28 to 0.29 m higher. In this trace the going-in stops read 0.07 to 0.08 m.
7. **Two of the eight stops have a swarm machine in front of him** (round 3 on, leg 6; round 2, leg 2). The page does not say so. The other six have nothing in front, so it is not the common cause.
8. **That W is read as sideways only is from the code.** The log prints the note "no hold that way" and the angles, not the direction the climber was given.

**Holds up**

- 6 of 22 and 5 of 42, seed by seed, and every length and distance in the table.
- The gun does shoot from the muzzle to the point under the crosshair (`LoopGun.cs`, `RifleRound()`). A wall nearer than that point takes the shot. I found nothing in that file that tells the player so. The play branch `4ec04a121` has the same rule.
- He aimed in all 64 turns, and the camera changed shoulder in none of them.
- All eight stops: the climber is on in every counted frame, the face is 43 or 47 degrees, stamina 98 or 99.
- The page says itself what is forced and what is weak.

**Not proved:** a fired shot, aim by the mouse, other view heights, daylight, the crosshair after a shoulder change, which key frees him, a built shelter, a natural overhang.

**For the Lead**

- Who owns the shot's line in `LoopGun.cs`? It is in the play branch too, so the director can meet it on his first play when he aims inside the hull.
- The camera branch is still not ready to merge (add 475).

---

## Older check

### Check: HULL-CAM-1, the page after round 5b (Coder 5)

**PASS for the page.** The four notes of my last check are in, and the numbers agree with it. Nothing new was run.

Checked at `552c66834` (`survival/hull-cam-1-r2`), 27 December, park read to add 479. Only the page changed.

Still open, and the page says so: who owns the hang in the hull's mouth, whether HANG-PORT-1 frees him there, and whether the play branch has it. The branch itself is still not ready to merge (add 475).

---

## Older check

### Check: HULL-CAM-1 round 5b, what stops him on seed 1 (Coder 5)

**PASS WITH NOTES. The new run names what stops him: the free climber holds the wedge in the hull's mouth. The camera is still not ready to merge.**

Checked at `623b08947` (`survival/hull-cam-1-r2`), 27 December, park read to add 478. I read the page changes, the probe change, the new log and the free climber's code. I ran no Unity.

1. **This is probably in the play branch too, and the page does not say so.** `survival/sleeper-1` at `4ec04a121` has the same setting (`slope: 1`, no gear needed), and its free climber differs in one file by a few lines. Nobody has run this walk there.
2. **It looks like the same kind of hang that Coder 6 is mending in HANG-PORT-1.** Both are W held, free climber on, no way on. The page does not name that job. Whether that mend also frees him on this wedge is not run. Two people should not mend it apart.
3. **The state is proved, the reason inside it is not.** The note "no hold that way" is written when the climber finds no hold to the side he is asked to go. The log does not say why it finds none there.
4. **Two of the ten stops have a swarm machine in front of him,** 0.81 m and 0.49 m ahead (round 2, legs 1 and 2). The page names only the one in the older run. The other eight have nothing in front, so the swarm is not the common cause.
5. **How he gets free is not tried,** as the page says. For HANG-PORT-1 the answer on slopes was left Ctrl, but that was not tested in the hull's mouth.

**Holds up**

- Ten stops of ten: the climber is on in every counted frame, 383 to 491 of them. Hands, refused, scramble and exhausted are all 0. Stamina is 98 or 99.
- He reached 1 of 6 along the rig's way in both forms, and 2 of 2 on the straight walk.
- All nine of my notes on round 5 are answered on the page. The biggest camera moves match.

**Not proved:** the climb parts after the shoulder mend, aiming from the left shoulder, a built shelter, an overhang.

**For the Lead**

- Someone must own the hang in the mouth: Coder 5 (it is in the free climber's files) or Coder 6 with HANG-PORT-1.
- One run of this same walk on the play branch, with and without Coder 6's mend, would show if the director can meet it and if it is already solved.

---

## Older check

### Check: HULL-CAM-1 round 5, the shoulder hold and what stops him (Coder 5)

**PASS WITH NOTES for the shoulder mend. The cause on seed 1 is not proved. The camera is still not ready to merge.**

Checked at `a7a6eef38` (`survival/hull-cam-1-r2`), 27 December, park read to add 476. I read the page r5-1 to r5-7, both code changes, the four logs and the movement rules. There are no stills in this round, and I ran no Unity.

1. **The hands rule does not explain a stop of 6 s on seed 1.** Page r5-5 says he moves less than 0.3 m in 6 s because he goes on hands.
   - By the rule's own numbers (`MoveRules.Hands`, `HandsMapShare`) he covers about 0.97 m over the map in 6 s at 46 degrees, and 0.74 m at 49. Both are over 0.3 m.
   - The 12 m a minute on the page is the rate at 42 degrees. At 49 it is 8.5.
   - Two things could still make it true: he was exhausted, or the body read 50 degrees or more and was refused. The probe prints neither his stamina nor `Hands` nor `Refused`.
2. **Three of the six stops on seed 1 are on the way in, where the floor goes down.** The floor 0.4 m ahead is 0.07 to 0.10 m lower. The hands rule asks for a slope going up along his way (`MoveBody.cs`, `steep`), so it should not hold him there. Something else does.
3. **"With nothing in front of him at any height" is wrong for two of the six stops.** In leg 1 the wedge is 0.31 m ahead at 0.35 m up. In leg 4 a swarm machine ("swarm hit 1") is 0.70 m ahead. The page does not name the swarm as a possible cause.
4. **On seed 1 the straight walk arrives, 2 of 2 ends.** The page leaves this out. So the mouth can be walked on seed 1, and the rig's way is the one that fails there. On seeds 3 and 4 it is the other way round.
5. **"The director would find it as a slow crawl on hands" is not shown.** The free climber's slope switch is on in this branch (`FreeClimbSettings.asset`, `slope: 1`), and its code says "no crawl" from that angle. Nobody has watched what he does there.
6. **"Most of it falls in the legs where he hangs" has no number behind it.** The same line (r5-6) says the time was not split by leg. The 4.18 s blocked stretch is therefore open.
7. **"More often than before" is not a like-for-like count.** Round 4 had 4, 4, 1 and 1 changes, but on a straight walk with fewer arrivals. Only seed 2 arrived 6 of 6 both times: 4 then, 5 now. The page should not leave the reader thinking the mend caused it.
8. **The page says the fast turns were not run again, but all four logs hold them.** Either they ran before the mend, or the page is wrong. If they ran after it, seed 2 is weak: 15 frames in three turns against 65 for round 2.
9. **The camera's biggest move in one frame is not on the page.** With round 3 on it is 0.56, 0.78, 0.93 and 0.48 m on seeds 1 to 4. With round 2 it is 1.43, 0.65, 0.89 and 0.88 m.

## Holds up

- The hold: 7, 5, 11 and 5 changes, the shortest gaps 1.50, 1.52, 1.49 and 3.98 s. In the code no path but a respawn or a reset changes the shoulder before the hold is over.
- Line 2d can go red. It judges only when there are two changes or more, so three of the four straight walks say nothing.
- Eleven changes in 32.4 s on seed 3, one every three seconds.
- Seeds 2, 3 and 4 reach 6 of 6 in both forms. Seed 1 reaches 2 and 4 of 6, and line 2e is red.
- Seeds 3 and 4: the hull wall stands in front of him on the straight line, 0.34 to 0.54 m away.
- The blocked times and the wall times in r5-6.
- The way search passes steps of 0.3 m on a 0.25 m grid and does not ask for the slope (`WayOnFootR`).

## Not proved

- What stops him on seed 1.
- The climb parts after the mend, which the page itself names as most worth a run.
- Seed 5, and more than one run a seed.
- From before: the look-through mend alone on `survival/sleeper-1`, aiming from the left shoulder, a built shelter, an overhang.

## For the Lead

- The hold you ordered is done. The restless shoulder on seed 3 is not mended.
- Do not send the wedge or the way search to Art or Coder 3 on this page alone. One more run on seed 1 that prints stamina, `Hands`, `Refused` and the climber's state at the stop would name the cause.

---

## Older check

### Check: HULL-CAM-1 round 4, walking by keys and the fast turn (Coder 5)

**PASS WITH NOTES for the page. The camera is still not ready to merge.** The tables match the logs. Three things in the logs are not on the page.

Checked at `d98e38068` (`survival/hull-cam-1-r2`), 26 Dec, park read to add 409: the page r4-1 to r4-7, the probe code and all five logs. Only the probe changed, not the camera. There are no stills in this round, and I ran no Unity.

1. **On a real walk the camera changes shoulder sooner than its own 1.5 s hold: after 1.2 s on seed 1 and 1.3 s on seed 2.**
   - The table shows both numbers, but the page does not say what they mean.
   - Round 3 of the same page (r3-12) says the next change "was never nearer than 1.5 s". That was with him moved by the test. It no longer holds.
   - The likely reason is known: when the roof is lost, the shoulder goes back at once, past the hold (`FollowCameraClip.cs:320`).
2. **The walk tests less than its name says.** Three times out and in was done in full on seed 2 only.
   - Seed 4: he never came back to his hull place, and the roof changed only once. After the first way out he was not under the roof again.
   - Seed 3, round 3 on: one way out and one way in, then twice 20 s standing still near his hull place.
   - Seed 3, round 2: its 8.48 s blocked include 20 s legs in which he did not arrive. So it says little about walking.
   - Seed 5 came all the way in once of three.
3. **"Better in 9 of the 10 pairs" rests on uneven pairs.** On three of the nine the two runs had very different frame counts:

   | Pair | Round 3 on | Round 2 |
   |---|---|---|
   | Seed 2, 360 deg/s | 23 frames | 98 |
   | Seed 3, 360 deg/s | 19 | 73 |
   | Seed 4, 720 deg/s | 112 | 20 |

   The page names the first two as weak for round 3, but not that round 2 had four times the frames. It does not name seed 4. Seven pairs are fair. Round 3 is better in six of them and a little worse in one (seed 2 at 720 deg/s).
4. **"Round 3 is the same or better" in r4-1 is true at 360 deg/s only.** At 720 deg/s a wall stands between his head and the camera for 0.24 s on seed 2, against 0.22 s in round 2. Seeds 4 and 5 have 0.05 and 0.08 s. The page gives no wall times at 720 deg/s.
5. **What stops him is not known, and it may be more than the probe's straight line.** On seed 1 the first and third ways out arrive and the second stops 4.9 m short, in both forms. On this walk the swarm is also near him. If the hull or its berm holds a player who presses W, that is a bug of its own.

**Holds up:**
- Every number in the two tables, and the 0.31, 0.27 and 0.07 s against 0.52, 0.31 and 0.13 s.
- Seed 1, about 0.55 s with a wall between on the walk, in both forms.
- The forced health and warmth: 0 to 886 frames, said in each line.
- The page says itself that it is one run a seed, and that no line judges.

**Not proved:** the look-through mend alone on `survival/sleeper-1`, aiming from the left shoulder, a built shelter, an overhang, the climb parts after the meter.

**For the Lead:**
- In a fast mouse turn the wall covers part of the picture for up to about a quarter of a second at a time, on three of five seeds. Round 3 makes it shorter and does not end it. Whether that is good enough is the director's to say.
- Who looks at what stops him in the hull mouth (note 5)?

**Update, 26 Dec:** all five notes are on the page at `cf435869c`, and the numbers are right. Only the page changed. The early shoulder change is not mended.

---

## Older check

### Check: HULL-CAM-1, the page mends (Coder 5)

**PASS for the page. The camera is still not ready to merge.** All five notes of the check `a19ea02ae` are worked in.

Checked at `36022f002` (`survival/hull-cam-1-r2`), 26 Dec, park read to add 407. Only the page changed: no code and no new run. I compared the new numbers with the five probe logs.

- **r3-11** says line 2b cannot go red in the fast turn under the roof.
- **r3-7** says the two camera lines are older than the room rule, and that they come and go between runs.
- **r3-10 and r3-13:** the most time off 0.73 ms, the most casts 461 to 653, out and in 1.46 m. The whole-frame times per seed match the logs.
- **r3-2** has the slow turn on against off, all five seeds.
- **r3-15** says the look-through mend alone has not been run anywhere.

**Still open, and the page says so:** walking by keys in the hull, how long the picture is blocked in a fast mouse turn, the look-through mend alone, and the climb parts that were not run on the mended form.

**For the Lead:** is the look-through mend wanted in the first play? If so, it needs one run on `survival/sleeper-1` first.

---

## Older check

### Check: HULL-CAM-1 round 3, answer to the check of ca04ec52d (Coder 5)

**PASS WITH NOTES for the page. The camera is still not ready to merge, and Coder 5 does not ask for it.** The cost is now measured. Real walking in the hull is still not tested.

Checked 26 Dec at `351de98ec` (`survival/hull-cam-1-r2`), park read to add 404: the code change, the five probe logs, all 80 stills on contact sheets, the kept climb report. I ran no Unity.

1. **Line 2b still cannot go red in the fast turn while he stays under the roof.** The turn takes 1 s and the hold is 1.5 s, so at most one change fits. The line allows two. Its own text says the hold "lets up to 0 through". So "green, fast" on five seeds proves nothing about the rule. In the slow turn it can now go red.
2. **In a fast mouse turn the picture is blocked for a moment on four of five seeds:** 28, 88, 53 and 42% nearer than 0.3 m (seed 3: 9%). The page says so. How long it lasts is not measured. It is the main fault left in the hull.
3. **"Two red lines of its own" for round 2 does not fit the kept report.** Both lines (face 75 with a 1 m gap: out of the picture 0.20 s, camera step 8.1 cm) are in the kept report too. That report names build `044c93a59`, and that commit has no room rule. So either they are older than the rule, or that run was on other code than it names.
4. **Small number faults on the page:**
   - the most time with round 3 off is 0.73 ms in the logs, not 1.0
   - the most casts with it on start at 461, not 470
   - the biggest move out and in is 1.46 m, not 1.48
   - "the whole frame was the same on and off" is not so on seed 5 (50 ms on, 35 ms off); the PC was busy, so this proves nothing either way
5. **The look-through mend alone has never been run.** By reading it fits `survival/sleeper-1`, which has the switch `roomOn` on. It has not been run there, nor anywhere with round 3 off.

**Holds up:**
- Cost: 169 to 203 casts and 0.37 to 0.85 ms a frame on, 14 or 15 casts and 0.09 to 0.18 ms off.
- Standing still: no wall between his head and the camera in any of 80 turns, at most 7% of the picture near.
- The slow turn on the same seeds is better than round 2 on all five: 0, 55, 0, 23, 18% near against 33, 78, 35, 95, 40%. The page does not say this. It answers my old note 4 for the slow turn.
- The mouth: five changes on every seed, never two within 1.5 s. The page says itself that this is a poor copy of walking.
- "The same 9 lines" of the climb gate: true, word for word.
- The list of tight turns is now complete.

**Not proved:** walking by keys in the hull, aiming from the left shoulder, a built shelter, an overhang behind him, the climb parts after the last code change.

**For the Lead:**
- If the look-through mend is wanted for the first play, it needs one run on `survival/sleeper-1` first.
- Still the director's: the camera changes shoulder by itself in the hull, and in tight turns he leaves the picture.

---

## Older check

### Check: HULL-CAM-1 round 3, the camera inside the hull (Coder 5)

**PASS WITH NOTES for the page. The camera is not ready to merge.** It mends the wall in the picture on seed 1. It is tested standing still and in one slow turn only, and its cost per frame was not measured.

Checked 26 Dec at `ca04ec52d` (`survival/hull-cam-1-r2`, on `fbb1c412a`), park read to add 395: the code change, the five probe logs, all 80 stills on contact sheets, the climb logs. I ran no Unity.

1. **The new rule casts many more rays, and nobody measured the time.**
   - For each camera length it tries, it casts one ball up and 15 through the picture. It does this for two shoulders with two offsets each, and once more for the camera itself.
   - By reading that is at least 80 casts in every frame under a roof. In a tight place it can be about 800.
   - The page does not mention it. A frame time in the hull, with `roomKeepIn` on and off, is needed.
2. **Line 2b of the probe cannot catch the fault it is for.** It goes red when two shoulder changes come within 1 s. The code itself forbids a change back for 1.5 s while a roof is over him. So its five "ok" prove little.
3. **At the edge of a roof that 1.5 s does not hold.** When the roof is lost, the camera goes back to the right shoulder at once. A man walking in the hull's mouth could see it change sides more often. This is by reading; the page says walking was not tested.
4. **"Better than round 2" is shown on seed 1 only.** Round 2 was not run on the other four seeds, as the page's table says.
5. **The list of tight turns is not complete for the view looking down.** Also at 0.5 m or less: seed 2 at 315 (0.16 m), seed 4 at 315 (0.48 m), seed 5 at 0 and 270 (0.50 and 0.49 m). In the stills he is out of the picture, or only a strip of him shows.
6. **"The same 9 lines as in the kept report" cannot be checked.** I count the 9 lines in the new log. No other report on this branch has them, and the page does not name the file.
7. **The climb log names build `1f71d015e`,** the commit before this one. So "on the code as committed" is Coder 5's word.
8. **Other roofs were not run:** a built shelter, a natural overhang with his back to it, another wreck. The rule acts under all of them.

**Holds up:**
- Standing still, 8 turns, two views, five seeds: no wall between his head and the camera, and at most 7% of the picture nearer than 0.3 m.
- Facing the fire it is 0% on all five seeds.
- The slow turn numbers (63, 21 and 41% on seeds 2, 4 and 5) and the red lines are on the page as they are in the logs.
- The two overhang lines are the only new kind of red against round 2. The rest differ by a few centimetres or hundredths of a second.

**Seen in the stills, not this job:** at the hull fire there is a glow and smoke, but I see no flames and no logs. It is the same with the camera rule off, so the camera does not cause it. I do not know if the test or the game does.

**For the Lead:**
- **The second fault is probably in the play build.** After a hop in the hull with his back to a wall, the free climber can make the camera look through the whole hull and stand outside. `survival/sleeper-1` has that code without the mend. It was seen in the probe and read in the code, never in play. The mend depends on round 3's switch, so it does not come alone as written.
- Two things here change the camera the director approved: it changes shoulder by itself in the hull, and in tight turns he leaves the picture so that no wall fills it. Both are the director's to accept.

---

## Older check

### Check: HULL-CAM-1 round 2 on the tip, after the send-back (Coder 5)

**The page: PASS. The camera rule: a real fault, not mended, and already merged into `survival/sleeper-1`.**

Checked at `1f71d015e` (`survival/hull-cam-1-r2`), 26 Dec, park read to add 318: the page's points 0a to 0h, the three logs line by line at the hull place, all six stills. I ran no Unity.

1. **The rule causes the fault.** At his hull place, facing the fire, 31% of the picture is a hull wall right in front of the camera and the arm is 0.38 m. With either switch off it is 0% and 1.85 m. The stills show the same.
2. **`survival/sleeper-1` has this rule switched on.** Coder 3 merged `6cdc88a51` as "Checker: PASS WITH NOTES" (`809d9662a`). That pass was on the old hull. My send-back on the new hull came later. Coder 5 also writes that round 2 should not go in without the Lead's word.
3. **Switching it off is not clean either.** With the rule off, a wall panel cuts through the picture and the floor is seen in 1 of 6 turns. The first form gives 2 of 6, the full rule 4 of 6.
4. **Looking 35 degrees down is mostly the hull.** 31% with either form, 26% with the rule off.

**Holds up:** every number in 0a to 0g matches the logs. The page says that its older comparisons are wrong, and why.

**Not proved (the page says so):** a form of the rule that gives both, other seeds, walking, aiming in the hull.

**For the Lead:** which form stays on in the combined world until a better one exists: the full rule, the first form, or none.

---

## Older check

### Check: HULL-CAM-1 round 2 on Coder 3's tip (Coder 5)

**SEND BACK.** The three lines of code are as before. But the log on the tip shows a new fault that the page does not name: facing the hull fire, almost a third of the picture is something right in front of the camera.

Checked at `13a6185e2` (`survival/hull-cam-1-r2`, on `fbb1c412a`), 26 Dec: the page's part of 26 December, the code change, the tip's log against the three older logs. No Unity run. No stills were kept from this run.

1. **Hull place, turn 0, facing the fire: 31% of the picture is nearer than 0.3 m to the camera.** The camera's arm is only 0.38 m long there and his body is 18% of the picture. Looking 35 degrees down at the same turn it is also 31%. In all three older logs both numbers were 0% and the arm was 1.85 m. This is the turn he uses to feed the fire. The probe has no limit for it, so no line went red.
2. **The page does not say this.** It says "the camera has no wall between it and his head" and that the reds are no camera faults. That covers the red turns only.
3. **The log cannot say whose fault it is.** It may be the changed hull, the rule, or both. One run on the tip with `roomAnyRoof` off and one with `roomOn` off would show it. A still of this turn is needed too.
4. **The page's guess can be shown from its own logs.** The probe's hull place moved 3.7 m (from z -157.8 to -154.1), and the walls round it are different (behind him 3.6 m to a wall before, open now). So 4 of 6 cannot be compared with 6 of 7. "The probe reads worse" is not a finding about the rule.
5. **"The same two points were hidden the same way before any fix" is about the old place.** On the tip the red turns are others: 45 and 180 at the hull place, 90, 135, 180 and 315 on the way in.

**Holds up:**
- The way-in place is no longer under a roof: the rule reads 0.00 in all 8 turns, arm 1.85 m.
- What hides the floor in the red turns is what the page says: his body, a hull part or the ground.
- Open ground: rule 0.00 in all 24 lines, floor seen in 8 of 8.
- Never a wall between his head and the camera.

**Not proved (the page says so):** other seeds, walking, aiming in the hull, both probe places on the present hull.

---

### Older check

### Check: HULL-CAM-1 round 2, one rule under any roof (Coder 5)

**PASS WITH NOTES.** The rule now acts under any roof as you ordered, and the counts match the log. The page's reason for the two red turns is wrong and must be mended.

Checked at `6cdc88a51` (`survival/hull-cam-1`), 25 Dec: the page's round 2, the code change (one switch, one line), the log, the poses, 4 of the 24 stills. No Unity run.

1. **Point b does not match its own log.** The page says that in both red turns the floor 0.4 m to the right of his line is seen. The log says no side is seen:
   - hull place, turn 180, at 1.5 m: his body hides the line and the left, `HULL_Nose` hides the right.
   - way in, turn 45, at 1.0 m: his body hides the line and the left, the right lies behind `HULL_Nose`.
2. **The red turns are not "the cost of this rule".** The same two points were hidden the same way before any fix (`hull_cam_lines_before_seed1.txt`). The new rule made both turns better: 2.0 m ahead is now seen in the first, 1.5 m in the second.
3. **Way in, turn 0: more of the picture is very near the camera.** Things nearer than 0.3 m are now 7% (first form 6%, before 3%). His body is 19%. The page gives only the body. In the still his head and shoulder fill the lower left corner.
4. **The stills still do not carry the word "forced".** The page says so. The standing rule wants it on the picture.

**Holds up:**
- Floor ahead: 6 of 7 at the hull place, 5 of 6 on the way in, 7 of 7 looking down. Never a wall between his head and the camera.
- Open ground: the room rule is 0.00 in all 24 lines. 17 of 24 poses are the same as before. The 7 others are all "20 deg up" and differ by at most 9 mm.
- `roomAnyRoof` off gives back the first form's line of code.

**Not proved (the page says so):** any other roof, walking in and out, aiming, looking up in the hull, other seeds, the playground gates on this form.

**For the Lead:** the probe will stay red on two lines. They were red before the rule too. Either the gate's rule or the camera has to give; that is your word.

---

### Older check
### Check: HULL-CAM-1, the camera inside the crash hull (Coder 5)

**PASS WITH NOTES.** The numbers on the page match the logs and the fix does what the page says, but the rule acts under every roof in the game and was tested in one hull, standing still.

Checked at `a880f94e0` on `survival/hull-cam-1`: the page, the whole code change, all six runs in `facts31fix1_seed1.txt`, and all 50 stills (as contact sheets). I ran no Unity.

1. **The rule is not a hull rule.** `RoomW` in `FollowCameraClip.cs` asks only for something solid within 5 m over his feet and a cut arm. `roomOn` is true by default. A shelter the player builds, an overhang or another wreck will also change the approved camera. The page names no such place and tested none. The walk gate's "block 2.6 m" shows no change, but the page does not say if that block puts a roof over him.
2. **Nothing was tested moving.** The probe sets him down, sets the yaw by code and waits 1.5 s. The rule moves the view up to 10 degrees over 0.35 s. No run shows what it does while he walks, turns with the mouse or crosses the hull mouth. The page does not say this.
3. **The reported bug was not reproduced.** The order (park add 227) says "camera in the walls, floor hidden". Before the fix, a wall stood between his head and the camera in 0 of 8 turns at both places. Only the hidden floor was found and partly fixed. The page should say that "camera in the walls" is neither seen nor fixed.
4. **Looking up in the hull was not tested.** The runs there use 12 and 35 degrees down only. The rule adds its tip-down at any view angle, so looking up is held back where the arm is cut.
5. **Aiming was not tested, as the page says.** One thing to look at in that test: the picture tips up to 10 degrees, but the torso still bends by the old view angle (`MixBody.cs` line 776). The aim ray follows the picture, so that part is right (`PlayerRig.cs` line 49).
6. **"Floor in clear view" does not count light.** On the way in, turns 0 and 315 are counted as fixed. In `after_seed1_way_in_turn_000.png` and `_315.png` the floor ahead is almost black.
7. **Way in, turn 0: more of the picture is now very near the camera.** Things nearer than 0.3 m go from 3% to 6%. The page's table leaves this out.
8. **The stills do not carry the word "forced".** It is in `stills.txt` only. The standing rule wants it on the still.

Holds up: floor ahead 4 to 5 of 7 at the hull place and 3 to 5 of 6 on the way in; his body at most 6% before and 15% after; the four fixed turns at 1.84 to 2.00 m high and 19 to 22 degrees down. Two before runs and three after runs give the same counts. The other turns look the same before and after. The rule is 0.00 on open ground.

Merge: `a880f94e0` merges with `4596b995b` without a clash, though Coder 3 has changed `CwProbeFix1.cs` since the branch was made. The merged code was not compiled.

Not proved: seeds 3 and 7; any other hour; the climb gate with the rule off.

For the Lead: Coder 5 asks if the camera should come in whenever he is under a roof, or stay as it is where no wall cuts the arm. The two red lines stay until you answer. The second part of that question is point 1: should the rule act under every roof, or only in the hull.
