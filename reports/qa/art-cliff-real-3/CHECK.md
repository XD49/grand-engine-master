# Check: ART-CLIFF-REAL-3, rocks with a level foot and the path rule

**PASS WITH NOTES.** Every number on the page comes out the same, and the cons are open. Two facts are missing.

Checked at `78bec446c`: the page, the sheet, and `band.py`, `check.py` and `ledges.py`, run in a copy in Blender 5.1 with seeds 5, 1, 2 and 3. Newest park note: add 172.

1. **With other seeds a new rock shows its open lower edge, and the page does not say so.** Seed 5 has none, as Art told me. Seeds 1 and 2 have one each, seed 3 has two, all of them the new shapes. The worst edge stands 1.2 m over the snow (seed 2). This belongs in con 3: the new rocks, like the clear paths, are proved for this one layout.
2. **"Level foot" is not what the pictures show yet.** In both path 1 pictures and the path 2 picture, the near new rock narrows to its foot. Con 1 says this only of the last picture. The Lead's order was to fix the pointed feet, so this is a part repair. Whether it is good enough is not mine to say.

**The rulings are on the page as the Lead gave them (add 172):** a walkable path is a rule of the world, and the ledge rock at each find is a try he has not seen. The page also says that this drawing does not fully meet the path rule.

**Holds up:** `band.json`, `heap.npy` and `paths.npy` come out the same. 45 rocks gone, 30 new. 235 rocks in the main band and 498 in all, 443,550 and 795,196 triangles, rock hides 0.50. Cut 4.2 m, fill 3.8 m. Both paths clear, floors 3.8 and 3.9 m, 22 and 21 degrees. All five ledges and climbs match. The three other seeds block the paths just as con 3 says.

**For the Lead:**
- The card art-cliff-real-3 went up at about the same time as this commit. Please look that it shows the new sheet: the numbers, the three new shapes and the path rule changed.
- Question 2 on the page asks him if the paths may be this easy, because they skip the climbing. The path rule is your ruling, so his answer can still change it.

**Not proved:** Unity, the speed, climbing or walking in the game, other land. I did not render the pictures again.

## Older check

# Check: ART-CLIFF-REAL-3, the seven repairs

**PASS.** All seven points from the last check are on the page or on the sheet.

Checked at `61d2dbc66`: the page, the sheet and the change in `sheet_band.py`. Newest park note: add 169.

- The hand-typed path starts, the layout that holds for one seed only, the 41 to 42 degree feet, the 3.7 m of fill and the way path 1 passes finds 1 and 2 are all said.
- The old climbs for all five places are the same as in the table of ART-CLIFF-REAL-2.
- The page's first line and the line over the whole sheet say that this is Blender, and land not in the game yet.
- The other numbers on the page are unchanged, and I ran them again last time.

**For the Lead, still open:**
- Are paths a rule of the world, or only part of this drawing? This one is the director's. The page's question 2 asks only if two are enough and if they may be easy.
- May the rule put a ledge-rich rock at each find?

**Not proved:** Unity, the speed, climbing or walking in the game, other land. I ran no script again this time.

## Older check

# Check: ART-CLIFF-REAL-3, big and small rocks, and two paths

**PASS WITH NOTES.** Every number I ran again came out the same. Three things about the paths are missing from the page, and the director should know them before he answers.

Checked at `40bec878b`: the page, the sheet, and `band.py`, `check.py` and `ledges.py`, run in a copy in Blender 5.1. Newest park note: add 168.

1. **The two paths start at points typed in by hand, and the page does not say so.** `band.py` has the starts (196, 137) and (172, 152) in the code. From there a line climbs 19 degrees "whatever the hill does under it" (its own comment), and the land is cut to fit. The standing decision is no "hand ways planned into the land". The newer word is "some forming a path", said about rocks. How far it goes is not decided, see below.
2. **The rule does not keep a path clear by itself.** I ran `band.py` with two other seeds. The paths stay the same, because no seed moves them. The rocks change. With seed 1, rock blocks path 1 at one spot. With seed 2 it blocks it at 13 spots, and the narrowest floor is 0.0 m. The page says "none" and lists "other pieces of land" as not checked. It does not say that the clear path is one lucky throw.
3. **Path 1 passes both finds of the main band.** It comes within 6 m of find 1, about 7 m below it, and within 8 m of find 2, about 9 m above it. His decision is loot on the cliffs, as places worth climbing to. The page asks about easy paths, but does not say that they lead to the loot.
4. **The feet of both paths lie on steep snow.** The land at their first points is 41 to 42 degrees. "Up through the band" is right, "from the valley" is not shown. The test covers only the line itself.
5. **The fill is higher than the page says.** The page says "about 3 m". `band.py` prints 3.7 m, with the drifted snow counted.
6. **"Before" for place 3 is given, the other four are not.** The ledge table has no old column.
7. **The line that this land is not in the game stands under the picture, not first.** On the sheet, only the first picture says "Blender, not the game".

**Con 1, the hanging feet:** named openly on the page and on the sheet. `check.py` finds no open lower edge over the snow on any of the 513 rocks. So the points are the shape of the foot, not a hole. They also show in both path 1 pictures, not only in the last one.

**Place 3, 9.9 m:** inside the 10 m rule, on paper. With the two other seeds it is 3.8 and 2.1 m, so it is this throw and not the place.

**Holds up:** `band.json`, `heap.npy` and `paths.npy` come out the same. 234 rocks in the main band and 513 in all, 427,029 and 803,520 triangles, sizes 0.16 to 2.93, rock hides 0.57. Paths 219 and 128 m, climbs 75 and 37 m, 22 and 21 degrees, floors 3.5 and 4.3 m. All five ledges and climbs match. The sheet shows before and now from the same place, as a fair pair.

**For the Lead:**
- **Do paths belong to the rule of the world, or only to this drawing?** If the game cuts paths into the land, that is a new rule beside "no hand ways". This one is the director's.
- **Still open from last time:** may the rule put a ledge-rich rock at each find?

**Not proved:** Unity, the speed, climbing or walking in the game, other land.

