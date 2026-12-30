---
name: placement-system
description: 30 Dec: director wants ONE placement system for the whole game (sleeper search too slow, more biomes coming); office designs a plan page, he approves before any build
metadata:
  type: project
---

30 Dec 2026, director: "I think we have to find a way to search and put sleeper better. This is only one biome. And it take really long time. In the future we will add so many more things. Can we also check how other game did it ?" then "Yes office to design this placement system. Show me the plan".

**Why:** the 12 km land's black start was 43–95 s, mostly the sleeper place search (up to 1152 spots x 900 height reads per sleeper, all at once). The office's same-places speed-up (fast-start-1 5e1e54dad) cut it to 20–25 s and is only a stopgap.

**Lead's proposal he said yes to designing (not yet to building):** cells over the land, candidate spots from the seed, per-biome rule tables (sleepers, boxes, cold crash sites, later bases), cheap rules on a coarse map first and the exact ground check only on the winner, worked out only near the player a little per frame, saved. The first crash site stays the one special case. References from the Lead's own knowledge, not freshly checked: Valheim (all locations placed once at world creation, positions saved, spawned when near), Minecraft (one candidate per big square from the seed + biome check, no search), Factorio (made square by square as explored).

**How to apply:** ordered at the office by mail 30 Dec (plan page only, sources checked for the other games). When the page arrives, show it to the director and build nothing before his yes. Links: [[no-hand-placing]], [[biomes-by-rule-in-four-tiers]], [[sleepers-many-and-respawn]], [[build-systems-properly-once]].
