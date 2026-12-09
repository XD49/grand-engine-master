# TERRAIN-2: a small natural valley on the shelf system (Coder 2, laptop, FRESH chat)

Lead brief, Thu 10 Dec. Read first: `reports/session-log/2026-12-10 Coder 2 - TERRAIN-1.md` (your previous chat's bench and findings) and `reports/Lead - TERRAIN-1 brief.md`.

The director walked TERRAIN-1: "the tech works", but 4 m vertical walls everywhere do not look natural. He is not against high steps; he wants something REALISTIC: a small valley that mixes low contours and steep high ones.

Branch `coder2/terrain-2` off `origin/explore/frontier-ring1`. New files only + knobs.csv. Knob `ring1_terrain_bench 2` loads this bench (1 stays the old one). Grey and white only, no art.

The rule under it stays: buildings sit on flat levels (hidden shelves); what the player SEES is a smooth surface over them.

Build one valley, about 150 m across and 200 m long:
1. Valley floor: wide, nearly flat, the easy place to build.
2. One gentle side: low contours, 1 to 1.5 m steps, hidden under a smooth rolling snow surface (a generated mesh over the shelf heights; soft banks, drifts in the corners). No visible stairs.
3. One steep side: high contours, 3 to 6 m rock faces broken into two or three benches, with a scree/rubble slope at the foot and ONE walkable gully up through it. Rock reads as dark grey, snow as white, so faces read at once in fog.
4. A rim at the top of both sides and one or two rock outcrops on the floor.
5. Generate it from a seed with a small script (heightmap -> quantised shelf levels -> smooth visual mesh), not hand-placed boxes; a second seed must give a different valley. Say how it was made in ten lines: this is the first look at the generation.
6. Buildings on footings: a chest, a drill and a stove on the gentle side, each on a simple footing block that fills the gap to the ground; ten belt tiles following the gentle ground.
7. Walk it: the player and the hooked sledge up the gentle side and up the gully. Fix only what you need for the bench to be walkable (the sledge at y 0 is Coder 3's file: use a bench-only workaround and say so).
Do NOT fix the heat field, mouse picking or Building.Centre here; list where they showed again.

Stills, with game fog and sight: from the floor looking at each side; from the rim looking down the valley; a blizzard and a night one if the weather knobs work in the bench; the footings close up; the build view; the same view for seed 2.
Suite on knobs.csv as committed; merge the trunk tip before the final run. Leave the laptop editor ready with the knob at 2 (local only) for the director to walk; do not drive it. ONE report: sha, suite numbers, stills path, how the generation works, what looked wrong, hours to make it a real system, context %.
