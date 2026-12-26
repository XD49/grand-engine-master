# Check: LD-LOOK-1, Rock Wall as a third tier 1 landform, and the rail's steepness (Level Designer)

**PASS WITH NOTES.** The split and the rock table match my recount of the stored numbers. But the 250 m of room is now too small for the compound Art has drawn, and the fog claim is wider than the count.

Checked at `c190d24a6`, 26 Dec, park read to add 429. I recounted all 50 seeds from `numbers.json`, read the new tools, measured walls and rivers again on the stored lands of seeds 1, 5, 12, 30 and 42, and opened both pictures.

1. **Room for 250 m is not enough for Art's compound.** Art's layouts need a circle of 251 to 320 m, 288 on the middle seed; none of 40 fits in 250 m (`art-compound-1`, `ec6f87501`). So "45 of 50" holds for a 250 m circle, not for the drawn compound. This page was made before Art's number was on main.
2. **"Looks different in fog" holds for about half the places.** More than 15 % rock in fog: 35 of 77 Rock Walls, 11 of 92 Cuts. 13 Rock Walls show under 5 %. The page gives the "one in three" only for a clear day.
3. **Rivers run close to her, and the page does not say so.** In `rock_wall.png` a dark river line runs down the wall and past the post. On the five seeds I measured, 16 of 19 Rock Walls have a river within 125 m of her, so inside a 250 m circle. The Cut and Still Lake have it too, less often: 23 of 41. Whether stations still find room is in the compound test, which I did not run again.
4. **"Today 331 of 1158" and "today 11 km" cannot be checked from the page's files.** `rail_grade_14_6_2_2` holds only the new split.

**Holds up:**
- 45 of 50 seeds in both splits; Cliff Top 0, River Fork 13 and 14, Knolls 0. All 24 fit on 50 and 46 seeds. Four seeds are six, four, four; seed 42 has one Rock Wall.
- Rock in view: 21, 10 and 0 % clear, 13, 5 and 0 % in fog, and 51 of 77, 20 of 92, 7 of 83. From the stored rows.
- Every Rock Wall on my five seeds measures 30 m of bare rock or more. The rule uses land and seed only, no chance and no hand-made place.
- Rail: 34 lines on 13 seeds steeper, 6 gentler, one reaches 25 %, 179 of 1179 lines at 25 %, no seed's worst grade changes, 6 km over 15 % on the middle seed.
- First line, weak points first and the picture labels are right.

**Not checked:** the rock share on 16 of the 18 seeds. I drew seeds 1 and 5 again from the land, and all 30 places come out the same. "Only 2 of 22" Cliff Tops, "none on 10 seeds" for Knolls and the 9 and 25 m fall of her ground are not in `numbers.json`. Any seed's picture but 1.
