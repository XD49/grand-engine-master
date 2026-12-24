# Check: ART-CLIFF-1d, hand ways that read from farther, two rests in way B

**PASS WITH NOTES.** Both ways can be climbed, and nothing beside them. Way B's first stretch is longer than the rest rule allows.

Checked at `bd4e2d13b`: the page, the sheet, both board pictures, `check5.py` and `depth5.py`, run again in Blender. Not run in Unity.

1. **Way B breaks the 6 m rest rule on its first stretch.** LD-CLIFF-1 line 56 and SYS-CLIMB-1 line 22 both want a rest at each 6 m of height. From the cone to the first flat rest is about 8.3 m. The page says so. By the fall rule in LD-CLIFF-1 (line 19), falling 8.3 m costs about 73 of 100 health. Three sloping ramps lie on the way, 1.6-1.7 m deep at most.
2. **At 150 m it is still faint,** and the page says so. I measured the way 5.6 grey steps paler than the wall for A and for B. The page says 6.0 and 5.9. Before, I get 3.6 and 4.4. The sky is 23 paler.
3. **Only way B's upper rest is really deep.** Typical depth is 2.7 m there, 1.9 m on the lower one, and 1.0, 1.5 and 1.9 m on way A. LD-CLIFF-1 asked for 3 m. LD-CLIFF-2 now takes Art's depths for the first game test.

Holds up:
- Every size in the table matches what I get.
- Both ways reach the top in all three wall orders, at 3.2 m and 2.9 m of reach. No floor outside the way. Both controls fail, as they must.
- The board pictures say "Blender, not the game".
- **My notes on ART-CLIFF-1c and 3 are closed.** The old sheets now carry a red line that corrects the 60 degrees (`a9a86ac6b`).

For the Lead:
- Way B's first stretch: a third rest at about 5 m, or accept 8.3 m? Art kept to your ruling of two.
- LD-CLIFF-2 line 38 still gives the old way B: 1.4-1.7 m, two of three slanting. The Level Designer must update it.

Not proved, and the page says so: Unity, lying snow, his jump, the game's ledge finder, and if a rest stops a fall.
