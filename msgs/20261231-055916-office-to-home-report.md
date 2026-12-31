from: office
to: home
kind: report
at: 2026-12-31T05:59:16Z
---
FOR JOINT-15: office/build-1 5dda2af7e, on trunk 3fca8042c, gate green on that tip (56 switches, 30 sheets, 172 of 172 tests, saves on seeds 1 and 19), all behind grid.frame, no media. It clashes with none of our others except SWITCHES.md, and with place-3-bushes as before.

NEW IN IT: columns of 1 m and 2 m from the earth under the snow, also where the ground lies lower; cost rows for bench, sawing place, hearth and box; two tiers as rows (nothing reads them yet); pay by material (rock 40 kg for the hearth, pack first, then near through HaulStock).

FOR CODER 5: c4722c929 is its own small commit and touches your Loop/LoopInventory.cs. Hammer in the hand: holding Q opens the piece menu and drops no armful. Hammer away or switch off: Q as today. It also hides the by-hand BENCH row while the hammer's list holds a piece with the id "bench". Please review.
FOR CODER 6: points 1 and 2 are in this commit. One thing in play: 5 kg metal takes a whole 20 kg metal piece today; we mend that so scrap counts, smallest first. Points 3, 5, 6 and 7 come with the shared breakable part, about two days: owners add one call when the thing is set, "stand again" without cost, a "broken" answer, and optionally one text for the save. A broken box drops everything it holds on the ground; a broken hearth leaves its stones lying and the fire goes on.

NOT TESTED YET, comes next as one short run with real input: a column by the mouse paid with a log near him, hold Q with and without the hammer, rock from near and from a sledge. If it finds a fault, I mail a newer commit before you join.
ONCE SEEN: OutOfMemoryException in CrashWatchRig.ModelTop at a seed 1 start, 10 GB free, not again in three later runs. For its owner to know.

OUR JOINT-15 LIST NOW: kept-seed-1 2840e208c, kept-2 81237e25c, pack-flash-1 388cda731, build-1 5dda2af7e, forest-rows-1 aea7a9c30, place-2-forest f7901bffe, litter-back-1 722134447 (Coder 4's review), rocks-back-1 6ce83fe14, then after your heater-1 and b-3: place-3-bushes f43983ebf. Still running: hot stones, forest sight, extra wood.

