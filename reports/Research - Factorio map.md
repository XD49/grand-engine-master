# Research: Factorio's map and how it shapes play

Date: 2026-11-30. Asked for before we continue the casino slices.
Sources are listed at the end. Numbers marked *(community)* come from player posts, not official docs.

## 1. How Factorio builds its map

| Part | How it works | What it does to play |
|---|---|---|
| **Size** | Effectively endless. The world generates in square chunks as you explore, and radar reveals more. | There's always more out there. Expanding is a choice you never run out of. |
| **Starting area** | A safe circle around spawn with no enemy nests. Since 0.17 it's hand-tuned: one patch each of iron, copper, coal and stone, close together, not under water or trees. No oil or uranium. | Every map starts fair and readable, whatever the seed. |
| **Ore patches** | Placed by "spot noise": each patch is a cone, richest in the middle, then roughened so it isn't a clean circle. | Drill placement matters: the middle is worth more. Patches look natural. |
| **Richer with distance** | Patch richness rises with distance from spawn. Far patches can hold around 100 million ore *(community)*. | The big prizes are far away. Going out is the main risk for the main reward. |
| **Map settings** | Every resource has three sliders: frequency (how many patches), size (area) and richness (ore per tile). There are presets too, such as Rail World and Death World. | Players pick the kind of game they want. "Rail World" just spreads patches far apart so trains become a must. |
| **Running dry** | Patches are finite. A drill stops when its ground is empty. Oil never runs out, but its yield drops to a low floor. Mining productivity research adds ore without draining the patch. | This is the engine of expansion: the starting patches run out, so you must build outposts. |
| **Terrain** | Water (needed for steam power; landfill fills it), trees (block building, soak up pollution), cliffs (block movement, need explosives). | Shapes where the base fits. **Cliffs: you don't want them.** |
| **Enemies on the map** | Nests sit in territory outside the start. Your machines make pollution, which spreads chunk by chunk. Nests that soak it up send attack waves; pollution also makes enemies evolve bigger. Nests can expand into new land. | The map is dangerous in a way you cause. Far outposts need walls and turrets. Many players turn expansion off because a nest appearing between you and an outpost is frustrating *(community)*. |

## 2. How the map drives the mid and late game
1. **The start:** you build by hand next to small, close patches.
2. **Belts:** you belt in from patches a short walk away.
3. **Outposts:** the starting patches run out, or you need more ore than they give, so you put drills on a far patch. *(community: "two reasons to make trains: the patch runs out, or you need more miners")*
4. **Trains:** belts get too long, so ore comes home by train. One train carries a lot, so far mines cost little extra.
5. **Defense:** outposts and rail lines sit in enemy land, so you defend them with walls and turrets, tower defense along the network.
6. **City blocks:** big bases lay down a rail grid first and fill each square with one job. The early alternative is a "main bus".

**The core of it: the map makes a series of where-to-expand choices.** Which patch, how far, how rich, how dangerous, how to bring it home. That's the "plan which one we use" feeling you're describing.

**Space Age** adds planets that each change the rules. Fulgora is islands of scrap linked by trains. Vulcanus has lava, unique ore, and huge worms with fixed territories. Same game, new map rules.

## 3. What we have now (v7.5 / casino branch)
- **The map:** a small hand-placed map. All veins are on the south side, with 7 starter veins, 4 big ones and 4 far ones. Map edge at about 50 m.
- **Veins:** they never run dry (changed in v7.1). Expansion is about rate, not running out.
- **Power:** the engine in the centre powers a field whose sides open stage by stage.
- **Runs:** a roguelite. Each run is about 40 minutes to stage 5, with relics between runs.
- **Logistics:** no trains, belts only. The map is small enough to walk.

## 4. What we could take (my suggestions)

| Take from Factorio | Our version | Casino twist |
|---|---|---|
| **New map every run** (seeded procedural) | Each run rolls a new map from a seed, shown on screen. | The map itself is a roll. A "lucky seed" can be shared. |
| **Fair starting area** | A fixed safe circle by the engine with one small vein of each ore. | No bad-luck starts. |
| **Richer with distance** | Veins get bigger and richer the further out they are. This replaces "piles grow by ring" with a smooth rule. | Further veins spill bigger jackpot piles and feed the GRAND pot faster. Your idea fits right in. |
| **Veins everywhere, you choose** | Many veins in every direction, of mixed size and richness. You can't tap them all, so you pick. | A vein shows its jackpot odds and pile size when you scout it, which helps you choose. |
| **Rich core of a vein** | The vein's centre tiles are richer. | Drills on the core roll slightly better odds, so placement is a skill. |
| **Trains / train hub** | The engine becomes the hub. Rail lines run out to outposts and trains bring ore home. A simple version first: point-to-point lines, no signals. | Trains carry jackpot loot too, and Gleaners raid trains. |
| **Defending outposts** | Gleaner dens in the dark beyond the start. Richer land sits nearer to dens. | Helldivers-style: you run (or later drive) out to save an outpost under raid. |
| **Presets** | Later: run modifiers such as "Rail run" (veins far apart) or "Gold rush" (rich but dangerous). | They fit the relic and omen system. |

**What we leave out:**
- **Cliffs:** you don't like them. Water and ruins could be the only obstacles, and they're optional.
- **Pollution clouds:** our enemies come for the winnings (Attention), not for smoke.
- **Nests spreading into your land:** players find it frustrating. Our dens stay put, and raids come to you.

## 5. Open questions (yours to decide)
1. **Run length:** a Factorio-scale map with trains needs time. Today a run is about 40 minutes. Do we keep short roguelite runs (a smaller map, trains late or never), make longer runs of about 2–3 hours (a big map, trains mid-run), or drop runs for one long world?
2. **Running dry:** Factorio's veins run out, and that's what pushes outposts and trains. Ours never run dry (v7.1). Bring depletion back? A casino option: a vein "runs cold" as it empties, with its honest odds shown dropping.
3. **Where it goes in the plan:** my suggestion for the new order:
   1. drill slots (finishing)
   2. **procedural map + distance richness + minimap**
   3. gun + Gleaners + dens on the map
   4. **trains / train hub**
   5. roll-crafting
   6. turrets
   7. vehicles

   Vehicles fit a big map well, so maybe move them up.

## Sources
- [Factorio wiki: Map generator](https://wiki.factorio.com/Map_generator)
- [Friday Facts #258: New autoplace](https://www.factorio.com/blog/post/fff-258)
- [Friday Facts #390: Noise expressions 2.0](https://factorio.com/blog/post/fff-390)
- [Factorio wiki: Pollution](https://wiki.factorio.com/Pollution)
- [Factorio wiki: Mining](https://wiki.factorio.com/Mining)
- [Factorio wiki: Mining productivity](https://wiki.factorio.com/Mining_productivity_(research))
- [Factorio wiki: Fulgora](https://wiki.factorio.com/Fulgora)
- [Friday Facts #399](https://cf-www.factorio.com/blog/post/fff-399)
- [Forum: What to do when the starting area runs dry?](https://forums.factorio.com/viewtopic.php?p=195860)
- [Forum: Outpost expansion in a non-tedious way](https://forums.factorio.com/viewtopic.php?p=425477)
- [Steam discussion on trains for distant mines](https://steamcommunity.com/app/427520/discussions/0/3765605292808631389)
- [Forum: Biters and Railworld](https://forums.factorio.com/viewtopic.php?p=287791)
- [Fan wiki: City block layout](https://factorio-wiki.pages.dev/en/logistics/city-block-layout)
- [Mod: Train Outpost](https://mods.factorio.com/mod/TrainOutpost)
- [Mod: Resource Richness Distance Multiplier](https://mods.factorio.com/mod/resource-richness-distance-multiplier)
