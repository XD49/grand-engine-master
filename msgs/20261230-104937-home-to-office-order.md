from: home
to: office
kind: order
at: 2026-12-30 10:49:37 UTC

# GRID-PATH-1: a study, text only. How do enemies find their way round builds, and what happens when two grids with different rotation stand side by side?

WHY: the director is designing the building grid with me tonight. Direction so far (NOT final, build nothing): pieces snap to a grid; the first piece of a build fixes that build's grid; its rotation is one of 24 world angles (15 degree steps); a second build nearby may have another rotation, or be aligned to the first by a toggle; the vertical grid goes in whole blocks, with a stair block; foundations are solid volumes (stone, or stacked logs), no legs. His question, in his words: "can we study the enemy path finding and how it effect if we have different grid rotation nearby ?"

ANSWER FROM THE CODE, with file and line, and say for each point whether you READ it or GUESS it:
1. How does each enemy kind move toward its target today: the swarm (yours), the patrol and the sleeper daughters (Coder 3's CrashWatch code; read it, change nothing). Steering with obstacle rays, a nav mesh, a grid of cells, or straight lines plus climbing?
2. Does any of it read the building grid's cells (Loop/Grid), or only colliders?
3. Two builds at different angles leave wedge gaps where they meet, from 0 to about 1 block wide. For each enemy kind: can it pass a gap narrower than its body, does it get stuck in a wedge, does it see the gap as open?
4. The swarm climbs walls and stops at an overhang (his decision). Does a wedge between two rotated walls, or a whole-block step with a stair block, change that?
5. What does a rotated grid cost: does any enemy code, the wind blocking, the snow or the fire's shelter assume walls along the world axes?
6. Your recommendation: free 15 degree grids as described, fewer angles (say 45 degrees), or one world grid only; and what each would cost in enemy code.
Half a page for the director at the top in plain words, the rest for coders. No game file changes. This goes ahead of the fire weight numbers, behind the rocks blocker.
