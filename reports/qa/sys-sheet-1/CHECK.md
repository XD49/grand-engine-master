# Check: SYS-SHEET-1, the missing number (cloth without the coat, 6)

**PASS.** One row is added, two descriptions are corrected, and no existing value changed.

Checked at `64d917f0c`: the page, the format page, the two files, and every cell of the workbook against the version before. I ran the drift check myself on two builds. I did not run the 39 tests again (they open Excel); I read their saved output. Newest park note: add 223.

- **The new row is right.** `clothes.cloth_no_coat` is 6, and `FrozenDead.cs` line 24 has 6. No scene or settings file holds another value. The page says that it is Systems' own price and that the director has not seen it.
- **No other value changed:** in the workbook, only this row and two descriptions differ.
- **The drift check gives 0 differences** on `1f88dd04e` and on today's play build `e355da9f3`.
- The 3.3 seconds is in the coder's logs (3.22 to 3.35).

**To know, not faults of this delivery:**
1. **The loader's own gate will go red with the new file.** The loader would list the name and load the rest, as the format page says. But its gate cw41 wants exactly 100 numbers and no unknown name (`CwProbeSheet.cs`, `Faults41`, at `d9c307aa3`). The new file and the loader's new name must go in together: once the loader knows the name, it refuses a file without it.
2. **The 60.96 minutes has no log.** Two pages here now quote it. I have asked the coder for the log.

**For the director, when the Lead chooses:** clothes cost 3 cloth with the coat (decided, park add 174) and 6 without it (not seen by them).

## Older check

# Check: the start hour's limits, 19 to 21

**PASS.** The sheet, its spare copy and the page now all say 19 to 21, and the two notes of my last check are in the page.

Checked at `326f36eb4`, against the code at `1f88dd04e` and the loader at `948b4c29f`. No Unity. Newest park note: add 221.

**One thing to know, not a fault:** a wrong hour refuses the whole file, not only that row (`CrashWatchSheet.cs`, `Parse`). The game then keeps all its own numbers, and the panel names the row. So one start hour of 12 switches off every other change in the sheet too.

**Holds up (each read by me):**
- One row changed in `numbers.csv`: the limits, 0 and 24 to 19 and 21. The value stays 20.
- The spare copy says the same in the tabs "World" and "To game".
- The loader reads the limits from the file, so no code has to change for them. 19 and 21 themselves are accepted.
- The list "Before a wider range is safe" names every place I found that goes wrong outside 19 to 21: lines 906 and 429, the fires' hours, the patrols, and the gate cw34.
- The page says cw34 wants 19:54 to 20:36. So 19 and 21 are safe for the fires but turn that gate red.
- The changed test now also holds the two limits.

**Closed:** notes 1, 2 and 3 of the check below.

**Not proved:** nothing was run in the game. The try with 12 in the live Google Sheet is Systems' word. I did not run `test.py`.

## Older check

# Check: the start hour in the balance sheet (page START-HOUR)

**PASS WITH NOTES.** The sheet now says 20, and every code line the page quotes says what the page says. The notes are small.

Checked at `d13a4334a`: the page, the csv files, the spare copy read from the file, the tests, and the code at `1f88dd04e` and `948b4c29f`. I ran the drift check myself. No Unity. Newest park note: add 221. The decision: 20:00 is the default start (add 210).

1. **The loader branch still carries its own copy of the old file.** `GrandEngine/Assets/StreamingAssets/Balance/numbers.csv`, line 6, says 12. "Take the new numbers.csv first" is right, but the page does not name this place.
2. **"None" for the patrols at 23:30 is only until the next noon.** The check is by clock hour (`CrashWatchPatrol.cs:346`), so a first patrol not yet made comes when the clock passes noon, as at 08:00.
3. **The limits are still 0 to 24.** The page says so and asks the Lead. Until it is answered, 12 is accepted and breaks the crash fires.

**Holds up (each read or worked out by me):**
- Only lines 217, 429 and 906 of `CrashWatchRig.cs` use the hour, and only the patrol follows the clock beside them, in the crash world's own code.
- The fire table: from noon the flames end between 16:45 and 18:00; at 18:00 one hour early; at 22:00 two are out at once; at 23:30 six of nine.
- The night gate wants 19:54 to 20:36 (`CwProbeNight.cs:112`).
- `CrashWatchSheet.Begin` runs before the start is laid. The panel's "back to defaults" does copy the asset over the Play copy, so the sheet's numbers there are lost.
- `numbers.csv`: one row changed, 12 to 20. The tab "To game" in the spare copy equals it, 123 of 123.
- The drift check finds 0 differences at `1f88dd04e`, 175 places and 28 rules.
- The two changed tests still name the one number that may differ. Moved line numbers are covered by the drift check.

**Closed:** my older note 3 (the sheet said 12).

**Not proved:** nothing was run in the game. The Google Sheet I cannot open, so its match is Systems' own test. I read `test_out.txt` (38 pass) and did not run `test.py`.

## Older check

# Check: SYS-SHEET-2, "One number" (page SYS-SHEET-1, version 4)

**PASS WITH NOTES.** The director's answer is done in the sheet: one health and one time between bites, for the raid and for the patrol. The game does not do it yet, and the page says so first. Notes 1 and 2 are for the loader's page.

Checked at `d7663e8a4`: both pages, the picture, the csv files, the spare copy read cell by cell, `test_out.txt`. I ran the drift check myself. The order: "One number" (board-answers-12-25-night). Newest park note: add 184.

1. **Nothing proves the time between bites.** The page names `check.hits_small` as the proof. That covers the health only. No result says that the time between bites is the same in the raid and on patrol.
2. **The raid's time between bites can be lost without a sign.** The patrol makes the swarm itself, remembers its time at once (`CrashWatchPatrol.cs:265`), and puts that old time back when the raid starts (line 227). So a loader that writes into `SwarmLife` later changes nothing in the raid. `swarm.bite` (14) goes the same way (`biteHurtWas`). LOADER-FORMAT says "before the first copy", but does not name this one. Its example is the health.
3. **The sheet says that play starts at 12.** Coder 3 is changing the start to 20:00 now. The drift check will show it when that is in, if the change is made in one of the two places it reads. `world.start_hour` must follow then.

**Holds up:**
- `numbers.csv`: three rows gone, nothing else changed. 100 numbers and 21 results.
- `homes.csv`: 168 places, the same values. Only the two patrol rows have new names.
- "To game" in the spare copy equals `numbers.csv`. The three gone names are on no tab.
- The drift check finds 0 differences at the newest play branch, `e8fe272f2`. On RAID-LIGHT-1 (`b913298cf`) it finds the two that belong to that branch.
- My three old notes are repaired: the card is gone, the drift rule names the tab Patrol, and the page says 54 minutes for the crash hull.
- The bite stays apart, 8 and 14. The page says that a change to the raid's health now also changes the first machines he meets.

**Not proved:** I cannot open the Google Sheet, so its match and the live try are Systems' own tests. I read `test_out.txt` (38 lines pass) and did not run `test.py`. Nothing was run in the game.

## Older check

# Check: SYS-SHEET-2, the repeated rows (page SYS-SHEET-1, version 3)

**PASS WITH NOTES.** The director's order is done in the file: one row for each number on the tabs he opens. Three small lines are left.

Checked at `bf4601fe3`: the page, the picture, `sheet_v1.xlsx` cell by cell, `numbers.csv`, the test list, and the drift check run by me. The order: "Seem like we have many repeat row of same variable" (radar-and-charger-answers-12-25). Newest park note: add 175.

1. **The card says "No number was changed". One result was changed:** the log behind walls, from 46.4 to 56.8 minutes. The page and the picture say it right ("No number **of the game** was changed"). The card should say the same.
2. **The drift check still points to the wrong tab.** In `data.py` the rule "Which health and bites a patrol uses" names the tab Enemies. Those rows are in Patrol now. If that rule changes, the warning sends Systems to the wrong place.
3. **56.8 minutes is for perfect walls. The crash hull is a little less.** The hull night runs measured a flame shelter of 0.97, not 1 (`reports/sleeper1/night/night_nobank_alone.txt` on `survival/sleeper-1`). By the same formula a log there flames for about 54 minutes. The row says "full walls", so it is not wrong, but nobody should compare it with a run in the hull.

**The log in the wind is right by the code.** `WoodFire.cs:301` takes the whole wind away at shelter 1, and line 318 lets wind feed the fire by up to 0.6. I counted it again: 56.8 behind full walls, 15.7 in the open in a big fire.

**Holds up:** in the nine tabs he works in, no number name and no row text stands twice. Four grey tabs at the end hold the copies. In `numbers.csv` only that one line changed, and `homes.csv` did not change. The drift check finds 0 differences at `70c76666c`, and also at the newest play branch (`eb6c80a9f`) and the HUD branch (`fad7346c7`).

**For the Lead:** the question on the card, one health for patrol and raid or two, is a real choice for the director. If the answer is one number, a coder must join them in the game.

**Not proved:** I cannot open the Google Sheet. That it matches the spare copy is Systems' own test. `test.py` was not run by me. The game has not confirmed the log time.

## Older check

# Check: SYS-SHEET-1 version 2, the balance sheet

**PASS.** All seven notes are repaired. A coder can build the loader from this format when the Lead says so.

Checked at `255ffe776`: both pages, the picture, the csv files and the scripts. I ran `test.py`: 30 checks pass, with the same output as theirs. Newest park note: add 171.

**My own test:** I typed nine bad entries at once. All nine rows went red or said EMPTY, and "To game" said WRONG or MISSING for each. So the loader would refuse the file. They were:
- 8 ammo cases, a negative damage, and a word in place of the patrol's health
- wave 5 before wave 4
- all five pairs, with the least above the most

**Holds up:**
- The patrol's time between bites has its own row and is marked as the one that counts. The code agrees (`CrashWatchPatrol.cs:269`).
- The blue column says "Planned", and the patrol row says that its number is open.
- 0 differ on the newest play build, `d4b4285d2`.
- On RAID-LIGHT-1 (`b913298cf`) the check now names the changed sides. It also names the box's magazines, because that branch is older.
- The rows for hunters and biters: the raid sets 12 and 3, and the patrol keeps the start values, as the page says.

**One small thing:** the page says a patrol of 3 never reaches the limit of 5 biters. That is true today. But `patrol.machines` in the same sheet can be set up to 40, and above 5 the patrol's hidden limit counts. More patrols at night are decided too. One line in the note of that row would do.

**For the Lead:** the row "at most 4 sides" needs new words when RAID-LIGHT-1 merges. Someone must tell Systems on that day.

**Not proved:** the Google Sheet itself, which I did not open. Nobody has run the game with it.

## Older check

# Check: SYS-SHEET-1, the balance sheet, version 1

**PASS WITH NOTES.** Today's numbers in it are right wherever I looked, and it follows the approved plan. Notes 1 to 3 must be settled before a coder builds the loader.

Checked at `c370af886`: both pages, the picture, `sheet_v1.xlsx`, `numbers.csv`, `homes.csv` and the scripts. I ran `test.py`: 27 checks pass, with the same output as theirs. I also ran five cases of my own. Newest park note: add 171.

1. **The time between a patrol machine's bites is not in the sheet.** The row "Small machine: seconds between bites" (1.1) reaches only the raid. On patrol the game uses its own number, `patrolBiteEveryS` in `CrashWatchSettings.cs:137`, set in `CrashWatchPatrol.cs` `Live()`. `homes.csv` marks it `used` = no, and LOADER-FORMAT calls all such rows "old copies". So he changes 1.1, and the patrol does not follow. Health and bite do have a patrol row of their own.
2. **The sheet allows ammo cases that the game must refuse.** I typed 8 cases. The sheet said OK, and the export said highest 20. LOADER-FORMAT says "more than five: refuse", and a refused file loads nothing. The highest should be 5 until there are more places.
3. **A wrong wave order is red in the sheet, but the file does not say so.** I set wave 5 to 50 s, before wave 4 at 60 s. The sheet shows OUT. `numbers.csv` carries 50 with limits 0 to 1800, so by LOADER-FORMAT the game loads it. The loader needs this rule, or the export must stop it.
4. **Pairs of least and most are not checked.** Cloth at least 4 and at most 2, and machines at least 80 m and at most 55 m out, both show OK.
5. **The blue column is headed "Approved, not in the game", but one number in it is not approved.** Patrols at night, times 2, is the page's own stand-in. How many more patrols is the director's number, still open. Its note says so, the header does not. The big one's numbers are approved with SYS-BRUTE-1, as stand-ins he can tune.
6. **The drift check already misses a coming change.** On Coder 2's RAID-LIGHT-1 branch (`b913298cf`) all machines of a wave come from one side, 30 degrees apart. The sheet's "at most 4 sides" then means something else. The check names only the ammo box there, and that is because the branch is older. The page states this limit in general. This is a real case, to add when RAID-LIGHT-1 merges.
7. **One row is overtaken by a decision made after the page.** The director decided on 25 December (add 171) that the rifle lies in the hull to pick up, not in his hands. The sheet counts "Rounds when he wakes, a full rifle and the spares". The sum can stay, the words cannot.

**Holds up:**
- 174 places and 24 rules agree with `70c76666c`, and also with the newest play build, `d4b4285d2`.
- I searched the scenes and settings files for every number that is said to count in code. No saved value in the play build overrides one. The other values sit in old test scenes.
- 18 numbers with different copies, and 168 places: counted again, right.
- His run is 3.48 m/s, and SYS-BRUTE-1 is corrected.
- Today's numbers are in the yellow cells and nothing in the game was changed, as the plan says.
- That it does not change the game yet stands first on the page and in red on the picture.

**For the Lead:** nothing new for the director. The card can go up; none of the notes changes what he tries on it.

**Not proved:** the Google Sheet itself, which is private and which I did not open. The game was not run, so which copy counts is read from the code, by them and by me.
