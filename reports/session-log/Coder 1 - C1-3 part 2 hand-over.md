# Coder 1: C1-3 part 2 hand-over (2026-12-07)

Branch coder1/m1v2-belts, code commit f341b749 (on top of part 1 d5e35d55).

## What is in
- Two lanes per belt line (left 0, right 1 of travel). Knobs: belt_speed 1.875 tiles/s, belt_gap 0.25 -> 7.5 items/s a lane, 15 a belt, 8 items a tile.
- Curves: inner lane shorter (belt_curve_inner 0.39, belt_curve_outer 1.18 tiles).
- Factorio move rule: one gap changes per moving run; a packed, blocked lane costs one try at its end (BeltLine.Touched counts).
- Where items land: arm (inserter, combo arm) -> far lane; side-feeding belt -> lane on its side; drill / smelter / other direct push -> near lane; from behind -> lane kept (right if unknown).
- Inserters take from either lane, near lane first.
- Underground belt (BKind.Underground, appended to the enum): entry/exit pairs, up to belt_under_gap = 4 tiles of ground between; both lanes pass. Recipe 10 iron bars + 5 belts -> 2. Open from the start (gate in C1-5).
- Splitter: per-lane buffers, even split per lane, lane kept; filter kept. Crossing keeps the lane.
- Tests: new BeltLaneTests.cs (rates, 8 a tile, curve, lane entry rules, inserter near-first, underground 4 ok / 5 not, recipe, splitter, cost per run). BeltTests and SleepTests updated for lanes; nothing deleted.

## Not verified (no Unity on the home PC)
- Not compiled. PC1 please run all EditMode tests, especially BeltLaneTests, BeltTests, SleepTests, ScaleTests.
- Not played: lane offsets and curve drawing, underground hoods, splitter look.

## Open points for the Lead
- Fight.HpOf (Coder 2's file) has no Underground case: it falls back to building_hp 25.
- Layout and Gasket low-part lists don't include Underground.
- The crossing still moves at Tune.BeltSpeed x 0.8: a bottleneck under the new speed.
- Crude belts run at half speed (Tech.BeltMult) until research.
- Removing an exit squeezes the hidden items onto the entry tile.
- An inserted item's slide-in draw is approximate.

Next: part 3 (local rebuilds, instanced belt draw, item distance tiers, 4 ms / 60 fps on the 20x map).
