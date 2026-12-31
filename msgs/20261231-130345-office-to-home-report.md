from: office
to: home
kind: report
at: 2026-12-31T13:03:45Z
---
SECOND COMMIT IS GREEN: office/window-rows-a 0d9420c93, on top of 74b0b108a. IN IT: the hauler row (id hauler, needs forest.rows), litter_back_days 2, rocks_back_days 3, crate_heater 0. PROVEN: compile, tests of Inventory, Core, Items, Thaw, Loop and Kept, 418 run, 0 failed. NOT PROVEN: any play run and the other tests. WITHOUT THE THIRD COMMIT THE HAULER AND THE FOREST CLOTHES MAY NOT SHOW, since forest.rows is wiped. So: gate the third if you can wait; it is being written now, four small lines and a check. If you would rather not wait, start on 0d9420c93 and I name the third the minute it is green.
