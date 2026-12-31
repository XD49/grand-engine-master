# PLACE-4: things placed by the land and the seed, no counts

Order of the director through home, 31 December, with his words of 09:00 UTC on open ground. Branch `office/place-4` from `office/joint15-office` 0b0cab83c, not in joint-15.
**State: built in play behind `place.fill`, off. The game asks it where trees may stand; nothing on this branch lays a soldier, crate or bush from it (the thaw side is on its own branch, `office/thaw-places-1`). Run in the game on seed 1, all lines green; the 2 km run is open (section 6).**

**What the switch OFF proves:** the land exactly as today. The forest keeps the crash's own answer, no object is made, no byte goes into the save.

## 1. The rule now

- A row without a count lays as many as fit. Spacing inside one kind (`apart_m`) is the only thing that says how many.
- **Between kinds only footprints count:** the two sizes (`foot_m`) and the wider of the two walking steps (`walk_m`). A soldier and a crate may stand 5.2 m apart, middle to middle.
- **`clear_m` now means: how far every other kind stays off this row.** Only the landmark has it (200 m).
- **Old hulls: no extra distance.** Their footprint is a circle of 10 m and a step of 3 m, so another thing may lie right outside the wreckage. My number, a stand-in.
- Room round a thaw site: the block, plus 2.5 m for a fire and him beside it. A stand-in.
- Still kept off: water (8 m for thaw sites, 20 m for the rest), ground too steep for the thing, and the wreck's footprint.
- **Thaw sites also keep** 5 m off hull parts, 10 m off the wreck's own fires and 15 m off a sleeper, so a soldier's fire never starts a siege (rulings of home, stand-ins; Coder 3 proves them at a big fire). Like the wreck, these take places away afterwards and never move a neighbour. The count has the 15 m in it; the first two lie inside its 60 m circle round the wake place.
- Two of every three places are laid, block by block, so every small part of the land holds its share. The rest are spare, for coming back.

## 2. Trees in the way

- The forest has one rule that says whether a tree stands in a cell (`DeadForest.TreeInCell`). It already asks "is this place kept free?" for the crash. The footprints go into the same question (`PlaceFill.TreesOff`).
- So there is no tree there for anybody: not drawn, not for the axe, and **no litter, since the litter is laid by asking the forest for its trees**. No heap can lie without a tree.
- It is the same on every start, because it comes from the seed. It is there before the first tree is drawn, so never in his sight.
- **Spare places are cleared too.** A thing that comes back later must not take trees out then. The price: about one clearing in three stands empty.
- No other tree moves. One exception: a fallen trunk that would lie across a footprint lies another way, or stands. The tool counts these.
- **The wreck's own 46 trees and their wood are not touched.** They are another list. A place whose footprint would hold one of them is dropped, as on the rest of the wreck's footprint, and a dropped place takes out no tree.

## 3. Weak points

1. **An old save.** Trees he felled are noted by their cell, and a missing tree cannot come back or go twice. But litter already laid stays in the save, and with its tree gone it would be a heap without a tree. **So ground he has already seen keeps its trees, and gets a new place only where the footprint holds no tree and no litter** (section 4).
2. **The forest asks from worker threads, the fill remembers its answers.** They now wait for each other. The tool measures what that costs.
3. **The litter's cap looks at neighbours.** Where trees are taken out, some pieces of the trees round it lie elsewhere than today. That is only with the switch on.
4. **The thaw side changes to fit** (Coder 3 said yes to all three questions): spacing against its own kind only, sites by page without a count, only changed sites saved. It needs two calls from here: the laid spots in an area, and the nearest free spare of a kind away from him. They come after the counts. Until then the fill is not seen in play.
5. **Even ground: 12 degrees for soldier and crate** (home, 31 Dec; it was 25 and 22). The block stands level on its lowest corner, so on a steep place a soldier's block sinks away uphill, and the fire beside it loses its logs. No level bed is dug. The count shows 15 degrees beside it. Both sheets reach 3 m, as far as the thaw side looks. The old rows in `places.csv` still say 25 and 22: they belong to PLACE-1 and are not touched here.
6. **He may not reach every place on foot.** The fill does not ask. The tool counts it.
7. **Ground where nothing fits has nothing.** The tool shows the worst way to the nearest one.
8. **A landmark can be moved by the wreck**, only if the wreck lies on the very place the land chose.
9. **Not full to the last metre.** 16 spots are tried for each square of the spacing. The tool also tries 36.

## 4. How the fill walks the land, and the save

- The land is cut into cells of a quarter of the row's spacing, tied to the land's own metres, not to the start or the wreck. The seed gives every cell one spot and one rank. A spot is a place when the ground fits and no place of a lower rank lies within the spacing.
- One spot can be answered alone, so any part of the land can be asked in any order, on any land size. No random tries.
- The wreck never enters the fill: what lies on its footprint is taken away afterwards and the neighbours do not move up.
- **A place's number is where it lies.** The first version numbered the cells of the grid, and that was NOT safe: with another spacing the same number is another place. Now the number holds the land's own metres, in quarters, and every spot lies on a whole quarter metre. So a number gives back its exact position without any sheet, whatever the spacing is. A saved line may hold the number alone, and the position still wins.
- After a tuning a changed place may be none of the new grid's. It stays where its number says, and new places of its kind keep their spacing from it.
- **Saved places on load** (Coder 3's two points): a changed place blocks new places of its kind near it, and its footprint stays free of trees even when no sheet of this world gives that place any more.
- **Save** (key `places`, one lump, so nothing far from him is lost): the sheets this world has known in short (about 0.5 KB each, normally one), the ground he has seen in squares of 64 m, and every changed place (row, number, state, when, turn).
- **Coming back:** the nearest spare place of its kind to the old one, not near him, not on what he built. None near: search wider. None at all: it stays empty and says so. An emptied place becomes a spare for others, never for its own return. No return on what he built, on a fire place or on a log pile. Berry bushes come back at their own spot.
- **No wish rules** in a row without a count. `sleeper_first` stays as it is in `places.csv`.
- **Tuned numbers reach an old save: YES (the director, 31 December).** One row, set to yes; what he took or changed stays as he left it. At 0 a world keeps the sheet in its save. The row is `place.tuned_reaches_old_save`, 1. The rules, built:
  - **Ground he has not seen:** the new numbers count in full, and the trees in the footprints go as at the start.
  - **Ground he has seen:** a new place only where its footprint holds no tree and no litter. So nothing vanishes and no heap is left.
  - **A place the new numbers no longer have, on seen ground:** the thing stays until he uses it, since nothing may vanish. The save does not list these places: it holds the older sheet and the seen squares, and works them out again. My reading of the same rule.
  - A taken place keeps its spacing free of its kind until it has come back; nothing new near him; nothing on what he built.
- **Yes, this makes a tuning look weak near his home.** Trees stand 2 to 5 m apart, and a soldier needs a circle of 3.8 m, a bush 2 m. Few such circles are free of trees and litter, so near his home he will see little of "more soldiers" and nothing of "fewer". **To judge a tuned number, start a new world or walk to new ground.** The count says how many places had no tree in the way, which is the most that could appear on seen ground.

## 5. Counts

**The plan, the director's yes of 31 Dec, stand-ins:** soldier 90 m, berry bush 80 m, crate 150 m, small dead machine 200 m apart; 12 degrees for soldier and crate; 2 of 3 laid. Counted on c3d8b1e03, six seeds, green, no refused sheet: `-executeMethod GE.Survival.Place.EditorTools.PlaceFillCount.RunAndQuit -pfOut <file> [-pfSeeds=1,2]`

All ways are straight lines from 40 random forest places he can reach on foot, not walking ways. The wreck is a circle of 60 m round the wake place, a stand-in. Soldier, crate and machine also stay 15 m off the wreck's sleepers. "Near" means laid within 300 m of the wake place.

### The way to the nearest laid one: worst / middle, and (laid on the land, near)

| Kind | Seed 1 | Seed 2 | Seed 4 | Seed 7 | Seed 19 | Seed 20 |
|---|---|---|---|---|---|---|
| Soldier 90 m | 250 / 82 (358, 10) | 443 / 91 (376, 9) | 437 / 100 (393, 14) | 443 / 116 (320, 8) | 199 / 82 (361, 10) | 373 / 88 (335, 5) |
| the same, 15 degrees | 253 / 76 (425, 12) | 363 / 77 (455, 10) | 437 / 74 (473, 13) | 330 / 73 (397, 11) | 284 / 66 (419, 10) | 459 / 85 (407, 9) |
| Crate 150 m | 393 / 148 (160, 3) | 705 / 126 (179, 4) | 428 / 153 (185, 3) | 488 / 150 (152, 3) | 431 / 148 (155, 1) | 1011 / 153 (147, 2) |
| the same, 15 degrees | 256 / 111 (195, 5) | 457 / 107 (219, 5) | 428 / 167 (214, 5) | 435 / 135 (188, 4) | 411 / 123 (179, 3) | 449 / 124 (190, 3) |
| Bush 80 m | 190 / 43 (1072, 20) | 402 / 45 (1180, 20) | 74 / 46 (1250, 20) | 102 / 44 (1049, 24) | 98 / 44 (1027, 24) | 99 / 38 (1120, 15) |
| Machine 200 m | 1013 / 277 (84, 2) | 695 / 221 (86, 2) | 948 / 231 (87, 3) | 739 / 284 (78, 2) | 951 / 285 (83, 2) | 2101 / 332 (68, 2) |
| the same, 300 m | 1349 / 428 (50, 1) | 1446 / 340 (50, 3) | 999 / 312 (56, 2) | 1423 / 350 (50, 2) | 1214 / 313 (53, 0) | 1242 / 372 (44, 0) |
| Old hull 450 m | 1119 / 238 (55, 1) | 1095 / 295 (55, 1) | 931 / 249 (58, 0) | 1383 / 371 (46, 1) | 1307 / 267 (54, 1) | 1277 / 338 (47, 0) |

**The worst seed per kind:** soldier 443 m (seeds 2 and 7), crate 1011 m (seed 20), bush 402 m (seed 2), machine 2101 m (seed 20), old hull 1383 m (seed 7).

The random places are the same for every row of a seed. Another spacing or slope lays the whole kind anew, so one worst way can grow although more are laid (seed 20: machine, and soldier at 15 degrees).

### 2 of 3 laid against 1 of 2 laid

"Back" is the straight way from an emptied place to the nearest free spare: middle / 9 of 10 under / worst. Each emptied alone, all spares free, and he is not near that spare. Every block keeps at least one laid, so more than the share is laid.

| Kind | Share | Seed 1 | Seed 2 | Seed 4 | Seed 7 | Seed 19 | Seed 20 |
|---|---|---|---|---|---|---|---|
| Soldier: near | 2 of 3 | 10 | 9 | 14 | 8 | 10 | 5 |
| | 1 of 2 | 9 | 7 | 10 | 6 | 7 | 4 |
| Soldier: back, m | 2 of 3 | 176 / 624 / 1940 | 158 / 390 / over 3000 | 151 / 426 / 2600 | 179 / 502 / 2175 | 153 / 472 / 1298 | 186 / 530 / 1222 |
| | 1 of 2 | 139 / 455 / 1044 | 132 / 291 / 792 | 134 / 275 / 2600 | 140 / 410 / 1479 | 125 / 287 / 952 | 149 / 412 / 1222 |
| Crate: near | 2 of 3 | 3 | 4 | 3 | 3 | 1 | 2 |
| | 1 of 2 | 3 | 3 | 2 | 3 | 1 | 1 |
| Crate: back, m | 2 of 3 | 375 / 1008 / 1581 | 311 / 1284 / over 3000 | 304 / 931 / 1737 | 337 / 1252 / 1779 | 270 / 841 / 1839 | 322 / 867 / 1795 |
| | 1 of 2 | 270 / 800 / 1308 | 225 / 876 / over 3000 | 233 / 652 / 1675 | 258 / 799 / 1552 | 214 / 862 / 1721 | 270 / 781 / 1795 |

- Soldiers within 300 m of the wake place come back 110 to 127 m away in the middle with 2 of 3, 105 to 117 m with 1 of 2.
- The worst way to the nearest laid soldier stays the same with 1 of 2, but for seed 19 (199 to 208 m).
- With 1 of 2 there are 15 to 20 % fewer soldiers in the land.

### Trees, cost and the rest

| | Seed 1 | Seed 2 | Seed 4 | Seed 7 | Seed 19 | Seed 20 |
|---|---|---|---|---|---|---|
| Trees taken out, whole land | 4315 | 4610 | 4897 | 3846 | 4342 | 3913 |
| within 300 m of the wake place | 90 | 91 | 89 | 104 | 106 | 38 |
| The first nine pages round him together, ms | 178 | 234 | 280 | 130 | 177 | 82 |
| One page: middle / worst, ms | 3.2 / 107 | 4.6 / 116 | 4.9 / 113 | 2.9 / 99 | 2.7 / 81 | 3.1 / 63 |

- Old hulls take about a third of the trees. On seed 1, in the 1.5 km square round him, none is left in a footprint, no new one comes, and 6 of 28899 lie or stand another way.
- **One question of a tree** to places not yet worked out: 0.001 ms in the middle, 25 of 28899 over 1 ms, **the longest 22 ms**. The main thread must therefore never ask first.
- The 15 m off the sleepers cost one soldier (seed 4) and one machine (seed 19).
- At 15 degrees the thaw side's own question today would refuse 17 to 22 % of the soldier and 16 to 22 % of the crate places; at 12 none.
- With today's `clear_m` (seed 1, for the record): crates 20 on the whole land, bushes 474, soldiers 297, machines 54.
- Another program was running beside this count, so the times are rough.

### How the cost is spread (built)

1. **While the world loads:** the nine pages of 512 m round him are worked out in the land's maker, after the crash and before any tree. A save's own places take their part when its page is read, and the pages are made again only if its sheet differs.
2. **Later pages** ahead of him (700 m), one at a time on a worker, in parts of 64 m. The lock is given back between the parts.
3. **No tree that then vanishes.** A tree on ground whose page is not made gets its answer worked out for that one spot. So the answer is always the true one and never "not known yet".
   When a loaded world has other places than the one that stood there, only the forest's tiles where the trees differ are made again (`DeadForestView.Remake`, a new method, never called with the switch off). A felled tree stays gone.
4. **The two calls** (`PlaceLand.Laid`, `PlaceLand.NextSpare`) never wait. On ground not worked out they say "not yet" and the page is made next.
5. "Not on what he built" knows his wood, his fires and log piles. Built walls, floors and roofs are not asked on this branch; the thaw side's branch adds them.
6. The degrees are in `places_fill.csv` AND in the thaw side's own code (12) today. Both must read one row when that side is built. The crate stays at 12 until a run shows that a fire's wood stays put at 15.

## 6. What is proven

**Unit tests, in Unity, 0e941d85b: 97 of 97.** The first run in Unity showed a real fault: an old save under a tuned sheet hung for ever (a walk in metres whose end was never met under Unity's rounding; outside Unity it passed). It walks by whole squares now.

**In the game, seed 1** (`PlaceLandCheck`, `-plMode`). Logs: no exception, no refused sheet; 3 lines that hold the word "refused", all three harmless (the rocks' count, the bench's place, the count of switches).

| Run | On | Result |
|---|---|---|
| off | 0e941d85b | green: no object, the forest asks the crash alone, nothing in the save |
| on: the calls, take, come back, save, load | 65de59755 | all green, 31 Dec: no exception, no refused sheet. Ground 1800 m off, not made: "not yet" in 0.25 ms, there 1 frame later with just what a fill of its own says (1 soldier); the longest frame meanwhile 49 ms |
| felled: a felled tree and one of the axe's own beside a tuned place, save, load | 0e941d85b | green: neither is there twice, the felled one stays gone, no tree in a place |
| tuned: an old save, soldiers 60 m instead of 90 | 89f978173 | green: the same 2540 trees stand, all 11 things he saw lie where they lay, no tree in a place 600 m on |
| old world: a save made without the switch, loaded with it on | 0e941d85b | green: the same 2276 trees stand, no place on ground he has seen, the new ones 600 m on |

**What loading costs on top:** 0.2 s for a new world, up to 1.6 s for the tuned save, 2.1 s for the save made without the switch. All while the world loads.

**Not proven:** 2 km over the land with every frame timed, off against on (to be run at night, alone on the PC). Only seed 1 was played. Walking ways are still straight lines. The full gate was not run.
