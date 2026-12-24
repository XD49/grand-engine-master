# Check: LD-TRIP-UP-3 version 3, the first trip on the approved wind curve

**PASS WITH NOTES.** All notes on version 2 are answered. Every count in the big table agrees with `trip_40.json`, and so does the picture.

Checked at `012b9e3cf`: the page, the picture, the data and the script.

1. **The last row is the count that Systems waits for, and it does not agree with Systems.** For "pilot and home, then the wreck on day two" with the near wreck, this page has 35 of 40 home before dusk. SYS-CLOTHES-CRAFT-1 has 25. For today's place it is 36 against 34. The page does not name the difference. Two causes are visible: this page walks the real ground, and he stays 1 minute in the wreck. Systems takes 3 minutes and an even slope.
2. **The same row on a windy day is in the data, but not on the page.** It is also 36 and 35. Systems has 32 and 21. At today's place he freezes on seeds 24 and 32. With the near wreck nobody freezes, while Systems says that 12 do. So the danger of that trip looks much smaller here.
3. **One minute at the pilot and one in the wreck is short for a first visit.** The page names the walking speed as a guess, but not the stay.

**Holds up:** 12 and 25 in one day, 8 and 4 that freeze, 40 and 38 with the night, 9 and 14 on a windy day, 12 and 18 that freeze then, seeds 22 and 23. The page now names the approved two days and asks the Lead.

**For the Lead:** the question on the page is still open: must the trip take two days on every seed? Systems' card can now use the count in note 1.

**Not proved:** anything in the game.

---

## Older check

### Check: LD-TRIP-UP-3, the first trip in one day or two, version of 143bc54fa

**PASS WITH NOTES.** The counts match the data file. But the page argues for more one-day trips, and does not say that the approved trip is a two-day trip.

Checked at `143bc54fa`: the page, `first_trip.png`, `trip_40.json` and `trip3.py`. I recounted from the data file. I did not run the land again.

1. **The approved trip takes two days.** The director approved "a trip of two days, with the wreck unmarked" (`board-answers-12-24-afternoon`, card ld-trip-up-1). The page says "I would keep both rules", because "the near place gives more seeds the trip in one day". It goes from 14 to 27 one-day seeds, which is away from the approved trip. The page must say so. I gave the same note on LD-TRIP-UP-1.
2. **Two of the one-day seeds are not home before 19:00.** Seeds 6 and 37 come home at 19:03 in the file, in both columns. By the page's own words the numbers are 12 and 25, not 14 and 27. The picture shows both seeds blue.
3. **The windy day is counted only on the way up.** The way home and the night on a windy day are not on the page, and that gap is not named. With the near wreck, seed 39 arrives with 32 health and seed 26 with 39.
4. **Seed 2 is not the hardest on a windy day.** The page names only seed 2, with 42 health. Seed 39 (32 health) and seed 26 (39) are worse.
5. **Systems' page gives other numbers for the torn suit.** SYS-CLOTHES-CRAFT-1, line 89, says that he dies on 37 seeds, or on 30 with the nearer wreck. This page says all 40. The Level Designer told me the reason: this count has the walk home in it. The page does not mention the difference.
6. **The table of other curves still has no data file.** Only the row of Systems' curve can be checked. I gave this note on the first version.
7. **The bench row is told for one column only.** "He comes home after dusk, but alive" is true for the near wreck. At today's place seeds 24 and 32 freeze on the way home.

**Holds up:**
- 14 and 27 by the file's own rule, with the same seed list. After dusk but alive 18 and 9. Freezes 8 and 4. A night in the wreck 40 and 38. The bench way 36 and 35.
- The table of heights, the middle warmth of 61 and 84, and the ways home of 8.0 and 6.3 minutes.
- Seeds 1 to 3 in full, except the row without the suit, which this file does not have.
- The torn suit: 18 dead before the wreck, all 40 dead by the end.
- The first line says which land it is, and the curve is now named as approved.

**For the Lead:** still open from before: must the trip take two days on every seed?

**Not proved:** the walking speed, and anything in the game. The page says so.

---

## Older check

### Check: LD-TRIP-UP-3, the first trip on the wind curve

**PASS WITH NOTES.** The answer holds: no place has to move. But the first line is out of date.

Checked at `be1b9d1ad`: the page, `trips.json` and `wreck_places.json`. I could not run `trip1.py`, because the land files are not in the repository.

1. **The curve is decided.** The page says "The curve is not yet decided". The director approved it on 24 December: as today to 20 m, 0.05 m/s more for each metre to 50 m, then flat. The small wreck may lie at 80 to 110 m (`board-answers-12-24-afternoon`, SYS-COLD-GATE-1). So the other four curves are only background now.
2. **The other four curves cannot be checked.** Their numbers stand only in the table. No data file holds them.
3. **The table does not compare like with like.** The windy day is shown for two of the five curves. The gentle curve's windy result, 82 health on seed 2, is only in the text below.
4. **The trip goes straight from the pilot to the wreck in a whole suit.** SYS-CLOTHES-CRAFT-1 proposes a torn suit, which he mends at home first. The page does not say that its sums would change. That suit is not decided.

**Holds up:**
- For the approved curve the numbers match the data files: warmth 92, 81, 35, 76 and 62 at the wreck; dead without the suit at 13:43, 15:38 and 14:25; windy day 52, 63 and 71 at today's places.
- On all 40 seeds the pilot stands at 43 m or lower. The wreck stands at 80 to 106 m today, and at 80 to 107 m at the proposed places.
- The first line says that this is the 8 km land and not in the game.

**Not proved:** the four other curves, the walking speed, and anything in the game.
