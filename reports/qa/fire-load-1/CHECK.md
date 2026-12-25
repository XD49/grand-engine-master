# Check: FIRE-LOAD-1, the fire's objects made in the loading frame (Coder 2)

**PASS WITH NOTES, as a record.** The page is true to its logs and it says the gain is nothing. The Lead has ruled it left out (add 268), so nothing here blocks anyone.

Checked at `d8a00d2e7` (`survival/fire-load-1`), 26 Dec, park read to add 268: the page, the code change, `checks.txt`, both run files. I worked the numbers out again from all 72 loads. No Unity.

1. **The wrong cause still stands on the older page.** `SNOW-EDGE-2.md:48` says the fire's Update is "building its lights and flames again". This job shows 11 flame sets before and after, in all 72 loads. The branch does not mend that line.
2. **The save "night, 16 raids" has a fire that is almost out.** Its heat is 0.03 kW in every load. The page gives only the heat of the other two saves (174 and 159 kW). So the slow first frame there does not need a big fire, and that fits the page's own doubt about the cause.
3. **"5 to 8 ms" for the bodies is the middle of each set.** Single loads go from 4.7 to 10.9 ms.

**Holds up:**
- All twelve middles in the table agree with the run files.
- 36 loads and 0 exceptions in each run. New way: all bodies there at the end of the loading frame. Old way: none.
- Same number of pieces in every load. The kg differ by at most 0.003, in one save of run 2.
- "Within the noise" is fair: five of the six middles are a little lower, but the single loads overlap.
- The code takes no step of the fire in the loading frame.

**The red lines without an owner:**
- **The world check's second red line is "CLEAR midday", and it has a known start.** `reports/watchbeam/GATES-1.md:38` traces it to `2352dc6b6`, in the Weather code.
- **The crib test:** it is marked "Skipped" in the three stored test files I found (`reports/sleeper1/editmode_*.xml`). They cannot show since when it is red.
- **The "60 m drift window":** I found no older line of it in the reports. Its start is not known.

**Not proved (the page says so):** which part of the fire takes the rest of that frame.
