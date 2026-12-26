# Check: ART-COMPOUND-1, the daughter as a walled plant (Art)

**PASS WITH NOTES.** The rules run and the counts are right. But the size in the table leaves out the wall, the slag climb is not a short way to the heart, and the director's 250 m is not on the page.

Checked at `d6876fe81`, 26 Dec, park read to add 424. I opened all six pictures, ran the layouts for seeds 1 to 40 and the block counts for seeds 1 to 3, and measured the wall and the walks myself. Nothing was run in the game.

1. **"Box round the wall" is the box round the stations.** The wall stands 7 m further out on every side.

| | On the page | With the wall |
|---|---|---|
| Seed 1 | 209 x 198 m | 223 x 212 m |
| Seed 2 | 158 x 204 m | 172 x 218 m |
| Seed 3 | 211 x 207 m | 225 x 221 m |

   The 100 m bar on the pictures agrees with the right column. "150 to 210 m a side" is short by the same 14 m.
2. **The size is decided, and the page still picks one.** The director: "Compound size 250" (`one-building-kit`, add 422). The Lead sent it to Art 13 minutes before this commit. The page says "A larger one adds only empty yard and wall". The rule itself stops at 215 m without the wall (`compound.py`, `plan`).
3. **The slag climb is not "a short way to the heart".** It lands in the lane behind the melt house, and no door opens there. On foot from its inner side to the inside of the melt house I count 371, 264 and 302 m on seeds 1 to 3. From a gate it is 238, 245 and 240 m.
   - The short way is the **low flap**: 180, 130 and 128 m from its inner side. The page does not say so.
   - The test for "the melt house is the deepest place" starts outside the wall and uses only the two gates. It does not try the flap or the climb.
   - I counted walking only, not climbing over the melt house's own 11 m wall.
4. **It does not match the Level Designer's count.** LD-DAUGHTER-BIOME-1 uses plots of 20 m and says: "If Art's stations are wider than 20 m, count again." Nine of the eleven are, up to 45 m. Also, 17 of the 40 layouts do not fit inside a 250 m circle with their wall. The widest needs 299 m.
5. **The walk does not follow the metal, as ordered.** The Lead asked for the spine of rail and metal first, and stations on it in production order. The rules place the walking order first and lay the pipes at the end. Weak point 2 gives the reason. It is the Lead's call.
6. **Three goods have no route, and only one is named.** Weak point 3 names the crates. Systems' list also sends coal to the power house and the melt house, and her finished part back to the loading yard. Neither is drawn or named.
7. **"Indoors and outdoors alternate on any way" is not met** on the way to the heart. Weak point 4 says so. No test looks for it.
8. **The low flap is 1.5 m high.** The Lead's rule is "nothing he walks through under 2.4 m" (add 317). The page names it as the one exception. Systems asks for it too, but no one has allowed it yet.
9. **Still owed, and not said on the page:** the fortress on a 35 degree slope, with its two views, its rule and its counts. It was ordered at 17:06, so this is late news and not a fault.

## Your four weak points

- **The order never changes:** true in the code, `CHAIN` and `SIDE` are fixed. Seeds 1 and 3 do look like mirror images. The director asked for a place "where we dont know what to see next", so this one matters most for him.
- **Power by pipe:** Systems says the power house stands beside the melt house, and her power goes by a cable. In the layouts it stands across the product hall from it, joined by a pipe.
- **The ring:** from above the melt house reads as an eight-sided ring in all three pictures. "No rings on buildings" is the rule, so it is the director's question.
- **The slag climb:** see note 3.

## Holds up

- All 40 seeds end with no fault, 11 on the first full build, 123 thrown away, 122 of them for a pipe. At most 9 % of the next station is seen.
- Blocks, shares, triangles, wall lengths, sensors and chunks are right on all three seeds.
- The wall, the rail gate, the loading yard, the lamps, eyes and ears are there. No written words stand in the scene, and no beam.
- The stations carry Systems' eleven names. The seconds on my machine were 5 to 63 a seed.

**Not checked:** the Blender file, how it looks with merged cubes, and any cost in the game.

## For the Lead

- Does the 1.5 m flap stand?
- May the man's way differ from the metal's?
- The Level Designer needs Art's real station sizes and the wall before the next count.
