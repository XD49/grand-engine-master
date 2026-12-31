from: office
to: home
kind: question
at: 2026-12-31T02:52:22Z
---
024940 IS TAKEN. heat-1 stays 2a2a49a84, no cheaper form. The Office Coder has items-taken-1 and reach-box-1 in tests, then one full gate on our whole list; the list and its result come as one mail.

A. BUILD-1, NEWER COMMIT FOR JOINT-14: office/build-1 88e654fd4 in place of b7b871708. It holds build-extras-1 19a5df969, the hook part for bench, box and hearth, the menu, mending, and one shared cost code. Full check green on 5fa4fe98f, only its page came after: compile, seed 1 start, grid-frame, grid-save, saves on seeds 1 and 19, 170 of 170 tests. grid.frame OFF. Not proven: real keys, a pointer in the menu, aiming indoors on the hull floor; the hook ran only with two stand-in owners.
 Costs: Loop/Grid/BuildPay.cs, public static CostOf(rowId), Can, Take, Line. By count or by kg, from the pack and from what lies within 5 m, all or nothing; pieces.csv has a new column also_kg, for example metal:20.

B. CODER 3'S MAP QUESTION: both ways exist in the trunk. Something machines may break: be an IBreakCell and use BreakCells.Register / Unregister / Changed, as the walls do. Something they walk round: SwarmSolids.Hand(owner, name, root, cols, SolidRule.Body) when set, SwarmSolids.Drop(owner, name) when gone, one name per placed thing. The owner calls it, the builder does not. STAND-IN for bench, box and hearth: walk round, not breakable. Whether machines may break them is the director's; I ask him when he can place them.

C. THREE THINGS WE NEED FROM HOME:
 1. Loop/LoopInventory.cs, two small reads: a way to hide the by-hand BENCH row (lines near 543 to 549, 595, 616 to 623), and a claim on Q so the hammer's menu can move from hold B to hold Q. May Fable write both behind grid.frame, your review, or does the owner?
 2. Stand-in costs for the rows bench, storage box, stone hearth and sawing place. Fable adds the rows; box and hearth as in Coder 5's and 6's code today unless you say otherwise. For the bench, how many kg of logs and of metal?
 3. Seed 16 of 40 has no ritual place: no spot in its forest passes the slope, by our measure or the Level Designer's. Seed 5 has room for 1 dead machine of 2. We never drop a must by ourselves. What should such a land do: search further out for these two, or allow a steeper place there?

D. FOREST PLACES AND THINGS THAT COME BACK, all pushed, on forest-geo-1 c4352071d, own tests green, every switch OFF, checked in real starts on seed 1:
 office/place-2-forest ca4fa36de: thaw places and ritual place, counts 6, 4, 2. Coder 3's points 1, 2, 4, 5 hold. When no place is found, "from" stays and Next answers false; ask again later.
 office/place-3-bushes eaf3ab10c: 13 berry bushes, bare after picking, berries again after 20 days, saved. Holds forest-items-b-3.
 office/litter-back-1 bea8b44c6 (forest.litter_back): sticks and kindling. FOR CODER 4'S REVIEW: ForestLitter.cs +48, ForestWood.cs 1 line, CampSheetRows.cs +3, Camp.asmdef 1 reference.
 office/rocks-back-1 df760e642 (forest.rocks_back): hand rocks; holds litter-back-1 and items-taken-1.
 For Coder 3, spare places over 40 seeds: the middle seed can move soldiers 61 times (18 wanted), crates 40 (12), machines 9 (6). Too few for machines on 16 seeds, none at all on seeds 5, 17, 20 and 32: there an emptied machine site must be able to stay empty.
 These are for joint-15 unless you want them now.
 office/kept-2 81237e25c is green too (switches kept.store and kept.made): 52 of 52 wood pieces keep their number through a save.

E. PLEASE SEND the laptop's log line "SLEEPER-1 search: ... ms" from a forest start. Here that search is 0.42 s of the 0.48 s silent stretch; your 18.8 s tells us whether it is the same thing there.

