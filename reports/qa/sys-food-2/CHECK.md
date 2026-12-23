# Check: SYS-FOOD-2

**PASS WITH NOTES.** The three answers he gave still hold. One row of the injector table is wrong and should be corrected.

Checked: `reports/systems/sys-food-2/SYS-FOOD-2.md`, its sheet, its script (I ran it), and the code at `60e93929f`.

1. **"One machine takes 14 a second" does not match the code** (line 45, and the sheet, "Injector against the swarm").
   - After a bite, the same machine rests 0.6 s, then waits 1.1 s, then winds up 0.4 s (`SwarmLife.cs:354`, `:358`, `:28`).
   - That is one bite in about 2.1 s, or about 7 health a second.
   - The 42 a second for three (line 46) needs more machines waiting to take over each bite. The report does not say so.
2. **"He wins" leaves out the wait** (line 45).
   - It compares only the 2.5 s of healing.
   - At the report's own 14 a second, one machine takes about 210 in the 15 s wait. One injector gives 50.
   - At the code's rate it is still about 100 against 50.
3. **Rules he was never asked about** (lines 37, 71, 74, 75, 77; questions at 129 to 131).
   - These are: crafting an injector from breaker fluid, 20 s heating, no cold food during a hot meal, 3 s eating, and a tin that heats while he is away.
   - His recorded yes covers only the three questions. The others are still proposals.
4. **Cold ration bar against his "less effective"** (line 82).
   - Hot and cold give the same 1.5 stamina a second and the same 0.4 health a second.
   - Cold differs only by no warmth and 15 s less time.
   - `wreck-finds-decisions`: cold "is less effective". Whether shorter time is enough is not recorded.
5. **The first-night patrol is missing** (line 39).
   - The injector is measured only against the raid, where a bite takes 14.
   - The patrol he meets first bites for 8 (`CrashWatchSettings.cs:130`).
6. **Fire numbers need the coat, and the text does not say so** (lines 9 and 11).
   - 96 health in 120 s and "every 23 s" are for a good fire with a coat.
   - Without the coat they are about 82 health and 26 s.
7. **Two test rows lack their meaning** (lines 96, 97, 99).
   - The seconds "in the open" are the time until he shivers.
   - The 300 m night row assumes he feels -9.9. Only the -6 walk is marked as a guess.
8. **"3 to 6 within 600 m" has no source** (line 36). It does fit the code: 24 to 50 soldiers, one in eight.
9. **The sheet has no cons.** The report opens with them, but the picture made for the director does not show them.

Matches: all other numbers I compared agree with the script. UI-STATE-1 and UI-HUD-1 use the same meal times, rates, 2 injectors, 2.5 s and 15 s.
