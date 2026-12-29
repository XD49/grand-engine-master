# Kept changes: ids, one store, moving on in time (design, no code)

Office side session, 29 Dec 2026. Read on `survival/trunk-next` at d28d7e226, static only: nothing was run. Paths are under `GrandEngine/Assets/_Survival/`. For the home Lead and the director to rule on.

**The design in five lines**
1. Two kinds of id in one 64-bit number: **grown** (worked out from the seed and the place a thing was born) and **made** (a counter per maker, never given out twice).
2. A thing gets a row in the store only when it differs from what the seed grows. An untouched world stores nothing.
3. Every row carries the game time its numbers were true ("as of"). Far away nothing ticks; a row is moved on in one jump when someone comes back or asks. That is today's fire rule, made general.
4. Areas (snow, ground edits, prints) stay in the ground pages. They are not things and get no id.
5. The four users move one at a time behind OFF switches, writing the old and the new form side by side until each step is ruled done.

## 1. What gets an id

| Gets an id | Kind of id | Note |
|---|---|---|
| A thing lying in the world: wood piece, item, tool, ammo case | grown if the seed laid it, made otherwise | a stack of equal things is ONE row with a count |
| A standing tree, a rock that can be worked | grown | row only once chopped, felled or burnt |
| A built structure (a slab of the grid, a post wall) | made | its cells are addressed inside it: structure id + cell (`Loop/Grid/GridBuild.cs:67`, `Camp/PostWall.cs:51`); a cell has no id of its own |
| A body (frozen dead, killed enemy), a loot box, a sleeper | grown; made for a body from a kill | sleepers, boxes and frozen dead are "pinned", see 2 |
| An enemy GROUP (a patrol, a raid, a sleeper's swarm) | made | one row: type, count, route, place |
| A player | made | needed for co-op and for "who holds it" |

**Must not get an id:** the snow, ground and water grids and the prints (areas, keyed by page and cell); a fire (it is the state of its wood: today's fire numbers are worked out again from the pieces after a load, `FireScene/WoodFireFreeze.cs:169`); single swarm bodies in a group; one stick inside a stack or a pack slot; flakes, sparks, sounds, lights; anything the seed grows that nobody has touched.

## 2. How an id is made

**Grown id** = hash of (layer name, thing-table id, the 0.25 m cell of its birth place, its rank in that cell), top bit 0. The rank counts the EQUAL things (same layer, same kind) born in the same cell, in the order of their exact birth place: x, then z, then height. Added 29 Dec after the Office Lead's catch: without the rank, sticks in one pile or stones in one cluster share an id (today's key tells them apart by its member number, `Items/ItemsKeep.cs:26`). It comes from where the thing IS, not from the placing rule's inner numbers. Today's item key uses the rule's candidate number K (`Items/ItemsKeep.cs:26`, `Items/ItemPlacer.cs:256`), so any change to the rule's order re-numbers things and old picks hit the wrong item.

**The id is the quick key, the birth place is the check.** Every grown row keeps its exact birth place. At a load, the rows of one kind are paired one to one with the grown things of that kind, each row with the nearest free thing, looking in its own cell and the 8 around it, within 5 cm. A row whose id no longer fits its pair gets the new id. This settles three things at once: a place on a rounding edge that lands in the next cell on another PC, two near-equal places that swap rank, and an update that adds an equal thing to the same spot. Equal things nearer than 5 cm to each other are free to swap: they are the same in every number, so which of them is "the taken one" cannot be seen. In co-op only the host works out grown ids and sends them; a client never computes one.

**Made id** = top bit 1, then 15 bits maker, 48 bits counter. Maker 0 is the world, 1 and up are the players of this save. Each maker's counter is in the save and only goes up. No clock in the id.

| Case | What happens |
|---|---|
| Same seed, same game | same grown ids, nothing stored until touched |
| Game update moves where things grow | Every row also holds kind and place, so it stands on its own. A row whose grown thing is gone: a "taken" row is dropped; a "changed" row (stump, searched box) is made from the row at its old place, and nothing new grows within its own size. **Pinned layers** (sleepers, loot boxes, frozen dead: few and important) write their whole list into the save at the first save, so an update never moves them in an old save. A taken sleeper comes back at a NEW place (decided 24 Dec): the old one's row stays "gone" for ever, and the new one is a new thing with a made id. |
| Two equal things grow in one 0.25 m cell (a pile, a cluster) | the rank in the cell tells them apart; no use of the placing rule's inner order |
| A birth place on a cell edge lands on the other side on another PC | the row is paired by its kept birth place (own cell and the 8 around, 5 cm) and takes the id that PC computes |
| An update adds one more equal thing to a spot | the old save's rows pair with the things nearest their kept places, so what was taken stays taken and what was changed stays changed; the added thing has no row and lies there untouched, even if its rank pushed the others' ids along |
| The player makes a thing | made id from that player's counter |
| A pile splits | the part left keeps the id, the part taken gets a new made id |
| Piles join | the one joined into keeps its id, the other row ends |
| A thing becomes other things (tree to trunk, log to halves) | the old id ends (a grown one keeps a "gone" row until its table row lets it come back, see 4b; for ever where the row says no), the new things get made ids |
| A thing moves | the id never changes; the row's place does; the store's index by page (32 m) follows. In a pack or sledge the place is "holder id + slot" |
| Two things in the same moment | the counter orders them; two makers cannot clash |
| Several players | each makes ids on its own counter with no question to the host. The host holds the store and settles two changes to one id (first wins). Not built now; only the maker bits are reserved. |

Today's wood counter starts again from the highest number still seen at a load (`Fire/WoodFire.cs:234-236`, `FireScene/WoodFireFreeze.cs:165`), so the number of a piece that burnt away can be given out again. I read this; I did not run it.

## 3. The one store

One row per id: id (8 bytes), kind (4), place or holder (16), turn (4), state bits (gone, felled, searched, asleep, dead: 2), count (4), as-of game time (8), then one block per part the thing has (Fuel, Container, Placeable, Enemy: the parts of `data-model-v1.md`). About 46 bytes plus parts.

| After 50 hours (my estimates, not measured) | Rows | Size |
|---|---|---|
| Things taken (about 20 an hour) | 1,000 | 20 KB |
| Wood lying about, at most (a 4-part log is about 370 bytes today: 11 numbers + 19 a part, `WoodFireFreeze.cs:137-143`) | 3,000 | 1.2 MB |
| Felled trees, structures and their cells, bodies, pinned places, groups | 3,500 | 0.3 MB |
| **The store, before zip** | | **about 1.5 MB** |
| NOT in the store: ground pages. A kept page is 64 x 64 points x 2 numbers = 32 KB (`Core/GroundData.cs:387`, `Terrain/TerrainOne.cs:151`), and footprints alone mark a page as kept (`Core/SnowPrints.cs:114`). | 3,000 walked pages | about 100 MB |

So the things are small; the snow pages are the size problem, and that is a separate job (store a page as its difference from the seed, or drop the snow of old untouched pages).

## 4. "Move on by this much time"

Rule for every user: `state now = MoveOn(state as of T, now - T)`, run once, when a player comes within reach or another rule asks. Nothing far away is stepped. A question like "is that fire still lit?" is answered without writing.

| User | Today | Move on by dt |
|---|---|---|
| Fires | frozen with their page, death time set, caught up at the return in 2-second steps (`FireScene/WoodFireAway.cs:27`, `:130`, `:148`) | **Unchanged.** The store hands the fire rule the same two times it gets today and calls it ONCE per return. It must never cut dt in parts: the rule scales heat against the pile at the freeze (`WoodFireAway.cs:16-17`), so two half jumps would not equal one. |
| Snow (area) | each page keeps its snowfall clocks (`Snow/SnowField.cs:84-97`) | as today; stays in the page |
| Prints (area) | kept as pressed, no time (`Core/SnowPrints.cs:109-133`) | filled by the snow fallen since the page's time. Question 3. |
| Picked items | stay taken (`Items/ItemsKeep.cs:7`) | the "gone" row ends when its table row lets the thing come back: see 4b (question 2, ruled 29 Dec) |
| Felled trees | not kept | stump: nothing. Trunk: cold wood, only its snow cover grows with the snowfall |
| Walls | not kept | nothing. No decay. Question 4. |
| Bodies | not kept | nothing until its time is up, then gone. Question 5. |
| Sleepers | not kept | asleep: nothing. Woken or dead: stays so. A taken one stays "gone"; the one that comes back (decided 24 Dec: "many per world, respawn so they never run out") is a new made thing at a new place, not the old row waking. |
| Enemies | far and unseen ones are taken out of the world (`CrashWatch/CrashWatchOwnJob.cs:208-209`) | the group's place = where its route puts it after dt; its count stays; no fighting while far. Question 6. |

## 4b. What comes back (added 29 Dec, after the director's ruling on question 2)

The director: "many things on the ground is respawnable". So "comes back" is a rule read from the table, never code per item.

**The columns**, added to the existing "comes back yes/no" of RESOURCES in `data-model-v1.md` (a find layer that regrows names its RESOURCES row; no second place):

| Column | Meaning |
|---|---|
| comes back | no / same place / new place |
| after | game days from the moment it was taken |
| most in a place | how many of this kind may lie loose in the place (the 32 m page, or "under its tree"); things the player left there count |
| away | how far every player must be, m. Empty = out of every player's ground window. |

**One mechanism for "the world regrows a find" and "an update adds a find": a grown thing with no row is simply there.**
- *Same place:* the "gone" row ends, and the seed's own thing lies there again with its own grown id. Nothing new is made, so a place can never hold more than the seed grew. The pairing rule of 2 needs no change. If an update took the seed's thing away meanwhile, the row is dropped as before (question 7).
- *New place:* the old row stays "gone" for ever and a new made thing is laid elsewhere (sleepers, 24 Dec). The same columns and the same clock.

**When.** A "gone" row's time to come back is fixed when the thing is taken: taken-at + after, plus up to a quarter more from the id's hash so a cleared field does not pop back as one. It is a game time, kept in the row (the as-of time the row already has). The row ends in the first move-on jump at or after that time in which the place is away. "Away" = out of every player's ground window (512 m a side, `Terrain/TerrainSettings.cs:71`), so never in sight or reach; in co-op away from EVERY player. A row with its own "away" metres is checked the same way inside the window, plus "not in his picture", at a slow beat. Nothing far is ticked: the jump only compares the clock with the kept times.

**Not a farm (accepted 29 Dec).** The time is fixed at the taking, so ten trips give what one wait gives. Saving and loading does not move the game clock. "Most in a place" counts what the player left lying, so a place does not fill up beside his pile.

**A base (a rule, accepted 29 Dec).** Nothing comes back inside what the player built, nor within a set distance of it (structure rows in the store, found by the page index; the distance is a sheet number, my pick 25 m). Its time runs on and is not lost; only its coming back is held. A living fire does the same, see below. A bare spot he uses is not guessed at: things come back there (question 8, decided).

**A living fire keeps its surroundings clear (director, 29 Dec: "Yes burnt out ash pile leave on the ground. However if the fire dies. Thing can start generate around that place again right after that").**
- *The rule.* A LIVING fire he lit or fed keeps 8 m clear (a sheet number, my place-holder). A dead fire keeps nothing. Nothing else counts: no charred wood, no laid stones, no extra days.
- *Alive* = any part of its wood is burning or an ember: `WoodPiece.AnyHot` (`Fire/WoodFire.cs:66`; the away rule's `IsHot`, `FireScene/WoodFireAway.cs:30`). Embers count, so a fire he can still wake is not dead. An ember is dead when its heat falls under 0.3 (`WoodFireAway.cs:67`).
- *No made row is needed.* The wood itself is asked, which fits the 12 Dec rule ("fire lives on the wood itself, not in a fire place", `Fire/WoodFire.cs:7`):

| Case | Who answers "is a fire he lit or fed alive within 8 m?" |
|---|---|
| A fire near him | the live wood: a marked piece with `AnyHot` within 8 m |
| A fire far away | its page's frozen fire: alive until its death time, which the fire rule already gives (`FrozenFire.DiesAt`, `FireScene/WoodFireFreeze.cs:21`) |
| A fire that died while he was away | the jump uses the death time, not the return time: a thing may be back from the later of its own time and that death time |

  The jump must also ask the fires of the pages next to it, since 8 m can cross a page edge. With no row, "fires within 3 m are one place" is no longer needed.
- *The "he fed it" mark* sits on the wood piece: one kept bit, set when a player lights it or sets it down, never cleared. It does not exist today (`WasHeld` is only "held in the last step" and is not saved, `Fire/WoodFire.cs:53`, `:395`), so step 2 adds it. It must be passed on to loose wood that catches from a marked piece; otherwise his fire stops being his when his own sticks are ash and it burns on in wood that lay there. It is not passed to standing trees: a forest fire is not his fire.
- *The return time* runs on while the fire lives; the fire only holds the thing back. So a thing whose time has passed is back in the first away jump after the death: "right after".
- *The ash pile* is a mark on the ground. It holds no rule and nothing reads it (the regrow rule and "most in a place" skip it); home builds it. In the store it is not awkward: one made row, kind ash, made by the world, with place, amount and the time it was laid, fading with the snow fallen since in the move-on jump. What the code must hand over is the part's middle, its starting weight (`Kg0`) and the game time, at the line where a part turns to ash (`Fire/WoodFire.cs:459`, read before `Kg` is set to 0); at `:469` the piece is only removed. One pile per fire: ash laid within 1 m of an ash row is added to that row (its amount grows, its time renews), by the "piles join" rule of 2, so many small pieces make one row. A second spot must hand over too: the away catch-up (`FireScene/WoodFireAway.cs:148`), or a fire that dies while he is away leaves no ash.
- *Weak point.* The death search stops at 4 game hours (`WoodFireAway.cs:28`), so a far fire that lasts longer has a death time that is too early. At the return the catch-up gives the true answer; between the two the jump must treat such a fire as alive.
- *Edge cases.* A fire he moved: the clear circle goes with the living wood. A burning wreck or any fire no player lit or fed: keeps nothing clear. A ring of stones: no rule.
- *Dead wood under trees.* No change: it falls by today's rule beside a fire too, and is stopped only inside a building.

**Dead wood under trees** refills today by its own rule: 3 pieces a tree a game day, more in wind over 6 m/s, landing 15 m or more from him and out of view, up to the tree's cap, never under a felled tree (`FireScene/Night/Deadfall.cs:45-55`, `Night/NightSettings.cs:118-122`). Accepted 29 Dec: it moves ONTO this rule as its last user, as rows with the same numbers (new place, place = under its tree, away 15 m), behind its own switch, so the world ends with one regrow rule. One point is not the same: the wind extra. Near him the rule reads the live wind as today; far away it must use the weather's wind over the time away, which today's code never does, because it counts every tree's stock each frame (`Deadfall.cs:51`). To be compared in play before the old rule is removed.

**What comes back: the director's, decided 29 Dec.** Which rows come back is ruled. The times and counts stay rows for the director to set in play; the numbers here are my place-holders.

| Row | comes back | after | most in a place |
|---|---|---|---|
| Sticks, kindling, boughs, cobbles, flake, forage | same place | 5 game days | what the seed grew there |
| Dead wood under a standing tree | new place, under its tree | as today | the tree's cap, as today |
| Standing trees (director 16 Dec) | no | | |
| Sleepers (24 Dec) | new place | a row | a row |
| Loot boxes, bodies, wreck plates | no | | |

**Size and KEPT-1.** The store gets smaller, not bigger: a "gone" row needs no new number, and rows now end. A new-place row needs one small counter per place. KEPT-1 does not change: it regrows nothing, and the rule comes later behind its own switch `comesBack`, OFF. One thing to keep in KEPT-1: a "gone" row's as-of time is the game time the thing was taken. A row read from an old save has no such time and starts its wait at that load.

## 5. Moving today's stores over

Today: four users pack their own numbers into `Page.Extra` under their own names (`"items"`, `"wood"`, `"snow.clock"`, `"prints.*"`), and a name nobody reads is kept and written back (`Core/GroundData.cs:379-382`). Four save formats: `SOW1` window save, the live one (`One/OneSave.cs:79`); `SON1` whole-grid debug save (`One/OneSave.cs:14`); `GESW` v2 of the old world (`World/WorldSave.cs:14-15`); the dig scene's JSON v3 (`Dig2/Dig3Stake.cs:22-24`).

| Step | What moves | Old saves | Undo |
|---|---|---|---|
| 0 | Nothing. Ids, the store, and a new save section "things" inside the `SOW1` file, written only when the switch is on. | load as today | switch OFF: file is byte-equal to today's |
| 1 | Picked items become "gone" rows | `Extra["items"]` is read into rows at load | the save keeps writing `Extra["items"]` too; OFF reads that |
| 2 | Wood and fires become rows, numbers unchanged | `Extra["wood"]` read into rows, with its frozen-at time | same double writing; the fire gate must give the same numbers to the last digit |
| 3 | Snow clocks and prints stay in the pages; they only get the common as-of time and the move-on call | unchanged | switch |
| 4 | New users (felled trees, walls, bodies, loot, sleepers, groups) are built on the store from the start | nothing to move | each its own switch |
| 5 | `SON1`, `GESW`, dig JSON: test-scene saves. My pick: leave them as they are, readers kept, never moved. | load as today | nothing changes |

The double writing ends only when home rules a step done. Until then a save made with the switch on still loads with it off, and the other way round.

## 6. The first piece: KEPT-1

- **What:** the id maker (grown and made), the store with its page index, split, join, move and "gone", the "things" save section, and picked items as the first user **in shadow**: the store is filled beside today's list and compared with it at every save, but the game still reads today's list.
- **Size:** 14 to 18 hours of a coder, tests included.
- **Proof:** (1) tests: a million made ids from four makers, no clash; grown ids equal on two runs of one seed, and equal when the placing rule's order is shuffled; every grown id on seeds 1 to 8 is unique, with the count of things, the fullest cell and the closest equal pair (kind, place, distance) printed for each seed; with every birth place nudged by 1 mm the rows pair as before; with one equal thing added to a cell that has a taken one, the taken one stays taken and the added one is there; split, join and move keep the rules of 2; save, load, save gives the same bytes. (2) Switch OFF: a save is byte-equal to one from d28d7e226. (3) Switch ON, seeds 1 to 8: pick things, let pages leave and come back, save and load: 0 differences between the store and today's list. (4) A `SOW1` file written by today's build loads with the switch on.
- **Switch:** `keptStore`, OFF. With it off no id is made and no byte is written.

## 7. Riskiest points, and what I am unsure of

1. **A changed land refuses every save, and ids do not fix that.** A window save loads only when the seed and the whole land shape are equal (`Terrain/TerrainOne.cs:101`, `:284`); turning `land12k` on is such a change. Question 1.
2. **The fire's exact hours.** Safe only if the store calls the fire rule once per return with today's two times. Also the death search stops at 4 game hours (`WoodFireAway.cs:28`) and the frozen-at time is kept as two small numbers (`WoodFireFreeze.cs:134`); both must go over untouched.
3. **Co-op authority.** The id scheme is ready for several players; who may change a row, and one world clock for all, are not designed here.

Unsure: the sizes in 3 are estimates. The Coder's counts (47 save files, 13 away files) I did not recount. I skimmed the grid building code only as far as its cells. I did not read how the Loop scenes keep their own state.

**Questions for the director** (each changes what the player feels). Ruled 29 Dec: 1, 3, 4, 5, 6 and 7 as picked; 2 changed, and the table in 4b is the director's; 8 decided.

| # | Question | My pick |
|---|---|---|
| 1 | After an update that changes the land, what happens to an old save? Keep the old land for that save, refuse the save, or put the changes on the new land where they may float or be buried? | Refuse, as today, until release; after release keep the old land for old saves. |
| 2 | Does anything you took ever come back? | **Ruled 29 Dec, not my pick:** yes, "many things on the ground is respawnable". See 4b. My pick was no. Sleepers come back at a new place (24 Dec); trees never (16 Dec). |
| 3 | Do your old footprints fill with new snow while you are away? | Yes. |
| 4 | Can your base be harmed while you are far away? | No, not for now. Harm only where a player is near. |
| 5 | How long does a killed enemy's body stay? | Three game days; the frozen dead stay for ever. |
| 6 | Enemies you walked away from vanish today. Should the group be remembered and be there, the same size, when you return? | Yes. |
| 7 | After an update that lays small finds differently, may new finds appear in a place you already emptied? | Yes for small finds; never for sleepers, boxes and bodies. |
| 8 | On a spot you cleared and use but built nothing on: should things come back there? | **Decided 29 Dec.** "Agree with A with fire place", then: "Yes burnt out ash pile leave on the ground. However if the fire dies. Thing can start generate around that place again right after that". So: they come back; a building stops it, and a LIVING fire he lit or fed does; a dead fire stops nothing (4b). |
