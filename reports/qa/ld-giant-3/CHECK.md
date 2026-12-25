# Check: LD-GIANT-3, one new picture, first version against now

**PASS WITH NOTES.** The picture `skyline_pairs.png` and the angles hold up. The two notes on the page from the last check are still open.

Checked at `f9f4bda7e`, 25 Dec 2026, park read to add 245. It is a study on the 12 km land, not the game's land.

1. **The page still does not say how cold the top is.** This was point 1 of my last check.
2. **The page still does not say that the top is tier 3 on 19 of 20 seeds.** This was point 2 of my last check.

**Holds up:** I opened the picture. It shows seeds 1 to 5 in pairs and says it is not from the game. The "now" angles follow from `numbers.json` on all 20 seeds, 16 to 21°. I ran the first version's land again on seeds 1 and 2, and both give 12°.

**Not checked:** the first version's angles on seeds 3, 4 and 5.

---
## Older check

### Check: LD-GIANT-3, second version, the mountain is a giant again, 12 km

**PASS WITH NOTES.** Every count repeats. But the top is now much colder, and the page does not say it.

Checked at `f947e824e`, 25 Dec 2026, park read to add 243. It is a study on the 12 km land, not the game's land.

1. **The cold at the top is left out.** Weak point 4 says "Nothing stops him from the top". It lists stamina and deep snow as not counted, but not the cold. The top is 1023 to 1081 m over the start. By the game's 0.06° for each metre (`coolPerM`, `SnowTestSettings.cs`) that is 61 to 65° colder than the start. The new crown alone adds about 18° to the first version. "Cold is the main gate" (memory cliffs-free-loot-on-cliffs), so the sentence is true for climbing only.
2. **The top is not in tier 4.** On 19 of 20 seeds the summit lies in tier 3, because the walk to it is under 4.5 km. Only seed 9 has it in tier 4. The tower on it is the final destination (memory the-watcher-idea). Neither page says this. See also the check of LD-BIOME-1.
3. **The loss of high ground is told fairly now.** Over 286 m it is 9.3 % on the middle seed and 6.5 % on seed 14. The first version had 8.9 % on the middle seed, so the higher crown gave almost nothing back. The flat part fell further, from 378 to 292 ha. The page compares only with the old closed shape.

**Holds up:**
- I ran `open_count.py` on all 20 seeds. Every value is the same as in `numbers.json`.
- The walk table, the angles, the light numbers and the 12 seeds under 10 % match the file.
- The start has a file now. It shows 19 of 20 seeds levelled, by 7 to 15 m, all on the first land tried.
- The seed 1 files with the new settings off have equal hashes in `starts.json`. I did not build them again.
- I opened both skylines, the map of seed 1 and the light map. Each says it is not from the game. I did not open the maps of seeds 2 to 5.
- My seven older notes are worked in.

**Not proved:** fog, stamina, deep snow and cold are not counted.

**For the Lead:** nothing new. The hand-drawn shape and the new start region are answered in add 241. LD-GIANT-4 already covers the high ground.

---

## Older check: the first version

### Check: LD-GIANT-3, the massif opens toward the start, 12 km

**PASS WITH NOTES.** The counts are right and the pocket faces the start. The page shows the high ground and the shorter walk in a better light than its own numbers do.

Checked at `309d07fec`, 25 Dec 2026. It is a study on the 12 km land. No newer park note than add 240.

1. **The loss of high ground is told from one of the best seeds.** Weak point 1 gives seed 1 only: 13 % of the land over 286 m, and 541 ha of it flat. In `numbers.json` the middle of 20 seeds is 8.9 % and 378 ha. The lowest is seed 14, with 6.2 % and 274 ha. On 13 of 20 seeds it is under 10 %. The massif was ordered because there was too little high ground. The LD-GIANT-2 page gave 18.8 to 20.5 %, so the page must show the 20 seeds here.
2. **"Before" in the walk table mixes two changes, the shape and the world size.** The page says it is the 8 km land. But `numbers.json` also has the old shape at 12 km for seed 1, and the walk there was 4.5 km. So the like-for-like gain on seed 1 is 4.5 to 3.2 km, not 4.8 to 3.2 km. The other seeds have no such count.
3. **"Before, it was 16 to 55 % longer" is only true at 8 km.** The old shape at 12 km on seed 1 was 13 % longer than the straight line. That is inside today's 4 to 15 %. Seed 1 itself is now 5 %.
4. **On seeds 1, 2 and 4 the top stands lower on the skyline than on the land he liked.** This is my sum from the page's own heights and distances. Seed 1 goes from 15.4° to 11.7°, seed 2 from 13.3° to 12.3°, and seed 4 from 14.3° to 12.4°. On seeds 3 and 5 it stands higher. The page does not say it. The two seed 1 pictures show a part of it.
5. **Weak point 4 can be closed.** I counted seeds 6 to 20: bare hands reach the top on all of them. So nothing stops him without gear on any of the 20 seeds.
6. **The levelled start has no file in git.** That covers "19 of 20 seeds" and "7 to 17 m". I did not count them. The claim that seed 1 at 8 km comes out exactly as before has no file either.
7. **The cold is left out again.** LD-GIANT-2 now says the large basin is about 25° colder than the start. This pocket is 303 to 366 m up. By the same 0.06° for each metre, that is 18 to 22° colder. It is the place he walks to first.

**Holds up:**
- I ran `open_count.py` on seed 1 and got the page's numbers.
- I recounted the summit, the highest point on foot and the high ground on seeds 1 and 6 to 20. They match the file.
- Every row of the walk table, the light numbers and the pocket view match `numbers.json`.
- The start sees the light on all 20 seeds.
- I opened all eight pictures. Each says it is not from the game.
- The first line says it is not the game's land.
- The six notes on LD-GIANT-2 are corrected on that page.

**Not proved:** fog, climbing stamina and deep snow are not counted. The page says so for fog only.

**For the Lead:**
- The page says the crown, the pocket and the steps are drawn by hand at fixed places. The decision of 24 Dec says no hand-made plan in the land. The director liked this massif later, on 25 Dec. Your ruling on this is still open from LD-GIANT-2.
- The cliff band waits for his answer on climbing gear.
