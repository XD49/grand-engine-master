# Check: ART-MM-3

**PASS WITH NOTES.** The textures match the table. The open problem is the dark wall by day, and the report says so first.

Checked: `reports/art/art-mm-3/` at `47d1c4ea2` (report, four sheets), all 128 px pictures measured, `rockColour` in the game's settings.

1. **The day request is still not met** (line 6).
   - `military-painted-metal`: by day "it must not looks too contrast".
   - The estimate is wood 42, stone 36, steel 42 against snow at 178.
   - The report says this. The page he would see, `_4_Game_Day_Estimate.png`, has no line saying it is a problem.
2. **The day estimate is older than the Unity result.**
   - MAT-WALL-2 (`3199acb52`) measured steel at 41 without the day lift and 79 with it.
   - Wood and stone have no figure with that lift. "Twice the light" (line 6) is a different fix.
3. **Sheets 1 to 3 show no cons.** They are only in the text.
4. **The spread range is not right for stone** (line 30: "17 to 28 in the dry pictures and 18 to 24 in the frosted ones").
   - I measure dry `StoneBlock` 16.3, `StoneColumn` 15.9, `StoneWall` 16.3.
   - Frosted `WoodBark` is 24.8.
5. **"The same at 10 m in thick fog" has no distance on any picture** (line 7). I cannot check the 10 m.
6. **The stone wall's thickness is a suggestion, not a decision** (line 55: wall 0.5 m, column 0.65 m).
   - The report says "my suggestion".
   - `wood-and-building-rules-12-18` leaves the way stone joins open.

Matches: all twelve average colours, metal 0, 128 px, the terrain rock colour, six sticks per wall cell, and the order wood, stone, steel. "Nothing was tested in Unity" is said (line 16).
