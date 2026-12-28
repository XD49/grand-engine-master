# SYS-DEMAND-1: always create demand

24 December. Picture: `SYS-DEMAND-1_sheet.png`. Sums: `sums.py`. Nothing here was run in Unity.

**The rule (decided, 12-23):** the early material works, but falls short on purpose. The lack pushes him to the next one.

**Changed 24 Dec:** the director approved SYS-COAL-2. Coal is a full fuel at home: one crate lasts three nights. The pickaxe needs a part from a machine.

## 1. Weak points first

1. **Coal mining is not designed.** Until it is, wood's weakness only punishes him.
2. **The third material is my choice.** The director said "coal or better". He has not named what is better. I use oil.
3. **At home, wood does not fall short much.** A log burns 7 minutes (decided), so he feeds the fire at dusk and once in the night. In the code a log still burns about 50. With coal he feeds it every third day. That is a comfort he earns, not a need.
4. **Coal falls short only late,** when he owns a crawler. Until then nothing pushes him past coal.
5. **The sledge cannot carry a crate today.** It takes logs only. The first coal needs that change.
6. **Oil can run out.** It is only found, not made. A steady source needs automation, which is not designed.

## 2. The table

**Bold** in the first column is decided. All numbers are my proposals from SYS-VEHICLE-1. One load is a log, a crate of coal or a can of oil.

| | Wood | Coal | Oil |
|---|---|---|---|
| **Campfire** | Lights and feeds every fire | **A better fuel than wood: 1 crate lasts three nights** and gives 1.2 times the heat. Wood only lights it (SYS-COAL-2) | Not for a campfire |
| **Turret on fuel** | Half speed. 4 logs a night, one refill in the fight | Its full own speed. 1 crate a night | Its full own speed. 15 min a can |
| **Vehicle engine** | 70% pull. Sled goes 2 km a log | Full pull. 4 km a crate | Full pull. 6 km a can, starts in 5 s |
| **Where it falls short, on purpose** | **The turret cannot hold the night.** Uphill, the swarm catches a loaded sled | **The far trip eats the cargo.** To the edge of the land and back, a crawler burns all 12 of its loads | **It burns if the tank is hit,** and the cans run out |
| **How he sees it** | Weak flame on the turret, "Weak fuel" | A rack full of fuel, with no room for loot | Few cans, and fire when hit |
| **What he goes to find** | A part from a machine, for the pickaxe. Then dark bands in rock faces, farther and higher | Cans in wrecks and dead machines | A steady source: automation |
| **The job it keeps** | Lights every fire. Builds walls | Runs the turrets and short trips. Heats the home for three nights a crate | Far trips. A fire weapon |

**A turret's own speed** is a quarter of the gun's speed in his hands (decided, 12-23). Logs halve that again.

**Decided in this table:** wood is not enough for the turret, and logs are the poor engine fuel. Everything else is mine, or approved only to try.

## 3. The two pushes in numbers

**Wood to coal: one turret, one night of 10 minutes**

| | Loads | Refills in the fight | Swarm bodies it stops before one reaches it |
|---|---|---|---|
| **Logs** | 4 | 1 | 2 |
| **Coal** | 1 | 0 | 4 |

Four logs are two thirds of a big tree, every night. Both kill numbers will be lower in play, because slow turning and misses are not counted.

**Coal to oil: a crawler, one night out, 12 loads of room**

| | 2.2 km out: room left for loot | 4 km out, the edge: room left |
|---|---|---|
| **Logs** | Does not fit | Does not fit |
| **Coal** | 3.6 | **0** |
| **Oil** | 6.4 | **4** |

So coal is right for the middle of the land, and oil opens the edge.

**This sum rests on a guess.** SYS-VEHICLE-1 guesses that a night in the crawler burns 8 logs, which is 4 coal. A smaller number leaves coal some room.

## 4. The order he meets it

1. **Wood** runs everything in the first hours.
2. **The first turret** stands after the first siege, because it costs a core. That night wood fails.
3. **The siege also gives him machine parts, so he can make the pickaxe.** Coal must be in reach that same day, on foot with the sledge. The motor sled comes only later, so the first coal must not need it. Coal farther out may. If coal is not there, start the log turret at 70% and lower it later.
4. **The sled** comes after the second base. It makes coal worth hauling.
5. **The crawler** makes the edge reachable, and coal fails there.

**Only one lack at a time.** The crash night, matches and small loot are never short on purpose.

**One trap to avoid:** the pickaxe must not need coal. It is made at the bench from 4 metal, 2 sticks and 1 part that a machine drops (the part is decided).

## 5. Not verified

- Nothing is play-tested. The turret and engine numbers come from sums.
- How far the first coal lies from a camp. The plan LD-GEN-2 puts it one step out, on a sled road, in step 6 of the land work. No metres are given, and nothing is built.
- Whether 4 km is reachable by crawler. The land may force a longer way.

## 6. Questions for the director

1. **Is oil the material after coal?** My pick: yes. He already wanted oil as a fire weapon, so one thing gets two uses.
2. **Should coal fall short on distance, and not at home?** My pick: yes. At home a crate lasts three nights, so the push points outward.
3. **Does the first turret wait until coal can be mined?** My pick: yes. A weak turret with no answer in reach only feels broken.
