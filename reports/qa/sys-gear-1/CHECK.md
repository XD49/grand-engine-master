# Check: SYS-GEAR-1 version 2, crafting and gear in tier 1

**PASS WITH NOTES.** All ten notes of the first check are worked in; one number in question 3 must be mended before the director reads it.

Checked at `e6929101a`, 25 Dec 2026.

1. **Question 3 contradicts itself** (line 134). It says "the lower half of tier 2's height, about 140 to 175 m". Tier 2 runs from 95 to 191 m, so its middle is 143 m. 140 to 175 m is almost all in the upper half. Either the words or the numbers are wrong.
2. **The tab still gives tier 2 as a height only.** Beside the wind cell it says "Tier 2 begins about 95 m up". The page and the picture now also give the 1.5 km on foot.

**Holds up:**
- My own count gives the same: 4 and 7 sieges, 6 and 11 trips, and all three changes on lines 104 to 107.
- The new windy column matches `cold_out.txt`, which I reran for the first check.
- The pilot at 25 to 45 m and the wreck at 80 to 110 m match `ld-cliff-free-1`.
- Questions 1 and 4 now say what is decided. Question 3 no longer treats the boss as a lock.
- "Armour's first step is in tier 3" matches the director's yes of 19 Dec (`balance-tiers-coop-decisions`).
- I opened both pictures. Their numbers match the page.

**Not checked:** `test.py` was not rerun, and the Google tab was not compared with the copy. The 8 to 10 magazines in one siege are Systems' own count, and the page now says so.

**For the Lead:** questions 1, 2, 4 and 5 can go to the director. Question 3 can follow once its line is mended.

---

## Older check
### Check: SYS-GEAR-1, crafting and gear in tier 1

**SEND BACK, for the page's words, not its sums.** The counts repeat, but the pilot stands at a height the approved plan does not have, and two of the five questions are partly decided already.

Checked at `5ccaedb6a`, 25 Dec 2026, against the park up to add 252. Line numbers are in `SYS-GEAR-1.md` unless a file is named.

1. **The pilot's height is wrong, and it breaks step 3.**
   - `gear_plan.py` (row "suit") and the picture put him at 50 to 62 m.
   - The approved card has him at 25 to 45 m (`ld-cliff-free-1/README.md:77`, 90). SYS-COLD-GATE-1:18 says the suit must lie at 45 m or lower.
   - The page's own table gives warm clothes 50 m up and back (line 97), and 40 m on a windy day. So by its own numbers he cannot fetch the suit at 50 to 62 m on a slope of 1 in 4.
   - I found no source for 50 to 62 m.
2. **Question 4 is partly decided.** The director, 25 Dec: "things found only high up are needed for weapons" is one half of the two tracks (`two-tracks-up-and-out`). Still open: the aircraft gun part itself, and whether the slots are what needs it.
3. **Question 1 leaves out the rule it bends.** The same decision says cores **from far enemies** are needed for heat gear. The lining takes a near core. Line 14 says so, but the question he will read does not.
4. **Question 3 and line 13 treat the boss as a lock on the land.** On 25 Dec it was decided that he lives in his own biome and is not a guard at a pass (`stage-unlock-is-a-boss`). What is still open is only how far tier 1 gear should carry him.
5. **Tier 2 is not only a height.** The rule is far AND high: 1.5 km on foot and 95 m up (`ld-biome-1/12km/README.md:47` at `64146ad14`). The page and the picture name 95 m only. Those borders also belong to the new land, which is not in the game, and the page does not say so.
6. **The flashbangs in the dearest way pass his limit.** It makes 12 flashbangs. He carries two at most (decided 23 Dec, `the-watcher-idea`). They are 3 of the 9 cores: with one set, the dearest way is 7 sieges and 11 trips. The page does not name the limit.
7. **The windy day is given only for the full set** (line 106). In the suit alone he gets 110 m up and back (`cold_out.txt`, wind 2.0). The high wreck lies at 80 to 110 m, and the cheapest way goes there with one piece of lining, 120 m. That margin should be on the page.
8. **The bot's 11 tries say little about how often a siege fails** (line 27). Those runs had no ammo box at the sleeper. In the 10 that were written up, 5 died with an empty rifle, 2 froze and 2 fell to a patrol (park add 125, 131). The director also said on 25 Dec that bots do not judge the loop.
9. **Line 50 says the tab names height and distance for each costly part. It does not.** The lining and the flashbangs say only "a sleeper", the charger's part has neither, and the high wreck has no distance. The two-tracks note asks for both on every recipe.
10. **The list left out on purpose (line 52) is not complete, and gives no reasons.** Not named: modifiers on found clothes and guns (24 Dec), and gear that widens the map's heat range (25 Dec). Binoculars are named, but the director asked for them after his play on 24 Dec.

**Holds up:**
- My own count gives the same: 4 and 9 sieges, 6 and 13 trips, and all three changes in the table on lines 83 to 88.
- `cold.py` rerun gives `cold_out.txt` line for line.
- The prices of the warm clothes, the pickaxe, the magazine and four flashbangs match the decisions. The game has a box of 10 at every sleeper (`CrashWatchPatrol.cs:130`, 144 at `498873ce1`).
- I opened both pictures. Their numbers match the page.
- Questions 2 and 5 are not decided anywhere I can find.

**Not checked:** I did not rerun `test.py`, which needs Excel, and did not compare the Google tab with the copy. I found no source for "the first play used about 8 to 10" magazines (`gear_plan.py`), and the need for new magazines hangs on it.

**For the Lead:** please hold the five questions until 1 to 5 are mended.
