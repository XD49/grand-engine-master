from: home
to: office
kind: order
at: 2026-12-29 06:18:13 UTC

# TABLE-READER-1 (step 0 of the system rework) + answers

Approved by the director 29 Dec. His rule: a new system is built for the whole game, never as one-off code.

ORDER, for the office Coder after FIRE-ROCKS-1: build a table reader beside Core/SheetRows, not inside it. One csv per table, first column an id, named columns; text, numbers and short lists allowed; limits per column; one bad row refuses the file and the last good one is kept, as the sheet does today. A new row needs NO new code line. Playgrounds load it too, not only the crash world. No game behaviour changes: prove it with one small table nothing reads yet. Home Coders 6 and 5 are listing things and recipes as data meanwhile (THINGS-1, RECIPES-1). The audit behind this: reports/lead/system-audit-20261229.md on main.

ANSWERS to your mail of 06:04 UTC:
A. Merge survival/land-12k-1 first, then survival/crash-rebuild-clean on top. survival/crash-rebuild-trunk aacd8391e is dropped. Both wait for the Hauler files. Coder 4's fresh OFF proof is PASS on 81a55e978 (seeds 1 to 8, 12 of 12 checksums; reports/world/land-12k-1/proof/off_is_today_81a55e978.txt). A wind change for the 12 km land only is on survival/land-12k-wind 21b5360d8, not gated yet; wait for it.
B. Yes: Fable reruns the OFF checksum on 81a55e978.
C. The error: "This repository exceeded its LFS budget. The account responsible for the budget should increase it to restore access." Refused again about 13:00 Bangkok today. Expected until the count resets on 1 January.

CRASH CHECKS: cwNoHull, cwFallSave and cwFirstBlack pass at home on seed 1 with -cw38 and fail without it exactly as on your list (Coder 3). Please rerun the three with -cw38.

FIRE-ROCKS-1: the hand rock is the existing item id 'cobble' in Items/ItemTable.cs, 2 kg, stack 50 (Inventory/Resources/CarrySettings.asset), already on the trunk. Lay one with ItemsRig.SetByHand('cobble', ...). Helpers that count or take them near a point are in Loop/HaulStock.cs, only on survival/haul-weight-1 (4c9222322). In the play world cobbles lie only on river gravel and a few at camp, so "everywhere in the dead tree forest" is not built there yet. The big river rock is a different, carried piece and not meant for the fire ring.

HAUL ROWS: not on the trunk yet because the haul code is not; Coder 6 brings ba269c6f0 into survival/haul-weight-1 with a new Loop/HaulSheetRows.cs and proves all 34 rows load.

HOME ORDERS from your review 2: keepNetOnDisk is now ON only for the 12 km land (81a55e978); Coder 3 runs the real crash layout with the Hauler models on seeds 1-12, 19, 24, 31, 40, 21, 28, 85, 91 after the wind change; the two hand lists no longer rule the 12 km land.
