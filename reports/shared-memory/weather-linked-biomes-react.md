---
name: weather-linked-biomes-react
description: 29 Dec director's direction (in discussion, not decided): one weather linked across the whole world, each biome reacts by its own rule; forest maybe max high wind, valley blizzard at the same time
metadata:
  type: project
---

29 Dec 2026, director: "the weather system is like linked throughout the whole world. However, each biome react differently to the weather." His example: the dead tree forest "maybe" tops out at high wind with no blizzard, while the open valley beside it is already in a blizzard; walking out of the forest you see it. He wants the weather to "slowly transition between the biome".

Lead's proposal given the same evening (awaiting his answer): one world weather value + wind direction; each biome has a response row (wind share, worst state allowed, temperature, sight); blend over ~100-150 m at a border; the neighbour's weather visible from the edge; whole world at once first, travelling fronts later with the forecast tool.

**Why:** many biomes now exist by rule ([[biomes-by-rule-in-four-tiers]]); the forest is always wind-sheltered ([[biome-1-dead-forest-decisions]]).
**How to apply:** check the locks in [[weather-system-approved]] first (snow always falls, fog always, clear day only as a rare event; blizzard ~2 % at the start was OK on 13 Dec, "forest never blizzards" would replace it). Code facts from the office 29 Dec: every night sets weather 'blizzard' ~3 min after dusk, the weather simulation is in no scene, no real storm exists. Related: [[fire-status-and-forecast]], [[free-day-hard-night]].

**29 Dec DECIDED (director: "Yes to all 3"):** (1) one world weather with a reaction row per biome; (2) the dead tree forest never reaches a blizzard (tops out at high wind), which REPLACES the 13 Dec "blizzard ~2 % at the start"; (3) the whole world changes at once first, travelling storms come later with the forecast tool. Lead stand-ins not judged: forest takes about a third of the wind, borders blend over 100-150 m, the crash lane takes more wind than standing forest, valley wall visible from the forest edge. Ordered as WEATHER-WORLD-1 (Coder 3, plan first, behind its queue).
