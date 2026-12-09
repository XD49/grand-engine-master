# TERRAIN-1: terrace test bench (Coder 2, laptop)

Lead brief, Thu 10 Dec. Director likes TERRACES for multi-level terrain: flat shelves at fixed heights, joined by walkable slopes, closed by cliffs. Not locked. This bench lets him walk it.

Branch `coder2/terrain-1` off `origin/explore/frontier-ring1`. New files only (own scene or bench mode + own scripts); do not edit files Coder 3 is in (Start1, Ring1 fire/cold, weather, HUD). One knob `ring1_terrain_bench` (ships 0).

Build, grey boxes only:
1. Three flat shelves, 4 m height steps, each at least 40 x 40 m. Two slopes (one gentle ~15 deg and 6 m wide, one steep ~30 deg and 3 m wide) and cliffs on the other sides. One "climb later" spot: a ledge with a broken ladder shape, not usable.
2. The player walks all of it in third person; the hooked sledge follows on the slopes; note what happens on the steep one.
3. Fog and sight as in the game: stills from the top shelf edge looking down, and from below looking up at the cliff.
4. Heat: one lit fire on the middle shelf. Report how the warmth reach behaves across height today (does it reach the shelf above/below through the cliff?), and what the heat field would need to respect height. Report only, do not rewrite the field.
5. Factory on a shelf: place a drill, a belt and a chest on the middle shelf with the existing placing code at that height. Report what breaks (grid height, ghost, belt items, build view).
6. One belt ramp mock-up on the gentle slope: a belt piece that carries items up one step. Cheapest honest version; say what a real one costs.
7. One hanging line mock-up: two pylons, one on the bottom shelf and one on the top, a cable between them over the cliff, a bucket that travels along it at fixed speed. No loading logic. For the director to see whether an overhead line reads well in the fog.

Suite on knobs.csv as committed; merge the trunk tip before the final run. One report: sha, suite numbers, stills path, the answers to 4 and 5, hours a real ramp and a real hanging line would cost.
