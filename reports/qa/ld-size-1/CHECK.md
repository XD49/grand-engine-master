# Check: LD-SIZE-1, Valheim's biome sizes and our land at 8, 12 and 16 km

**PASS WITH NOTES.** The tables recount, but the page leaves out three things that matter for the 12 km decision.

Checked at `af4d58f1d`, 25 Dec 2026. The director chose 12 km (park add 234) before this check was done.

1. **The ground near the start does not stay the same.** The page says the first rings are "alike, not identical", and `three_sizes.png` says the ground within 3 km "is alike on all three". I compared the height files of seed 1. Within 1.5 km of the start, the 12 km land differs from the 8 km land by 48 m on average, start laid on start. From 1.5 to 3 km out it differs by 81 m. The start itself moves about 430 m. Only the mix of low and high ground is alike (rings in `sizes.json`). This matters because the decision note says the start region and first rings "stay as at 8 km".
2. **The tier table hangs on steps the page never names.** The steps are 1.5 / 3 / 4.5 km from the start and 95 / 191 / 286 m up (`cross_count.py`, line 5). They are not decided (memory biomes-by-rule-in-four-tiers). They stay fixed while the land grows. If the distance steps grow with the land, tier 4 at 12 km is 2.5 % of the land in place of 11.4 %. That is about 3 km² and room for 9 patches, not 43. So "Tier 4 gets 43 in place of 13" is true only for these steps.
3. **The "middle patch" is set by the cut at 0.05 km².** The page says the cut is a choice, but not that it moves this column. `valheim.json` also counts patches over 0.01 km². With those in, the middle patch falls from 0.11-0.18 to 0.06-0.10 km², which is 280 to 360 m across. The lower end of "400 to 600 m" comes from the cut. The 600 m figure rests on the other column and holds: with every speck counted it is 540 to 690 m.
4. **The Valheim count cannot be repeated from git.** The page lists tools for our land only. No script for the Valheim count is on `main`, and the viewer is not named. I could check the sums in `valheim.json`, not the count itself.
5. **"Up to about 8 %" for the blurred borders has no number behind it.** `valheim.json` holds the share of blurred pixels (8.7 to 8.9 %). It holds nothing on how far a patch's area moves.
6. **The 16 km view does not say a rule was switched off.** The page says it. `three_skylines.png` says only "a near hill hides it".
7. **"A tower on the top would be seen from a little more" has no number.** No count for a tower is in `sizes.json`.
8. **The start counts and the build times have no file in git.** I confirmed the start counts from the Level Designer's own land files. The build times (7, 17, 33 to 41 s) I could not check.

**Holds up:**
- All three rows of `sizes.json` came out the same when I ran `sizes.py` on the land files.
- Starts: 5 of 5 seeds at 8 km, seeds 1 and 5 at 12 km, seeds 4 and 5 at 16 km.
- The 8 km land is the same file as LD-GIANT-2's on seed 1, byte for byte.
- The Valheim table: shares, middle, usual and largest patches, patch counts, 64 km² for five biomes and 151 km² in all.
- Walking and vehicle times, and room for patches as area divided by 0.30 km².
- 71 % of the land that 16 km adds over 12 km lies more than 6 km from the start.
- I opened both pictures. They match the page, and both say they are not from the game.

**Not proved:** anything at 12 or 16 km on a seed other than 1, except whether a start is found.

**For the Lead:** the note "the start region and first rings stay as at 8 km" (memory island-world-idea) is not what this land does. Is a new start region fine, or must the generator keep it?
