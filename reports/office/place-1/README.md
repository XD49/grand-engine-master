# PLACE-1: one placement system for the whole game (a plan, nothing is built)

Office, 30 December. Ordered by home (mail `20261230-085419`), after the director's words: "find a way to search and put sleeper better" and "Show me the plan". This page changes no game file.

## For the director

**What is wrong today.** Each kind of thing finds its own place with its own code. The sleepers search the land round the crash while the screen is black. That search took up to 55 seconds; with today's speed-up it takes about 3. On the big land it can still fail: on seed 85 it found a place for only two of the three. Every new kind of thing would bring one more search like it.

**The plan in one line.** One system places everything, from one sheet, by rule and seed.

**How it works.**

- The land is cut into squares. The seed gives every square a few possible spots for each kind of thing, and every spot gets a rank number.
- A row of the sheet says what a kind needs: which biome, how flat, how far from water, how far from its own kind, and how many.
- A common thing, like a stick or a cover rock, is decided square by square, only near you, as you walk. Nothing is searched.
- A rare thing with a count, like the 24 foundries, is decided once for the whole world when the world is made. The best-ranked spots that fit win. The next ones wait on a reserve list.
- A sleeper that comes back takes the next spot on that reserve list.
- The first crash site stays the one special case. It is placed first, and everything else may ask where it is.
- Only two things are saved: the places of the rare things, and what you changed. All the rest is worked out again from the seed.

**What you will notice in play.**

- The three sleepers stand at other places than today.
- A sleeper then stands on a place that fits the rules. Today it stands on the best place of the ring: the flattest, nearest 400 m. That is a real change.
- The black start gets about 1.5 to 4.5 seconds shorter with the things the game has today (worked out from measured parts). It does not get under 20 seconds by this alone: most of what is left is the land itself, not the search.
- A new common kind no longer makes the start longer. Many new rare kinds (300 things of 12 kinds were tried) add about half a second at the most to the first start of a new world, once (measured on the office PC).
- The same seed gives the same world, on your PC and on a guest's.
- Sticks, logs, stones and the wreck stay where they are today.

**What other games do.** We read four. Minecraft does what this plan does for common things: one spot per square from the seed, no search. Valheim does a real search for its rare places, up to 100,000 tries each, once when the world is made. Factorio never searches: each square is worked out alone when you get near it. Terraria tries a set number of times and accepts fewer. This plan takes the square from Minecraft and Factorio, and the "once per world" list from Valheim, but with a few hundred spots to look at where Valheim has 100,000 tries.

**Three questions for you.**

1. **A kind has no fitting spot left** (say only 22 of 24 foundries fit). My pick: the rules marked "wish" in the sheet are dropped one by one, the rules marked "must" never, and if it is still short the world has fewer. A check over many seeds tells you before a player sees it. The other ways: always fewer, or always 24 even on bad ground.
2. **You tune the sheet while a save exists.** My pick: an old save keeps the places of its rare things, and only a new world gets the new sheet. The other way: old saves move their rare things, also ones the player has already found.
3. **A sleeper comes back.** My pick: at the next spot of the world's reserve list that is not near you and not near a used place, wherever that is. The other way: always the nearest free spot to you, which makes it easy to find.

**Spawn types (decided by you, 30 Dec: "six site type is right").** Six. Every thing gets one, in one column of the sheet.

| Type | What is in it | Comes back? |
|---|---|---|
| **A. Ground pickup** | Sticks, twigs, cobbles, reeds, grass tufts, bark, boughs | **Yes.** Same spot, 20 days after you took it, while you are away |
| **B. Worked resource** | Trees, log jams, big rocks, boulders | No. It stays until used up (trees: "at the end", your word of 18 Dec) |
| **C. Find** | Dead machines, crash debris, later boxes and loot | No. Once |
| **D. Thaw site** | From a small quiet one (your frozen soldier) up to the sleeper. Many per world | **Yes, all.** At a spare place of the same kind, after its days (yours to set) |
| **E. Landmark** | The first crash site; later foundries, other crash sites, the tower | No. Set once when the world is made |
| **F. Roaming enemy** | Swarm, patrols | Not placed. Made by its own rule, without end |

- **Just on the ground.** A is as simple as you asked: no causes, no new spots, and a cap per small area so no tree has 20 sticks under it.
- **A pickup can be tied to the ground.** A row already says where: which ground, how steep, how near water or a tree. New conditions wait until you take up the biomes.
- **Thaw sites are a ladder you fill in.** Each step is a row: its size, whether it draws the Watcher, how many per world, days until it is back. A small one needs only dry, even ground; the sleeper keeps today's full rules. The sheet has the columns; the steps and numbers are yours.
- **Not spawned at all:** what you made, laid or dropped (it stays for good), and what a machine drops when it dies.
- **To add a new thing, pick its type.** The type says when it is placed, what is saved and whether it returns. Then it gets its row of numbers.

**One question for you on this.**

4. **How many days until a taken stick or rock is back?** My pick: 20 game days (about 10 hours of play), one number for all of type A. Shorter makes sticks feel endless.

The rest of this page is for the coders.

---

## 1. How other games do it

Each claim has its source. **Read** = the page was fetched and read today. **Guessed** = from memory or inferred, not on a page we read. Iron Gate, Mojang and Re-Logic have no developer text on this that we found; for those the best sources are modding documents and wikis written from the game's code.

### Valheim

| Claim | Source | |
|---|---|---|
| The world is made once from the seed; locations are placed then | [Jötunn modding docs, Zones and Locations](https://valheim-modding.github.io/Jotunn/tutorials/zones.html) (modders reading the game's code, not Iron Gate) | read |
| For each kind it picks a random 64 m zone and checks it, up to 100,000 times, 200,000 for a "prioritized" kind | same | read |
| At most one location per zone | same | read |
| The checks: biome and biome edge or middle, least and most distance from the world's middle, height, forest or not, how uneven the ground is (10 points in the location's circle), distance from a similar location; up to 20 tries inside the zone to fit the ground | same | read |
| If the wanted number cannot be placed the game writes a warning; the world has fewer | same (the warning is read; "has fewer" follows from it) | read / guessed |
| The buildings are made only when a player comes near | same | read |
| The list of places is kept in the world file | not on a page we read | guessed |
| Placing locations is slow enough that a mod exists only to speed it up, and its worlds differ from the game's for the same seed | [World Gen Accelerator](https://thunderstore.io/c/valheim/p/warpalicious/World_Gen_Accelerator/) (a mod's own page; no times given) | read |

**Home's claim** ("places all locations once at world creation by cheap rules and saves positions, spawning when near"): right on once, and on spawning when near. **Wrong on "cheap rules"**: it is a search by random tries, up to 100,000 or 200,000 for each kind, and it is the slow part. "Saves positions" is likely but we could not read it anywhere.

### Minecraft

| Claim | Source | |
|---|---|---|
| Common structures ("random spread"): the world is cut into squares of `spacing` chunks; each square gets one try at a random spot inside it, kept `separation` away from the square's edge; a `salt` number keeps kinds apart | [Minecraft Wiki, Structure set](https://minecraft.wiki/w/Structure_set) (community); [Microsoft Learn, structure sets](https://learn.microsoft.com/en-us/minecraft/creator/reference/content/worldgenreference/examples/jigsawstructuresets) (official, Bedrock) | read |
| No search for a better spot: the try is taken or dropped | same two pages (neither names a search) | read |
| If the biome at the spot is wrong for the picked structure, another structure of the same set is picked | Minecraft Wiki, Structure set | read |
| A set can have a chance below 1, and a zone that keeps it away from another set (outposts 10 chunks from a village) | same | read |
| Villages: one try per 34 x 34 chunks, at least 8 apart | same | read |
| Rare with a count (strongholds, "concentric rings"): a fixed 128 in eight rings round the world's middle, 3, 6, 10, 15, 21, 28, 36 and 9 | [Minecraft Wiki, Stronghold](https://minecraft.wiki/w/Stronghold); Structure set | read |
| Each stronghold then looks for a liked biome within 112 blocks, in steps of 4; if none is found the first spot is used anyway | Minecraft Wiki, Structure set | read |
| The spot comes from the world seed | not said outright on the pages we read | guessed |
| Whether places are saved or worked out again each time | not on a page we read | guessed: not answered |

**Home's claim** ("one candidate per big square from the seed plus a biome check, no search"): right for common structures. Two things to add. A wrong biome does not leave the square empty at once: another structure of the set is tried. And the rare counted thing is done another way: a fixed number on rings, a small search near each, and the first spot kept when the search finds nothing.

### Factorio

| Claim | Source | |
|---|---|---|
| A piece of the map is made only when needed (a player or a radar comes near) | [Factorio Wiki, Map generator](https://wiki.factorio.com/Map_generator) (community) | read |
| Every thing has a chance and a richness worked out at each point from noise; there is no list of places and no search | [Friday Facts 258](https://factorio.com/blog/post/fff-258) (developers) | read |
| "The terrain generator can't know anything about what is already placed": a place depends on x and y alone | [Friday Facts 390](https://factorio.com/blog/post/fff-390) (developers) | read |
| An amount per region all the same ("spot noise"): the map is cut into regions; each makes random points, sorts them by how good they are, and takes points until the region's wanted amount is reached | Friday Facts 258 | read |
| The start is a special case with its own rules: only the four basic ores, always a lake, no enemies near | Friday Facts 258; Factorio Wiki, Map generator | read |
| Enemy bases grow with distance from the start; new ones appear later at a chunk scored from a list of candidates | [Factorio Wiki, Enemies](https://wiki.factorio.com/Enemies) (community) | read |
| Map making runs on many threads; one chunk fell from 18.35 ms to 2.83 ms in their rework | Friday Facts 390 | read |
| Made chunks are kept in the save | not on a page we read | guessed |

**Home's claim** ("makes the land square by square as explored"): right. What matters more for us: nothing in it ever asks what was placed elsewhere, and a count is still reached, region by region. That is the pattern section 2 uses for boxes.

### Terraria (our fourth)

| Claim | Source | |
|---|---|---|
| The whole world is made at creation in about 110 named passes, each started from the seed again | [Terraria Wiki, World generation](https://terraria.wiki.gg/wiki/World_generation) (community, written from the 1.4.4.9 code) | read |
| A counted thing: it tries to place 21, 32 or 42 hellforges by world size, and "the resulting number can be lower if some placement attempts fail" | same | read |
| The world is saved whole | not on the page | guessed |

Also read: Don't Starve drops a set piece that does not fit and starts the whole layout again, up to five times, when rooms have no space ([Don't Starve Wiki, World Generation](https://dontstarve.wiki.gg/wiki/World_Generation), community). No Man's Sky: we found no developer text on placement that we could read, so it is not used here.

### What we take from them

1. **A square and a spot from the seed, no search** (Minecraft, Factorio) for everything common.
2. **A count per region without a list** (Factorio's spot noise): candidates in a region, sorted, taken until the amount is reached.
3. **Rare things once per world** (Valheim, Minecraft's strongholds, Terraria), but from a short ranked list, not from 100,000 tries.
4. **Every one of them accepts "fewer" or "the first spot anyway"** when nothing fits. None of them guarantees a count on any land. That is question 1.
5. **The start is a special case in all of them.**

## 2. Our game today

Read from the code of `origin/office/fast-start-1 5e1e54dad` (the trunk plus the 12 km land and the speed-up). "Not read" means we name it from a comment or a log line and did not study its code.

| What | Who places it | By what rule | When | Cost |
|---|---|---|---|---|
| **Sticks, logs, stones, reeds and the rest of the items** | `Items/ItemPlacer.cs` (office) | 64 m cells; candidates from a hash of seed, cell and thing; a row per thing with sub-biome, steepest slope, near water or a tree; of two candidates too close the higher random rank stays | Near him, on a worker thread, as pages come in | Round the crash on the 12 km land 43 to 249 ms a cell on the mean, nearly all of it cobbles (step 0, section 4); 0.8 to 4.3 ms was measured 15 Dec on today's land (`reports/session-log/2026-12-15 Coder 2 - ITEMS-1 step 3.md`) |
| **Dead forest** | `Terrain/DeadForest.cs` (home) | 3.4 m cells, one tree at most per cell, from the seed; its middle is chosen once from the start place | Its place once at the start; trees as drawn | About 5.5 s of the black start (office mail 08:49); which part of it costs that is not read |
| **Cover rocks** | `CrashWatch/CrashWatchRocks.cs` (Coder 3) | Cells round the start; a spot per cell from the seed; refused if steep, bare by a noise field, not seen by the Watcher, cover already near, or near water; of two too close the higher rank stays, three rounds | Once, in the black | 6 s before, 0.8 s after the speed-up (measured, one run) |
| **The three sleepers** | `CrashWatch/CrashWatchSleepers.cs` (Coder 3) | Today's land: the Level Designer's list per seed, each place checked (36 rays to 25 m, nothing over 20 degrees) and moved up to 20 m. 12 km land: a search of spots on rings 300 to 600 m round the crash, every 5 degrees; dry, flat, seen by the Watcher, away from the others and in another direction; the flattest nearest 400 m with the easiest straight way wins | Once, in the black | Seed 2: 55.3 s before, 3.2 s after (measured, one run). 12 km land, seed 85: two places of three, "no place found" (`reports/world/land-12k-1/early_stop/sleepers.txt`, 30 Dec 01:00, commit 3bd57a433). Seed 1 failed the same way in the logs of 29 Dec; in the log of 30 Dec it has three, taken from the Level Designer's list, which seed 85 is not on. No log of fast-start-1 itself names the sleepers' count; that branch changed the search's speed, not its rule |
| **The start place and first crash site** | `Terrain/Land12k.cs` `StartM` (home), `CrashWatch/CrashWatchRig.cs` | The river net's own level start circle for the seed; the wreck's pieces and its fires at the layout's fixed places | Once | Crash layout 1 to 4 s (office mail 08:49); not read |
| **Trees near a sleeper, dead trees round the hull** | `CrashWatchSleepers.cs`, `CrashWatchRig.cs` | The land's own trees within a distance become real ones; by rule and seed round the hull | When the fine ground is there | Not measured |
| **Ammo cases** | `CrashWatch/CrashWatchPatrol.cs` | The Level Designer's five places at the crash | Once | Small; not measured |
| **Machines of the first night** | `CrashWatch/CrashWatchPatrol.cs` | They walk in on the Level Designer's route A; that is behaviour, not a place | In play | - |
| **Water** | The land itself (`Terrain/`, the river net) | River, pond and oxbows are part of the land's shape from the seed | With the land | Valley map 3 s (office mail 08:49) |
| **The Watcher's far land** | `Terrain/FarLand.cs` | Drawn coarse from the same land | Once | About 3 s (office mail 08:49) |

**What already works the target's way and stays.**

- **The items placer is the target for common things.** It has cells, candidates from the seed, a row per thing, rank against rank for spacing, a worker thread, and it runs only near him. We do not invent a second one: step 5 lifts its core out so other kinds can use it, and the items must come out the same to the last id.
- **The dead forest** is the same idea with its own small cell and is part of the land. It stays.
- **Water** is the land. It stays.
- **The first crash site** with its pieces, fires and five ammo cases is the one special case. It stays.
- **The patrol's route** is behaviour. It stays.

**What moves onto the one system.**

- **Sleepers**: first, and alone (step 1).
- **Cover rocks**: the rule is already "cell, spot, rank"; only its sight test reaches far. They move when the sleepers are proven, with the same places as the proof.
- **Trees near a sleeper**: they follow the sleeper's place and stay as they are.
- **Later kinds** as their content comes: boxes by biome, daughter foundries, other crash sites, loot on cliffs, bases and outposts. None of these is in the game yet; we invent none of their numbers.

## 3. The design

Home's proposal holds: cells, candidates from the seed, a rule table, cheap rules first and the exact check on the winner, work near the player, the result saved. Three points need changing or adding.

- **"Worked out only near the player" cannot hold for a thing with a count for the whole world.** Which 24 spots win depends on all the spots of the land. So there are three scopes, not one (3.2).
- **"The result saved" should mean two small things, not everything.** Common things are worked out again from the seed each time, as the items are today (3.6).
- **Rules that ask about other things need an order.** A row may only ask about kinds above it in the sheet (3.4).

### 3.1 One mechanism

Everything is placed by the same four steps:

1. **Candidates.** A scope (below) gets K spots for a kind from a hash of seed, kind and scope. Each spot gets a rank from the same hash.
2. **Cheap rules.** Each candidate is tested by the row's rules that read the land at the spot.
3. **Choice.** Candidates that pass are taken in rank order until the row's count is reached. One within the row's spacing of a taken one is skipped.
4. **Exact check.** Only a taken one gets the dear test on the real ground (today's 36 rays, the straight way, the sight line). If it fails, the next in rank takes its turn.

No step asks what was loaded first, where the player walked, or the time. The same seed and the same sheet give the same places.

### 3.2 Three scopes

| Scope | For | Size | Worked out | Saved |
|---|---|---|---|---|
| **Cell** | Common things: items, cover rocks, loot on cliffs | 64 m (the items' cell) | Near him, on worker threads, as the pages come | No |
| **District** | A range per place: "2 to 5 boxes here, by biome" | About 600 m, the size of a sub-biome | When he comes within one district of it, on worker threads | No |
| **World** | A count for the world: 24 foundries (3 of each of 8 types), sleepers, the other crash sites, later bases | The whole 12 km land | Once when a world is made (3.3) | Yes |

The district is Factorio's region: its count comes from the seed and the row's range for the biome, and its candidates are ranked.

**A district's rule must end at its neighbours.** "Take in rank order and skip what is near a taken one" does not: whether a neighbour's spot is taken depends on that neighbour's neighbours, and so on, and the result would depend on which district was worked out first. So a district works in two steps that each read a fixed reach:

1. **Chosen.** Of its own candidates that pass the musts, the first n in rank order are chosen, n being the district's count. Spacing is not asked here. A district's chosen set depends on that district alone.
2. **Kept.** A chosen spot is kept unless a chosen spot of higher rank lies within `apart_m`, in its own district or in one of the eight round it. The higher one counts whether or not it is kept itself.

So one district reads its own candidates and its eight neighbours' chosen sets, never more, and comes out the same in any order. `apart_m` may not be larger than a district.

**What it costs in boxes.** A spot that loses is not replaced, and a spot can lose to one that lost itself. With the stand-in rows of 3.8 that is about 6 boxes in 100 in tier 1 (2 chosen a district, 80 m apart) and about 9 in 100 in tier 4 (one in two districts, 200 m apart). These are estimates: the chosen spots per km2 times the circle of `apart_m`, halved for rank. The many-seeds check prints the real count, and a count that comes out low is mended in the row's range.

A cell is the same with "count" replaced by "all that pass". This is what `ItemPlacer` does today.

### 3.3 The world scope: rare things with a count

This is the hard part. A cell cannot know whether it holds one of 24.

**The world's list.** When a world is made, each world-scope row gets candidates over the whole land: a few per district, each with a rank. The cheap rules run on all of them. Then the choice of 3.1 runs once per row, in the sheet's order. For "3 of each of 8 types" each type is its own count of 3; a type's rules say where it may stand.

**The size of it.** The 12 km land is about 109 km2 (a circle of 5.9 km). At 600 m that is about 300 districts. With 4 candidates a district, a row looks at about 1,200 spots, where Valheim makes up to 100,000 tries. These figures are the design's; the cost is in section 4.

**The exact check, and what waits for what.** A winner that fails the exact check is replaced by the next in rank. That swap can change later picks of the same row, and the picks of every row, district and cell below that asks about it ("300 m from any sleeper"). So nothing may be built on a list that can still change:

- **A new world: the whole world's list is made final behind the black.** All rows, cheap rules, choice and exact checks, on many threads, before the first picture. With the game's kinds of today that is the first sleepers' row alone: it stops at the third that fits. With hundreds of rare things later it is about half a second, once per world (section 4).
- **A loaded save: the list is read from the save.** It is final at once and nothing is checked again.
- **A guest: it gets the host's final list.** Until it has arrived the guest makes no cell or district whose row asks about a world row. Rows that ask about none (the items, the boxes of 3.8) do not wait.
- **A row added by a game update to an old save** is made final at that load, behind the load's black, and asks only about rows above it. The old rows keep their saved places (question 2).
- **So the player cannot get there first.** No walking speed matters, because no cell that asks is made before the list is final. This is the rule that keeps 3.1's promise: the world does not depend on timing.
- **A sleeper that comes back in play** is the one change after that. Things already standing are not worked out again: the place is checked at that moment, by the host, against what stands there (a cover rock within the sleeper's free ground, a thing the player built), and the next reserve place is taken if it fails. It is play, and it is saved.

Section 4 says what the first point costs. Step 0 measured half a second on one thread on the office PC, so no wait when a world is made is needed. His own PC is still to be measured.

**The reserve list.** It serves every thaw site, not only the sleepers (3.9). The candidates that passed the cheap rules but were not taken stay on the list in rank order. A sleeper that comes back takes the next one that is not near the player and not near a used place (question 3). Which one was taken is a change by play, and is saved.

**No fitting spot.** A row's rules are marked **must** or **wish** in the sheet.

- A **must** is never dropped: dry, on the land, not steeper than the thing can stand on, not inside another thing, and for a sleeper seen by the Watcher (today's code refuses a place it does not see: its beat could not bring the raid).
- A **wish** is dropped in the order written when the count is not reached: "an easy straight way", "in another direction than the others", "the narrow ring before the wide one".
- If the count is still not reached, the world has fewer, and the log says which row and how many.
- **A check over many seeds** (a batch run, as the gate has them) lists for seeds 1 to N how many of each row were placed and which wish was dropped. The sheet is tuned on that list before a player meets the gap.

Today's sleeper search shows the need: on the 12 km land every rule but the straight way is a must, and on seed 85 the third sleeper found no place in the log of 30 Dec 01:00 (it does on the land of step 0).

**The first crash site is the one special case.** It is placed before everything, by today's rule. Other crash sites are an ordinary world-scope row with a count and their own rules ("cold" is a column of the row). No code may ask for "the" crash site; a rule asks for "the nearest crash site" or "the first one" by name.

### 3.4 Which rule can live in a cell

| Rule | Reads | Lives in |
|---|---|---|
| Biome, sub-biome, height tier | The land at the spot | Cell |
| Slope, flat within 25 m, a cliff near | The land within a short reach | Cell |
| Distance to water, to a tree | The land within a short reach | Cell |
| Distance from the start or the first crash site | A point known from the seed | Cell (the point is fixed before any cell is made) |
| Spacing from its own kind, up to a cell's size | The neighbours' candidates, which are pure | Cell, with its 8 neighbours (the items do this) |
| A count for a district, a range per biome | The district's candidates | District |
| "Far from each other", hundreds of metres | All winners of the row | World |
| "In another direction than the others" (the sleepers' rule) | All winners of the row, and the crash site | World |
| A count for the world | All candidates of the row | World |
| Seen by the Watcher | The Watcher's eye and all the land between | World for rare things. For cover rocks: a sight map on a coarse grid made once round each crash site (today's code makes one at 15 m), which the cells then read |
| The straight way from the crash | All the land between | World, and only as a wish on a winner: today it only ranks |
| Not near the player now (a sleeper coming back) | Play | Neither: decided at that moment by the host, and saved |

**The order.** The sheet is read top to bottom: the first crash site, then the Watcher's eye and its sight map, then the world rows, then districts and cells. A row may ask only about rows above it. So "300 m from any sleeper" in the cover rocks' row is allowed, and a circle of rows asking about each other cannot be written.

### 3.5 The sheet

One table, `Tables/places.csv`, read by the sheet reader that exists (SHEET-READER-1). One row per kind and biome. The columns, as a first cut:

- `kind`, `scope` (cell, district, world), `biome` or tier, `sub` (sub-biomes allowed)
- `count_min`, `count_max` (district and world; for a cell, a density)
- `tries`: how many candidate spots the seed gives the row in its scope
- `apart_m` (from its own kind), `apart_from` and its metres (from kinds above it)
- `must_*`: steepest slope, reach of the flat test, least distance to water, least and most distance from the start or the nearest crash site, seen by the Watcher
- `wish_*` in the order they are dropped: the straight way, the direction from the others, the liked distance
- `spawn`: the spawn type, A to F (3.9); for A and D `back_days`, for A `cap_per_area`, for D `step` and `draws_watcher`
- `after` (a sleeper coming back: how far from the player at least)
- `list`: for a thing with contents, which list of `drop_lists.csv` fills it

Section 3.8 shows real rows.

The items keep `items.csv` until step 5; no row of today's sheets changes. Whether the two sheets become one is a later choice and nothing the player sees.

### 3.6 Ids, and what is saved

This is where KEPT-1 comes in (`office/kept-1 a4f4640c2`, design `reports/office/kept-changes-1/KEPT-CHANGES-DESIGN.md`).

- **Every placed thing gets a grown id**: a hash of its layer, its kind, the 0.25 m cell it was born in, and its rank among equal things there. The seed makes the place, the place makes the id. The items have this today, in shadow.
- **A common thing (cell and district scope) is not saved.** It is worked out again from the seed. Only a change is saved, as a row in the one store: "this id is gone" when he took it, with the time he took it. A type A thing (3.9) lies at its spot again when the row is older than `back_days`; the row is then dropped. A row and its thing find each other within 5 cm, so a later land update that moves a thing a hair does not bring it back.
- **A world-scope thing is saved once**: its row holds the id, the kind and the settled place. This is the only part of placement that is saved, and it is small (section 4). It makes the second start free of the world's list, and it keeps an old save's rare things where they are when the sheet is tuned (question 2).
- **A sleeper that came back** is two rows: the old place is gone, the reserve place now stands. This needs one new state on a row ("stands though the seed alone would not put it there"); the store has room for it.
- **What came back** (3.9) is not saved: it is the seed's thing again, with no row.
- **What the player made or laid** has a made id (KEPT-2, on `office/kept-2`, in shadow).

### 3.7 Co-op

The host decides. The world's list is made on the host and sent as its saved rows (a few hundred). Cells and districts are worked out on each PC from the seed and the sheet; a hash per cell tells a guest that it got the same as the host, and the host's list wins where it differs. Not built in any step below; the design only keeps it possible.

### 3.8 Two examples worked through

The rows below are in the sheet's own form. A dash means the column is not used by that row.

#### The first three sleepers

Every number in this row is today's, from `CrashWatch/CrashWatchSettings.cs`. Only `tries` is new.

```
kind,          scope, where, count_min, count_max, tries, apart_m, must_slope_deg, must_flat_m, must_water_m, must_from,   from_min_m, from_max_m, must_seen, wish_1,  wish_2,  list
sleeper_first, world, any,   3,         3,         256,   150,     20,             25,          25,           first_crash, 300,        600,        watcher,   way_25,  turn_60, -
```

How he would read it: three of them; 300 to 600 m from the first crash; 150 m from each other; nothing steeper than 20 degrees within 25 m; no water within 25 m; the Watcher must see the place. Two wishes: a straight way from the crash no steeper than 25 degrees, and 60 degrees apart as seen from the crash. `way_25` is dropped first.

What happens for one seed:

1. The first crash site is known (the special case). The Watcher's eye is known from it.
2. The seed gives 256 spots in the ring of 300 to 600 m, each with a rank. Today's search looks at 1,152 fixed spots on the same ring.
3. The spots are taken in rank order. Each gets the cheap rules first: on the land, dry at the spot, the slope at the spot.
4. One that passes gets the exact check: the 36 rays to 25 m, water within 25 m, the Watcher's sight line. Then the wishes: the straight way, and the 60 degrees from those already taken.
5. One that passes all is taken. One within 150 m of a taken one is skipped.
6. **The work stops when three are taken.** The rest of the 256 are never checked; those that passed the cheap rules stay as the reserve list.
7. If the 256 run out before three are taken, the row starts again without `way_25`, then without `turn_60`. If it is still short, the world has fewer and the log says so.

**What differs from today, for the sleepers' owner.** Today's search checks every spot and takes the best: the flattest, nearest 400 m, with the easiest way. This row takes the first in rank order that fits. A sleeper then stands on a fitting place, not on the best place of the ring. That is what makes the cost small, and it is the same rule for a kind with a hundred places. If "nearest 400 m" matters, it is written as a narrower ring (350 to 450 m) with the wide ring as the fallback, which the must and wish columns can say. Step 0 counted 15 to 100 exact checks for the three sleepers on nine seeds (section 4).

"Many sleepers per world, not easy to find" is a second row, `sleeper`, with `where` and a count for the whole land and no ring round the crash. Its numbers are the director's; none are invented here.

#### Boxes by biome

The director's decisions: each biome has its own range, there is no special first box, nothing is placed by hand. We read "biome" as the land's four far-and-high tiers (`Terrain/LandTiers.cs`), and "range" as how many boxes lie in one district of about 600 m. **Every number below is an office stand-in to show the row; the real ones are his.**

```
kind, scope,    where, count_min, count_max, tries, apart_m, must_slope_deg, must_flat_m, must_water_m, must_from, from_min_m, from_max_m, must_seen, wish_1, wish_2, list
box,  district, tier1, 1,         3,         8,     80,      25,             2,           4,            -,         -,          -,          -,         -,      -,      box_tier1
box,  district, tier2, 1,         2,         8,     120,     25,             2,           4,            -,         -,          -,          -,         -,      -,      box_tier2
box,  district, tier3, 0,         2,         8,     150,     30,             2,           4,            -,         -,          -,          -,         -,      -,      box_tier3
box,  district, tier4, 0,         1,         8,     200,     30,             2,           4,            -,         -,          -,          -,         -,      -,      box_tier4
```

How he would tune it: to make the high land poorer he lowers `count_max` of `tier4`; to spread the boxes he raises `apart_m`; to change what is in them he changes the list's rows in `drops.csv`. A sub-biome can get its own row (`where` = `tier1 wet`) when he wants one to differ.

What happens for one district:

1. The district asks which tiers lie in it, from its 8 candidate spots per row: a spot belongs to the row of the tier it stands on.
2. For each row the seed draws a count inside the range. A district that lies half in a tier gets about half the count; the seed settles the fraction, so two halves do not both round up.
3. The row's spots that stand on its tier get the musts: dry, 4 m from water, no steeper than the row says, 2 m of even ground, not on a tree.
4. Of those that pass, the first in rank order are **chosen**, as many as the count. If fewer pass, fewer are chosen. Nothing is searched further.
5. A chosen spot is **kept** unless a chosen spot of higher rank lies within `apart_m`, in this district or in one of the eight round it (3.2). The neighbours' chosen sets come from the neighbours alone, so the order the districts are worked out in does not matter.
6. The box itself is made when its 64 m cell comes in near him, as an item is.

The box next to the start comes out of the same row as every other. No rule in the row names the start.

**How many that gives, on seed 1** (the tiers' sizes are measured: 56.7, 26.7, 15.9 and 13.2 km2, `reports/world/land-12k-1/tiers/tiers_gate.txt`). A district is 0.36 km2. With the stand-in ranges: tier 1 about 157 districts x 2 = 315 boxes, tier 2 about 74 x 1.5 = 111, tier 3 about 44 x 1 = 44, tier 4 about 37 x 0.5 = 18. About 490 in the world if every district finds its spots, less about 6 to 9 in 100 lost to the spacing rule of 3.2: about 450 (estimate). The many-seeds check prints this count per tier and seed, so he tunes on real figures.

**What a box needs that a sleeper does not.**

- **A range per biome and a count per district.** The sleeper has one count for the world.
- **Contents.** The `list` column names a list of `drop_lists.csv` (LOOT-1's tables). What is in a box comes from a hash of the box's id, so the same seed gives the same contents and a guest sees what the host sees.
- **A state that is saved.** A box is not saved by its place; it is worked out again from the seed. What is saved is one row in the KEPT store when he opens it: "opened", and what he left inside if he did not take all. A sleeper's place is saved, a box's is not.
- **No far rule.** No sight line, no straight way, no direction, no ring round the crash. So a box never needs the world's list and never waits for it.
- **No exact check of 36 rays.** Its footprint is small: 2 m of even ground is read with the cheap rules.
- **No reserve list.** A box does not come back.
- **It is made with its cell**, on the items' stream. A sleeper is made by its own code when the swarm can be made.

**What a sleeper needs that a box does not:** the world's list, the Watcher's sight, room for the raid (the cover rocks keep 28 m off it), trees turned real near it, and a reserve place to come back at.

### 3.9 Spawn types (30 Dec; replaces "things that come back")

The director's words and home's six types: `origin/inbox msgs/20261230-125241-…` and `…-125716-home-to-office-order.md`. The six types are decided (director, 30 Dec: "six site type is right"); the mushroom was only a suggestion and is left out. Causes, new spots, rounds and folding are withdrawn.

One sheet column, `spawn`, values A to F. READ = seen in the code (`Items/` on `office/kept-2`, the rest on trunk `db621ca97`).

| Type | Worked out | Saved | Comes back |
|---|---|---|---|
| A. Ground pickup | Near him, as he walks (cell scope), with a cap per small area | A "taken" row with its time, only while it is gone | Same spot, `back_days` after it was taken, when its square is next made |
| B. Worked resource | Near him, as he walks | A "used up" row, kept | No |
| C. Find | Near him (common) or once per world (rare) | A "taken" or "opened" row, kept | No |
| D. Thaw site | Once when the world is made, each step of the ladder its own row | Its place, its state, the time it was thawed | Yes: at the next reserve spot of its row, `back_days` after |
| E. Landmark | Once when the world is made (3.3) | Its place, once | No |
| F. Roaming enemy | When its behaviour rule fires | Nothing by this system | Made anew by its rule |

#### A: the rule, picked

| | Same spot after N days | The square counts as fresh after N days |
|---|---|---|
| What it needs | The taken row's own time, saved today (`AsOf`, `Kept/KeptSave.cs`) | One time per square (first take, or last?): a new row or a scan |
| What he sees | Things return one by one, each N days after he took it | All return at once; one late take shifts the rest |

**Pick: the same spot, one number, `back_days` = 20** (a game day is 30 minutes of play, READ `FireScene/Settings/NightDaySettings.asset`).
- **When:** a square's things are worked out when he comes near it (3.2). A taken row older than `back_days` is dropped then, and the thing lies there again. So it returns only while he is away, or behind a load's black. No camera test.
- **A spot that no longer fits stays empty:** its tree was felled, or something he made lies within 2 m.
- **The cap** (`cap_per_area`) is applied when the seed lays the square, so coming back never exceeds it.
- **Save:** 63 bytes per taken thing, gone when it returns. 500 taken are about 31 KB.

#### A: conditions of the ground

**What a row can ask today** (READ `Items/ItemRules.cs:12-25, 35-48`; tested in `Items/ItemPlacer.cs:194-229`):
- which sub-biome (`subs`): Burned, River, Wet, Spruce, Open, Side, Ravine;
- steepest slope (`maxSlopeDeg`);
- its place, one of ten: gravel bar, water line, outside of a bend, near still water, under a tree, on a tree, the tree itself, wind-blown knoll, far from shelter, open flat;
- the tree's kind: live spruce, burnt dead, dead snag;
- distance to its own kind (`spacingM`), group size (`patch`), and for open pieces distance to a tree.

No new condition is proposed here. What his biomes of 31 Dec would need is in 3.10.

#### D: thaw sites

His ruling: the sleeper is the top of a ladder of thaw sites; small ones come first, may draw no Watcher, and all come back. The ladder is his. The sheet makes room, one row per step:

| Column | Small one (his frozen soldier) | Sleeper |
|---|---|---|
| `step` (size) | his | his |
| `draws_watcher` | no (his words: "might not") | yes |
| Place rules | Light: dry, on the land, slope, 2 m of even ground, not on a tree, distance to its own kind. All cheap, no exact check | Today's full ones: 36 rays, seen by the Watcher, room for the raid, the straight way (3.8) |
| `count` per world | his | his (three round the first crash today) |
| `back_days` | his | his |
| `list` (what it gives) | his | his |

**The reserve list, widened to every thaw site.**
- **It is not searched and not stored.** A row's candidates and ranks come from the seed (3.3). The winners stand; the rest that passed the cheap rules are the reserve, in rank order. The world's list already runs the cheap rules on all of them at creation, so the reserve costs nothing more.
- **Coming back:** `back_days` after a site was thawed, the next reserve spot stands that is not near a player, not near a used place and not on something he built. A sleeper-size site gets its exact check at that moment, on a worker: a few ms a spot when asked cheaply, and 4 to 10 spots pass for one that fits (section 4). A small one gets none.
- **Why not a search when needed:** it would give another answer on another PC or after a load, and the seed's list is already there.
- **Saved:** per site one row of about 60 bytes (place, state, time thawed, which rank it took). 300 sites are about 20 KB. The reserve is not saved.
- **Cost at world creation:** one ladder step is one row of about 1,200 spots. Twelve such rows with 25 places each took 0.4 to 0.5 s on one thread (section 4), so six steps cost about 0.25 s. A step with the sleeper's full rules costs more: the first sleepers' row took 0.02 to 0.16 s for three places. The cost grows with the number of steps, not of sites.
- **If the reserve runs out** the site waits. The seed check of 3.3 lists how many reserve spots each row has.

Not built today: nothing brings a sleeper back (READ `CrashWatch/CrashWatchSleepers.cs:11`).

#### Every thing of today, one type each

The item rows are READ from `Items/ItemTable.cs`.

| Thing | Type | Note |
|---|---|---|
| Cobble (gravel bar; on 12 km also tree feet, slope breaks, open ground) | A | Rocks of a break group are A like the rest; the cap stops heaps |
| Dead twigs, reed heads, grass tufts, charred bark, spruce boughs | A | Bark and boughs sit on a tree: felled tree, no return |
| Forest sticks and logs lying on the ground [forest branch] | A | Today nothing brings them back (home read `Camp/ForestLitter.cs`) |
| Edge rock (struck for flakes) | B | NOT READ: whether it wears out |
| Log jam; dead trees, live trees, stumps, snags | B | Trees: 16 Dec no, 18 Dec "at the end trees have to grow back too". B now, his to move |
| Lone boulder; the sleepers' cover rocks | B | Never used up today |
| Dead machine (`machine` row) | C | His to move to D if it becomes something to thaw |
| Crash debris, wreck pieces, the wreck's fires | C | Made with their crash site; a burnt-out fire does not return |
| The first three sleepers | D | The top step |
| The first crash site | E | The one special case: placed first (3.3) |
| Swarm bodies | F | READ: they come from a sleeper (`Swarm/SwarmSleeper.cs`). NOT READ: home's "every night" |
| The first night's patrol | F | READ `CrashWatch/CrashWatchPatrol.cs:13-21`: walks in on a fixed route a while after he takes the axe, on the first night only. So "every night" is not built |
| The five ammo cases at the first crash | C | Fixed places today (same file) |

**Fits none: not spawned.**
- **What he made, laid or dropped** (a stick or log he put down, a wall, a fire): never cleaned up, never returned. It has a made id (KEPT-2).
- **Salvage a machine drops** (`Tables/drops.csv`, `drop_lists.csv`): made by the death, then a loose thing like a dropped stick. Sheet value: `drop`.
- **Ponds and rivers:** land, not things.
- **No meat exists** in today's tables (READ `Tables/things.csv`).

**Tuning and co-op.** A new `back_days` applies at once to old saves, since only the time is saved. The host's clock and store decide.

**Withdrawn with this:** the 16 Dec idea that twigs appear with the wind where trees stand. If he still wants it, it is a later rule on top of A.

### 3.10 The director's biomes of 31 Dec: what the rules cannot ask yet

He decided on 31 Dec that the biomes follow the land, with six special places laid over them as a second layer and the machines' mark as a third (`origin/main`: `reports/shared-memory/biomes-talk-12-30.md`, `progression-by-biome-lessons.md`; maps and rules in `reports/level/biome-geo-1` and `biome-layers-1`). They are studies in the Level Designer's tools, not in the game. **Nothing here is built or ordered.** This only says whether the rows of 3.5 could carry it.

**What fits as it is.** The game already has one call that says which biome a point is in (`Terrain/LandBiome.cs`). When that call answers with the new biomes, a row that wants one writes its name in `where`. A new kind is then one row, no code. In the boxes' example `tier1` to `tier4` become biome names. The tiers stay as the strength layer, so a row must be able to ask for both.

**What is missing.** Each is a condition or a column to write once. After that every kind can use it in its row.

| Missing | Who needs it | What it takes |
|---|---|---|
| **The new biomes in the game's land** | every row with a biome | Not the placer's work: the land's owner makes the map, `LandBiome` answers from it. It needs three facts the game's land does not hold today: shelter towards the wind, height over the mean of 1 km round, distance to the land's edge |
| **A second layer in the row**: `special`, beside `where` and the tier | things found only on an iron ridge, or only where burning ground lies in the forest | One column, and a second map with one answer a point |
| **More of them farther out**: a share or count for each ring of distance, with height counted as distance (100 m up = 1 km, the Level Designer's guess) | the special places' approved gradient; anything that should thicken outward | One distance, "how far out", worked out from the start, and counts by ring. Today a row has one count and a nearest and farthest distance; five rows, one a ring, would do it badly |
| **At most so far from** another kind | what must lie at a daughter, a nest or a battleground (the third layer) | `apart_from` only keeps things away. It needs its opposite, `near_to` with metres |
| **The state of the thing beside it** (running, crippled, dead) | the machines' mark | A word on the kind above it. Open: the third layer's content is still being talked about |
| **Size of the ground it lies on**: ice of 3 ha or more, the largest piece of a biome | clear ice lakes, the start | The size of the patch a point is in, kept with the map |
| **Seen from home**, not only seen by the Watcher | lightning crown, "seen from home from the first night" | `must_seen` takes the name of the place that looks |

**One thing the placer should not do: the special places themselves.** They are areas of 10 to 120 ha that grow over the land and share it out by percent. The placer puts things at points. The areas belong with the land's biome map; the placer then reads them like any biome. Coal lying open, hollows and ridges are rules of that map too, not columns here.

**One clash for the director.** He chose for this plan: a kind that finds no place gets fewer, never a forced one. He also wants progression as a ladder of key items, each teaching one thing in its biome, and a least amount of every biome on every seed. A key item that a seed leaves out would stop the ladder. Fewer is right for foundries and boxes; for a key item it is not. **Question: may a row be marked "key", so that a world without it is not accepted?** What then happens (its wishes and its metres give way first, or the seed is refused when the world is made) is a second choice. A check over many seeds would show how often it matters.

**Smaller points.** The start moves by 0.6 to 2.5 km in the study. Rows measure from the crash site, so they follow it. The open snowfield as the place where machines gather is type F, not placed; only what they guard or leave behind would be a row.

**The steps do not change.** Step 1 is the sleepers, which ask for none of this. The columns `special`, `near_to` and the rings come with the first real row that needs them (step 6).

## 4. Numbers

**Measured in step 0**, 31 Dec, on the 12 km land, on `office/fast-start-1` `8a898375d` with `office/forest-rocks-1` `0625a2034`. Office PC: i7-13700, 24 threads, 63 GB. No other Unity project ran (the "1" in the files is the check's own helper). Seeds 1, 2 and 19 were measured alone; seeds 4, 7, 21, 40, 85 and 91 afterwards, when other sessions may have started work. An earlier round gave the same within about a tenth, except single values of a few ms. No refused sheet, no exception. All lines: `step0_office.txt` and `step0_office_more_seeds.txt` in this folder.

| What | Seed 1 | Seed 2 | Seed 19 | The page's estimate before |
|---|---|---|---|---|
| One reading of a point: height, slope, sub-biome, tier, water within 25 m | 1.4, 4.2, 1.2, 0.0, 10.8 µs | 1.2, 3.3, 1.1, 0.0, 10.5 | 1.1, 3.3, 0.9, 0.0, 9.0 | 290 to 600 µs |
| A rare row's cheap rules at a spot, stopped at the first that fails | 14 µs | 14 | 13 | 600 µs |
| One exact check as today's code asks it, mean / middle / most | 25 / 4.5 / 240 ms | 132 / 38 / 569 | 47 / 6.5 / 591 | at most 16 ms |
| Of that, the straight way, mean | 21 ms | 125 | 43 | not known |
| The straight way asked from the heights alone, mean | 0.18 ms | 0.21 | 0.21 | |
| Today's sleepers, on all threads | 1.1 s | 4.0 | 2.5 | 3.2 on seed 2 |
| Today's cover rocks, on all threads | 0.5 s | 0.7 | 0.7 | about 0.8 |
| The crash's layout | 1.3 s | 3.3 | 3.9 | 1 to 4 |
| The land itself | 14.6 s | 14.0 | 14.3 | |
| The dead forest's middle | 0.5 s | 0.9 | 0.2 | 5.5 for the forest |
| Spots that pass every must of the sleepers | 1 in 4.1 | 1 in 7.3 | 1 in 9.5 | 1 in 4, a guess |
| The new sleepers' row on ONE thread, today's questions | 0.21 s | 6.5 | 0.95 | 0.2 |
| The same, asked cheaply | 0.12 s | 0.16 | 0.09 | |
| The world's list, 12 rows of 25, one thread | 0.42 s | 0.46 | 0.40 | about 9, and 19 for the exact checks |
| The same on all threads | 0.11 s | 0.14 | 0.11 | 1 to 2 |
| A cell of items round the crash, mean / middle / most | 68 / 56 / 259 ms | 116 / 54 / 1428 | 107 / 57 / 2374 | 0.8 to 4.3 |
| Of that, cobbles alone, mean | 67 ms | 111 | 105 | |

The world's list was tried with stand-in rules: 12 rows, 25 places each, dry, not steep, the 36 rays as the exact check. It had no sight line and no straight way. All 300 were placed on all nine seeds, with 519 to 592 exact checks on one thread, so under two a winner. One thread and all threads gave the same places.

**What this leaves of the black start, second start, today's kinds** (worked out, not measured: today's figure less the sleepers and the cover rocks, plus the new row on one thread):

| | Seed 1 | Seed 2 | Seed 19 |
|---|---|---|---|
| Today with the speed-up (office mail, 30 Dec) | 19.7 s | 25.1 s | 25.5 s |
| With the placement system | about 18.2 s | about 20.6 s | about 22.4 s |

**Still estimates:** memory under 1 MB; about 20 KB in the save for 300 things; no placement work on the main thread (target under 0.5 ms a frame).

### Where the plan must change

1. **The cheap questions are part of step 1.** Today's code asks for the exact distance to water every 50 m along the straight way. That is what costs 21 to 125 ms a spot on the mean. Asked from the heights alone, the yes or no was the same on all 2,304 spots of nine seeds. Water asked as "is any within 25 m" was the same on all but 3 of 2,304. Without this, seed 2 would take 6.5 s on one thread, longer than today. With it, no seed took more than 0.16 s.
2. **The 3 spots that differ must be read before step 1 is called equal** (one each on seeds 4, 7 and 91). Until then the water question is not proven to be the same rule.
3. **A row has to be able to pass more spots than it has.** The sleepers needed 15 to 100 exact checks for three places, not 12. The world's rows needed under two each.
4. **The wish for a straight way is nearly always dropped.** It held on 2 of 9 seeds (21 and 91). The sleepers' owner and the director should know: on this land "an easy way there" is seldom to be had together with the musts. All nine seeds got three sleepers, also seed 85.
5. **No waiting screen for the world's list is needed**, even on one thread (3.3).
6. **Many threads help less than thought:** 3.3 to 4.5 times, not 17. Nothing in the plan rests on it any more.
7. **Step 5 must not copy the items' cost.** A cell round the crash takes 43 to 249 ms on the mean and up to 2.8 s at the worst (seed 85), nearly all of it cobbles. It runs on a worker thread, not in the picture. The likely cause is that a cobble on a gravel bar asks for the exact distance to water at every spot; this was read in the code, not proven. It can be mended alone, in the items' own file, before step 5.

### Found on the way, for others

- **Today's sleepers' search could get most of this without the new system:** the straight way is worked out in `CrashWatchSleepers.Way`, and only its water count needs the dear question. That is Coder 3's file; the places would have to be proven the same.
- **Seed 91: the crash's layout takes 153 s and finds no place.** It did so in both rounds (183 s the first time).
- **Seeds 21, 85 and 91 take 22 to 24 s for the land**, where the others take 14.

### The director's own PC: not measured yet

The script that measured it is no longer in the repository: the laptop's antivirus blocks it as a false alarm, and git then cannot switch folders. The office PC's results stay beside this page (`step0_office.txt`). On the office PC it took five and a half minutes once the project was imported. Two rows decide: the world's list on one thread (over about 3 s would bring back the question of a waiting screen), and the sleepers' row asked cheaply.

## 5. What changes for the player

- **The three sleepers stand elsewhere** than today, on both lands. On today's land they come from the Level Designer's list; under the system they come from the rule, as they already do on the 12 km land.
- **Three sleepers on every seed tried**, under today's search and under the new row (nine seeds). Seed 85 found two in the log of 30 Dec, and finds three now.
- **Cover rocks**: the same places if the proof of step 4 holds; else they change and the step says so before it is switched on.
- **Items**: nothing. Step 5 is refused if one id differs.
- **The black start**: about 1.5 to 4.5 s shorter (section 4).
- **A sleeper stands on a place that fits, not on the best place of its ring** (3.8).
- **The first start of a new world, later**: when the game has many rare kinds, up to about half a second more behind the black, once per world (section 4). Nothing is worked out after the black lifts.
- **An old save**: keeps what it has. With every switch off the game is today's game.
- **Later**: boxes, foundries and other crash sites appear by their rows when their content exists. That is new content, not this plan.

## 6. The steps

Each step is its own branch and its own switch, OFF. Off is today's game to the byte, proven each time by the same check as KEPT-1 (off: nothing made, nothing saved).

**Step 0. Measure (no switch, no game change). Done on the office PC, 31 Dec; the director's PC is left.** A batch check times, on seeds 1, 2 and 19 on the 12 km land: one point reading, one exact check, one cell of items, and each of today's placers. It replaces the estimates of section 4. A day.

**Step 1. Sleepers alone, in shadow. Switch `place.shadow`.** New folder `Place/` (office): the candidates, the ranks, the choice, the must and wish rules, the world scope, and `Tables/places.csv` with one row, the first three sleepers, carrying today's numbers. With the switch on the system works out the three places and writes them to the log beside today's. Today's sleepers still stand where today's code puts them. No line in another owner's file.

- **How old and new are compared:** a batch check over seeds 1 to 40 on both lands lists, per seed and sleeper: the old place and the new, and for each the steepness, the water distance, whether the Watcher sees it, the straight way, the distance from the crash and from the others. It counts the seeds where the old finds fewer than three and where the new does, and which wish was dropped. The same seed run twice, and with the candidates worked out in another order, must give the same places to the last digit.
- **What proves it:** every new place passes every must of today's rule; no seed has fewer sleepers than today; the time is under today's.

**Step 2. Sleepers for real. Switch `place.sleepers`.** `CrashWatchSleepers.Place()` keeps its shape (seed, places to avoid) and asks the system when the switch is on. This is **one line in Coder 3's file**, sent to him first. The director plays it; the places differ, as he was told.

**Step 3. The world's list is saved, and a sleeper can come back. Switch `place.saved`.** The world-scope rows go into the KEPT store, with the reserve list and the new row state. Needs `kept.store`. Coming back itself is the Enemy side's to build; this step gives it the one call.

**Step 4. Cover rocks. Switch `place.rocks`.** The rocks' rule becomes a cell-scope row. Proof: the same rocks at the same places as today on seeds 1, 2, 4, 19, 40, 91, as FAST-START-1 was proven. If they cannot be the same, the step stops and says so.

**Step 5. The items' core becomes the system's cell scope. Switch `place.items`.** The code moves; the items do not. Proof: KEPT-1's land check, every grown id of seeds 1 to 8 the same.

**Step 6. District scope, with the first real row that needs it** (boxes by biome), when the director's numbers for it exist.

**Step 7 and on.** Foundries, other crash sites, loot on cliffs, bases: a row each when the content exists. Co-op: the host sends its list.

**Lines needed in other owners' files, in all steps:** step 2, one line in `CrashWatch/CrashWatchSleepers.cs`; step 4, one in `CrashWatch/CrashWatchRocks.cs`; `Tables/places.csv` is new. Nothing in `Terrain/`, `One/` or `Core/`: the system only reads the land through calls that exist (`Height`, `Info`, `Sub`, `SlopeDeg`, `Water`).

## 7. Weak points and what is not known

- **Section 4 is measured on the office PC only.** The director's PC was not measured.
- **Why the dead forest costs 5.5 s was not read.** If it is a search for its middle, it could become a row; we did not check.
- **The exact check on far land** uses the same land calls as near land. We did not test them at 5 km from the start.
- **The world's list was measured with stand-in rules.** Real rows with a sight line or a long way to check cost more.
- **Large things that shape the ground** (a base that flattens its site) must be known before the ground near them is made. The world's list is early enough for that, but the land's stamps (`Terrain/LandStamps.cs`) were not read closely.
- **A sheet tuned in the middle of a save** moves common things; their taken ones are found again within 5 cm or counted as "no longer grows". That is today's behaviour of the items too.
- **Valheim's saved positions, Minecraft's and Factorio's saves** are guessed, as marked.
- **The numbers of candidates** (4 a district, 600 m, the `tries` of the example rows) are the design's first values, not tuned.
- **"Biome" for the boxes was read as the four tiers.** Since 31 Dec it means the land's own biomes (3.10); the boxes' rows then name those. "Range" is read as boxes per 600 m district. If the director means another thing by either, the row's `where` and `scope` change, not the system.
- **The boxes' numbers in 3.8 are stand-ins.**
- **Spawn types (3.9):** not read: whether an edge rock wears out, when swarm bodies are made beyond "from a sleeper", and the forest's litter code. `back_days` = 20 is a guess. The thaw ladder's rows are empty: his.
- **Type A at the same spot** means a stick lies again exactly where he took it. He asked for that; at a camp it can read as a dispenser.

## 8. Step 1, built (31 Dec)

The sheet `Tables/places.csv`, its chooser and the switch `place.shadow` (OFF, in `SWITCHES.md`). With the switch on, the game writes the sheet's places in its log beside today's sleepers. Nothing is placed by the sheet yet.

**Proven**

- **OFF is as today:** a real start on the 12 km land with its forest, seed 1, off and on: the three sleepers stand in the same places, no error, no refused sheet. Off, no object is made.
- **The sheet's rules hold:** seeds 1 to 40 on both lands ([check_office.txt](check_office.txt)). Every place was judged again with today's own questions, and came out the same the second time.
- 31 unit tests are green.

| Seeds 1 to 40 | 12 km land | today's land |
|---|---|---|
| Sleepers' places now | 119 | 76 |
| By the sheet | 120 | 112 |
| Seeds with fewer than now | 0 | 4 (15, 22, 28, 39) |
| All wishes kept | 5 seeds | 7 seeds |
| Straight way dropped | 26 seeds | 13 seeds |
| Straight way and direction dropped | 9 seeds | 20 seeds |
| Search now, mean (all threads) | 1,381 ms | 171 ms |
| By the sheet, mean (one thread) | 115 ms | 81 ms |

- **The 4 seeds with fewer:** 38 of the 76 places of today's land cannot be seen by the Watcher. The row says "seen", so the sheet refuses them. Step 2 should switch the sleepers over on the 12 km land only.
- **One row for a new kind** still holds while its conditions are in the sheet. A new condition is one column and its code.
- **`key`:** how many of a kind must exist, 0 when empty. Too few is red in the check; the game refuses no world.

**The two calls for others**

- `Places.Ask()` once at the start, then wait for `Places.Ready`.
- `Places.Of(row)`: the row's places, in order.
- `Places.NextSpare(row, him, notNearM, used, out spot)`: the next free place not near him. The caller saves the numbers in `used`.

**Water that the land's question overlooks (home's code, not changed)**

- `Info(x, z, reach)` and `WaterWithin` find some water only when asked further than that water lies. Seed 5, spot 66: water at 2.7 m is not found by a question to 27 m and is found by one to 29 m.
- Today's sleeper search asks to 29 m and keeps 25 m. It overlooks water inside that on 20 of 7,168 spots ([check_water.txt](check_water.txt)). The sheet asks the same way and gave the same answer on every spot.
- None of the 427 places chosen in the 40-seed check was such a spot.
- The likely cause, read and not proven: the river part of the search is skipped when the nearest river line is further than the asked reach.

**Not proven**

- The switch in a real start was tried on seed 1 only, and not on today's land.
- The Watcher's eye in the check over seeds is a stand-in; the game's own eye was used in the real start.
- The director's PC was not measured.

**For the director:** nothing to see. The sheet only writes in the log.

## 9. Step 2, built (31 Dec): the forest's rows

Six rows for the dead forest in `Tables/places.csv`, all marked **stand-in**. Nothing stands on them until another system's switch asks. No places are worked out without the forest. Measured on `survival/forest-geo-1` `c4352071d`.

**Proven**

- 46 unit tests are green, with one or more for each of the five things the thaw sites build on.
- **Off is as today:** two real starts on the forest land, seed 1, `place.shadow` off and on: no error, no refused sheet. Those ran before `c4352071d` was merged; one more start with it off, after the merge, had no error either.
- **40 forest seeds** ([check_forest.txt](check_forest.txt)): all have everything they want, after the two changes below (before them: 38). All lists of a world take about 0.24 s, on one thread, seed 1.

| Row | Wanted | Must exist | Least on a seed | Short of the must |
|---|---|---|---|---|
| Older crash site | 5 | 3 | 5 | none |
| Ritual place | 1 | 1 | 1 | none (seed 3 outside the forest) |
| Small dead machine | 2 | 2 | 2 | none (seed 5: one outside the forest) |
| Frozen soldier | 6 | 4 | 6 | none |
| Frozen crate | 4 | 3 | 4 | none |
| Berry bush | 13 | 0 | 13 | none |

**What refused the spots, before the two changes.** The middle seed, out of 4,096 spots for each row:

| Row | Not in the forest | Too near another kind | At water | Too steep | Good |
|---|---|---|---|---|---|
| Older crash site | 3,434 | 13 | 17 | 552 | 100 |
| Ritual place | 3,388 | 118 | 7 | 522 | 37 |
| Small dead machine | 3,552 | 155 | 5 | 338 | 23 |
| Frozen soldier | 2,422 | 62 | 58 | 666 | 905 |
| Frozen crate | 2,634 | 345 | 41 | 728 | 424 |

Each column is a middle value of its own, so a line does not add up to 4,096.

- **The forest's edge refuses the most, not the slope.** The ring round the crash is mostly outside the forest.
- **Seed 16 (ritual place):** 127 spots are left before the slope. None passes, by my measure or by the Level Designer's.
- **Seed 5 (machine):** 176 are left before the slope. By either measure the good ones lie so close together that only one machine fits, at 500 m apart.

**The slope, measured two ways.** The Level Designer takes the slope between neighbour cells of the land's net and its mean over 40 m. The sheet takes the steepest single 1 m step inside `slope_reach_m`. At the same degrees the sheet is stricter over a wide reach.

Seeds of 40 where fewer fit than wanted:

| Row | The sheet's way | The Level Designer's way |
|---|---|---|
| Older crash site (1,024 spots) | 7 | **0** |
| Ritual place | 1 (seed 16) | 2 (seeds 3, 16) |
| Small dead machine | 1 (seed 5) | 3 (seeds 5, 20, 32) |
| Frozen soldier, frozen crate | 0 | 0 |

**Change 1, built: the older crash site is measured the Level Designer's way.** `slope_mean_m` 40 at the same 18 degrees, and 4,096 spots. The other rows stay as they were. All 40 seeds now have 5 sites.

- His way does not see a single bank. The steepest 1 m step within 12 m of a site, over all 200 sites: 18 degrees in the middle, 37 at most (seed 40), 5 sites over 30. On seed 1 the worst is 29.
- No site was passed over for that. The column `step_deg` does it when a limit is wanted; it is empty now.
- All sites have moved, and with them most places of the rows below, which keep their distance from the sites. The first sleepers stand where they stood, on all 40 seeds.

**Change 2, built: when the forest has no room, the search goes on outside it.** The column `beyond_m` says which rows may, and how far from the wreck: the ritual place and the machine, 2,000 m. **The 2,000 m is a stand-in**; no sheet has such a number.

- It asks the land's cells he can reach on foot, nearest to the wreck first; equally near ones go by cell number, so every PC picks the same. Slope, water and distances are asked as in the forest.
- It runs only when the forest gave fewer than wanted, and the log says how far it went.

| Seed | Row | From the wreck | From the forest, about |
|---|---|---|---|
| 3 | Ritual place | 700 m | 200 m |
| 5 | Small dead machine, one of two | 900 m | 80 m |

No seed is short within 2,000 m. Seed 16 found its ritual place in the forest again, because the crash sites moved; seed 3 lost its own the same way.

**Spare places, for what comes back elsewhere (counted before the two changes).** Coder 3 asks for about three times the wanted number. Counted as moves: the oldest is emptied and lies again at the next place in the list, before the list starts from its top again.

| Row | Moves asked | Middle seed | Seeds with fewer | Seeds with none |
|---|---|---|---|---|
| Frozen soldier | 18 | 61 | 3 | 1 (seed 26) |
| Frozen crate | 12 | 40 | 5 | 1 (seed 26) |
| Small dead machine | 6 | 9 | **16** | **4** (5, 17, 20, 32) |

- The Level Designer's slope changes little here: 3, 6 and 14 seeds with fewer.
- More spots help the soldier and the crate: with 4,096 instead of 1,024, one seed each has fewer. The machine already asks 4,096.
- He was not counted in this. When he stands near, fewer places are free.

**Rules for whoever adds a row**

- A new kind with conditions the sheet already has is one row, no code. That held for all six.
- `slope_reach_m` 6 m for the ritual place and the machine is my number.
- Loot boxes are not here: they stay with `box_biomes.csv` and its own code, at the director's rate.
- `Places.Next` never offers a place again that it passed over because he was near, until the caller starts from 0.
- Every column must be in the sheet's first line; its cells may be empty.
- Another `tries` in the sheet changes the list's order, so a saved "from" no longer fits.

**The black start, seed 1, office PC (26.8 s).** From the Watcher's peak line to the sleepers' line: 0.48 s. The sleepers' own search is 0.42 s of it, on all threads; the sheet's check lines and the rest of the frame are 0.06 s. The sheet's search for the same sleepers took 0.10 s on average over the 40 seeds, on one thread. The first sleepers do not use the sheet yet.

**Not proven**

- The counts are not the director's; the rows are not approved.
- Real starts were on seed 1 only. The laptop and the director's PC were not measured.
- No look at the places by eye.

## 11. Sticks and kindling come back, built (31 Dec): `forest.litter_back`, OFF

(Section 10, the bushes, is on `office/place-3-bushes`.)

A stick or a kindling he took from under a dead tree lies there again after 20 game days (`forest.litter_back_days`), at its own place. It is laid when he comes there from more than 34 m off, never while he stands by it. A piece that only rolled or was moved less than 10 m and still lies there is the same piece: no second one is laid. The save keeps what he took and when, and which piece of wood is which one of a tree's.

**Mended after Coder 4's review (31 Dec).** After a load a tree's notes wait until he comes near it. The next save did not write the waiting ones, so after save, load, save, load the wood was laid twice. Now they are written too. A waiting note goes on the page it came from, not on the page of the tree's cell: every note came with a page, so whenever that page is written, in a save or when the ground's window moves on, its notes go with it and none can fall between two pages.

**The lines touched, for the review** (against `c4352071d`)

- `Camp/ForestLitter.cs`: +48. One block after `LitterField field;`, and in `Work` the call after the new-ground line, the "took it" branch, and two tests where a piece is laid. Each of them asks `Back` (the switch) first.
- `Camp/ForestWood.cs`: 1 line, `litter?.Drop()` in `OnDestroy`.
- `Camp/CampSheetRows.cs`: +3 lines (the switch and the days). `GE.Survival.Camp.asmdef`: +`GE.Survival.Place`.
- `Place/TakenThings.cs`: `TakenAt`, the same line as on `office/place-3-bushes`.

**Proven** (`check_litter.txt`, one real start on seed 1 with the switch on and one with it off, no graphics)

- On: a taken piece is not there after 19 days. After 20 days it does not appear while he stands there; away and back, it lies 0.00 m from its place.
- On: the save from before he took it has it lying there, the save from after has not. The same number of pieces lies within 12 m before and after each load (113 and 113, 112 and 112).
- Off: the list is not used and what he took does not come back, as today.
- On, the reviewer's case: he stands 32 m from the tree; save, load, save, load; then he walks up to it. 112 pieces lie within 12 m, as before the saves (without the mend it was 137). The taken piece is still away and comes back after 20 days.
- Unit tests of Place and Items: 98 of 98. Both starts: 0 errors, no refused sheet.

**Not from this switch: wood that comes twice after a load.** In both starts more sticks and twigs lie within 12 m once he has walked away and back after the loads: 17 more with the switch on (four loads), 11 more with it off (two loads). They are laid by `FireScene/Night/Deadfall.cs`, which keeps 22 of them under each of the 46 dead trees it looks after (12 of them stand by the hull). The run with the switch off shows it: after the loads each tree near him calls 0 pieces its own while 22 lie there, and is owed 6; on the walk away 6 more are laid under each of two trees. Two causes, both in today's game:

- `Deadfall.Tree.Lying` holds the pieces themselves. A load makes every piece anew, so none is known again and the tree counts as bare. It then fills up to its cap a second time.
- `NightScene.cs:59` takes the clock's step round the day. A load sets the clock a little back, and that counts as nearly a whole day: 3 pieces for each tree at each load.

Nothing was mended here.

**Not proven, not covered**

- "Off equals `c4352071d`" rests on reading the lines and on the off run above. The two commits were not compared piece by piece in two starts.
- A save made without the switch does not say which piece is which. Loaded with the switch on, pieces that lay near him at the save could lie double once. Not tested.
- The other loose wood (`Items/WoodScatter`, outside the forest's trees) does not come back.
- Seed 1 only; frame time not measured.

**One row, no code?** Yes: this adds no kind of place. It uses the forest's own rows and one number.

## 12. Hand rocks come back, built (31 Dec): `forest.rocks_back`, OFF

A hand rock he picked up from the ground lies there again after 20 game days (`forest.rocks_back_days`), at its own place. Its name goes off the taken list, and the game lays it the next time it makes that 64 m square of ground. So it comes back after he has been 260 to 450 m away (by the direction he went) or after a load, never while he stands by it. Every hand rock the land lays counts, in the forest and outside it.

**The lines touched, for the review** (on `office/items-taken-1` `d763d98c5`)

- `Items/ItemsKeep.cs`: +40, -4. One block after `Remember`, one call in it, one in `HookKeep`, and two in `OnPageOut` (a page whose rocks are all back loses its old list). Each asks `Back` (the switch) first.
- `GE.Survival.Items.asmdef`: +`GE.Survival.One`, +`GE.Survival.Place`.
- `Camp/CampSheetRows.cs`: +3 lines (the switch and the days).

**Proven** (`check_rocks.txt`, three real starts on seed 1, no graphics: on, on with `kept.store`, off)

- On: not there after 19 days. After 20 days nothing appears while he stands there; away and back, it lies 0.00 m from its place, and again after one more trip and after a save and a load. Taken a second time, it stays away again.
- On: the save from before he took it has it lying there, the save from after has not; the rocks within 60 m are 111 and 110, as at the save.
- With `kept.store` on as well, the store and the list agree at every step (0 differences).
- Off: the list of times is not used and the rock does not come back, as today.
- Unit tests of Place, Items and Kept: 111 of 111. All starts: 0 errors, no refused sheet.

**Not proven, not covered**

- "Off equals `d763d98c5`" rests on reading the lines and on the off run.
- A save made without the switch: the days of a rock already taken start when it is first loaded with it. Written so, not tested.
- Seed 1 only; frame time not measured. The list is looked through every 2 seconds.

**One row, no code?** Not here. Only the hand rock comes back. The other things of the same list (reeds, twigs, bark, grass) stay taken; to let one of them come back is a small change in the code.

**Rocks and bushes after two saves and loads (31 Dec)** (`check_twice.txt`, one start on seed 1 with `forest.rocks_back`, `item.berry_bush` and `land.biomes_by_land` on)

He takes a rock and picks a bush, goes 225 m from the rock and 150 m from the bush, then save, load, save, load, and back to both. The rock is still away (110 of 111 rocks lie within 60 m), the bush is still bare with 19.99 of its 20 days left, and 2 things are on the list. The litter's fault is not there: both lists are written whole into every save.

The same from 600 m away (`check_twice_600.txt`, the same seed and switches, a longer limit): the ground's window has left both places, he saves, loads, saves, loads and walks back. The rock is still away (110 of 111 rocks within 60 m), the bush is still bare, and 2 things are on the list again (0 while he is far off: they are kept with the ground that was put away). No error in the log and no refused sheet. **One line of the check is red and the fault is the check's:** it allowed 0.3 days between the picking and the way back, and the bush had counted 0.32 (19.68 of 20 days left). By the game's clock he picked at about 1,285 s and was back at about 67 s of the next day; a day is 1,800 s, so 582 s went by, which is 0.32 days. Something held him on the way out for about 8 of those minutes.

## 10. Step 3, built (31 Dec): the berry bushes stand by the sheet

Switch `item.berry_bush`, OFF, and it needs `land.biomes_by_land`. The bush, its berries and the picking are Coder 6's; this step only says where a bush stands and saves what he picked. The branch therefore also holds Coder 6's work.

**Proven**

- 89 unit tests are green (Place and Items).
- One real start, seed 1 on the forest land ([check_bushes.txt](check_bushes.txt)), no error, no refused sheet:
  - 13 bushes by the sheet; the nearest is 155 m from where he wakes. He finds none at the wreck.
  - Picked: bare, 20 days left. Just short of 20 days: bare. Just past: berries again.
  - A save from before the picking gives a full bush. A save from 3 days after it gives a bare one with 17 days left.
  - He goes 180 m away and comes back: still bare.
- Off, the object that stands the bushes is not made. That was read in the code; this branch had no real start with the switch off.

**Not proven**

- Seed 1 only. The game's days were moved on by the check, not played.
- Frame cost was not measured. A bush has a body only within `place.bush_near_m` (120 m).
- The count of 13 and the spacing of 150 m are stand-ins.

**One row for a new kind:** another kind of bush is a row in `bushes.csv` and a row with the same name in `places.csv`, no code.

**For the director:** a bush by day in the forest, with the two switches on. The look is a grey stand-in.
