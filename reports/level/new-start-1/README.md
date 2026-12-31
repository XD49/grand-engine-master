# NEW-START-1: the start under the 15 m height limit

Counted on the game's own 12 km land (trunk-next 67923c3d4), outside Unity. Page only. The pictures are drawn by my tool and are not the game.

## Verdict
- **Seed 2: keep it.** It has the second most cliff ground of 50 seeds, but the cliffs stand over him, not under him. 96 % of that ground is higher than the start. The nearest is 196 m away. 22 of 24 directions lead straight out to 500 m. One needs a detour and one is closed.
- **Seed 4 is the weak one.** A 50 m rise 135 m away hides the whole massif. The very tip shows after 10 m of walking, the upper 300 m after 59 m.
- The massif is seen from the other four starts.
- On 50 seeds the top is hidden at the start on **four: 4, 5, 37 and 41**. On 4 and 5 nothing of the massif shows.

## Faults first
1. "Seen" means clear air and no trees. The game's fog and its 4 to 13 m trunks are not counted. The game may show less.
2. My five starts match the office's to one 10 m cell.
3. My cliff share is not the office's. I count ground of 36 degrees or more: 14.0 % on seed 2, where the office has 8.7 %. The order of the seeds is what to use.
4. The limit has a top but no floor. Seed 4 starts 43 m **under** the old low ground.

## The five starts
| Seed | Over the low ground, m | Top: away / higher, m | Top seen | Massif outline that shows | What stands between |
|---|---|---|---|---|---|
| 1 | 2 | 2621 / 1038 | yes | 79 % | a hill 68 m up, 708 m away |
| 2 | 13 | 2667 / 1031 | yes, the top 182 m | 43 % | ground 217 m up, 679 m away |
| 4 | -43 | 3085 / 1077 | **no** | 0 % | a rise 50 m up, 135 m away |
| 7 | 2 | 2344 / 1036 | yes, the top 346 m | 65 % | a cliff 146 m up, 492 m away |
| 19 | -1 | 2917 / 1038 | yes, the top 601 m | 66 % | a hill 162 m up, 1071 m away |

| Seed | Walk to the snowfield, m | Cliff ground within 500 m | Nearest cliff, m | Straight ways out of 24 |
|---|---|---|---|---|
| 1 | 83 | 4.0 % | 186 | 24 |
| 2 | 98 | 14.0 % | 196 | 22 |
| 4 | 215 | 6.4 % | 112 | 24 |
| 7 | 120 | 7.1 % | 169 | 21, and 3 with a detour |
| 19 | 86 | 1.3 % | 337 | 24 |

- The walk goes from forest straight into the snowfield, never steeper than 13 degrees.
- The worst of 50 is seed 14: 19.3 % cliff ground, 2 of 24 ways closed. Look at that one first when the rule is in.

## For Coder 4
- Nothing here asks for a change to the 15 m rule.
- An option, not an order: among the allowed spots of the chosen forest patch, prefer one from which the massif's top is in line of sight. It would touch four seeds in 50. The Lead decides.

## My three open points from before the pause
1. Lanes of broken trees towards old hulls: **still stands**, my idea, waits for a yes.
2. The first crate near the wreck always holds the lens: **falls away**. Nothing is placed from the first wreck any more.
3. The real walking speed in snow: **half answered**. The director set half speed loss for snow and for uphill on 31 Dec. My walks in metres hold; my walks in minutes from before that are out of date.

## Pictures (home PC, not in git)
`D:/Game Dev/Dopamine Factory/reports/lead/new-start-1/`: `new-start_seed1.png`, `2`, `4`, `7`, `19`.

Data: `starts.json`, `starts_50.json`. Tool: `tools/level/ld_gen8/new_start.py`.
