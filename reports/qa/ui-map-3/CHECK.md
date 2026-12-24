# Check: UI-MAP-3 version 2, the three last notes

**PASS.** All three are repaired.

Checked at `6d738dac2`: the page and `4_thermal.png`. Newest park note: add 171.

- The legend on the picture says "warmest open ground". The words "cools him slowly" are gone.
- The page and the picture give 1 degree by day and 2.3 at night.
- The question to the director now says that nothing on this map shows which ground kills him.

**Not proved:** the contrast numbers, and anything in the game.

## Older check

# Check: UI-MAP-3 version 2, warmth as a thermal picture

**PASS WITH NOTES.** One line on the picture makes the night look safer than it is.

Checked at `aa5873be7`, 25 Dec 2026. I ran the page's own warmth rule.

1. **The legend says "cools him slowly" for the green-blue ground.** By day that is right. At night the same colour is about -24 felt, and that empties him fast. It is drawn on `4_thermal.png`, so he will read it there. Say "the warmest of the open ground", as the page's table does.
2. **"About 1 degree" between the blues holds only by day.** By day the open ground runs from -0.96 to -0.09 felt. At night it runs from -26.8 to -24.5, which is 2.3 degrees, and up to -19 in shelter.
3. **The old mark for "gone in under 5 minutes" is dropped.** The page says the blues only compare. So nothing on this map now says which ground kills him. That belongs in the question to the director.

Holds up:
- Amber starts at +0.75 felt in the script, so amber does mean "warms him".
- Dots for machines match his yes (`board-answers-12-24-night`).
- The page says the thermal picture is a proposal and that `3_whole_screen` is still version 1.

Not proved: the corrected contrast numbers. I did not measure them again.

## Older check

# Check: UI-MAP-3, after the corrections

**PASS.** The notes are answered.

Checked at `78cc07bee`: the page's changes and the whole screen.

- The fire's heat in wind is counted as in the game now: 0.45 kW for each m/s, full push at 8 m/s. The new numbers, 1.5 m for 12 kW and 6.4 and 3.6 m for 40 kW, are the ones I had.
- The whole screen names what is not in the game: the map, the warm picture, the dots and the left click.
- "As long as he likes" is now "20 minutes and more". The two extra guesses are in the list. "The old pictures" is now one old picture.

**Not proved:** the contrast numbers, and anything in the game.

---

## Older check

### Check: UI-MAP-3, warmth on the map and the dots

**PASS WITH NOTES.** It keeps the approved map rules. The warm circles in wind are drawn a little too big, and one picture does not say what is new.

Checked at `eae2b3090`: the page, all three pictures, the script, `cold_rules.py`, `BurnSettings.cs` and `Burn.cs`. I did not run the picture script again.

1. **The picture script keeps the fire's full heat in wind. The game does not.** The game takes 0.45 kW for each m/s of wind (`BurnSettings.cs:56`). On a deep night at 6 m/s, by my sum with `cold_rules.py`, a 12 kW fire keeps him warm out to 1.5 m on the sheltered side, and nowhere to the side or towards the wind. The script gives 2.4 m and 1.4 m. For a 40 kW fire the difference is small: 6.4 m against 6.8 m.
2. **The wind's push on the heat is full at 6 m/s in the script, at 8 m/s in the game** (`leeFullMs`). For 40 kW the side towards the wind is drawn at 2.6 m. With both corrections it is 3.6 m.
3. **By day both faults are nearly nothing:** 5.8 to 5.9 m against 5.9 to 6.0 m.
4. **`3_whole_screen_1080p.png` does not say what is not in the game.** It says "MOCK-UP". It does not name the warm picture, the dots and the left click. The rule asks for that line (`fire-status-and-forecast`).
5. **"He can stay as long as he likes" is not true for all of the plain ground.** It goes down to a felt heat of -0.75. There his warmth is empty after about 21 minutes. The five minutes for the next step are right.
6. **The dots shrink but never go out.** That follows the approved rule "may never hide a machine that is heard" (UI-MAP-2). The Lead's order was "fade until the next pass". Question 3 on the page puts this to the director, which is right.
7. **"The old pictures come out the same" is shown for one still only.** That is what the message says. The page says it for all.
8. **Two choices of the script are not in the list of guesses:** height zero is the lowest ground in the glass, and the wind's direction is free.

**Holds up:** 2.5 C a kW, 70 C at most, and the reach of 6.9 m for 12 kW. The dots' sizes and times. No Watcher, no machine that is not heard, and static is never red.

**Not proved:** the contrast numbers (the page itself says that single dots fall under its own limit), and anything in the game.
