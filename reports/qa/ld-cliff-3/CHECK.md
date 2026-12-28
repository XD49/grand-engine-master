# Check: LD-CLIFF-3, the cliff line on the 8 km land

**PASS WITH NOTES.** Every number I ran again came out the same. Four things the reader needs are not on the page.

Checked at `77cb4f67e`. I ran `cliff8.py` again on my own copy of the six lands, added tests of my own, and opened all six maps. No Unity.

## Notes

1. **On seeds 1 and 4 a large part of the "open slope" is too steep by the script's own test.** The page calls it "a slope he can walk, 350-520 m wide". The script counts the share of it at 25° or less:

   | Seed | 1 | 2 | 3 | 4 | 5 | 6 |
   |---|---|---|---|---|---|---|
   | Good part of the open slope | 62% | 80% | 92% | 55% | 82% | 92% |

   The director chooses between closed and open with this page. He should see that row.
2. **"The first gate is only 7-8 minutes away" comes from a rule, not from the land.** The script allows no gate nearer than 700 m on foot (`cliff.py` line 5). At 1.75 m/s that is about 7 minutes. In the same way, no hand way may stand nearer than 250 m, and the page gives 251-313 m as a result. LD-CLIFF-1 names both limits. This page's list of rules does not, and its pick "closed" rests on the first one.
3. **The first land is about half an eighth.** It is the low ground joined to the crash:

   | Seed | 1 | 2 | 3 | 4 | 5 | 6 |
   |---|---|---|---|---|---|---|
   | First land, km² | 2.9 | 3.1 | 2.4 | 3.0 | 2.9 | 2.9 |
   | Share of all land | 6% | 6% | 5% | 6% | 6% | 6% |
   | Low land elsewhere, km² | 3.3 | 2.9 | 3.0 | 2.6 | 2.8 | 2.9 |

   - The "low land elsewhere" lies 1.7-2.6 km from the crash and gets no cliff line. On the maps it has the same colour as "above the line".
   - LD-CLIFF-1 had a row for the size of the first land. This page dropped it.
   - LD-CLIFF-1's reason for the eighth was "every seed gives the same amount of first land". It now goes from 2.4 to 3.1 km².
4. **Some hand ways stand on ground that falls too much for their own five pieces.** Rule 5 asks for level ground over 16 m, but the five pieces are 40 m long. On 14 of the 72 hand ways the ground changes by more than 2 m along them (4, 3, 2, 1, 2, 2 on seeds 1-6). The worst is 4.4 m, on seed 4. The page's own limit for a step is 2 m. So these need shaped ground first, or they fall away.
5. **Two parts of LD-CLIFF-1 are not run again, and the page does not say so:**
   - the first coal below the line, on ground the sledge can use;
   - the second line, where climbing gear counts.
6. **Seed 1's longest walk leaves out the worst places.** The 73 minutes count only places that a gate leads to. The 10% of fault 4 have no walk at all. Please say it at the table.

## Your four questions

- **The lowest eighth, only inside 800 m:** right, and needed. With all land counted, the line would sit at 1, 10, 1, 5, 10 and -3 m over the crash. That matches rule 1.
- **Five straight pieces, 10-15%:** the count is right. See note 4 for the level.
- **The walk-round minutes:** all the same as mine. See note 6.
- **526-639 steps:** the same as mine, about one for every 4 or 5 columns. The page already calls it an estimate.

## Holds up

- Line length, columns, corners, gates, hand ways, walks, and both versions: the same on all six seeds.
- "The open slope takes away reasons to climb" is true on every seed. On seed 2 it is small, 51% to 48%.
- 6-7 million triangles fits Art's 2,700 a column.
- "Not built" stands on the page and on each map.
- The question to the director names the choice as open. The records say the same: his wish of 14 December is still not settled.

## For the Lead

Closed or open is the director's. Please show him note 1 and note 2 with it.

## Not proved

Snow, load and wind in the walking times, and anything in the game. The page says so.
