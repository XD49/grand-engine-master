---
name: beat-rule-and-terrain-v2-12-14
description: 12-14 late, director: exploration beat is a RULE for procedural generation (spacing between all places, not rings); big-tree patches all round; spawn by a big pond; terrain = realistic ranges, valleys and flat tundra, not a constant climb
metadata:
  type: project
---

Director, Mon 14 Dec 2026 ~23:45, rejecting the Lead's starter sketch v01 as "too linear":

- The beat is "a concept that will drive the procedural generation", not a hand-made path. Things are scattered around, and each thing sits about one beat from the others: "it is not only about the ring, it's about the relationship between each location too".
- Trees follow biome + beat: big trees as PATCHES around the ring, so any direction leads to big trees; thin trees too. "This is the rule of this biome... these two constraints should influence the procedural generation."
- Water near the spawn: a big pond within the 38 m sight, known right away. Probably one of the first mechanics taught; his hunch, reason not yet known: "it breaks the emptiness of the snow", "all of the snow is going down".
- Terrain: no more "keep going up", too exhausting. Go up and down. Lower mountains near, bigger further, mountain ranges, plus a lot of tundra/field. We are still in the middle and at the lowest, but weakly. Some directions stay flat for a long way; climbing a range is a choice. "Make it more realistic in terms of the terrain first, and we go from there."

**Why:** exploration is the pillar; always something new in sight; exhaustion from constant climbing killed the walk.
**How to apply:** replaces the "general climb" in [[terrain-direction-12-14]]. Design generation as rules (spacing graph + biome), never a fixed layout. Sketch v01 (reports/design/starter-area/starter_area_v01.html) is rejected as a layout; its numbers (38 m sight, 70 m warm reach) still hold. Lead's ideas, not approved: spacing = about 2/3 of sight; important places isolated by a longer gap; lake ice as a fast but windy road; height gives a longer view.

## Verdict on LAND-RULES-1 pictures (Tue 15 Dec ~00:45)
- Picture 2 (wider land, ranges + flat ways + choice climbs): "fit exactly what I meant". Direction accepted; heights still guesses.
- Picture 1 (spacing network): not right yet, too many places, needs to be "more sophisticated".
- NEW ORDER OF WORK, his words: "the biome exist as the biome and we will spawn in it"; thin trees near us, big trees further (as approved). "Forget the beat first." (1) List every thing from the real-biome study (burned northern river valley, REF-2 board) plus rivers and other interesting things the biome should have. (2) Define sub-biomes (river edge, forest, open ground...) and design the rules inside each. (3) Put it all on the map. (4) THEN add the beat on top: biome landmarks do not count as beat places, but the beat may link to a sub-biome's spawning rule. Goal: "many things we can go and have a look", it is an exploration game.
- Job LAND-RULES-2 briefed to the Level Designer the same hour.
- LAND-RULES-2 done by LD (a46e26e6): reports/design/land-rules/land_rules_v02.html (50-thing list, 7 sub-biomes R/W/B/S/O/V/G with rules, 1 km valley map + second seed). Lead checked and sent to the director Tue 15 Dec ~01:30; verdict awaited. Lead's flags: animal traces imply animals (not decided); big trees drawn as live spruce islands at ~58 m (approved ones were dead trees at 40-52 m); 50 things = art cost, needs a first small set.

## v03 map verdict (Tue 15 Dec ~03:40)
- "I like the map now." Pond is NOT too big: "too small even, for the lowest point of the valley". More ponds/waterfalls elsewhere: maybe, add later. "Lets try implement one first" = build this valley (v03 rules, first set of ten) in the game.
- Lead: briefed Coder 4 as BIOME-1, estimate first, placed after step 1b (fixed positions), merged with step 2 (camp on the land). Pond start size raised to about 120 m long (Lead's value). Stand-in shapes until Art has models.

## BIOME-1 APPROVED (Tue 15 Dec ~04:30)
- Director: "I approve the plan" = Coder 4's BIOME-1 (after step 1b): shape+water with spawn by the pond (replaces step 2) 3-4 d, trees in patches 3-4 d, other first-set things 2-3 d, gates 1 d; land-shape rework (ranges + flat ways) 3-4 d after it. Trees become data per page, real only near the player.
- His worry: he does not want to play the finished thing and find he dislikes the beat/feel; wants to be able to adjust the procedural part and the beat afterwards. Lead's answer: every rule number a live setting, F5 new seed, F3 map shows sub-biomes; first walk after the shape+water block, not at the end.
- Open water: "new water mechanic.. have it open first and we develop it there". Lead reads this as: no wall, the player can walk in; the water mechanic is designed later on that spot.
- Wind: he asks whether the valley's wind can be computed from the terrain. Lead: yes, real: cold air drains down-valley (katabatic), wind channels along the valley axis, ridges exposed, lee sides sheltered. Briefed: prevailing wind = down the valley line from the coarse map, not a random bearing.

**15 Dec night, director on the first valley stills (b8a2d359):** "too rigid. It's like one channel with 2 clips [cliffs]. I don't like it. Doesn't look natural at all now. The river looks okay, but it needs a lot of work"; suggests lower ground resolution "a bit similar to Valheim" because "the ground is so high res, it shows things that it is not natural, because water edge is like too crisps". Lead position told to him: crisp water edge = shading + shore slope, not grid; coarser grid would hurt digging and tracks (Valheim ~1 m grid); his call still open. Coder 4 job VALLEY-NATURAL-1 (bending axis, changing width, unlike walls, spurs/side valleys, floor relief) now ahead of pond ice and the river rule; wet finishes first.
Coder 4 facts (15 Dec night): fine ground = 0.5 m cells in a 512 m window (dig, prints, drift, ice, water all on it); far land 4/8/16 m. Crisp water edge causes: 30 cm snow step at the waterline (biggest), 0.4 m ground step at the pond shore, flat uniform water sheet; fixes need no grid change (snow tapers over 2-4 m, eased shore, wet band, depth tint, noisy line). Channel look causes: same cross-section everywhere, straight axis, both walls one profile, constant floor slope, tiny side ravines. VALLEY-NATURAL-1 plan: U cross-section per side, bending axis, pinching width, 2-4 real side valleys + spurs, floor relief, shore fixes; grid unchanged unless the director still wants it coarser.
**Director decisions 15 Dec late:** "I agree no lower resolution" (0.5 m grid stays). Shape: "I don't want it to always have this channel to sometimes it can have like 3-way or 4-way. So we can start with this 2-way one channel like this first, but after that we should make it possible that it is not only 2 ways compare it with your own drawing please". Target = the liked LD map reports/design/land-rules/land_rules_v03_map.png (irregular basin 600-800 m, lobed walls, river loops 200-300 m, side creeks through real notches). Lead's comparison: the game's valley is a constant-width diagonal strip and does not match. Coder 4 briefed: wall foot as a free curve per side; land as a graph of valley arms and junctions so 3-way/4-way seeds are possible later (not built now).
**How to apply:** judge every valley still against that drawing, map next to map, before it goes to him.
