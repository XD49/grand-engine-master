# SYS-SHEET-1: the balance sheet, version 1

25 December 2026. Built as [the approved plan](../sys-sheet-plan-1/SYS-SHEET-PLAN-1.md) says.

**The sheet:** [Balance sheet v1](https://docs.google.com/spreadsheets/d/1iL-MVWK9eMLzx71ly6Z1ksvslRIl-EoKffEMy6at3Kg/edit) in the director's own Google Drive. Only the director can open it.
**For the coder:** [LOADER-FORMAT.md](LOADER-FORMAT.md), one page. The file itself is [numbers.csv](numbers.csv).

![Before and now: the repeated rows](SYS-SHEET-1_picture.png)

**Version 3, 25 December (SYS-SHEET-2).** The director opened the sheet and saw many repeated rows of the same variable. They are out of his tabs now. The link is the same.

**Version 4, 25 December.** The director decided: **one number.** A machine on patrol has the same health and the same time between bites as in the raid. See [below](#one-machine-one-health).

**The start hour, 25 December.** The play now starts at 20:00, by the director's ruling. `world.start_hour` is 20, it was 12. The sheet takes 19 to 21 only: a safety limit, not a balance choice. [START-HOUR.md](START-HOUR.md) says where it lives and which hours are safe.

## What the loader's coder found

The game can now read the file, on the branch `survival/sheet-load-1`. It is not in the play build yet. Its coder measured three things in bot runs (25 December):

| What | The sheet said | Now |
|---|---|---|
| Cloth for the clothes without the coat | Nothing: I had missed it | New row `clothes.cloth_no_coat`, **6** as in the game. It is the price from the clothes plan, and the director agreed to it on 25 December |
| Seconds between bites, 1.1 | It read like the usual time | It is the least time allowed. One machine alone bit about every **3.3 s**. The row says so now |
| A log's flame, 56.8 minutes | It did not say how big the fire is | Measured **56.84** in a full fire. With only two burning neighbours it was **60.96** |

No value was changed.

## One machine, one health

- **The game does not do it yet.** It still holds two numbers each, today equal. The loader must write the one number to both places. Its coder was told before the file changed.
- **Nobody has run it.** `check.hits_small`, run once in the raid and once on patrol, proves the health only.
- **No result proves the time between bites.** The raid's can even be lost without a sign, because the patrol puts an old value back when the raid starts. The Checker found it. The format page now names the trap and a test by hand.

| | Raid | Patrol | Names now |
|---|---|---|---|
| Health | 20 | 20 | One: `swarm.health` |
| Seconds between bites, at least | 1.1 | 1.1 | One: `swarm.bite_every_s` |
| Bite | 14 | 8 | Still two: `swarm.bite` and `patrol.bite` |

- Three names are gone: `patrol.health`, `patrol.bite_every_s` and the result `check.hits_patrol`, which only said the same as `check.hits_small`.
- No value was changed. The sheet now has 101 numbers and 21 results.
- From now on, a change to the raid's health also changes the patrol, the first machines he meets.

## The repeated rows

**Still open:**

- **Four grey tabs at the end still show the same names again.** The game's list, the coder's check and the old copies need them. He never has to open them.
- **I guess which rows he meant.** His words name no tab. I moved every kind of repeat I found.

**What was repeated, and why:**

| Where | Rows | Why they were there | Now |
|---|---|---|---|
| Homes | **66** of 168 were a name again | The game's files hold old copies of 102 numbers. I had listed every copy | Only the 66 copies stay, in the grey tab Old copies. Each name shows once there |
| Enemies | **4** looked like doubles | The same small machine, once in the raid and once on patrol: health, bite, time between bites, hits to kill | Health and time between bites are one row each now. The patrol's bite, another number, is in the new tab Patrol |
| Sleeper | **2** looked like the raid's | Most alive, and when the charger comes. They do nothing in this play | They stand under "Not used in this play" |
| Cold, and a few more | Some rows had the same words | Two different results had one label | Each has its own words |

- **Now each number of the game stands once** in World, Cold, Fire, Guns, Finds, Enemies, Raid, Patrol and Sleeper. It is the value the play build uses.
- **No two rows there say the same words.** The test checks both.
- **No number of the game was changed.** `homes.csv` has the same places and values. In `numbers.csv` one result was wrong and is corrected, see [below](#the-log-in-the-wind).

## The log in the wind

The loader's coder doubted `check.log_flame_hull_min`. The doubt was right: the sheet was wrong, not the game.

- I had left out a rule: **wind also feeds the fire**, so the wood goes faster (`windFeed`, 0.6, in `WoodFire.cs`).
- I had also let 15% of the wind through full walls. That share is for the felt cold. **For the wood, full walls stop all wind.**

| One split log, whole and lit | The sheet said | Right |
|---|---|---|
| Behind full walls at night | 46.4 minutes | **56.8**, the same as in still air |
| In the open, night wind, in a big fire | 22.7 minutes | **15.7** |

- In a small fire the wind feeds less, so the open log lasts longer, up to about 23 minutes.
- **The crash hull is not a full wall.** The night runs measured a flame shelter of 0.97 there. A log in the hull lasts about 54 minutes, so a run there will not give 56.8.
- It is a result, not a setting. The coder was told before the file changed.
- It is still read from the code. The game's own run has not confirmed it.

## Weak points first

- **It does not change the game yet.** The loader is a coder's job.
- **I did not run the game.** All numbers and rules are read from the code and the scene files of the play build, `survival/sleeper-1` at 1f88dd04e.
- **The sheet holds its own copy of each rule.** So it can be wrong while it looks right. Two checks catch that, see below. The better one needs the game to print 21 results, and nothing prints them yet.
- **Which copy of a number counts is my reading of the code.** The loader must read each number back in Play to prove it.
- **The hits count body hits that land.** How often he misses is not known.
- **"Approved" fire times shorten all wood by one share.** Only the 7 minutes for a log is the director's. Kindling would then flame for 9 seconds, and that is probably too short.
- The local copy, [sheet_v1.xlsx](sheet_v1.xlsx), is only a spare. It will fall behind once the Google Sheet is changed.

## What is in it

| Tab | What |
|---|---|
| Start here | The colours, what to try, what is out of range now |
| World, Cold, Fire, Guns, Finds, Enemies, Raid, Patrol, Sleeper | Each number once: today's in yellow, the planned one in blue beside it, lowest and highest. Below: what follows from it |
| Tiers | Tiers 1 to 8. Only tier 1 is in the game |
| Raid curve | Empty tables for the new raid, for the director to fill. Not in the game and not sent to it: [RAID-CURVE.md](RAID-CURVE.md) |
| Gear tier 1 | A proposal: what he can make in tier 1, the price, and how many sieges and trips that takes. Not in the game and not sent to it: [SYS-GEAR-1.md](../sys-gear-1/SYS-GEAR-1.md) |
| To game | The 101 numbers and 21 results the game reads |
| Check | The 21 results, with a place for the game's own |
| Old copies | 66 old copies in the game's files that the game does not use |

The last four tabs are grey. They are not for tuning. All 168 places, with the one that counts, are in [homes.csv](homes.csv).

- **The big one** is in Enemies, Raid and Tiers, in blue. With today's 20 it has 60 health and takes 6 body hits. The whole raid of 84 has 14 of them, and 3 carry gear.
- **The four drop grades** are in Finds: normal white, rare blue, special yellow or gold, unique orange or red. How often each drops is not decided, so no number is there.
- **Patrols at night, times day: 2**, in Patrol. It is only my stand-in, and the number is still the director's. So the blue column is headed "Planned", not "Approved". The game has one patrol today, and no count by day and night.

## Numbers with several homes

18 numbers have copies with different values. I changed none. The full list is in the tab Old copies and in [homes.csv](homes.csv). The ones that matter:

| Number | The play build uses | Other values |
|---|---|---|
| Small machine: health | **20**, `raidHp` and `patrolHp` in `CrashWatchSettings.cs`. One number in the sheet | 40 in `SwarmRig.cs`, 20 in `FirstRaid.cs`, 40 in the scene IcePlay, 40 in the tier draft |
| Small machine: bite | **14** in the raid, **8** on patrol: two numbers | 7 in the siege scene, raised to 14 at the start |
| Most spare magazines | **6** in `CrashWatchSettings.cs`, written over the rifle's every frame | 6 in `LoopGun.cs`, 12 in `FirstRaid.cs` |
| Wood lasts longer, times | **3** in `CampSettings.cs` | 1 in `WoodFire.cs` and four test scenes |
| Wind burns wood faster | **0.25** in `WindShelter.cs` | 0 in `WoodFire.cs` and four test scenes |
| Thaw | **120 s** in `CrashWatchSettings.cs` | 180 in `SwarmSleeper.cs` and the siege scene |
| His run | **2.4** (x1.45 = 3.48 m/s) in `MoveSettings.asset` | 4.0 in `MoveSettings.cs` |

## Corrections to my earlier pages

- **SYS-BRUTE-1 said he runs at 4.0 m/s. It is 3.48.** I had read a start value that the settings file overrides. The big one at 2.6 is still slower than his run. The page is corrected.
- **The plan said a log flames for about 50 minutes. The rule gives 57**, in still air and behind full walls. (Version 2 of this page said 46 behind walls. That was wrong.)
- **The plan said 313 rounds in all. The rifle is full, so it is 315.**

## The check that catches a changed rule

[check_drift.py](check_drift.py) needs no Unity. It does two things:

1. **Reads the code of any commit.** It compares 175 places that hold a number, and 28 pieces of rule code. If one differs it names it, and says which tabs copy that rule. A changed comment stays quiet.
2. **Compares the 21 results** the game prints with the sheet's (`--results file.csv`). This also catches a rule that changed somewhere I do not watch.

**Limit:** the first part sees only those 28 pieces. A new rule written in another file gets past it. Only the second part catches that.

## Tests

[test.py](test.py), results in [test_out.txt](test_out.txt): 38 checks, all pass.

- 13 results counted again a second way. The cold and the log are stepped through time as the game does it, not by the sheet's formula.
- Health 20 to 30 gives 3 hits. An empty cell, a number too high and waves out of order all turn red by name.
- Eight changes made to a copy of the code in memory. The seven real ones were caught, one of them the patrol's health changed alone, and the changed comment stayed quiet.
- After the patrol's rows were joined, and before that after the repeats were moved: I downloaded the Google Sheet and compared every cell with the spare copy. All values are the same. Five formulas are written shorter and give the same.
- In the Google Sheet, after the join: 30 health gave 3 hits. A patrol bite of 900 was refused, "To game" said WRONG for it, and the first tab named Patrol. They are back at 20 and 8.
- In the Google Sheet itself: I typed 30, read 3 hits and the later tiers moving, and put 20 back. Then I typed 8 ammo cases, a nearest distance above the farthest, and a wave out of order. "To game" said WRONG for exactly those, and I put today's numbers back. After that, "To game" matched numbers.csv on every row.
- **Found and fixed:** the export wrote an empty file when Excel had not counted yet. It now stops and says so.
- **Found and fixed:** Google exported rounded numbers (160.26 for 160.256). They now go out in full.

**Not checked:** the download button in the Google Sheet, the look on a phone, and the links on the first tab.

## The Checker's notes

[The check](../../qa/sys-sheet-1/CHECK.md) found seven things. All are changed in the Google Sheet, the spare copy and the format page.

| Note | Now |
|---|---|
| The patrol's time between bites was missing | It got its own row. Since version 4 it is the small machine's, `swarm.bite_every_s` |
| 8 ammo cases showed OK | The most is 5, the number of places in the game |
| A wrong wave order did not reach the file | The file says `WRONG` for any number the sheet marks red, and the loader refuses it |
| Least above most showed OK | Both rows go red, for five pairs: cloth, distance, machine speed, spare magazines, thaw heat |
| The blue header said "Approved" | It says "Planned". The note in the row says which are stand-ins |
| The raid from one side was not watched | The drift check now watches the code that picks the sides. I ran it on RAID-LIGHT-1 (b913298cf) and it names it. The sheet's row must be reworded when that merges |
| "Rounds when he wakes" | "Rounds with the rifle". The count is the same |

**One more of the same kind, found while fixing the first:** on patrol the game still uses its start values for how many hunt (20) and bite (5) at once. The sheet's 12 and 3 are only for the raid, and now say so. A patrol of 3 never reaches either, and the note in the row "Patrol: machines" says what happens above that.

## What version 1 does not cover

- Climbing, the Watcher, the look, the sound, walls and building, food, vehicles. Of walking, only his walk and run speed are in.
- How warm a fire feels at each distance, and how fire spreads.
- The coal: approved, not in the game, not in the sheet either.
- Costs of crafting, except the cloth for the clothes.
- What each find holds, except the ammo cases, injectors, food bars and cloth.
- How often a drop grade comes and what it adds.
- Nothing of tiers 2 to 8 goes to the game.

## The director's answer

**One number** (25 December). Asked: should the machine on patrol share its health and time between bites with the raid? No question is open on this page.

## To build it again

`build.py`, then `recalc.ps1` (needs Excel), then `export.py`. All numbers and their homes are in `data.py`. Do not run it over the Google Sheet: that one is now the master.
