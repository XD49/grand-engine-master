# Check: CLIMB-BUGS-2, the mended page and the added logs (Coder 6)

**PASS for the page; the code is not proved ready to land.** All five notes are mended and the missing logs are in. The gate runs on the final code are still owed, and the page says so.

Checked at `0926471ad`, 26 Dec. Only the page and logs changed. The game code is still `d0b677cf0`. I ran no Unity.

1. **Still owed before it lands:** edge, bank, legs and HUD on the final code, and the full climb gate on the old code, to set against the 582 lines. They wait until Coder 3 frees the PC.
2. **The "0 legs up in 24" test passes because its limit was moved.** At 0.30 m it was red, 2 of 24 on old code and 2 on new. The two were 0.25 and 0.26 m under the hips. The fault itself was from 0.13 m under to 0.12 m over, so the limit of 0.20 m still catches it. Old and new code give the same, so this test shows no repair. The page says all of this.
3. **The try closest to the director's words is thin.** "From a slope straight to a wreck part and a jump" got there 4 times of 23. It found 0 legs up with the old code as well.

**Holds up:**
- 8 ways: both seeds PASSED, no wrong hold.
- ANIM-2 whole: 125 red lines. 860 cases are in both logs, 838 are word for word the same, and 2 differ by more than 3 cm.
- Crash world aim gate: old and new logs are the same, line for line.
- The numbers for Space, the bank tries and the three left-out red lines now match the logs.

---

## Older check

### Check: CLIMB-BUGS-2, Space at an edge, the snow bank, the thrown legs (Coder 6)

**PASS WITH NOTES.** The four faults are gone in the logs. The page says itself that the director's leg fault is not closed. Two "before" lines make a fault look bigger than its log, and four results have no log.

Checked at `d0b677cf0` (`survival/hud-sleeper-1`) and `4a477efa7` (page and logs), 26 Dec. I read the code change, counted the logs and opened the picture. I ran no Unity.

1. **Space at the edge, bare hands: the old fault was 3 presses of 32, not all.** The table says "no jump and no hold" before. The old logs say 9 of 12 on seed 1 and 20 of 20 on seed 2. The fix is real: now 12 of 12 and 20 of 20.
2. **With gear on, the test's rule was changed between the two runs.** The old test counted a jump that ends in a hold as "NO JUMP". The new one counts it as a jump (`HudEdge.cs`, `edgeJumped`).
   - The old count was 8 of 18 and the new one is 18 of 18.
   - On seed 2 he already rose 0.48 to 0.49 m on all ten old presses. Only three presses on seed 1 really changed.
   - On seed 2, 8 of the 10 jumps end in a hold within 1.2 s, with W still held. The page does not say this, nor that the rule moved.
3. **Four results have no log in the commit.**
   - "8 ways, seeds 1 and 2: PASSED".
   - ANIM-2 whole: 125 lines, 860 cases, 2 that differ.
   - The crash world aim gate on the new code. Only the old run is there.
   - "0 legs up in 24" with old and new code.
4. **The last fix has only one run behind it.** The page says this openly. Edge, bank, legs and HUD must run again on `d0b677cf0` before "PASSED" counts for the code that lands.
5. **Three red lines are left out of the gate table.** In `leg2_gear_gap_new_rule.txt`, "gear, down 2.2 m by W" fails three times: the left hand moves 16.1 cm in a frame, limit 15. It is the same with the old rule, so it is not new. The page says only that those lines "never showed the fault".
6. **On the bank, two tries of 15 did not get across.** Tries 6 and 15 made 5.4 and 5.3 m of the 8 m before the 16 s ran out. The test calls that "goes on". He did not stop, but he goes very slowly there. The proof is for this one bank on seed 2.
7. **The full climb gate stays open: 582 red lines and a timeout.** Nobody knows how many are old. The page says so. It needs one run of the old code before this lands.

**Holds up:**
- Bank: 9 stops of 15 before, 0 of 15 now.
- Foot by his hip after a ledge, seed 2: 2 of 22 before, 0 of 22 now. The picture shows the leg out at his hip before, and down after, for both places. It is marked as test stills.
- Gear on, the 2.2 m gap: the knee moved 53.9 to 86.6 cm in a frame, 10 of 10. Now the most of any part is 10.0 to 12.3 cm.
- Walk and aim: the same 21 lines; four numbers differ by 0.2 to 1.4.
- The pin line in `MixBody.cs` drops a pin more than 1 m off, as the page says.
- "F take the rifle" shows only in reach, and F does take it, by the real key. The HUD gate passed.
- It merges with `survival/sleeper-1` (`55bfdd8e6`) without a clash.
- With bare hands, W over a slope's top took hold 0 times of 16.

**Not proved:** the leg fault the director saw at the river (next job, add 288); any hand play; seeds other than 1 and 2.

**For the Lead:** I would not count this as ready to land before notes 4 and 7 are run. No decision is broken by it.
