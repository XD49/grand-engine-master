# LD-GEN-2: what the land generator should do next

Level Designer, 24 Dec 2026. A proposal, for the director through the Lead.

**DECIDED by the director, 24 Dec: yes to all. Rocks first, then the 8 km map. About 30% of the ground stays bare. Short ramps are allowed, in the director's words: "The ramps need to looks natural okay". The map and a ramp are in LD-MAP8-1.**

**My answer: do rocks to hide behind first. One coder, one day. Then the 8 km map that is already decided.**

Pictures: `step1_cover.png` first, then `seed1.png`, `seed2.png`, `seed3.png`.

## Cons first

1. **The Watcher sees almost everything.** It sees 76-77% of the map on all three seeds.
2. **On the open valley floor there is nowhere to run to.** On seed 1, within 1 km of the start, only 22% of the gentle ground it sees has cover within 45 m. That is what one sprint buys.
3. **Climbing is never needed.** All walkable ground can be reached on foot, on all three seeds. No cliff closes anything off.
4. **The world is mirrored past 5 km.** The land data ends at the map's edge, and the game then repeats it backwards. On seed 1 that edge is 903 m from the start.
5. **The Watcher's mountain stands on that edge.** On all three seeds. Half of it is a mirror picture.
6. **Sleds only fit in the valleys.** 14-17% of the land is gentle enough. On seed 1, one steep strip of about 20 m shuts the start in.
7. **More rocks cost something.** They can block the view, the sled and the raid's paths. Too many make hiding easy.
8. **Every change to the land moves things already placed.** The crash site, the Watcher's seat and the soldiers must be checked again on each seed.

## How sure is this?

- **The land is real.** I ran a copy of the game's own generator outside Unity. At the Watcher's three peaks it gives the same height as the game measured, within 1 m.
- **The Watcher's eye is real.** Its distance and height come from Coder 3's measurements.
- **It is coarse.** One point each 9.8 m. Ledges, small rocks, overhangs and trees are not in it. So real cover is a little better, and real slopes are a little worse, than my numbers.
- **The mirrored land** I read in the code. I did not walk it.
- **Walking times are estimates.** 1.75 m/s on the flat, slower on slopes.
- **All costs in days are my guesses.** The coders have not seen them.

## The rules, one per mechanic

"Today" is always seed 1 / 2 / 3.

### 1. The Watcher: somewhere to run to

- **Rule:** on 70% of the gentle ground it sees, there is cover within 45 m. The other 30% stays bare on purpose.
- **Cover means:** rock at least 4 m tall. The eye looks down at 22-27°, so a 4 m rock hides a standing man for about 5 m behind it.
- **Rule for routes:** each goal has a fast way in the open and a hidden way. The hidden way takes 20-40% longer and is seen for less than 40% of its length.
- **Forest:** counts as half cover (Systems). It fills wide floors where rocks would look wrong.
- **Overhangs:** the generator cannot make them. The land is one height per point. They must be placed models.
- **Check:** the share with cover, and time and share seen for three routes.
- **Cost:** 1 day for rocks near the start. 2 days for the routes and the whole map.

| Share the Watcher sees, by distance from the start | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| 0-500 m | 84% | 88% | 85% |
| 500-1000 m | 82% | 81% | 73% |
| 1000-1500 m | 82% | 79% | 70% |
| 1500-2500 m | 73% | 77% | 74% |
| Beyond 2500 m | 75% | 75% | 89% |

| Typical distance to cover, when seen | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| 0-500 m | 93 m | 169 m | 81 m |
| 500-1000 m | 88 m | 111 m | 79 m |
| 1000-1500 m | 124 m | 110 m | 76 m |
| 1500-2500 m | 119 m | 131 m | 100 m |

**Routes today:** hiding works on seed 3 (seen 25-38% of the way, for 4-6 minutes more). It hardly works on seed 1 (still seen 53-80%).

### 2. Climbing: cliffs that decide something

- **Rule:** each heat step above the first has one cliff line, 55-70° steep, with ledges to rest on.
- **My own rule, not a decision:** one way round on foot always stays open. It is long. The climb is short.
- **Rule:** the climb saves at least 5 minutes, or leads to something worth having.
- **Check:** time on foot against time with climbing, and a count of places that open only by climbing.
- **Today:** 7-8% of the land is steep enough to climb. All of it is valley walls, and only 0.1-0.2% is over 60°, where climbing gear starts to matter.
- **Today:** climbing saves 3 minutes or more for only 4 / 2 / 6% of the ground. (I guessed climbing at 0.25 m/s. It is 0.84, so the real share is higher. See LD-CLIFF-1.)
- **Falls:** 10 health at 2 m, and 10 more for each metre after. So rest ledges sit no more than 6 m apart (corrected, see LD-CLIFF-1).
- **Cost:** 4 days. It is the hardest one to make look natural.

### 3. Vehicles: valleys that join up

- **Rule:** from the start, a sled can reach at least two places for a second base, 2 km or more away.
- **Rule:** no strip on that road is steeper than 16°. The generator lays a ramp where one is.
- **Rule:** the road is at least 8 m wide, with no cover rocks on it (my guess).
- **Check:** the share of land joined to the start, and metres too steep on the way to 2.2 km.
- **Today, joined to the start:** 2 / 7 / 7% of the map. **Too steep on the way:** 20 / 0 / 0 m.
- **Passes:** none today for a sled. One pass between two valleys would make a loop instead of a dead end.
- **Bridges:** the generator marks river narrows. The player builds the bridge.
- **Monorail:** needs nothing from the generator. A line of 40° or less already reaches 300 m above home, in 938 / 906 / 1374 m.
- **Cost:** 2 days for ramps, 2 more for passes.

### 4. Ice and water: a shortcut with a price

- **Rule:** each main river has a frozen crossing or an open stretch at least each 400 m (my guess).
- **Rule:** thin ice sits where Systems says: pond edges, river mouths and outside bends. Never in the middle of a pond.
- **Rule:** near the start there is one pond he can cross light, but not with a full pack.
- **Check:** a map of thick, thin and open, and the minutes saved by crossing.
- **Today:** 5 / 6 / 8 lakes, 0.6 / 3.4 / 2.7 km of main river, and 10-15 km of creek. So a river as a long sled road does not exist yet. The 8 km map should give more.
- **Cost:** 2 days, after the breaking ice is built.

### 5. Places: base sites, raids, wrecks, soldiers, sources

- **Base sites, rule:** flat, near water, not in a flood bed, with 2-3 ways in for a raid. At least three within 2 km, and at least one hidden from the Watcher.
- **Today:** 22 / 22 / 23 flat sites near water. Hidden: 11 / 5 / 7. They are open on about 10-12 of 24 sides, so a raid comes from almost half the circle.
- **Raid lanes, rule:** each lane is walkable for 200 m and shows the machines for the last 60 m (my guess).
- **Wrecks and soldiers, rule:** each stands where the last one can be seen from, or its smoke or light can. About one sight distance apart, with some long empty stretches.
- **River sources, rule:** all get a small sign. The three biggest get a real place. Loot is not tied to them.
- **Today:** 27 / 29 / 28 sources, about 460-565 m apart.
- **Check:** a list per seed with distance, height, seen or hidden, and minutes on foot.
- **Cost:** 3 days for the rules. The models are extra.

### 6. Wood, stone, coal: by cold first, then distance

- **Rule:** cold is the hard limit and distance the soft one, as agreed on 16 Dec. A thing may lie lower than its band, never a higher one inside a lower band.
- **Rule:** each unlock lies in 2-3 spots on different sides of home.
- **Rule:** wood near home falls short on purpose. The very first coal can be reached on foot, pulling the sledge, the same day as the first turret (Systems' proposal, SYS-DEMAND-1). Coal farther out may need the motor sled.
- **Check:** kilos per band, and minutes for the trip there and back.
- **Today:** the land rises 476 / 475 / 459 m above the start, leaving out the top 1%. The top two of eight equal steps hold about 1% of the land. The giant mountains fix that, and they are not switched on.
- **Cost:** 2 days, after the 8 km map.

## Build order

| Step | What | Size | What the director sees |
|---|---|---|---|
| **1** | **Rocks to hide behind,** 1 km round the start | 1 day | He runs from rock to rock under the light, instead of over a bare field |
| **2** | **The 8 km map** (decided 16 Dec), rough round, with giants. No mirrored land | 4 days | The Watcher sits on a whole mountain. (My first line here, "he can walk any way for 3 km", was wrong: see LD-MAP8-1) |
| **3** | **Sled roads** and two joined valleys | 2-4 days | He drives a grey sled from home to a second base site |
| **4** | **Cliff lines with ledges** | 4 days | One goal, two ways: a long walk round or a short climb |
| **5** | **Ice that is thick, thin or open** | 2 days | He looks at a river and picks where to cross |
| **6** | **Places and materials** by cold and distance | 5 days | A trip has a reason: he can say what he went for |

### Step 1 in detail

**Replaced by LD-ROCK-1** (`reports/level/ld-rock-1/README.md`): rocks that show 3 m or more, 100 m clear round the start, about 2.5 days. The list below and the 1 day in the table are the old first idea.

- **Make it from:** the boulders already in the game. They have collision.
- **Where:** gentle ground (30° or less) that the Watcher sees, more than 60 m from other cover. Not on water, not within 30 m of the start, not on the crash site.
- **How many:** my test needed 155 groups on seed 1 to go from 22% to 70%.
- **Must also work:** the Watcher's sight check has to be stopped by these rocks. From the code it is: any solid body within 400 m stops it. Not tested in the game.
- **Good if:** the count reads 65-75% on seeds 1, 2 and 3, and he reaches a rock on most sprints.
- **Bad if:** it looks like a rock garden. Then use fewer and bigger rocks.
- **Survives step 2:** it is a placing rule, so it runs again on the new map.

**Why not the 8 km map first?** It is the bigger fault, but it takes days and he sees little new play from it. If only one coder is free for a week, I would still start with the rocks.

**World start gets slower.** The 8 km land took 8-10 s to make here, against 3.5 s today.

## For the director

1. **Is 30% bare ground right?** DECIDED: yes. Without bare ground, the light is not a threat.
2. **May the generator change the land for a sled road?** DECIDED: yes, but only short ramps. The valleys stay as the rivers cut them.

## Running the check on another seed

Tools: `tools/level/ld_gen2/`. `dump.cs.txt` is a small program that is compiled with copies of `ValleyNet.cs` and `Noise.cs`, outside Unity. It writes one file per seed. `sight.py`, `routes.py`, `extra.py` and `maps.py` read those files. The Watcher's seat is typed in for seeds 1-3 only.
