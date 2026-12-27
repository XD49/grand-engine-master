# Check: SWIM-CLIPS-1, the body for swimming (Coder 5)

**PASS WITH NOTES. The six clips are what the numbers say, and nothing in the game changes. They cover two of the eight things asked in full.**

## Re-read of the mended page, `154503a14`, 27 December

**All six page mends are in. The verdict stays PASS WITH NOTES. The gaps themselves are still open.**

- **Loops:** the seams are now measured: 0.0 cm for tread, 0.1 cm for forward, 0.1 cm for floating. The code compares hips, head, hands and feet 1 ms before the end with the start, which is a fair test. Point 2 is closed. The clips are still not seen in motion.
- **Heights:** the table fits the numbers file, and the root moves are worked out right from the water lines. The water lines are Coder 5's proposal.
- **One new small thing for Coder 4:** the root moves make the water lines meet, not the hips. From tread to forward the hips still go 0.32 m, now up instead of down, because he turns from upright to flat. That change needs a blend as well as the root move. The page reads as if the move ends the jump.
- **Run log:** `swim_run_log.txt` is a short extract of the fifth run, not Unity's own log. The four runs before it have none.
- **Licence:** the page says where Adobe's text is, and that only its first line was read. Nobody has read the full terms yet.

The findings below are the first check, of `2317bd03a`.

Checked at `2317bd03a` (`survival/swim-clips-1`), 27 December, park read to add 499, against the Lead's order to Coder 5 of 26 December. I read the page, the numbers file and the code change, and opened all six stills. I ran no Unity and did not see a clip move.

1. **The count of what is missing is too low.** The page says four of the eight things asked have no clip. By its own table only tread water and swim forward have a proper one.
   - No clip: wade waist deep, wade chest deep, enter by walking.
   - No water clip: climb out on a bank, climb out over an ice edge. `swim to edge` stops with his hands on the edge.
   - Going under is counted as missing in weak point 1, and has `swim floating` beside it in the table.
2. **The loops are switched on, not tested.** "Loop yes" is the import setting. No number gives the gap between the last pose and the first, and nobody has seen the clips move. The import has no loop blending, so a gap would show as a jump.
3. **The order says "heavy and loaded, pack on".** The stills show the bare body. The page says so, so this part is not judged.
4. **The clips stand at different heights, and the page does not say so as a warning for wiring.** Hips over the root: `swim forward` 0.67 m, `swim tread` 1.0 m, `swim floating` 1.3 m, `swim to edge` 1.4 to 1.5 m. Without a height set for each clip, he would jump up to 0.8 m at a change.
5. **"Breaststroke" does not match the still.** In `swim_forward.png`, poses 2 and 4 show one arm forward and the other down.
6. **The Mixamo names of the six clips are not written down, and neither is the licence.** The standing rule is to record source and licence beside every downloaded asset (memory `chrome-downloads-standing-ok`).
7. **"Ran three times, exit 0" has no log** on the branch.

**Holds up**

- The numbers on the page match `swim_clips_numbers.txt`: lengths, loops, and 2.8 and 3.8 m for the two falls.
- The stills show five different poses each, and they fit the page's words apart from point 5.
- No controller, prefab, settings file or old clip is changed. The two import rules name the swim clips only.
- The branch holds the play branch's tip `bdc570eb2`, so it merges without a clash today.

**For the Lead**

- Nothing here can stand for wading or walking in. The director decided "wade to the waist", so that pose needs an owner.
- The ideas for the gaps on the page are Coder 5's own and marked so. None is a decision.
