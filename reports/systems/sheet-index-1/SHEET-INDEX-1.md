# SHEET-INDEX-1: every number the balance sheet must hold

Paper only. No number was changed and the Google sheet was not touched. Tier 1 only. The code is read at `3c907c0f7`.

![Overview](sheet-index-1.png)

## Weak points first

1. **Only 62 of 446 numbers are the director's.** That counts rows, not decisions: the one-in-five rule fills three rows and the flashbang's price two. 370 are stand-ins and 14 do not exist at all.
2. **121 numbers were never anyone's decision.** They stand in the game's code and nobody has said yes to them. I count them as stand-ins and mark them apart.
3. **31 of the director's 62 are not in the crash world.** Some run in a playground only. The rest are not built.
4. **The game does not have the wind curve he decided.** It still uses an older rule. Before this job I had not seen that.
5. **223 names are my proposals.** The loader's list does not have them. The loader coder may rename them, but once.
6. **The list from the code is not complete.** It holds 43 numbers that I judge he can feel. The code has hundreds more, for pictures, sound and sizes of things.
7. **No page owns those 43, but 22 are quoted on one.** I found those by reading and searching the Systems pages for words. Another page may still quote more of them.
8. **A test scene can hold its own value.** I give the value of the crash world's code. One scene has 2.5 for the weak spot, not 2.
9. **Nothing was run in Unity.** "In the game" means that the number is in the code or the settings of that version.

## How to read it

- [SHEET-INDEX-1.csv](SHEET-INDEX-1.csv) is the index. It has one row for each number, and the loader coder works from it.
- [TABLES.md](TABLES.md) shows the same rows as tables to read.
- [CODE-ONLY.csv](CODE-ONLY.csv) is the second short list, with file and line.

Each row has a table, key, value, unit, source page and mark. Four more columns help:

| Column | What it says |
|---|---|
| name | `on`: the loader's list has it today (108). `tab`: on the sheet, but not in that list (115). `new`: on no tab, my name for it (223) |
| mark | DECIDED, STAND-IN or MISSING. A stand-in says whose it is: the Lead's, Systems', or the game's code |
| words | His words, or the memory note or DECISIONS line. For a stand-in, what is decided about it and what is not |
| in_game | `yes`: in the code of the crash world. `playground`: runs only in a test scene. `no`: not built |

| Table | Decided | Lead's | Systems' | The code's | Missing | All |
|---|---|---|---|---|---|---|
| World | 5 | 1 |  | 14 |  | 20 |
| Cold | 2 | 1 |  | 6 |  | 9 |
| Fire | 2 |  | 3 | 15 |  | 20 |
| Food | 4 |  | 16 | 5 |  | 25 |
| States | 3 |  | 3 | 6 |  | 12 |
| Player | 3 | 1 |  |  |  | 4 |
| Pack | 6 |  | 77 |  |  | 83 |
| Guns | 3 |  |  | 5 |  | 8 |
| Finds | 6 |  | 14 | 7 |  | 27 |
| Building | 6 |  | 4 | 7 |  | 17 |
| Crafting |  |  | 12 | 2 |  | 14 |
| Gear | 5 |  | 24 |  | 6 | 35 |
| Enemies | 2 |  | 6 | 16 |  | 24 |
| Tiers | 2 | 1 |  |  |  | 3 |
| Patrol |  |  | 1 | 4 |  | 5 |
| Sleeper | 3 | 1 | 1 | 7 | 1 | 13 |
| Raid |  |  |  | 24 |  | 24 |
| Raid curve | 3 |  | 29 |  | 5 | 37 |
| Watcher | 4 |  | 20 |  |  | 24 |
| Attention | 2 |  | 8 | 2 | 1 | 13 |
| The dead |  |  | 19 | 1 | 1 | 21 |
| Ice | 1 |  | 7 |  |  | 8 |
| **All** | 62 | 5 | 244 | 121 | 14 | 446 |

## The 14 numbers that are missing

| Key | What | What is known |
|---|---|---|
| `raise.siege3_start` | Sleeper siege, tier 3: starts at level | Empty on the sheet |
| `raise.factory_start` | A running factory at home: starts at level | Empty on the sheet |
| `raise.shoot_start` | Shooting a lot: starts at level | Empty on the sheet |
| `raid.siege3_pace` | Tier 3 and up: how fast the waves speed up while the core thaws | Nobody has put a number on it |
| `raid.ring3_from_m` | Ring 3 and farther: where each starts, and what comes there | Nobody has put a number on it |
| `att.factory` | A running factory at home raises it by | Progress, but also home. A question for the director |
| `gear.binoculars` | Binoculars: price | He asked for them after the sleeper play, memory/sleeper-play-1-12-24 |
| `gear.boss_reward` | What each boss gives | The kind is decided, no number exists |
| `gear.grade_share` | How often each grade drops: normal, rare, special, unique | The kind is decided, no number exists |
| `gear.modifier_size` | How big a modifier on a found thing is, by grade | The kind is decided, no number exists |
| `gear.modifier_count` | How many modifiers each grade carries | The kind is decided, no number exists |
| `gear.part_effect` | What each machine's part does in a gun, in numbers | The kind is decided, no number exists |
| `dead.d_makes` | What each of the eight daughters makes, and how much | Asked in SYS-DAUGHTER-1 |
| `sleeper.back_days` | A raided sleeper comes back, elsewhere, after | That they come back is decided, memory/sleepers-many-and-respawn |

## List 1: two places give it differently (28)

| Number | One place | The other | What the index holds |
|---|---|---|---|
| Wind on high ground | Decided: +0.05 m/s a metre from 20 to 50 m, then flat | The game: +3.3% each 10 m, up to double | Both rows, marked. The game waits for the decided one |
| Thaw of the first sleeper | The crash world: 120 s | SwarmSleeper.cs and the siege scene: 180 s | 120 |
| A log burns for | Decided: 7 minutes | The sheet's own rule today: about 57 minutes | 7 |
| Rifle magazines he can carry | Decided: no cap, 6 in a place | The sheet: 6 in all, and 'not built'. It is built | No cap. The row `rifle.most_spare` goes |
| Magazines at the sleeper | The sheet and the game: box of 10 | A case stops filling him at 6 | Both. They are two rules, but he can meet them as one |
| When the big one comes | Tab Enemies: every 6th machine | Tab Raid curve: one after every 5 small | Both say the same. Keep one row, the Raid curve's |
| Small machine: bite | A raid: 14 | A patrol: 8 | Both. Decided is one health and one bite time, and the game has that. The hurt is not decided |
| Small machine: health | The sheet and the game: 20 | The tier draft and SYS-VEHICLE-1: 40 | 20 |
| Machine bite, each tier | The sheet: x1.2, 'agreed' | The note of his six answers: not named | 1.2 as the Lead's stand-in |
| Number of tiers | Tab Tiers: 8 | Decided 25 Dec: 4 biome tiers | No row. Tier 2 and up is left out here |
| Set free from the light | Decided 23 Dec: 30 s behind rock, 60 s in trees | Raid levels: from level 1 he is free in 10 and 20 s | The falling rate, 2 and 1 a second. The times then hold from 60 |
| Attention when it has found him | SYS-WATCH-1 and the game: 60 | Raid curve: level 1 starts at 20 | Both. The curve's needs a yes first |
| Waves of a raid | The game: 9 set waves | SYS-WATCH-1: 5 waves. Raid curve: by level | The game's and the curve's. SYS-WATCH-1's are out |
| Price of the bench | SYS-GEAR-1 and SYS-COST-1: 12 sticks | CRAFT-1 and the crash world: 4 pieces of thin dead wood | Both rows. He is already asked |
| How far the bench reaches | CRAFT-1: 5 m | The game: 4.5 m for logs, 2.8 m to use it | 5 |
| Making a thing takes | CRAFT-1: 3 seconds | The game: at once | 3 |
| Cloth at the crash | The plan: 4 | The Level Designer's ask: 1 | 4 |
| A chute crate holds | SYS-FINDS-1: 1 magazine, 1 tin | SYS-SMALL-FINDS-1: 1 powder, 1 tin, 3 cloth | The later page |
| The dead soldier's camp holds | SYS-FINDS-1: 1 rifle magazine, 2 matches, 1 cloth | SYS-SMALL-FINDS-1: 1 powder in its place | The later page |
| Cold tin works for | SYS-FOOD-2: 90 s | The code: 45 s | 45, what the code does |
| Cold ration bar | SYS-FOOD-2: +1 a second for 90 s | The code: +1.5 for 75 s | The code's |
| Hot ration bar | SYS-FOOD-2: +2 a second | The code: +1.5 | 1.5, the code's |
| Cold officer's ration works for | SYS-FOOD-2: 240 s | The code: 120 s | 120, what the code does |
| Healing from cold food | SYS-STATE-1: 0.2 health a second | The code: 0.4, hot or cold | 0.4 |
| Pond ice at the shore | SYS-ENV-1 and the ice playground: 6 cm | SYS-ENV-1 on the game's own scene: 7.5 cm | 6 |
| Matches in one place | SYS-CARRY-1: 50 | The loop's code: 20 | 50, the pack's own list |
| The oil can holds | Decided: 10 litres | The older fire scene: 3 litres | 10 |
| Sticks in one place | Decided: 50 | The loop's code: 10 | 50 |

**Names that clash:**

- "Hauler" is the name of two machines: the one that clears bodies, and the big one that carries gear.
- The rifle magazine is `rifle_mag` in the pack and `magazine` elsewhere.
- Cloth is called `scrap` in the code, and scrap metal is another thing.

## List 2: in the game's code, owned by no page (43)

These stand in the game today. Nobody has chosen them. 22 are quoted on a page, which only repeats what the code does. The other 21 are on none that I found. The second patrol is there but switched off.

| Proposed key | What | Value | Unit | Where | Quoted on | Note |
|---|---|---|---|---|---|---|
| `rifle.weak_x` | A hit on the weak spot counts | 2 | times | `LoopGun.cs:59` | SYS-FINDS-2.md | He fights with it today |
| `rifle.spread_deg` | Rifle: spread of the first shot | 0.5 | ° | `LoopGun.cs:63` |  |  |
| `rifle.bloom_deg` | ... each shot adds | 0.25 | ° | `LoopGun.cs:63` |  |  |
| `rifle.bloom_most_deg` | ... at most | 4 | ° | `LoopGun.cs:63` |  |  |
| `gun.range_m` | A round reaches | 90 | m | `LoopGun.cs:59` |  |  |
| `axe.reach_m` | Axe: reach | 2.6 | m | `LoopGun.cs:65` |  | SYS-COST-1 names 2.6 for something else |
| `axe.swing_s` | Axe: one swing | 1.5 | seconds | `LoopGun.cs:65` | SYS-COST-1.md |  |
| `stamina.run_s` | Running takes | 1.667 | stamina a second | `MoveSettings.asset:81` | SYS-FOOD-1.md | 60 s of running from full |
| `stamina.rest_s` | Standing gives back | 5 | stamina a second | `MoveSettings.asset:75` | SYS-CLIMB-1.md |  |
| `stamina.walk_s` | Walking gives back | 2 | stamina a second | `MoveSettings.asset:76` |  |  |
| `stamina.wait_s` | ... but first waits | 2 | seconds | `MoveSettings.asset:77` | SYS-CLIMB-1.md |  |
| `stamina.again_at` | Out of breath until | 30 | stamina | `MoveSettings.asset:80` | SYS-STATE-1.md | The white mark on the glass is approved at 30 |
| `stamina.swing` | A work swing takes | 2.25 | stamina | `MoveSettings.asset:84` | SYS-COST-1.md |  |
| `stamina.strike` | A strike on a tree takes | 2 | stamina | `LoopSettings.asset:16` |  |  |
| `stamina.fire_x` | Near a fire it comes back | 2 | times | `MoveSettings.asset:86` | SYS-STATE-1.md |  |
| `climb.hold_s` | Hanging on a wall takes | 2 | stamina a second | `FreeClimbSettings.asset:10687` | FIRST-TABLE.md | SYS-CLIMB-1 has the changes, not this start number |
| `climb.move_s` | Climbing takes | 6.5 | stamina a second | `FreeClimbSettings.asset:10688` | FIRST-TABLE.md | As above |
| `climb.leap` | A leap on the wall takes | 12 | stamina | `FreeClimbSettings.asset:10689` | FIRST-TABLE.md |  |
| `health.limp_at` | Under this health he goes slower | 60 | health | `LoopNight.asset:126` | SYS-WRECK-3.md |  |
| `health.limp_x` | ... at | 0.7 | times | `LoopNight.asset:109` | SYS-WRECK-3.md |  |
| `health.crawl_at` | Under this health he hardly moves | 25 | health | `LoopNight.asset:127` | SYS-WRECK-3.md |  |
| `health.crawl_x` | ... at | 0.3 | times | `LoopNight.asset:110` | SYS-WRECK-3.md |  |
| `cold.shiver_at` | He shivers, and aims worse, under | 45 | warmth | `LoopNight.asset:106` | SYS-WRECK-5.md |  |
| `wall.health` | A wood wall holds | 60 | health | `GridBuild.cs:49` |  | With the next row: one machine is through in 10 s |
| `swarm.gnaw_s` | One machine takes from a wall | 6 | health a second | `SwarmLife.cs:41` |  |  |
| `swarm.reach_m` | A machine bites from | 1.35 | m | `SwarmLife.cs:24` |  |  |
| `swarm.next_s` | A dead hunter's place is taken after | 1.5 | seconds | `SwarmLife.cs:27` |  | How fast the pressure comes back |
| `swarm.to_fire` | Machines that do not hunt: share that go for his fire | 0.45 | share | `SwarmLife.cs:32` |  |  |
| `swarm.to_wall` | ... for his walls | 0.35 | share | `SwarmLife.cs:32` |  |  |
| `swarm.to_guard` | ... that guard the core | 0.2 | share | `SwarmLife.cs:32` |  |  |
| `charger.sees_from_m` | Charger: charges from | 20 | m | `SwarmBreaker.cs:21` |  |  |
| `charger.runs_m` | Charger: runs at most | 34 | m | `SwarmBreaker.cs:23` | SYS-VEHICLE-1.md |  |
| `charger.rest_s` | Charger: open after a miss for | 2.2 | seconds | `SwarmBreaker.cs:24` |  | His time to shoot the core |
| `charger.stun_s` | Charger: open after hitting a wall or rock for | 2.5 | seconds | `SwarmBreaker.cs:30` |  | As above |
| `charger.down_s` | He lies on the ground after its hit for | 1.8 | seconds | `SwarmBreaker.cs:27` |  |  |
| `core.blast_kill_m` | The last pulse kills within | 8 | m | `SwarmSleeper.cs:41` | SYS-RAID-DAY-1.md |  |
| `core.blast_push_m` | ... and throws within | 16 | m | `SwarmSleeper.cs:41` | SYS-RAID-DAY-1.md |  |
| `patrol2.hour` | Second patrol comes at | 22.5 | clock hour | `CrashWatchSettings.cs:148` |  | Switched off in the code, so he does not meet it today |
| `patrol2.machines` | Second patrol: machines | 7 | machines | `CrashWatchSettings.cs:148` |  | Switched off. His word for the first night is 3 to 5 |
| `patrol.last_hour` | No patrol comes after | 23.5 | clock hour | `CrashWatchSettings.cs:149` | START-HOUR.md | Nothing attacks after midnight is decided |
| `search.hold_s` | Searching a body takes | 1.5 | seconds | `CrashWatchSettings.cs:108` | SYS-WRECK-1.md |  |
| `wood.fist_x` | Bare hands on a thin tree, times the axe's time | 3 | times | `LoopSettings.cs:13` |  |  |
| `sledge.logs` | A sledge takes | 4 | logs | `LoopSettings.cs:119` | SYS-CARRY-1.md | SYS-CARRY-1 says 4 loads |

**Three that matter most, in my view:**

- **A wood wall holds 60 health and one machine takes 6 a second.** So one machine is through a wall in 10 seconds. Every building price stands on that.
- **A dead hunter's place is taken after 1.5 seconds.** That sets how hard a siege presses, and the raid curve does not know it.
- **Under 60 health he walks at 0.7, and under 25 at 0.3.** The small machine bites 14, so three bites already slow him down.

## Left out on purpose

- Vehicles, the rail and turrets, because they are outside tier 1.
- Tier 2 and up, except the three steps on the tab Tiers.
- Weapon modifiers' first shares of 19 December. CRAFT-1 and SYS-GEAR-1 do not use them.
- Costs that the sheet counts by itself. A counted number needs no row.
- Numbers of the land, which are the Level Designer's: size of the world, tiers and sub-biomes, bare fields up to 170 m, sleepers 30° apart, the small wreck at 80 to 110 m.
- Numbers for pictures, sound and the size of things.

## For the loader coder

- Take the rows with the name `on` first. They are what the loader reads today.
- An empty value means MISSING. Do not fill it with 0.
- `rifle.most_spare` has the value `no cap`. Do not load it as a number. The code still uses its own 6 to top him up at a case, and that is the row `crash.case_fills_to`.
- `att.look` is a formula, the same number as level 1. `big.every` repeats the Raid curve. Neither should become a second number to tune.

## Questions for the director

None that must be answered now. The 14 missing ones come up with the pages that own them.

**For the Lead, one:** do the 43 numbers of list 2 go onto the sheet? My pick is yes, as a tab of their own, marked "nobody decided". The cost is 43 more rows for him to look past.

## How it was checked

`python -B index.py` stops if a key comes twice, a decided row has no source, a named note or page is missing, a quoted line is not on its page, or a value from the code differs from the code. For many page rows it also looks for the value on the page. It does not check that a memory note says the number. The Checker read all the decided rows against the notes. List 1 is written by hand. The rows that skip that search were copied by hand or come from the sheet's own scripts.
