# Check: ART-ROCK-1, seven cover rocks

**PASS WITH NOTES.** The five big rocks can go to a Coder for a try. The two low rocks give no cover in the game as its code is now.

Checked: the page and `ART-ROCK-1.md` at `a4f173b38`, `cover.py`, LD-ROCK-1 (`abac0d082`), and the Watcher's sight test in `GazeRig.cs` at `58383656a`. I did not open the models.

1. **The low rocks do not work as "crouching only".** The game tests points at 1.6 m and 0.9 m, and does not lower them when he crouches. So crouching changes nothing today. Whether it should is an open question for the director (LD-ROCK-1). The page and the sheet should say so.
2. **27 degrees is not the hardest case any more.** LD-ROCK-1 gives 19 to 36 degrees within 1 km of the crash. At the steep end the Level Designer's simple shapes hide little more than half of what they do at 25. Art's rocks were not measured there.
3. **The heights do not match the Level Designer's groups.** His page asks for 4, 3.5, 3, 2.6, 2, 1.5 and 1.1 m. One of the two pages must change.
4. **Overhangs may let the Watcher see through.**
   - The sight line starts 0.4 m in front of him. His body is 0.35 m from middle to edge.
   - Pressed under an overhang, the line can start inside the rock. The game does not count a hit from the inside (`QueriesHitBackfaces` is off).
   - Rocks A and B have overhangs. Read in the code, not tested.
5. **Detail is 60 to 64 pixels per metre.** The rule is 64. The page says so.

Holds up: the cons come first. The picture from the Watcher's angle shows none of the five men, and the one from behind shows all five. The hidden areas on the sheet match the table.

Not proved yet, and the page says so: the look, the collision and the real sight check in the game.
