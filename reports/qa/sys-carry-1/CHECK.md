# Check: SYS-CARRY-1 v2

**PASS WITH NOTES.** The sums are right and the pack is generous. Two claims are wider than what was tested.

Checked: `reports/systems/sys-carry-1/` at `0c24d9c89`, page, sheet and `weights.csv`, against `inventory-direction-12-16`: "everyday items never feel tight; only bulk (logs, stone, metal, heavy base parts) hits the limit". I ran the sums again.

1. **"Does he ever have to drop loot?" is answered with the metal left out.**
   - The two wreck examples say "without metal". One wreck holds 40 metal, which weighs 160. The pack limit is 100.
   - The page says this (lines 14 and 200). The sheet only labels the bar, then says "the small loot fits".
2. **The first day is already at 83 of 100, and a wreck on that day is not tested.**
   - One wreck's small loot weighs 24. Added in full, that is 107, over the limit. Some of it may already be in the first-day list, so this needs its own line.
3. **"Only metal and stone are heavy" is not the whole table.**
   - A full place of coal lumps weighs 30 and of sticks 25. A core weighs 5, a spare rifle 4.
   - Sticks are not in his bulk list. On 12-16 he wanted no stick weight for now, but allowed weight later if sticks became a problem.
4. **The over-limit rules are not among the five questions.**
   - Over 100: 60% speed, no run, jump, dodge or climb, and no stamina back. At 150 nothing goes in.
   - The sheet shows them, but does not ask.
5. **One to-do is already done elsewhere** (page line 225: metal scrap and soldiers' cloth share the id `scrap`).
   - `f5e2dfbbb` on `survival/raid-fix-1` gave machine scrap its own id, `machine_scrap`. It is not merged.
6. **40 places changes a decision** (12-16: 10 on the bar, about 20 above). It is asked as question 1. Its own two-wreck example uses 29, so today's 30 just fits. The page says so.
7. **It contradicts SYS-VEHICLE-1 line 90,** which says sticks and coal lumps weigh nothing. This page is the later one.
8. **Loose coal: unsure.** The basket rule allows "a few loose lumps". This pack takes 31. Nothing stops him carrying coal in bulk.
9. **Three cons are on the page but not on the sheet:** the limit does nothing on the crash night, 40 places need a bigger pack screen, and unexplained metal weight can look like a bug.

Matches: every number on the page and sheet, the 39 items, one load = 35 as in SYS-VEHICLE-1.
