# Check: CLIMB-RIVER-1, the leg on the way to the river (Coder 6, `55c0bf637`)

**PASS WITH NOTES.** The counts match the logs. Which change stopped the leg at the bank is not shown.

Checked at: page and test file on `55c0bf637`; logs in Coder 6's own folder; code on `4a89f59e5`, `55bfdd8e6`, `d0b677cf0`, `3c907c0f7`; both pictures opened.

1. **The cause at the bank is only half shown.** The page says the leg swung up because he took hold of the bank. On `55bfdd8e6` he takes hold at the same spot (`todayout2_s1.txt`: 1 hold) and no leg goes up. So the hold alone does not lift the leg, and the page does not name what changed between the two builds.
2. **The play branch still takes hold at that bank, by its code.** `3c907c0f7` has the same `Anim/Mix` folder as `55bfdd8e6`, and no `slopeFromTop`. The page speaks only of "the older sleeper-1 build". `3c907c0f7` itself was not walked.
3. **The logs are not in the commit.** The page says all logs are in `logs/`. `.gitignore` line 7 drops every folder of that name. They lie only on this PC.
4. **Picture 1 says "bare hands" and shows a rifle.** What is meant is no climbing gear. The caption should say so.
5. **A run that ended on its time limit is not named.** `played_s1.txt` ends in "timeout" after the first river line. The river lines were run again in `playedline_s1.txt`, so no count is lost.
6. **The way home is left out of the page.** The played build walked it twice, walking and with Shift: no leg up (`played_s1.txt`). It was not walked on the two later builds.

Holds up:
- Bank: played 1 hold, 4 times up, 36 cm; `55bfdd8e6` 1 / 0 / 20 cm; Coder 6's 0 / 0 / 13 cm.
- Ledge, seed 3: 2 times up and 30 cm with the fix off; 1 and 24 cm with it on.
- River lines: 0 on seeds 1 and 2; on seed 3 played 4, Coder 6's 2, `55bfdd8e6` 1.
- The ledge fix `430eaab07` is in `3c907c0f7` and not in the played build.
- The pictures show the leg up behind him at the bank, and straight out in front at the ledge with the fix off.

Not proved: that the bank is what the director saw. The page says this itself.

For the Lead: the leg did not go up at the bank on `55bfdd8e6`, which has the same body code as `3c907c0f7`. He may still be seen grabbing the bank there.
