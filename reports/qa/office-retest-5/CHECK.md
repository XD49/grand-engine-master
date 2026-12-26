# Check: OFFICE-RETEST-5, the seconds in two earlier tests (Office)

**PASS.** Their seconds are game time. The fault was not in these two tests.

Checked at `b175596e1`, 26 Dec, park read to add 367, for the Lead. I ran no Unity.

- **The channel stop: proved by the game's clock.** All 20 frame files have the clock in column `t`. 18 of them run at 60.00 frames a second. Tries 20 and 21 have three jumps of 0.1 s in all, each during the Space way.
- **The bank walk (seed 1, bare hands): right by the code, not by a clock.** `Bank65.cs:241` counts 60 frames as one second. Line 141 sets the game to 60 frames a second before the first walk, and nothing in the test changes it until after the last. The file has no clock column, so there is nothing to compare with.
- **The seed 2 bank walks** (`Bank68.cs`) are built the same way.

---

## Older check

### Check: OFFICE-RETEST-5, the lake page after its mends (Office)

**PASS.** Seven of my eight notes are mended. The eighth (his legs flat in two stills) is now on the page as not known. Rows 16 to 22 of the step A list match the maps and frame files.

Checked at `b175596e1` on `office/retest-5`, game `3c907c0f7`, 26 Dec, park read to add 366: the page's changes, both straight-line profiles, both map logs, the start map and the frame files of the ways out. I ran no Unity.

**Holds up:**
- **The times** are now the game's own, and match the frame files.
- **Seed 1's line:** 19 m of open water, then 10 m of walkable ice, 0.06 to 0.16 m thick. Deepest 3.19 m.
- **Seed 2's line:** 201 m, all on walkable ice, thinnest 0.081 m. 198 m of it lie over water deeper than 1.2 m.
- **Rows 16 to 19:** depths and ice agree with the map at the nearest point. The north and south tries end where the page says.
- **The earlier tests ran at 60 frames a second.** The code of Stop70, 71, 72, Bank65 and Bank68 sets it. The three frame files I took (two channel tries, one walk-out) show it.
- **The fall heights** differ from mine by about 0.16 m, because the start point differs. The page says so.

**Notes, none blocking:**
1. **Row 13 leaves out what the drop costs.** Coming home on the line he drops at least 2.4 m off the ice edge. By the same fall rule that is about 14 to 16 health. Read from the code, not measured.
2. **Rows 13 and 20 to 22 were never walked.** The page says so. They show where the water is, not what happens to him there.

**For the Lead:** add 366 says 21 rows; the list now has 22. Still open: should a fall into deep water hurt him?

---

## Older check

### Check: OFFICE-RETEST-5, the lake on seed 1, and the mended pages (Office)

**PASS WITH NOTES.** The places, depths, ice and stills hold. The seconds in parts 1 and 2 are wrong: they are frame counts, and the real times are about a third shorter.

Checked at `office/retest-5` `6df4f6b2d`, with the later page `9c6e6a760`, game `3c907c0f7`, 26 Dec, park read to add 364: the lake page, `Lake73.cs`, `CwTrace73.cs`, every frame file of the lake run, both maps, the cw30 trace, all nine stills, and the walk-out and channel pages. I ran no Unity.

1. **The seconds are not seconds.** `Lake73.cs` counts 60 frames as one second, but the run made about 95 frames a second. The game's own time is in column `t` of the frame files:

| What | Page | Game time |
|---|---|---|
| Fully wet by (first reading) | 5 s | 3.1 s |
| Warmth at 0 under water | 45 s | 28 s |
| The whole measure (health 36.5 at its end) | 60 s | 37.8 s |
| Dead, if it goes on like that | about 70 s | about 44 s |
| Out by the west bank | 43.6 s | 27.8 s |
| The limit for each way out | 45 s | 28 to 31 s |

   Dry snow is the same: its 60 s are 39.7 s. "1.7 times as fast" still holds. So does "getting out takes as long as his warmth lasts", because both are off by the same share.
   The walk-out page is right (fixed 1/60 s steps). So are cw30's 58 s (game time).
2. **"Only the west bank lets him out" is not shown.** cw30 walked from (27.7, 53.5), beside the same deep place, out over the south side at (22.6, 35.6). On the north and south tries he was still gaining ground when the time ran out. Only the east try stood still, under the ice edge.
3. **He does not "step down" from thin ice, he falls.** From the north he drops 4.67 m in 0.5 s, from the south 4.02 m, at 13 to 14 m/s, as if there were no water. By the game's fall rule (`MoveSettings.cs:132`) that costs about 37 and 30 health. The test held his health at 85 or more, and no fall line is in the run's lines, so the hurt is read from the code, not measured. The page names the chill as the only harm.
4. **The open strip ends at z 69.** The page says "to z 80 and beyond". Its own ice map shows walkable ice from z 70 north.
5. **cw30 was over his head for about 30 s of the 58.** The rest is shallower: 36 s deeper than 1.3 m.
6. **The night stills under water are nearly black.** The page says "grey fog and the bed" for all three. That is true by day only.
7. **The stills called "first" are not at the first start's hour.** The clock had run on to T 1619 and -24.8 C. The first start is T 1250 and -17 C. In that still the lake can hardly be seen from the south shore. From 6 m before the water it is plain.
8. **In two of the "first" stills his legs lie flat out behind him** (from the shore, and where the way meets the water). The page does not say why, and I do not know.

**Holds up:**
- No key was lost in the 12 tries: Move is 0 only on the first frame of each walk.
- The two maps are the same, so nothing opened the ice during the run.
- The straight line's depths fit the map (3.16 m at z 59).
- cw30's way out stays on ice, and its way home goes to 4.73 m.
- The walk-out page: Space got him up 3 of 3, walking back ended in deep water 3 of 3.
- The channel page's five mends are right.

**Not checked:** seed 2's and seed 3's maps (only their log lines are there). Rows 3 to 6 of the step A list against their older runs.

**For the Lead:**
- Adds 362 and 364 and Coder 4's proof list carry the wrong seconds. Use the game times above.
- Step A should be tested at the two thin-ice drops, rows 7 and 8, with his health **not** held.
- The order names no rule for a fall into deep water. Today it hurts like a fall on hard ground.

---

## Older check

### Check: OFFICE-RETEST-5, the stop at (23, 37.6), the lake's west bank, and the page mends (Office)

**PASS WITH NOTES.** The stop at (23, 37.6) is settled: W alone gets him on. The hang at the lake's west bank is real, but the page's table mixes one lost-key stop in with the real ones, and that makes Space look weaker than it was.

Checked at `office/retest-5` `3a41df9ce` (tests `b435ee23f`, `3e8bd7fdc`), game `3c907c0f7`, 26 Dec, park read to add 352: both new pages, the test code, the frame files, `GateInput.cs`, `MoveBody.cs`, all six stills, and the mends on the bank and gates pages. I ran no Unity.

1. **The first "hang" of try 20 is a lost key too.** The focus goes to none at frame 8 and back to GameView at frame 191. Move.y is 0 from frame 192 to 461, which is 4.5 s of the 5 s hold. Before that he was creeping on his hands, not refused. So "the game took W (Move.y 1)" is not true for that one.
2. **That changes the table.** From a hang where the game refused him, Space was tried twice: try 20's second Space, and try 21. It ended the hang both times (0.85 m then 3.03 m, and 0.70 m then 3.02 m). The Space that "did not free him" started from the lost-key stop.
3. **The other ways off were real tries.** The game took W before each, and refused him. A, D, S, letting go of W and turning 45 degrees did not get him on toward home. W alone was held against the bank for up to 44 s in one place.
4. **Nobody has shown that he can walk out of the water.** S moved him back 1.48 m in 2 s, still in water about 1.5 m deep. Then W took him to the same bank. Your ordered run must show him reaching dry ground or ice.
5. **The 16 tries are one line walked 16 times.** Same start, same steps, and end places a few centimetres apart. "0 hangs on this line" is shown. The start is also 0.12 m east of the first run's, so the first hang's own line was not repeated.
6. **The cause of a lost key can be read in the code.** `GateInput.cs` line 38 sends the keys only when a key changes or the mouse moves. When the focus changes, a held key is dropped and not sent again. So a walk steered by the mouse mends itself, and W held with a still mouse does not. In try 4 the loss starts at frame 1678, not 1680.
7. **"In every other try Move.y is 1 the whole walk"** holds for tries 1 to 16. It does not hold for try 20.

**Does an older pass rest on a held W?** A lost key makes him stand still. So it can fake a stop or a hang, and it can fake a pass only where the pass means "nothing happened".
- Safe, because he moved: the six bank walks, the cw30 and cw39 runs that got home, and the bare-hand climbs that took hold and went up.
- Safe, for another reason: the dead-keys tests (`CwProbeRetest64.cs`). They use their own keyboard, which sends its keys again on every editor update, and the walk after waking moved him.
- In doubt: any "hung", "held" or "stood" with a still mouse and no Move logged. That includes the first hang at (23.2, 47.0).
- In doubt: any "he did not take hold", "refused" or "nothing happened" with a held key, a still mouse and no proof that the key arrived. I found none among the passes I read, but I did not read all 38 test files that use this input.

**Holds up:** 13 of 14 on by W alone at (23, 37.6), 7 to 8 m in 10 s; the refusal at `MoveBody.cs` 93 and 115; the depths at the stops; both page mends. The bank and gates pages now say what I asked for, and the wall breaker line is right.

**Not checked:** the full Unity logs, and what changes the focus.

**For the Lead:** add 351 says the west bank is not a block if he can walk out. By your rule in add 342, a jump did free him from the real hang, 2 of 2. The walk out is still not shown. The deep water stays your open question: the walk-in starts under 2.8 m of water.

---

## Older check

### Check: OFFICE-RETEST-5, the seed 2 snow bank walked up, and the page mends (Office)

**PASS WITH NOTES.** No hang and no take-hold in six walks is true. But the six walks are only two lines at the place that matters, and none came nearer than 0.6 m to it.

Checked at `office/retest-5` `cf50e4bba` (test `f88a62799`), game `3c907c0f7`, 26 Dec, park read to add 345: the page, the test code, all six frame files, two of the six stills, and the changed lines on the other pages. I ran no Unity.

1. **Six walks, two lines.** Past x = 41 m, walks 1 to 3 lie within 0.10 m of each other, and walks 4 to 6 within 0.16 m. The ground or the steering brings them together, so the 0.3 m side steps are gone by then. Near (42.0, -111.9) all six pass within about 1 cm of (41.50, -111.54).
2. **So the expected place was not walked.** Every walk passed 0.6 m beside it. The page gives the distance, but not that it was the same 0.6 m each time. "No hang on this line" is shown. "The bank is clear" is wider than the run.
3. **Two walks nearly stopped, and the page does not say it.** Near (39.8, -113.4), walk 4 moved 0.25 m in one second and walk 6 moved 0.21 m, with W held. Both got on with W alone. The page's "never came near the 0.3 m limit" is right for 3 s, not for one second.
4. **The fixed frame step is missing under FORCED.** The test sets time to 1/60 s a frame.
5. **The stills do not show his legs.** I opened walks 1 and 4, and the ridge hides them in both. The page names only walk 4.

**Holds up:** the table matches the frame files: 8 m each, the least 3 s movement 1.19 m, the steepest snow 41 degrees, state "walk" in every frame.

**The page mends are right:** hull (both seed 7 lines placed, the stop count explained), bank, mouse, short, and the gates page's table of stops and its comparison with `fbb1c412a`.

**Still owed:** the gates page still says the wall breaker stood "in his way". That is ordered, as you say.

**Not checked:** the other four stills, and the full Unity logs.

**For the Lead:** add 345 calls this bank clear. The proof covers two lines that pass 0.6 m beside Coder 6's place. Is that enough, together with his 0 of 15, or do you want walks steered onto (42.0, -111.9)?

---

## Older check

### Check: OFFICE-RETEST-5, cw30 x3 and cw39 x3 on 3c907c0f7, and the page mends (Office)

**PASS WITH NOTES.** The results match the run lines: cw30 home with the core 3 of 3, cw39 PASS 3 of 3. The stop on the way home is a real repeated place, and the page explains it with the wrong thing.

Checked at `office/retest-5` `554f95e1f`, 26 Dec, park read to add 341: the page, all six run-line files, the walk in the gate (`CwProbeWalk.cs` at `685fd9fce`), `HoldRig.cs`, and the page mends `1641c4c7f` and `c9031679e`. I ran no Unity. There are no stills in this push.

1. **The commit title names a cause that is not one.** It says "every stop at the Hold's keep-out". That capsule is his own: it follows him, and his body is set to ignore it (`HoldRig.cs` 170 to 175). It will stand in every such line. Your reading in the message is right. The page should take it out.
2. **"Touching" is too strong.** The gate lists what lies within 0.75 m of him, not what he touches. So the wall breaker in run 1 was near him. That it blocked him is not shown.
3. **How he got free is in the gate's code, and the page should say it.** After 3 s with W held and under 0.3 m moved, the gate taps Space and turns him 60 degrees to one side for 1.2 s. So "he got free each time" means with a jump and a turn. Nobody has shown that he gets on with W alone. In runs 2 and 3 the first try left him stuck again within 0.7 m.
4. **It is three places, not one, and one of them is old.**

   | place | on 3c907c0f7 | on fbb1c412a |
   |---|---|---|
   | (23, 37.6) | runs 2 and 3 | runs 1, 2 and 3 |
   | (22, 42) | run 3 | none (nearest: 1.6 m away, run 1) |
   | (23.9, 41.3), nearly flat, a wall breaker near | run 1 | none |

   So 5 of 6 runs over two builds stop at (23, 37.6). The ground there rises about 0.8 m in the first metre. At (22, 42) it rises about 1.0 m between 0.5 and 1 m ahead, which is steeper than 60 degrees.
5. **A moment at 9.7 to 9.8 m/s is in all three walks out, and the page does not name it.** The lines at 180 s read 9.8, 9.7 and 9.7 m/s with stamina at 6, at 299 m from the crash. Older cw30 runs have it too. The cause is not known. It may be a slide or a fault in the reading.
6. **Two forced things are missing on the page.** In cw30 the rifle is in his hands from the start. In cw39 the thaw is set by the gate, the fire is put out and lit again, one death is forced, and time runs in fixed steps of 1/30 s.
7. **The three cw39 runs are one case.** The beats and the blast come at the same hundredth in all three. That shows it repeats. It is not three different raids, and the gate checks files, times and volumes, not how it sounds.

**Holds up:**
- cw30: 898, 914 and 891 m walked; stuck 1, 2 and 4 times, all on the way home and none on the way out; 0 FAILED.
- The rises on the page match the lines.
- Only test files differ between `3c907c0f7` and `685fd9fce`.

**The page mends of my older notes are right:** each run's own figures for the proof and the first black; 643 KB; one storm in one death only; the mouse not proved in Alt+R's black; the mouse bug and its code lines; the hold named over the beam; the prompt reader called broken; the 1.0 degree. I compared the after-wake figures and the 0.0 degrees, 6 of 6, with the four run files.

Still owed on the pages: my notes on the hull, bank, mouse and short pages, as you say.

**Not checked:** the full Unity logs, so the page's "0 compile errors" is the Office's word; other seeds.

**For the Lead:**
- The stop at (23, 37.6) lies on the seed 1 way home with the core, where the machines are behind him. It is not on the list of known oddities. One short window run there would settle what a player meets: W alone for 10 s, then a jump, then a side step, with a still.

---

## Older check

### Check: OFFICE-RETEST-5, six walks down the seed 1 snow bank, game 3c907c0f7

**PASS WITH NOTES.** On these six walks he took hold every time and no leg came up, with the rifle or without. That is enough for the add 332 ruling on this bank.

Checked 27 December: page, logs, six frame files, six strips and six highest-toe stills at `office/retest-5` `e91ceba01`; test `Bank65.cs` at `876091a80`; Coder 6's logs and picture of the played build at `2eaf606e3`; park to add 334.

## The question: would this measure have caught the leg on the played build?

**Yes, all four times.** The limit is a toe less than 0.20 m under his hips for three frames in a row. Coder 6's test uses the same limit and the same three frames.

| `runs/playedout2_s1.txt`, build 4a89f59e5 | Toe against his hips |
|---|---|
| 9.2 s | 0.10 m under |
| 9.6 s | 0.14 m under |
| 11.0 s | 0.07 m under |
| 11.8 s | 0.01 m over |

The take-hold there was at (19.7, -121.0) on a 47 degree face. The Office's middle line took hold 0.1 m from it. The highest toe in the Office's six walks is 0.39 m under his hips.

## Notes

1. **The six walks are three different lines, not six.** Each rifle walk repeats its empty-handed walk almost frame for frame: same hold place, same highest toe within 0.01 m. So the rifle case rests on three lines.
2. **The strips stop 1 s after the take-hold.** The hold lasts 2.1 to 3.4 s. On the played build two of the four lifts came later than that, about 2.5 and 3.3 s after the hold. For that part only the frame files prove it, not pictures.
3. **The test does not log his knees.** In the highest-toe stills one thigh is about level and the knee is near hip height. The same high knee shows in the ordinary strides before the hold, so I read it as his walk. The page should say so, or a reader may take those stills for the fault.
4. **Only W was held.** No walk was run with Shift held.
5. **One bank on one seed.** This says nothing about the climb-down at the seed 3 ledge, where Coder 6 still sees a leg come up on every build, or about the seed 2 hang (add 333).

## Holds up

- Take-hold 6 of 6, at the places, times and face angles on the page.
- Toe heights: I worked them out again from all six frame files and they match the page.
- Highest toe during the hold itself: 0.46 to 0.48 m under his hips.
- The hold lasts 2.13 to 3.42 s with W held. He then walks on and reaches the last point, 6 of 6.
- No toe moves more than 0.09 m up or down in one frame, take-hold frame included.
- The strips show the rifle in his hands before the hold and on his back during it. No leg is up in any of the six.
- Errors: 0 in both logs. The forced things are written in the logs.

## Not proved

- Why the leg lifts on 4a89f59e5 and not here. Nobody has separated the causes yet.
- That the bank is where the director saw it. Coder 6's page says the same.

## For the Lead

- Add 334 (BANK-PORT-1 after the first play) is supported by these logs.
- "Not reproduced on the new code" holds for this bank only.

---

### Older check

### Check: OFFICE-RETEST-5 part f, the axe gate (`18bd677c8`, game `3427b01ba`)

**PASS. The page matches its log. It counts for `3427b01ba` only, not for `3c907c0f7` or the play commit.**

Checked 26 Dec: the page and `runlines/axe_s1.txt`. One run, no stills in the push. I ran nothing.

- The log ends "GATE PASSED" with 0 errors.
- Sideways: 6 blows, and the tree fell on 6 of 6. Overhead: 4 blows, 1 round cut off. The axe head was 0 cm from the wood in all 10.
- Out of reach (1.58 m from the tree, 1.53 m from the log): no prompt, no swing, no sound.
- Too near: he went back 0.04 m. The page says itself that this shows a small slide, not a large one.
- Axe round 4 came after this build, so the axe must be run again on the play commit.

---

### Older check

### Check: OFFICE-RETEST-5 part 2, the hull runs on seeds 1, 2, 3, 7, 13 (`7d1624250`, game `3427b01ba`)

**PASS WITH NOTES. The numbers match the five logs, and I agree they count for `3c907c0f7`.**

Checked 26 Dec, park read to add 329: the hull part of the page, all five logs, all 13 stills, and the code difference between the two builds. I ran no Unity.

1. **The page puts both seed 7 STUCK lines in the last leg. That is wrong.** `hull_s7.txt` has line 50 in the first walk in, before the straight tries, and line 114 in the last leg.
   - So he stuck at (45.8, -133.2) on both of his two walks in through the mouth, and got through both times.
   - The table says "stops 0" for seed 7. That is the test's own count; the walker's count in the same log is 2. The table should say so.
2. **He can stand still there for a moment, and why is not known.** At that place he touches HULL_Nose, the nose berm's collider, the ground and "body keep-out". The log does not say how he got past. It is not a trap in these runs.
3. **The three tries on seed 3 are one case.** Same start and same keys, and he stops at the same places each time. "3 of 3" shows it repeats, not that other ways into that corner are free.
4. **All three end stills on seed 3 (03, 06, 09) show wreck parts and not him,** not only 03. "Came free" and "got home" rest on the logged places, which are clear: 0.5 m from his place on try 3.
5. **The log header says warmth and health are not held. They are,** from "THE HOLD ON" to "the hold OFF". The page explains it. The header itself should be changed in the next test build.

**Do the runs count for `3c907c0f7`? Yes, for walking and getting stuck.** `Walker.cs`, `Anim` and the hull files are the same in both. What did change is the hull camera (taken back), the restart's black, the dead keys, the axe and the test tools.
- The camera views in these stills do not count for `3c907c0f7`.
- If the snow bank fix is merged as a sixth mend, `Walker.cs` and the climb code change. These runs then stop counting for the play commit.

**Holds up:**
- Every leg went through: 12, 12, 15, 13, 12. He ended 0.6 to 0.9 m from his place. No game error in any log.
- Seed 3, second stop at (35.6, -105.1): he faces the drawn inner wall of the hull (stills 02, 05, 08). A turn toward his place and W freed him.
- Seed 7, W held straight: 0 of 3 pass, and S frees him 3 of 3, by 3.8 to 4.2 m. In stills 02 and 03 he stands against the drawn snow mound, in 04 beside the dark hull.

**Not proved:** a hand play; a run with machines near; more than one run a seed; the same walks on the commit he will play.

**For the Lead:** the seed 3 second stop (add 313) now has a cause that can be seen: he walks into the hull's inner wall. Whether that closes it is your word. The axe gate page `18bd677c8` on the same branch is newer and not checked here.

---

### Older check

### Check: OFFICE-RETEST-5 part 2, seed 3 (`42a0f4ac0`, game `3427b01ba`), and the mouse after he wakes

**PASS WITH NOTES. The mouse bug is real by the code and by the runs.**

Checked at: README and `s3_v2.txt` on `42a0f4ac0`; part 1's six run files; stills 01, 03 and 08 opened; code on `3c907c0f7`.

1. **After he wakes, the mouse does not turn the view until a left click.** The Office's reading is right.
   - The view turns only while the cursor is locked (`WalkerInput.cs:27`). Only a left click locks it there (`:26`). Switching the script off frees it (`:36`), and so does the old scene going away after a death.
   - The first start switches it off and on (`CrashWatchRestart.cs:149` and `:153`). Nothing there locks the cursor again.
   - Part 1: W and the mouse on, 9 of 9 controls walked and turned 0.0 degrees.
2. **Part 2 shows it too, and the page does not say so.** "PROOF alive" before death 1: the view turned 27.7, 21.7 and 27.6 degrees (seeds 1, 2, 3). After deaths 1 and 2: 0.0 degrees, 6 of 6, while W walked him. The same test, the same devices.
3. **A click during the black does not help.** The mouse buttons are set to zero while the keys are dead (`KeysFilter`). He must click after the black lifts, and nothing on the screen says so.
4. **A batch gate can pass without the mend.** `CursorGate.Driven` counts as a locked cursor. The proof has to be a window run that reads the real `Cursor.lockState`, or the view turning with no click.
5. **The view standing still in Alt+R's black proves nothing about the mouse.** The free cursor alone would explain it. This agrees with the seed 2 note.
6. **"Nothing forced" and "W and the mouse" still stand on the page.** The log line reads "FORCED from here on, except in the deaths: his warmth and health held at 100". Already with the tester.

Holds up: black 24.5 s and lifted ready; every lift 0.00 m from the first start's place; the beam 47 % in view as he wakes and 100 % once turned (stills 01, 03); F took the rifle with no prompt drawn; no game error counted.

Not tested: the kindling prompt (no loose tree on seed 3); a left click after the lift, on its own; what else that first click does (a blow, a shot).

For the Lead: add 325 already orders the mend before the first play. Points 3 and 4 are for that mend's proof.

---

### Older check

### Check: OFFICE-RETEST-5 part 2, seed 2, on 3427b01ba (Office)

**PASS WITH NOTES.** The page matches the run lines and the stills. The false take prompt now has its proof.

Checked at `eb51e7d5a`, 26 Dec, park read to add 323: the seed 2 part of the page, its run lines, and 8 of the 13 stills. I ran no Unity. The game tested is `3427b01ba`, not the play commit.

1. **The mouse is not proved dead in the black of Alt+R.** The page says "W and the mouse did nothing in any black". After death 1 the test's mouse turned the view 0.0 degrees even while he was alive, on seed 2 as on seed 1. The Alt+R runs came after that. For them only W is proved. Death 1's fall and black are proved for both.
2. **"Nothing forced" over the beam part is not right.** The run line before it says his warmth and health were held at 100 every frame. It does not touch the beam. It should be on the page.
3. **The alive figures are not "every run".** The page gives 0.94 to 1.25 m and 27.7 to 30.6 degrees. Seed 2 gives 1.11 m and 21.7 degrees, and seed 1's run 1 gives 0.75 m and 33.6 degrees.
4. **Still open here:** loading, while he lives, a save made in the fall. One death of each kind, one full key storm.

**Holds up:**
- **The false take prompt is out.** While he drags the tree, stills 10 to 12 read "stick, dry", "stick, dry" and "kindling, dry", with no F. After Q, still 13 reads "F take stick, dry". The prompt code (`WorldHud.cs`) is the same on `3c907c0f7`, so this counts there too, short of a rerun.
- The rifle at 1.1 m: RIFLE and the beam are drawn, no F prompt, and F took it (stills 07 and 08). This is the bug of add 323.
- Every lift is 0.00 m from the first start's place.
- The beam: 0 % in the frame as he wakes. Turned to the rifle, the whole column is there (still 03).

**Correction to my seed 1 check:** note 1 there (no prompt at the thin tree) falls. The Office's prompt reader says "(no prompt)" even where still 13 shows one, so that line proves nothing either way. A still is ordered on `3c907c0f7`.

**Not checked:** five stills; "0 game errors", because no error lines are in the run lines on the branch.

---

### Older check

### Check: OFFICE-RETEST-5 part 2, seed 1, on 3427b01ba (Office)

**PASS WITH NOTES.** The results hold in the run lines. The page mixes numbers from three runs under one run's name, and one missing prompt is not pointed at.

Checked at `a89b30003`, 26 Dec, park read to add 323: the page, run 3's lines in full, runs 1 and 2 for the numbers below, and 6 of the 13 stills. I ran no Unity. The game tested is `3427b01ba`, not the play commit.

1. **A second place with no F prompt.** At the thin tree's end the line reads "aimed 'thin tree'; the prompt (no prompt)", and F then took the tree. The page gives the take and not the missing prompt. There is no still of that moment, so I cannot say what the screen showed. It is worth one still.
2. **The page says seed 1's results are from run 3. Several numbers are not.**

   | on the page | run 3's line | where it comes from |
   |---|---|---|
   | first black 19.6 s | 19.80 s | no run (19.69, 19.24, 19.80) |
   | save 644 KB | 643 KB | run 2 |
   | after he wakes: 2.09 m | 2.34 m | run 2 |
   | RIFLE at 1.1 m: 8x38 px | 8x36 px | run 1 |

   None changes a result.
3. **The dead keys were pressed in one death only.** Deaths 2 to 5 had no input or one Alt key. The page's table shows this. The result rests on one storm, in one run.
4. **What a loaded save gives is half answered.** Alt+F9 in the fall moved him to the saved place. He went on dying, and the restart was normal. Loading that save while he lives is not tested. The Lead has asked for it.
5. **From part 1, the wrong half of note 6 is still on that page.** Seed 3 at 15.9 m is listed as "not seen as teal". I see teal in the still.

**Holds up:**
- All keys and the mouse in the fall: pack, slot, hands and place unchanged, the view within 0.2 degrees. The same mouse turned him 64.2 degrees after he woke. This is the window proof of the mouse that the batch gates could not give.
- Every lift is 0.00 m from the first start's place, with input and without.
- Alt+F5, Alt+F9 and Alt+R work in the fall.
- F takes the rifle with no prompt. The still shows RIFLE and the beam and no prompt.
- As he wakes the beam is not in the picture. Turned to it, it is a clear teal column.

**Correction to my part 1 check:** "Seed 3 not run" for the beam script is out of date. I ran it on seed 3 since, and the wake figures match (x2.4 and x2.9).

**Not checked:** seven stills; "0 game errors", because the full Unity log is not on the branch.

---

### Older check

### Check: OFFICE-RETEST-5 part 1, on fbb1c412a (Office)

**Update, 26 Dec, page text at `0a18ab7dc`:** the notes are on the page, except one half of note 6. No new runs; the run lines are unchanged since `7424255a0`, and all results are still from `fbb1c412a`.

- Note 6: the script is now on the branch. I ran it on the seed 1 stills and most of the seed 2 stills, and it gives the page's wake figures (seed 1 x4.4 and x6.1, seed 2 x4.2 and x3.7). Seed 3 not run.
- Note 6, still open: the page still lists seed 3 at 15.9 m as "not seen as teal". I can see teal in that still. The page should say that this is the script's limit, not the eye's.
- Note 7: the hold is on for the walks in all five hull logs. I read its on and off lines in each.
- Still owed, on `3427b01ba`: a death with no input, Alt+R with no input, three walks at (35.6, -105.1).


**PASS WITH NOTES.** The numbers I compared match the run lines. One conclusion is wrong and is being corrected, one asked test is missing without a word, and one repeated stop is not named.

Checked at `7424255a0`, 26 Dec, park read to add 319: the page, the run lines for B, E, H, I, cw30 and cw39, and 12 pictures. I ran no Unity. All runs are on `fbb1c412a`, which is no longer the newest build.

1. **B: W did walk him in the black, after a death and after Alt+R.** The page leaves the first open and calls the second "the same size as the game's own settling". The places in `s1/s2/s3_full.txt` say otherwise:

   | seed | after a death: lift place against the first start's | after Alt+R: moved from where he began |
   |---|---|---|
   | 1 | 2.8 m | 0.61 m |
   | 2 | 2.8 m | 0.50 m |
   | 3 | 3.2 m | 0.62 m |

   After Alt+R the game did not set him down again, and he moved the same way (north) each time. The Office Lead saw this first and the Lead has accepted it. A run with no input after a death is still owed.
2. **The seed 3 nose spot (35.6, -105.1) was asked for and not walked, and the page does not say so.** Add 313's brief asks for three walks with keys in each direction. "Not tested" leaves it out. Only the Office Lead's message says it. The point stays open.
3. **cw30: all three runs stop at the same place on the way home, and the page gives only the counts.** The place is near (23, 37.6), about 168 m from the end, on a rise of 0.8 m within 1 m. He touches only the ground there. Run 1 also stopped at (24.6, 174.4) and (20.4, 43.3). He got past every time.
4. **I, seed 7: "stops where the picture shows nothing" is too strong.** The STUCK lines also name `HULL_Nose`, and line I lists drawn snow within 0.5 m. The Lead treats it as no bug unless the window shows otherwise on `3427b01ba`.
5. **After a death the view turned 1.0 degree more than at the first start, on all three seeds.** The page prints the numbers and does not point at it. It may be the mouse or the body lying down. The run with no input would tell.
6. **The beam brightness table cannot be checked.** Its script is not on the branch. On seed 2 the beam measures weaker at its brightest (x3.7) than at its weakest (x4.2), so the fire's glow is in the numbers. In the seed 3 still at 15.9 m, listed as "not seen as teal", I can see teal.
7. **The hull logs say two things about what was forced.** Most lines say "warmth and health held", the first and last lines say "NOT held". The page says held.

**Holds up:**
- First start: 0.50 m and the same turn with and without input, on all three seeds.
- E: F, Q, 1, 2 and 3 act while he falls. The lines match the page's table. This is the "before" for the mend in `3427b01ba`.
- cw30: HOME, 0 FAILED, three times. cw39: PASS, three times.
- Hull: 12 legs of 12 through on each of the five seeds. On seed 2 his place is now in `HULL_Nose`.
- RIFLE can be read at 5.5, 5.8 and 4.0 m in the stills.

**Not checked:** the outside pictures beyond one; the frame counts in G; "0 game errors", because the full Unity logs are not on the branch.
