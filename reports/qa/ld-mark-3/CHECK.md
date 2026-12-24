# Check: LD-MARK-3, the mast rule as a seed check

**PASS WITH NOTES.** Every count repeats exactly. But the page's rule and seed list are for a hill cut that the Lead has since refused, and the count the Lead chose needs a mast that stands on much steeper ground than 6 m.

Checked at `c6abddf1f` and `ca60dd8ae`: the page, the picture, `mark3.py`, `mark3_read.py` and `counts.txt`. I ran the counting script on the saved results: the output is the same, line for line. I then counted some more limits with it. I did not make the land or test the spots again.

1. **For the Lead: "16 of 40" and "stays up to 6 m higher" do not fit together.** The ruling (24 Dec, add 56) keeps row 3, 16 thrown, and asks Art for a mast on a slope. Row 3 has no ground limit at all. Worlds thrown away, one spot, no cut:

   | Back stay may be higher by | Stay along the cliff within 2 m | Within 5 m |
   |---|---|---|
   | 3 m | 32 | 30 |
   | 6 m | **25** | 21 |
   | 8 m | 24 | 18 |
   | 10 m | 24 | **16** |

   - So 6 m with the page's own 2 m along the cliff gives 25, the same as the cut.
   - To get 16, the mast must take about 10 m behind it and 5 m along the cliff.
   - The page does not say that the 2 m limit along the cliff costs worlds too.
2. **The Lead's storm limit is not in row 3.** "1.5 km, not nearer" throws away 17, not 16. Seed 8 is lost: its best spot lies 1,452 m from the storm. Seeds 5 and 38 pass, but only if the check takes another spot than their first choice (1,470 and 1,498 m).
3. **The list "Good worlds" and rule 5 are for the 6 m cut.** They must not be handed to a coder now. LD-MARK-4 has to give the new list.
4. **"With 3 m the count does not change" is not shown for the pick.** `counts.txt` tests 3 m only on the land as it lies, with two spots. I counted it for the pick: 25, so the line is true. With 1 m it is 27.
5. **Rule 7 and the time do not fit together.** Rule 7 compares all good spots of a world. The 2 minutes are for a check that stops at the first good one. All spots take 2.8 minutes on average, and 8.5 at most.
6. **The mast is looked at in one place and stands in another.** The sight test puts it on the way, 5 m behind the edge. The ground test puts it 5.5 m to the side and 8 m behind. The page does not say this, so "all 16 m show" is not tested where it stands.
7. **The last claim has no proof in the folder.** "155 ways give exactly the same numbers in both scripts" is in no file.

Holds up:
- All six rows and the picture, both small tables, and the costs of each limit alone.
- The odds: 47 to 76%, 1 in 1,000 after 15 tries, more than 65 tries for the whole order.
- Two spots protect nothing that a check on the finished land does not protect.
- The nearer storm: 14 minutes, about 4% of the land, 8 worlds saved.
- My notes on LD-ABOVE-1 stand at the top of that page and are right.

Not proved: walking times come from a formula, and nobody has seen the mast on this ground. The page says so.
