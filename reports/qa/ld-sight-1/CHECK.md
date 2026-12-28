# Check: LD-SIGHT-1, what he sees from the start and the pocket mouth (Level Designer)

**PASS WITH NOTES.** The counts hold. The conclusion about fog does not fit the director's day look, so it must not go into the light talk as it stands.

Checked at `a7d5fc8fd`, park read to add 259. I wrote my own sight count, with a sample every 5 m along each line, and ran it on all 20 seeds. I opened all four pictures. The land is the 12 km land in the LD tools, not the game's land.

1. **"Fog decides if he sees the mountain at all" goes against the director's day look.** On 19 Dec he asked for "silhouettes of every mountain visible" and for low fog that thins with height ("the fog end is not high"). Source: memory `interesting-without-fog`. A cut at 1, 2 or 3 km is a flat wall of fog, so it cannot stand in for that. The table by distance is right as a table of distances only.
2. **"In view" means a man standing there, not the ground.** The tool counts a point 1.7 m over the ground. The page does not say so. A light on the snow needs the ground itself:

| Middle of 20 seeds | Page | Ground only, my count |
|---|---|---|
| Pocket floor from the start | 25 % | 18 % |
| Pocket floor from the mouth | 19 % | 12 % |
| Flat high ground from the start | 1.4 % | 0.6 % |
| All high ground from the start | 6.6 % | 6.1 % |

3. **The same measure is behind the start rule of LD-GIANT-5** (a start must see 15 % of the pocket floor). By ground only, 6 of these 20 starts see less than 15 %, and the lowest sees 9 %.
4. **The page counts the ground at the top, not the tower.** The talk is about the tower's light. With the tool's 60 m tower, I find its top in view on 20 of 20 seeds from both places. 60 m is the tool's guess; the height is not decided.
5. **"To 3 km he sees tier 3 on 19 of 20 seeds" is 20 of 20** in `numbers.json`. Each of the two tier 3 kinds is seen on 19, but not on the same 19.
6. **The test with six spots 50 m aside has no file on main.** I ran it again on seeds 1, 5, 9, 16 and 20. High ground moved by up to 0.9 points and all land by up to 2.3, so the claim holds.

**Holds up, by my own count:**
- My map and the page's map agree on 99.7 % or more of the land on every seed.
- High ground in view: 5.1 to 7.6 % from the start, 3.2 to 7.3 % from the mouth.
- Boss patches: 15, 9, 5 and 0 of 20 from the start, 10, 14, 0 and 0 from the mouth. Boss 4 never shows more than 0.1 ha.
- The top's ground is hidden on seeds 3 and 9 from the start, and on 3, 7, 9 and 16 from the mouth.
- No tier 2 patch of 2 ha is in view within 1 km of the start, on 20 of 20 seeds.
- The mouth is 1.5 to 2.8 km on foot and 167 to 227 m up.

**Not checked:** the walk between the two places (the page leaves it out too). LD-GIANT-6 changes the crown and tier 4, so these numbers will need a new count.

**For the Lead:** add 258 repeats "fog ending at 1 km = no mountain from the start". See note 1 before the fog and light talk.
