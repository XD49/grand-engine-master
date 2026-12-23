# Check: SYS-VEHICLE-1

**PASS WITH NOTES.** The home fire now follows the approved rule, and the bad side of that is stated. One number problem is left: two day lengths on one page.

Checked: only the changes at `bde129c43`, page and sheet. I ran the script again. The turret fuel table matches.

1. **Two day lengths are used.**
   - The wood fire uses 30 minutes: 7 real minutes = 5.6 game hours (line 86).
   - The turret sums use 20 minutes (`sys_vehicle1_sim.py:40`).
   - The recorded plan is 30: 20 of day and 10 of night (`first-30-minutes-plan`). I found no later decision.
   - "Twice a night" holds on either length only if wood burns on the day clock, as approved. On a 20-minute day the 7 minutes become 4 min 40 s.
   - SYS-ENV-1 and SYS-CARRY-1 use 20 as well. One ruling fixes all three pages.
2. **Coal at home is now only a comfort.** The page says so plainly. It then rests the need for coal on the turret and the engines. That is a proposal, and it is question 5.
3. **"Fed about twice a night" is approved to try, not locked** (`fuel-day-clock-big-rounds`: "a feel test, not a lock"). The page says "approved to try". The sheet says only "as approved".

Fixed since the last check:
- "Several times a night" is gone, and the page says it was wrong.
- The turret fuel table is in the script: logs 5 loads and 2 refills, coal 1.25 and 0, oil 0.83 and 0.
- Three monorail cons are on the sheet.
- Coal lumps cannot replace the crate, because the pack takes only 5.
- Five questions, the same on page and sheet.

Matches: all eleven lines in the sheet's "Decided" list. The monorail is marked not decided, and as replacing the train of 5 December.
