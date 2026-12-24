# Check: SYS-WRECK-4, the suit is the ticket

**PASS WITH NOTES.** All four scripts repeat exactly. The main result holds: in the suit he lives all 36 walks, without it he dies on all 36. But the sums use a stronger wind than the page says, and the 3 m/s day breaks a decision.

Checked at `9cbf8db9e`: the page, the sheet, the four scripts and their outputs. I ran no Unity.

1. **A 3 m/s day kills him on low ground, and that is against a decision.** "No cold by day on low ground (once clothed)" (DECISIONS line 155, `free-day-hard-night`). The page has him dead at the crash after 6 minutes in made clothes. It lists that as wanted and does not name the decision. A second note, from 13 December, says the starter area always has its tuned mild weather (`cold-zero-rule`).
2. **The game has no such day.** The day wind is fixed at 1.2 m/s. SYS-WRECK-3 says so (line 12), this page does not. So section 4, how he reads 2 and 3 m/s, needs a changing day wind first. That is a second new rule beside the cliff wind.
3. **The extra wind is not 1.5 in the walks (your point a).** `gust.py` adds it before the growth with height, so it comes out as 1.65 to 1.75. At the seed 1 wreck the sums use 3.15 m/s, the sheet draws 2.9. I counted again with a flat 1.5:

| | As counted | Flat 1.5, as the page says |
|---|---|---|
| In the suit, 36 walks | All live, no health lost | The same |
| Without the suit, 36 walks | All dead | The same |
| Without the suit, 15% faster, seed 3 | Dead | **Lives, 41 health** |
| In the suit at 2.25 m/s, seed 2 | Dead | **Lives, 46 health** |

   So "hurrying 15% does not save him" and "at 2.25 seed 2 kills him" are true only for the multiplied wind. The page must say which of the two it means.
4. **The nights use the other way (your point b).** `nights.py` adds a flat 1.5. The difference is small: a fire without the wreck kills 0.1 minute sooner on seed 1, the rest stays. It should still be one rule.
5. **A fire lit on arrival needs far more wood on seed 3.** The page takes the nearer wreck there. With it he needs 13 to 14 pieces, not SYS-FINDS-1's 8. "1 to 2 pieces more" (line 82) does not cover that.
6. **A small label:** `more.py` prints "until 04:30", but the sum runs to 05:30.

**Your point c, the locked decisions:** I found none that forbids stronger wind above the cliff.
- The decision of 22 December, "NO change to clock, cold rule or wind", is about making the first night harder (`story-v5-rebel-crash` line 78). The first night is at the crash, below the cliff, and does not change here.
- On 13 December the director wanted wind set for each area, harder farther from the start (`weather-system-approved` line 21). That leans towards the rule.
- It is still a new rule, so it is the director's to decide. The page says that.

Holds up:
- The Lead's 1.5 and 2.5 do not make the suit the ticket: he reaches the wreck without it with 91, 80 and 100 health.
- The turn-back table, the nights at the crash, the 4.2 degrees and the other way (air 4 degrees colder, suit +12) match the outputs.
- 8 pieces are still enough from 20:00. I counted 5 to 6 with the stronger wind.

For the Lead: note 1 is a question for the director, if days of 3 m/s are wanted at the crash. Note 3 must be settled before the numbers go on a card.

Not proved: nobody has walked it. The page says so.
