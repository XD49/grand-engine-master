# Check: ART-ROCK-1 v2, seven cover rocks

**PASS WITH NOTES.** All six points are answered on the page at `fbec50805`. One stays open, and the page names it.

1. **Whether he is seen under an overhang is untested.** The coder steps now ask for it.

Fixed: the sheet gives the hidden ground for sunk rocks (5.2, 4.9, 4.3, 4.4 and 0.3 m²), the same as the page. The 19 and 36 degree angles are in a table. D's width is right. Coder step 1 points to the new snow.

The heights are settled: LD-ROCK-1 v2 (`374f0870f`) uses Art's own seven rocks. So con 10 can go.

Decided on 24 Dec: the look is approved, and crouching helps him hide. So con 4 changes once the code lowers the test points. Until then the low rocks still hide nobody.

---

## Older check: ART-ROCK-1, seven cover rocks

**PASS WITH NOTES.** Rocks A, B and C can go to a Coder for a try as the main rock of a group. D and E can only be the second rock, as the page says.

Checked: the page, `ART-ROCK-1.md` and `cover_sunk.py` at `afac368cb`, LD-ROCK-1 (`abac0d082`), and the Watcher's sight test in `GazeRig.cs` at `58383656a`. I did not open the models or run the measurements again.

1. **The hidden areas on the sheet are for rocks that are not sunk.** The sheet says 7.5 m² for A and C. Sunk 0.4 m, as the rule allows, the page's own table gives 5.2 and 4.3 m² for a whole man.
2. **The smaller heights do not match the Level Designer's groups.** His groups also use 4, 2.6, 2, 1.5 and 1.1 m. Art has no rock of those heights. One of the two pages must change.
3. **Overhangs may let the Watcher see through.**
   - The sight line starts 0.4 m in front of him. His body is 0.35 m from middle to edge.
   - Pressed under an overhang, the line can start inside the rock. The game does not count a hit from the inside (`QueriesHitBackfaces` is off).
   - Read in the code, not tested. The Coder should try it on A and B.
4. **"27 degrees, the hardest case" is out of date.** LD-ROCK-1 gives 19 to 36 degrees. The page now has numbers for 35, but only for A, B and C.
5. **"D, widest: 4.8 m" is not explained.** The table says D is 7.3 m wide.
6. **Detail is 60 to 64 pixels per metre.** The rule is 64. The page says so.

Fixed since `a4f173b38`: the page and the sheet now say that the low rocks hide nobody today, because crouching does not count in the code. I read the code and that is right.

Holds up: the cons come first. The picture from the Watcher's angle shows none of the five men, and the one from behind shows all five.

Not proved yet, and the page says so: the look, the collision and the real sight check in the game.

For the director: whether crouching should help him hide.
