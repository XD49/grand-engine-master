# RECIPES-1: every recipe that exists today

29 Dec 2026, Coder 5. Data only; no game code changed.
The table is [recipes.csv](recipes.csv): 42 rows for 29 things.
It follows the office's `HOW-TO-WRITE-A-TABLE.md` and the RECIPES columns of `data-model-v1.md`. Nothing in the game reads it yet.

| Column | What it holds |
|---|---|
| id | unique. Where a recipe exists in several places it ends in `_a` to `_e` |
| inputs, outputs | a list of `thing:pieces` |
| inputs_kg, outputs_kg | a list of `thing:kg`. Added to the model: some needs are by weight |
| made_where | hand, bench, bench_2, in_place, fire, sawing_place |
| seconds, strikes | the time, or the axe strikes |
| tool | needed and kept |
| unlocked_by | the thing that must come home first; empty = always shown |
| condition | what a list cannot say: a distance, a size, what he wears |
| output_rule | when the output is not a plain count |
| recipe, where_in_code, source, note | the shared name, the branch and switch, the file and line, remarks |

**Weak points first**
- Nothing here was checked in play. It was read from the code.
- Trunk rows are read at `ba269c6f0`. Rows marked `survival/craft-weight-1` are read at `58047a726`, and their `numbers.csv` lines are that branch's lines.
- Paths are under `GrandEngine/Assets/_Survival/`. `numbers.csv` is `GrandEngine/Assets/StreamingAssets/Balance/numbers.csv`.
- Costs of the building pieces are also saved in four scenes. They are the same as the code today, but a scene's number wins over the code's.
- The first fire, feeding a fire and thawing a sleeper are left out: they are rules of heat, not a fixed cost.
- A snow test wall is named in the audit. I found no cost for it in code.

## Where two places disagree (I did not pick)

| Thing | A | B | C | D |
|---|---|---|---|---|
| Bench | 12 sticks | 4 thin dead wood pieces | 6 scrap metal | 30 kg logs + 10 kg scrap metal |
| Warm clothes | 3 cloth | 6 cloth, no coat worn | the coat worn + 3 cloth + 2 metal (row e: 6 cloth + 2 metal without a coat) | 1 coat + 4 cloth, comes out as an item |
| Rifle ammo | 1 powder tin + 1 metal, gives magazines | 1 powder + 2 kg plate, gives an ammo box | | |
| Sledge | 4 logs + 6 reeds, at the bench | 40 kg logs + 6 sticks, row only | | |

A bench built by hand is A or B by a setting, C is the craft slice, D is the weight playground.
One stone cost also serves two sizes: the slab of 4 m radius and the one of 8 m radius both take 3 stones.

## Ids that must be settled in the thing table first
- 23 ids used here have no row in THINGS-1 (`a4f9bac6c`): bench_2, binoculars, cloth, glass, hot_food, lean_to, machine_part, metal_big, post, post_wall_panel, powder, powder_tin, rock_ring, sawing_place, shelter, stone_slab, stone_slab_big, tin_can, wood, wood_box, wood_floor, wood_stair, wood_wall.
- `wood` means any piece of the right size. A table of things has no such row: it needs a group, such as a tag.
- Hot food is a state of a tin, not a thing of its own.
- Cloth is `scrap` in the trunk and `cloth` in craft-weight-1.
- Powder is `powder tin` in the trunk (the space is not allowed in an id, so `powder_tin` here) and `powder` in craft-weight-1.
- A hand rock is `cobble` in both, and "stone" or "hand rock" on screen.
- `metal` is counted in pieces in the trunk and in kg in craft-weight-1.
- The coat is not a thing in the pack in the trunk. It is a warmth number on his body.

## What one maker function needs that the two-column view and `Core/CraftAsk` cannot do

`CraftAsk` holds one craft at a time. The two-column view has two fixed rows (clothes, ammo) and the pack's BY HAND list has two fixed rows (axe, bench).

1. A list of any length, read from the table.
2. A need by count and a need by kg. Today `CraftAsk` holds whole numbers only.
3. A need by size: a post is "1.4 m long, 8 cm thick". 3 recipes ask this way (lean-to, bench B, post wall).
4. A need that is kept, not spent: the axe for sawing and splitting.
5. A need that is worn, not carried: the coat.
6. One of several: any of three foods, or a branch or a held pole for a post.
7. An output with a count, and an output that depends on the input: a log gives 8 sticks a metre, sawing gives 80% of the kg.
8. A place: hand, bench, bench level, sawing place, beside a burning fire, or in place in the world.
9. One rule for where the materials may lie: pack, on the ground within a reach, or both. Today the reach is 4.5 m for the sledge, 5 m for the slice and 5 m for craft-weight-1.
10. Time: none, seconds, seconds a kg, a held key, or axe strikes. It must stop if the fire goes out.
11. Where the output goes: the pack, his body, the output point on the ground, or the built thing itself.
12. Take all or take nothing. If one thing is short, nothing is spent.
13. Part payment, for things built piece by piece (bench A and B, lean-to), and the cost given back when a building piece is taken down.
14. When it shows: always, or once its key material has come home, and once only for a bench.
15. A named reason when it cannot be made, so the screen can say it.

## What one screen needs
- Rows built from the table, with scrolling. Nothing about a recipe written in the screen.
- Per row: name, what it gives and how many, each need as have / need with its unit (pieces or kg), the tool, the place, the time.
- The same row drawn in the pack (by hand), at the bench, and in build mode, filtered by place.
- Progress for work that takes time.
- A mark for a recipe that has just appeared.

`Craft/CraftBook.cs` and `Craft/CraftProcess.cs` on craft-weight-1 already do points 1, 2, 4, 9, 12, 14 and 15, and timed work by kg. Their recipes are still written in code, so they would have to read this table instead.
