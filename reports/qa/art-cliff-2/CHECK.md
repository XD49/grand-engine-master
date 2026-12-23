# Check: ART-CLIFF-2, steep cliff pieces

**PASS WITH NOTES.** I ran Art's test again and it gives the same result: no hold for bare hands outside the shelves.

Checked at `a03e68a81`: the page, the sheet, the models and `check2.py`, run again in Blender. Not run in Unity.

1. **"No way found" is a Blender result.** The game's own ledge finder has not seen these pieces. The page says so. A Coder's test in the game must come before the line is built on it.
2. **Snow can break it.** By Art's own sum, about 2.4 m of snow at the foot puts the first shelf in reach. LD-CLIFF-2 now plans snow cones at the hand ways, and keeps row 1 ledges away from them. The game's drifts at the other shelves are untested.
3. **Small: the sheet and the page give the first shelf two heights.** The sheet says 5.75 m, the page 5.6 m. My run gives 5.6.
4. **Small: the warning about Shelf_2 is weaker on the sheet.** The page says never in the bottom row, because bare hands can take it there. The sheet only says "row 3 only".

Holds up:
- 0 holds outside the shelves on every wall, corner and end in the test.
- Shelves: 5.6, 11.75 and 17.93 m up, and 3.1 to 3.65 m deep. That meets the 3 m LD-CLIFF-1 asks for.
- All 14 straight ends match.
- The sheet says the pictures are Blender and not the game.

LD-CLIFF-1 is still a proposal. The closed line waits for the director.
