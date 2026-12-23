# Check: ART-CLIFF-1, cliff kit

**PASS WITH NOTES.** The five pieces are as described. They do not yet build LD-CLIFF-1's hand way as shown on the sheet.

Checked: the page, the sheet and the models at `a8f055421`, and LD-CLIFF-1's `README.md`. I ran Art's `check.py` again.

1. **The sheet says "Three rows make a 25 m hand way (LD-CLIFF-1)". That is not what LD-CLIFF-1 asks.**
   - It asks for shelves 3 m deep. The stack has 1 to 1.7 m. The page says so in step 8. The sheet does not.
   - The page and the test say 24 m, not 25.
2. **Moving the rows back does not give 3 m.** Step 8 allows 4.5 m back instead of 4. That adds only 0.5 m, so the shelf is about 1.5 to 2.2 m. The rest must be filled with ground. The page offers it as a choice, but it is needed.
3. **The way up is a different kind of climb.** LD-CLIFF-1 plans faces of 57 degrees, climbed freely, at about 13 stamina. The kit is steep rock with ledges, climbed from edge to edge. So the Level Designer's stamina and time do not carry over. The page does not say this.
4. **Only one order of the three rows was tested:** C, A, B from the bottom, 4 m back. The page tells the coder to change the order in each row. Other orders and the 4.5 m step are untested.
5. **Most of the cliff line has no pieces.** The steep walls for climbing gear are not made. The page says so first.
6. **Some shelf spots in the stack cannot be reached:** 38.2 of 42.6 m² can. The page does not say it.

Holds up:
- My run gives the same ledge areas: 10.2, 8.0, 8.8, 4.1 and 4.1 m².
- All ten ends match exactly. Every piece has a way to its top. The highest step in the stack is 3.1 m, under the 3.2 m limit.

Not proved, and the page says so: Unity, the game's own ledge finder, the 1.2 m of room over a ledge, and snow on it.

LD-CLIFF-1 itself is still a proposal. The closed line waits for the director.
