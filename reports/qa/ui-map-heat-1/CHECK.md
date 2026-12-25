# Check: UI-MAP-HEAT-1, the map as contour lines and heat

**PASS WITH NOTES.** The look follows his points of 25 Dec and the ground is real. Notes 1 to 3 should be on the page before the card goes up: they change what he answers about the frost line.

Checked at `4e65497e8` on main, 25 Dec, park read to add 229. Read: the page, the script, his points (`reports/shared-memory/map-heat-points-and-contours.md`). Seven of the ten pictures I saw, two of them (80, 300 m) only small in the range sheet. The ground, the shares and the distances I counted again from `ground_seed1.npz`.

## Findings

1. **"At night there is no frost line in any clothes" is not true by the page's own meaning.** By day the line means "up, one minute, and back". By that meaning SYS-COLD-GATE-1 (line 78) has a night height for the suit: 25 m at 19:00, 10 m at 21:00, and none at midnight. The page changes to "no ground is warm enough" for the night. So the line has two meanings, and question 1 is asked on the wrong one.
2. **The page's own pick for the night has a danger it does not name.** Pick B keeps the day line, dim. In the suit that line stands at 125 m, and he comes back from nowhere at midnight. A line that is still there says "you can go". The page names the danger only for the missing line.
3. **The heights are for a calm day, and the page has the windy ones at hand but leaves them out.** SYS-CLOTHES-CRAFT-1 gives 15, 40 and 110 m on a windy day, against 25, 50 and 125. They also count a slope of 1 in 4 and only one minute at the top. On a flat slope of 1 in 10 the coat gets to 20 m, and to 5 m in wind. Weak point 4 says "less on a stormy day", with no number.
4. **Range 120 m is missing.** He approved three steps, 80, 120 and 160 m (`board-answers-12-25-night.md`, BUILD-RADAR-4). The page says "80 and 160 m are the steps he approved".
5. **"600 m to each side" is true only left and right.** Up and down the screen shows 337 m.
6. **Weak point 7 has no picture.** No picture draws two crash fires together. The script leaves the small one beside the big one out, and the page does not say so.
7. **"A small height at each top" is not so.** Three heights are drawn. The script marks a top only if it is over 40 m and the highest for about 70 m round.
8. **The pictures do not say that heat range and frost line are not in the game.** Each says "MOCK-UP, not the game", and the page says it in weak point 1. The order was that a mock-up with a system the game does not have says so on the picture. The board card shows the picture without the page.

## The three things you asked about

- **Frost line heights:** I also find no approval of 25, 50 and 125 m in DECISIONS. They are Systems' sums. The coat's +3 and the clothes' +6 are decided. The suit's +9 is "still only my number" on Systems' page.
- **The ground:** the three sleeper places read 24.0, 13.8 and -14.2 m, as in `ld-sleeper-list-5`. The crash turn on seed 1 is 15 degrees (gate file `gaps_cw44_seed1.txt`), so the wreck fires lie up to about 8 m off. That is small on this map.
- **Rules:** both are real decisions of his, and the page shows them as questions, which is right. "Never unwalked ground" is from 23 Dec (`fog-and-crt-map.md`). His new points do not say if it still holds. Machines are "a try, not decided".

Holds up: black, one line colour, heat the only other colour, bigger when hotter, a range that ends heat. The shares 52, 62 and 86%. No more than 9.6 m of rise within 80 m of the crash. 363 m to the third sleeper; the nearest one is 305 m away, so 300 m reaches none. BUILD-RADAR-4 and UI-RADAR-4 carry the "overtaken" note.

Not proved: the cost in the game, any other seed, and the contrast numbers (I did not run the script).

For the Lead: does "unwalked ground stays dark" still hold for contour lines? It is his rule, so only he can lift it. The page asks him.
