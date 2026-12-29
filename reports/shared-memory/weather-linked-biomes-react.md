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

**30 Dec, director on wind (answering the Lead's "fixed wind direction" stand-in):** "I think we can add noise to the wind abit. Or some times wind invert for abit... so most of the time it blew to the direction that looks right. But then other times it switch up sometimes too. I think i would want wind to feel dynamic and alive." So: one prevailing direction that the drifts, berms and hulls are laid for, plus live variation (swing, gusts, lulls, a rare short turn-round). Code fact checked 30 Dec: in the play build the wind has ONE direction for the whole world; only its strength varies by place (shelter) and time (gusts ±3 m/s about every 7 s, NightScene). Wind that bends with the land exists only on Coder 4's 12 km branch. Lead's proposal (swing ±25°, rare 10-30 s turn, drifts never re-laid, shelter follows the live wind) awaits his answer.

**30 Dec DECIDED:** "yes add living wind. I thought we have it in already". WEATHER-WORLD-1 + living wind ordered at Coder 3 (after its 02:00 runs), switch world.weather OFF; stand-ins: swing ±25°, turn-round 10-30 s a few times a night with a lull first, differs per ~100 m, shelter follows the live wind, a turn never blows out a fed fire. He believed wind already varied in direction: it did not.
