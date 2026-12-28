# CRAFT-1: the bench and the first four recipes

26 December 2026, Systems Designer. **Approved by the director on 26 December, all eight points.** The numbers stay stand-ins. Two notes came with it: things in a chest near the bench count too, and loot lies until night. Still on paper only. Nothing was built and nothing was played. No code until the director has played the combined world.

![The four recipes on one sheet](CRAFT-1_sheet.png)

The numbers are on the tab **Crafting** of the [Balance sheet v1](https://docs.google.com/spreadsheets/d/1iL-MVWK9eMLzx71ly6Z1ksvslRIl-EoKffEMy6at3Kg/edit#gid=777003). Every number is a stand-in, except the cloth, which he agreed on 25 December. Version 3, after his answers.

## Weak points

- **There is no chest in the survival game.** The chest rule can do nothing until someone builds one, and nobody has ordered it. The old factory game has a grey box that could stand in: `ArtSource/Buildings/Chest/PH_Chest_s0_v01.fbx`.
- **"Until night" is not true after a small fight.** My hauler visits only the biggest place, with 20 bodies or more. All other loot lies on. See question 5.
- **The chest rule clashes with nine other things.** They stand in one table below, each with my pick.
- **Only the clothes can surely be made in the crash world today.** The magazine and the pickaxe need metal, and no place there gives metal. So the first job is a source of metal, not a recipe.
- **The pickaxe has nothing to open yet.** Stone and coal cannot be mined in the crash world.
- **I did not check that reeds grow in the crash world.** Without them there is no sledge.
- **The magazine is hardly needed.** The box at the sleeper holds 10, and my own count of one raid is 8 to 10 shot. So the craft matters only if that box gives less.
- **The charger's part has no use in these four recipes.** He will pick up a thing that does nothing.
- **I do not know how many bodies can lie at once.** CORPSE-COUNT-1 has not reported. If bodies must go early, the part has to stay without its body.

## The bench

- He makes tools and clothes at the bench, not anywhere. (Decided) By hand he makes only the axe and the bench, as in the game today.
- He clicks the picture. (Decided, UI-BENCH-3) The 3 s is a stand-in. Today the clothes are made at once.
- Materials count from his pack, from the ground and from chests within 5 m of the bench. (Decided 26 December. The 5 m is a stand-in he agreed to start with. Today only logs count, within 4.5 m, and the reeds only from the pack.)
- Wood in a fire or in its slots never counts. (Agreed 11 December)
- The bench costs 4 pieces of thin dead wood in the crash world. (In the game: `LoopSettings.cs:98`, `LoopCraft.cs:326-327`, read at fbb1c412a, not run.) Corrected: this page said 12 sticks. Those count only in the playground scenes, where the stick rules are on.
- The reason to come home: metal is heavy, and only the bench turns it into something.

## The chest rule

![What the bench can reach](CRAFT-1_chest.png)

- What lies in a chest within 5 m of the bench counts, just like a thing on the ground.
- He does not open the chest or carry anything. He clicks the picture on the bench. (The click is decided)
- The bench takes from his pack first, then from the ground, then from the chest. (Systems' pick)
- The 5 m go in a straight line, from the middle of the bench to the middle of the thing. Height counts. (Systems' pick)
- A chest has 24 places, no weight limit, and costs 10 sticks. (Systems' pick, from [SYS-CARRY-1](../sys-carry-1/SYS-CARRY-1.md), where it is called the storage box)
- A crate (the box he can lift, SYS-CARRY-1) counts like a chest while it stands within 5 m. (Systems' pick)

### What it clashes with

| Clash | What does not fit | My pick |
|---|---|---|
| **The range of a chest** | There are three old numbers: 4 m for chests (9 December), 4.5 m for logs in the game, 5 m now | One number, 5 m, for loose things, logs and chests. The other two go |
| **Chests on another floor** | The game's log rule ignores height. A chest two floors up would count | Straight line with height. A chest one floor up counts, one two floors up hardly ever |
| **Chests behind walls** | The bench reaches through a wall. That looks odd, and he may not know which chest it took from | It counts. Otherwise he must build one big room. The screen says "in the chest" beside the number |
| **Co-op: whose chest** | One player can use up what another one saved | All chests belong to everyone. Another player's pack never counts |
| **Co-op: the same metal twice** | Two players click at once and there is metal for one | The host takes the things at the click, not after the 3 s. The second player's picture turns grey |
| **Raids** | Raiders break the nearest building. A chest is one, and it may hold everything he owns | Broken, it spills everything on the ground. Nothing is lost by that, and it still counts |
| **Building** | He was asked about the bench only. On 11 December he spoke of one rule for crafting and building | Building may take from chests too, within 5 m of the piece he sets. Else he carries wood from the chest to the wall |
| **The ammo box** | The game already has a box he builds, for 2 sticks. It holds only ammunition (`Loop/Grid/GridBuild.cs:26` and `:49`) | It stays its own thing. The bench takes nothing from it. Ammunition is no material |
| **The hauler at night** | "Loot lies until night" would also clear a pile he laid by his own bench | The hauler takes bodies and what fell from them. It never takes what he put down himself, and never anything in his home |

- **What does not clash:** scavengers never open his chests. My page SYS-DAUGHTER-1 already says so. The director has not said yes to that.
- **Logs go in no chest.** They are hauled, not packed. (Decided 16 December) So a chest never replaces the log pile or the sledge.
- **Metal is the risk.** One place holds 20 metal, so one chest could hold 400. The hard part stays the way home, because he still carries only about 17 at once.
- **A chest cannot be carried while it is full.** Otherwise it becomes a second pack. (Systems' pick)
- **A coat or gun with good modifiers could be used up by accident.** The bench never takes such a thing by itself. He must put it in his pack first. (Systems' pick)
- **Things under snow count too.** (Agreed 11 December) A sledge's load beside the bench is meant to count later. (Same talk)

## The four recipes

| Place | He makes | It needs | What it gives | Status |
|---|---|---|---|---|
| 1 | Warm clothes | Coat + 3 cloth, or 6 cloth | The day feels like 0, not −6 | Agreed, in the game |
| 2 | Magazine, 45 rounds | 1 powder + 1 metal | Ammo | Recipe decided, amounts stand-ins |
| 3 | Pickaxe | 4 metal + 2 sticks + 1 leg spike | Opens stone and coal | Machine part decided, amounts stand-ins |
| 4 | Sledge | 4 logs + 6 reeds | Hauls logs and metal | In the game, amounts stand-ins |

The crash holds the coat, 4 cloth and 5 powder. So the clothes are always the first craft.

## Parts and metal

- **Metal comes from wrecks, parts come from machines.** (Decided)
- **Each kind of machine has one part, and only that kind has it.** (Decided)
- **Small machine: a leg spike.** The first body always has one, then one body in 20. It is counted, not by chance. A whole raid of 84 gives 4 if he killed the first patrol before, and 5 if not. (Systems' pick)
- **Charger: a shell plate.** Every charger has one. (Systems' pick)
- **The crashed plane holds 8 metal.** That makes the pickaxe and four magazines. (Systems' pick, new)
- **The part replaces the "machine scrap" that small machines can drop today.** (Systems' pick)
- The big machine is left out. It has its own page, SYS-BRUTE-1.

## Decided on 26 December, noted only

- Killed machines do not vanish. Their bodies are the loot.
- The loot lies until night. Then a hauler collects it. Losing the loot is the only cost.
- My stand-in on top: the hauler visits one place a night, the biggest, and only with 20 bodies or more. So `lies_until` says "hauler comes", not "night".
- Not answered yet: may scavengers take some of it by day? That stays question 1 on [THE-DEAD-1](../raid-tables-1/THE-DEAD-1.md).
- Scavenger robots also come for the loot.
- A taken daughter foundry gives loot and fewer patrols nearby. It may become an outpost.
- The world and the player use one building system. So taking world pieces apart gives material. That is a second source of metal, and its amounts are not on the sheet.
- **One name clashes.** SYS-BRUTE-1 calls the big machine "the Hauler". The night collector has that name now, so the big machine needs another.

## For the coder

Four files hold the same tables: [recipes.csv](recipes.csv), [items.csv](items.csv), [drops.csv](drops.csv), [bench.csv](bench.csv). They follow the rules of [LOADER-FORMAT.md](../sys-sheet-1/LOADER-FORMAT.md). They are **not** part of `numbers.csv`, and the loader does not read them yet.

| File | Columns |
|---|---|
| recipes.csv | recipe, name, way, bench_place, makes, seconds, needs, amount, taken_from, status |
| items.csv | item, name, kind, weight, stack, in_game, name_today, comes_from, status |
| drops.csv | machine, name, part, parts, one_in, first_always, lies_until, status |
| bench.csv | name, what, number, unit, status |

- `recipes.csv` has one row for each thing a recipe needs. Rows with the same recipe and way belong together.
- The clothes have two ways, `coat` and `no_coat`. He needs one of them, not both.
- **The game calls cloth `scrap`.** `name_today` gives the game's name.
- **The magazine has two names.** `CarrySettings.asset` says `rifle_mag`, and `CrashWatchMags.cs` says `magazine`. Settle that first.
- **One shared `component` cannot carry this.** Each machine's part needs its own name: `part_small`, `part_charger`.
- The one place that counts materials today is `LogsByBench()` in `Loop/LoopCraft.cs:364` (read at 3c907c0f7). It ignores height and counts logs only.
- One function should answer "what can this bench reach". The screen and the craft both ask it, so they can never disagree.
- Order I would build in: the bench list from the file, clothes and sledge moved into it, the chest, metal at the crash, the magazine, the leg spike, the pickaxe.
- After a change on the live sheet: download it as xlsx, then run `craft_export.py <file>` in `sys-sheet-1`.

Code facts are read from `survival/sleeper-1` at `fbb1c412a`, unless a line says otherwise. I did not run the game.

## The numbers

On 26 December he agreed to start with rows 1 to 5 and 9 to 11. **The card did not ask him rows 6, 7, 8, 12, 13 and 14.**
| # | Number | Stand-in | If it is higher |
|---|---|---|---|
| 1 | Powder and metal in a magazine | 1 and 1 | Each raid costs more wreck trips |
| 2 | Metal in the pickaxe | 4 | Later stone and coal |
| 3 | Sticks in the pickaxe | 2 | Little changes |
| 4 | Leg spikes in the pickaxe | 1 | He must win a raid first, not only the first patrol |
| 5 | One leg spike in how many bodies | 20, and the first body always | Parts are rarer |
| 6 | Shell plates in one charger | 1 | Nothing yet |
| 7 | Metal in the crashed plane | 8 | He needs no wreck for longer |
| 8 | Logs and reeds in the sledge | 4 and 6, as in the game | A later sledge |
| 9 | Weight of one metal | 20, so about 17 in one trip | More trips, and the sledge matters more |
| 10 | How near the bench a material counts, loose or in a chest | 5 m. The game has 4.5 m, for logs only | He sorts less at home |
| 11 | Seconds to make a thing | 3 | More waiting at the bench |
| 12 | Wood in the bench | 4 pieces of thin dead wood, as in the crash world today | A later first craft |
| 13 | Places in one chest | 24, no weight limit | Fewer chests to build |
| 14 | Sticks in one chest | 10 | He sorts by hand for longer |

The weights of the other things follow SYS-CARRY-1 and need no new answer.

## Questions for the director

Nothing waits for these before the first play.

1. **Does a chest behind a wall count?** My pick: yes. The weak side: it looks a little like magic.
2. **When raiders break a chest, does it spill or is everything lost?** My pick: it spills. The weak side: a raid on his home then costs less.
3. **In co-op, does every chest belong to everyone?** My pick: yes. The weak side: a friend can use up his metal.
4. **Does a chest for 10 sticks with 24 places sound right?** My pick: yes, right after the bench, so he never sorts by hand.
5. **What happens to the loot of a small fight at night?** The hauler does not come for fewer than 20 bodies. My pick: it lies on, so a small win is never taken from him. The weak side: more bodies lie in the world at once.
6. **May building take from chests too?** My pick: yes, within 5 m of the piece he sets.
