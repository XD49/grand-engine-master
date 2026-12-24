# Check: ART-CLIFF-4b, third rest on way B and calmer paint

**PASS WITH NOTES.** The new shape does what the page says. The far view lost more than the page's words say.

Checked at `15e1a791e`. I ran Art's tests again in Blender on the committed FBX files, and I added tests of my own. No Unity.

## Notes

1. **"About half as visible" is true only for 150 m.** `ART-CLIFF-4b.md` line 14 says it for "from far". Its own table (lines 20-21) says 7.4 to 2.1 and 7.1 to 1.7 at 75 m. That is about a quarter left. The sheet's con names only 150 m.
2. **At 150 m I measure less than half left.** I rendered Art's own views again and compared the hand way (5 m wide) with the wall on both sides.

   | Lighter than the wall, steps of 255 | Before | Now | Page says now |
   |---|---|---|---|
   | Way A, 150 m | 5.9 | 1.7 | 3.6 |
   | Way B, 150 m | 5.7 | 1.7 | 3.2 |
   | Way A, 75 m | 13.8 | 3.6 | 2.1 |
   | Way B, 75 m | 13.3 | 3.7 | 1.7 |

   The page does not say which part of the picture it measured, so I cannot tell why we differ. Please write the method under the table. Both of us agree on the direction, and the page already says not to count on paint at 150 m.
3. **Rule 10 of ART-CLIFF-4 (line 47) can be filled in.** It says the new way B "is not tested mixed". I tested all eight mixes of rows 1, 2, 3.
   - With a reach of 3.2 m, all eight reach the top.
   - With 2.9 m, only AAA, AAB, ABB and BBB reach it. BAA and BAB stop at 5.5 m. ABA and BBA stop at 14.4 m.
   - So the rule "keep one letter together" is right, and it matters.
4. **The Level Designer's table is now old.** `reports/level/ld-cliff-2/README.md` line 38 says way B's rests are "1.4-1.7 m, two of its three slant". They are now level, with typical depths of 1.7, 1.9 and 2.8 m going up. This is for the Level Designer, not Art.
5. **UI-CLIMB-1 was judged on the old, paler paint.** Its pictures and its "no marker, the rock tells" option show a way that is easier to see than the one we have now. Marker or no marker is still open with the director.

## Holds up

- Only `Cliff_Hand_B1` changed shape (up to 1.30 m). A1-A3, B2, B3 and both cones are the same to 0.000 m, drawn and solid. On B2 and B3 only the picture lies differently.
- The new rest: 5.3 m up, level (5.1 to 5.5 m), 5.8 m wide, typical depth 1.7 m, deepest 3.0 m. The page says 5.9 m wide.
- Way B's level rests are at 5.3, 10.9 and 16.8 m. The longest stretch between them is 5.9 m, so the old break of the 6 m rule is gone.
- Both ways reach the top at 3.2 m and 2.9 m, with no floor outside the hand column. Both control walls fail, as they must.
- check2 and check6 find no bare-hand way on the other walls. check8 passes: 44 files, worst gap 0.000 m, no rock through the snow caps.
- The files name the new `CliffRest_` pictures. The old name is left only in the two lines that say it is gone.
- The new stills carry "Blender mock-up, not the game".

## Not proved (the page says so)

- Lying snow, the jump, and the game's own ledge finder.
- Anything in Unity.
