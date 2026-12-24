# Check: SYS-COAL-1 version 5, coal and the flight suit

**PASS.** Both notes from version 4 are in, and the new table comes out the same in my run.

Checked at `20041492b`: the changes, the sheet and `sums.py`, run again. I ran no Unity.

1. **"Coal must come first" holds by distance only** (section 4). First coal is 5, 8 and 6 minutes from the crash (`reports/level/ld-first-8/README.md`, line 32). The last gate, with the suit, is 10, 13 and 9. Nothing stops him from fetching the suit first. This needs no change on the page.

For the Lead: show the director this page and SYS-WRECK-2 together. The suit takes away most of what coal gives.

Not proved, and the page says so: the bed's heat, the 5 lumps, a hut with wind.

---

## Older check: SYS-COAL-1 version 4, the bed at +4 again

**PASS WITH NOTES.** The clock is right and every number on the page came out the same.

Checked at `408a36f96`: the page, the sheet and `sums.py`, run again. I ran no Unity.

1. **The flight suit of SYS-WRECK-2 takes away most of what coal gives.** Neither page says so. Closed hut, 7-minute logs, one missed feeding:

| | No coal | Coal bed +4 |
|---|---|---|
| Made clothes, +6 (the page) | 45 health lost | Warmth 20, no health lost |
| **Flight suit, +9** | **Warmth 9, no health lost** | Warmth 51, no health lost |

   So once he has the suit, one missed feeding costs no health with or without coal. With 6.5-minute logs it costs 39 without coal, and none with it. The director is asked about both pages, so he should know this.
2. **With coal and 6.5-minute logs he still loses 18 health.** The page gives only the death without coal.

Holds up: 45 health lost without coal, none with it. No wood at all: dead after 3.4 and 4.6 minutes. Dead after 9.3 minutes with 6.5-minute logs. The page now says that the +8 came from the slow clock.

Not proved: the bed's heat, the 5 lumps, and a hut with wind. The page says so.

---

## Older check: SYS-COAL-1 version 3, the night clock

**SEND BACK, for one number that both questions lean on.** The new cold file runs the night too slowly. At the game's own speed, one missed feeding does not kill him.

Checked at `e900b791d`: the page, the sheet and `sums.py`, run as it is and again with only the clock changed.

1. **A night hour is 50 seconds, not a minute** (`cold_rules.py`, lines 3 and 11 to 16).
   - The code: 20 minutes of day, 10 of night, and the night runs from 19:00 to 07:00 (`DayClock.cs`, lines 14, 15 and 77).
   - The log you read says it in its first line: "one game hour = 50 s".
   - The file makes the night 11 minutes, 19:00 to 06:00. So the cold hours last a fifth too long.
2. **So the table of mistakes changes** (section 4). Made clothes, closed hut, 7-minute logs:

| | The page, wood / bed of +8 | Game clock, wood / +8 | Game clock, bed of +4 |
|---|---|---|---|
| Second feeding 1 min late | Warmth 59 / 82 | 60 / 83 | 72 |
| **Second feeding missed** | **Dead at 9.4** / 12 health lost | **Lives, 52 health** / no health lost, warmth 61 | No health lost, warmth 21 |
| No wood at all | Dead at 3.7 / 7.5 | Dead at 3.5 / 7.0 | Dead at 4.7 |

3. **Question 1 tells the director something that is not so:** "without coal, one missed feeding kills him". The same sentence is in the weak points on the sheet and at the end of section 4.
   - It is a near thing. If the logs flame 6.5 minutes instead of 7, he does die, at 9.3 minutes.
4. **The reason for +8 falls away** (section 4, point 3). It says +4 is too little because he dies. At the game's speed +4 already saves him.
5. **My own last check was wrong here too.** I wrote "dead at 9.2 / dead at 9.8". My air did not warm up before dawn, as the game's does from 05:00. Please do not use those numbers.

Holds up:
- The air, the wind, the +29 fire and the 0.89 shelter match the log. Your sums repeat.
- The burning times and the count of feedings do not use the clock of the cold. They stand.

For the Lead:
- Please keep holding the coal questions.

Not proved: Unity. Wind and a blizzard in the hut are not counted, as the page says.

---

## Older check: SYS-COAL-1 again, the night air

**SEND BACK, for one table.** The night in the sums is 6.5 degrees warmer than in the game. I missed this when I passed the page.

Checked: `sums.py` run as it is, and again with only the air changed.

1. **The night air is -10.5 to -20.5 in the game, not -4 to -14** (`sums.py` line 11, page line 100).
   - The director set the start to -6 on 19 December (`loop-play-verdict-12-19`). The code shifts day and night by -6.5 (`FrozenDead.cs` line 21).
   - The logs show about -19 to -21 at midnight.
2. **So one mistake costs much more than section 4 says.** Made clothes, closed hut, 7-minute logs:

| | The page, wood / coal | With the game's air, wood / coal |
|---|---|---|
| Fed at dusk and once more | Warm / warm | Warm / warm |
| Second feeding 1 min late | Warmth 78 / 89 | Warmth 40 / 51 |
| **Second feeding missed** | 31 health lost / none lost | **Dead at 9.2 / dead at 9.8 min** |
| **No wood at all** | Dead at 6.3 / alive, 44 health | **Dead at 3.2 / dead at 4.7 min** |

3. **The line on the coldest hour changes:** +2.5 at a good fire, -10.5 at a coal bed, -14.5 with no fire. The page says +9, -4 and -8.
4. **"He has a bad night, but he keeps his fire" is then not true** for a missed feeding. With coal he dies too.

Holds up:
- The burning times, the feedings and the wood counts do not use the air. They stand.

Not proved:
- The page's +17 for a good fire. The game's log reads about +27 to +33 for a fed fire in the hull, 1.3 m away. A warmer fire helps while it burns, not when it is out.

---

## Older check: SYS-COAL-1 version 2, coal at home

**PASS WITH NOTES.** All seven notes are answered. Two facts should reach the director before he answers question 1.

Checked at `6e5e11919`: the page, the sheet and `sums.py`, which I ran again.

1. **Question 1 takes back more than his wish of 17 Dec** (section 8, sheet "To decide"). It says "a part of your wish". Before that wish a log flamed 17 minutes in shelter. Now it would be 7. So logs would burn less than half as long as before he asked for more. The 17 is on the page, but not in the question or on the sheet.
2. **In the open night wind a log would last 3 minutes, not 20** (section 3). That makes an outdoor fire less dependable, and he asked for fire to be dependable (`fire-easy-juggling-hard`). The page says it, the sheet does not. It also touches the raid, where a core thaws beside a fire.
3. **"The heat stays as it is" is read, not run.** The page says so. It fits the code: `fuelLastsMul` changes only the wood burnt away (`WoodFire.cs` line 71). But the 7-minute limit itself does not exist yet.

Holds up:
- Every number in both tables matches my run.
- `lifeS`, `lifePow`, forest fires and crash fires are now left alone, and the far-away fire is named.
- The commit of 17 Dec and the heater on the approved card are now named in the questions.

For the director, with notes 1 and 2 beside it: question 1. Then question 2.

---

## Older check: SYS-COAL-1, coal at home

**SEND BACK.** The finding is right: a log flames about 50 minutes. But the two settings that make it 7 minutes also change how hot fires burn, and the page does not say so.

Checked: the page, the sheet and `sums.py` at `f41977ae0`. I ran the sums again and read the fire code on `survival/one-1`. Heat figures below are my sums from that code, not a run.

1. **A 7-minute log would burn about 7 times hotter.** In `WoodFire.cs` line 316 heat is worked out from `lifeS` and `lifePow`. A split log of 2 kg goes from about 4 to about 29 kW, a round to 20 times its heat. The code's own note calls 8 to 20 kW a campfire. Today's x3 rule was built to leave heat alone ("heat out unchanged", line 71).
2. **So the table in section 4 is not proved.** It keeps a good fire at +17 before and after. Snow melt, drying, fire spreading and how far machines notice the fire may change too.
3. **Forest fires use the same two settings.** `ForestStand.cs` line 93: a 40 cm trunk would burn out about 34 times faster, and as much hotter. The page names only crash fires.
4. **"The crash night does not change" is only partly true.** The small crash fires choose their own thickness from these settings (`CrashWatchRig.cs` line 739). That line also stops `lifePow` at 0.5, and the proposal is 0.46. A fire planned for 8 minutes would last about 7. The page does send Coder 3 to the log fires.
5. **The director's wish on wood needs its source.** The commit `7abc8ed3c` (17 Dec) says "director 12-17, via the Lead: wood lasts x3 in the fire for the same warmth". Question 1 undoes that, but the question and the sheet do not tell him so. Only weak point 3 does.
6. **"One minute late: nothing lost" is not exact.** In the sums his warmth falls to 78 with wood and 89 with coal. No health is lost.
7. **He approved a picture that showed something else.** The card showed a heater that burns until morning. This page proposes less. `VEHICLE-QUESTIONS-1.md` says so, this page and its sheet do not.

Holds up:
- Every number in both tables matches my run: 50.4 minutes, 31 health lost, dead at 6.3 minutes, 44 health with coal.
- `lifeS` 120, `lifePow` 1.6, `burnSpeed` 3 and the x3 are in the code.
- Coal at home "as a comfort only" is decided (24 Dec). Two feedings a night was approved only to try (11 Dec).
- The page says no wind was counted and nothing was run.

For the director, once 1 to 5 are on the page: question 1 changes his own wish of 17 Dec. Question 2 replaces the heater on the card he approved.
