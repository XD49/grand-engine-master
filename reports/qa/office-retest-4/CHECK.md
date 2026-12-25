# Check: OFFICE-RETEST-4, the corrected page

**PASS.** My notes on the first page and on point 7 are in, or named as not known.

Checked at `office/retest-4` `3dad703ac`, 26 Dec, by reading the whole change against my two checks below. Only the page changed; there are no new runs.

- cw30 is an open test, and the three deaths are told apart.
- B is "seen, accepted". D is off the bug list, and the page says that F taking another piece is not explained.
- New on the bug list: H (F takes wood after the fall), I (he walks in the black), J (the false "take kindling" while he drags a tree).
- The frame rates now say lines, not seconds.
- Point 7 says dead ends, that he came free, that each way was walked once, and that the side tries were not checked to be clear of the hull.
- W in the black after a death and after Alt+R stands under "not tested".

**Still open, and the page says so:** the second figure in `03_pt7_3_B_held.png`, the cause of D, and cw30, which moves to OFFICE-RETEST-5.

---

## Older check

### Check: OFFICE-RETEST-4, point 7 (the three held places by the wreck)

**PASS WITH NOTES.** All three old ways are now walked through. But the page's cause, "a bank with nothing drawn on it", is not proved, and its two "held" places are not shown to be traps.

Checked at `office/retest-4` `bb6160a4f`, 26 Dec: section 7, both run logs, the test's code, four of the nine new pictures and the trunk still. My seven notes on `4f2daedef` are not in this commit; the Office Lead says they come next.

1. **"NO renderer" does not mean an unseen wall.** Points G and the table say the hold is a collider "with nothing drawn on it". The game switches off the picture of every `COL_` shape on purpose (`CrashWatchRig.cs:371`). Each stands for a `BERM_` bank that is drawn (line 316). The Office Lead says the same. Whether the drawn bank and its collider agree at these two spots was not measured.
2. **He got out of every held place by himself.** After each hold the test walks him to the start of the next try with keys alone, and he gets there (`pt7_s2.txt` line 53, `pt7_s3.txt` lines 56 and 79). The Lead's rule of 25 Dec, as written in `CwProbeGaps.cs`: "a dead end he backs out of is no bug; HELD is". In this test "held" means stuck 9 times on the way to one point. The page does not say that he came free.
3. **The side tries may walk into steel.** They are the old way moved 0.75 m, and nobody checked that the moved points are clear of the hull. In both holds he touches the hull itself. So a hold there does not prove a fault in the ground he would choose.
4. **Nose A's side tries prove nothing.** They begin inside the nose, and the hold is there, 4.4 m from the place. The page names this as a weak point, yet the table says "moved to (39.6, -102.4), held". The Office Lead agrees it is the test's start.
5. **"F take kindling, dry" while he drags a tree is a bug.** The page calls it a question.
   - `WorldHud.cs:317` shows "take" when the piece fits in the pack, and does not ask if he drags a tree.
   - `LoopInventory.TapF` then refuses, with "Q lets the tree go".
6. **Each way was walked once.** "He now passes" rests on one walk for each way, by day-hour 20 to 01, with warmth held.
7. **The second figure on seed 3 B is still unexplained.** Enlarged, it looks like a slumped person in a helmet, perhaps one of the dead the game lays out. I could not prove which. The machines were removed in this run.

**Holds up:**
- The three old ways: through, 0 stucks, 0.2, 0.3 and 0.8 m from the places. The logs say the same.
- The forced parts are named: machines removed, warmth and health at 100.
- Game code is unchanged; only the office's test files differ.
- "... Q let go" can be read in `13_trunk_taken.png`.
- The dark figure close to the camera looks like his own body, as the Office Lead says.

**Not checked:** the other five new pictures, and seeds other than 2 and 3 (none were run).

**For the Lead:** the prompt in note 5 is a real bug for Coder 3. The two hold places are not, on this proof.

---

## Older check

### Check: OFFICE-RETEST-4, first start, death, rifle beam, wood words, cw30, cw39

**PASS WITH NOTES.** The mends hold in a real window. But the page tells the cw30 deaths wrongly, and it misses one small bug in its own log.

Checked at `office/retest-4` `4f2daedef`, game `55bfdd8e6`, 26 Dec, park read to add 284. Point 7 (three stuck places) is not on the page yet and not in this check.

1. **cw30: he died while carrying in one run of three, not in all.** Page, point E: "He died while carrying."
   - Run 1: he froze 25 s into the carry (`cw30_r1.txt` lines 160 to 163).
   - Run 2: the machines killed him just as he took the wood; the carry lasted 2 s (`cw30_r2.txt` lines 160 to 164).
   - Run 3: he was dead before he took it (`cw30_r3.txt` lines 163 and 164).
2. **Bug, not on the page: a dead man can still take wood with F.** In run 3 the game says "the machines tore you down" and then "took the thin tree". The world stops 2.2 s after he falls (`CrashWatchRestart.cs`, `StopAfterS`), and in that time F still works. Seen once. After the restart nothing is kept, so I see no lasting harm.
3. **cw30 proves nothing about the carry.** Check 5 has no fair try in it. The page lists it as a bug (E); it is an open test. Checks 1 to 4 did pass in all three runs.
4. **D is not a bug and should come off.** The Office Lead says so too. `s1_trunk.txt` names the piece the test chose; the game then says "stick into the inventory (6)". The code files a twig as "kindling" (`LoopInventory.cs:86`), so F took another piece, a stick. That F can take a different piece than the test aimed at is not explained.
5. **He walks in the black: 2.8 to 3.6 m in all six runs with W held.** The frame tables agree. It is a bug and stands only in the text of point 1, not in the bug list. Add 284 has it for Coder 3.
6. **The frame rate leaves out lines, not seconds.** The page says "the first 10 s and the last 3 s". It dropped the first 10 and last 3 lines, and the last 3 lines cover about 15 s, with one gap of about 10 s. The page calls that part the gate's end and the quit. The numbers themselves come out the same.
7. **The W runs were not checked after a death or Alt+R.** The page tests W in the black only on the first start. It is not under "Not tested".

**Holds up:**
- 14 of 14 starts lifted with "ready", after 16.3 to 23.6 s.
- In all 14 the order in the window is "No cameras rendering", black, world. No world picture comes before the black.
- "No cameras rendering" does stand 10 to 13 s after Play. That is bug A.
- The death line reaches 255. "Starting ..." and "Starting again ..." stop at 230. That is bug B.
- The beam runs through the F of RIFLE on all three seeds. That is bug C.
- "Q let go", "Q lets the tree go" and "let the thin tree go" are on the screen.
- cw39 passes 3 of 3. Its mean frame rates are 103.9, 102.7 and 104.8.
- The error lists match the table. The missing-object error is in the gate's code, not the game's.
- The forced parts are named.

**Not checked:** the full Unity logs, which are not on the branch. I opened the close-ups, the wood words, nine window pictures of seed 2 and six rifle stills, not all the pictures. The reading distances are the tester's eye.

**For the Lead:** cw30 needs a rerun with warmth and health held, as add 284 says. The dead man's F is new for Coder 3.
