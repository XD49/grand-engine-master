# LD-LOOK-1: a third landform for tier 1 that he can tell apart from 300 m

**Counted on the 12 km land in the Level Designer's tools, 26 December 2026. It is not the game's land.** Nothing here is in the game. No boss is assumed.

**My pick is Rock Wall: she stands on open snow with a wall of bare rock behind her.** It is the only one that looks different on a clear day, and in fog at about half its places, and that the land has enough of. **With Art's real compound it gets its fair share on 39 of 50 seeds,** not on 45 as I wrote first.

![Five places from 300 m](five.png)

## Weak points first

1. **My 45 of 50 was for a circle of 250 m. That is too small.** Art's compounds need a circle of 251 to 320 m. I tested again with Art's drawings, wall and rail yard included. See the table under "Room for her".
2. **It looks clearly different at two places of three on a clear day, and at fewer than half in fog.** Seed 1, in the picture, is a good one.
3. **A river runs close to nearly every one.** On 211 of 217 places it is within 125 m of her. A river here is one that drains 25 ha or more. In the picture it runs down the wall and past the post. At The Cut it is 197 of 206, at Still Lake 119 of 177. No station stands on a river bed, but her wall crosses one almost every time.
4. **It is close to Great Step of tier 2.** Both have a big wall behind. Great Step has shelves, this has one face.
5. In the game's day fog the daughter herself is gone at 300 m, at every low place. Only the wall's dark shape stays.
6. The splits here use today's places for The Cut and Still Lake. Only Rock Wall is tested with Art's compound. I did not count all three together with it.
7. How much rock he sees is counted on seeds 1 to 18 only, from one side.
8. The land has one height for each 9.8 m, so the wall is smooth. The game's own cliff rule would make it rougher.

## The candidates

| | Clear day | Fog | Enough on the land |
|---|---|---|---|
| **Rock Wall** | Yes: a dark face over her | At about half: the face stays as a shadow | **Yes** |
| Cliff Top | Yes: she stands on the skyline | Yes: the best of all | No. Never four placed on one seed. Only 75 of 394 spots have room even for a 250 m circle, on 13 seeds |
| River Fork | No: flat and open, like Still Lake | No | On 13 or 14 seeds |
| Knolls | Not drawn | Not drawn | No. None at all on 10 seeds |

**On how many of 50 seeds it fits, with a fair share for each landform in tier 1:**

| | 14 / 6 / 2 / 2, as five, five, four | 12 / 7 / 3 / 2, as four, four, four |
|---|---|---|
| **Rock Wall, with Art's compound** | **39** | **39** |
| Rock Wall, a fortress allowed too | 42 | 43 |
| Rock Wall, only a 250 m circle | 45 | 45 |
| Cliff Top | 0 | 0 |
| River Fork | 13 | 14 |
| Knolls | 0 | 0 |

- All 24 still fit on as many seeds as without a third landform: 50 and 46.
- **The fortress numbers on this page are old:** 42 and 43 seeds here, and 32 places below. I counted them at 40 degrees and before the new floor rule. The decided limit is 35. The 39 seeds with Art's compound do not change.
- With Art's compound and 14 / 6 / 2 / 2, the 11 other seeds hold one to four Rock Walls. Seed 42 finds only one.

## The rule for Rock Wall

By rule and seed only:

- Bare rock steeper than 42 degrees, at least 30 m high, 30 to 180 m behind her, as wide as a good part of her view.
- Level ground under her.
- Open ground in front. From 300 m out he sees her foot, and he stands at most 20 m below her.
- One of Art's whole compounds stands within 100 m, with its wall and rail yard. My first rule asked for a 250 m circle.

The open ground is what makes it work. My first rule did not ask for it. Then she often stood on a high shelf and he looked up at plain snow.

**Room for her.** Of the 217 places my first rule picked with 14 / 6 / 2 / 2:

| What stands there within 100 m | Places |
|---|---|
| One of Art's compounds, on ground up to 25 degrees | 174 |
| Only Art's fortress, on ground up to 40 degrees | 32 |
| Neither | 11 |

**How much bare rock is in the middle of his view from 300 m, seeds 1 to 18:**

| | Clear day, middle place | In fog, middle place |
|---|---|---|
| **Rock Wall, my rule** | **21 %** | **13 %** |
| The Cut | 10 % | 5 % |
| Still Lake | 0 % | 0 % |

**Places with more than 15 % rock:**

| | Clear day | In fog |
|---|---|---|
| **Rock Wall** | 51 of 77 | **35 of 77** |
| The Cut | 20 of 92 | 11 of 92 |
| Still Lake | 7 of 83 | 1 of 83 |

So on a clear day one Rock Wall in three could be taken for a Cut. In fog it is more than half, and 13 of the 77 show under 5 % rock. This is for the first places. I did not count it again for the ones that hold Art's compound.

![Rock Wall on seed 1](rock_wall.png)

## Her ground there

A snow floor at the foot of the wall. Across her 80 m it falls 9 m on the middle place, 25 m at the steepest tenth. So stations step up a little towards the wall. The wall closes the back: he can come from three sides, not four. For the compound this gives rows along the foot of the wall, the yard on the open side.

## Tools

`tier1_look_art.py` tests the spots with Art's drawings.

In `tools/level/ld_gen8`: `tier1_forms.py` (the four landforms), `tier1_look.py` (search), `tier1_look_open.py` (the open ground), `tier1_look_draw.py` (pictures), `tier1_look_count.py` (rock in view). All seeds are in `numbers.json`.
