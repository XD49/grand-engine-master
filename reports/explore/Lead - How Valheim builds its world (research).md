# How Valheim builds its world: research (Lead, 2026-12-03)
The director asked: "Can we research how Valheim did it exactly?" (world structure + size).
Iron Gate has not published a tech talk on this. Everything below comes from modders who decompiled the game, plus community wikis. **Confirmed** = read in decompiled code or in a modding framework's docs. **Reported** = community sites, numbers may vary by game version.

## 1. Size and shape
- One round world, **20 km across (10 km radius)**, with the start spawn at the centre. At the edge an ocean current pulls you off the world. *(Reported)*
- A **seed** (a 10-character string, hashed to a number) gives the same world every time. *(Reported, consistent across sources)*
- **For us:** with the engine at (0,0) the far edge is 10 km, where float precision is still ~1 mm. No floating origin is needed. Valheim doesn't use one either.

## 2. Biomes: rings by distance + noise
The generator asks "which biome is at (x, z)?" with a fixed list of rules, tested in order. The first one that matches wins. Each rule combines **distance from the centre** with **a noise value** (so the ring edges are wobbly, not circles):

| Biome | Distance band from centre (reported) |
|---|---|
| Meadows (easy start) | inside ~5 km, the fallback near the centre |
| Black Forest | ~0.6-6 km (some sources: 0.5-8 km) |
| Swamp | ~2-6 km, low ground only |
| Plains | ~3-8 km |
| Mistlands | ~6-10 km |
| Mountains | anywhere the base height is high; mountains start ~2 km out |
| Ashlands / Deep North | far south / far north edge (special shapes) |

- Difficulty rises with distance because the harder biomes sit further out. Enemy level also scales with biome.
- Versions changed the numbers (older code had Swamp at 2.7-8 km). The idea stayed: **distance band + noise threshold + height check**.
- **For us:** this matches the GM's rare ore rings almost exactly. Our "biomes" = ore rings + danger rings around the engine.

## 3. Terrain
- **Not Unity Terrain.** Valheim builds its own mesh per tile (a `Heightmap` component) with a MeshCollider. *(Confirmed, decompiled Heightmap.cs)*
- The grid is 33×33 vertices per tile. *(Confirmed default; the in-game tile scale isn't in the file we read)*
- Heights come from layered Perlin noise driven by the seed. Ocean = below water level 30. *(Height: reported; water level: confirmed)*
- **Player terrain edits are limited**: digging/raising is capped at ±8 m from the generated height, smoothing ±1 m. Paint (dirt / farmed / paved) is a small texture per tile. *(Confirmed)* So only the **difference** from the seed terrain needs saving, never the terrain itself.

## 4. Zones: the streaming system
- The world is cut into **64 × 64 m zones** (the `ZoneSystem`). *(Confirmed, Jotunn modding docs)*
- **Generated around each player: 9×9 zones (~576 m square). Loaded and live: 5×5 zones (~320 m square).** One zone is added every 0.1 s. A zone unloads 10 s after you leave. *(Reported)*
- **When a zone is first visited**, it's filled: at most **one "Location"** (a ruin, a boss altar, a village) plus any amount of trees/rocks. After that it's never regenerated, so bases are safe from generator changes. *(Confirmed)*
- **Grass and small clutter** are never saved or synced. They're regrown around the player each time. *(Confirmed)*
- Enemies spawn only in zones with a player in them (every 4 s, 40-80 m away). *(Reported)*

## 5. Saving: ZDOs
- Every saved thing (wall, chest, tamed animal, dropped item) is a **ZDO**, a small data record: position, rotation, prefab id, owner, plus typed values. Untouched trees and rocks come back from the seed, not the save. *(Reported)*
- Old save: one `.db` file, rewritten whole every save. **New save (2026):** the world is a folder of chunk files, and **only changed chunks are written**. *(Reported, rolled out around 1.0)*
- **Known problem:** big bases = thousands of ZDOs = lag and slow saves. Items on the floor inside a base never despawn. *(Reported)*

## 6. What happens away from the player
- Zones outside the 5×5 are unloaded: **nothing moves, fights or spawns there.**
- Smelters: sources disagree. A mod's docs say vanilla smelters **catch up on return** from a stored start time, **capped at 1 hour**. Other guides say they just pause. Either way, the world clock only runs while someone plays. *(Reported, conflicting)*
- **For us: this is the one Valheim choice we must not copy.** A factory that stops when you leave breaks the factory half of the game. The catch-up idea is the useful part: store "when did this last run", and on return compute what it made since (our "rate outposts"), without the 1-hour cap.

## 7. What this means for Grand Engine Master
| Valheim does | We copy? | Note |
|---|---|---|
| 20 km round world from a seed | Yes, as the director asked | Engine at the centre |
| Biomes = distance bands + noise | Yes | = GM ore/danger rings |
| 64 m zones, 5×5 live, 9×9 generated | Yes | Coder 1 already proposed 64 m chunks |
| Own mesh per tile, not Unity Terrain | Yes | We use a flat Plane today |
| Save only what changed (ZDOs) | Yes | We have no save/load yet: blocker #1 |
| 1 Location per zone, filled on first visit | Yes | Ruins, ore rings, raid nests |
| Far zones freeze | **No** | Far outposts keep making ore by catch-up (rates) |
| Raids only near players | Partly | Raids at the base and at the outpost you're at; far outposts = a dice roll |

### Size vs. our game length
- Valheim has 100+ hours over 20 km. We have 16-24 h to wake the engine. At 18-20 m/s a train crosses 10 km in ~9 min.
- Options: (a) full 20 km, with the outer rings as endgame / optional after the engine wakes; (b) the same tech with a smaller radius (e.g. 3-5 km) first, grown later. The radius is a single number once the tech exists.

### Biggest costs (rough, Coder 1 to confirm)
1. Save/load with "only what changed" records: ~1-2 weeks.
2. A seed world generator: noise height + biome/ring rules + per-zone tile meshes: ~2-3 weeks.
3. Zone streaming (load/unload around the player, one zone per 0.1 s): ~1-2 weeks.
4. Catch-up outposts + raid rules away from the base (Coder 2): several weeks.
5. Content for each ring (Art + LD): the long pole.

## Sources
- Jotunn modding docs, zones: https://valheim-modding.github.io/Jotunn/tutorials/zones.html
- gamever, how Valheim loads the world: https://gamever.io/knowledge-base/how-valheim-loads-the-world-zones-zdos-and-why-big-bases-cost-performance
- gamever, new world save system: https://gamever.io/knowledge-base/valheims-new-world-save-system-your-world-is-no-longer-two-files
- Decompiled Heightmap.cs: https://github.com/porohkun/ValheimMjod/blob/main/ValheimDecompiled/Heightmap.cs
- metabot, biome map rules: https://metabot.gg/en/valheim/map
- gamecore wiki, biomes: https://valheim.gamecore.wiki/en/locations/biomes/
- Old GetBiome patch (older version numbers): https://gist.github.com/1010101110/1b6ad1f80c1a03f7cda77d0c52130d85
- Upgrade World mod README (zones are never regenerated): https://github.com/JereKuusela/valheim-upgrade_world/blob/main/README.md
- Cybrancee, world generation: https://cybrancee.com/blog/how-does-valheim-world-generation-work/
- Edgegap, backend deep dive: https://edgegap.com/blog/valheim-multiplayer-game-backend-deep-dive
- Smelter catch-up (mod docs): https://thunderstore.io/c/valheim/p/UllrHeim/NishinkusSmelterLink/
