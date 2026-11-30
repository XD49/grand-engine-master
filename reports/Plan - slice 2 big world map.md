# Plan: slice 2, the big world map

Status: **waiting for your approval**. Nothing in this slice is built yet.
Part of: `reports/Design - casino factory.md`. Research behind it: `reports/Research - Factorio map.md`.
**New slice order (if you approve):**
1. drill slots (finishing)
2. **big world map**
3. gun + Gleaners + dens
4. trains / train hub
5. roll-crafting
6. turrets
7. vehicles

## The goal (the feeling)
One long world, like Factorio. Around the engine is a safe, fair start. Beyond it, veins lie in every direction, and the further you go, the richer they get. You can't tap them all, so you scout, choose and plan: "that deep copper field is worth the walk". Later, trains bring it home.

## Pillars check
- **Hand first:** you start by hand at small veins next to the engine; the far rich fields are where automation pays.
- **Master of the engine:** the engine stays the centre and the hub. Power and (later) trains run out from it.
- **Honest odds:** every vein shows its richness and jackpot pile size once you've scouted it.
- **Not Factorio's bad parts:** no cliffs, no pollution, no spreading nests.

## Design

### 1. The world
- **Size:** about 512 x 512 tiles to start, roughly 5 times wider than today's map. It's built in 32 x 32 chunks, so it can grow later without a rewrite.
- **Seed:** a new world rolls a seed, shown in the pause menu. You only get a new world if the engine goes dark.
- **Ground:** flat. No cliffs. Ruins and craters are decoration only.

### 2. Ore fields instead of single veins (the biggest change)
- **Today:** a vein is one 2x2 or 3x3 square that fits exactly one drill.
- **New:** a vein is a **field** of ore tiles, a natural blob like Factorio's. You place as many drills on it as you like, anywhere on its tiles. Small fields fit 1–2 drills; big far fields fit 10 or more.
- **Rich core:** a field is richest in its middle. Drills on the core mine faster and spill bigger jackpot piles. Where you put a drill is a skill.
- **Never runs dry (for now):** fields stay endless, as today. Running dry is a separate decision for later.

### 3. Richer with distance (your idea, as one smooth rule)
- **Starting area (radius ~40 tiles):** one small field of each ore (iron, copper, coal, aurite) close to the engine, the same every time. No enemies in it later.
- **Further out:** fields get bigger and richer. Richness = 1.4x for every ~60 tiles of distance, so 2x at ~120 tiles and 4x near the edge.
- **Jackpots follow richness:** a rich field spills bigger piles and feeds the GRAND pot faster. This replaces "piles by ring" from slice 1.

### 4. Scouting and the map view
- **Fog of war:** you see fields only once you've been near them.
- **Map view (M):** a full-screen map with the engine, your buildings, scouted fields coloured by ore, and a richness label (x1.4, x2.1…).
- **Minimap:** a small one in a corner of the HUD.

### 5. Power out there
- **The problem:** today, power reaches only 24 m from the engine (+8 m per stage). Far fields would get none.
- **This slice:** a **power pylon**, a small craftable pole that carries power from the field to about 20 m further. Simple, Factorio-like, and it makes laying out an outpost a planning choice.
- **Later:** trains (slice 4) carry ore home. Pylons carry power out.

### 6. Saving the world
- **Why now:** one long world needs **save and load**. Today there's none, except relics.
- **What:** save on quit and every 5 minutes; Continue on start. It covers the map seed, buildings and their contents, engine state, research, and piles.

## How I'll test it
- **Bot:** 3 runs of 60 minutes. I'll check that:
  - the bot expands to at least one field outside the starting area with pylons
  - stage pace stays within ~15% of slice 1
- **Speed:** frame time with the full map loaded stays at or under today's level.
- **Save/load:** save, quit, load, and check everything is the same.
- **Screenshots:** the start, a far rich field with drills, the map view, a pylon line.

## Not in this slice
- No enemies or dens (slice 3), no trains (slice 4), no vehicles (slice 7).
- No water or terrain types.
- Fields don't run dry.

## Risks and what I'd do
- **Walking gets long:** the engineer is on foot until trains and vehicles. If it drags, a faster run speed outside the base, or move vehicles earlier.
- **Ore fields change a lot of code** (drills, the bot, jackpots, hand mining). It's the biggest risk to the schedule. I'd build it first and test it before the rest.
- **Performance:** a much bigger grid. Chunks only show objects near the camera.

## Decisions for you
1. **Approve:** approve this slice and the new slice order, or change them.
2. **Fields vs single veins:** many drills per ore field, like Factorio (my pick), or keep one drill per vein?
