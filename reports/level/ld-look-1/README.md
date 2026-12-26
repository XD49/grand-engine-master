# LD-LOOK-1: a third landform for tier 1 that he can tell apart from 300 m

**Counted on the 12 km land in the Level Designer's tools, 26 December 2026. It is not the game's land.** Nothing here is in the game. No boss is assumed.

**My pick is Rock Wall: she stands on open snow with a wall of bare rock behind her.** It is the only one that looks different on a clear day and in fog, and that the land has enough of.

![Five places from 300 m](five.png)

## Weak points first

1. **It looks clearly different at two places of three, not at all of them.** The rest show less rock. Seed 1, in the picture, is a good one.
2. **It is close to Great Step of tier 2.** Both have a big wall behind. Great Step has shelves, this has one face.
3. In the game's day fog the daughter herself is gone at 300 m, at every low place. Only the wall's dark shape stays.
4. The splits here use today's places for The Cut and Still Lake. I asked only Rock Wall for room for a 250 m compound. I did not count all three together at that size.
5. How much rock he sees is counted on seeds 1 to 18 only, from one side.
6. The land has one height for each 9.8 m, so the wall is smooth. The game's own cliff rule would make it rougher.

## The candidates

| | Clear day | Fog | Enough on the land |
|---|---|---|---|
| **Rock Wall** | Yes: a dark face over her | Yes: the face stays as a shadow | **Yes** |
| Cliff Top | Yes: she stands on the skyline | Yes: the best of all | No. Never four on one seed. Only 2 of 22 have room for a 250 m compound |
| River Fork | No: flat and open, like Still Lake | No | On 13 or 14 seeds |
| Knolls | Not drawn | Not drawn | No. None at all on 10 seeds |

**On how many of 50 seeds it fits, with a fair share for each landform in tier 1:**

| | 14 / 6 / 2 / 2, as five, five, four | 12 / 7 / 3 / 2, as four, four, four |
|---|---|---|
| **Rock Wall, my rule** | **45** | **45** |
| Cliff Top | 0 | 0 |
| River Fork | 13 | 14 |
| Knolls | 0 | 0 |

- All 24 still fit on as many seeds as without a third landform: 50 and 46.
- Of the five other seeds with 14 / 6 / 2 / 2, four come out as six, four, four. Seed 42 finds only one Rock Wall.

## The rule for Rock Wall

By rule and seed only:

- Bare rock steeper than 42 degrees, at least 30 m high, 30 to 180 m behind her, as wide as a good part of her view.
- Level ground under her.
- Open ground in front. From 300 m out he sees her foot, and he stands at most 20 m below her.
- Room for a 250 m compound within 100 m.

The open ground is what makes it work. My first rule did not ask for it. Then she often stood on a high shelf and he looked up at plain snow.

**How much bare rock is in the middle of his view from 300 m, seeds 1 to 18:**

| | Clear day, middle place | In fog, middle place |
|---|---|---|
| **Rock Wall, my rule** | **21 %** | **13 %** |
| The Cut | 10 % | 5 % |
| Still Lake | 0 % | 0 % |

More than 15 % rock: 51 of 77 Rock Walls, 20 of 92 Cuts, 7 of 83 Still Lakes. So one Rock Wall in three could still be taken for a Cut.

![Rock Wall on seed 1](rock_wall.png)

## Her ground there

A snow floor at the foot of the wall. Across her 80 m it falls 9 m on the middle place, 25 m at the steepest tenth. So stations step up a little towards the wall. The wall closes the back: he can come from three sides, not four. For the compound this gives rows along the foot of the wall, the yard on the open side.

## Tools

In `tools/level/ld_gen8`: `tier1_forms.py` (the four landforms), `tier1_look.py` (search), `tier1_look_open.py` (the open ground), `tier1_look_draw.py` (pictures), `tier1_look_count.py` (rock in view). All seeds are in `numbers.json`.
