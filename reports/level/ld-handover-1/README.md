# LD-HANDOVER-1: the 12 km land as a build spec

**Written from the new 12 km land in the Level Designer's tools, seeds 1 to 50, after the mends of 26 December and with 24 daughters. It is not the game's land, and nothing here is in the game.**

For the day the director says yes. Paper only. No code was written and no game file was changed.

It holds what a coder needs to build the land and place everything on it, without my tools. [massif.md](massif.md) has the mountain's exact shape. [massif_points.json](massif_points.json) has its point lists. [The rules page](../foundry-rules-1/README.md) says who picked each rule and what it costs.

## Weak points first

1. **A coder's land will not match my pictures seed for seed.** My placement tool uses its own random numbers. The rules will hold, but seed 1 will look different. All the tests must be counted again on 50 seeds.
2. **My land is not the same on every machine.** The same code gave two different lands on one PC, up to 7.5 m apart. Section 8 names the likely cause and what to write instead. **Two PCs and a built game are untested.** Co-op needs this mended.
3. **The placement is slow in my tools:** minutes for each land. I have not measured it in game code, so I give no forecast.
4. **Many numbers wait for the director.** Section 1 lists them. Make them settings, not constants.
5. **Nobody has walked this land.** All of it was judged from maps, counts and grey pictures.
6. **Rivers, bridges, snow depth and fog were not counted** for walks, rail or views.
7. **Three faults of my older land are mended:** a dry hole at one river mouth, dry hollows beside home, and a coast cut straight by the grid. Steps 1 and 4 say how. [LD-SOUND-LAND-1](../ld-sound-land-1/README.md) has the counts.
8. **24 daughters fit only with easier rules** for the second and third of each type (step 9b). [LD-DAUGHTERS-24](../ld-daughters-24/README.md) has the costs.

## 1. What is decided and what is not

**Decided by the director:** 12 km across, a round land with deep snow and a blizzard ring, one massif with a tower on its summit, four tiers that are far **and** high, rule and seed only, two types of boss place in each tier in order of distance, **24 daughters on a land (three of each type for now, the split is open again), each with its boss, the first kill of a type unlocks the stage,** the mother in the high pocket behind a wall.

**Decided on 26 December too:** Still Lake may be a longer walk than Closed Bowl, 900 m from home, 300 m from the mother's gate, the cut flat step on Lone Hill and Wind Gap, rail up to 25 % with a cable or a toothed track, the stack and the masts as her mark (a study), the crown needs climbing gear behind one band of cliff, the mountain's hand-drawn main shape, the names and the split of the sub-biomes as a first split.

**The cliff band in this spec does not do that yet.** It has gaps, and bare hands reach the top on all 50 seeds. It has to be closed (step 2, step 7, test 5). [LD-CROWN-1](../ld-crown-1/README.md) shows a band that closes it on seed 1, and asks which dip stands beside the crown.

**The Lead's picks. All can change:** 600 m from the gate, daughters with only a mast line, the daughters' sizes, no levelled ground in a river's bed.

**My own picks:** the least distance between daughters and the easier rules of step 9b.

**Not decided, do not build on it:** what each daughter makes, which ones sleep, the layers of the front, whether her whole 80 m square keeps off rivers. Smaller machine works between the daughters come later.

## 2. Input

| Input | Value |
|---|---|
| Seed | One whole number. Everything else follows from it |
| World | A square of 12,000 m, the land is a rough circle inside it |
| Grid | 1308 × 1308 cells of 9.804 m, 12,824 m across. The 12,000 m lie in its middle, with 42 cells of flat on each side |

"Up" below means metres over the start. "On foot" is ground of 42° or less, joined to the start. "Bare hands" is 60° or less.

## 3. The steps, in order

Do them in this order. Later steps need the earlier ones.

### Step 1: the round land

This is the game's own land code with changes. Everything not named here keeps the game's value.

| What | Number |
|---|---|
| Land radius before the slope to the edge | 5200 m |
| The land sinks to the flat over | 800 m |
| The edge wanders in and out | ± 300 m, bays 1500 m wide |
| Outside the edge | Flat, height 0 |
| One main valley from gap to gap, round the far side of the massif | Its bed is 240 m wide, full hills from 900 m off its middle |
| Uplift in the main valley | 12 % of the land's |
| The main valley wanders | 750 m |
| Gaps | Two, each 76° to 115° from the massif's bearing |
| The main valley's middle lies past the world's middle | By 500 to 1000 m |
| Extra uplift near the edge | 0.35 × the land's, coming and going |
| The land climbs inland | 0.02 m per m near the edge, levelling off at 70 m |
| Starting tilt to the main valley | 0.004 |
| Valley floors under the river | `deepenK` 0.5, the game has 1.2 |

While the rivers cut, water leaves only within 500 m of the two gaps.

**Two things that went wrong before:**

- **The outlet cell must lie on the flat outside the coast.** On 25 of 50 seeds mine sat on the land. The river then ended in a dry hole up to 32 m deep.
- **The grid must be larger than the land.** The coast wandered up to 216 m past my old grid of 1224 cells and was cut straight there. With 1308 cells it keeps 196 m or more. Count all positions and noise from the world's middle, so that empty rows outside the coast change nothing. I checked that on four seeds. **Letting the coast run on past the old cut does change the land,** also far inland: 7 to 24 % of it moved by over 1 m on eight seeds. So make this mend before anyone places anything by hand. How wide the blizzard ring is, is not decided.

My change is in `tools/level/ld_gen8/patch/valley_mend.diff`.

### Step 2: the massif

- Its middle lies 1700 m from the world's middle, at a bearing from the seed.
- Its shape is in [massif.md](massif.md). Its size on the ground is 1.5, on the back and the wings only.
- It goes in before the rivers cut, and is brought back to shape after the ice.
- The tower stands on its highest cell.

### Step 3: rivers, ice, lakes

As the game does it now, in this order: 40 cutting steps, river lines, the ice valleys, 3 blur passes, the massif's shape back, hollows on the massif filled, lakes deeper than 0.4 m.

### Step 4: home

Home must keep all the game's present rules (flat circle of 60 m, water near, a junction within 900 m), and these:

| Rule | Number | If no spot is found |
|---|---|---|
| Distance to the massif's middle | 2500 to 3500 m | Never eased |
| In front of the massif | At most 0.2 m aside for each m in front | Up to 0.9, by 0.2 |
| Sees the crown over the land between. The last 480 m before the top are left out: the massif's own ground there does not count as in the way | 300 m of it | Never eased |
| Sees the floor of the high pocket | 15 % of it | Never eased |
| Distance to the land's edge | 2000 m | Down to 900 m, by 250 m |
| Flat circle, height range | 5 m | Up to 17 m, by 2 m. Then level it, and blend over 90 m |

Ease them in this order: flatness, then the distance to the edge, then "in front". If still nothing fits, allow 8 m more to level. After that, take the next land. All 50 seeds found a home on the first land.

**After the levelling, fill every new hollow to where it spills.** Before I did, 19 of 50 homes had a dry hollow near them, up to 9.5 m deep. Now none has. Then check home's rules once more.

### Step 5: the walk field

The shortest walk from home to every cell, in metres along the ground.

- Each cell joins its 16 neighbours: 4 straight, 4 diagonal, 8 like a chess knight. A knight's step needs the two cells between to be walkable as well.
- First on foot (42°). Then on from there with bare hands (60°).
- Keep for each cell: the length, and "on foot", "hands" or "not reached".

### Step 6: the four tiers

| Tier | On foot, at least | Up, at least |
|---|---|---|
| 2 | 1500 m | 95 m |
| 3 | 3000 m | 191 m |
| 4 | 4500 m | 286 m |

- Both must hold. All other land is tier 1. A tier can only lie inside the one below it.
- The highest 50 ha round the tower, within 700 m of it, is always tier 4.
- **So that borders follow the land:** a border may leave the pure walk line by up to 300 m. Inside that belt it settles on ridge lines and valley lines. A line's strength is how far the ground lies above or below the mean of the 300 m round it.
- No border runs straight, or in one even curve, for 390 m. Push the middle of such a piece about 30 m aside, and look again.

### Step 7: the summit

Everything inside the foot of the cliff band is the summit, and is in no tier. The foot is 973 m over the lowest river gap. Look only within 520 m of the tower, and keep the piece joined to it.

### Step 8: the mother's wall and gate

- She stands in the high pocket. Its lower mouth runs from (u 150, w −690) to (u 20, w −1050) in the massif's axes.
- Try walls across the valley from that lower end, 0 to 260 m further down, every 10 m, at five angles: 0, ± 10° and ± 20° (0.17 and 0.35 rad).
- For each, find the valley's lowest point. Go out on both sides until the ground is 40 m higher. That is the wall's length.
- Take the shortest wall. But a gap under 200 m counts as 200 + 3 × (200 − gap), so a gorge is not picked.
- If no place has ground 40 m higher on both sides, try 35 m, then 30, down to 15.
- **The gate** is the lowest point of the wall, on its outer side, at the nearest cell he can walk to.

### Step 9: the eight boss places

**What each kind of land means.** From each cell, look 150, 250 and 350 m out in 16 directions. Use heights blurred over 5 cells.

| Place | Tier | Kind | How it is measured, in m | Least | More does not count over |
|---|---|---|---|---|---|
| The Cut | 1, on the way | Cut | Walls on two opposite sides at 250 m, minus the drop or rise along it | 50 | 110 |
| Still Lake | 1, off the way | Lake | Ice to the nearest shore. Ice is thicker than 0.4 m | 60 | 140 |
| Great Step | 2, on | Shelf | The lower of a wall behind and a drop in front at 350 m. Minus 6 per degree over 15° | 45 | 110 |
| Lone Hill | 2, off | Hill | Lower ground at 350 m, one direction may miss | 45 | 90 |
| Closed Bowl | 3, on | Bowl | Higher ground in 12 of 16 directions. Minus 4 per degree over 14° | 35 | 75 |
| Wind Gap | 3, off | Pass | High on two opposite sides, falling on the other two, at 350 m | 35 | 90 |
| White Table | 4, on | Table | Lower ground at 350 m in 10 of 16 directions. Minus 0.7 per m short of 90 m of gentle ground (18°) | 25 | 70 |
| Long Spur | 4, off | Spur | Lower at 350 m in 9 directions, joined on the opposite side | 50 | 130 |

**Candidates.** Take the best cell in each block of 10 × 10 cells. It must be on foot, and 60 % of the 520 m round it must be its own tier. Keep the best 260 of each place.

**Score.** 0.6 × the landform (0 at "least", 1 at "over") + 0.4 × the view (70 % of eyes or more = 1). Then take off the share he cannot walk, and 0.03 for each metre over 8 that the daughter's square climbs, up to 0.8.

**The ground of a place** grows out from its middle to 15 ha, inside 290 m. It takes the cells that fit the landform best and lie nearest, first.

**Each place must have:**

| Rule | Number |
|---|---|
| Walkable in one piece with its middle | 60 % (Long Spur 80 %) |
| Seen from 24 eyes, 500 m out, 1.7 m up. An eye counts when it sees 10 % of the ground | 25 % of the eyes |
| Its edge to the mother's gate | 300 m or more |
| A spot for its daughter | See step 10 |

**The set of eight must have:**

| Rule | Number |
|---|---|
| The Cut, on foot from home | 800 to 1400 m |
| Great Step | At least 1900 m and 1.5 × the last, at most 600 m more than that |
| Closed Bowl | At least 3200 m and 1.5 × the last, at most 1200 m more |
| White Table | At least 5000 m and 1.5 × the last, at most 2500 m more |
| The four off the way: from every walk to an "on the way" place, and from both ways to the summit | 1000 m or more |
| ...and their own walk | No shorter than their tier's "on the way" place |
| Two places of one tier | 1500 m apart |
| Any other two | 900 m apart |
| Round home, in six equal sectors | At most two in a sector, and five sectors or more used |

The best total score wins. I search the "on the way" four first and keep the 600 best chains. The Cut loses 1.5 points if it is not on the mountain's side of home. A short walk wins up to 0.25.

Then the four off the way are added to each chain:

- Only the best 120 candidates of each place are tried, after the ones too near a walk are taken out.
- Each loses 0.12 × its walk from home / 9000 m, and never more than 0.12.
- The place with the fewest candidates goes first. I keep the 150 best sets after each.

**If no set fits, ease one step at a time:**

| Try | Landform's least | Candidates | Eyes that see it | Long Spur walkable |
|---|---|---|---|---|
| 1 | 100 % | 260 | 25 % | 80 % |
| 2 | 85 % | 260 | 25 % | 80 % |
| 3 | 70 % | 260 | 25 % | 80 % |
| 4 | 70 % | 900 | 25 % | 80 % |
| 5 | 70 % | 900 | 18 % | 70 % |
| 6 | 70 % | 900 | 12 % | 60 % |

The distances to the gate and to home are never eased.

### Step 9b: the second and third of each type

The eight above are the first ones. Now add two more of each type, on the same candidates.

| Rule | Second and third |
|---|---|
| Landform | 100 % of the least where there is such ground, down to 40 % |
| Eyes that see it | 25 % wished, 12 % at least |
| Ground of its own tier in the 520 m round it | 40 % |
| Walkable | 60 %, Long Spur too |
| Place edge to the gate, daughter to the gate, daughter to home, river | As the first eight |
| Middle of one place to another | 900 m |
| **Daughter to daughter** | **1200 m.** If 24 do not fit, 1050 m, then 900 m |
| Walk from home | No shorter than their tier's "on the way" place |

- Not asked of them: 1000 m off the way, the six sectors, 1500 m inside a tier.
- If 24 still do not fit, their walk may be shorter than their tier's "on the way" place, but not shorter than the tier before's. That was needed on 5 of 50 seeds.
- I add them type by type and keep the best sets after each. On 1400 m and more an exact count finds a few more seeds than mine.
- The walks from home give the order: a, b, c, nearest first.

### Step 10: where each daughter stands

- **Her levelled 40 m never lie in a river's bed:** no cell within 25 m of her middle, each way, drains 25 ha or more. Her 80 m square may touch a river.

- On the flattest square of 80 m in her place.
- Its middle is on foot. At least 90 % of it is firm ground, not lake ice.
- Height range in the square: 8 m or less if there is one.
- Her middle is 600 m or more from the mother's gate. Add 0.71 × the square's side, so the whole square keeps out.
- Her middle is **900 m or more from home**, in a straight line.
- If her place has no such square, she may stand up to 200 m beside it, in the same tier. The Still Lake one stands on any shore.
- Lone Hill and Wind Gap never go beside. A flat step of 40 m is cut into the hill, at the middle height of the square.
- 80 m is kept free, 40 m is levelled.

### Step 11: the 15 sub-biomes

**Cut the land into areas** about 480 m wide: one point in each 480 m square, moved by the seed, and each cell joins its nearest point. Bend the ground first by noise, so no border is straight: 182 m at 480 m wave, 144 m at 185 m, 58 m at 80 m.

**Give each area a kind.** In a tier, sort the areas and cut the list by shares. The seed moves each share by up to 30 %.

| Tier | Areas | Sorted by | Kinds |
|---|---|---|---|
| 1 | Within 450 m of the land's edge | | Storm coast |
| 1 | 4.5 km or more on foot | Height against the mean 1 km round it | Far valleys, Far hills |
| 1 | The rest | The same | Valley floor, Open slopes, Low ridges |
| 2 | Within 2300 m of the tower | Slope | Mountain foot, Broken foot |
| 2 | The rest | Height against the mean | Upper valleys, High ridges |
| 3 | All | Slope | High basins, High walls |
| 4 | The highest against the mean | | Bare tops |
| 4 | The rest | Slope | High shelves, Black walls |

**Then mend, in this order:**

1. Patches under 5 ha join a neighbour.
2. Each kind must have 1 km² and one patch of 28 ha. If short, it takes whole areas from its own tier.
3. No patch over 64 ha where another kind can take a piece. Cut large pieces along ridge and valley lines first. This one is a wish: about 1.6 patches a seed stay larger. Storm coast is left out.
4. Do 2 again.
5. Push borders inside a tier that run straight for over 190 m about 28 m aside.
6. Look at the eight places again. If one broke a rule, ban that spot and go back to step 9. At most six rounds.

### Step 12: rail and masts

**Masts:** from the gate to each daughter, along the shortest walk over ground blurred by 5 cells. One mast of 30 m every 200 m.

**Rail:** from the gate to each daughter.

| What | Number |
|---|---|
| Search grid | 29.4 m, 16 directions |
| Turn at each step | To the next direction at most, about 27° |
| Steepest rail | Try 6 %, then 10, 15 and 25 % |
| Deepest cut or highest pylon | 25 m |
| Longest | 2.2 × (the mast line + 300 m) |
| Ends | Within 60 m of the daughter |
| Within 250 m of home | Costs 8 × as much |
| On a bed that is already there | Costs 0.4 × as much, so lines share track. That saves 36 % of the length on the middle seed |

- The rail's own height is a line through the ground's height that never breaks the grade. Put it midway between the highest and the lowest line that can.
- **If 25 % does not reach her, she gets the mast line only.** Do not draw a short rail.

### Step 13: the front

These are my study numbers. The layers of the front are open, so build this last.

- **Open kill ground** before the gate: 45 % of the way to home, at least 600 m and at most 900 m.
- **Three trenches** across the valley: the oldest 250 m from home, the newest at the end of the kill ground, one midway.
- The front reaches at most 450 m to each side of the valley's line, and 45 m up from it.

## 4. What must be true at the end

Each line can be a test. Run them on 50 seeds. "Mine" is what my 50 lands gave.

### The land

| No. | Test | Mine |
|---|---|---|
| 1 | The same seed gives the same land twice, and on two machines | Twice on one PC: yes. .NET against Unity's Mono on one PC: **fails, 3 of 3 seeds.** Two PCs: not tested |
| 2 | Every cell drains to a gap or the edge | All, after the mends. Only 17 of 1200 daughters' squares make a hollow, at most 1.9 m deep. The game's `AllDrain` cannot see such faults: it counts the outlet as drained, and runs on heights from before the levelling. Fill the finished land from its edge and compare |
| 3 | The tower's ground is over 1000 m up | 1024 to 1079 m |
| 4 | Home keeps every rule of step 4 | All, on the first land |
| 5 | Bare hands reach the tower | All |
| 6 | The land's edge never touches the grid's edge, and no coast runs straight along it | All. It keeps 196 m or more, and no coast is cut |

### Tiers and sub-biomes

| No. | Test | Mine |
|---|---|---|
| 7 | Tiers 1 to 4 are all there. Tier 4 is over 10 km² | 10.5 to 16.3 km² |
| 8 | No tier border is straight or evenly curved for 390 m | None left. Borders **inside** a tier still run straight for over 190 m on 41 seeds, the longest 347 m |
| 9 | All 15 sub-biomes have 1 km² and one patch of 28 ha | All. The least is 1.08 km², and a biggest patch of 34 ha |
| 10 | The summit is one piece | One piece, 4.4 to 8.2 ha |

### Places and daughters

| No. | Test | Mine |
|---|---|---|
| 11 | Exactly 24 places, six in each tier, three of each kind. **The split is open again, see [LD-TIER-SPLIT-1](../ld-tier-split-1/README.md)** | All |
| 12 | The four on the way: each walk is 1.5 × the last or more | All |
| 13 | The first four off-the-way places are 1000 m from all those walks | All, the nearest is 1101 m |
| 14 | First eight: same tier 1500 m apart, others 900 m. All places: 900 m | All, the nearest is 902 m |
| 14b | New daughters 1200 m from any other | 36 seeds. 1050 m on 8, 900 m on 6. The nearest pair of all is 749 m, both of the first eight |
| 15 | Walkable 60 %, the first Long Spur 80 % | All. The least is 60 %, and 80 % for the first Long Spur |
| 16 | Seen from 25 % of the eyes at 500 m | First eight: 2 of 400 miss, on seeds 9 and 20. The later ones: 55 of 800, the least 12.5 % |
| 17 | Place edge to the gate 300 m or more | All, the nearest is 306 m |
| 18 | Daughter to the gate 600 m or more | All, the nearest is 657 m |
| 19 | Daughter to home 900 m or more | All, the nearest is 900 m |
| 20 | Her 80 m square climbs 8 m or less, but for Lone Hill and Wind Gap | 117 of 900 miss, 57 of them Great Step. The worst is 33.6 m |
| 20b | No levelled 40 m in a river's bed | All |

### Lines and front

| No. | Test | Mine |
|---|---|---|
| 21 | Every daughter has a mast line | All 1200 |
| 22 | No rail is steeper than 25 %. No cut or pylon is over 25 m | All. The deepest or highest is 25.0 m |
| 23 | Every rail that is drawn reaches its daughter | All 1158. The other 42 daughters have no rail |
| 24 | Nothing of tiers 3 and 4 is cut off by the wall | All |

**Three of these are wishes, not walls:** 14b, 16 and 20. They miss on a few seeds. Let the test report the count, and fail only when the count grows. Do the same with the number of daughters that have only a mast line: 42 of 1200 here.

**Use two ways of counting.** Twice my rule and my check shared the same mistake, and only the Checker's own count found it. The tests should measure the finished map, not ask the rule.

## 5. What is expensive to compute

| Part | Why | What I measured |
|---|---|---|
| The land itself | 1.7 million cells, 6.5 times the game's 262,144. 40 rounds of water routing | C#, eight lands at once on one PC: 17 s the fastest, 23 s the middle one, 64 s the slowest. That was on the old, smaller grid of 1.5 million cells |
| Everything placed on it | Walk searches over the whole land, views, borders, up to six rounds | Python, nine lands at once on one PC: about 5 to 6 minutes a land for eight places and the sub-biomes, and about 1 more for rail, masts and front. With 24 it is slower, I did not time it cleanly |

**Dear, in rough order (my reading of the steps, not measured one by one):**

1. The rail. Its search holds every spot 16 times, once for each direction, and runs up to four times for each of 24 daughters.
2. Straightening borders. It looks at every pair of points along each border, up to 150 times.
3. The view of each candidate place: up to 260 spots × 8 kinds × 24 eyes, and up to 900 spots when eased.
4. The search for the set of eight.
5. The walk field. One full search on foot and one by hand. Cheap once, but some steps ask for it again.

**Advice:**

- Do it once, at a new game, behind a loading screen. Save the result: tier, sub-biome, places, daughters, lines. The save now keeps only the seed and the changes, so this would be new.
- Or make the lands ahead of time and ship a list of good ones. A shipped list also ends the "same on every machine" worry. The cost: fewer worlds. That is a choice for the Lead and the director.
- The land needs only one height per 9.8 m here. The finer ground is made near the player, as now.

## 6. What the game's present land lacks

Read on the newest coder branch, `survival/sleeper-1`, at commit 3c907c0f7. `main` does not hold these files. The land is in `ValleyNet.cs`, last changed 17 December.

| Needed | The game today |
|---|---|
| 12 km across | 5000 m square, 512 cells of 9.77 m. The player is stopped 5000 m from the start (`TerrainOne.cs`, `EdgeM`) |
| A round land with a snow and blizzard ring | A square with hills along its edge. One river outlet |
| One main valley from gap to gap | Rivers run to the one outlet |
| The massif | None by default. The code can add a bell-shaped mountain with shelves, up to three. None are set in the playable scene |
| Home in front of the massif, with a view of it | Home needs flat ground and water only. The rule "so far from a giant" is there |
| Levelling home's circle | None: a land without a flat spot is thrown away, up to 8 tries |
| A walk field over the whole land | None over the land. The swarm has a small one near the player (`SwarmRig.cs`) |
| Four tiers | None |
| These 15 sub-biomes | Eight other kinds, such as river, wet flats, ravine and spruce. They follow slope, water and shelter, on the near map only |
| The summit, eight places, mother, daughters, rail, masts, front | None. The Watcher takes the highest ground in its search circle |
| Far land that shows the massif from everywhere | The far land reaches 1000 m in the playable scene. The Watcher's scene builds its own coarse far land |
| A fine map of 12 km | The fine map is 2048 m wide, 4 m a cell, round the start. The whole 12 km at 4 m would be 9 million cells |

**What is already there and can stay:** the river cutting, the ice valleys, lakes, junctions, the river graph, the start search, the fixed coordinates, and the test that the same seed gives the same land.

**Coordinates:** the game counts from home. The far edge will be over 8 km away. There a float steps by about 1 mm, and by 0.5 mm at 5 km. That should be fine, but I did not test it.

## 7. A build order I would suggest

This is my pick, for the Lead to change.

1. Steps 1 to 4, with tests 1 to 6. This is a land he can walk, without any placement.
2. Steps 5 to 7, with tests 7 to 10.
3. Steps 8 to 10, with tests 11 to 20.
4. Steps 11 to 13, when the open answers are in.

**The first part is worth doing alone.** It answers the one thing no count can: whether this land is good to walk in.

## 8. The same land on every machine

Co-op and saved seeds need it. The game keeps this rule today. My tools do not.

### Test this first: two PCs and a built game

**Neither has ever been tested,** not for my land and not for the game's own. All I have is two runtimes on one PC. A built game may use IL2CPP, which is a third way to run the same code. So before any of the rest: make the same seed on two different PCs and in a built game, and compare the numbers. Begin with the game's own land, it is ready for it.

### What I measured

I ran the same C# code on .NET 8 and on the Mono inside Unity 6000.6.10f1, on one PC.

| Code | Seeds | Result |
|---|---|---|
| The game's `ValleyNet.cs` | 1 to 5 | The same, to the last digit |
| My 12 km version | 1 to 3 | Different. 600,000 to 930,000 of 1.5 million cells, up to 7.5 m |
| Mine with plain arithmetic in place of sine, cosine, arctangent and exponent | 1 to 3 | Still different, by exactly as much |

A tiny rounding difference early on grows, because 40 rounds of river cutting each build on the last. **The first cause to mend is the missing casts.** That is worked out, not tested: no run added them. Mono with `-O=float32` gave the same bytes as without, which neither proves nor rules it out. The mends of 26 December were not run on Mono.

### What breaks it in the land (steps 1 to 4, C#)

| What | Where in my code | Write instead |
|---|---|---|
| **Float steps without a cast.** The machine may keep more digits in between | The main valley's line and its nearest-point search. The massif's shape. The views of crown and pocket. The levelling of home's circle | The game's rule: `(float)` round every single + − × ÷ |
| `Math.Atan2`, `Cos`, `Sin` | The bearing of the massif, the two gaps, the massif's own axes | A direction as two numbers. Take two hashes, throw away points outside the circle, divide by the length. Turn it with + and × only. A table for the gaps' angles |
| `Math.Exp` | The land climbing inland | A curve with a divide: `max × d / (d + max / rise)`. It is a little different, so look at the coast again |
| `Math.Sqrt` | All over | Keep it, it is exact by the standard. Cast the result |

The sine, cosine, arctangent and exponent did no harm between these two runtimes on this PC. They come from the system's own library, so another system may differ.

### What breaks it in the placement (steps 5 to 13, Python)

I did not measure these. It is Python with numpy and scipy, and a coder writes it new anyway.

| What | Used for | Write instead |
|---|---|---|
| numpy's random numbers | The bends of borders, the shares, the points of the areas | The game's `Noise.Hash` and `Noise.Fbm`. The lands will look different from my pictures |
| Smooth resampling (`map_coordinates`, cubic) | Noise, views, sections | Plain straight-line sampling, cast at each step |
| Shortest ways (`dijkstra`) on decimal costs | Walks, rail, masts | Whole-number costs, and a tie goes to the lower cell number. The swarm's field in `SwarmRig.cs` already uses whole numbers |
| Blurs with a running sum | Slope, share of dry ground | Sums in whole numbers, such as centimetres |
| Distances to an edge | Margins, borders | Whole numbers: the squared distance in cells |
| Angles: slope 42° and 60°, sectors of sight | Walk field, views | Compare squares: rise² against 0.8107 × run² for 42°, and 3 × run² for 60°. Sectors from a fixed list of directions |
| Middle values and percent limits | Shares, limits | Sort whole numbers, with the cell number as the second key |
| Sorting and "the best" on decimals | The best spot, the best set of eight, the largest patch | Round the score to a whole number first. Every sort ends with the cell number as the last key |
| Walking through a set or dictionary | Neighbouring areas, borders | A list in a fixed order |
| Sums done by several threads | Library calls | One thread, or whole numbers only |

### In what order

1. The land first. Every later step reads its heights, so one wrong cell can move a daughter.
2. Then the walk field, tiers, places, sub-biomes, lines. Test each before the next one is built on it.

### The test

- Keep one number for each step: the game's `Fingerprint` does it for the heights. Add one for the tiers, one for the places, one for the lines.
- Run it on .NET, on Unity's Mono and in a built game, on two makes of processor. `tools/level/ld_gen8/two_runtimes.sh` shows the first two on one PC.
- In co-op, compare the numbers when a guest joins. If they differ, say so at once.

**The other way out:** the host makes the land and sends it, and the save keeps it. The heights alone are 7 MB before packing. Then the rule is not needed for co-op, but the same seed may still give two players different worlds. That is a choice for the Lead.
