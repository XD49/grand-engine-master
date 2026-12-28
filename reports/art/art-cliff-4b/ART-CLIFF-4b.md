# ART-CLIFF-4b: a third rest in way B, and calmer paint

Page: `ART-CLIFF-4b_sheet.png`. Files: `ArtSource/Props/CliffKit/v08_game/`, the same folder as before.

**What changed in files that were already taken**

- `Cliff_Hand_B1`: new shape. `B2` and `B3`: the same shape, but the picture lies on them differently. **Take the new FBX of B1, B2 and B3 together with the new picture.**
- `Cliff_Hand_A1`, `A2`, `A3` and both cones: the same shape. Way A has a new picture. The cones' picture only has a new name.
- Pictures: `CliffRead_A`, `_B`, `_Cones` are gone. `CliffRest_A`, `_B`, `_Cones` replace them.
- All other files are untouched.

## Cons first

1. **From far, both ways are much harder to see.** About half is left at 150 m and about a quarter at 75 m. This is the price of the calmer paint.

   | Lighter than the wall beside it, in steps of 255 | Before | Now |
   |---|---|---|
   | Way A, 150 m, day fog | 6.9 | 3.6 |
   | Way B, 150 m, day fog | 6.2 | 3.2 |
   | Way A, 75 m, day fog | 7.4 | 2.1 |
   | Way B, 75 m, day fog | 7.1 | 1.7 |

   How I measured: the mean grey of a strip 5.2 m wide down the way, minus the mean of two strips of wall 12 m wide, starting 8 to 10 m from its middle, ledges included.
   The Checker compared the way with the wall right beside it and finds less at 150 m: 5.9 to 1.7 for way A, 5.7 to 1.7 for way B. That is less than a third left. Trust that number more, because the eye also compares neighbours.
   All of this is with my old, too thin fog. See ART-CLIFF-5.

   At 75 m the white treads still show one by one. At 150 m I would not count on the paint at all. ART-CLIFF-1e tries shape instead.
2. **Way B looks a little less like slanting ramps.** It now has three level rests and five slanting steps.
3. Some light snow patches still sit on the upright rock. I kept them so the way looks broken and not clean.
4. All pictures are Blender, not the game.

## The new rest

- It is 5.3 m up and level. It takes the place of the slanting ramp that was at about 5.5 m.
- It is 5.9 m wide. Typical depth is 1.7 m, the deepest spot 3.0 m.
- Way B's level rests are now at 5.3, 10.9 and 16.8 m.

## Tests, on the solid shapes read back from the FBX files

| Test | Result |
|---|---|
| Way B and way A, reach 3.2 m and 2.9 m | both reach the top, no floor outside the way |
| Steep walls, ledges, corners and ends | no bare-hand way found |
| Neighbours meet | worst gap 0.000 m |

Not tested: lying snow, his jump, the game's own ledge finder.

Rebuild: `v09_rest/way9.py`, then `v08_game/game.py`, `check8.py`, `v09_rest/render9.py`, `sheet9.py`.
