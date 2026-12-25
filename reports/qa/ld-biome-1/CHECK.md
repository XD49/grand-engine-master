# Check: LD-BIOME-1, four tiers with sub-biomes by rule, 20 seeds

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
