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
- The black start gets about 1 to 4 seconds shorter with the things the game has today (estimate). It does not get under 20 seconds by this alone: most of what is left is the land itself, not the search.
- A new common kind no longer makes the start longer. Many new rare kinds add a second or two to the first start of a new world, once (estimate).
- The same seed gives the same world, on your PC and on a guest's.
- Sticks, logs, stones and the wreck stay where they are today.

**What other games do.** We read four. Minecraft does what this plan does for common things: one spot per square from the seed, no search. Valheim does a real search for its rare places, up to 100,000 tries each, once when the world is made. Factorio never searches: each square is worked out alone when you get near it. Terraria tries a set number of times and accepts fewer. This plan takes the square from Minecraft and Factorio, and the "once per world" list from Valheim, but with a few hundred spots to look at where Valheim has 100,000 tries.

**Three questions for you.**

1. **A kind has no fitting spot left** (say only 22 of 24 foundries fit). My pick: the rules marked "wish" in the sheet are dropped one by one, the rules marked "must" never, and if it is still short the world has fewer. A check over many seeds tells you before a player sees it. The other ways: always fewer, or always 24 even on bad ground.
2. **You tune the sheet while a save exists.** My pick: an old save keeps the places of its rare things, and only a new world gets the new sheet. The other way: old saves move their rare things, also ones the player has already found.
3. **A sleeper comes back.** My pick: at the next spot of the world's reserve list that is not near you and not near a used place, wherever that is. The other way: always the nearest free spot to you, which makes it easy to find.

**Things that come back (added 30 Dec, your question: "How does this placement work with the respawn rules for stuffs that randomly spawn on the ground? Where does the stick and rock fit into that?").**

- **A taken stick or rock comes back somewhere else.** It returns at another of its square's possible spots, so nothing reads as a dispenser. It comes back only while you are far away and not looking, or the screen is black, so nothing pops up in front of you.
- **Sticks** come back only where dead trees still stand, faster in wind. That is real: wind breaks dead branches off. If you fell the trees round your hut, the sticks there stop coming, so a home slowly pushes you outward.
- **Rocks** come back only where something real could bring them, at the speed of a game:
  - at the foot of a steep break, where frost splits stones off (real);
  - at a tree's foot, where frost pushes buried stones up (real, but in nature it takes years);
  - on a river's gravel at the thaw (real; waits until we have a thaw).
  - On flat open ground no rock comes back.
- **Never comes back:** boxes, the rare things (the sleepers keep their own reserve list), anything you built, and the trees, for now.
- **An example (guesses):** you strip every stick within 60 m of your hut and live there 30 days.
  - About 490 sticks lie in that circle in thick forest. They are all back by about day 21.
  - A small fire fed on sticks might burn about 300 in those 30 days.
  - Even without coming back, the circle alone would last about 49 nights. So coming back matters for long worlds and for building, not the first weeks.
- **The save:** taking a thing already saves the time it was taken, so coming back adds nothing per thing. 500 taken things are about 31 KB, 5,000 about 310 KB.

**Two questions for you on coming back.**

4. **How long until a stick comes back?** My pick: 20 game days (about 10 hours of play). A home ground slowly fills again, but a camp you just cleared stays cleared for a good while. The other way: 3 days, which makes sticks feel endless.
5. **When a square's spots are all used, may it get new spots?** My pick: yes, a fresh set from the seed, so a long world never runs dry. The other way: it comes back only at spots it had before, so a heavily used square ends up empty.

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
| **Sticks, logs, stones, reeds and the rest of the items** | `Items/ItemPlacer.cs` (office) | 64 m cells; candidates from a hash of seed, cell and thing; a row per thing with sub-biome, steepest slope, near water or a tree; of two candidates too close the higher random rank stays | Near him, on a worker thread, as pages come in | 0.8 to 4.3 ms a cell, measured 15 Dec on today's land (`reports/session-log/2026-12-15 Coder 2 - ITEMS-1 step 3.md`) |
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

- **A new world: the whole world's list is made final behind the black.** All rows, cheap rules, choice and exact checks, on many threads, before the first picture. With the game's kinds of today that is the first sleepers' row alone: it stops at the third that fits. With hundreds of rare things later it is a second or two, once per world (section 4).
- **A loaded save: the list is read from the save.** It is final at once and nothing is checked again.
- **A guest: it gets the host's final list.** Until it has arrived the guest makes no cell or district whose row asks about a world row. Rows that ask about none (the items, the boxes of 3.8) do not wait.
- **A row added by a game update to an old save** is made final at that load, behind the load's black, and asks only about rows above it. The old rows keep their saved places (question 2).
- **So the player cannot get there first.** No walking speed matters, because no cell that asks is made before the list is final. This is the rule that keeps 3.1's promise: the world does not depend on timing.
- **A sleeper that comes back in play** is the one change after that. Things already standing are not worked out again: the place is checked at that moment, by the host, against what stands there (a cover rock within the sleeper's free ground, a thing the player built), and the next reserve place is taken if it fails. It is play, and it is saved.

Section 4 says what the first point costs. If step 0 measures more than a few seconds on one of his PCs, the answer is the one Valheim and Terraria give, a wait when a world is made, and that would be his choice to make then.

**The reserve list.** The candidates that passed the cheap rules but were not taken stay on the list in rank order. A sleeper that comes back takes the next one that is not near the player and not near a used place (question 3). Which one was taken is a change by play, and is saved.

**No fitting spot.** A row's rules are marked **must** or **wish** in the sheet.

- A **must** is never dropped: dry, on the land, not steeper than the thing can stand on, not inside another thing, and for a sleeper seen by the Watcher (today's code refuses a place it does not see: its beat could not bring the raid).
- A **wish** is dropped in the order written when the count is not reached: "an easy straight way", "in another direction than the others", "the narrow ring before the wide one".
- If the count is still not reached, the world has fewer, and the log says which row and how many.
- **A check over many seeds** (a batch run, as the gate has them) lists for seeds 1 to N how many of each row were placed and which wish was dropped. The sheet is tuned on that list before a player meets the gap.

Today's sleeper search shows the need: on the 12 km land every rule but the straight way is a must, and on seed 85 the third sleeper finds no place (the log of 30 Dec 01:00).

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
- `after` (a sleeper coming back: how far from the player at least)
- `list`: for a thing with contents, which list of `drop_lists.csv` fills it

Section 3.8 shows real rows.

The items keep `items.csv` until step 5; no row of today's sheets changes. Whether the two sheets become one is a later choice and nothing the player sees.

### 3.6 Ids, and what is saved

This is where KEPT-1 comes in (`office/kept-1 a4f4640c2`, design `reports/office/kept-changes-1/KEPT-CHANGES-DESIGN.md`).

- **Every placed thing gets a grown id**: a hash of its layer, its kind, the 0.25 m cell it was born in, and its rank among equal things there. The seed makes the place, the place makes the id. The items have this today, in shadow.
- **A common thing (cell and district scope) is not saved.** It is worked out again from the seed. Only a change is saved, as a row in the one store: "this id is gone" when he took it, with the time he took it. A kind that comes back (3.9) fills its cell again later at another spot; the gone row stays. A row and its thing find each other within 5 cm, so a later land update that moves a thing a hair does not bring it back.
- **A world-scope thing is saved once**: its row holds the id, the kind and the settled place. This is the only part of placement that is saved, and it is small (section 4). It makes the second start free of the world's list, and it keeps an old save's rare things where they are when the sheet is tuned (question 2).
- **A sleeper that came back** is two rows: the old place is gone, the reserve place now stands. This needs one new state on a row ("stands though the seed alone would not put it there"); the store has room for it.
- **What came back** (3.9) is not saved: the seed, the gone row's time and the rank say where it lies.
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

**What differs from today, for the sleepers' owner.** Today's search checks every spot and takes the best: the flattest, nearest 400 m, with the easiest way. This row takes the first in rank order that fits. A sleeper then stands on a fitting place, not on the best place of the ring. That is what makes the cost small, and it is the same rule for a kind with a hundred places. If "nearest 400 m" matters, it is written as a narrower ring (350 to 450 m) with the wide ring as the fallback, which the must and wish columns can say. How many exact checks three sleepers need is not known until step 0 measures how many spots pass; section 4's figure for the sleepers rests on that.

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

### 3.9 Things that come back (added 30 Dec)

The director's rulings are home's mail of 30 Dec (`origin/inbox msgs/20261230-124615-home-to-office-order.md`):
- 16 Dec: twigs and branches appear when the wind blows, where trees still stand.
- 18 Dec: "sticks and rocks must regenerate" and "at the end trees have to grow back too".

Today nothing brings an item back (home read the code). The forest's litter (`Camp/ForestLitter.cs`, 12 km land) says it in its header: what he took or burnt never comes back. This section adds the rule to the same sheet, for both: the items (`Items/ItemPlacer.cs`) and the forest's litter.

#### Where a thing comes back: three ways judged

| | A. Home's idea: the next candidate of the same cell by rank | B. The same spot after a long time | C. The cell keeps a count and re-rolls with a new round number |
|---|---|---|---|
| Reads as a dispenser? | No. It comes back at another of the cell's spots, a few metres off. | Yes, at a camp: the stick lies again where he took it. | No. New spots each round. |
| Clear of what he built, his fires, his paths? | Yes. Each candidate gets the cell's cheap rules again, plus one new rule: nothing he made or laid and no fire within 2 m. This uses the store's made rows, which have an index by 32 m page. | Same check. A spot he built on simply never comes back. | Same check. |
| The cell has no free candidate? | The cell has only a few candidates per kind (3.1). When all ranks are used, it needs a fallback. | Never runs out, but a built-on spot stays empty for good. | Never runs out: a new round gives new candidates. |
| Does an unseen thing pop up in view? | No. A cell is filled again only when out of view (the rule below), in every way. | Same | Same |
| What untouched things do | Stay | Stay | Stay, if only the missing ones are drawn from the new round. If the whole cell is laid anew, they move. |
| Save | The gone row's own time is enough (below). | Same | One row per cell (round, count, time). The cell's gone rows can fold into it once it has refilled. |

**Pick: A, with C as its fallback.**
- A taken thing comes back at the next free candidate of its cell by rank.
- When the cell's ranks are used up, the cell moves to round 2: the seed plus the round number gives it fresh candidates.
- Once every taken thing of a cell has come back, its gone rows fold into one cell row ("round r, full since time t").

B is ruled out: it reads as a dispenser exactly where he lives.

**Not looking.** A cell is filled only at a moment when nobody sees it:
- its middle is farther than the row's `back_away_m` from every player, and outside every camera's view;
- or the screen is black (a load; a sleep if one comes).

Each PC's own check is enough for today's single player. In co-op the host asks the guests (3.7).

**Paths.** Nothing records where he walks. GUESS: the 2 m rule round made things covers his door and fire. A record of walked ground would cost save size and is not proposed.

#### Causes: what is real, what is our invention

The 12 km rocks already come from three cause groups in `ItemPlacer` (tree feet, slope breaks, open ground; `FootK`, `BreakK`). The comes-back rule uses the same groups.

| Kind | Cause | Real? |
|---|---|---|
| Sticks and twigs | Dead trees standing within the litter's reach; faster in wind | Real: wind breaks dead branches off standing trees. REMEMBERED. The speed is ours. A cell with no standing tree left gets no sticks back: he can strip his home ground. |
| Rocks at a slope break (`BreakK`) | Frost splits stones off a rock face or steep break; they fall to its foot | Real: freeze and thaw wedge rock apart, and screes grow from it, mostly in spring and autumn. REMEMBERED. The speed is ours. |
| Rocks at a tree's foot (`FootK`) | Frost heave lifts buried stones to the top | Real, but slow: millimetres to centimetres a year, so stones surface over years. REMEMBERED. Days is our invention. |
| Rocks on a river's gravel | River ice pushes and carries stones at break-up | Real, once a year at the thaw. REMEMBERED. We have no thaw yet, so this row waits. |
| Rocks on flat open ground | None | Nothing real brings a stone up there in days. It does not come back. |

#### Numbers (all GUESSES, one sheet row each)

A game day is 30 minutes of play: day 20, night 10 (`FireScene/Settings/NightDaySettings.asset`). READ.

| Kind | Days until back | The most per cell | `back_away_m` | Cause needed |
|---|---|---|---|---|
| Stick (items and litter) | 20, halved for each day of strong wind | What the seed laid there, never more | 40 | A standing dead tree within the litter's reach |
| Twig / kindling | 10, halved in strong wind | What the seed laid | 40 | Same |
| Cobble at a slope break | 40 | What the seed laid | 60 | The break group |
| Cobble at a tree's foot | 60 | What the seed laid | 60 | The foot group, with the tree still standing |
| Cobble on open ground | never | none | none | none |
| River gravel | at the thaw, once a year | What the seed laid | 60 | Waits for a thaw |
| Boxes, rare world things, sleepers | never: the world list and its reserve stay as 3.3 | none | none | none |
| Trees | never, for now | none | none | none |

**Worked example.** He strips every stick within 60 m of his hut on day 1 and lives there 30 days, in thick forest.
- **Sticks in the circle.** The forest's rule lays about 1,950 to 2,040 sticks within 120 m on 12 km seeds 1, 2 and 19 (my rock runs on acc030fd0, `litter_stick_rate` 0.7). That is measured. A quarter of the area gives about **490 within 60 m** (estimate).
- **What comes back.** All 490 are back by about day 21, each cell when he isn't looking at it, if the trees still stand. Over the 30 days he can gather about 980.
- **What his fire burns.** GUESS: 10 fire sticks a night (one 0.11 kg stick a minute of the 10-minute night). That is about 300 in 30 days. Not measured: step 0 should measure a night's fire.
- **Without coming back,** the circle alone lasts about 49 nights.
- **So** coming back matters for long worlds and for building (BUILD-SYSTEM-1 wall 3, floor 2, stair 3 sticks), not for the first weeks. If he fells the trees round his hut, his circle stops refilling, which is the push outward the director wants.

#### Save size

Counted from the Kept store's row as written today (`Kept/KeptSave.cs`, `office/kept-1`, not yet in trunk). READ.
- **One grown "gone" row is 63 bytes:** id 8, kind 4, place 16, turn 4, state 2, count 4, `AsOf` 8, layer and birth place 16, parts count 1.
- **The row already has a time.** `AsOf` is the game time it was taken, so coming back needs **no new bytes per row**. The sheet's days-until-back plus `AsOf` says when the cell may refill.
- **Sizes:**

  | Taken things | Size |
  |---|---|
  | 500 | about 31 KB |
  | 5,000 | about 310 KB |

  Before any packing. One folded cell row (A's round, count and time) replaces all the gone rows of a full cell.
- **What came back is not saved.** It is the seed, the gone row's time and the rank. If he takes it again, it gets its own gone row, born at its new spot.

#### A tuned sheet, an old save, co-op

- **New days until back:** they apply at once to old gone rows, since only `AsOf` is saved.
- **New candidate counts or spacing:** ranks move. Gone rows find their thing within 5 cm as today (3.6); a gone row with no thing is dropped (the thing no longer grows). What came back may lie at another spot after the change. That is accepted: it is common ground litter.
- **Co-op:**
  - The host's clock and store decide.
  - A cell refills only when no player is near it or sees it. The host asks the guests' cameras.
  - The host sends gone rows and folded cell rows as it sends the store today.

#### Never touched by this
- Rare things and the sleepers' reserve list (3.3).
- Boxes.
- Anything he made or laid.
- Trees, until the director's "at the end" comes.

## 4. Numbers

Measured numbers are from one run each on the office PC. Everything else is an estimate with what it rests on. **Step 0 measures these before anything is built.**

| What | Number | Kind |
|---|---|---|
| Black start today with the speed-up, second start, seeds 1, 2, 19 | 19.7, 25.1, 25.5 s | Measured (office mail 08:49) |
| Of that: sleepers on seed 2 | 3.2 s | Measured |
| Of that: cover rocks | about 0.8 s | Measured |
| Of that, not placement: dead forest 5.5, valley map 3, far land 3, crash layout 1 to 4 s | | Measured (same mail) |
| "A search that took no time" would leave on seeds 2 and 19 | about 21 and 22.6 s | Measured by the Enemy Coder (same mail) |
| A cell of common things | 0.8 to 4.3 ms on a worker | Measured 15 Dec, today's land. On the 12 km land: not measured |
| One reading of the land at a point with its water and biome | 0.29 to 0.60 ms | Measured 15 Dec, today's land |
| One exact check of a spot (36 rays, water, sight, way) | at most about 16 ms on one thread | Estimate: 55.3 s on seed 2 for at most 3 x 1,152 spots |
| Threads against one thread on the office PC | about 17 times | Measured on the sleeper search (55.3 to 3.2 s). The director's PC: not measured |

**What the new system would cost (all estimates).**

| What | Number | Rests on |
|---|---|---|
| The world's list, one row, whole land | 1,200 spots x 0.6 ms = about 0.7 s on one thread, about 0.05 s on many | The point reading above and 17 times |
| The world's list, 12 rows | about 9 s on one thread, under 1 s on many, once per world | Same. 12 rows is a guess at the kinds home's order names |
| The world's list with today's kinds (the first sleepers' row: 256 spots in the ring) | about 0.15 s on one thread | 256 x 0.6 ms |
| The exact check of the first sleepers' row, behind the black, a new world | 3 winners x about 4 spots x 16 ms = about 0.2 s on one thread | The exact check above. 4 spots a winner is a guess: how many spots pass is not measured |
| The exact check of all winners when the game has hundreds of rare things, behind the black, a new world, once | 300 winners x 4 spots x 16 ms = about 19 s on one thread, about 1 to 2 s on many | Same. 300 and 4 are guesses |
| Per frame on the main thread | No placement work; only making the objects of a cell that comes in, as the items do today | Not measured here. Target: under 0.5 ms a frame; the long KEPT run now queued gives the items' real figure |
| **Black start it would leave, second start, today's kinds** | **seed 1 about 19, seed 2 about 21.5, seed 19 about 23 s** | Today's figure less the sleepers and rocks, plus about 0.4 s for the list and its exact checks. Seed 1's own share of sleepers and rocks was not measured apart |
| The same when the game has hundreds of rare things | A new world: 1 to 2 s more, once. A loaded save: as above, the list is read | The row above |
| Memory | Under 1 MB: about 3,600 candidates of the world's rows at about 64 bytes, plus the cells near him as today | Count times size; not measured |
| Save | About 20 KB: about 300 world-scope rows at about 60 bytes | The KEPT row's fields; the queued long run gives the real bytes a row |

**What this says plainly.** With the things the game has today, the placement system takes about 4 seconds out of the black start on seeds 2 and 19, and less on seed 1. Rare kinds added later give a part of that back on the first start of a new world. It does not reach home's target of under 20 seconds on those seeds. The seconds that are left belong to the dead forest, the valley map, the far land and the crash layout. Those are not searches for a place, and this plan does not touch them.

## 5. What changes for the player

- **The three sleepers stand elsewhere** than today, on both lands. On today's land they come from the Level Designer's list; under the system they come from the rule, as they already do on the 12 km land.
- **On the 12 km land a seed that today gets fewer than three sleepers gets three**, when a wish can be dropped (seed 85 in the log of 30 Dec: two of three).
- **Cover rocks**: the same places if the proof of step 4 holds; else they change and the step says so before it is switched on.
- **Items**: nothing. Step 5 is refused if one id differs.
- **The black start**: about 1 to 4 s shorter (section 4).
- **A sleeper stands on a place that fits, not on the best place of its ring** (3.8).
- **The first start of a new world, later**: when the game has many rare kinds, a second or two more behind the black, once per world (estimate). Nothing is worked out after the black lifts.
- **An old save**: keeps what it has. With every switch off the game is today's game.
- **Later**: boxes, foundries and other crash sites appear by their rows when their content exists. That is new content, not this plan.

## 6. The steps

Each step is its own branch and its own switch, OFF. Off is today's game to the byte, proven each time by the same check as KEPT-1 (off: nothing made, nothing saved).

**Step 0. Measure (no switch, no game change).** A batch check times, on seeds 1, 2 and 19 on the 12 km land: one point reading, one exact check, one cell of items, and each of today's placers. It replaces the estimates of section 4. A day.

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

- **The costs in section 4 are estimates** until step 0. The point reading was measured on today's land, not the 12 km land.
- **The speed-up by threads is the office PC's.** The director's PC was not measured.
- **Why the dead forest costs 5.5 s was not read.** If it is a search for its middle, it could become a row; we did not check.
- **The exact check on far land** uses the same land calls as near land. We did not test them at 5 km from the start.
- **The whole world's list is final behind the black.** That is cheap with today's kinds and an estimate of 1 to 2 s with hundreds of rare things on the office PC's threads; on one thread it is about 19 s. Step 0 must measure it on the director's PC.
- **Seed 85's missing sleeper** is from the log of 30 Dec 01:00 (commit 3bd57a433) and was not run again on fast-start-1 or land-forest-1. We found no newer log that names it.
- **Large things that shape the ground** (a base that flattens its site) must be known before the ground near them is made. The world's list is early enough for that, but the land's stamps (`Terrain/LandStamps.cs`) were not read closely.
- **A sheet tuned in the middle of a save** moves common things; their taken ones are found again within 5 cm or counted as "no longer grows". That is today's behaviour of the items too.
- **Valheim's saved positions, Minecraft's and Factorio's saves** are guessed, as marked.
- **The numbers of candidates** (4 a district, 600 m, the `tries` of the example rows) are the design's first values, not tuned.
- **How many spots pass the sleepers' rule is not known.** The saving on the sleepers rests on stopping at the third that fits; step 0 counts it.
- **"Biome" for the boxes is read as the four tiers, and "range" as boxes per 600 m district.** If the director means another thing by either, the row's `where` and `scope` change, not the system.
- **The boxes' numbers in 3.8 are stand-ins.**
