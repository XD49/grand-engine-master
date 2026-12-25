**Counted on the new 12 km land (a changed copy in my tools, not the game's land), seeds 1 to 20.**

# LD-GIANT-3: the mountain opens toward the start

Level Designer, 25 Dec 2026. A study in my tools. Nothing was run in Unity and no game code was touched.

**Answer: the high pocket now faces the start, and he walks nearly straight into it.** On seeds 1 to 5 the walk to its middle was 4.3 to 5.3 km. Now it is 2.1 to 3.2 km. Every one of 20 seeds has a valid start that sees the mountain.

![Seed 1 before and now](skyline_seed1.png)

![Map of seed 1](map_seed1.png)

## Weak points first

1. **There is less high ground than before.** On seed 1, land over 286 m is 13 % of the 12 km land. With the old shape it was 20 %. Flat ground up there falls from 838 to 541 ha.
2. **From the start he sees a part of the pocket, not all of it.** On 19 seeds he sees 15 to 31 % of its floor. On seed 9 he sees 3 %, because no spot there passes all the rules.
3. **The start is often levelled ground.** On 19 of 20 seeds I make a 60 m circle flat. Before that, the ground in it varied by up to 7 to 17 m. A player may notice a round flat place.
4. **He cannot walk to the tower.** On foot he stops at 564 to 633 m, and the top is at 718 to 774 m. Bare hands reach the top on seeds 1 to 5. I did not check the other seeds for this.
5. **The first high flat is not nearer on seed 1.** It was 1.4 km away with the old shape at 12 km, and it is 2.7 km now. The old shape had a flat on its front edge.
6. **The mountain is still drawn by hand.** The crown, the pocket and the steps sit at fixed places in it. The seed turns it and wears it differently.
7. **The cliff band round the crown is still there.** It waits for the answer on climbing gear.

## 1. Why the pocket faced away

- **It was not the Watcher's seat.** My generator has no rule for that seat. I drew the pocket behind the crown by hand.
- **Now the crown stands at the back and the pocket lies in front of it.** The floor starts low at the mouth and rises to about 430 m.
- **The top is a point now.** It was a wedge.

## 2. The way to the pocket

The pocket's middle is the same spot of the shape before and now. "Before" on seeds 1 to 5 is the 8 km land the director looked at.

| | Seed 1 | Seed 2 | Seed 3 | Seed 4 | Seed 5 | Middle of 20 seeds |
|---|---|---|---|---|---|---|
| Walk before | 4.8 km | 4.8 km | 4.3 km | 5.3 km | 4.8 km | |
| **Walk now** | **3.2 km** | **2.9 km** | **2.1 km** | **3.0 km** | **2.2 km** | **2.3 km** |
| Straight line now | 3.0 km | 2.8 km | 1.9 km | 2.8 km | 2.0 km | |
| Height over the start | 347 m | 360 m | 325 m | 359 m | 359 m | 330 m |
| First high flat of 15 ha or more, before | 2.7 km | 2.3 km | 1.9 km | 4.0 km | 2.9 km | |
| First high flat of 15 ha or more, now | 2.7 km | 2.3 km | 1.8 km | 2.2 km | 1.8 km | 2.0 km |
| Start to the top, straight | 3.7 km | 3.5 km | 2.8 km | 3.5 km | 2.8 km | 2.9 km |

- "High" means over 286 m above the start.
- On all 20 seeds the walk to the pocket is 4 to 15 % longer than the straight line. Before, it was 16 to 55 % longer on seeds 1 to 5.

![Seeds 2 to 5](skyline_seeds2-5.png)

Maps: [seed 2](map_seed2.png), [seed 3](map_seed3.png), [seed 4](map_seed4.png), [seed 5](map_seed5.png).

## 3. The tower's light

![What the light sees](light_seed1.png)

- **It sees 35 to 37 % of the land,** on 20 seeds. The old seat on the flank saw 59 to 61 % on the smaller 8 km land.
- **It sees the start on all 20 seeds.**
- **Within 1.5 km of the start** it sees 57 to 70 % of the ground.
- **The big blind areas** are the outer rim and the land behind the mountain's wings. On seed 1 the two largest are 40 and 24 km².
- The light is 60 m over the summit. That height is a guess. Fog is not counted.

## 4. The start search

**What failed:** two rules together, "flat ground" and "sees the mountain". On seeds 2, 3 and 4 there were flat spots and there were spots with a view, but no spot had both.

**What I changed:**

1. The start must lie in front of the mountain. The search tries straight in front first, then wider.
2. It may lie 2.5 to 3.5 km from the mountain's centre. It was 2.9 to 3.5 km.
3. It must see at least 15 % of the pocket's floor. This is given up only if no spot has it, which happens on seed 9.
4. If no flat spot is left, it takes the least uneven one and levels a 60 m circle.

**What I did not change:** it must still see the top 170 m of the mountain, and it is still near water.

## For the director

**Is this the mountain?** Please judge by the seed 1 picture and the seeds 2 to 5 picture together.

Numbers: [numbers.json](numbers.json). Tools in `tools/level/ld_gen8`: `make_massif.py` (new settings `formOpen`, `startFrontTan`, `startSeesPocket`, `startLevelM`), `open_count.py`, `open_sight.py`, `open_draw.py`. With the new settings off, seed 1 of the 8 km land comes out exactly as before.
