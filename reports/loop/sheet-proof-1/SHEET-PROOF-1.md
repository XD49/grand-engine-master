# SHEET-PROOF-1: is the sheet read on the play build, and did the join change the patrol?

Play build 6b1f8b485. Before the join: 4ec04a121. Branch `survival/sheet-proof-1`, cut from 6b1f8b485. Not pushed to the play branch.

## Weak points first

1. **On 6b1f8b485 a missing or broken file is silent.** The game plays on with older numbers. Only the log and the F12 panel say so. Mended on this branch, not on the play branch.
2. The patrol answer rests on three runs a build. That cannot rule out a small shift. The code reading below is the stronger half.
3. Three figures lean to the join, each on few runs (section 2, "What leans"): the time from taking the tree to his death, the time from the first bite to his death, and the patrol's pace. I found no line in the join that would cause any of them. Three runs a build cannot prove it is luck.
4. All sheet runs were in the editor, not in a built game.
5. If the file is good but the game uses another number than the file's, that still shows only on F12 and in the log. The red band covers a missing or refused file only.
6. The gate's last line is wrong in the "no last good file" case: it says "0 FAILED" and exits 1. Its checks are all ok. It stops there because nothing is left to read back.
7. **The band's code changed after its pictures were taken.** The drawing lines are the same, but what switches them on and where the words come from moved. It has run only in batch since, so nobody has seen this version on a screen.

## How the runs ran

- **Windowed, on this PC's ordinary desktop:** the cw41 runs in sections 1 and 3 and the six cw30 walks in section 2. Only the compiles were batch. The Lead's rule is no windowed Unity runs on this desktop while others work. These runs did not keep to it.
- **Batch, no window:** the band check below.

## The band check in batch

The first check counted draws. `-batchmode` draws nothing, so it went red in Coder 3's batch run although the band was right. The check now reads the band's state and its words: on, with the file's name and which numbers are in use, when the file was refused; off and empty when it was taken. The draw count is its own line, "BAND DRAW COUNT", skipped by name in batch.

cw41, seed 1, all `-batchmode`, 0 exceptions:

| case | band | check |
|---|---|---|
| good file | off | ok |
| missing, a last good file | on | ok |
| missing, no last good file | on | ok |
| broken, a last good file | on | ok |
| broken, no last good file | on | ok |
| broken, band switched off by the gate (`-cwSheetBandOff`) | off | **FAIL, as it must** |
| broken, band switched off in the code for one run (put back) | off | **FAIL, as it must** |

**Game code did change, in `CrashWatchSheet.cs` only.** The words were made while drawing, so batch had nothing to read. Now there is a should-show flag and the words, and the drawing uses both.
**What batch cannot catch:** if only the draw call were removed, the batch check would still pass. The draw count catches that, windowed only.

## 1. The sheet is read

cw41 with today's `numbers.csv`: seed 1 PASS, seed 2 PASS, 0 exceptions. The log line, the same on both seeds:

> SHEET 2026-12-25 loaded: 101 numbers, 0 of them written (the others were the file's already); D:/Game Dev/GE-raidfix/GrandEngine/Assets/StreamingAssets\Balance/numbers.csv

"0 written" means the game already held all 101 values. So that line alone does not prove the file reaches the game. The changed value does.

**One value changed in the real file:** `swarm.health` 20 to 40, seed 1.

| | today's file | changed file |
|---|---|---|
| log | 0 written | `SHEET swarm.health: 20 -> 40`, 2 written (raid and patrol) |
| a patrol machine | 20 health, dead after 2 hits | 40 health, dead after 4 hits |
| the raid's first machine | 20 health, dead after 2 hits | 40 health, dead after 4 hits |

The file is back: md5 (without CR) 552b394cd9276bab72a27d1fb54e3bd6, git status empty.

**Missing or broken file** (file moved away; `swarm.health` set to WRONG):

| case | numbers in use | 6b1f8b485, F12 closed | this branch, F12 closed |
|---|---|---|---|
| missing, a last good file | last good file | nothing | red band |
| missing, no last good file | built into the game | nothing | red band |
| broken, a last good file | last good file | nothing | red band |
| broken, no last good file | built into the game | nothing | red band |
| good file, seeds 1 and 2 | the file | nothing | nothing |

The band runs across the screen for the whole play. It names the file, the first fault and which numbers are in use. The log line is now an error, not a warning. cw41 checks the band in every case.
Pictures: `before_broken.jpg`, `after_broken.jpg`, `after_missing.jpg`.

## 2. The patrol: the two sets overlap

Walk gate cw30, seed 1, sleeper 1, three runs a build, the same read-only trace on both. Times are seconds after he wakes. "Notices him" is the game's own rule: a machine within 25 m, seen or not.

| run | patrol made | notices him | machine at (x, z) | first bite | takes the tree | dies | cause | tree to death | machines he killed |
|---|---|---|---|---|---|---|---|---|---|
| before 1 | 51.0 | 301.7 | 32.9, 192.6 | 318.6 | 322.4 | 347.2 | machines | 24.8 | 0 |
| before 2 | 50.9 | 305.9 | 38.0, 202.3 | 324.5 | 322.7 | 364.7 | cold | 42.0 | 0 |
| before 3 | 51.0 | 279.3 | 38.1, 202.3 | 315.4 | 326.6 | 345.0 | machines | 18.4 | 1 |
| join 1 | 51.0 | 281.5 | 36.4, 198.0 | 341.2 | 331.2 | 364.1 | cold | 32.8 | 2 |
| join 2 | 51.0 | 293.1 | 38.5, 204.0 | 314.0 | 337.0 | 338.8 | machines | 1.8 | 1 |
| join 3 | 50.9 | 290.1 | 39.0, 208.9 | 313.3 | 325.0 | 336.8 | machines | 11.8 | 1 |

- **Notices him:** 279 to 306 s before, 282 to 293 s on the join. The join lies inside the old range.
- **Where:** he stands at the same tree, (14, 209), in all six. The machines come from the same side.
- **Path:** the same route in all six. Mean distance between two patrols at the same moment: 1.5 to 15.2 m within a build, 1.2 to 16.0 m across builds.
- **Why runs differ:** each group draws its own speed, 0.92 to 1.08 of his walk, unseeded. Over 100 to 250 s the patrol made 1.47, 1.48 and 1.58 m/s before, and 1.60, 1.57 and 1.62 on the join. The game logged the same range in all six runs, 2.00 to 2.35 m/s; the ground slows them below it.

**What leans to the join**

| | before | join |
|---|---|---|
| takes the tree to death, s (Coder 4's runs included) | 12.4, 16.9, 18.4, 24.8, 42.0 | 0.8, 1.8, 11.8, 32.8 |
| first bite to death, s | 28.6, 40.2, 29.7 | 22.9, 24.9, 23.5 |
| patrol's pace, 100 to 250 s, m/s | 1.47, 1.48, 1.58 | 1.60, 1.57, 1.62 |

- **Takes the tree to death** is the 0.8 s against 12.4 s. Corrected after the Checker's reading: he stands at the tree from 275 to 281 s in all six runs. The clock starts only when the tree is down and he picks up wood, at 322 to 337 s. By then the machines have known of him for 17 to 50 s and have bitten him 1, 0 and 4 times before the join, and 0, 7 and 3 times on it. So the figure is mostly the health he has left, and the machines are part of that. In join run 2 he had 3.5 health left. The Checker puts the lean at about one chance in five by luck.
- **First bite to death** does not overlap between the two builds. It is three runs each.
- **The pace** is inside the game's own random draw.
- In two of the six runs the cold killed him, not the machines.

**The code:** the join changed no line that moves a machine, picks its target or sets its reach. In the patrol and swarm files it only hands numbers to the loader and reads them out. The water half touches the player only.

## 3. Values where numbers.csv differs from the code: none

All 101 lines are the same with the file and with `-sheetOff` on 6b1f8b485. The join changed no old number in the settings. It added one, `sleeperBoxMags` = 10, which was the constant `BoxFullMags` = 10.

## Files

`before/` cw41 facts on 6b1f8b485's game code. `after/` the same with the mend. `batch/` the band check in batch. `loader_lines.txt` the loader's log lines. `run_logs.txt` the exceptions counted in each run and the logged speed range. `walks/` the six traces, `compare.txt` and its script.
