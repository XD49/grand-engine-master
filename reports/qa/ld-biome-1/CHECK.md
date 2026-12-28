# Check: LD-BIOME-1 at 12 km, eighth version

**PASS.** The numbers match the data, and the line about large patches now names Storm coast.

Checked at `ab85ba19d`, park read to add 314. I compared the page with its data files, opened the map pictures of seeds 1 to 7, and measured the borders on the 50 finished maps with the LD tool. The land is not the game's land.

**Holds up:**
- Every sub-biome has at least 1 km2 and a patch of 28 ha or more on 50 of 50 seeds. The least are 1.15 km2 and 38 ha.
- The longest straight tier border is 353 m. None is evenly curved for 390 m or more.
- "No border between two sub-biomes is straight for more than 189 m" holds. Runs up to 314 m are in the file, but they pass 189 m only where they touch the summit's edge.
- The 60 erase tests all brought the sub-biome back, and no tier changed.
- 22 of 300 rail lines turn back, on 12 seeds. 19 lines need more than 8 m.

**Not checked:** I did not build the rail lines or the erase tests again, and I did not open the rail picture.

**For the Lead:** this passes `ab85ba19d` only, not the rebuild on your picks (add 314).

---

## Older check

### Check: LD-BIOME-1 at 12 km, sixth version (Level Designer)

**SEND BACK, for one claim, the same as last time.** Tier borders still run as one even curve for more than 390 m, on 50 of 50 seeds. The sub-biomes and the rail hold.

Checked at `a4a77132a`, park read to add 278. I counted all 50 maps and all 300 rail lines again, and opened all three pictures. The land is the 12 km land in the LD tools, not the game's land.

1. **"No border between tiers is ... evenly curved for more than 390 m" is wrong.** The longest curve is 502 to 774 m, middle seed 625 m. The longest is on seed 35. The pushed `border_straight.py` is still the old one that I sent back in `reports/qa/ld-giant-5/CHECK.md`.
2. **How I counted.** The Level Designer's folder holds a repaired tool that is not pushed yet. I ran a copy of it on the finished maps. I tested five of its pieces with my own circle: each lies within 9 to 11 m of it.
3. **The bending still uses the old measure.** So the maps have to be made again after the repair. Then the boss places and the rail must be counted again too.
4. **Small: "85 patches over 64 ha" leaves out Storm coast.** That is one patch of 748 ha or more on every seed. The line should say so.
5. **The boss places have their own faults.** See `reports/qa/ld-giant-6/CHECK.md`.

**Holds up, by my own count:**
- All 15 sub-biomes have 1 km² and a patch of 28 ha on 50 of 50 seeds. The least numbers match the table. None crosses its tier.
- The four tier sizes match. 85 patches are over 64 ha, two of them in tier 4.
- **Seed 1, cuts and pylons:** my shares are within 5 points of the page on all six lines. The least possible height is 7.8 m, and 7.2 m for line B, as the page says.
- 282 of 300 rail lines need 8 m or less, 15.3 m at worst on seed 38. 46 seeds stay within 8 m on all six lines.
- The sharpest corner is 26.6°, a curve of 62 m fits in each, and no line meets itself.

**Read, not counted again:** straight borders (189 m inside a tier, 390 m between tiers) and `erase_test.json` (60 tests).

---

## Older check

### Check: LD-BIOME-1 at 12 km, fifth version (Level Designer)

**PASS WITH NOTES.** Both claims I sent back are repaired. The page's number for bosses near their limit is too low.

Checked at `7e5cc7a9a`, park read to add 259. I counted all 50 maps and all 300 rail lines again with my own code, and opened all three pictures. The land is the 12 km land in the LD tools, not the game's land.

1. **"Within 250 m of the walk limit on 17 and 8 of 50 seeds" counts only the fixed limit.** The page's table gives two limits: 1.5 times the boss before, and a fixed distance. With both, boss 2 is near its limit on 18 seeds and boss 3 on 20. The last version counted both (22 and 24). So the page looks better than it is.
2. **Add 255 and 256 are newer than this page.** The director made the mountain top its own biome, and asked for one or two rare small boss biomes in each tier. So "Dark crown" as a repeating kind, and one boss a tier, are out of date.
3. **The tier borders come from LD-GIANT-5.** They still have even curves over 400 m. See `reports/qa/ld-giant-5/CHECK.md`.
4. **Small: 36 of 300 rail lines turn back by more than 135° within 400 m.** None does it more than twice. They are wide turns, not the old zigzags. The page does not mention them.

**Holds up, by my own count:**
- Borders inside a tier: 189 m at most on 50 of 50 seeds, with every point as a start.
- Rail: 6 % on all 300 lines. The sharpest corner is 26.6°, and a curve of 62 m fits in each. No line crosses itself or comes back beside itself.
- The cuts: 172 lines need 4 m or less, 283 need 8 m or less, 12.6 m at worst on seed 46. 19 seeds stay within 4 m on all six lines, 46 within 8 m.
- Every line ends in the sub-biome it is meant for. The picture now shows every point.
- Every sub-biome has 1 km² and a patch of 28 ha on 50 of 50 seeds. The least numbers match the table. None crosses its tier.
- Each boss is 1.5 times as far as the one before, on foot, on 50 of 50 seeds.
- `erase_test.json`: 56 tests, none short, no tier changed. I read the file and did not run them again. The page says that it tests the rule alone.

**Not checked:** rivers and snow on the rail lines (the page leaves them out too).

---

## Older check
### Check: LD-BIOME-1 at 12 km, fourth version (Level Designer)

**SEND BACK, for two claims.** The borders inside a tier still run straight for more than 200 m. The 6 % rail is reached by zigzags that no train can follow. The 14 sub-biomes hold on all 50 seeds.

Checked at `64146ad14`, 25 Dec, park read to add 248. I opened all three pictures. I counted all 50 lands again from the tool's own files, and built the rail again on seeds 1 to 8. The land is the new 12 km land in the LD tools, not the game's land.

1. **"The longest straight run inside a tier is now 189 m on 50 seeds" is wrong.** `border_straight.py` starts a run only at every second border point (`far()`, `range(0,N,2)`). The bending uses the same measure, so it cures only the runs that the tool can see. I ran the same tool with every point as a start and changed nothing else. The longest run is 196 to 308 m, middle 224 m. It is over 200 m on 49 of 50 seeds. The worst are seed 46 (308 m), 22 (272 m) and 18 (265 m).
2. **The tool's own check could not see this.** The search from a given point is right. The fault is in which points it starts from. The numbers for the third version (277 to 402 m) are lower limits for the same reason.
3. **"No rail line is steeper than 6 %" is true only for a line that zigzags.** The tool walks on a 10 m grid and turns back and forth to spread the climb. On seeds 1 to 8, 22 of 32 lines turn back within about 60 m at least once. Seven lines do it ten times or more. Line B on seed 1 does it 24 times. See the picture.

![Three rail lines with every point kept](rail_zigzag.png)

4. **`rail_seed1.png` hides the zigzags.** The tool keeps every sixth point only (`biomes12.py`, `railway()`). So line B is written as 2.9 km, but the line drawn is about 1.6 km long.
5. **The page says only "tight curves are not counted".** It does not say that the 6 % depends on them. So the steepness and the 4 m cuts are not known for a line with real curves.

**Holds up, by my own count on 50 seeds:**
- Every sub-biome has 1 km² or more and a patch of 28 ha or more. The least land and the smallest largest patch agree with the table.
- No sub-biome crosses its tier.
- The rule stepped in on seed 20 only.
- In `erase_test.json` all 56 tests end with none short and no tier changed. I read the file and did not run the tests again.
- The top is in tier 3 on 50 of 50 seeds, and in High basins on 17.
- Patches over 64 ha: 35.7 a seed.
- Each boss is 1.5 times as far as the one before. All four are on foot. Boss 2 and 3 are near their limit on 22 and 24 seeds.
- The start's sub-biome is 19, 18 and 13 seeds.
- Borders between tiers: 851 m at most, also with every start. The middle seed is 578 m, not 572.
- My notes on "cannot be missing", the summit, the 64 ha and the bosses are worked in.

**For the Lead:**
- Add 248 accepted this page and put `ld-world-5-rail` on card ld-world-1. The rail there is the one in points 3 and 4.
- LD-GIANT-5 asks for tier borders under 400 m. That needs the measure from point 1 repaired first.

---

## Older check

### Check: LD-BIOME-1 at 12 km, third version, 14 sub-biomes

**SEND BACK for one claim.** "No border inside a tier is straight for more than 200 m" is not true by the page's own words. The bosses and the 14 sub-biomes hold up.

Checked at `f9f4bda7e`, 25 Dec 2026, park read to add 245, `reports/level/ld-biome-1/12km/`. It is a study on the 12 km land, not the game's land.

1. **Borders still run straight for 298 to 412 m.** The page says "straight" means within 10 m of a line between two points, and gives 189 m as the longest on 20 seeds. I used that same rule on the same borders. The longest is over 200 m on every one of the 20 seeds, 357 m on the middle seed and 412 m on seed 13.
   - One you can look up: seed 3, Valley floor, near x 6.9 km, y 2.9 km. The border stays within 9.7 m of one line for 400 m. I drew it on the cells and it looks straight.
   - The cause is in `border_straight.py`. It walks along the border and stops at the first point that breaks the rule. One small step in the border ends the run there, although a line to a point farther on fits.
   - The repair in `biomes12.py` uses the same measure, so it cannot see these runs.
2. **The repair shows no clear gain.** With my measure the second version has 329, 339 and 382 m on seeds 1, 3 and 5. The third has 298, 400 and 368 m. So "309 m before, 189 m now" does not show that the borders became less straight.
3. **The borders between tiers are too low on seed 1 for the same reason.** The page's file says 451 m. I find 569 m, which is also over the page's "up to 540 m". The 760 m on seed 8 is right. I measured only these two seeds.
4. **The summit is still tier 3 on 19 of 20 seeds, and the page still does not say it.** This was point 1 of my last check. Only seed 9 has it in tier 4. The tower on it is the final destination, and boss 4 stands in tier 4.
5. **"None of those can be missing" is still there.** This was point 2 of my last check. Far valleys and Far hills need ground over 4.5 km away on foot. Upper valleys and High ridges need tier 2 over 2.3 km from the top. Those are fixed limits in metres too. The Lead has now ordered all 14 by rule on 50 seeds (add 244).
6. **The 64 ha limit is passed 644 times on 20 seeds.** That is about 32 patches on each seed, without Storm coast. The page only says "it does not always fit".

**Holds up:**
- I ran `biomes12.py` on all 20 seeds. My seed 1 is the same as `seed1.json`.
- `border_straight.py` gives the page's numbers on all 20 seeds. The number is repeated, the measure is wrong.
- Every boss is at least 1.5 times as far to walk as the one before. The smallest factor is 1.5002. The smallest extra walks are 639, 1152 and 1767 m.
- All four bosses are reached on foot, stand in their own sub-biome, and 3 and 4 lie within 3 km of the top (at most 2,856 m).
- All 14 sub-biomes are on all 20 seeds.
- Seed 14 has no Dark crown patch of 28 ha. Its largest is 22.5 ha.
- Six patches are wider than 1.5 km. The largest is 243 ha, or 1.76 km.
- The worst rail shares over 6 % are 20, 12, 15 and 3 %.
- I opened all three pictures. They match the page, and each says it is not from the game.

**Not proved:** how a border looks to a player on the ground. Nobody has walked one.

**For the Lead:** the claim is on card ld-world-1. Please correct the card, or hold that line until the new measure. Still open: may the summit with the tower lie in tier 3, below boss 4's tier?

---
## Older check

### Check: LD-BIOME-1 at 12 km, second version, 13 sub-biomes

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
