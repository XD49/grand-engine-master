# Check: LD-CLIFF-TEST-3, the 16 m mast on the test stretch

**PASS WITH NOTES.** All three claims are right by my rerun. The page repeats the open point about the end banks.

Checked at `c2c0e61ec` and `4e93c0874`: the page, the picture and the changes on the LD-CLIFF-TEST-2 page. I ran `mast_sky.py`, `mast_foot.py` and `mast16.py` (both hand ways) again. I ran no Unity.

1. **"Too steep to walk up" (line 9) does not keep him down.** He is stopped at 42 degrees only on foot. The game lets his hands go to 50 today, and the director decided 60. With the limit at 48 he reaches the top of all four banks, with or without the drifts (`reports/qa/art-cliff-11/CHECK.md`). The Lead has the question.
2. **"At A the mast still reads" (line 28) is true in clear air only.** The picture has no fog. UI-WIND-1 put Art's rock in the game's day fog: at 182 m it is only 13 of 255 steps darker than the sky. The mast stands at 195 m. Line 44 says the fog is not checked, line 28 does not.
3. **The mast needed at A is 26 to 27 m by your own sum,** 24 m to touch the skyline and 3 m of sky. The page says "about 26".
4. **`mast16.py` says it tries 30 places. It tries 12.** The claim "no place at A" holds all the same: `mast_sky.py` covers the wall on both sides.

**The three claims:**
- **No sky at A:** right. At all 12 places the hill is 6.7 to 10.2 m higher.
- **6.4 m of sky at B:** right, with 2.0 m hidden by the wall.
- **10 m aside and 14 m behind:** right. The ground under the snow foot drops 0.3 m at most, and both side stays, 15 m out, meet the ground (`mast16.py` tests only the outer one, I tested the inner one too). At the old place it drops 24 m.

**Holds up:** the half way row (9 and 13 m), the rise after 40 m of walking, and columns 14 to 16 of the East wall (about 7 m of sky).

**Closed from LD-CLIFF-TEST-2:** the turn beside a ledge, the PIT lines and the 85 hits, and the 22 m2 on the lake.

**Not proved:** the game, and the mast in fog.
