# Check: CRIB-1, the crib test on seed 1 (Coder 2)

**PASS WITH NOTES.** The stills and the steps show a pile that falls over, not a log that jumps. The rule for the test needs one more line before it is written.

Checked at `c0693422e` on `survival/crib-1`, park read to add 314. I read the page, the four fact files, `CribStills.cs`, `RiseWatch.cs` and the code changes, and opened all five stills. I ran no Unity.

1. **The new rule does not say if tips still pass.** Today a tip passes at any height. The page says "a rise over 3 cm is not a pop only when all three hold". If tips lose their pass, two more rises could turn the test red:
   - Seed 2, branch 22: 5.2 cm in 1.42 s.
   - Seed 4, branch 30: 5.4 cm in 9.8 s.
   The Lead granted the change (add 314), so the rule should say that tips stay as they are.
2. **"It is a fault of the test, not of the game" is said more firmly than it is proved.** It is shown for log 16 on seed 1. Weak point 2 says the cause is not proved. The run of `2d7372dbb` with `sureCatchS = 0` is still owed.
3. **"A real end rises at most 0.67 m/s" is not shown for all pieces.** `real_ends.txt` lists only some pieces. On seed 1, `five_piles.txt` gives branch 30 at 0.8 m/s at 23.0 s, and that count may include ash. The 2 m/s count on real wood does cover all pieces, and it finds none.
4. **"Three runs are the same to the byte" has no file behind it.** Only one run is stored.
5. **The new rule reaches further than this test.** `Fire2RestGate` uses the same `RiseWatch`. The page does not say so.

**Holds up:**
- Log 16 rises 5.2 cm in 0.50 s, 0.24 m/s at most, and 11 cm sideways. The rest of the pile falls 3.5 cm.
- `2d7372dbb` is the first bad commit. 38 commits lie between it and the last good one tested, but only this one touches the fire code.
- The game is unchanged. Two values got names and kept their old numbers.

**Not proved:** nobody has watched it move, and the flames are not drawn. The page says both. The new rule is not written, so nothing shows yet that it still fails on a log really pushed out.

**For the Lead:** the test stays red until the new rule is in and shown to fail on a real push out.
