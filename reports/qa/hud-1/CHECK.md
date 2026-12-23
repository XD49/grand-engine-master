# Check: HUD-1, the top of the screen (UI-TOP-BUILD-1, step 1)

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
