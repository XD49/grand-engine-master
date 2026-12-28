# Check: PIT-DROP-1, the monster gate's result lines (Coder 2)

**PASS. My note is answered and the wrong claim is corrected on the page. The monster point stays closed.**

Checked at `5dfacad17`, 27 Dec: the page change and `monster_gate_lines.txt`, all three runs. I ran no Unity.

1. **The Swarm life gate as a whole is red in all three runs, with and without the mend.** One line, C3: the screen should read "the core: hold F to take it". It read "the fire is down to embers: feed it" without the mend, and "machine scrap" twice with it. The core was taken all the same. So the mend did not make it.
2. **The cause is not proved.** From the code only: the core's word, "machine scrap" and other lines go through the same `Say` (`SwarmSleeper.cs:344`, `SwarmLife.cs:530`). "machine scrap" is held for 1.5 s and the core's word for 0.3 s. So one line may cover the other. If so, a player can miss the core's word for a moment too. Nobody is named for it.

**Holds up:** 29 other lines pass in each run. Each run reached the gate's last line, so none ended early. My older note guessed at an early end or a cut file: neither is true.

**Still open:** bearing -110, hot and not lit.

---

## Older check

### Check: PIT-DROP-1, a monster dragging a stick (Coder 2)

**PASS WITH ONE NOTE. The open point on the monster is closed: with the mend the stick no longer lies behind the jaws.**

Checked at `e536814aa`, 27 Dec: the page change, `monster_drag.txt`, the probe, `WoodBodies.cs`. I ran no Unity.

1. **"All checks of the gate pass in all three runs" (in the message) is not shown.** The file keeps only the line of check 4 for each run, and that passes. The run without the mend also has no line after frame 8397. The two others go on to frame 15,000 and beyond. Either that run ended early or the file was cut. The page itself claims only check 4, which is right.

**Holds up:**
- Without the mend, woken: 5 sticks, all behind, 0.36, 0.36, 1.23, 1.47 and 1.46 m; 19 later slips, the most 0.16 m.
- With the mend, woken: 6 sticks, none behind, no slip. As the game has it: 5 sticks, 2 awake by themselves, none behind.
- The page says itself: one run each, and the jump of over a metre to the jaws in one frame is still there (Coder 4's code).

**Still open:** bearing -110, hot and not lit.

Also read: `18de41a87` on the fire-words page. The "all the slope fire" text now names the second fire. Right.

---

## Older check

### Check: PIT-DROP-1, a new red after my PASS (Coder 2)

**PASS WITH NOTES. This replaces my PASS.** The mend helps, but bearing -110 is not settled.

Checked at `4fbde0de7` (page only; code still `f779b292b`), 26 Dec: the new line on the page against `tree_end_takes.txt` on `coder4/gates-3` `ec9dbbb1b`. I ran no Unity.

- **With the mend, 2 of Coder 4's 3 runs lit at -110** (6 and 8 s). One did not light in 120 s: hottest part 0.95, no slide, the inner end 0.74 m from the mark.
- **It looks the same as the fault before the mend:** hot, not lit.
- **"13 of 13" holds only for the let-gos in those runs.** At -110 they lay 0.45 to 0.61 m from the mark. The page now says so.
- **Distance alone does not explain it.** 0.72 m lit, 0.74 m did not.
- The cause is not known.

**For the Lead:** a player's tree at the fire can still stay hot and unlit. Coder 2 asks whether to look for the cause now or after the fire words.

---

## Older check

### Check: PIT-DROP-1, second reading (Coder 2)

**PASS.** All four of my notes are on the page. The new claims match the logs and the code.

Checked at `f779b292b`, 26 Dec, park read to add 346: the page changes, `older_reds.txt`, the take lines of the five finished runs, `WoodFireRig.cs` and `LoopGate.cs`. The mend's code is unchanged since `49741eaa1`. I ran no Unity.

**Holds up:**
- **3 m and 16 m off is the test's fault.** In the older logs the tester still holds the tree when it goes for the other end. `8f6e23c48` changes its let-go key from F to Q, and that commit is in this branch.
- **Not taken in runs 4 and 6 is the test's fault too.** The game refuses beyond 0.95 m, measured flat. The last tries stood at 0.93 and 0.94 m. Takes that worked at that try stood at 0.88 to 0.94 m.

**Still open, and the page says so:**
1. Why the tester stood 20.8 m from the tree at bearing -110 in the three older runs. `older_reds.txt` shows it did not move over seven tries.
2. Why the tree did not slide in runs 5 and 6 at -110.
3. What crashed run 2. The page now says it may not be the same cause as on 23 December.
4. The monster's one-frame change. Its three runs are queued.

**Not checked:** the 23 December crash stack.

**For the Lead:** the tester's reach mend is in Coder 4's file (`LoopGate.cs`, `TakeEndOf`), and nobody is named for it. Until it is done, the Loop gate can go red at bearing 110 with no fault in the game.

---

## Older check

### Check: PIT-DROP-1, the tree let go at the fire pit (Coder 2)

**PASS WITH NOTES.** The cause is proved, the mend is small, and every tree let go at the fire lit, 13 of 13. The page needs three additions.

Checked at `49741eaa1` (mend `d0b87537f`), 26 Dec, park read to add 345: the diff, the tests, all gate lines, the shelter lines and all three pictures. I ran no Unity.

1. **The mend was used in 11 of the 13 let-gos.** At bearing 110 in runs 1 and 3 there is no "pit drop" line. Those two trees lit without it. The page's "13 of 13" is true for the fire, but only 11 are proof of the mend.
2. **The deep cut at bearing -110 goes with a tree that did not slide.** Runs 5 and 6 are the only two let-gos with "no slide". Their ends drop most, 0.67 and 0.65 m, and they cut 7.4 and 4.9 cm. They also light last, in 16 and 14 s. The page does not say this. Why they did not slide is not known.
3. **The mend also touches pieces that already lie still.** `Put` now always calls `Moved`, which makes the fire work out that piece's heat again. Before, a stopped piece skipped it. No fire rule changes, but "no other line changed" is not the whole story.
4. **One caller is missing from the list.** `CrashWatchRig.cs:637` lays the wreck's wood with a `settle` switch. The piece is new there, so I expect no change. It was not run.

**Holds up:**
- The three pit tests are red before and green after: 183, then 186 of 188. The two that stay red are the same two.
- The shelter's gate has 18 OK lines before and after.
- Both cuts over 5 cm are named on the page with the right numbers. The Lead has ruled the picture is not a bug (add 345).
- The swing line and the night frames were red before the mend too, in one run.
- The mend makes fire more dependable, as decided.

**Not proved:**
- Three clean runs in a row. Three of five finished runs were clean, and in the other two the tester never took the tree.
- What crashed run 2.
- The monster dragging awake wood: read, not run.
- The mend on the play branch. It was tested on `coder4/gates-3`.

**For the Lead:** nothing new. It waits for after the first play, by your order.
