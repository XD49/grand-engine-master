# CRAFT-1: the bench and the first four recipes

26 December 2026, Systems Designer. A proposal on paper. Nothing was built and nothing was played. No code until the director has played the combined world.

![The four recipes on one sheet](CRAFT-1_sheet.png)

The numbers are on the tab **Crafting** of the [Balance sheet v1](https://docs.google.com/spreadsheets/d/1iL-MVWK9eMLzx71ly6Z1ksvslRIl-EoKffEMy6at3Kg/edit#gid=777003). Every number is a stand-in, except the cloth, which he agreed on 25 December. Version 2, after the Checker's notes.

## Weak points

- **Only the clothes can surely be made in the crash world today.** The magazine and the pickaxe need metal, and no place there gives metal. So the first job is a source of metal, not a recipe.
- **The pickaxe has nothing to open yet.** Stone and coal cannot be mined in the crash world.
- **I did not check that reeds grow in the crash world.** Without them there is no sledge.
- **The magazine is hardly needed.** The box at the sleeper holds 10, and my own count of one raid is 8 to 10 shot. So the craft matters only if that box gives less.
- **The charger's part has no use in these four recipes.** He will pick up a thing that does nothing.
- **"Until night" is the Lead's reading.** The director's own words were "loot stay until day". Please confirm it.
- **I do not know how many bodies can lie at once.** CORPSE-COUNT-1 has not reported. If bodies must go early, the part has to stay without its body.

## The bench

- He makes tools and clothes at the bench, not anywhere. (Decided) By hand he makes only the axe and the bench, as in the game today.
- He clicks the picture. (Decided, UI-BENCH-3) The 3 s is a stand-in. Today the clothes are made at once.
- Materials count from his pack and from 5 m around the bench. Wood in a fire never counts. (Systems' pick. Today only logs count, within 4.5 m, and the reeds only from the pack.)
- The bench costs 4 pieces of thin dead wood in the crash world. (In the game: `LoopSettings.cs:98`, `LoopCraft.cs:326-327`, read at fbb1c412a, not run.) Corrected: this page said 12 sticks. Those count only in the playground scenes, where the stick rules are on.
- The reason to come home: metal is heavy, and only the bench turns it into something.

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
- A hauler collects them, only at night. That all loot lies until night is not confirmed. Losing the loot is the only cost.
- Scavenger robots also come for the loot.
- A taken daughter foundry gives loot and fewer patrols nearby. It may become an outpost.
- The world and the player use one building system. So taking world pieces apart gives material. That is a second source of metal, and its amounts are not on the sheet.
- **One name clashes.** SYS-BRUTE-1 calls the big machine "the Hauler". The night collector has that name now, so the big machine needs another.

## For the coder

Three files hold the same tables: [recipes.csv](recipes.csv), [items.csv](items.csv), [drops.csv](drops.csv). They follow the rules of [LOADER-FORMAT.md](../sys-sheet-1/LOADER-FORMAT.md). They are **not** part of `numbers.csv`, and the loader does not read them yet.

| File | Columns |
|---|---|
| recipes.csv | recipe, name, way, bench_place, makes, seconds, needs, amount, taken_from, status |
| items.csv | item, name, kind, weight, stack, in_game, name_today, comes_from, status |
| drops.csv | machine, name, part, parts, one_in, first_always, lies_until, status |

- `recipes.csv` has one row for each thing a recipe needs. Rows with the same recipe and way belong together.
- The clothes have two ways, `coat` and `no_coat`. He needs one of them, not both.
- **The game calls cloth `scrap`.** `name_today` gives the game's name.
- **The magazine has two names.** `CarrySettings.asset` says `rifle_mag`, and `CrashWatchMags.cs` says `magazine`. Settle that first.
- **One shared `component` cannot carry this.** Each machine's part needs its own name: `part_small`, `part_charger`.
- Order I would build in: the bench list from the file, clothes and sledge moved into it, metal at the crash, the magazine, the leg spike, the pickaxe.
- After a change on the live sheet: download it as xlsx, then run `craft_export.py <file>` in `sys-sheet-1`.

Code facts are read from `survival/sleeper-1` at `fbb1c412a`. I did not run the game.

## The numbers for one card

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
| 10 | How near the bench a material counts | 5 m. The game has 4.5 m, for logs only | He sorts less at home |
| 11 | Seconds to make a thing | 3 | More waiting at the bench |
| 12 | Wood in the bench | 4 pieces of thin dead wood, as in the crash world today | A later first craft |

The weights of the other things follow SYS-CARRY-1 and need no new answer.

**One question for the same card:** does the loot lie until night falls, or until the next day? My pick: until night, because then he must choose between the loot and the way home.
