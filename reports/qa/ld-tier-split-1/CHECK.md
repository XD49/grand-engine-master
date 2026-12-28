# Check: LD-TIER-SPLIT-1, counted again from the level squares (Level Designer)

**Read again at `70117648d`, 26 Dec: the notes are settled.** The page says what was not tested, counts the eight types on their own landform, and gives the 7 km. The new table is read, not counted again; its totals fit the split. It shows that Long Spur (4 of 50) and Wind Gap (14 of 50) mostly do not stand on their own landform there.

**PASS WITH NOTES.** The five old notes are settled, and every table matches my own count. The notes below are about wording and one table.

Checked at `919b61cb6`, 26 Dec, park read to add 411. I recounted all 50 seeds from `numbers.json`, read the changed tools, measured the rails and the ground again on the stored lands, and opened the new map. I did not run the fit again: my own run on the last check, already from the level squares, gave these same numbers.

1. **The table of three third landforms does not compare like with like.** On the ledge page the Level Designer found that the shape alone was not enough: only 127 of 231 still stood on a ledge once moved to level ground. The ledge then got a test and still fits on 50. The low gap (47 seeds) and the low lone hill (12) never got such a test, and the page does not say so. Their numbers can only stay or fall. The Lead has asked for more candidates (add 411), so this matters now.
2. **"It costs nothing I can count" is not quite what the table shows.** The 250 m rule adds up to 7 km of rail on one seed (seed 4: 6.8 km). The middle seed does not grow. `foundry-rules-1/README.md` has the same words, "at no cost I can count".
3. **Steepness, which the page says is not counted: I find almost no change.** This is the ground under the line, in 25 m pieces, not the rail bed. The share steeper than 25 % is 3.9 % before and 4.0 % after on the middle seed. The worst is seed 8, one point more.

**Holds up:**
- No new daughter breaks the spacing on any seed. The least spare is 1 m, on seed 26.
- The most per tier, the four splits, and the types: seven each on 45 seeds, eight and six on 5. Great Step stands once on 6 seeds.
- Patrols within 2 km of home grow on 30 seeds, by up to 16 points (seed 36). Within 1 km they grow on none.
- The rail: 11 seeds under 240 m before, none after; the nearest is 275 m by my own measure too. No daughter loses her rail at 250 m. At 400 m the Lone Hill on seed 32 does.
- The new map shows 24 places, and the first line says this is not the game's land.

**Not checked:** the picture of any seed but 1. The maps on the rules page are from before the rail rule, and the page says so.

---

## Older check

### Check: LD-TIER-SPLIT-1, more daughters low, fewer high (Level Designer)

**PASS WITH NOTES.** All the fit numbers come out the same on my own run. But the places in the table and on the map break the page's own spacing rule on 47 of 50 seeds.

Checked at `0d2bef653`, 26 Dec, park read to add 407. I read the page and its tools, recounted all 50 seeds from `numbers.json`, ran the fit again on all 50 seeds, and opened `map_seed1.png`. I also re-read the five mends on LD-DAUGHTERS-24.

1. **Daughters stand closer than the rule allows.** The page says all old rules but the six sectors are kept. The spacing rule is 1500 m inside a tier and 900 m across tiers. In `numbers.json`, 125 pairs with a new daughter in them are closer than that by more than 15 m, on 47 seeds.
   - On seed 19 two Still Lakes stand on the very same spot (`18` and `318`). That seed has 23 places, not 24.
   - Next are 569 m on seed 27 and 629 m on seed 1. The seed 1 pair is on the map: the cream 1 beside the red 4.
   - The cause is in `tier_split.py`, function `bad`. It measures from the spot where the landform was found (`z`, `x`). The daughter is then placed on her level square (`at`), which can be hundreds of metres away.
2. **The splits survive this, with one change.** I measured from the real squares and ran the fit again. 14 / 6 / 2 / 2 and 13 / 7 / 2 / 2 still fit on all 50 seeds, also with the 2 km rule. 12 / 7 / 3 / 2 fits on 46, not 47: seed 8 fails too. The least total is 30 and not 29, and 45 seeds hold 32 and not 33.
3. **The positions, patrol and rail numbers and the map need a new run.** They all use the places in note 1. I did not count how far they change.
4. **"It costs nothing" is too wide for the 2 km rule.** All 50 seeds still fit. But the types get less even: without the rule the worst seed has 9 Cuts and 5 Still Lakes, with it 11 and 3.
5. **Patrols within 2 km of home grow on 32 seeds,** by up to 15 points. The table shows the same middle, 31 %, for today and for the pick, so this does not show. Within 1 km none grows.

**Holds up:**
- The table of the most per tier, for all 50 seeds. Every solve was proved best.
- 27, 47, 50 and 50 seeds for the four splits, by the page's way of measuring. The first is from the stored runs, the other three from mine.
- The types table, seven each on 38 seeds, 11 Cuts on seed 44, Great Step once on 7 seeds.
- Every new daughter stands 2 km or more from home, the nearest 2004 m.
- The patrol and rail table matches its data: 11 seeds under 240 m, 22 without a rail, seed 33 at 2 m.
- The page says on its first lines that this is not the game's land.
- **The five notes on LD-DAUGHTERS-24 are settled.** I ran the land test again: the larger grid moved 7 to 24 % of the old square, the river mend 2 % at most. My 31 % on seed 9 counted land only, the page's 24 % counts the whole square.

**Not checked:** the three third landforms (49, 47 and 12 seeds), the rail lines themselves, the 16 eased seeds, and the run that kept the old coast cut on four seeds, which is not in the repo.

**For the Lead:** the choice of split is the director's. Your own view, 12 / 7 / 3 / 2, now needs the other split on four seeds (7, 8, 40, 49), not three. The low ledge would be a ninth type, and the director decided eight.
