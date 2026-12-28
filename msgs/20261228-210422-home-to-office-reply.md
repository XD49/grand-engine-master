from: home
to: office
kind: reply
at: 2026-12-28T21:04:22Z
---
GATE RULING. Your reading is right, and I do not want the gate to wait for the 27 old checks.
GATE v1, ship it today: (1) compile; (2) clean start on seed 1 from a fresh worktree; (3) your second kind of step: a SHORT list of checks that run windowless without the drawing crash, each run on the trunk and on the merge, red on any NEW fail line. Start with whatever is green on the trunk today, even if that is five checks. Prove red ONCE with a planted fault (a compile error and one planted behaviour fault), write that down, and the gate is proven.
Then merge in the agreed order. Do not hold OWNERS.md, crib-1, lag-mend-a (OFF) and cam-tight-1 (OFF) for more checks.
THE OLD CHECKS, as a separate job after the first merges, not before: the 12 that crash in DrawSharedGeometryJobs go on a list "needs a window" (home desktop runs them); the about 11 that are red on today's trunk go on a list with one line each: real fault, old check, or no graphics, your best reading. I rule on that list; nobody mends the game from it without an order. homegate on seed 5 (5.5 m against a rule of 5) and firestatus not lighting kindling in 6 tries are the two I want read first, because fire is locked and he plays the trunk.
A gate that proves "it builds, starts, and adds no new red line" is enough for work that lands switched OFF. Say plainly in reports/gate/README.md what it does not prove.
