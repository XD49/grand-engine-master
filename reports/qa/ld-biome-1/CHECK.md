# Check: LD-BIOME-1 at 12 km, second version, 13 sub-biomes

**PASS WITH NOTES.** Every count repeats. But the summit is not in tier 4, and the claim that seven sub-biomes cannot be missing is not shown.

Checked at `f947e824e`, 25 Dec 2026, park read to add 243, `reports/level/ld-biome-1/12km/`. It is a study on the 12 km land, not the game's land.

1. **The top of the mountain is tier 3 on 19 of 20 seeds.** I looked up the tier at the summit. Tier 4 asks for 4.5 km on foot, and the walk to the top is mostly 3.2 to 4.4 km. On 11 seeds the summit even belongs to "High basins", the gentler half of tier 3 (2, 3, 5, 7, 10, 12, 13, 15, 17, 19, 20). So the tower, his final destination, stands in easier ground than boss 4. The page does not say it. Boss 4 stands 289 to 406 m up, far below the top.
2. **"The other seven cannot be missing" is not shown.** Far valleys and Far hills need ground more than 4.5 km away on foot. Upper valleys and High ridges need tier 2 ground more than 2.3 km from the top. Both are fixed limits in metres, just as for High basins and High walls. Rank only shares out the ground that such a limit leaves. All 13 are on all 20 seeds, but that is a count for each of them. My own older checks made this mistake too. Add 241 asks for a guarantee on 50 seeds, so it matters now.
3. **The patch limit is passed about 30 times on every seed.** The page says it "does not always fit". Without Storm coast and Tier 4, 590 patches over 20 seeds are larger than 64 ha. Of the ground in Far valleys, Mountain foot and Broken foot, half or more lies in such patches.
4. **Boss 2 and boss 3 stand where the walk limit begins.** The page says so in words. In numbers: each is within 250 m of the near end on 13 of 20 seeds. So "in order of distance" comes from the limits, which are not decided.

**Holds up:**
- I ran `biomes12.py` on all 20 seeds. My seed 1 is the same as `seed1.json`, and my counts from the 20 files give the table of the page.
- The four patches wider than 1.5 km are right: seeds 3, 8, 10 and 18. The largest is 214 ha, or 1.65 km.
- Boss walks and gaps are right, with 507 m as the smallest step from boss 1 to boss 2. All four are reached on foot on all 20 seeds.
- Bosses 3 and 4 are within 3 km of the top on all 20 seeds (at most 2,993 m).
- Storm coast is 26 to 33 % of tier 1. Tier 4 on the giant is 53 to 84 %.
- The rail text now gives the worst seed.
- The two decided questions are marked as decided.
- I opened all three pictures. They match the page, and each says it is not from the game.

**Corrections on the older pages, read again:**
- LD-BIOME-1 at 8 km: `rim.json` gives 56 % and 69 %, and seed 19 has its line. All fine, but it says rank keeps Upper valleys and High ridges safe, as in point 2.
- LD-SIZE-1: my eight notes are worked in. The build times fit `starts.json`. The Valheim counter is in git, but nobody has run that copy.

**Only a proposal, not decided:** names, tier steps, walk limits for bosses, 450 m, 2.3 km, 4.5 km and 6 %. The page says so.

**For the Lead:** may the summit with the tower lie in tier 3, below boss 4's tier? If not, LD-GIANT-4 needs it as a rule.

---

## Older check: the first 12 km version

### Check: LD-BIOME-1 at 12 km, four tiers with sub-biomes by rule

**PASS WITH NOTES.** The counts are right. Both questions for the director are already answered, so they must not go to him again.

Checked at `309d07fec`, 25 Dec 2026, `reports/level/ld-biome-1/12km/`. It is a study on the 12 km land. No newer park note than add 240.

1. **Both questions are out of date.** He decided them on 25 Dec: "Bosses are met in order of distance from the start. The storm coast (the outer rim) is its own sub-biome." (`DECISIONS.md`, park add 236). The page still calls the order "my pick for question 1".
2. **The seed with 35 m between boss 1 and boss 2 is seed 1, the seed in the pictures.** The page says only "on one seed". Its table rounds both walks to 2.5 km. The exact walks are 2,469 and 2,504 m. The gap is small on more seeds: 153 m on seed 6, and under 600 m on six of 20 (1, 6, 8, 10, 15, 17).
3. **"The heart is the point deepest inside the boss's own biome" is not what the script does.** `biomes12.py` takes the deepest point inside the allowed walk. So the band sets the place. Boss 3 is within 250 m of the near edge of its band on all 20 seeds, and within 10 m on 13 of them. The order holds because of these bands, which are the Level Designer's own numbers.
4. **"That is why none can be missing" is true for seven of the eleven.** Storm coast, Mountain foot, tier 3 and tier 4 have fixed limits in metres. For those four it is a count on 20 seeds, not a guarantee. This was note 3 at 8 km too.
5. **The 1.5 km limit on patches is passed often.** The page says "where one fits". But Far hills reaches 324 ha on one seed, which is 2.0 km across. The limit is broken by 15 patches of Far hills and 14 of Far valleys over 20 seeds.

**Holds up:**
- I ran `biomes12.py` on seeds 1, 9 and 17. The results are the same as the Level Designer's files, byte for byte.
- From the files of all 20 seeds: patch counts, areas, tier 4 on the giant (49 to 86 %), storm coast as 26 to 34 % of tier 1, and all boss walks.
- No biome is missing on any seed, and nothing rolls whether one exists. This fits "by rule and seed only".
- All four bosses are reached on foot on all 20 seeds, in order.
- My old notes on the far boss 1 and on the steepness of the rail are fixed.
- I opened all three pictures. They match the page, and each says it is not from the game.

**Only a proposal, not decided:** the names, the tier steps, the boss bands, the 450 m, 650 m, 2.3 km, 4.5 km and 6 %. The page says so.

**For the Lead:** his target for a common patch was 600 m, up to 1.5 km. The page says plainly that it gives 0.9 to 1.4 km.

---

## Older check: the 8 km page

### Check: LD-BIOME-1, four tiers with sub-biomes by rule, 20 seeds

**PASS WITH NOTES.** The counts are right, but both questions for the director showed only half of the facts.

Checked at `aa0100598`, 25 Dec 2026. It is a study on the 8 km land. The world is 12 km since today (park add 234), so every count has to be made again.

1. **Boss order: the tier 1 boss is behind more than tier 2.** The page says only that the tier 2 boss is nearer than the tier 1 boss. The tier 3 boss is nearer too, on all 20 seeds. The tier 4 boss is nearer on 9 of 20 (seeds 5, 8, 9, 10, 14, 15, 17, 19, 20). On those seeds the first boss is the farthest walk of all. Weak point 3 and question 1 should say this.
2. **The outer rim is mostly Far low land, not only Valley floor.** The page gives 56 % of Valley floor within 600 m of the storm (I get 57 %). Far low land has 69 % there on the middle seed, and more than half on all 20 seeds. So a storm coast (question 2) would also take most of Far low land. That is the harder ground and the home of the tier 1 boss. The page does not say so.
3. **"That is why none can be missing" is true for five of the nine.** Valley floor, Open slopes, Low ridges, Upper valleys and High ridges are ranked and cut into shares. Far low land, Mountain foot, tier 3 and tier 4 have fixed limits in metres. For those four, "never missing" is a count on 20 seeds at 8 km, not a guarantee.
4. **The rail text gives the steepness of seed 1 only.** `numbers.json` has more. The line to Low ridges is steeper than 6 % on up to 16 % of its length (seed 17), and on more than 3 % of it on 9 of 20 seeds. Open slopes reaches 9 % on seed 18. The page says only "at seed 1 the lines are gentle".
5. **Two numbers have no file in git.** These are the 56 % at the rim, and that seed 19 has no start that passes the rules. I recounted the first. I did not check the second.

**Holds up:**
- I ran `biomes.py` on seeds 1, 7 and 19. The results are the same as the Level Designer's files, byte for byte.
- From the files of all 20 seeds: patch counts, areas and common patches for all nine biomes, and the start's sub-biome (Open slopes 15, Low ridges 5).
- No biome is missing on any of the 20 seeds. Nothing in the code rolls whether a biome exists. This fits the decision "by rule and seed only" (memory biomes-by-rule-in-four-tiers).
- "Reached only by hand climbing" is right: 4 seeds for tier 3 and 6 for tier 4, seed 1 among them. No boss heart is out of reach.
- Seed 1 is the same land as in LD-GIANT-2.
- I opened all three pictures. They match the page, and each says it is not from the game.

**Only a proposal, not decided:** the names, the 700 m, the 4.5 km, the 2.3 km, the 6 %, and all tier steps. The page marks the first four and the 6 % as its own choice. It calls the tier steps the map he liked, but the steps themselves are still open.

**For the Lead:** the director decided both questions during this check (park add 236): bosses in order of distance, and the storm coast is its own sub-biome. Two results for the redo at 12 km. The tier 1 boss must come nearer than tiers 3 and 4 too, not only tier 2. The storm coast takes most of today's Far low land, so its harder ground and its boss place need a new home.
