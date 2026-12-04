# How Factorio keeps every outpost running + the live map: research (Lead, 2026-12-03)
The director asked how Factorio has many outposts that all keep producing, and how you can watch things move on the world map. They also chose to test a **3-5 km** world first (Valheim-style, see "Lead - How Valheim builds its world (research).md").
Sources are mostly Wube's own Friday Facts (FFF) and the official wiki. Anything marked *unverified* comes from forums or mods.

## Part 1: how every outpost keeps producing

### The big idea: Factorio never freezes anything
- Factorio runs **the whole world, every tick (60 per second)**, no matter where the player is (FFF #76, #204). Valheim's "freeze what's far away" doesn't exist there.
- That works because **almost everything costs nothing when nothing changes**. Wube spent years making idle things free.

### The tricks (in order of how much they matter)
1. **Sleeping machines (FFF #18).** An inserter waiting for an item doesn't check every tick. It goes to sleep, and its neighbour wakes it when something changes. One huge save went from ~30 ms to ~10 ms per update. Drills, furnaces and assemblers sleep when blocked or out of input.
2. **Belts are not items (FFF #176).** Belts in a row merge into one "transport line" with **one list of the gaps between items**. A moving line updates only the gaps at its two ends: 2 numbers instead of ~200 item positions. This made item movement 50-100× faster. **Items on belts are not objects at all.**
3. **Fluids are one tank (FFF #416, 2.0).** All connected pipes = one "segment" holding one volume. Fluid doesn't flow pipe to pipe. What goes in is available everywhere on it at once.
4. **Small data, packed in update order (FFF #204, #209).** An inserter is 536 bytes, an assembler 648 bytes. The game preloads the next machine while updating this one (+9-13%). Wube says the real limit on huge factories is **memory speed, not CPU**.
5. **Slow things update slowly (FFF #421).** Robots update every 20-60 ticks and the drawing fills in the motion. Radar coverage is processed in round-robin buckets, one per tick. Idle roboports switch off (1 ms → 0.025 ms).
6. **Coarse grids for world systems.** The map is in **32×32-tile chunks**. Pollution lives per chunk, updates every 64 ticks, and spreads 2% to neighbours above 15 (wiki Pollution). Chunks with only idle enemies or fish go inactive (wiki Map structure).
7. **Trains path over rail segments, not tiles** (A* on segments), and only when they leave a stop or a path breaks (wiki Train path finder).

### Outposts under attack while you're away
- Enemy nests soak up pollution and spend it to send attacks every 1-10 min. Nothing in the rules depends on where the player is, so **far outposts do get attacked** (my reading of wiki Pollution + Enemies, together with the whole-world simulation).
- Unattended defence = turrets + walls (biters hit military buildings first and path around walls) + artillery in auto mode.

### Size and saves
- The map can be 2,000,000 × 2,000,000 tiles. Chunks are generated on demand: 20 chunks around the player, plus whatever radars reveal (wiki Map structure).
- Multiplayer is **lockstep**: every PC runs the same simulation and only player inputs are sent (a few hundred bytes/s). Network traffic doesn't grow with map size (FFF #76).
- Save → load must change nothing (FFF #270). Big megabase saves of ~350 MB compressed are reported as normal (*unverified*).

## Part 2: the live world map

### Charting (what the map knows)
- A **radar** keeps **7×7 chunks (224×224 tiles) live** at all times, refreshed about once a second. It also scans one far chunk every 33 s, out to 29×29 chunks. A far chunk shows live for 10 s, then becomes a **dim snapshot** of how it last looked (wiki Radar).
- Players, roboports and spidertrons reveal 5×5 chunks around them.
- Each chunk keeps a **counter of revealers**. It's visible while the counter is above 0, and overlaps just add up (FFF #421).
- Every building type has a **map colour** (own, friendly, enemy), and the map is drawn from those colours (Lua API).

### Seamless zoom (FFF #183)
- Zoom in on the map far enough and it **swaps to the real game view**, but only where radar or the player can see. Outside that you see the stretched map picture.

### What moves live on the map
- **Trains are always shown**, even outside radar, and can be driven remotely (wiki Radar; older bug reports disagree, *likely but unconfirmed*). Cars and tanks show as small triangles. Enemies and players show only inside radar cover.
- **Click a train or station on the map** to open it (FFF #180). The map has **toggle layers**: power network, robot cover, pollution (FFF #180).
- 2.0: hover a stop to see the routes of trains heading to it, and plan rails right on the map (FFF #403). **Remote view (FFF #380)**: open and set up any building from the map, and robots carry out the changes.

### Trains that serve outposts
- **Train limits (FFF #361):** a stop takes N trains at most, and a full stop is skipped for another with the same name. Tested with 100+ trains and 200+ stops (FFF #364).
- **Interrupts (FFF #389, #395, 2.0):** rules like "fuel low → go refuel" or "carrying X → go to X drop-off". This lets "one big bag of trains" serve every outpost.

### Trends: production graphs (wiki Production statistics, Lua API)
- Time windows: **5 s, 1 min, 10 min, 1 h, 10 h, 50 h, 250 h, 1000 h, all**. Tabs for items, fluids, buildings, kills, pollution.
- How it's stored: **each window keeps 300 samples** (the 1-min window = one sample every 0.2 s), with produced and consumed counts per item. It's cheap: just a ring of numbers per item per window.
- Click any power pole for that network's graphs: satisfaction, production and use by machine type.

## Part 3: what this means for Grand Engine Master

### The key lesson: split the simulation from the view
Valheim: things exist only near the player. Factorio: everything runs everywhere, as cheap data. **We combine them:**
- **Simulation = plain C# data for the whole 3-5 km world**: every machine, belt line, train, outpost and raid pressure zone. It runs on a fixed tick, has no GameObjects and works everywhere. Our factory is ~4× shorter than Factorio and nowhere near megabase size, so full simulation is affordable.
- **View = Valheim's 64 m zones.** Only zones near the player spawn GameObjects (meshes, belt item visuals, enemies). Walk away and the GameObjects go, but the data keeps running.
- That means far outposts genuinely keep producing (not a rough guess), save/load is "save the data", and the map just draws the data.

### What has to change in today's code (from Coder 1's tech answer)
| Today | Needed | Factorio trick |
|---|---|---|
| Every belt item is a GameObject | A belt line = one gap list; visuals only near the player | FFF #176 |
| Every building ticks every frame | A fixed sim tick (e.g. 30-60/s); sleep when blocked or empty | FFF #18 |
| Raids measured from the engine's 4 sides | Raid pressure per zone (like pollution per chunk); outposts can be hit | wiki Pollution |
| No save/load | Save = the sim data + the seed + terrain edits | FFF #270 + Valheim ZDOs |
| No world map | Map = a pixel per tile from building colours; live train icons; click to open | FFF #180, #183 |
| No trends | Ring buffers, 300 samples × time windows, per item | Production statistics |

### Suggested order (needs the director's OK; costs are rough, Coder 1 to confirm)
1. **Sim/view split + save/load** (the foundation): ~2-3 weeks.
2. **Seed world 3-5 km + 64 m zone streaming** (Valheim part): ~2-3 weeks.
3. **Belt lines + sleeping machines**: ~1-2 weeks.
4. **Trains + outposts + world map with live trains**: ~2-3 weeks.
5. **Trends screen**: ~3-5 days (cheap once the sim is data).
6. **Raids at outposts** (Coder 2): several weeks, together with the GM.
Content per ring (Art + LD) runs alongside.

## Sources
- Wube Friday Facts: https://factorio.com/blog/post/fff-18 · fff-76 · fff-176 · fff-180 · fff-183 · fff-188 · fff-204 · fff-209 · fff-212 · fff-270 · fff-361 · fff-364 · fff-380 · fff-389 · fff-395 · fff-403 · fff-415 · fff-416 · fff-421 (all at https://factorio.com/blog/post/fff-NNN)
- Official wiki: https://wiki.factorio.com/Map_structure · /Pollution · /Enemies · /Radar · /Train_stop · /Train_path_finder · /Production_statistics · /Electric_system · /Desynchronization
- Lua API: https://lua-api.factorio.com/latest/classes/LuaFlowStatistics.html · /classes/LuaForce.html · /prototypes/EntityPrototype.html
