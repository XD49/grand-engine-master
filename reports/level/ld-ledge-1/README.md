# LD-LEDGE-1: a third landform for tier 1, the low ledge

**Counted on the 12 km land in the Level Designer's tools, seeds 1 to 50. It is not the game's land, and nothing here is in the game or on the rules page.**

**No boss is assumed for the ledge.** The director decided eight types, each with a boss. The ledge would be a ninth kind of place, for repeat raids only. A boss for it is the director's to add.

**With the ledge, tier 1 repeats each kind of place 4 or 5 times, not 7.** Both splits fit on the same seeds as without it.

![A low ledge, seed 1](ledge_seed1.png)

Level ground with a rise behind it and a drop in front. On this one the land is 79 m higher 150 m behind her, and 48 m lower 150 m in front.

## Weak points first

1. **It is a soft step in a snow slope, not a cliff.** The steepest ground near this one is 46 degrees. Bare hands climb to 60, so a player can come at her from every side.
2. **It is Great Step's landform, only lower.** Great Step in tier 2 is also a shelf. The two may feel alike.
3. **The shape alone was not enough.** My search moves a daughter to the nearest level ground. In my first count only 127 of 231 still stood on a ledge there. The others stood on the flat below the slope. So I added a test, and the numbers below use it.
4. **This picture is one of the better ones on seed 1.**
5. **Nobody has walked this.**

The test: on her level square, the land 150 m behind is at least 15 m higher, and the land 150 m in front at least 15 m lower. 15 m is my own guess. About 4 in 10 of the spots pass. The poorest seed has 20 of them, the middle one 37.

## What changes in the splits

| How often each stands | 12 / 7 / 3 / 2 | with the ledge | 14 / 6 / 2 / 2 | with the ledge |
|---|---|---|---|---|
| The Cut | 6 | **4** | 7, on 5 seeds 8 | **5** |
| Still Lake | 6 | **4** | 7, on 5 seeds 6 | **5**, on 14 seeds 4 |
| Low ledge | none | **4** | none | **4**, on 14 seeds 5 |
| Fits on | 46 seeds | 46 seeds | 50 seeds | 50 seeds |

- One of each of The Cut and Still Lake is the boss's. The ledges are all repeat raids.
- **With a stricter test, 30 m on both sides,** both splits still fit on the same number of seeds. But there are fewer ledges: 14 / 6 / 2 / 2 then gets fewer than four on 13 seeds, and one seed gets none.
- 12 / 7 / 3 / 2 fails on seeds 7, 8, 40 and 49, with or without the ledge. Tier 3 has no room there for a third.
- Tiers 2, 3 and 4 keep their numbers. In tier 2 the mix shifts a little: with 14 / 6 / 2 / 2, Great Step stands only once on 10 seeds, not 6.
- All old rules are kept, and new daughters stand 2 km or more from home.

**My view:** worth taking if tier 1 gets 12 or more. It brings the most change for the least work, because it needs no new land. But it only helps if the place on the ledge is built differently from the other two.

## Tools

`tools/level/ld_gen8/tier_split_all.py` with `THIRD=16 LEDGE=15 FAR=2000`, and `tier1_ledge_draw.py` for the picture. All 50 seeds are in [numbers.json](numbers.json).
