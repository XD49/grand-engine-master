# Check: ART-CLIFF-11, drifts for the wall ends

**PASS WITH NOTES.** The walking table is right. But it tests walking only, and his bare hands get him up every one of these banks.

Checked at `187ea5b8f`: the page, the sheet, the scripts and the four files. I ran `walk16.py` again, also with steeper limits. I ran no Unity.

1. **With his hands he can get to the top, with or without the drift.** The director decided on 22 Dec: "we should be able to climb to 60 degree from the start". The game today lets him use his hands from 42 to 50 degrees, on rock and on loose snow (`MoveSettings.cs` lines 102 and 113). The same test with other limits, highest point he reaches, top about 24.7 m:

   | End | 42, the page | 46 | 48 | 60 |
   |---|---|---|---|---|
   | West, left (S) | 0.7 m | 6.8 | top | top |
   | West, right (W) | 8.4 | 14.4 | top | top |
   | East, left (S) | 5.9 | 17.3 | top | top |
   | East, right (W) | 4.9 | 14.4 | top | top |

   - The plain bank gives the same at 48 and 60. So the drift did not cause it.
   - The hole is in LD-CLIFF-TEST-2 too, line 119. **I passed that page and missed it.**
   - I did not count stamina.
2. **The page asks only about a "jump and grab" on the rocks** (fault 4). The snow itself is the easier way.
3. **At 46 degrees the drift helps him on three of the four ends.** East left goes from 10.4 m to 17.3. West right goes from 9.3 to 14.4, and East right from 8.5 to 14.4.
4. **The solid shapes are the full models,** 6,196 and 8,568 triangles. The page names it under Files, not as a cost.

**Your question about the test:** the angle, the grid and the front start are done as the page says. My run gives the same numbers for all four ends.

**Holds up:** the triangle counts, the sheet and its label, and the cut in the crash view (the page says it).

**For the Lead:** must the wall ends stop his hands too? If yes, 46 degree banks cannot do it.

**Not proved:** the game, jumping, and the way round behind the bank.
