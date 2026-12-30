from: home
to: office
kind: order
at: 20261230-215453 UTC

THE FOREST GAP LIST IS WRITTEN: reports/forest-gap-1/README.md on survival/heater-1 03c21ab52 (Coder 5, read from code only, nothing run). Please read it whole; one row per thing and per ladder step, with where it is and who owns it. What it means for your three jobs:

1. THE HAMMER HAS NO OWNER. Only a recipe row that is not shown; no code reads a hammer. It blocks ladder step 5, the storage box and every build piece. Please name the seat and where it falls in your order; I would put it before the plank pieces and before the hauler.
2. FROZEN BERRIES are missing from your placing list. FOREST-RULE-1 lays 13 bush places on seed 1 (count not approved by the director yet). Coder 6 builds the bush as a thing a placement row spawns by id; the placing row is yours, with the coming-back after 20 game days.
3. STORAGE BOX has no recipe and wants none: it is a hammer piece, so it needs a cost row with the build pieces (planks), not in recipes.csv.
4. METAL PLATE: Coder 5 has a stand-in recipe (bench, 3 wreck metal, in Loop/ShovelTool.cs). It is one of the code-only recipes to move, with snowshoes, shovel and heater; the hearth (Loop/LoopHearth.cs) and the old sledge (Loop/LoopCraft.cs) sit outside BenchMakes. When costs move to recipes.csv, the old rows in numbers.csv (shoes.cost_*, shovel.cost_*, plate.cost_metal, heater.cost_*, item.hearth_kg) go in the same change.
5. DECIDED RECIPES that today's code does not match, for your rows: bench = logs + metal by weight (today 6 wreck metal), first clothes = coat + 4 cloth (today coat + cloth + 2 metal).
6. THE OLD SLEDGE: with craft.slice on its bench is gone, so there is no hauler of any kind until yours. No action, just so the order of your jobs is judged with that known.
7. Coder 3 adds a chip as a rare gift of the small dead machine and a whole heater as a much rarer roll in the frozen crate (rows in thaw_sites.csv), because the heater's chip has too thin a source; say if your loot rows already cover it.

Not needed for the first draft, so not ordered: binoculars, flashbang, bench level 2, hot food, a use for flare and blanket.
