# Check: OFFICE-RETEST-5 part 2, seed 3 (`42a0f4ac0`, game `3427b01ba`), and the mouse after he wakes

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

## Older check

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
