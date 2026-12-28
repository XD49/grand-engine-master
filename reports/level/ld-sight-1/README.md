**Counted on the new 12 km land of LD-GIANT-5 (a changed copy in my tools, not the game's land), seeds 1 to 20.**

**Mended 26 Dec after the Checker's reading.** The land has changed since (lower saddle, summit, eight boss places). The boss counts below are for the old four patches. The new count is on [LD-GIANT-6](../ld-giant-6/README.md).

# LD-SIGHT-1: what he sees from the start and from the pocket mouth

Level Designer, 25 Dec 2026. A study in my tools, for the talk about the tower's light. The land is the one from [LD-GIANT-5](../ld-giant-5/README.md).

**Answer: he sees the front wall and the crown, and almost none of the high ground behind them.** From the start that is 6.6 % of the high ground on the middle seed. The pocket mouth shows even less, 5.0 %. The place where boss 4 stands is out of sight from both.

## Weak points first

1. **A clear day is counted.** Fog, falling snow and night are not. The table in finding 4 is about distance only. It does not stand in for fog.
2. **These are two spots only.** On the way he will see other things. I did not count the walk.
3. **"In view" means 2 ha or more of a kind or a patch.** That limit is my choice.
   **It also means a man standing there, 1.7 m over the ground.** The ground itself shows less. The Checker counted ground only: 18 % of the pocket's floor from the start (not 25 %), 12 % from the mouth (not 19 %), and 0.6 % of the flat high ground (not 1.4 %). For light on the snow, use those.
4. **The mouth is one point that I picked:** the lower end of the pocket's floor, where I drew it. It is 1.5 to 2.8 km on foot from the start, and 167 to 227 m up.
5. **One step aside can change it.** The Checker tried six spots 50 m round both places on five seeds. The share of high ground moved by up to 0.9 points. The share of all land moved by up to 2.3 points.

## Finding 1: he sees little of the high ground

![Seen from both places](seen_seed1.png)

"High" is over 286 m above the start.

| In view, 20 seeds | From the start | From the pocket mouth |
|---|---|---|
| All land | 1.9 to 4.2 %, middle 3.4 % | 2.6 to 6.3 %, middle 5.1 % |
| **High ground** | **5.2 to 7.7 %, middle 6.6 %** | **3.2 to 7.4 %, middle 5.0 %** |
| Flat high ground, 15° or less | 0.9 to 2.3 %, middle 1.4 % | 0.3 to 1.1 %, middle 0.5 % |
| Floor of the pocket | 15 to 36 %, middle 25 % | 11 to 34 %, middle 19 % |
| The ground at the very top | on 18 of 20 seeds, not 3 and 9 | on 16 of 20 seeds, not 3, 7, 9 and 16 |

The tower is taller than the ground it stands on. The Checker finds the top of a 60 m tower in view from both places on all 20 seeds. 60 m is my guess.

The highland behind the ridge is hidden from both. So a player learns it is there only when he climbs, or from the map.

## Finding 2: at the mouth, the wall fills the view

![From the start and from the mouth](views.png)

He is close under the wall there, so it hides what is above and behind it. Looking back, he sees more low land than from the start. The tower's top is cut off by the edge of my second picture. It is not hidden by the land.

## Finding 3: boss 4 is out of sight from both places

![Boss patches in view](bosses.png)

| Boss patch, 2 ha or more in view | From the start | From the pocket mouth |
|---|---|---|
| 1 | 15 of 20 seeds | 10 of 20 |
| 2 | 9 of 20 | 14 of 20 |
| 3 | 5 of 20 | **0 of 20** |
| 4 | **0 of 20** | **0 of 20** |

He sees a part of the patch, seldom its middle. The heart of a boss patch is in view on 0 to 6 of 20 seeds.

## Finding 4: how many sub-biomes he sees

![Sub-biomes by distance](kinds.png)

| In view, of 14 | From the start, middle seed | From the mouth, middle seed |
|---|---|---|
| To 1 km | 3 | 4.5 |
| To 2 km | 6 | 8 |
| To 3 km | 9.5 | 9 |
| No limit | 10 | 10 |

- **Within 1 km of the start lie only the three near sub-biomes.** No tier 2 and no mountain, on all 20 seeds.
- Within 3 km he sees tier 3 on all 20 seeds.
- Far valleys, Far hills, Storm coast and High shelves are almost never in view.
- From both places together he sees 10 to 13 of the 14.

## What this means for the light talk

1. **The light can draw the eye to the crown and the front wall.** It cannot show him the highland behind, because the ridge hides that ground from him whether it is lit or not.
2. **The mountain is far:** its foot is about 2 km from the start, and its walls about 3 km. The director wants every mountain's outline to show by day, with low fog that thins with height. So the fog must let the outline through at 3 km. I did not count that kind of fog.
3. **The mouth is no lookout.** If a wide view should be a reward, it needs another place, higher up. I have not looked for one.

No question for the director on this page.

Numbers: [numbers.json](numbers.json). Tools in `tools/level/ld_gen8`: `sight1.py`, `sight1_draw.py`.
