# Check: LD-BEAT-4 version 2, how many interesting things are needed

**PASS.** All six notes are worked in, and the new numbers agree with the new data.

Checked at `6d16efea0`: the page, the picture, `count.json`, `kinds.json`, `land.json` and the script change. I worked out every table again from the data. I did not run the land again for this version, and I did not run Unity.

**One small point:** the picture still says "1 in 5 is tall or lit". The page says that tall alone does not work, and that K19 and K20 would need a glow. If the picture goes out alone, that line must go with it.

**Holds up:**
- 34 per square km with no light and 29 with 1 in 5 lit, both for things 3 m high. The other rows, the front half, the walks, the repeats and the stretches agree too.
- The longest single stretch near 65% is 27 minutes, on seed 3.
- The whole-land numbers now rest on a file.
- The numbers for Art's real sizes, 34 and 39, are the ones from my count.

**Still open, and the page says so:** all round him or only in front, who carries the light, and the cost of 1,400 to 1,650 things. Nothing was tried in the game.

---

## Older check

### Check: LD-BEAT-4, how many interesting things are needed

**PASS WITH NOTES.** The tables are right and answer the director's question. But "about 28 per square km" holds only if 1 in 5 things is lit and the rest are 3 m high.

Checked at `f095c3962`: the page, the picture, `count.json`, `kinds.json` and `beat4.py`. I worked out the tables again from the data, and ran part of the count again on the Level Designer's land files with other walks, view and sizes. I did not run Unity.

1. **The short answer is the lit case. Without light it is 33, not 28.** The page itself says that light at 150 m is not tested in the game.
2. **3 m is taller than most of the placeholders.** 12 of Art's 20 are 2 m or lower. With Art's real sizes and the game's 70 degree view I get about 34 per square km for 65%, and 39 if the four glowing ones do not show from afar. The page says "a higher number" and gives none. So the placeholder walk will feel emptier than this page's 28.
3. **The page and its picture do not agree on what is lit.**
   - The page says that the lit 1 in 5 must come from people's things, and names two: K09 and K10. That is 1 in 10 of the 20 kinds.
   - The picture gets to 1 in 5 by counting K19 and K20, the giant tree and the ice pillar, as seen from 150 m. The page says that these do not show there.
   - In Art's placeholders K17 to K20 glow, all four of them nature. K09 and K10 do not.
4. **"The worst 1 km walk has about 12 minutes" is an average.** In the data the longest single stretch is 22 minutes at about 75% in sight, and 27 at about 69%, both on seed 3 with 1 in 5 lit.
5. **The light widths are for a view of 60 degrees.** With the game's 70 it is 2.9 m at 150 m and 3.9 m at 200 m, not 2.4 and 3.2.
6. **Two numbers have no file:** the share of gentle ground (0.32 to 0.38), and the dry land of the whole map (49.5 square km). The 1,400 for the whole land rests on both.

**Holds up:**
- All rows for 60, 65 and 70%, for walks, stretches and kinds, to within 1.
- With 70 degrees the main number hardly moves: 33 for none lit, 29 for 1 in 5. My earlier warning that this would change it was too strong, because a 3 m thing is lost in the fog first.
- Other walks than the page's give the same 28 to 29. These arrangements were not picked for their result, as in LD-BEAT-PLACE-1.
- Only interesting things count, as the director ruled. The first line names the land. The weak points come first.

**For the Lead:** the number that went to the director in chat, 28, needs "if 1 in 5 is lit" beside it. Whether "in sight" means all round him or in front is his to say: in front it is about double.

**Not proved:** anything in the game, the noticing rule, the light, and the cost of 1,400 things. The page says so.
