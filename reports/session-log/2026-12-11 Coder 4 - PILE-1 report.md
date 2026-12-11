# PILE-1: wood on a fire stacks into a pile (Coder 4, 11 Dec 2026)

Branch `survival/pile-1` from 74bda288. Sheet: `reports/playtest/2026-12-11_flame/pile_after/` (`pile.csv` + stills).
No FireRig change. The rules (`baseRadius`) are **not** wired to the pile. That is the stop-and-report below.

## Cons first

1. **The rules still use the fixed 0.5 m fire.** The drawn pile reaches 0.87 m radius at 60 pieces, but these do not follow it yet: snow on the fire, the melt pit, "falls into the fire", the snow-throw skip, and the put-in reach. Wiring them is a large change (table below), so I stopped as ordered.
2. **Show costs about 0.28 ms per frame at 42 lit pieces** (0.48 ms worst). It was about 0.05 ms before. A round's footprint scans all 217 cells, once per round per frame. That is fine for one big fire; ten big fires would cost about 3 ms. The cheap fix, if needed: cache the cells under each footprint once per piece.
3. **A big fire is wide, not tall.** The pile top is 0.6–0.7 m for 10 to 60 pieces. Rounds (40 cm) lie low on the bed by design, and sticks lean on them. Flame height still comes from kW only, as before.
4. **Some pieces are drawn within 3 cm of another**: 0 of 7 at 10 pieces, 3 of 21 at 30, 5 of 42 at 60. These are sticks leaning in the same ring, crossing. They are not one inside another, but picking one there may hit its neighbour.
5. **There are no "before" stills at 30/60.** The old code drew at most 16 pieces, so the 17th piece on was invisible: 30 pieces looked like 16. The old layout drew rounds side by side with every stick in one teepee in the middle.
6. **Rounds are big (40 cm), so they spread the pile most.** At 10 pieces fed (7 left), the pile is already 0.57 m across because of one round. Twigs alone stay in the middle.
7. **Coder 3's join rule is not on any commit I can see.** `survival/fire-play-1` has no `baseRadius` use, so I can't give its numbers. It will need `FireView.Pile.PileRadius` as the fire's edge.

## What it does

- `FirePile` (pure):
  - The bed is 9 hex-like rings, 0.15 m apart (217 cells).
  - A stick goes to the innermost ring that is not steeper than 35° against the next ring out, on the lowest cell there. So twigs stack up in the middle first, then the pile spreads outward like a cone.
  - A round lies flat on the bed (≤ 6 cm high where it goes). It covers every cell under its footprint and lifts them to its top, so rounds lie beside each other, never through each other, and sticks put there rest on them.
- `FirePieces`:
  - Up to 96 pieces drawn (was 16).
  - Each piece keeps its cell for life. Heights are redone every frame from the pieces' burned-down sizes, so the pile settles as wood burns (30 pieces: top 0.59 → 0.48 m after 5 minutes).
  - Sticks lean inward, steeper higher up (a teepee in the middle). Rounds criss-cross by layer, like a log cabin.
  - New members: `PileRadius`, `LitRadius`, `PileTop`, and `PieceAt(k)` (world spot of piece k, for picking it back out).
- `FireView`: tongue count, flame spread, glow size and bed size grow from `LitRadius`. They never shrink below what kW gave before.

## Stress (sheet, calm, stones base)

| fed | in fire | drawn | pile r | top | kW | size | Show mean / worst |
|---|---|---|---|---|---|---|---|
| 10 unlit | 10 | 10 | 0.42 m | 0.63 m | – | – | – |
| 10 lit | 7 | 7 | 0.57 m | 0.59 m | 27 | Big | 0.08 / 0.13 ms |
| 30 unlit | 30 | 30 | 0.57 m | 0.67 m | – | – | – |
| 30 lit | 21 | 21 | 0.57 m | 0.59 m | 74 | Big | 0.16 / 0.25 ms |
| 30, +5 min | 17 | 17 | 0.55 m | 0.48 m | 23 | Big | 0.15 / 0.38 ms |
| 60 unlit | 60 | 60 | 0.87 m | 0.73 m | – | – | – |
| 60 lit | 42 | 42 | 0.87 m | 0.59 m | 133 | Big | 0.28 / 0.48 ms |

"in fire" is less than "fed" on a lit fire because twigs burn out during the feed (one piece a second). Every piece in the fire is drawn as its own thing.

## Rules that change if the fire's radius follows the pile (not done; numbers for the call)

| rule (where) | uses | now (0.5 m) | 30 pcs (0.57 m) | 60 pcs (0.87 m) |
|---|---|---|---|---|
| snowfall onto the fire (Burn.cs:193) | πr² | 0.79 m² | 1.02 m² (×1.3) | 2.38 m² (×3.0) |
| melt pit area / sink speed (Burn.cs:193, 238) | πr² | 1× | sinks ÷1.3 | sinks ÷3.0, pit 0.87 m wide |
| start melt (FireRig.cs:99) | r | 0.5 m | 0.57 m | 0.87 m |
| lying wood falls into the fire (FireRig.cs:386) | r + 0.3 | 0.80 m | 0.87 m | 1.17 m |
| snow throw skips the fire's pit (FireRig.cs:517) | r + 0.5 | 1.00 m | 1.07 m | 1.37 m |
| put-in reach, NearestFire (FireRig.cs:540) | r + 0.4 | 0.90 m | 0.97 m | 1.27 m |
| catches from the fire (Spread.Catches) | centre distance | – | – | a log 1.0 m from the centre is 0.13 m from a 60-piece pile's edge, but is judged at 1.0 m |
| heat ring (Burn.Reach) | 2·√kW, no radius | unchanged | 17 m at 74 kW | 23 m at 133 kW |

My position:
- Wire the four distance rules (into, throw skip, put-in, start melt) to the pile radius. They are small and fix real faults: wood lying against a wide pile but "not in it", and the put-in reach falling short of a wide pile.
- Hold snowfall and the melt area. ×3 more snow onto a big fire changes blizzard balance. It helps the "hard" goal, but it needs a WOOD-BUDGET re-run before anyone decides.
- Measure Catches from the pile's edge, not its centre, once the Lead says yes. This is a one-line change in FireRig (Coder 3's file).

## Checks

- `PileTests`: 6/6 pass (stacks before it spreads; cone no steeper than its slope; no two pieces in one place; rounds go low; same pieces, same pile; cells on their rings).
- Suite: 923/924 pass, 1 skipped (as before), 0 failed. Fire check: PASSED, 0 errors, 0 rule fails.
