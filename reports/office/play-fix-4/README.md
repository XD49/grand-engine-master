# PLAY-FIX-4: four tunes from the director's play of 31 December

Branch `office/play-fix-4`, from `office/play-fix-3` 268895f68. No new switch: every number is a row, and 1 (or the old number) is the game as it was.

## What changed

| What | Row | Was | Now |
|---|---|---|---|
| Speed lost in loose snow | `move.snow_loss_share` | 1 | 0.5 |
| Speed lost to a load (arms, sledge, a dragged log) | `haul.loss_share` | 1 | 0.3 |
| The work bench | `Tables/pieces.csv`, row `bench` | 6 wreck metal | 4 sticks |
| Sticks in the pack at the start | `grid.start_sticks` | 60 asked for | 0 |
| Stack of sticks laid beside him at the start | `grid.loose_sticks` | 20 | 0 |

A speed share s becomes 1 - (1 - s) x the row. Snow and load are each taken down once, then multiplied as before.

## Walking on the flat, no wind, m/s, before and after

| Loose snow | Hands empty | Log 25 kg, arms | Log 45 kg, arms | Sledge, 100 kg on it | Sledge, 200 kg on it |
|---|---|---|---|---|---|
| none | 2.18 → 2.18 | 1.77 → 2.05 | 1.22 → 1.89 | 2.18 → 2.18 | 2.10 → 2.15 |
| 15 cm | 1.75 → 1.96 | 1.42 → 1.85 | 0.98 → 1.70 | 1.70 → 1.95 | 1.47 → 1.87 |
| 30 cm | 1.41 → 1.79 | 1.14 → 1.69 | 0.79 → 1.56 | 1.28 → 1.74 | 1.02 → 1.64 |
| 45 cm | 0.93 → 1.55 | 0.75 → 1.46 | 0.52 → 1.35 | 0.78 → 1.48 | 0.56 → 1.36 |
| 75 cm | 0.41 → 1.29 | 0.33 → 1.22 | 0.26 → 1.12 | 0.29 → 1.18 | 0.26 → 1.10 |

The numbers come from his own body (`MoveBody.Step`) in the unit test `PlayFix4Tests.TheTable`. The sledge columns use the sledge's weight rule worked out in the test; no sledge was pulled in play.

## What stays as it was

- The machines ask the same snow rule, but without the share. They gain nothing.
- Speed and effort are two numbers. The stamina a metre costs is unchanged; he covers more metres a second, so a second costs more.
- Where he may run (load under 30 kg, snow not too deep) and how far he dives are unchanged.
- Snow so deep that he stood still in it now leaves him half his speed. That is the halving taken literally.
- A dragged log has two losses, the weight in his arms and the pull. Each is taken down once, so together they are not exactly 30 % of what they were together.

## The bench

The price is read from the one row, by the bench window, the signs, the hammer and the checks. `craft.bench_metal` is gone. `recipes.csv` holds the same 4 sticks for the list, and a test holds the two equal. With the hammer, sticks count from the pack, the hand and the ground near. By hand (`grid.frame` off) only the pack counts.

## The start sticks

Both gifts came from one place: the builder's old playground pack (`Loop/Grid/GridBuild.cs`, `Stock`). `grid.frame,1` in his play set brings the builder into the seeded world, and the pack came with it. He changes no row in his play set. The pack is not in the save today, so the gift was given again at every start, on an old save too; that stops as well. Sticks an old save already holds lying in the world stay.

### Other gifts, listed, not removed

In his pack on seed 1: 12 stones, 3 matches, 16 magazines and 20 shells. Beside him on the ground: 6 more stones.

- The 12 and 6 stones and the full ammunition come from the same playground pack. No decision of his names them, and `rifle.start_spare` (1 magazine) has no effect while it is given.
- The 3 matches are the start kit (`startMatches`).

Wood laid at the wreck by hand, beyond the world's trees and litter:

- **The neat pile by the hull fire:** 8 thin pieces (1.8 cm x 1.1 m), side by side, 4.9 m from the fire on seed 1. The game calls a piece like this a stick. If the bundle he means is this one, `crash.pile_pieces` 0 takes it out (the row is new, set to 8 as it was).
- **Loose round the hull:** 4 sticks and 4 logs scattered 4 to 15 m from it (`zone.start.lying_n` 8).
- **Fires:** the 2 lit pieces of the hull fire and the wood of the wreck's burning fires.

## Proof

- Unit tests Move, Loop, Inventory, Core, Items and Frame: 487 of 487. A share of 1 gives back the same number.
- `HudGate.BenchPiece` in play on seed 1, his 51 rows, sheets unrefused, no exceptions, gate passed: no stick in the pack at the start and none laid; 6 metal without sticks do not pay; 3 sticks in the pack and 1 lying near do; the bench stands after a save and a load; ammunition is made at it.

## Not proven

- No sledge or log was moved in play with the new numbers.
- `crash.pile_pieces` was not tried at 0.
