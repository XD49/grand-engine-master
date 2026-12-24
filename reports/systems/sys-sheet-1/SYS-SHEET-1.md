# SYS-SHEET-1: the balance sheet, version 1

25 December 2026. Built as [the approved plan](../sys-sheet-plan-1/SYS-SHEET-PLAN-1.md) says.

**The sheet:** [Balance sheet v1](https://docs.google.com/spreadsheets/d/1iL-MVWK9eMLzx71ly6Z1ksvslRIl-EoKffEMy6at3Kg/edit) in the director's own Google Drive. Only the director can open it.
**For the coder:** [LOADER-FORMAT.md](LOADER-FORMAT.md), one page. The file itself is [numbers.csv](numbers.csv).

![The tab Enemies and the one thing to try](SYS-SHEET-1_picture.png)

## Weak points first

- **It does not change the game yet.** The loader is a coder's job.
- **I did not run the game.** All numbers and rules are read from the code and the scene files of the play build, `survival/sleeper-1` at 70c76666c.
- **The sheet holds its own copy of each rule.** So it can be wrong while it looks right. Two checks catch that, see below. The better one needs the game to print 22 results, and nothing prints them yet.
- **Which copy of a number counts is my reading of the code.** The loader must read each number back in Play to prove it.
- **The hits count body hits that land.** How often he misses is not known.
- **"Approved" fire times shorten all wood by one share.** Only the 7 minutes for a log is the director's. Kindling would then flame for 9 seconds, and that is probably too short.
- The local copy, [sheet_v1.xlsx](sheet_v1.xlsx), is only a spare. It will fall behind once the Google Sheet is changed.

## What is in it

| Tab | What |
|---|---|
| Start here | The colours, what to try, what is out of range now |
| World, Cold, Fire, Guns, Finds, Enemies, Raid, Sleeper | Each number: today's in yellow, the approved one in blue beside it, lowest and highest. Below: what follows from it |
| Tiers | Tiers 1 to 8. Only tier 1 is in the game |
| To game | The 101 numbers and 22 results the game reads |
| Check | The 22 results, with a place for the game's own |
| Homes | Every place that holds each number, 168 in all, and which one counts |

- **The big one** is in Enemies, Raid and Tiers, in blue. With today's 20 it has 60 health and takes 6 body hits. The whole raid of 84 has 14 of them, and 3 carry gear.
- **The four drop grades** are in Finds: normal white, rare blue, special yellow or gold, unique orange or red. How often each drops is not decided, so no number is there.
- **Patrols at night, times day: 2**, in Raid. It is my stand-in. The game has one patrol today, and no count by day and night.

## Numbers with several homes

18 numbers have copies with different values. I changed none. The full list is in the tab Homes and in [homes.csv](homes.csv). The ones that matter:

| Number | The play build uses | Other values |
|---|---|---|
| Small machine: health | **20**, `raidHp` in `CrashWatchSettings.cs`. The patrol has its own 20 | 40 in `SwarmRig.cs`, 20 in `FirstRaid.cs`, 40 in the scene IcePlay, 40 in the tier draft |
| Small machine: bite | **14** in the raid, **8** on patrol: two numbers | 7 in the siege scene, raised to 14 at the start |
| Most spare magazines | **6** in `CrashWatchSettings.cs`, written over the rifle's every frame | 6 in `LoopGun.cs`, 12 in `FirstRaid.cs` |
| Wood lasts longer, times | **3** in `CampSettings.cs` | 1 in `WoodFire.cs` and four test scenes |
| Wind burns wood faster | **0.25** in `WindShelter.cs` | 0 in `WoodFire.cs` and four test scenes |
| Thaw | **120 s** in `CrashWatchSettings.cs` | 180 in `SwarmSleeper.cs` and the siege scene |
| His run | **2.4** (x1.45 = 3.48 m/s) in `MoveSettings.asset` | 4.0 in `MoveSettings.cs` |

## Corrections to my earlier pages

- **SYS-BRUTE-1 said he runs at 4.0 m/s. It is 3.48.** I had read a start value that the settings file overrides. The big one at 2.6 is still slower than his run. The page is corrected.
- **The plan said a log flames for about 50 minutes. The rule gives 57** in still air, and 46 behind full walls at night.
- **The plan said 313 rounds in all. The rifle is full when he wakes, so it is 315.**

## The check that catches a changed rule

[check_drift.py](check_drift.py) needs no Unity. It does two things:

1. **Reads the code of any commit.** It compares 174 places that hold a number, and 24 pieces of rule code. If one differs it names it, and says which tabs copy that rule. A changed comment stays quiet.
2. **Compares the 22 results** the game prints with the sheet's (`--results file.csv`). This also catches a rule that changed somewhere I do not watch.

**Limit:** the first part sees only those 24 pieces. A new rule written in another file gets past it. Only the second part catches that.

## Tests

[test.py](test.py), results in [test_out.txt](test_out.txt): 27 checks, all pass.

- 13 results counted again a second way. The cold and the log are stepped through time as the game does it, not by the sheet's formula.
- Health 20 to 30 gives 3 hits. An empty cell, a number too high and waves out of order all turn red by name.
- Five changes made to a copy of the code in memory. The four real ones were caught, and the changed comment stayed quiet.
- In the Google Sheet itself: I typed 30, read 3 hits and the later tiers moving, and put 20 back. After that, "To game" matched numbers.csv on every row.
- **Found and fixed:** Google exported rounded numbers (160.26 for 160.256). They now go out in full.

**Not checked:** the download button in the Google Sheet, the look on a phone, and the links on the first tab.

## What version 1 does not cover

- Climbing, the Watcher, the look, the sound, walls and building, food, vehicles. Of walking, only his walk and run speed are in.
- How warm a fire feels at each distance, and how fire spreads.
- The coal: approved, not in the game, not in the sheet either.
- Costs of crafting, except the cloth for the clothes.
- What each find holds, except the ammo cases, injectors, food bars and cloth.
- How often a drop grade comes and what it adds.
- Nothing of tiers 2 to 8 goes to the game.

## Card for the director

**Title:** The balance sheet is ready to look at
**Picture:** [SYS-SHEET-1_picture.png](SYS-SHEET-1_picture.png)
**Text:** Open the tab Enemies. Change the small machine's health from 20 to 30. The hits to kill go from 2 to 3. It does not change the game yet, a coder builds that next.
**Question:** Is this easy enough to read and change?
**Choices:** Yes, join it to the game (my pick) / Change the layout first

## To build it again

`build.py`, then `recalc.ps1` (needs Excel), then `export.py`. All numbers and their homes are in `data.py`. Do not run it over the Google Sheet: that one is now the master.
