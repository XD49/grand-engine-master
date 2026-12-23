# Check: LD-ROCK-1, the rule for rocks to hide behind

**PASS WITH NOTES.** The placing rule holds up. The three rock groups do not fit the rocks Art has made, so settle note 1 before a Coder builds step 6.

Checked: the page and pictures at `abac0d082`, the script (run again on the Level Designer's own land data), `GazeRig.cs` at `58383656a`, and ART-ROCK-1 (`afac368cb`).

1. **The groups and Art's rocks do not match.**
   - The groups need heights of 4, 3.5, 3, 2.6, 2, 1.5 and 1.1 m. Art has 3.9, 3.8, 3.5, 3.4, 3.0 and two of 1.9 m.
   - "A low wall", 4 of every 10 groups, leads with a 3 m rock and claims 9 m² hidden. Art's 3 m rock E, sunk 0.4 m, hides 1.2 m² by the game's own test at 27°.
   - Art now says only A, B and C show 3 m or more when sunk 0.4 m, so only they can lead a group.
2. **Step 7 does not reach one sprint on firm snow for seeds 2 and 3.** The rule stops at 57 m, the sprint in ankle-deep snow. On firm snow it is 45 m (SYS-WATCH-1). The runs left are 50 and 51 m. The page says step 7 "fixes all three".
3. **Step 7 breaks two of the rule's own limits, and the page does not say so.**
   - Two added groups on seed 2 stand 29 m apart. The rule says at least 62 m.
   - The script lets them stand on slopes up to 30° and in bare fields. The table says 25° and never in a bare field.
4. **LD-GEN-2 still has the old values:** cover is a rock of 4 m or more, 30 m clear round the start, 1 day. This page says 3 m, 100 m and 2.5 days.

**Your two questions**
- **Crouching: you read it right.** `SightFree` tests 1.6 m and 0.9 m above his feet, always. SYS-WATCH-1 section 3 says a crouched man is hidden within about 2.7 m of a 2.2 m wall. The code does not do that. This is read, not run.
- **The start: no clash.** The director's 120 m (17 Dec) is the size of the flat ground. Your 200 m is a circle without rocks. The first is decided, the second is your proposal. Please say it like that.

Holds up: every number in the table, on all three seeds, came out the same when I ran the script. So did the hidden floor of 11, 9 and 15 m² for the simple shapes. The gaps are stated openly.

For the director: the page's two questions, crouching and the bare fields.
