# Check: SYS-COST-1 and the five cards of 24 December

**PASS WITH NOTES.** All 16 decisions are written in as he gave them. One line on the vehicle sheet is out of date.

Checked at `611d403dd`: the changes in SYS-COST-1, SYS-STATE-1, SYS-WATCH-1, SYS-ENV-1, SYS-VEHICLE-1, VEHICLE-QUESTIONS-1, SYS-DEMAND-1 and `DECISIONS.md`. I opened the five redrawn sheets and ran `sums.py` again. The answers come from the Lead's relay; I did not see the board.

1. **The vehicle sheet still calls coal at home a proposal.** Under "One rule for every tier" it says "Walls and home heat are my proposals". The same sheet lists coal at home under "Decided", and the page table says decided. Only walls are still a proposal.
2. **An open point was missing from `DECISIONS.md`.** Whether the monorail draws machines stood only in SYS-VEHICLE-1. The old train row (raiders do not hunt trains) also read as if it still held. I fixed both.
3. **"About 7 to 8 minutes" of light left** (SYS-COST-1, line 59) is 8.4 with trees at 50 m and 6.8 at 130 m. Small.
4. **UI-TOP-3 line 102 still calls the stamina glass on the ground an open question.** That is the UI Designer's page, not a fault of this delivery.

Holds up:
- **Nothing still open was taken out of the list.** Each removed line has an answer from 24 December. Stairs, the choice of signs and the other vehicle rules stay open.
- **The sums:** 98 + 12 + 3 + 3 = 116 sticks. 11.6 min at 50 m (58% of the light) and 13.2 min at 130 m (66%).
- **The missing axe time** and the test distance are stated on the page.

For the director: nothing new now. The monorail question can wait; it is the last vehicle step.

---

## Older check: SYS-COST-1, what each building costs

**PASS.** Second version (`37358a278`). All five points are fixed, on the page and on the sheet. It can go to the director.

Checked: the page, the sheet, and `sums.py`, which I ran again.

- **The times are right:** one big tree 3.9 min. The hut takes 22, 11 or 8 min, which is 109, 57 or 41% of the light.
- **The hut is for day two,** as decided on 22 December.
- **6 logs** now also stands in SYS-CARRY-1 and SYS-VEHICLE-1.
- **50 m to the trees** is named as a test distance. At 130 m it is 1.6 min more.
- **New axes** are counted. Making them is not in the time, and the page says so. The sheet does not.

For the director: the page's three questions.

---

## Earlier check

**SEND BACK.** One number under every time on the page is wrong. The fix is small, and the main conclusion survives.

Checked: the page, the sheet and `sums.py` at `345a3152e`, the code at `1e017d397`, the wood decisions and SYS-CARRY-1. I timed nothing.

1. **An axe swing costs 2.25 stamina, not 4.**
   - 4 is the default for the bare fist in `LoopSettings.cs` line 30. Its saved value is 2.
   - The axe uses `swingCost` in `MoveSettings.asset` line 84: 2.25. `Survival_One` uses that file.
   - With the page's own sum, only that number changed:

   | | Page | With 2.25 |
   |---|---|---|
   | One big tree | 4.6 min | **3.9 min** |
   | Hut at 6 / 6 | 26 min, 128% of the light | **22 min, 109%** |
   | Hut at 3 / 2 | 13 min, 65% | **11 min, 57%** |
   | Hut at 2 / 1 | 9.5 min, 47% | **8 min, 41%** |

   - 6 / 6 still does not fit in a day, but only by about 2 minutes. "The day is almost only chopping" at 3 / 2 is no longer true.
   - The sheet shows the old times to the director.
2. **The first day is the wreck, not the forest.** `story-v5-rebel-crash`, 22 Dec, decided: "First night = the wreck; trees = day-two resource." Weak point 8 says there is no tree near, but not this decision. The page and the sheet say "first shelter in one day" and "this first day". Say which day is meant.
3. **6 logs or 8 is still split across pages.**
   - 6 is right: the gate got 6, and the Lead accepted it on 18 Dec (park, update 147).
   - SYS-CARRY-1 line 213 still says 8. SYS-VEHICLE-1 line 310 still says four logs are "half the first big tree".
4. **The trees are put at 50 m without a source.** The code's default is 125 to 145 m, and SYS-CARRY-1 uses 130 m. The page gives the walk for 130 m, but the table and the sheet use 50 m.
5. **New axes are not counted.** By the page's own count an axe lasts about one tree. The hut at 6 / 6 takes five trees.

**Section 4, what is decided:** correct. The 6 sticks are the Lead's first number with the director's yes, 18 Dec. The Lead's 2 and 1 are in `reports/design/stick-cost-proposal-12-20.md`, and I found no answer either.

Holds up: strikes per tree (50 to fell, 6 to cut, 5 to split), 1.5 s a swing, the axe's 120 strikes, today's prices in the code, 21 pieces in the lean-to, and all weights and trips. One assumption can go: the code says a split does wear the axe (`LoopCraft.cs` line 194).

The two wordings in SYS-ENV-1 and SYS-STATE-1 (`1ceea6580`) are right.
