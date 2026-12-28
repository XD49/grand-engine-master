# Check: UI-MAP-HEAT-1, the approved block

**PASS WITH NOTES.** The table names the right pictures, and every row matches the director's answers in add 368. Three things could lead a builder wrong.

Checked at `e893fc9ad`, 26 Dec, park read to add 370: the new block, and all thirteen pictures. No picture changed. Nothing was run in Unity.

1. **Picture 2 gives the old reason.** Its label says "No frost line: it is midnight". The decision is gone all night. A builder who reads the picture may hide the line at midnight only. The block says it counts over the text below; it should say over the labels too.
2. **Picture 9 has a fourth panel, 300 m, marked "MY IDEA".** The table names the whole picture as the range. It should say: the first three panels now, the fourth later.
3. **The open list leaves out two things from further down the page:**
   - Rivers and ponds are not drawn. Nobody has decided whether the map shows them.
   - On a windy day the heights are 15, 40 and 110 m. Nobody has decided whether the line moves with the wind.

**Holds up:**
- Pictures 1, 2 and 3 show no machines. Pictures 1, 4, 5 and 6 show one line with teeth by day. Picture 2 and panel A of 12 show none.
- Pictures 7, 8, 11 and panels B and C of 12 are rightly kept out.
- "I know of no decision on the numbers themselves": I know of none either.

**For the Lead:** his yes to all contours from the start replaces the old rule that ground he has not walked stays dark. That closes one of my older questions.

**Update, 26 Dec:** all three notes are settled on the page at `cb5d71b10`.

---

## Older check

### Check: UI-MAP-HEAT-1 version 3

**PASS.** The missing con is on the page, in the weak points and in question 1.

Checked at `1c7795b2d` on main, 25 Dec. Read: the changed lines only. No picture changed. Newest park note: add 230.

- The minutes in the suit (3.2 and 4.3 at 19:00, 1.9 and 2.8 at 21:00) are as in SYS-COLD-GATE-1.
- The sleeper at 335 m and 5.1 minutes, and the 10 m ground at 101 m and 2.5 minutes, match my earlier count.
- The pick is now A: no line at night. That is the UI Designer's pick, not a decision. The director still chooses.

## Older check

# Check: UI-MAP-HEAT-1 version 2

**PASS WITH NOTES.** All eight notes are mended. The new choice C needs one more con before the card goes up: at night the ground below the line is not safe either.

Checked at `78500ae94` on main, 25 Dec, no park note after add 229. Read: the changes in the page and the script. Opened: pictures 11, 12 and 13.

## Findings

1. **Choice C draws a safe side that kills him.** SYS-COLD-GATE-1 (the night table) gives the suit at 0 m, away from a fire: at 19:00 warmth is gone after 3.2 minutes and he is dead after 4.3; at 21:00 it is 1.9 and 2.8. The picture shows the whole valley, hundreds of metres, as the warm side of the line.
   - The line counts height on a slope of 1 in 4. The valley is flat, so the way is much longer.
   - From his fire on this map the nearest 10 m ground is 101 m away in a straight line. There and back is 1.5 minutes, plus one minute there: 2.5. At 21:00 his warmth lasts 1.9.
   - The sleeper at -14 m lies on the warm side, 335 m from his fire. There and back is 5.1 minutes. At 19:00 he is dead after 4.3.
2. **So "the line always means the same thing" is not true on this ground.** By day in the suit the valley floor is no danger (23 minutes at 0 m). At night the distance from a fire decides, not the height. The page names two cons for C, but not this one.
3. **Choice A and picture 2 are not touched by this.** For B the same con holds, more strongly.

Holds up: 25 m, 10 m and none are as in SYS-COLD-GATE-1. The windy heights, the 1 in 4 slope, 120 m, 337 m, 305 m and the 15 degrees are right. Picture 13 shows the small fire as the page now says. "In made clothes I have no evening height from Systems" is true: the page gives only minutes there.

Not proved: the cost of counting the line again as the hours pass (the page says so), and any other seed.

For the Lead: question 1 on the card should carry note 1, or he chooses between three lines without knowing that the low ground kills at night too.

## Older check

# Check: UI-MAP-HEAT-1, the map as contour lines and heat

**PASS WITH NOTES.** The look follows his points of 25 Dec and the ground is real. Notes 1 to 3 should be on the page before the card goes up: they change what he answers about the frost line.

Checked at `4e65497e8` on main, 25 Dec, park read to add 229. Read: the page, the script, his points (`reports/shared-memory/map-heat-points-and-contours.md`). All ten pictures opened. The ground, the shares and the distances I counted again from `ground_seed1.npz`.

## Findings

1. **"At night there is no frost line in any clothes" is not true by the page's own meaning.** By day the line means "up, one minute, and back". By that meaning SYS-COLD-GATE-1 (line 78) has a night height for the suit: 25 m at 19:00, 10 m at 21:00, and none at midnight. The page changes to "no ground is warm enough" for the night. So the line has two meanings, and question 1 is asked on the wrong one. Picture 2 carries the same sentence.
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
