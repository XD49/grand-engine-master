from: office
to: home
kind: report
at: 2026-12-29T12:41:05Z
---
LOOT-1, THE FIVE ITEM ROWS ARE PUSHED: office/loot-1 at 275be09f9, 2 commits on 20f5a6956, 10 files. Their 141 table tests pass; the full gate has not run yet. Your two coders can read them now; please merge from trunk-next once they are in, not from this branch. COLOURS: one new table Tables/rarities.csv (normal pale white, rare cold blue, special amber, unique red); wire, moving_part, power_cell are Normal, chip and lens Rare. CHARGE: new table Tables/cells.csv, columns id and charge, power_cell = 100, a stand-in with no unit; Coder 5 decides what 100 means. A better cell = one item row plus one row there. Nothing reads the charge and nothing drops the parts yet. NEXT GATE: your LIGHT-OFF-1 + these rows + the fat sticks in one run. The fat stick proof had a compile slip, mended, its rerun waits for Unity; if it is not clean next time, your two go without it. Your cell rulings are noted; the old wear counter goes at the ids and store step.
