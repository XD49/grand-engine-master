# Check: SYS-CLOTHES-CRAFT-1, corrected

**PASS.** Both notes are in, and the new numbers are right.

Checked at `aa53f41d1`: the changes and `near.py`. I ran it again: the same output.

- The windy day is in the table: home before dark on 32 and 21 of 40, dead on the way home on 6 and 12. A slow player on a windy day was counted too: 14 and 30.
- The weak sum is told for both wreck places: 36, 34 and 52 against 92, 35 and 62.
- The page now says that the way home is the danger with the wreck near the pilot.

**Still open, and on the page:** the Level Designer must count the walk from home before a card goes up.

**Not proved:** anything in the game.

---

## Older check

### Check: SYS-CLOTHES-CRAFT-1, version 2

**PASS WITH NOTES.** All five notes on version 1 are answered, and the advice changed for a good reason. Two small gaps are left.

Checked at `9a2958b49`: the page, the sheet and `near.py`. I ran it again: the same output.

1. **The windy day is missing in the new table.** `near_out.txt` has it. With the wreck near the pilot he is home before dark on 21 of 40, not 25. If he does not stay the night, he dies on the way home on 12, not 4. A slow player on a windy day was not counted.
2. **The test of the even slope is only told for the old place.** For the place near the pilot the file has 36, 34 and 52, and the Level Designer 92, 35 and 62. So there it fails on seed 1, and is close on seeds 2 and 3. In all six cases it is on the cold side. The danger may be smaller than the page says.

**Holds up:** every other number in the trip table, 18 and 15 of 40, 8.5 against 3.1 minutes, 37 and 30 of 40 in the torn suit. The sheet says the same as the page. The question names the extra day and the parachute.

**For the Lead:** the page itself says that the card should wait until the Level Designer has counted the walk from home.

**Not proved:** anything in the game.

---

## Older check

### Check: SYS-CLOTHES-CRAFT-1, found clothes and made clothes

**PASS WITH NOTES.** The sums repeat line by line. The danger of the new walk is told too mildly.

Checked at `c0004593f`: the page, the sheet and `sums.py`, which I ran again.

1. **A slow player does not only come too late. He dies.** With 30% slower walking he is dead before the wreck on 18 of 40 seeds, also on seeds 2 and 3 (`sums_out.txt`). The page says only that he is too late on all 40 and must go the next morning.
2. **The warmth of the walk from home comes from the sum that failed its test.** The even slope gives 36, 0 and 28 on the straight way. The Level Designer has 92, 81 and 76. The page leaves the straight way out for that reason, but gives 87, 80 and 60 and "alive on all 40" for the walk from home by the same method. It says "even slope", but not how far off that was.
3. **On a windy day he dies on 3 of 40 seeds.** The page says "on 37" and leaves the rest to the reader.
4. **It pulls against LD-WRECK-SEEN-1.** That page puts the wreck near the pilot. Here he goes home first, so the way from the crash counts, and it gets longer on seeds 2 and 3.
5. **It changes two approved things:** the suit he finds, and the first trip up. The page asks the director, which is right. The parachute that gives cloth is marked as new, but is not in the question.
6. **The straight way in the torn suit is not on the page as a result.** By the same weak sum he dies on 37 of 40 seeds. The tear must be seen before he goes, as weak point 3 says.

**Holds up:** all heights in the table, 8.9 against 2.1 minutes at 80 m, the extra minutes, the 36 of 40 seeds, and the prices from SYS-PRICE-1. It answers his words "many some are crafts". It says that the first sleeper play does not change.

**For the Lead:** the Level Designer should count the walk from home before the card goes up, because the 40 of 40 rests on it.

**Not proved:** anything in the game.
