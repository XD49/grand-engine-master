# Check: HUD-1, fourth look

**PASS.** The small points are done and proved.

Checked at `349f60e4b`: the page, the three night stills and `reports/hud1/strike_times.txt`. No game code changed.

- The three dark night stills now carry "OPEN FAULT: near snow stays pale at night, cause unknown".
- The page says the cause is not known, and the stills stay off the board.
- Three runs give the first strike at 0.46 to 0.52 s and the window's end at 2.09 to 2.11 s. The page says the same.

For the Lead: the pale near snow at night is still open and has no owner.

---

## Older check: HUD-1, third look (wind blocks, four answers)

**PASS WITH NOTES.** The wind change and the four answers hold. Keep the three dark night stills off the board: they show broken night snow.

Checked at `bb48224ec` on `claude/coder6-freeclimb-0f9443`: `HudTop.cs`, `HudTopLook.asset`, `top_gate.txt`, `wind.txt`, `world_gates.txt`, `stills.txt`, the page, all 14 stills. I ran no Unity.

1. **I was wrong last time.** I wrote that all 14 stills may go on the board. The pale snow was already on the dark night ones and I missed it.
2. **The near snow does not follow the hour.** I measured `3_dark_night_real.png`, brightness of 255.
   - Near snow: 184 at night, 207 on the white day.
   - Ground just behind it: 19 at night, 177 on the white day.
   - So nobody can judge from these three stills how the HUD reads at night. The by-a-fire stills do not show the fault.
3. **"FAULT, not the HUD" is not proved.** The label states it, but the cause is open. The still script also jumps the clock to midnight (`HudStills.cs` 87), so the script could be the cause. One normal night, reached by playing, would show if the game has the fault.
4. **The strike times have no log.** 0.46 to 0.52 s and 2.081 s are only in the page's text (line 34). They fit my own sum from the code.
5. **Slow frames are still open.** 22 of 3154 frames over 50 ms in step 2, not reached again. The page says so.
6. **The world gates are older than the wind change.** After it only Top, Wind and Stills ran. The page says so. The change touches only the wind blocks.

Holds up:
- The blocks go out at 0.6, 2.5, 6.5 and 10.5 m/s, as on the UI sheet (`a33318f89`).
- Clear dusk at 0.50 to 0.51 m/s: 0 blocks and 0 changes in 60 s.
- The base's red lines are now beside the new ones. Only two differ: the first strike, and the twig at -3 cm, on the check's limit. The page names both.
- The missing LoopGate line is explained: the thrown stick, -4 cm before, 0 cm now.

**For the Lead:**
- The pale night snow needs an owner. It may be in the game and not only in the stills.
- Still open for the director: frost over or under the HUD, and shade or gutter.

---

## Older check: HUD-1, second look (labels, cons, world gates)

**PASS WITH NOTES.** The 14 stills may go on the director's board. All the changes I asked for are done.

Checked at `dfbef6fb5` on `claude/coder6-freeclimb-0f9443`: all 14 stills, the label script against `HudStills.cs`, `world_gates.txt`, `linescreen.txt`, and the page. No game code changed since `e050abeda`. I ran no Unity.

1. **The double first strike is most likely the test, not the HUD.** I worked it out from the code.
   - The first strike of a hold is quick: it lands after about 0.45-0.55 s (`LoopRig.cs` 308-316). The next one lands 1.6 s later, at about 2.05-2.15 s.
   - The test looks after 2.08 s and wants exactly one strike (`LoopTools.cs` 297-298). So the second strike falls on the test's own limit.
   - Whether it falls before or after changes with the frame time. In my sum with uneven frames it came before in about 3 runs of 4, at 12.4 ms and at 13.1 ms alike.
   - So one green run on the base proves little. In the loop scripts, this branch changes only the text in `LoopRig.cs` and the pack size in `LoopSettings.cs`, not the strike.
   - To prove it, log the time of each strike in one run.
2. **Slow frames are still open.** Step 2 had 22 of 3154 frames over 50 ms. LoopGate stops at 25 minutes before that check, here and on the base. So nobody knows if the HUD adds them.
3. **The base results are not in the commit.** "The same on the base" is on the page for 19, 4, 1 and 8 red lines, with no file to compare. Add the base's red lines to `world_gates.txt`.
4. **One LoopGate line is not explained.** Step 2 had 9 red the same as the base. Now it is 8. The page does not say which one is gone, or if the run stopped before it.

Holds up:
- Every still says on the picture what is set by hand, and the words match the code. The fire and shelter signs by the fire are the game's own.
- The labels hide no part of the HUD.
- The climbing glass test fails on a wrong or missing glass, as said. It passed at 60 and at 15 stamina.
- The cons are on the page, first in the new block.

**For the Lead:**
- LoopTools.Gate has 19 red lines on the base too, among them "made the axe" and "R resets all". While that is so, it cannot show that a new change is safe.
- Still open for the director: frost over or under the HUD, and shade or gutter.

---

## Older check: HUD-1, the top of the screen (UI-TOP-BUILD-1, step 1)

**PASS WITH NOTES.** The build matches the sheet. The stills must be labelled before the director sees them.

Checked: `e050abeda` on `claude/coder6-freeclimb-0f9443`: the code, the gate files, all 14 stills and `top/compare.png`, against the sheet `274b2abfa` and SYS-STATE-1 section 8. I did not run Unity.

1. **No still says what is forced.** Decision: "No still may show a forced look as the game. Anything forced is written on the still" (`reports/qa/DECISIONS.md` line 57). The eight `_forced` and `_gutter` stills show signs and a wanted line that nobody gives yet. Only the file name says so. `_gutter` does not say it even there.
2. **The `_real` stills are not only the world's.** `HudStills.cs` sets his warmth to 100 and his stamina to 60 in all four. In the blizzard, `NightScene` is also off. Write that on them too. `5_out_of_breath.png` is set by hand as well.
3. **The frost hides the HUD in the storm.** In `6_frost_over_the_hud.png` it lies over the warmth bar and the top of the ring. In `2_blizzard_forced.png` it also makes the small signs hard to read, just after he was warmed to 100. You name the first part. No decision says whether frost lies over or under the HUD.
4. **"Out of breath" is still written on the screen,** as you say (`LoopFeedback.cs` line 107, `5_out_of_breath.png`). The decision removes the sign (DECISIONS line 23). It does not name these words.
5. **The too-heavy sign shows a state that does nothing.** Decided: over 500 no run, jump or dodge (DECISIONS line 74). In the world weight has no effect yet, as you say.
6. **Not run again:** LoopGate, GunPlayGate, PlayT0 and LoopTools. `WorldHud.cs`, which runs in those scenes, changed. So "nothing else broke" is not shown.
7. **The cons are only in your message.** There is no page in the commit. `HUD-1_step2.md` still says the feels-like number and the wind are off the screen. Add a short block there.

**For the UI Designer, not Coder 6:** two rules in the sheet disagree. Clear weather, 0.5 m/s, should show no wind block. But a step goes down only 0.5 m/s under its line, which is 0.25 for the first block. So after any stronger wind one block stays on in clear weather. `3_dark_night_real.png` shows it at 0.5 m/s.

Holds up:
- `compare.png`: all eight cases match by eye, on light and dark grey. In case 8 the game has the grey wind blocks, as the text asks. The sheet's picture has them white.
- Order, sizes and places of the signs, and no hole after ten changes (`top_gate.txt`).
- Wind from behind puts the tooth at the bottom.
- The on and off lines are those of SYS-STATE-1 section 8.
- The ring stays in the middle at 2560 x 1080 and 1280 x 720.
- The rail: you were right to follow the sheet. It is 18 px high and ends 6 px past the last sign.
- Cost 13.30 against 12.44 ms, one run each. That is too few to call it a real difference or none.

**For the director, through the Lead:** does the frost lie over the HUD or under it? Shade or gutter is still open too.

Not checked: anything moving, and how it looks while climbing.
