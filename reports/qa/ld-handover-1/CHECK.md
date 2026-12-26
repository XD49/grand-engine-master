# Check: LD-HANDOVER-1, the 12 km land as a build spec (Level Designer)

**PASS WITH NOTES.** The numbers match the tools. One missing direction could give a mirrored mountain, and one line calls approved things undecided.

Checked at `c56bba574`, 26 Dec, park read to add 345: `README.md` and `massif.md`, compared with the tools' code formula by formula, and part of section 6 against the game at `3c907c0f7`.

1. **`massif.md` line 17 does not say which way u runs.** The code uses u = dx·sin(a) − dz·cos(a), where a is the mountain's bearing from the middle of the world. The point lists have signs in u. A coder who guesses wrong builds the mountain mirrored, with the pocket and the gate on the other side.
2. **`README.md` line 24 lists approved things under "Not decided, do not build on it".** The brief the director approved on 26 Dec has them (`DECISIONS.md` line 27, `story-holy-foundry`):
   - Works sleep near and run at the rim.
   - The front lies in five layers, in one main valley.
   - The eight boss biomes are daughter foundries (`DECISIONS.md` line 29).

   What each daughter makes by name is still open, as the page says. `FOUNDRY-RULES-1` has the same wording at lines 32, 65 and 154. If the Lead reopened them, the page should name where.
3. **The crown-sight rule leaves out a part.** The code does not count the last 480 m before the top. The page does not say so, and a coder's count would come out different.
4. **Two terms of the place search are missing.** The code takes up to 0.12 off for a long walk to an off-path place, and it keeps at most 120 candidates there.
5. **±19° should be ±20°.** The code turns the wall by 0.35 rad.

**Holds up:**
- `massif.md` otherwise matches `make_massif.py`: shapes, noises, seeds, slopes, floors, cuts and point lists.
- Steps 1, 6, 8 to 13 match their scripts, apart from the notes above.
- On the 50 maps I find the summit at 1024 to 1079 m and 4.4 to 8.2 ha in one piece, tier 4 at 10.5 to 16.4 km², the least sub-biome at 1.15 km² and the smallest largest patch at 33 ha.
- The first line says this is not the game's land.
- In the game: 512 cells of 9.77 m, the 5000 m stop, 1000 m of drawn far land, 8 tries, and `ValleyNet.cs` last changed 17 December.

**Not proved, and the page says so:** the same land on two machines, and full draining on these 50 lands. Nobody has rebuilt the mountain from the page.

**Not checked:** the rest of section 6, and every formula in the "kind of place" table of step 9.

**For the Lead:** are the sleep rule, the five layers and "all eight" open again, or approved as the brief says?
