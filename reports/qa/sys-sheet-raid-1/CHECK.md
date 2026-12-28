# Check: SYS-SHEET-RAID-1, second reading after the fixes

**PASS.** All six notes are fixed on the page and in the tab.

Checked at `90abe77e2`, 25 Dec 2026. I read the changes, the whole page, the live tab and the new picture.

1. **One small line is left.** The page says the Google Sheet and the spare copy "hold the same values". Systems' message to me names 6 known formula differences. The page should name them too.

**Holds up:**
- Level 1 must now start above 0 wanted. The page and the tab both say why.
- The half-filled rule covers the level table and the ring table only, so the exploring row is no fault.
- The level is taken from his wanted at that moment, so hiding lowers it.
- Eight choices are listed as Systems' own and not decided. The tab marks 1, 2 and 4 to 7.
- "How big" is now explained as the number of machines in a wave. It is marked as Systems' reading, not as decided.
- Four tiers is written as the biome tiers only.
- The live tab still holds one number, the director's 1 for exploring. `numbers.csv` has not changed since `64d917f0c`.

**Not proved:** I only read the saved test result (41 passed); I could not run the tests. I did not compare the live sheet outside this tab, so the 6 differences are Systems' word. Nothing was run in the game.

## Older check

# Check: SYS-SHEET-RAID-1, the raid curve as empty tables

**PASS WITH NOTES.** The tables are empty and the code table is right, but three rules in the loader plan break when they meet today's code or the sheet's own rows.

Checked at `d4d8f30c6`, 25 Dec 2026. The code was read at `16c32a84f`, the newest commit of `survival/sleeper-1`.

1. **A raid that starts at level 1 would end at once.** Loader rule 5 says level 1 starts at wanted 0. Rule 8 says wanted jumps to where the start level begins. So a find at level 1 sets wanted to 0. In the game he is free when wanted is 0 or less (`GazeRig.cs`, line 174). He is let go the first moment he is not seen well. Today a find sets 60, which takes 30 s out of sight to run down. The page does not say this.
2. **The exploring row breaks the page's own rule.** Rule 3 says a half-filled row is a fault and the game refuses the file. Exploring already has its start level (1) and an empty "adds" cell. As written, that row makes the file fail. The rule must say which tables it covers.
3. **Rule 7 can be read against a decision.** It takes "the highest level his wanted has reached". That can mean the highest so far in the raid, and then the level never falls. The decision is that escape lowers it (memory raid-never-ends-escape-gym). The tab says it right: "less wanted a lower one".
4. **Not all own choices are marked as own.** The page names four in weak point 5; the message to me says five. These also have no decision behind them and are not marked: the ring stays the same for the whole raid, a start level never lowers his wanted, and the game drops each sleeper's memory of its raid. In the tab itself none of the choices is marked, and the tab is what the director fills.
5. **"How big" has no answer.** The decision gives the level three things: how many, how often, how big. The table has machines in one wave, seconds between waves and most alive at once. The page calls the last one its own third thing. It does not say how it read "how big".
6. **"Four tiers" is decided for the biomes.** The tab uses it for sleeper sieges too. No decision on 25 December gives the number of sleeper tiers. `DECISIONS.md` still had "eight" for sleepers; I have marked that row.

**Holds up:**
- **No number of ours is in the tables.** I read the live sheet and the spare copy. The only number is 1, for exploring. It is the director's (memory raid-never-ends-escape-gym, 25 Dec 17:50).
- **The code table is right.** I checked every row and line number against `RaidClock.cs`, `GazeRig.cs` and `WatchGazeSettings.cs`. `AddWanted` is called by nothing.
- The live sheet's tab has the same rows as `raid_plan.py`. I compared this tab only, not the rest of the sheet.
- `numbers.csv` has not changed since `64d917f0c`.
- `test_out.txt` shows 41 tests passed. I read the file; I could not run the tests here (a Python package is missing).
- One big machine after every five small ones is agreed (memory raid-fog-brute-drops), and so are the 6 cloth (park add 226).
- The three open questions are written as questions, with "my pick".
- I opened the picture. It matches the live tab.

**Not proved:** nothing was run in the game, and the page says so.
