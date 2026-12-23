# Check: SYS-COAL-1 version 2, coal at home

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
