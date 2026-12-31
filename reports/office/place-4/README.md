# PLACE-4: things placed by the land and the seed, no counts

Order of the director through home, 31 December, with his words of 09:00 UTC on open ground. Branch `office/place-4` from `office/joint15-office` 0b0cab83c, not in joint-15.
**State: the fill, its sheet, its tests and the count tool are written. Nothing in the game calls them. The counts are not run yet (section 5).**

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
- After a tuning a changed place may be none of the new grid's. It stays where its number says, and new places of its kind keep their spacing from it (not built yet).
- **Saved places on load** (Coder 3's two points, not built yet): a changed place blocks new places of its kind near it, and its footprint stays free of trees even when the tuned numbers no longer give that place. So the forest's rule must be asked with the saved places as well, before the first tree is worked out; otherwise a tree grows through a thawed block.
- **Save:** only changed places (row, number, when) and spare ones now laid, about 20 bytes each.
- **Coming back:** the nearest spare place of its kind to the old one, not near him, not on what he built. None near: search wider. None at all: it stays empty and says so. An emptied place becomes a spare for others, never for its own return. No return on what he built, on a fire place or on a log pile. Berry bushes come back at their own spot.
- **No wish rules** in a row without a count. `sleeper_first` stays as it is in `places.csv`.
- **Tuned numbers reach an old save: YES (the director, 31 December).** One row, set to yes; what he took or changed stays as he left it. For a later "no" the save would hold the text of its own sheet, about 1 KB (`PlaceFill.SheetOf`). The row and the rules below are not built yet:
  - **Ground he has not seen:** the new numbers count in full, and the trees in the footprints go as at the start.
  - **Ground he has seen:** a new place only where its footprint holds no tree and no litter. So nothing vanishes and no heap is left.
  - **A place the new numbers no longer have, on seen ground:** the thing stays until he uses it, since nothing may vanish. For that the save must hold the seen places too, about 25 bytes each. My reading of the same rule.
  - A taken place keeps its spacing free of its kind until it has come back; nothing new near him; nothing on what he built.
- **Yes, this makes a tuning look weak near his home.** Trees stand 2 to 5 m apart, and a soldier needs a circle of 3.8 m, a bush 2 m. Few such circles are free of trees and litter, so near his home he will see little of "more soldiers" and nothing of "fewer". **To judge a tuned number, start a new world or walk to new ground.** The count says how many places had no tree in the way, which is the most that could appear on seen ground.

## 5. Counts

**The plan since 31 Dec, the director's yes, as stand-ins:** soldier 90 m, berry bush 80 m, crate 150 m, small dead machine 200 m apart; 12 degrees for soldier and crate. The table below is from before that (soldier 120, bush 150, machine 300). The six seeds are being counted with the new numbers.

One run without a scene: `-executeMethod GE.Survival.Place.EditorTools.PlaceFillCount.RunAndQuit -pfOut <file> [-pfSeeds=1,2]`. Seed 1 is counted (72b347147, green); seeds 2, 4, 7, 19 and 20 follow.

All ways are straight lines from 40 random forest places he can reach on foot. The wreck is a circle of 60 m round the wake place, a stand-in. Soldier, crate and machine also stay 15 m off the wreck's sleepers.

**Seed 1** (9.7 km2 of forest, 96 % of it reached on foot): the way to the nearest LAID one

| Kind | Setting | Laid on the land | Worst | 9 of 10 under | Middle | Within 300 m of the wake place |
|---|---|---|---|---|---|---|
| Soldier | 120 m, 12 degrees (plan) | 224 | 365 m | 250 m | 104 m | 5 |
| Soldier | 120 m, 15 degrees | 256 | 365 m | 226 m | 95 m | 4 |
| Soldier | 90 m, 12 degrees | 358 | 250 m | 226 m | 81 m | 10 |
| Soldier | 90 m, 15 degrees | 424 | 253 m | 197 m | 76 m | 12 |
| Soldier | 120 m, 12 degrees, old `clear_m` | 195 | 544 m | 285 m | 119 m | 4 |
| Crate | 150 m, 12 degrees (plan) | 161 | 393 m | 238 m | 127 m | 5 |
| Crate | 150 m, 15 degrees | 193 | 256 m | 233 m | 111 m | 5 |
| Crate | 150 m, 12 degrees, old `clear_m` | 57 | 1560 m | 796 m | 205 m | 1 |
| Bush | 150 m (plan) | 398 | 225 m | 126 m | 70 m | 6 |
| Bush | 80 m | 1073 | 190 m | 78 m | 43 m | 20 |
| Bush | 150 m, old `clear_m` | 264 | 406 m | 238 m | 117 m | 4 |
| Machine | 300 m | 50 | 1349 m | 882 m | 428 m | 1 |
| Old hull | 450 m | 55 | 1119 m | 768 m | 238 m | 1 |

The crate and bush rows are counted with soldiers 120 m apart; the bush at 80 m is laid after the others and moves none of them. The landmark: one, 4.1 km from the wake place.

- **Trees taken out:** 3370 on the whole land (old hulls 1609, soldiers 732, crates 550, bushes 264, machines 176, landmark 39), 56 of them within 300 m of the wake place. With soldiers at 90 m and bushes at 80 m: 4212 and 82. No tree is left in a footprint, no new tree comes; 3 of 28899 in the 1.5 km square round him lie or stand another way.
- **Few spare places.** Soldiers 224 laid and 68 spare, crates 161 and 43, machines 50 and 10. Within 300 m of the wake place there are no spare soldiers or machines and 1 spare crate. More than two of three are laid because every block with a place has at least one laid. So a thing often comes back far away.
- **Steep ground is what limits soldiers and crates:** about 80 % of their spots in the forest are too steep or wet. At 15 degrees the thaw side's own question today would refuse 82 of 344 soldier places and 43 of 245 crate places; at 12 it refuses none.
- **The 15 m off the sleepers cost no place** on this seed: they lie 476 to 591 m from the wake place.
- **Cost:** a page of 512 m takes 1.1 ms in the middle and 62 ms at most; the first nine round him 97 ms together. So it must be spread out or done while the world loads. In the forest check, 1.5 km square, 2425 ms became 2574 ms.
- **Fuller:** with 36 spots tried instead of 16 there would be 357 soldiers instead of 292, 252 crates instead of 204, 429 bushes instead of 398.

### How the cost is spread (a plan, nothing built)

The trees need the places first, so this follows how the forest already works: it makes its trees tile by tile on worker threads and shows a tile only when it is done.

1. **While the world loads:** the save's changed places are read first, then the nine pages of 512 m round him are worked out, then the forest starts. Loading waits for them (seed 1: about 0.1 s).
2. **Later pages** are worked out ahead of him, on a worker, a few cells at a time. The lock is given back between the parts, so the main thread never waits for a whole page. No page is ever worked out in one frame.
3. **No tree that then vanishes.** The rule asks the places before it makes a tree, and there is no answer "not known yet": a tile whose places are not worked out waits, and is not shown. So a tree is either never there or stays. The litter and the axe ask the same rule.
4. **The soldiers, crates and bushes** of a page appear only when the page is done, which must be farther out than he can see them.

Two things to watch. The main thread must not ask about ground whose page is not done; near him it always is, unless he is moved far in one step, and then it is loading again. And the longest single question decides how long the lock is held: the count measures it.

## 6. What is proven

72b347147: all 82 tests of the Place folder green. They cover the spacing inside a kind, footprints between kinds, the same places whichever way the land is walked, a number that gives back its place whatever the spacing, and a laid one in every small part. The count on seed 1 checks the same on the real land and came out green, with no refused sheet.

Not proven: anything in play. Nothing is wired in: no switch, no save, no thaw side, no walking distance (all ways are straight lines).
