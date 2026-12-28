# LAND-12K-COST-1: what the 12 km land costs the game

Cost study only. The play build is not changed. Read on the play trunk `survival/sleeper-1` at 3ef998a2c.

**My pick: (c) now, then (b).** Build the forest now on today's land, as rules that do not know which land they stand on. Bring the 12 km land in behind a switch after the crash rebuild has landed.

## Weak points first

1. **I ran the land maker alone, not the game.** No Unity scene, no laptop and no frame time was run on the 12 km land. Those rows say "not run".
2. **The first start gets about twice as long.** Today it is 46.5 s of black on the laptop. I expect about 95 s with the 12 km land. That is a forecast from the ratio on the home PC.
3. **The crash site changes on every seed.** The ground, the slopes and the water round it are all different. The crash, the first night, the wood and the cold need his play again.
4. **Rivers have no water past about 1.4 km from home.** This is already so today. On 12 km it covers most of the world.
5. **The 12 km land is not the same on every machine yet.** Co-op needs that. Today's land came out the same on both runtimes I tried, .NET and Unity's Mono.
6. **The 12 km land would be mostly empty.** Tiers, sub-biomes, boss places and rail exist only in the Level Designer's Python tools.
7. **My day counts are forecasts.** The basis is at the end of section 3.

## 1. What it takes

**What reads the land today.** About 80 code files read it: snow, trees, cold, fog, water, crash, rocks, sleepers, patrols, building, tools. Nearly all ask the same few questions: height, slope, water level, nearest water. Those questions do not change, so most of these files need no edit.

**The game already streams the ground.** It keeps a 1024 m window of 0.5 m cells round the player and makes more as he walks. He can walk 5 km from home today. So the large world does not need a new ground system.

**What the Level Designer's tools give.**

| Part | Form | State |
|---|---|---|
| Round land, massif, start place | Two scripts that rewrite `ValleyNet.cs` | Fit the trunk's file of today |
| The mends of 26 December (river mouth, home hollows, coast) | A diff on top | Fits too |
| Tiers, 15 sub-biomes, boss places, daughters, rail, front | Python only | Must be written again in C# |

**Proof run.** I built the game's land code with these patches outside Unity.

| | Today's land | 12 km land with the mends |
|---|---|---|
| Grid | 512 x 512 | 1308 x 1308 |
| Whole land map, .NET, 8 seeds | 3.2 to 3.8 s | 17.7 to 25.8 s |
| Whole land map, Unity's Mono, seed 1 | 9.0 s | 53.1 s |
| Memory kept | 28 MB | 172 MB |
| Seeds with a valid start | 8 of 8 | 8 of 8 |
| Patch in, switch off | same land on 8 of 8 seeds | |

Two other Unity programs were running on the PC, so single times swing.

**What is missing between them:**

- The switch: the 12 km numbers go into one setting that is empty today (`netJson`).
- The start place: today the crash is a fixed point, (8, -130). On the new land the flat start circle is at (0, 0).
- The edge: today it is a 5 km circle round **home**. The new land is round about its own **middle**. On seed 1 home is 0.8 km off the middle, so today's circle would cut land off.
- Water and sub-biomes far out: the detailed map covers 2 km round home. Rivers, lakes and sub-biomes exist only inside it.
- The rules for tiers and parts, in C#.

**Water by size of the detailed map** (12 km land without the mends, seed 1):

| Detailed map | Water reaches | Added time | Memory |
|---|---|---|---|
| 2 km (today's size) | 1.4 km | 0 | 153 MB |
| 4 km | 2.8 km | about 0.7 s | 184 MB |
| 12 km | everywhere | about 9 s | 499 MB |

4 km is one number and cheap. Everywhere needs the map made in pieces as he walks.

## 2. What breaks or must be proven again

### The four locked things

| Locked | Where the new land can change it |
|---|---|
| **Crash site** | Its place, slopes and water, every seed (table below). Which seeds are refused (10 of 40 today, measured on today's land). Hull trees, scars, cover rocks, the sight line to the Watcher. |
| **Cold** | Air cools 0.06 °C per metre above the crash, and wind grows 3.3 % per 10 m. A hillier crash is colder uphill. The calm starting zone is a circle by distance (400 m), so it stays, but it knows nothing of the new parts. The -19 °C night walk between the fires must be measured again. |
| **Fire** | Fire places and wind shelter follow the ground's shape. No fire stands in water. The walk to the far fires can get steeper or longer. |
| **Wood** | Trees refuse slopes over 30° and water, so the count near the crash changes. Logs roll and slide by slope. Dragging a trunk home changes with the ground. No wood **rule** changes. |

**The ground within 60 m of today's crash point (8, -130):**

| Seed | Walkably flat (under 10°), today | 12 km | Under water, today | 12 km |
|---|---|---|---|---|
| 1 | 39 % | 20 % | 32 % | 0 % |
| 2 | 10 % | 87 % | 6 % | **89 %** |
| 3 | 79 % | 9 % | 26 % | 0 % |
| 4 | 60 % | 85 % | 29 % | 15 % |
| 5 | 90 % | 34 % | 12 % | 0 % |
| 6 | 68 % | 64 % | 43 % | 0 % |
| 7 | 38 % | 15 % | 0 % | 0 % |
| 8 | 1 % | 45 % | 0 % | 0 % |

At the new land's own start circle, (0, 0), it is 80 to 100 % flat on all 8 seeds. Water there is 0 to 18 %. So the crash must move there.

### The rest

| What | What happens |
|---|---|
| **Crash rebuild** (Coder 3) | It finds its place by seed, within 200 m. That is what the new land needs. It edits the same land files as this work, so it must land first. Its twelve approved seed sheets must be drawn again. |
| **Snow and trail packing** | The rules stay. Drifts and shelter follow the new slopes. Not run. |
| **Enemy ground** | The first sleepers' list (seeds 1 to 40) is dead: it was measured on today's land. The code falls back to flat dry ground 300 to 600 m out. Patrol routes must be checked for slope. The raid field is 128 m round the site, so the land's size does not matter to it. |
| **Watcher** | It sits on the highest ground within 4 km. That becomes the massif, 2.5 to 3.5 km from home. How it looks and what it sees must be checked. |
| **Map** | The trunk has no player map, only a debug one. Nothing breaks. |
| **Saves** | An old save is refused on a new land, by design. |
| **Start time, first start** | Laptop today: 46.5 s, of which the land map is 10.2 s. The Mono ratio is 5.9, so the map becomes about 60 s and the black about 95 s. **Forecast, not run.** |
| **Start time, restart** | Coder 2's kept land (42 to 24.5 s) skips the map, so it should stay near that. It is in the crash branch, switched off. Not run on 12 km. |
| **Memory** | About 145 MB more on the laptop. More if the detailed map grows. |
| **Frame time** | Not run. I expect little change: the near ground is the same size, and one height read costs about the same. The risk is the massif in view and more water. |

## 3. Three sizes

A day here is one home coder session, from the order to a passed gate. It does not include waiting for his play.

| | (a) Whole game on 12 km | (b) 12 km, only the low land in detail | (c) Today's land, rules move later |
|---|---|---|---|
| Patches in, switch, start place, edge | 0.5 | 0.5 | 0 |
| Crash, sleepers, patrols, rocks proven on many seeds | 1 to 1.5 | 1 to 1.5 | 0 |
| Start time down again | 1 | 1 | 0 |
| Same land on every machine | 0.5 to 1 | 0.5 to 1 | 0 |
| Water farther out | 2 | 0.5 (4 km map) | 0 |
| The forest and the parts beside it | 1 to 1.5 | 1 to 1.5 | 1 to 1.5 |
| Laptop runs, mends after his play | 1 to 2 | 1 to 1.5 | 0.5 |
| Tiers 2 to 4, summit, wall, boss places, rail | 5 to 7 | 0 | 0 |
| **Days** | **12 to 16.5** | **5.5 to 7.5** | **1.5 to 2** |
| His plays needed | crash, first night, each tier | crash, first night, forest | forest |

- **(b) saves placement work, not land time.** Rivers and valleys are cut over the whole land at once. A coarse far land still costs the full 18 to 26 s.
- **(c) then (b) is about one day more than (b) alone.** He also judges the forest twice.
- **(a) buys empty ground.** Tiers 2 to 4 have no enemies, finds or gear to fill them yet.

**Why (c) first:**

1. He can play the forest within days, on the crash he already likes.
2. The crash rebuild is about to change the same place in the same files. Two changes at once would hide which one spoiled the feel.
3. The forest rule is not thrown away. It reads only height, slope, water, distance and seed.

**What (c) costs him.** The forest will sit in today's hills, with water and cliffs close to the crash on many seeds. It will not look like its final place. I have not tested whether a 600 m part fits on every seed.

**What would change my pick.** If he wants to see the massif and the climb soon, start (b) as soon as the crash rebuild is in.

**Basis for the days.** Swimming (step A) had its first code in 9 minutes. It took 16 hours more to pass its gates and the Checker. The crash rebuild's layers 1 to 5 took 4.5 hours, before any play. So proving is the cost, not writing. The rows for placement are the least sure.

## 4. How it lands under the trunk rules

1. **Wait** for the crash rebuild to be in the trunk.
2. **First merge: the patches with the switch OFF.** OFF gives today's land. Proven here for the land map on seeds 1 to 8. The merge gate must prove it again in Unity, with the snow and the crash on top.
3. **One switch, `land12k`.** ON sets the 12 km numbers, the start place, the edge and the 4 km water map together. No half state is possible.
4. **Daily merges,** each harmless while OFF: start place and edge; sleepers and patrols by rule; start time; same land everywhere; parts.
5. **The forest has its own switch.** It works on either land, so the two can be judged apart.
6. **ON becomes the default only after his play** of the crash and the first night on the new land. Today's land stays until then.

Each merge touches my folders. The sleepers' list and crash checks are Coder 3's, so that part needs an order to that session.

## Files

- `proof/land_times.txt`: today's land, patch off, 12 km without the mends; .NET 8 seeds, Mono 3 seeds.
- `proof/mended_times.txt`: both patches with the mends; off and on, 8 seeds; Mono seed 1.
- `proof/far_water.txt`: how far water reaches.
- `proof/*.txt` with code names: the test programs.
- Laptop times: `reports/coder2/start-split-1/README.md` on `survival/lag-mend-1`.
- The land's build spec: `reports/level/ld-handover-1/README.md` on main.
