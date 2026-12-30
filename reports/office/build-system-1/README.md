# BUILD-SYSTEM-1: the whole building system (ROUGH HALF, for steering)

This is the first half only: the support rule, three landscapes, and the pictures. Design only; nothing built, nothing run in the game. The full page (nine points, other landscapes, rotation, enemies, cold, cost, save, order) follows.

- **READ** = seen in the code at trunk `db621ca97`. **WORKED OUT** = computed by `rules.py` here (output `rules.txt`). **CHECKED** = looked up on the web, source given. **GUESSED** = my judgement.
- Base: `office/grid-frame-1` `bd503520f`. What is FIXED in the order is not reopened.
- Pictures (not in git): `office-stills/build-system-1/`, seven, each as SVG and PNG, drawn by `draw.py` here.

## The rule (the pick)

> **A piece holds if what it stands on holds.**
> **A floor holds 3 squares from a column top, a wall top or a beam.**
> **A line of beams holds 4 squares past its last column, and 8 squares between two columns.**

| Piece | Number | In his words |
|---|---|---|
| Floor | 3 from a support | as today (20 Dec) |
| Beam, past its last column | 4 squares | two beams |
| Beam, between two columns | 8 squares | four beams |
| Column, wall, stair, rock block | none | hold if what is under them holds; walls beside each other as today |

- **What carries what:** ground carries rock block, column, wall. Rock block and column carry everything. A beam carries walls, columns and stairs. A wall top carries a floor or a beam. A floor carries nothing but him and a box, as today.
- **A support for a beam line** is a column, wall top or rock block under it, or its end lying against a beam that sits on a support or between two.
- **Height:** no limit on a column stack, as wall stacks have none today (READ `Loop/Grid/GridBuild.cs:296-320`).
- **What it does to what he has played: nothing.** Floors keep 3 (READ `:55, 457-470`). Walls keep today's rule. Only the new pieces get the new numbers. This withdraws question 1 of GRID-FRAME-1 (walls under one rule): the order fixes walls as they are.
- **Why the beam is the "integrity":** a floor carries no wall. So a house needs beams under its walls, and beams need a column at their end or two columns. One column can still hold a patch of floor, as one wall post does today, but not a house.

## Three rules, six builds

WORKED OUT, `rules.txt`. Rule 1 is GRID-FRAME-1's (everything lying reaches 3). Rule 2 is the pick. Rule 3 is the fading strength of Valheim's kind: 100 at the ground, less 10 a metre up, less 25 a square sideways (12 along a beam), holds from 10.

| Build | 1. Reach 3 for all | 2. Reach and span (pick) | 3. Fading strength |
|---|---|---|---|
| Hut 3 x 3 on 20 degrees, 4 corner columns, walls on beams | holds | holds | holds |
| The same hut on one corner column | 7 of 8 walls hold | **4 of 8 walls hold** | all hold |
| The same hut on one column under the middle | all hold | **no wall holds**, the floor does | all hold |
| Fewest columns for the whole hut | 1 | **2** | 1 |
| 6 x 6 on 9 columns by eye | holds | holds | holds |
| 6 x 6 on its 4 corner columns | 4 floors fall | **holds** (beams span the sides) | 2 floors fall |
| Off a cliff: walls how far out | 2 m | **4 m** | 6 m |
| Off a cliff: deck how far out | 3 m | **7 m** (4 of beam, 3 of floor) | 6 m |
| Bridge between two columns: floors alone | 6 m | 6 m | 4 m |
| Bridge between two columns: beams | 6 m | **8 m** | 10 m |
| Platform on a tower 1 / 3 / 5 / 8 m high: floor reach | 3 / 3 / 3 / 3 | 3 / 3 / 3 / 3 | 3 / 2 / 1 / 0 |
| Hut loses one downhill corner column | nothing falls | nothing falls | nothing falls |
| Hut loses both downhill columns | nothing falls | **2 walls and their beam fall** | nothing falls |

**Why rule 2**
- **Rule 1 has no beams to speak of.** A beam reaches no farther than a floor, a bridge is no longer with beams than without, and one column holds a hut.
- **Rule 3 breaks a fixed rule.** "Floor on any wall height, 3 m reach" does not survive a strength that fades with height: on a 5 m tower the floor reaches 1. Its numbers can be tuned, but then he must read colours to know what holds. He cannot predict it by counting.
- **Rule 2 is counted on one hand:** 3 for a floor, two beams out, four beams between. Beams build longer (8 against 6, 7 m off a cliff against 3). A house needs real columns under its walls.
- **Its weak spot:** nothing weighs anything. A wall at the far end of a beam costs nothing. That is the price of a rule he can count.

## How other games do it (method only)

CHECKED on the web, 30 Dec; community pages, not the makers' own.

| Game | Method | Source |
|---|---|---|
| Valheim | A support number spreads from the ground and fades with each piece: a cap per material, a loss going up and a bigger loss going sideways. Wood: 100, loses 1/8 up, 1/5 sideways. Stone: a high cap, but loses everything in one sideways step. Weight plays no part. The best colour is blue | gamever.io "Why your Valheim build collapsed"; valheim.fandom.com "Stone structures", "Wood iron structures" |
| 7 Days to Die | Each block has a mass and a load it can hold sideways; a block's reach is load divided by mass (wood about 8 blocks). Straight up is unlimited | 7daystodie.fandom.com "Max Load"; gamever.io "How structural integrity works in 7 Days to Die" |
| Rust | A percentage per piece: full on the ground, less the farther up or out. Shown when he looks at a piece with the hammer | xgamingserver.com "Rust base building guide"; rust.facepunch.com devblog 35 |
| Conan Exiles | Foundations on the ground are full; each piece away loses some; at nothing it falls; a piece at 20 or less takes no more | xgamingserver.com "Conan Exiles building guide"; conanexiles.com wiki copy |

- All four are of rule 3's kind: a number that fades from the ground. None counts squares between two supports.
- **On home's "similar to Valheim":** in Valheim nothing snaps to a grid, and support fades with height. Ours is a grid with whole levels and a count that does not fade with height. The likeness is only that columns and beams carry.
- I could not confirm Valheim's full colour scale (green, yellow, red) or Conan's exact loss per piece from these pages, so the page does not state them.

## Three landscapes

Numbers WORKED OUT in GRID-FRAME-1 (`frame_sums.txt` there) and `rules.txt` here.

**A slope (picture 1).**
- **Start:** the first piece (bench, rock block or column) fixes the build's level 0 at the highest ground under its own square. All levels are whole steps from there.
- **Columns:** each goes from its level down to the lowest ground under its foot, in parts of 1 and 2 m. What is too long sinks in: at most 1.1 / 1.2 / 1.35 m on 10 / 20 / 35 degrees.
- **A 3 x 3 hut:** 4 corner columns: all 1 m on 10 degrees, two of 1 and two of 2 on 20 and 35.
- **A 6 x 6:** under rule 2 the 4 corner columns hold it; by eye he would set 9. The tallest is 2 / 3 / 5 m on 10 / 20 / 35 degrees.
- **Refused:** a wall piece set straight on sloping ground, as today ("not flat here"). The message should now say "set a column or a rock block".

**A cliff edge (picture 2).**
- **Start:** on the cliff top, as on flat ground.
- **Overhang:** beams 4 squares past the last column; walls may stand that far. Floors 3 more: a deck 7 m out.
- **Refused:** the next beam, with "6 past the column (4 at most): set a column". A column set from the overhang goes down to the ground below, however deep; if he cannot afford its length, he is told the length.
- **Open point:** a column 9 m down a cliff is allowed by the rule. A limit on length would be one more number (question for him in the full page).

**A hollow (picture 3).**
- **Start:** on one rim. The level is the rim's.
- **Deck:** columns on both rims, 8 squares of beam between them, walls anywhere on the beams. A wider hollow needs a column in it, as long as the hollow is deep there.
- **Refused:** nothing new. The hollow itself is never touched.

## Pictures

In `office-stills/build-system-1/` (SVG and PNG, 35 to 86 KB each as PNG). Each looked at.

1. `1_slope_20`: the hut on a 20 degree slope, levels, sunk feet.
2. `2_cliff_overhang`: beams 4 out, floors 3 more, the refused square.
3. `3_deck_over_hollow`: 8 squares of beam between two columns.
4. `4_the_rule`: the three sentences as four small drawings.
5. `5_two_builds_from_above`: a straight and a turned build on the machines' 1 m map: 5 columns close 5 map squares straight, 11 turned 30 degrees.
6. `6_ghost_before_placing`: the ghost says a column's length and how much sinks, a beam's count, and why not.
7. `7_what_falls`: a gnawed column: what holds, what falls, in what order.

They show shapes and counts only. Thickness, colours and how the ghost looks are not decided by them.

## Still to come in the full page

Flat ground, rock step, frozen pond, deep snow, the forest, a wreck piece; rotation with one pick and the prices of faults 2 and 3; the grid shown; enemies in days; cold, wind, fire, snow (with the Office Coder's facts); cost and hauling; save and co-op; the order of building; at most five questions.

## Weak points so far

- Nothing was run in the game. The six builds are a model on squares, one level at a time.
- 4 and 8 are my numbers. They are picked so that beams count in whole beams and a bridge beats a floor; he tunes them.
- A beam's end against another beam counts as a support. That lets a corner beam hang on its neighbour, which is why the hut keeps standing with one column gone. It is the least obvious part of the rule for a player.
- The other games' numbers are from community pages and change with patches.
