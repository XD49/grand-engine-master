# Check: LD-GIANT-4, one massif with a broken ridge line (Level Designer)

**PASS WITH NOTES.** Every number on the page that I counted again agrees. The gap right of the crown is not only on seeds 1 and 5.

Checked at `4865b3b83`, 25 Dec, park read to add 247. I read the page, the code change and both number files. I opened four of its eight pictures. I ran my own count on all 20 lands, now and last version. The land is the new 12 km land in the LD tools, not the game's land.

1. **More seeds have the gap right of the crown.** The page names seeds 1 and 5, and add 247 orders the fill for those two. I measured how far the crest drops between the crown and the next block on its right. Seeds 1 and 5 drop 64 and 53 m. Seven other seeds drop more than seed 1:

| seed | 18 | 11 | 6 | 17 | 20 | 12 | 13 | 1 | 5 |
|---|---|---|---|---|---|---|---|---|---|
| drop, m | 137 | 116 | 114 | 86 | 84 | 80 | 73 | 64 | 53 |

   I drew seeds 6, 11 and 18 from the start with the page's own tool. Seed 11 looks like a separate block. Seeds 6 and 18 show a clear notch. The measure is the highest ground within 450 m of the crown's line, so it does not say how deep the gap looks from the start.
2. **On seed 8 the gap is on the left.** The crest drops 104 m there.
3. **"The wall line rises toward the top from both sides" is true on the right only.** On the right the crest near the crown is 122 to 188 m higher than farther out, on all 20 seeds. On the left it is lower near the crown on seeds 1, 2 and 8 (14 to 23 m), and level on seed 4. The middle seed rises 42 m on the left.
4. **Weak point 4 can be a number now.** From the start he sees 5 to 8 % of the ground over 286 m, and 0.8 to 2.3 % of the flat part. In the last version it was 7 to 18 % and 1.8 to 6.2 %. So the expectation is right: almost all the new high ground is hidden. Fog is not counted.
5. **Seeds 21 to 50 have only a yes or no for the pocket.** The share he sees is counted on 20 seeds only. The page says this, but `starts.json` does not.

**Holds up:**
- High ground 16.0 to 21.0 %, middle 17.2, worst seed 14. Flat high ground 852 to 1016 ha. Both are the same in my own count on all 20 seeds.
- The top, how far he gets on foot, and bare hands to the top are the same on all 20 seeds.
- The walks, heights, tiers, light and cold follow from `numbers.json`.
- The tower stands in tier 3 on all 20 seeds. Add 247 now rules tier 4 for the crown.
- 48 of 50 starts are levelled, by up to 17 m. Only seed 34 sees less than 15 % of the pocket.
- With the old switch, seeds 1 and 7 are byte for byte the same as before.
- The wall tops are less even: the crest changes about 20 m for each 40 m of ridge. It was about 9 m.
- My notes on LD-GIANT-3 are worked in.

**Not checked:** the light's share and the walks were not run again; maps of seeds 2 to 5 were not opened; I did not build the lands again from the code.

**For the Lead:** add 247 fills the gap on seeds 1 and 5. Should it be a rule for every seed? By my count seeds 6, 11, 12, 13, 17, 18 and 20 drop more, and seed 8 has it on the left.
