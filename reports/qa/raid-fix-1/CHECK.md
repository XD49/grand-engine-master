# Check: raid fix, gate results

**PASS WITH NOTES.** The statics fix is now proven. The siege result is weaker: it shows no clear harm, not that nothing changed.

Checked: `survival/raid-fix-1` at `94d24cfda`, `reports/raid-fix-1/GATES.md` and the diff. I ran nothing.

1. **The bot siege passes 2 of 4 on the branch and 2 of 4 on the base.**
   - The failures differ. Branch: died on the run twice. Base: died on the run once, and once did not reach the fire.
   - Four runs each cannot show that they are equal.
   - The branch runs are numbered 0 to 3 and the base runs 1 to 4. If there was a base run 0, it is not listed.
2. **The M1c line claims more than it checks.**
   - It says "one tap of Space in the open: no jump". The gate counts only dives and climbs (`SwarmGate.cs`, M1c). It never reads the jump count.
   - In the same commit, `MoveAct.cs` jumps on Space when there is nothing to climb. That is the 12-22 decision. So the line is out of date, not the game.
3. **The life gate was not run on this code.** Its check 5 failed earlier on both branch and base. The file says so, but gives no lines.
4. **46 statics of other owners still differ between plays** (TWO2). The line says they are listed as "TWO other". That list is not in the file.
5. **The M5 line is cut off in the middle:** "crashed into a rock g". The file says lines are copied from the logs.
6. **Still not covered, and declared:** a loop scene followed by a scene without LoopRig, and whether NameHook points at the right thing.

Fixed since the last check: gate results are committed, `HoldPiece.Words` and the ItemsRig handler are tested, and the earlier claim "TwoPlays covers all" is corrected.

Matches:
- With the fixes taken out, the gate fails on 3 checks. So the new checks do catch the faults.
- The commit changes only the gate, its assembly reference and the results file. No game code changed.
- TwoPlays and SiegeTwo: every listed line is ok with the fixes in.
