# SHEET-LOAD-1: the game reads the balance sheet

Branch `survival/sheet-load-1`, with the play branch joined in at 1f88dd04e. All runs are bot gates on seed 1. Nobody has played it.

## Weak points first

1. **Two files must be kept in step.** The game reads `GrandEngine/Assets/StreamingAssets/Balance/numbers.csv`. That is a copy of Systems' `reports/systems/sys-sheet-1/numbers.csv`. A new export does nothing until it is copied there.
2. **A saved clothes price can beat the sheet.** The clothes test panel (`ClothesTeach`) remembers its price slider on each PC and writes it at start. If that slider was ever moved on a PC, `clothes.cloth` may not hold there. The gates skip saved values, so they cannot show this. I read it in the code; I did not run it.
3. **One bad row refuses the whole file.** The format asks for this. The game then runs on its own numbers and the panel says which row is bad.
4. **It works in the crash world only.** The playgrounds keep their own numbers.
5. **Some results are sums, not measurements.** Walk, run and swarm speed, the raid total and the rounds are worked out from settings. Nobody walks or picks anything up. Hits to kill and bite times were also done live.
6. **The log flame is a small test fire.** One log burns among four that are held alight. It is not a fire in the crash hull.
7. **A gate that changes a setting before Play is overwritten.** The loader puts the file's number in. A gate that sets it during Play keeps its own, and the panel then shows a difference (cw22 does this with the two patrol timers).
8. **The night gate cw34 is red on this build, and also without the file.** The bot sticks on its way back from the wood pile with a lath in its hands. It touches the hull nose and the snow bank beside it (`COL_BERM_Wedge_Nose_Open`). The nearest boulder is 12.4 m away. Coder 3 has the lines. Files: `cw34_seed1_*.txt`.
9. **cw30 was not run on the joined build.** On the build before the join it fails by chance, with and without the file (below).
10. **F12 was not pressed by a key.** The gate turned on the HUD's test switch, which F12 sets.

## Today's file changes nothing

| Check | Without the file | With today's file |
|---|---|---|
| 100 numbers read where the game uses them | 100 values | the same 100 values |
| Numbers written | 0 | 0 |
| Results that match the sheet | not worked out | 21 of 21 |

The same holds on the build before the join and on the joined build.

| Gate | Before the loader | With it, old build | With it, joined build |
|---|---|---|---|
| cw29 | PASS | PASS | PASS |
| cw31 | PASS | PASS | PASS |
| cw22 | 29 checks ok, then out of time (25 min) | PASS, 32 ok | PASS, 32 ok |
| cw30 | 0 failed, died | 1 failed, died | not run |
| cw34 | not run | not there yet | 1 failed; without the file 2 failed |

- cw22 now has 50 minutes. That is a change to the test, not the game.
- cw30 was then run three times each way on the old build. It failed one check in 3 of 3 runs without the file and in 1 of 3 with it. The patrol kills the gate player while he carries wood. Six runs show a large effect, not a small one.

## A changed number takes effect

The real file was never changed. Each test used its own copy of the file.

| File | On patrol | In the raid |
|---|---|---|
| today, `swarm.health` 20 | 2 hits to kill | 2 hits to kill |
| `swarm.health` 40 | 4 hits to kill | 4 hits to kill |
| today, `swarm.bite_every_s` 1.1 | bites 3.33 to 3.35 s apart | 3.22 to 3.29 s apart |
| `swarm.bite_every_s` 3 | bites 5.27 to 6.48 s apart | 5.36 to 6.80 s apart |

- With health 40 the panel says `check.hits_small: sheet 2, game 4 hits`. See `sheet_hp40_seed1_panel.png`.
- With all 100 numbers changed at once, all 100 read back as the file says.
- A file with 12 as the start hour is refused: `world.start_hour 12 is outside 19 to 21`.
- Nine kinds of bad file are refused with the reason. A name the game does not know is shown and the rest is loaded.

## For Systems

1. **A number is missing from the sheet:** `FrozenSettings.scrapsNoCoat` = 6, the cloth for warm clothes without the dead man's coat (`Camp/FrozenDead.cs`). It came with CLOTHES-CRAFT-1.
2. **The log flame measures 56.84 minutes.** The sheet says 56.82. It needs a full fire: with only two burning neighbours the same log lasts 60.96 minutes.
3. **One machine bites about every 3.3 s, not every 1.1 s.** 1.1 is the least time allowed between bites. Measured with one machine and the others killed.
4. **Homes with more to them than `homes.csv` says:**
   - `fire.wood_lasts_x` has two homes, `CampSettings` and `WoodFireSettings`. The camp copies it once as it wakes, so the loader writes both.
   - `fire.wind_eats` also shows in `WoodFireSettings`, but `WindShelter` writes that each frame. The loader writes only the camp's.
   - `raid.group`, `raid.sides` and the two spawn distances are also kept in the raid clock's private plain settings. The loader writes both.
   - `world.start_hour` now goes to `CrashWatchSettings.startHour`, as your START-HOUR.md says. The noon switch for tests is not touched.
   - The patrol and the raid share one bite place, and one overwrites the other. The loader sets both before the swarm is remembered, and reads the raid's again after the raid begins.
   - The ammo case rows also hold the powder tin. The loader leaves the tin alone.
5. `patrolHp` and `patrolBiteEveryS` are still in the code. The sheet's one number is written to both.

## How to use it

- Copy the new `numbers.csv` to `StreamingAssets/Balance`, start the crash world, press F12.
- Try another file without copying: start Unity with `-sheetFile <path>`. Switch the loader off with `-sheetOff`.
- Gate: `-cw41 -cw19`. Options: `-cwSheetTag <name>`, `-cwSheetHomes` (read-back only), `-cwSheetBite` (times the bites).

## Code

- New: `CrashWatch/CrashWatchSheet.cs` (the loader and the panel), `CrashWatch/Editor/CwProbeSheet.cs` (the gate).
- Small hooks in: `CrashWatchRig`, `CrashWatchPatrol`, `CrashWatchPanel`, `CrashWatchSettings`, `CrashWatchSleepers`, `NightScene`, `RaidClock`, `SwarmBreaker`, `SwarmRig`, `SwarmSleeper`.
- The test panel's "back to defaults" button puts the sheet's numbers back in afterwards.
- Test only, `CwProbe.cs`: a stuck bot says what it touches, and the gate switches the play log off, because the log pauses the game when another window is clicked.
- Results: `facts41sheet_*.txt` (joined build), `gates.txt` and `cw30_runs.txt` (one line per run).
