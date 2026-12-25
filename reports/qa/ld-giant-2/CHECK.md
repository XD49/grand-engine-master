# Check: LD-GIANT-2, the giant as a wide massif

**25 Dec, page read again at `309d07fec`: all six notes are corrected.** The ruling on parts drawn by hand is still open with the Lead.

**PASS WITH NOTES.** The land counts are right, and the main answer holds: the massif gives far more high ground. The page needs corrections on the highest flat place and on which picture to judge. One point needs the Lead's ruling.

Checked at `06a4efd15`: the page, `numbers.json`, the scripts and all nine pictures. I counted seeds 1 to 5 again with my own code on the Level Designer's 4 m height files. Newest park note: add 232.

1. **On four of five seeds he cannot walk to the flat place in tier 8.** I tested the middle of the widest one on each seed. On foot he reaches it only on seed 4. On seeds 1 and 3 the narrow way leads to the top but not to this flat place: he reaches 17 % and 21 % of tier 8. With hands he reaches it on all five. The picture `flats_seed1.png` says "Enough room for a siege at every height", and the page does not say that tier 8 takes climbing.
2. **The first picture shows the widest view of the five.** Question 1 tells the director to judge by it. Seed 1 is 79.5° wide on the skyline, and the others are 48.5 to 69°. Its start is also the nearest to the top: 2.7 km, against 2.9 to 3.2 km. The page's tables have the numbers, but nothing beside the picture says so. The picture is 62° wide, so it also cuts the mountain off.
3. **More than the cliff band is drawn by hand.** `make_massif.py` holds fixed coordinates for the ridges, two basins, a shoulder, a high shelf and two flat steps "for tiers 2 and 3". They are the same on every seed, turned and bent. The page says this in weak point 6, but asks only about the cliff band. See "For the Lead".
4. **The Watcher stands lower on four of five seeds, and the page does not say so.** Its foot goes from 388 to 271 m on seed 1, 392 to 216 m on seed 2, 342 to 249 m on seed 4 and 269 to 220 m on seed 5. On seed 3 it goes from 216 to 224 m. The page says only that it sees a little less.
5. **The cold is left out.** At the game's 0.06° per metre (LD-TIERS-1), the large basin at about 420 m is 25° colder than the start, and the top is 45° colder. The page offers this ground as room to build.
6. **Small: the middle ground loses 7 to 9 points, not 6 to 9.** The five numbers are 7.2, 8.3, 9.2, 7.2 and 8.3.

Holds up:

- Land over 286 m came out the same on all five seeds: 19.1, 20.3, 18.8, 19.3 and 20.5 %.
- So did the ground reached on foot (within 2 ha), the flat ground, all 40 "widest flat" numbers and the highest point on foot and with hands.
- The way to the top on seeds 1, 3 and 4 is narrow, as the page says. When I close the ground within 4 m of a slope he cannot walk, he stops at 644 to 655 m.
- "Nearly all of it is this one mountain" is right: 930 of 960 ha on seed 1, and 94 to 99 % on every seed.
- With the switch off the land is the same byte for byte. The page's message claims seed 1. I found it on all five.
- The script in the repo gives exactly the `ValleyNet.cs` that was used.
- The other four shapes: the shares over 286 m and every fault in the table match my count on the 9.8 m ground.

Not proved: the number of ways into the basins, which the page itself calls rough; the skyline degrees and the Watcher's sight, which I compared with `numbers.json` but did not run again; and that he would walk to the top on every seed without the cliff band. That run is not in `numbers.json`.

For the Lead:

- Is a drawn mountain allowed? On 24 Dec it was decided that no closed cliff line, gates or hand ways are planned into the land. On 25 Dec the director chose the massif, with high basins. I am not sure whether flat steps drawn for tiers 2 and 3 fall under the first or the second.
- The numbers are for 8 km. World size is open again (add 232), which came after this study.
