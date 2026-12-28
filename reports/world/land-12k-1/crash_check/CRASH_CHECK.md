# The crash on the 12 km land beside today's land, seeds 1 to 12

Each pair is today / 12 km. Rule AS IT IS (CrashLayout.Make unchanged). Coder 3's layout tool, land without forest. Raw text: coder3_layout_seeds_1_to_12.txt.

## Limits
- No picture of any sheet has been looked at yet: the freeze stopped the sheets.
- The rule moved off the flat circle has not been run.
- The Watcher's eye is taken 600 m over the mountain top (approximate).
- The sleepers here are the fallback rule rewritten in the tool, not the game's own call. The game's own start gave seed 1: 1, seed 4: 3, seed 5: 0, seed 7: 1 (start_circle/*.txt and logs). Likely cause (Coder 3, read from code, not proven in play): the game read first_sleepers.txt, counted on today's land, and stops when a listed place fails, so its fallback rule never ran.
- 99.0 m to water is the tool's cap: read it as 99 m or more (Coder 3).
- The slope under the wake place is not in the table: the tool reads 5 to 8 degrees there on ground that is flat.

| Seed | Type | Site moved, m | Mean slope under pieces, deg | Steepest, deg | Nearest water, m | Shelf cut | Farthest piece from start, m | Watcher sees his place | Sleepers |
|---|---|---|---|---|---|---|---|---|---|
| 1 | tumbled | 32 / 0 | 8.8 / 0.1 | 12.9 / 0.5 | 12.8 / 27.1 | no / no | 63 / 62 | yes / yes | 3 / 3 |
| 2 | slide | 102 / 0 | 3.4 / 2.2 | 9.3 / 14.4 | 12.5 / 82.6 | yes / yes | 166 / 65 | yes / yes | 3 / 3 |
| 3 | broken | 51 / 0 | 4.1 / 8.8 | 11.7 / 23.5 | 13.1 / 99.0 | no / no | 205 / 149 | yes / yes | 3 / 3 |
| 4 | broken | 64 / 0 | 1.5 / 2.2 | 4.3 / 8.1 | 15.0 / 99.0 | no / no | 121 / 146 | yes / yes | 2 / 3 |
| 5 | tumbled | 0 / 0 | 3.1 / 0.0 | 11.5 / 0.0 | 15.8 / 79.2 | no / no | 66 / 50 | no / yes | 3 / 3 |
| 6 | tumbled | 36 / 0 | 5.8 / 1.6 | 12.6 / 9.5 | 12.5 / 99.0 | yes / no | 90 / 85 | no / yes | 2 / 3 |
| 7 | tumbled | 32 / 0 | 8.3 / 0.0 | 19.5 / 0.0 | 20.9 / 99.0 | yes / no | 67 / 37 | no / yes | 3 / 3 |
| 8 | tumbled | 81 / 0 | 3.3 / 0.0 | 8.1 / 0.0 | 18.2 / 99.0 | no / no | 127 / 48 | yes / yes | 2 / 3 |
| 9 | broken | 0 / 0 | 2.3 / 5.6 | 6.3 / 20.7 | 43.4 / 99.0 | yes / no | 143 / 152 | yes / yes | 2 / 2 |
| 10 | broken | 45 / 0 | 5.7 / 11.1 | 9.7 / 20.4 | 18.2 / 40.7 | yes / no | 161 / 210 | yes / yes | 3 / 3 |
| 11 | broken | 0 / 0 | 6.3 / 3.9 | 15.3 / 14.1 | 15.2 / 99.0 | no / no | 143 / 160 | no / yes | 2 / 3 |
| 12 | broken | 41 / 0 | 1.3 / 2.6 | 1.8 / 15.5 | 11.6 / 57.5 | no / no | 144 / 113 | yes / yes | 3 / 3 |

The same on both lands: 0 seeds refused; a dry walk from the wake hull to every piece; no fire in water; fires from the wake hull at 30 to 40, 45 to 53, 57 to 64, 66 to 74 and 61 to 65 m, the far one at 130 m. Today seed 3 has water on the way to its far fire; 12 km has none.

The wind direction is worked out anew from each land, so it differs per seed; it was given on every seed.

"The crash height" for the cold: today it is the ground at the start centre. From d9ee07d3e it is the wake place, once the crash's stamp maker sets TerrainGen.CrashAt (not set yet, not run).
