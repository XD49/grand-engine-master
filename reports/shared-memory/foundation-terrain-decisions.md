---
name: foundation-terrain-decisions
description: 12-10 foundation talk for the survival rebuild: AGREED height-surface terrain (dig + level, no player tunnels) with snow as its own layer; Lead's list of what generation must carry and how terrain can support the game
metadata:
  type: project
---

Thu 10 Dec 2026, foundation talk under [[direction-v4-survival-first]].

**AGREED by the director:** Decision 1 = option A, a height surface the player can raise, lower and level (Valheim-style; caves/bunkers are hand-built places). He "really likes" **snow as its own layer** on top of the hard ground, because it affects survival (blizzards add snow and drifts, fire melts it, tracks, shovel snow vs dig ground, deep snow slows).
**Pace/tokens:** he says tokens are plentiful now; go in depth on each stage, each week, make sure it is good before moving on; "so we don't miss anything again and have to come back".

**Lead's exploration given (not yet decided item by item):**
- Each point of ground carries: ground height, snow depth, ground kind (rock/frozen soil/ice/rubble), the player's change, and what stands there.
- Generation in three passes: the big shape of the whole 3-5 km (ridges, valleys, frozen lake/river, walls at the edge), regions (biomes by cold/danger outward from the start), detail. Same seed = same world on every machine (co-op); pieces generate independently; saves store only changes; hand-built places set in by rules.
- Terrain supporting the game, Lead's picks for the foundation: wind + shelter (lee side warmer, drifts form there), higher = colder and windier, frozen water as flat roads with thin ice, tracks in snow, rock faces showing what is in them, ridge/river lines as the way to navigate without a map, capability gates (cliffs, deep snow, thin ice). Later: avalanches, seasons.
- Traps to settle in stage 0: cell size, piece size, snow sim only near the player with catch-up by elapsed time, enemy path data rebuilt after digging/snow, building on uneven ground (level vs stilts), dig depth limit, the fog means far terrain is only silhouettes (cheap).
- Next step proposed: a written foundation sheet + three small risk tests (snow layer, dig/level feel, pieces + saved changes).

**~07:20: director "I love it", wants all the support ideas** (wind + shelter, height is cold, frozen water, tracks, rock that shows, navigation lines, natural gates). His question: big fights later with explosions; what about explosions on frozen lakes? Lead's answer (given): reserve it in the data now, build later: ice = its own thickness per cell over a still water level (no flowing water); a blast or heavy weight breaks it into a hole of open water; falling in = wet (a body state to reserve) and deadly cold; holes freeze over again with time; enemies can fall through, so thin ice is a weapon and a trap. Blasts on land = craters in the height surface and snow blown away, which the terrain already allows.

**~07:35: breakable ice APPROVED into the foundation** ("I love it. Please add this into the foundation"): ice thickness per cell, water level per lake, wet body state reserved. He asked whether TREES are in this phase. Lead's answer: the foundation (stage 0) carries the "things standing on the ground" layer: trees, rocks, wrecks placed by the generator from the seed by rules (shelter, ground kind, height), each removable, with removals/changes in the save; forests block wind and sight. Gameplay of trees comes in stage 1 (fallen branches, sticks) and stage 2 (axe, felling, the falling-tree feel). Open for him: do trees ever grow back (Lead: no, or very slowly, so wood near home runs out and pushes you outward).

**~07:45: trees do NOT grow back** (director: it would be strange in winter). Wood near home runs out and pushes the player outward.

**~08:00: felt temperature.** Director's idea: a cold meter as temperature "but what we feel": more wind = colder, in water = colder; should it be in the foundation? Lead: yes, as ONE number per place, "feels like" in degrees C (real concept: wind chill) = air temperature (time of day, weather, height) - wind (less in shelter) + nearby heat, and much colder when wet. It replaces the four old heat systems; the body's warmth drains by the gap between felt temperature and what your clothing is rated for. Lead's framing: felt temperature is our "depth" (Subnautica): gear rated to -20, -35, -50 gates places. Showing it: he asked for a meter (earlier he rejected comic dial gauges, [[no-comic-gauges]]); Lead proposed a worn thermometer reading "feels like -31", plus world signs. Art: REF-1 reference sheet "what real cold is like" briefed (ArtSource/Board/Reference/cold_v01.html).

**~08:15:** director: show ONLY the feels-like number, as UI on the screen; it must be clear it is "feels like" since it jumps with wind and water. Lead proposed small cause signs beside it (wind, wet, fire, shelter) and a rising/falling mark. Foundation sheet written: `reports/Lead - Foundation sheet v01 (DRAFT).md` (main checkout, uncommitted) for him to mark up.

**~08:40 Decision 2 AGREED: building in PIECES the player designs** (walls, floors, roofs, posts that snap; posts reach down to uneven ground; levelling optional; first building = one windbreak by the fire, then a lean-to, then the full set). Open: support/collapse (Lead: not at first), snow load (later), the "inside / partly sheltered" rule (riskiest).
He asked about real cold-weather shelters (igloo, snow shelters seen on a bushcraft camping channel) vs "just build houses". Lead's position given: use them as the EXPEDITION shelter, houses for home: lean-to with a long fire -> snow trench/pit with a roof (works on a height surface) and a "snow hole" as a placed object needing deep snow (a real cave/overhang is not possible on a height surface) -> cabin pieces. Real fact: snow insulates, a snow shelter stays near 0 C with no wind even at -30 outside; a fire inside melts it. Added a shelter section to Art's REF-1.

**~08:50:** snow shelters as the expedition shelter APPROVED and written into the foundation sheet.
