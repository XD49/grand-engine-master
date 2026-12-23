# Check: SYS-CARRY-1

**PASS WITH NOTES.** Every round-four point is fixed, and the sums give the page's numbers. Two notes are for the Lead.

Checked: only the changes at `bde129c43`, page and sheet. I ran the script again.

1. **40 places is handed to the Lead to settle.** The pack of 10 on the bar and about 20 above it was agreed with the director on 12-16 (`inventory-direction-12-16`). So 40 changes something he agreed to. Whether that needs his yes is the Lead's call.
2. **Day length does not agree with the record.** The page says "One game day is 20 minutes" (line 199). The recorded plan is 30 (`first-30-minutes-plan`). Only the "game days" column changes. Trips and minutes stay.
3. **UI-FRAME-1 breaks this page's log rule.** Its item bar holds two logs. This page says a log never goes in the pack, and that matches the decision. The fix belongs to UI.
4. **UI-FRAME-1's pack still shows 20 places and no weight figure.** This page needs both changed.
5. **The script runs only from its own folder,** with the SYS-VEHICLE-1 folder on the Python path. The page does not say so.

Fixed since the last check:
- Metal at the end of the first day: 6 fit, 34 stay, 2 more trips. Page and sheet agree.
- Coal: one place of 5 lumps, with the basket rule quoted.
- Metal left in a wreck is now question 4.
- The over-limit question is complete on the sheet.
- Five questions, the same on page and sheet.

Matches: limit 500, logs and crates never in the pack, only bulk hits the limit.
