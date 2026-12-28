# Check: CLOTHES-CRAFT-1, the repairs

**PASS.** All five notes are answered, and I see nothing left that blocks the merge.

Checked at `94999654f` (`coder4/clothes-craft-1`), 25 Dec 2026. Newest park note: add 171. I opened all 18 stills.

**One small thing:** each run has one fight with a machine on the search for cloth, and the page does not say so. In run 9 he has 88 rounds when he wakes and 47 after it, in run 10 he has 80. One line on the page would do.

**Holds up:**
- Every still says that the clock was set. The night still also names 23:00, and the stills of run 10 name the tree that was taken away.
- The newest `survival/sleeper-1` (`d4b4285d2`) is inside. A trial merge with `survival/hud-sleeper-1` and `survival/raidlight-1` also shows no conflict.
- The runs were made at `a645c16d7`. I compared it with the tip: only gate code changed after it, no game code.
- Run 9: clothes at 219 s, warmth 71. Run 10: 354 s, warmth 31. The logs agree with the page, with 0 failed in both.
- Feels like -3.0 before and 0.0 after, by day. At 23:00 it is -12.7.
- cw22 now has its file: 32 ok, PASS.
- The director's play does start at 12:00 (`CrashWatchRig.cs:33` and `:191`). My older line about "the real 20:00 start" fell with that.

**At the merge (Coder 3):** `ClothesTeach.OnGUI` needs one line once the HUD is in, or two texts show at once. The page gives the line. Git will not warn about it.

**For the Lead:** is the price approved, coat and 3 cloth or 6 cloth without the coat? Without the coat the marks run out at 4 of 6.

**Not proved:** cw40 under its new name is compiled, not run. Other seeds and the first night are not run. I ran no Unity.

## Older check

# Check: CLOTHES-CRAFT-1, the first craft

**PASS WITH NOTES.** On seed 1 the clothes are made in both runs, and the page is open about its weak points. Fix points 1 and 2 before the merge.

Checked at `4b51f6b6f` (code `eda5a1258`, `coder4/clothes-craft-1`), 25 Dec 2026. I opened six of the stills.

1. **Forced things are not written on the stills.** The gate set the clock to 12:00 in both runs and to 23:00 for `seed1_11_same_spot_at_night`. It also took the near tree away in run 8. The page says so, but none of the six stills I opened does. The rule is that anything forced is written on the still.
2. **It will clash with Coder 3's branch.** `CwProbe.cs` conflicts with `survival/sleeper-1` at `64170fd93`. Both branches also use the name cw32, here for the clothes gate and there for the NaN probe. One needs a new number.
3. **Without the coat, the marked cloth is not enough.** The price is then 6 cloth. The crash holds 4, one on each of four dead men (`CrashWatchSettings.cs` lines 118 to 122). The rest is on the soldiers farther out, who wear no mark (page, point 8). So he runs out of marks at 4 of 6. Neither run tried it.
4. **"32 checks, 0 failed" for cw22 has no file.** The last `facts22_seed1.txt` on the branch is from `70c76666c`, before this code.
5. **The facts file of run 8 also holds runs 1 to 7.** Its result is the last block. Say so on the page.

Holds up:
- Run 7: clothes at 217 s with warmth 71. Run 8: 376 s with warmth 26. Both have 0 failed checks.
- Feels like -3.0 before and 0.0 after at the bench, 0.0 on the open flat by day, and -12.7 at 23:00.
- That matches the decisions: the first clothes make the low ground free by day and the night stays hard (`free-day-hard-night`), coat +3, clothes +6.
- The six failed or faulty earlier attempts are told, not hidden.
- No number of the cold is changed.

For the Lead: is the price approved, coat and 3 cloth or 6 cloth without the coat? The page says it is not.

Not proved: other seeds, the real 20:00 start, and the morning after a first night in which he burnt the near tree.
