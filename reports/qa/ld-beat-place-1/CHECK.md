# Check: LD-BEAT-PLACE-1, places for the 20 placeholders on seeds 1 to 3

**PASS WITH NOTES.** The file can be loaded. The 65% is on the high side, because the count uses a narrower camera than the game's.

Checked at `acee20b1a`: the page, the maps of seeds 1 and 2, the data file and `beat4.py`. I ran the count again on the Level Designer's land files, and tried other walks and settings. I did not run Unity.

1. **The count uses a view of 60 degrees, the game has 70** (`beat4.py` line 6; `fov: 70` in `OneValleySettings.asset`). Things look about a fifth smaller in the game. The shares become:

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Page, 600 m walks from the crash | 65% | 65% | 68% |
| With 70 degrees | 62% | 62% | 64% |
| Also without the 150 m for the tall ones | 56% | 55% | 60% |
| 1 km walks, with both changes | 53% | 55% | 50% |

   K07 is then noticed from about 23 m, not 28.
2. **If the glow does not cut the fog, the share falls to the bottom of the director's 60 to 70% or below it.** The page names the risk but gives no number.
3. **The longest empty stretch on the page is only that of the 600 m walks.** On the 1 km walks it is 13.4, 16.4 and 17.8 minutes, against 5.3, 5.0 and 10.6. The page does not say so.
4. **The arrangement was chosen on the same walks that give the 65%.** On six other sets of walks from the crash I get 65 to 77% on seed 1, 61 to 75% on seed 2 and 50 to 73% on seed 3. So a single set of walks says little, mostly on seed 3.
5. **All round him or in front of him is not decided.** The director said "always have something within sight". In front it is 42 to 44%, and 39 to 41% with 70 degrees. The page puts this first.

**Holds up:**
- The shares, stretches, distances and repeats in the page's table.
- 110, 51 and 71 things, all 20 kinds on each seed. Only interesting kinds count, as the director ruled on 24 December.
- At least 81 m from the crash and 71 m from the sleeper places, for today's crash and the new one. At least 6 m from water, on ground up to 25 degrees.
- `scene_xz` equals `from_crash_xz` plus the start point on every place. Heights agree to 5 cm.
- The first line names the land. It is the same land as in the crash list.

**For Coder 5:** the file can be used. Rocks, trees and wreck parts still have to be checked in the game.

**Not proved:** anything in the game, and what the director notices on foot.
