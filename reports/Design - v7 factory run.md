# Design v7: the factory run (districts, the Feast, the gear-shift burn)

Agreed with the director on 2026-11-29, after the v6.4 and v6.5 playtests. This replaces the shift-clock quota as the shape of a run. Numbers are first guesses; the balance sim and playtests will tune them.

## Why we're changing
- **v6.5 log:** every burn lasted 9-17 s. The fuse turned "one more push?" into a race.
- **Payouts:** reached x50 and paid 37k a ship. That's a big base times a big multiplier.
- **Embers:** you earned 122 but only 2 were needed.
- **Factory:** no smelter or assembler was ever built. Raw ore on belts beat every quota by 3-50x.
- **Shift 5:** the director stopped playing ("almost fell asleep"). Nothing pulled forward and nothing pushed back.
- **The core problem:** the engine was both the start and the end point. Factorio instead grows from the resources outward, and each new thing becomes the base for something harder.

## Rules for the run
1. **No clock anywhere.** Pressure comes from greed ("one more push?"), from a visible threat (phase 4), and from appetite outgrowing production. It never comes from a countdown.
2. **Hand first, automation later.** You start with nothing built. Belt, inserter, drill and rack are the first research.
3. **The burn is always yours.** Workers and machines can do bulk feeding. The push, the gear shift and the spark stay in the player's hands. Being the master of the engine is never automated.
4. **Nothing is torn down by force.** New demand opens new land. Clearing old land is a choice, and it's rewarded (the Feast).
5. **Resources stay the same; recipes get harder.** Iron, copper, aurite, wood and coal all game long. Late items eat hundreds of base ore, so scarcity comes from appetite, not from new ore types.

## The burn (v6.6)

### Gear-shift push (the director's idea)
1. **Hold SPACE.** The engine revs, its pitch rises like a car before a gear change, and a rev needle climbs a small gauge.
2. **The shift window** is a small band near the top. Its position moves a little every push, so you have to watch and listen.
3. **Release:**
   - **Inside the window: clean shift.** Full multiplier step, small heat rise.
   - **In the inner third of the window: perfect shift.** As clean, plus a tiny bonus (+1 combo charge, or a little less heat).
   - **Too early: short shift.** Half the multiplier step, small heat.
   - **Too late, or held past the top: over-rev.** Full step but a big heat jump (2-3x).
4. **The window narrows** the deeper you are in the red. Mastery means more clean shifts, which means more safe pushes.

### Risk: "one more push?" is back (no fuse)
- **A hidden limit sits inside the red band.** The light, sound and shake follow it honestly.
- **The first 3 pushes into the red are always safe** if they are clean shifts. Over-revs eat that margin. After that, it's luck plus how well you read the engine.
- **Slow hand-feeding in the red** adds small, controlled heat. It's a skill for squeezing in extra value, which answers "will slowly putting it in make it better?". Yes, a little.

### Payout (no more x50)
- **Pay = bulk value x (1 + 0.25 per push) x spark bonus x charges** (with diminishing returns).
- **Bulk value:** everything in the chamber. More volume pays more, so the engine wants a lot.
- **Spark bonus:** from the current top-tier items in the chamber (see the districts section).
- Pushes add steps; they don't multiply. 10 pushes = x3.5, not x50.
- **Ember shards come from pushes:** +1 per clean push in the red, +1 for a perfect shift. About a tenth of v6.5's rate.

### Engine integrity (the run's fail state)
- **Each meltdown cracks the engine.** The crack is bigger with more charges, more pushes, and during a Feast.
- **Repair:** feed it high-tier goods.
- **Integrity 0:** the engine goes dark and the run ends (roguelite; meta unlocks to be designed).

## The engine and its four districts
- **The engine:** 9x9, with an intake port on each of its 4 sides.
- **Any category, any port.** Categories unlock by phase; sides unlock as land.
- **The intake ring** right around the engine holds only belts, inserters and racks. No factories, so nothing near the engine ever needs rebuilding.
- **Each side owns a district:** a wedge of land running outward from its port. Production lives there and sends only belts inward.
- **Raw resources live outside the districts**, in far outposts linked by the Line (phase 3). Districts are pure factory.
- **A new side is new, empty land beside the old district.** You build a better main bus with today's tech: Factorio's "base 2.0" moment without bulldozing first.

### The Feast: offering a side (the director's idea)
- When a newer district can carry the engine alone, you may **offer the old side**. The engine swallows everything in it: buildings, belts, stock.
- **It becomes one giant ignition,** the biggest pot in the game. You push it with gear shifts as usual.
  - **Ship:** a huge reward. Embers, a relic roll, and the engine moves up a stage.
  - **Melt down:** you lose the district and the pot, and the engine takes a big crack.
- **The pot counts what the side produced** (its lifetime throughput and the stock it holds), not how many belts it has, so spamming cheap buildings does nothing.
- **Always a choice, never forced.**
- **Afterwards** the land is empty: rebuild it smarter, or leave it for later.

## Phases (the difficulty climbs)
| Phase | New problem | Land | What the engine wants |
|---|---|---|---|
| 1. By hand | Mining, carrying, the first burns | Side 1 | Fuel (wood) + raw ore |
| 2. Automation | Belts, inserters, smelters, assemblers; the Food ladder | Side 1, then side 2 | Fuel ladder + bars, gears, circuits |
| 3. The Line + civilization | Far outposts, routes, a settlement with upkeep | Side 3 + outposts | + settlement goods (bread, cloth, wares) |
| 4. The deep | Relics inside the Blight, defence | Side 4 + Blight land | + restored relics |
| End | All four ports fed the final items together | All | The civilization wakes (win) |

### Categories (the engine's diet)
- **Fuel:** wood, then charcoal, then coke, then richer fuels. Bulk volume. It keeps the burn alive and decides how many pushes you can afford.
- **Food:** ore, then bars, gears, circuits, lenses. The spark: decides what a burn pays. Combos live here.
- **Civilization goods (phase 3):** the same goods your workers need.
- **Relics (phase 4):** restored finds from the Blight.

### Hand crafting (phase 1+)
- **Like Factorio:** craft parts in the inventory (bars by hand at a campfire, gears, and so on), slower than machines.
- **Hovering an item** shows its recipe and every recipe that uses it.
- **Drills need an inserter** to put ore on a belt, like every machine (v6.5 rule extended).

### Phase 3: the Line and the settlement
- **The Line** (working name; maybe haul carts or steam trams):
  - Rail-like routes with stations.
  - Carries raw resources from far outposts into the districts.
  - Carries workers to staff outposts.
  - The puzzle: route planning, station timing, throughput.
- **The settlement:** people arrive as the engine wakes.
  - They need housing, food (farms) and goods (cloth, tools).
  - You automate their needs. A loop with upkeep, not a one-way chain.
- **Workers whose needs are met can be assigned:**
  - Haulers ride the Line.
  - Stokers do bulk feeding (never the burn).
  - Construction crews rebuild districts fast after a Feast, like Factorio's bots.
- **The tension:** side 3's appetite is the same goods your people need. Feed your people, or feed the engine?

### Phase 4: relics and the Blight
- **The Blight:** a corruption that slowly spreads beyond the districts (no clock). Harvesting or digging in it stirs it up, so you need defences or purifiers. If it reaches the engine, that's a second fail state. This is the "enemy" pressure, like Factorio's biters.
- **Relics** are buried inside the Blight.
  - Dig them out, carry them back by the Line, and restore them in a workshop using high-tier goods.
  - Each relic is a **permanent rule-changer for burns**, like Balatro jokers. For example: "red pushes give double Embers", "aurite combos add +1 safe push", "the first shift of each burn is free".
  - Side 4 eats restored relics.
- **A Feast is where a good relic build pays off most.**

## Win and fail (the director's diagram)
- **Win:** all four ports fed the final items together. The civilization wakes.
- **Fail:** engine integrity reaches 0 (from greed), or the Blight reaches the engine (phase 4).
- **Obstacles:** appetite outgrows production, recipes get steeper, settlement upkeep, the Blight, your own greed.
- **Actions:** expand into new districts, run the Line, keep the people fed, master the gear-shift burn, choose when to Feast.

## What v6.6 builds first (the burn + phase 1-2 fixes)
1. Gear-shift push. Back to a hidden limit with 3 safe red pushes. Fuse removed.
2. Payout rebalance (additive pushes, bulk value), Embers per push, engine integrity.
3. Hand-only start: belt, inserter, drill and rack become research.
4. Inventory hand crafting, with recipe and "used in" on hover.
5. Drills need an inserter.
6. Remove the shift clock. A first engine-stage goal replaces quotas.

Later builds: districts and ports (v7), the Feast (v7), the Fuel ladder (v7), the Line and the settlement (v8), relics and the Blight (v9).

## Open questions
- What do the engine stages look like (visual growth of the relic)?
- Meta progression between runs: what carries over when the engine goes dark?
- Names: the Line, the Blight, Ember shards, the Feast. Working names only.
- Fuel side: what makes it feel different from Factorio's coal? Idea: fuel quality sets the burn's rev range, so better fuel gives a wider shift window.
