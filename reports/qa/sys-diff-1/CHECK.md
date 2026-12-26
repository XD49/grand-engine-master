# Check: SYS-DIFF-1, second reading (Systems)

**PASS.** All three notes are mended.

Checked at `d501d577c`, 26 Dec: the page changes only. I did not rerun the script or open the new picture.

- The log is "a few lines", for logs alone, with the 13 seconds. The first group counts 0 / 4 / 0.
- The "over 500" row now has the double climbing cost and the full quote.
- The big one: only "one after every 5 small ones" is the director's number. Its health, speed and bite are stand-ins.

**My own fault:** `DECISIONS.md` said that the big one's numbers were agreed on the board on 24 Dec. My source says only "approved, both yes", and SYS-BRUTE-1 calls its marked numbers stand-ins. I corrected both lines. I did not open the board card myself. Systems read it.

---

## Older check

### Check: SYS-DIFF-1, where the game differs from what the director decided (Systems)

**PASS WITH NOTES.** The 20 rows match the code at `3c907c0f7` and the decisions. The size tag on the log row must change, because it points a coder at the wrong mend.

Checked at `0ca796349`, 26 Dec, park read to add 347. I reran the script, searched the code for the rows, read most of the quoted notes, opened the picture and read the new sheet tab. I ran no Unity.

1. **"A log burns 7 minutes" is tagged "a number" in the table, the count and the picture.** Systems' own SYS-FINDS-2, line 160, says that this is a trap. If all wood burns faster, a thin piece lasts about 13 seconds, and "the 7 minutes must be set for logs alone". The note in the row says that logs alone take a few lines, so the tag should be "a few lines" too. The note also leaves out the 13 seconds. The count becomes 0 / 4 / 0 in the first group.
2. **"Over 500 he is slow" leaves out part of the decision.** Climbing over 500 is allowed at double stamina cost (`inventory-direction-12-16`, line 30). The script counts that number (`pack.climb_x`) as covered, but the page never says it.
3. **Two Systems pages disagree on the big one.** This page says "Its numbers are agreed (SYS-BRUTE-1)", and `DECISIONS.md` says the same. The index still marks its health and bite as stand-ins with "No word of his about this number".

**Holds up:**
- The script passes and rebuilds the same page: 20 decisions, 31 index rows, groups of 4, 4 and 12.
- The two wind heights are right by my own sum: about 22 m on the new curve and about 50 m on today's.
- My word search also found no coal to burn, falling stone, flight suit or small wreck in the game's code.
- The fog try is on `survival/raidlight-1`, switched off, with the waves at 70 to 90 m. It is not in the play commit.
- Both index mends are right. He decided one health and one bite time, not one hurt. "Starts from level 1" is in `raid-never-ends-escape-gym`, 25 Dec. **I had passed both faults in SHEET-INDEX-1. That was my miss.**
- The sheet tab "Nobody decided" holds all 43 rows, and every value equals `CODE-ONLY.csv`. It says that changing a number there does nothing.

**Not checked:** whether the size guesses are right, apart from the log. Decisions without a number, which the page says it does not cover. The "To game" tab.
