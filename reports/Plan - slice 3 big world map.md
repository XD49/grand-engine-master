# Plan: slice 3, the big world map

Status: **waiting for your approval**. Nothing in this slice is built yet.
Part of: `reports/Design - casino factory.md`. Research behind it: `reports/Research - Factorio map.md`.
Comes after slice 2 (fight-mode prototype). Full slice order: see the design doc.

## The goal (the feeling)
One long world, like Factorio. Around the engine is a safe, fair start. Beyond it, veins lie in every direction, and the further you go, the bigger and richer they get. You can't tap them all, so you scout, choose and plan: "that cluster with a 4x4 copper lode is worth the walk". Later, trains bring it home.

## Pillars check
- **Hand first:** you start by hand on small nuggets next to the engine. The big far veins are where automation pays.
- **Master of the engine:** the engine stays the centre and the hub. Power and (later) trains run out from it.
- **Honest odds:** every vein shows its size, richness and jackpot pile once you've scouted it.
- **Not Factorio's bad parts:** no cliffs, no pollution, no spreading nests.

## Design

### 1. The world
- **Shape (Valheim-style):** a finite circle rolled from a seed, with the engine at the centre. It starts at about 2 km radius. It's built in 32 x 32 chunks, so it can be widened later without a rewrite.
- **Zones going out**, with wobbly, noise-shaped borders:
  - **Home:** calm, nuggets and 2x2s
  - **Outskirts:** 3x3 clusters
  - **Wilds:** the first 4x4 mother lodes
  - **Deep:** the richest lodes, maybe a rare ore
  - **The Dark:** fog at the edge
- **Dens:** Gleaner dens are placed by zone (enemies arrived in slice 2).
- **Seed:** a new world rolls a seed, shown in the pause menu. You only get a new world if the engine goes dark.
- **Ground:** flat. No cliffs. Ruins and craters are decoration only.

### 2. Veins stay fixed squares, sized to our drills (your call)
- **Why:** a vein is still one square that one drill fits exactly. It's our own system rather than Factorio's blobs, it's easy to read at a glance, and it keeps today's drill code.

| Vein | Mined by | Where it shows up |
|---|---|---|
| 1x1 nugget | hand only (no drill fits) | lots of them, mostly near the engine |
| 2x2 | small drill (as now) | the starting area and nearby |
| 3x3 | big drill (as now) | the middle distance |
| 4x4 mother lode | **giant drill**, a new later unlock | far out only |

- **Bigger is better:** a bigger vein mines faster and spills a bigger jackpot pile.
- **Clusters, one ore each (your call):** veins come in groups of 3–8, mixed in size but **all the same ore**, like Factorio. Clusters get bigger and richer further out. The choice is "which iron cluster do I build an outpost on?", which later becomes "where does the iron train line go?". With one ore per cluster you never have to sort ore before loading a train.

### 3. Richer with distance
- **Starting area (radius ~40 tiles):** a fixed, fair set of nuggets and 2x2 veins of each ore (iron, copper, coal, aurite) near the engine, the same every time. No enemies in it later.
- **Further out:** on top of size, every vein is 1.4x richer for every ~60 tiles of distance. A far 3x3 beats a near 3x3.
- **Jackpots:** pile size and how fast the vein feeds the GRAND pot follow size × richness. This replaces "piles by ring" from slice 1.

### 4. Scouting and the map view
- **Fog of war:** you see veins only once you've been near them.
- **Map view (M):** a full-screen map with the engine, your buildings, and scouted veins coloured by ore with size and richness (for example "3x3 x1.4").
- **Minimap:** a small one in a corner of the HUD.

### 5. Power out there
- **The problem:** today, power reaches only 24 m from the engine (+8 m per stage). Far veins would get none.
- **This slice:** a **power pylon**, a small craftable pole that carries power from the field to about 20 m further. Simple, Factorio-like, and it makes laying out an outpost a planning choice.
- **Later:** trains (slice 4) carry ore home. Pylons carry power out.

### 6. Saving the world
- **Why now:** one long world needs **save and load**. Today there's none, except relics.
- **What:** save on quit and every 5 minutes; Continue on start. It covers the map seed, buildings and their contents, engine state, research, and piles.

## How I'll test it
- **Bot:** 3 runs of 60 minutes. I'll check that:
  - the bot expands to at least one cluster outside the starting area with pylons
  - stage pace stays within ~15% of slice 1
- **Speed:** frame time with the full map loaded stays at or under today's level.
- **Save/load:** save, quit, load, and check everything is the same.
- **Screenshots:** the start, a far cluster with drills, the map view, a pylon line.

## Not in this slice
- No trains, drones or vehicles (later slices).
- No water or terrain types.
- Veins don't run dry.

## Risks and what I'd do
- **Walking gets long:** the engineer is on foot until trains and vehicles. If it drags, a faster run speed outside the base, or move vehicles earlier.
- **The giant drill (4x4)** is new: a model, a recipe and a tech node. It's small work, since it follows the big drill.
- **Performance:** a much bigger grid. Chunks only show objects near the camera.
- **Save/load** touches every system. It's the biggest single job in this slice.

## Decisions for you
1. **Approve:** approve this slice, or change it. It's reviewed again when slice 2 is done.
2. **Vein sizes:** 1x1 hand nuggets, 2x2, 3x3, and 4x4 with a new giant drill, in clusters. Decided by you on 2026-11-30.
