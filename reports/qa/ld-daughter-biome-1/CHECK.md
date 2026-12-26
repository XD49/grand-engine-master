# Check: LD-FORTRESS-1, mended after my notes (Level Designer)

**PASS.** All five notes are settled. With the floors set by the whole terrace, 24 daughters still fit on all 50 seeds at 40 degrees, in all three splits.

Checked at `c2f27edc7`, 26 Dec, park read to add 438. I recounted the tables from `numbers.json`, except the slope shares. I ran `daughter_place.py` again on seeds 6, 27 and 38 and got the same places. I measured the ground under all 1,200 daughters of 14 / 6 / 2 / 2 with my own script, and opened both fortress pictures.

Two small lines are left. Neither changes a count.

1. **"At 40 no spot under a fortress is over 40" holds under the stations, not under the whole terrace.** On 9 of 169 fortresses some terrace ground is steeper than 40, on 3 steeper than 42, 43.9 at worst (seed 46, Lone Hill). At most 1.5 % of one fortress is over 42. A post there would meet the bare rock.
2. **LD-LOOK-1's fortress counts are older than this mend.** The rows "a fortress allowed too" (42 and 43 seeds) and "only Art's fortress" (32 places) were made before the new floor rule (`b38c89845`, the rule came with `49bc3b224`). They need a new run or a line. The 39 seeds with Art's compound do not use the fortress.

**Holds up:**
- Fits: 1 / 39 / 50 / 50, 2 / 42 / 50 / 50 and 12 / 49 / 50 / 50 for 25, 35, 40 and 45 degrees. None on level ground. At 35 every "does not fit" is proved. At 25, 19 seeds are only "not found", in each split.
- The hill through the floor: LD's tool finds 0.2 m at most, my coarser one 0.7 m. Before the mend it was 12.5.
- Compound steps: 7 m at the middle, 24 m at worst, over 10 m on 240 of 1,031 (my script says 234). 19 compounds with ground over 3 m above both floors, 6 m at worst: my script now gives 19 too.
- 90 of 1,200 less clear, on 48 seeds. Wall climbs and posts by landform match.
- Rail: 32 without on 22 seeds, 208 lines at 25 %, 77 of the 166 fortresses with rail. Old places: 77 of 79, and 1,163 of 1,200.
- Systems' 35 and 42 are on the page, and that 45 needs more than posts. The pictures name the 40 degree limit. Art's slag is named as not counted.

**Not checked:** the rail tool was not run again.

**For the director:** 35 or 40 degrees. At 35 the 24 fit on 39, 42 or 49 of 50 seeds, by split. The posts are long at both, 38 m at worst.

---

## Older check

### Check: LD-FORTRESS-1 and the mended LD-DAUGHTER-BIOME-1 (Level Designer)

**PASS WITH NOTES.** The fit counts are right and now hold the wall, the gates and the rail yard. But "nothing has to be cut" is not true for the fortress yet.

Checked 26 Dec 2026: `3f53b37fa`, park read to add 430. I recounted the tables of parts 1 to 5 from `numbers.json`, except the slope shares. I ran `daughter_place.py` again on seeds 4, 27 and 38. I measured the ground under all 1,200 daughters of the 14 / 6 / 2 / 2 split at 40 degrees. I opened the four pictures. This is the study land, not the game's.

1. **The hill comes up through the fortress floor on many places.** The tool sets each terrace at the highest ground under its stations, not under the whole terrace. I measured the whole terrace on all 169 fortresses. The ground stands more than 2 m over the floor on 56 of them, more than 5 m on 28, and 12.5 m at worst (seed 6, Lone Hill).
   - So those floors must go higher on longer posts, or the ground must be cut. "Nothing has to be cut" stands on `foundry-rules-1` and "No digging has to be done now" on this page.
   - The seeds that fit may change when the floor is set by the whole terrace.
2. **The pick of 40 degrees goes against Systems, and the page does not say so.** SYS-POSTS-1 sets 35 degrees for what the world builds. It also says that from 42 degrees the ground is bare rock and a post does not go in. So the column for 45 degrees needs more than posts. The page names only the Lead's 35. The director's question should show both.
3. **The steps inside a compound have no size** (weak point 4). The largest height between two joined stations is 7 m at the middle compound and 24 m at worst. It is over 10 m on 248 of 1,031. On 17 compounds the ground in a yard also stands more than 3 m over both floors beside it.
4. **The pictures show the 45 degree case, not the 40 of the pick, and do not say it.** The Lone Hill picture says the wall climbs 99 m. The table gives 89 m as the worst.
5. **Slag is not counted.** Art's fortress has a slag tip outside its right wall and the compounds have slag heaps on both sides of the wall. The page should say that their ground was not looked at.

## Holds up

- The seeds that fit: 0 / 1 / 38 / 50 / 50, 0 / 2 / 41 / 50 / 50, 0 / 11 / 49 / 50 / 50. Every seed that is said to fit has the right split and all eight landforms.
- The places for each tier, and 17 and 20 on level ground.
- Every "does not fit" at 35 degrees is proved. At 25 degrees 19 seeds of each split are only "not found", as the page says in words.
- My three seeds came out the same as the stored ones.
- 94 eased on 48 seeds. 42 without rail on 28 seeds, by landform as listed. 202 lines at 25 %, and 68 of 166 fortresses.
- Wall climb and posts by landform, 2 to 6 fortresses, and 11 without asking for few.
- The 79 old places: 77 now hold a whole drawing, and 1,165 of all 1,200.
- The second look: 3.8 % of the ground over the limit, 8.7 degrees over, ice on four walls, 1501 m, 902 m and 922 m.

## My older notes

The wall, the rail yard, the 79 places and the climb are settled. The old cut step is gone, and note 1 above takes its place.

**LD-CROWN-2 and LD-CROWN-1:** mended. The deep dip is written as decided, "closed at 2.45 m" is said for seed 1 only, and `Banded` is in the code where the page says.

**Not checked:** the walk up a fortress on this ground, the view, and anything in the game.

---

## Older check

### Check: LD-DAUGHTER-BIOME-1, the daughter as a compound (Level Designer)

**PASS WITH NOTES.** Every table matches my recount. But the count holds no wall, no gate and no rail loading, so it does not yet show that 24 walled compounds fit.

Checked at `70117648d` and `1be4d568b`, 26 Dec, park read to add 420. I recounted all 50 seeds from `numbers.json`, read the tools, opened the three pictures, and ran the page's own drawing rule on all 1,200 places of the 14 / 6 / 2 / 2 split at 250 m. This is the study land, not the game's.

1. **The wall is missing, and the page says "No line, no wall".** Decided on 26 December: "I think the whole compound is walled up. So entering is entering the walled compound" (`one-building-kit`, add 414). The note there makes the wall the edge of the biome.
   - The page puts her edge at the border of her 15 ha and lets the snow fade out. No picture shows a wall or a gate.
   - A wall on the 250 m circle would climb a lot: 78 m between its lowest and highest point at the middle The Cut, 95 m at Lone Hill, 122 m at Wind Gap. At the middle Still Lake a third of it stands on ice. A wall close round the stations would climb less. Neither is counted.
2. **Rail loading is missing too.** It is the director's requirement (add 415). No plot is kept for a loading yard or a track, and the 40 m yard is for the fight. The page says the rail is not counted again. It does not say that the compound now needs it inside.
3. **"Fits" means enough plots in the circle, not a compound that can be laid out.** The page says its drawing found room for only 8 of 12 stations on two of four Lone Hills. On all seeds the same drawing rule fails to place 12 on **79 of 1,200 places, on 44 of 50 seeds**. On 22 places it finds fewer than 8.

| Landform | Fewer than 12 stations drawn |
|---|---|
| Long Spur | 18 of 50 |
| Wind Gap | 11 of 50 |
| White Table | 7 of 50 |
| Lone Hill | 25 of 198 |
| Great Step | 8 of 102 |
| Closed Bowl | 3 of 50 |
| Still Lake | 5 of 350 |
| The Cut | 2 of 350 |

   This may be the drawing rule and not the land. The page should say which.
4. **The digging on Lone Hill and Wind Gap has no size on the page.** The tool lets a station plot fall 14 m and the yard 24 m before the cut. The middle Lone Hill comes close to both: its worst plot falls 13.8 m and its yard 22 m. The page says only "its own cut step". The decided step was one for the whole building.
5. **The climb is not only on those two.** 53 of the other 902 places climb more than 20 m between their stations: up to 109 m at White Table, 86 m at Long Spur, 60 m at Closed Bowl. Weak point 2 names two landforms only.

## Holds up

- All fit counts: 37, 37 and 43 seeds at 150 m, 50 everywhere at 200 m and 250 m, and 50 with 3 m or 6 m of slope.
- The most per tier, least and middle, and that every one of these is proved.
- 377 and 352 of the first 400, 12 eased places on 10 seeds, six in each tier on 5 seeds, no seed without cutting.
- 57 to 64 m on the middle, 145 m at worst.
- Patrols within 1 km of home: 15 % on the middle seed, 46 % at worst, by my own count.
- 1025 m is right after the correction.

**Not checked:** the view, and whether her dark ground looks right.
