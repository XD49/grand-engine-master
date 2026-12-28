# SYS-SHEET-PLAN-1: one spreadsheet that runs the balance

Systems, 25 Dec 2026, version 4, after the Checker's notes. A plan, for the director's yes. **No sheet is built.** Picture: `SYS-SHEET-PLAN-1_sheet.png`. Sums: `plan_sums.py`. Today's numbers were read in the code of the build he played (`survival/sleeper-1`, 923aeb373). Nothing was run.

**The plan in one line:** he changes a number in a Google Sheet, the formulas update the rest, one file goes into the game, and the game reads its numbers from that file.

## Weak points first

1. **The sheet holds the numbers, not the rules.** How cold drains warmth is code. The sheet needs a copy of that rule to show him results. If a coder changes the rule, the sheet is wrong and looks right. My way out: the game prints a few results, such as "minutes until he freezes", and a check compares them with the same cells in the sheet.
2. **It cannot tell him what is fun.** It also cannot know how often a person hits. That stays a guess in a cell until he plays.
3. **Loading is not one click at first.** He downloads one file and presses one button (section 5).
4. **The first version adds nothing he can feel.** It is coder time spent on moving numbers. I cannot say how much.
5. **I may have missed some places where numbers live.** I read the code for the first groups only.

## 1. Which numbers go in first

The Lead's list, with three things added. About 80 numbers (my estimate).

| Group | Examples | |
|---|---|---|
| Cold and clothes | air by day, coat +3, made clothes +6 | Lead's list |
| Fire and wood | how long a log burns, what wind takes | Lead's list |
| Rifle and ammo | damage 10, magazine 45, **magazines in a pack slot 6** | Lead's list |
| First raid | nine waves, their times and sizes | Lead's list |
| First sleeper | thaw 120 s, breaker, most alive at once | Lead's list |
| **World** | day 20 min, night 10 min, wind | **Added:** cold and fire both need them |
| **Finds and recipes** | five ammo cases, **magazines in a case 1, a case fills him up to 6** (more if he holds F), 3 cloth for the clothes | **Added:** they decide his ammo, and the clothes are the next craft |
| **Tiers** | x1.3 health a tier | **Added:** only tier 1 goes to the game now; tiers 2 to 8 are shown in grey |

**Left out for now:** walking, climbing, the Watcher, looks, sound, walls, food, vehicles. They move in later, one group at a time.

## 2. The tabs

Yellow cells are his to change. White cells are formulas. Each row is one thing.

| Tab | A row is | Worked example |
|---|---|---|
| World | one fact about day, night or weather | Night: **10 min** |
| Cold | one piece of clothing, or one place and hour | Flat ground by day, no clothes: feels **-6**. Loses 0.104 x 6 = 0.62 warmth a second. A full bar of 100 lasts **160 s** |
| Fire | one fuel | Log: **7 min** in still air. In the hull on a 6 m/s night the walls stop 85% of the wind, so 0.9 m/s is left: 7 / (1 + 0.25 x 0.9) = **5.7 min**, so 2 logs for the night. (7 is the approved number, not today's: see the order of work) |
| Guns | one gun | Rifle: damage **10**, magazine **45**, **6** magazines in a pack slot (the Lead's reading of his "until 6", his to set). No cap on how many he carries |
| Finds | one place or one recipe | Ammo case at the crash: **5** cases, 1 magazine each. All rounds: 43 + (1 + 5) x 45 = **313**. The 6 spare fill 1 slot |
| Enemies | one enemy | Swarm machine: health **20** on tier 1 |
| Raid | one wave | Wave 7: at **96 s**, **13** machines. 53 have come by then |
| Sleeper | one sleeper | First sleeper: thaw **120 s** |
| Tiers | one tier, 1 to 8 | Tier 3: health x1.3 x1.3 = **x1.69** |
| To game | one number for the game; all formulas, he never types here | `swarm.health`, 20, lowest 1, highest 500 |

**One formula across three tabs.** Hits to kill = health (Enemies) x 1.3 for each tier (Tiers) / damage (Guns), rounded up.

| Tier | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 |
|---|---|---|---|---|---|---|---|---|
| Machine health | 20 | 26 | 34 | 44 | 57 | 74 | 97 | 125 |
| Rifle damage, better in tiers 2, 4 and 6 | 10 | 17 | 17 | 29 | 29 | 49 | 49 | 49 |
| Hits, with the gun he arrives with | 2 | 3 | 2 | 3 | 2 | 3 | 2 | 3 |
| Hits, once he has the tier's own gun | 2 | 2 | 2 | 2 | 2 | 2 | 2 | 3 |

**This already shows something.** Both growth numbers were agreed on 19 December as a first try, for six tiers. Tiers 7 and 8 are my own stretch of the same rule. Together they nearly cancel: a machine takes 2 or 3 body hits on every tier. If health starts at 40 it is 4 to 6 hits, and just as flat. He would hardly feel the tiers through machine health. That is for later, not for now.

## 3. Where the sheet lives

| | For | Against |
|---|---|---|
| **Google Sheet (my pick)** | He already works in one. Opens at home, at the office and on the phone. Keeps its own history. A Claude session can read it for him | Needs internet. The game cannot open a private sheet, so a file must be downloaded |
| Excel file in the project | Works offline. No download step. Saved together with the code | He must fetch the newest copy on each PC. Two people's changes cannot be joined, one is lost. Poor on the phone |

It is a new sheet, separate from the Ultimate Board. **It stays private.** An open link would make loading easier, but anyone with the link could read it.

A copy of the exported file is kept in the project. So every build has its own numbers, and an old build can be played with its old numbers.

## 4. How the game loads it

- **The form:** one plain text table (CSV) of the "To game" tab. Each row: name, value, unit, lowest, highest. One extra row holds the date.
- **Where it lands:** one file in the project, for example `GrandEngine/Assets/_Survival/Balance/numbers.csv`. The coder picks the final place.
- **When:** the game reads it at the start of Play, last, after everything else has set its values. Nothing may overwrite a loaded number afterwards.

| Fault | What the game does |
|---|---|
| A number is not moved into the sheet yet | Keeps its own value and lists it as "not in the sheet" |
| A number that was in the sheet is gone | Refuses the new file, keeps the last good one, names the number |
| A cell is empty, an error, or outside lowest and highest | The same: refuses the file and names the row |
| The sheet has a name the game does not know | Loads the rest and shows the name, probably a typing mistake |

**What the coder needs from the sheet:** names that never change, plain numbers without units in the cell, one unit per row, and lowest and highest for each. I deliver these.

## 5. How he changes a number

1. He opens the sheet and changes a yellow cell, for example machine health from 20 to 30.
2. The white cells change at once: a machine now takes 3 body hits, not 2, and the later tiers move with it. A result outside its limits turns red.
3. He opens the tab "To game" and picks File, Download, CSV.
4. In Unity he presses one button, "Load the numbers". It shows what changes, old and new: "machine health 20 -> 30".
5. He presses Play. The test panel shows the date of the numbers in use.

**Or he says "load the sheet" to the Lead,** and a session does steps 3 and 4.

**The sliders in the game stay, for trying.** A slider value is lost when Play stops. If he likes it, he types it into the sheet.

## 6. What it replaces

**Today one number can have several homes.** Three examples:

| Number | Its homes today |
|---|---|
| Swarm machine health | 40 in `SwarmRig`, 20 in `FirstRaid`, 20 for the patrol and 20 for the raid in `CrashWatchSettings`, 40 in the tier draft of 19 December |
| Spare rifle magazines | 6 in `LoopGun`, 6 in `CrashWatchSettings`, 12 in `FirstRaid`. All three are caps, and the cap is gone since 25 Dec: these go away, and the slot size takes their place |
| How long a log burns | He approved 7 minutes. The code I read for SYS-COAL-2 gives about 50 |

| Group | Where it lives now (under `_Survival/`) |
|---|---|
| World | `FireScene/Settings/NightDaySettings.asset` (day 20, night 10), `Loop/Settings/LoopNight.asset` (wind, night air). `One/Settings/OneDaySettings.asset` holds a copy that the sleeper world does not use |
| Cold | `Loop/Settings/LoopNight.asset` (day air 0.5, and 0.104, which overrides the start value in `Fire/Cold.cs`), `Camp/CampSettings.cs` and `Camp/FrozenDead.cs` (6.5 colder, clothes +6), `CrashWatchSettings.cs` (coat +3) |
| Fire and wood | `Fire/WoodFire.cs`, `Camp/CampSettings.cs` (wood lasts x3), `Camp/WindShelter.cs`, and copies saved in scenes |
| Rifle and ammo | `Loop/GunPlay/LoopGun.cs`, `CrashWatchSettings.cs`, `Swarm/FirstRaid.cs`, `Loop/Grid/GridBuild.cs` (the ammo box) |
| Raid and sleeper | `Swarm/RaidClock.cs`, `Swarm/SwarmSleeper.cs` (the older waves), `Swarm/FirstRaid.cs`, `CrashWatchSettings.cs` |
| Enemies | `Swarm/SwarmRig.cs`, `Swarm/SwarmBreaker.cs`, `CrashWatchSettings.cs` |
| Finds | `CrashWatchSettings.cs`, `Camp/FrozenDead.cs`, `Items/Resources/ItemTable.asset` |
| An old test scene | `Survival_IcePlay.unity` saves its own health, damage, magazine and spares. It matters only if that scene is still used |
| Papers | My pages, `sys-carry-1/weights.csv`, `tools/balance/tiersim/tiers_draft1.json` |

**The rule:** when a number moves into the sheet, its other homes are removed or read the sheet's value. My pages then point to the sheet and are only history.

## Order of work, after his yes

1. I build the sheet with the eight groups and fill in today's numbers, also where a newer number is approved. A log starts at about 50 minutes. Approved numbers that are not in the game yet stand beside them in their own column.
2. A coder loads **one** number, machine health, from the sheet to Play. This proves the road.
3. The other groups move over, one at a time. After each, a check shows the game plays with the same numbers as before.
4. Only then do the approved numbers go in, such as 7 minutes for a log. After that he changes what he likes.

## Questions for the director

1. **Google Sheet, private, with one download and one button?** My pick: yes.
2. **Is this first list right (section 1)?** My pick: yes, and nothing more until he has changed one number and seen it in Play.
3. **Machine health on tier 1: 20 or 40?** The table he agreed on 19 December starts at 40. The raid he liked has 20. My pick: 20, because that is the raid he played.
