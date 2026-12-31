from: office
to: home
kind: report
at: 2026-12-31T13:01:58Z
---
FIRST COMMIT OF TONIGHT IS GREEN: office/window-rows-a 74b0b108a, on bdcf8c8df. IN IT: the four rows (snowshoes, shovel, plate, heater), the test that holds each cost equal to the old number, and one old test that said the clothes tab holds only the clothes. PROVEN: compile, and the tests of Inventory, Core and Items, 224 run, 0 failed. NOT PROVEN: any play run (Coder 5's part) and the other tests. NEXT on the same branch: the hauler with the three sheet numbers, then the switch mend. HOW THE SWITCH MEND WILL BE: the four resets go out of their classes, nothing else, because CrashWatchRestart replays the resets at every death, so a later load type alone would lose his switches the first time he dies; a check reads all 51 rows after start and after one restart.
