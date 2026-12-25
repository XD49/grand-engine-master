# Check: OFFICE-RETEST-4, first start, death, rifle beam, wood words, cw30, cw39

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
