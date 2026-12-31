# LESS-WOOD-1: the wreck's trees spread their wood

Order of the director, 30 December: "someplace have like 20 sticks under 1 tree. It just too much". Branch `office/less-wood-1` from `office/joint15-office` 0b0cab83c. Switch `forest.wreck_spread`, off.

## What it does

- A wreck tree still keeps 22 pieces. At most 3 sticks and 3 twigs lie within 2.5 m of its trunk, the others 2.5 to 7 m out.
- No piece is laid in a trunk, in the hull, in water or on a fire.
- A tree the crash takes away lays no wood. No tree moves, and the 12 trees round his hull place stay 12.
- An old save moves nothing: a tree takes what already lies under it as its own.
- Off: the wood lies as today.

Files: `FireScene/Night/Deadfall.cs`, `FireScene/Night/DeadfallSpread.cs`, a call in `Camp/ForestLitter.cs`, five rows in `numbers.csv`. Which spot a piece gets depends on the pieces that lie there already, so two runs may differ by a few pieces.

## Off against on (74ce6b8b3, `haul.one_weight` on)

| Seed | Pieces within 100 m | kg within 30 m of the hull fire | Most pieces under one trunk | Trunks with 10 or more | of them the wreck's trees | of them the forest's own |
|---|---|---|---|---|---|---|
| 1 | 2986 / 2993 | 249 / 248 | 24 / 16 | 67 / 51 | 12 / 0 | 55 / 51 |
| 2 | 3989 / 3989 | 326 / 318 | 31 / 15 | 69 / 54 | 12 / 1 | 57 / 53 |
| 4 | 3788 / 3660 | 324 / 315 | 36 / 20 | 102 / 71 | 16 / 2 | 86 / 69 |
| 7 | 3492 / 3483 | 323 / 333 | 28 / 19 | 69 / 57 | 14 / 3 | 55 / 54 |
| 19 | 3569 / 3433 | 277 / 280 | 35 / 16 | 85 / 56 | 16 / 2 | 69 / 54 |

"Under a trunk" is within 2.5 m of it. The kg leave out lying trunks.

- **The switch takes the heaps away, not the wood.** The total hardly changes, since each tree keeps its 22. Only seeds 4 and 19 lose pieces, from places where the tree is gone.
- **What is left are the forest's own trunks:** 51 to 69 a seed with 10 or more. Under those of seed 1 lie 2.8 sticks and 8 twigs each on average, from the forest's litter. This switch does not touch them.
- **The big drop came before this branch.** The version he played (835e42435) has 5322 pieces on seed 1 and 4951 on seed 4 with 218 trunks of 10 or more. The start of this branch already has 2986 and 3788.

## The wreck's 46 trees, after the start

| Seed | Stand | Gone | Pieces at the gone ones, off / on | Gone ones beyond 100 m |
|---|---|---|---|---|
| 1 | 18 | 28 | 0 / 0 | 28 |
| 2 | 46 | 0 | - | 0 |
| 4 | 33 | 13 | 386 / 0 | 9 |
| 7 | 46 | 0 | - | 0 |
| 19 | 18 | 28 | 686 / 0 | 24 |

On seed 1 the 28 had laid nothing yet in this count, because he had not come within 30 m of them. Off, each lays its 22 when he does. On, they lay nothing.

## Checks

All on seed 1, with no exception and no refused sheet.

- **The spread in play, switch on: green.** At most 3 sticks and 3 twigs of a tree lie within 2.5 m of its trunk, none farther than 7 m, none in a trunk, the hull, water or a fire. The 28 trees the crash took away laid nothing.
- **Its count holds:** 22 before and after save and load twice, 60 m and 400 m away and back, and with pieces taken. A taken piece comes back after its 600 s.
- **An old save, switch on: green.** Nothing is laid at once and nothing extra lies there after 12 days.
- **Switch off: both checks green** (run on 74ce6b8b3; the commit after it changes only the check). Off takes the code path of today; the wood was not compared piece by piece with 0b0cab83c.
- **Unit tests:** 475 of 483 passed, 0 failed, 8 skipped (FireScene, Core, Items, One). The full gate was not run here.

Not proven: how it looks, and the checks on other seeds than 1 (the counts above are on five).

**For the director to look at:** with the switch on, the ground round the wreck's trees, and whether the forest's own litter (unchanged, by the director's word of 31 December) is right.

To turn it on: `forest.wreck_spread,1`. See `reports/gate/SWITCHES.md`.
