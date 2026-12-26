# SHEET-LOAD-1: the game reads the balance sheet

Branch `survival/sheet-load-1`, with the play branch joined in at 395e1f927. All runs are bot gates on seed 1. Nobody has played it.

**The loader's own gates pass. The night gate cw34 is now red on some runs, on purpose.** It has a new check 7, which counts sticks on the first walk into the hull. He sticks there with and without the loader (eleven walks, below). Coder 6 is mending the climb that causes it.

The play branch has since moved to 4ec04a121 (three files, none with a loader hook in them). **This branch is not joined with that.** Coder 3's side branch 343d49fe9 is, but with the loader as it was at 57c64e8d6: check 7 is newer than that.

| Gate, on 395e1f927 | Result |
|---|---|
| cw41, today's file | PASS, 101 numbers read back, 0 written, 21 of 21 results |
| cw41, file off | PASS, all 101 values the same as with the file |
| cw41, health 40, a death and a restart | PASS, 4 hits to kill in both worlds |
| cw41, all 101 numbers changed, a death and a restart | PASS, 101 read back in both worlds |
| cw41, a bad file, last good file in use | PASS |
| cw22 / cw29 / cw31 | PASS, 32 / 22 / 16 checks ok |
| cw34, the full night to 07:12, before check 7 | PASS, stuck 0 times on the wood trips, 3 times on the first walk |
| cw34, the full night to 07:12, with check 7 | **1 FAILED: check 7**, stuck once on the first walk. Checks 1 to 6 ok, 0 sticks on the wood trips |

No exceptions in any run. The five cw41 run logs are `runs/cw41_395e1f927_*.txt`. The five cw41 facts files are the same, line for line, as on the join before (321f8f238).

The join had one clash, in the test file `CwProbe.cs`: both sides added a gate to the same line. Both are kept.

## The first walk into the hull

One build (395e1f927), one folder, the same settings. Each walk stops when he is at his place.

| Build | Times stuck, three walks |
|---|---|
| The loader and today's file | 1, 1, 0 |
| The loader, file switched off | 0, 2, 1 |
| The play build alone, none of my code | 0, 0, 1 |

- The two full nights on this build are first walks too, both with the loader and the file: stuck 3 times and 1 time. So with the file it is 1, 1, 0, 3, 1 in five walks, eleven walks in all.
- **He sticks there without the loader too.** An older night of Coder 3's, before the loader, stuck at the same spot.
- Five, three and three walks are too few to say if the loader makes it a little more frequent. The Lead stopped the count, because the cause is found.
- **The cause is the climb** (Coder 6). At all six sticks of the nine short walks the free climb was on, its note was "no hold that way", and he touched the snow bank `COL_BERM_Wedge_Nose_Open`. Nothing stood in his way.
- There are two places on that bank: near (-21.3, -153.6) and near (-20.4, -153.1). He frees himself, but the gate also presses D for him.
- **How to read a red cw34 on seed 1:** check 7 alone, at one of these places, is this known fault.
- I have seen check 7 fail. I have not seen it say ok, because the one full night with it had a stick. It must be run again on the build with Coder 6's climb mend.
- The lines are in `runs/hull_walks_395e1f927.txt`.

## Weak points first

1. **One seed, and one run of each gate.** Seeds 2, 3, 7 and 13 were not run with the loader. Coder 3's page has open faults on seeds 2 and 7 without it.
2. **Only three numbers were changed and seen to act:** `swarm.health`, `swarm.bite_every_s` and `world.start_hour` (21: the clock began at 21:01). For the other 98 the proof is that the setting holds the new number.
3. **Two files must be kept in step.** The game reads `GrandEngine/Assets/StreamingAssets/Balance/numbers.csv`. That is a copy of Systems' `reports/systems/sys-sheet-1/numbers.csv`. A new export does nothing until it is copied there.
4. **A saved clothes price can beat the sheet.** The clothes test panel remembers both its cloth prices on each PC and writes them at start. If a slider was ever moved on a PC, `clothes.cloth` and `clothes.cloth_no_coat` may not hold there. The gates skip saved values. I read this in the code; I did not run it.
5. **The last good file is kept on each PC.**
   - A PC that never loaded a good file has none. The game then runs on its own numbers.
   - A last good file from before a new row was added is refused too, with the same result.
   - Only the F12 panel and the log say that a file was refused.
   - The bad and good files of this test were given by hand. The copy in the real place was not tested with a bad file there.
6. **It works in the crash world only.** The playgrounds keep their own numbers.
7. **Some results are sums, not measurements.** Walk, run and swarm speed, the raid total and the rounds are worked out from settings. Hits to kill and bite times were also done live.
8. **The log flame is a small test fire.** One log burns among four that are held alight. It is not a fire in the crash hull.
9. **A gate that changes a setting before Play is overwritten.** The loader puts the file's number in. A gate that sets it during Play keeps its own, and the panel then shows a difference (cw22 does this with the two patrol timers).
10. **cw30, the walk gate, was not run on any joined build.** It needs a real window on the screen. On the build before the join it fails by chance, with and without the file (below).
11. **F12 was not pressed by a key.** The gate turned on the HUD's test switch, which F12 sets.
12. **The gate helps him to the rifle.** In the death test the gate moves him to the rifle and calls the pick-up. The F key is not pressed. The death is also the gate's: he is killed, not frozen or bitten.

## He dies and the world starts again

A death loads the scene again. The loader then puts the old numbers back, starts again and writes the file's numbers a second time. Run on 0b3b40d4e, 55bfdd8e6, 321f8f238 and 395e1f927, with the same results.

| File | First world | After the death |
|---|---|---|
| `swarm.health` 40, killed with the raid on | 101 of 101 numbers read back, 4 hits to kill on patrol and in the raid | the same |
| all 101 numbers changed, no raid | 101 of 101 numbers read back | the same |

- Every home and every result was compared line by line between the two worlds: 122 lines, 0 differ, in every run.
- The restart came by itself, 3.0 real seconds after the death line.
- **The start rounds are now counted when he gets the rifle.** It lies outside at the hull's mouth, so that is the pick-up. `check.rounds_start` reads 90 and `check.rounds_crash` 315, as the sheet says. Only the magazines that come with the rifle count.
- Until he picks it up, the F12 panel shows two results fewer than 21.

## The night gate cw34: the stick at the wood pile is gone

On 55bfdd8e6, 321f8f238 and 395e1f927 he is stuck 0 times on the wood trips. Coder 3 closed the narrow gap at the hull nose. The first walk into the hull is a different stick (above). The rest of this part is the older history.

The nights below are on e355da9f3, all in the same folder with the same settings. All eight nights ran to 07:12.

| Build | Nights | Result | Sticks |
|---|---|---|---|
| Play branch, none of my code | 3 | 3 PASS | 1 in each, 02:23 to 02:26 |
| My code, file switched off | 2 | 2 PASS | 1 in each, 02:23 and 02:27 |
| My code and the file | 3 | 3 PASS | 1 in each, 02:23 to 02:24 |

- He sticks at (-22.7, -152.2) on the way to the pile, his hands empty. He frees himself. The probe never had to help.
- **So the loader does not cause this stick.** It was a fault of the play branch.
- Coder 3's three nights with the boulders out (07:57, 09:05, 10:16) show no stick. The first ran just before e355da9f3 was made; their folder also had changes that were not committed. I do not know why the two folders differ.
- Coder 3 passed on the likely cause: the gap there takes a body 0.70 m wide and he is 0.78 m (measured by Coder 6). I did not measure it.
- The log lists what lies within 0.7 m of him: the hull nose, the snow bank `COL_BERM_Wedge_Nose_Open`, and the unseen capsule round his own body. That is a list of what is near, not proof of what blocks him.

**The older build, 1f88dd04e, was red.** That build still had the old test's boulders.

| Build | Nights | Result |
|---|---|---|
| My code and the file | 1 | 1 failed, 15 sticks |
| My code, file switched off | 1 | 2 failed, 27 sticks, dead at 04:45 |
| Coder 3's nights without my code, boulders still in | 7 | 6 with no stick there; 1 with 11 sticks at the same place |

- `-sheetOff` switches off the file, not my code. An earlier version of this page did not say so.
- I have no full night of 1f88dd04e alone. My tries were paused by the play log or stopped early.
- So whether my code made it worse on that old build stays open. On e355da9f3 it does not.

**A hole in the gate:** cw34 stops after 1350 real seconds and can say PASS on a night that did not end. Count a night only if the log says `wood at the morning (07:12)`, or he died.

## Today's file changes nothing

| Check | Without the file | With today's file |
|---|---|---|
| 101 numbers read where the game uses them | 101 values | the same 101 values |
| Numbers written | 0 | 0 |
| Results that match the sheet | not worked out | 21 of 21 |

| Gate | Before the loader (eb6c80a9f) | With it, same build | With it, on 1f88dd04e | With it, on e355da9f3 |
|---|---|---|---|---|
| cw29 | PASS | PASS | PASS | PASS |
| cw31 | PASS | PASS | PASS | PASS |
| cw22 | 29 checks ok, then out of time (25 min) | PASS, 32 ok | PASS, 32 ok | PASS, 32 ok |
| cw30 | 0 failed, died | 1 failed, died | not run | not run |

- cw22 now has 50 minutes. That is a change to the test, not the game.
- cw30 was then run three times each way on the old build. It failed one check in 3 of 3 runs without the file and in 1 of 3 with it. The patrol kills the gate player while he carries wood. Six runs show a large effect, not a small one.

## A changed number takes effect

The real file was never changed. Each test used its own copy of the file.

| File | On patrol | In the raid |
|---|---|---|
| today, `swarm.health` 20 | 2 hits to kill | 2 hits to kill |
| `swarm.health` 40 | 4 hits to kill | 4 hits to kill |
| today, `swarm.bite_every_s` 1.1 (on 1f88dd04e) | bites 3.33 to 3.35 s apart | 3.22 to 3.29 s apart |
| `swarm.bite_every_s` 3 (on 1f88dd04e) | bites 5.27 to 6.48 s apart | 5.36 to 6.80 s apart |

- With health 40 the panel says `check.hits_small: sheet 2, game 4 hits`. See `sheet_hp40_seed1_panel.png`.
- With all 101 numbers changed at once, all 101 read back as the file says. The clock began at 21:01.

## A bad file

- One bad row refuses the whole file, not even the good rows go in. The format asks for this.
- **The game then uses the last good file.** Proof: the health 40 file was loaded, then a file with a bad row was given. The machines still took 4 hits. The panel says "THE FILE IS REFUSED: the last good one is in use, of 2026-12-25". See `sheet_lastgood_seed1_panel.png`.
- With no last good file the game keeps its own numbers and says so. `facts41sheet_badnolast_seed1.txt` ends in 1 FAILED on purpose: it shows the refusal.
- Nine kinds of bad file are refused with the reason. A name the game does not know is shown and the rest is loaded.
- A file with 12 as the start hour is refused: `world.start_hour 12 is outside 19 to 21`.

## For Systems

1. **The log flame measures 56.84 minutes.** The sheet says 56.82. It needs a full fire: with only two burning neighbours the same log lasts 60.96 minutes (`runs/log_flame_60.96_oldbase.txt`).
2. **One machine bites about every 3.3 s, not every 1.1 s.** 1.1 is the least time allowed between bites. Measured with one machine and the others killed.
3. **Homes with more to them than `homes.csv` says:**
   - `fire.wood_lasts_x` has two homes, `CampSettings` and `WoodFireSettings`. The camp copies it once as it wakes, so the loader writes both.
   - `fire.wind_eats` also shows in `WoodFireSettings`, but `WindShelter` writes that each frame. The loader writes only the camp's.
   - `raid.group`, `raid.sides` and the two spawn distances are also kept in the raid clock's private plain settings. The loader writes both.
   - `world.start_hour` now goes to `CrashWatchSettings.startHour`, as your START-HOUR.md says. The noon switch for tests is not touched.
   - The patrol and the raid share one bite place, and one overwrites the other. The loader sets both before the swarm is remembered, and reads the raid's again after the raid begins.
   - The ammo case rows also hold the powder tin. The loader leaves the tin alone.
4. `patrolHp` and `patrolBiteEveryS` are still in the code. The sheet's one number is written to both.
5. **New since 0b3b40d4e:** magazines lie in the pack. `rifle.most_spare` is then only how far he tops up, and there is a new number `magStack` (6 in one place of the pack) that the sheet does not have.
6. **The thaw now ends on a beat.** With a steady fire the ice breaks on the first beat after the thaw is full, so up to one beat later than `check.thaw_25c_s`, which is still the plain sum. The blast is fixed one beat ahead, from the thaw's speed at that moment. If the fire weakens in that gap but still burns, the ice breaks a little early. I read this in the code; I did not time it.

## How to use it

- Copy the new `numbers.csv` to `StreamingAssets/Balance`, start the crash world, press F12.
- Try another file without copying: start Unity with `-sheetFile <path>`. Switch the loader off with `-sheetOff`.
- Gate: `-cw41 -cw19`. Options: `-cwSheetTag <name>`, `-cwSheetHomes` (read-back only), `-cwSheetBite` (times the bites), `-cwSheetDie` (he takes the rifle in the hull, dies, and all is checked again).
- The last good file lies in `numbers_last_good.csv`, in a `Balance` folder in the game's own data folder on that PC. A test file is never kept there. `-sheetLast <path>` uses another place, for tests.

## Code

- New: `CrashWatch/CrashWatchSheet.cs` (the loader and the panel), `CrashWatch/Editor/CwProbeSheet.cs` (the gate).
- Small hooks in: `CrashWatchRig`, `CrashWatchPatrol`, `CrashWatchMags`, `CrashWatchPanel`, `CrashWatchSettings`, `CrashWatchSleepers`, `NightScene`, `RaidClock`, `SwarmBreaker`, `SwarmRig`, `SwarmSleeper`.
- The test panel's "back to defaults" button puts the sheet's numbers back in afterwards.
- Test only, `CwProbeNight.cs`: cw34 has check 7, the first walk into the hull.
- Test only, `CwProbe.cs`: a stuck bot says what it touches, and the gate switches the play log off, because the log pauses the game when another window is clicked.
- Results: `facts41sheet_*.txt` for today, off, die40, dieall and lastgood are on 395e1f927. hp40, all and badnolast are on e355da9f3; the two bite files and `noon_refused` on 1f88dd04e. `older/` has today's file on 0b3b40d4e. `runs/` has the full gate logs. `cw34_seed1_*.txt` are the two red nights on 1f88dd04e. `gates.txt` and `cw30_runs.txt` have one line per run.
