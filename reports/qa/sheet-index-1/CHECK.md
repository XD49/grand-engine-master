# Check: SHEET-INDEX-1, second reading (`6e92007ab`)

**PASS.** All eight notes are mended. One line is missing in list 1.

Checked on main, 26 Dec, park read to add 342: the page's changes, both CSV files, the picture, and `index.py`, which I ran in a copy. It stops on nothing and writes the same two CSV files. Paper only; no Unity.

- **Counts:** 446 rows, 62 / 5 / 244 / 121 / 14, the same on the page, in the CSV, in the script and on the picture.
- **The loader's file is safe on the two rows that mattered:** `gear.flash_carried` 2 is DECIDED, and `rifle.most_spare` holds "no cap" and no number.
- **`patrol.machines` as the code's stand-in is right.** His range of 3 to 5 stands in the words.
- **List 2:** 22 rows name a page and 21 do not. The four new quotes I looked up are on their pages (weak spot, resting stamina, stamina at a fire, first shiver).
- **`watch.sight_m` "not in the game" holds by reading.** I found no fog or sight setting in the code at `3c907c0f7` that follows being watched. The row says that it is a try and his to tune, which is right.

**One to add:** list 1 should have the oil can. The decision is 10 litres; the older fire scene has 3 (`FireSceneSettings.asset` line 108, `canL`). Systems' own `SYS-ENV-1.md` lines 247 and 350 say so.

Not checked: the rest of list 1, the 244 Systems' rows one by one, the Google sheet.

For the Lead: whether the 43 numbers of list 2 go onto the sheet is still open.

---

## Older check

### Check: SHEET-INDEX-1 (every number the balance sheet must hold)

**PASS WITH NOTES.** The index is complete enough to build from and its counts are right; but one decided number is marked as a stand-in, one row holds a number he removed, and 13 rows of list 2 do stand on a page.

Checked at main `ea927b474`, code at `3c907c0f7`. I ran `index.py` in a copy: it stops on nothing and writes the same CSV. I read all 58 DECIDED rows against the memory notes and DECISIONS.md. Paper only; no Unity.

1. **A decided number is marked STAND-IN: `gear.flash_carried` = 2.** The director decided it on 23 Dec: "max 2 flashbangs carried" (memory/the-watcher-idea line 40; DECISIONS.md line 215). Systems' own page says "Decided" too (`SYS-GEAR-1.md` line 48). So it is 59 and 244, and the picture and the tables change with it.
2. **`rifle.most_spare` is marked DECIDED with the value 6.** What he decided is that there is no cap: "as many as the stack can take". The page says that the row goes away, but the CSV is what the loader coder reads, and it says 6, decided, `on`. The row should not carry DECIDED and a value together.
3. **List 2, "on no page", is wrong for 13 of the 43.** The search looked for the code's field name only, as the page admits. These stand on Systems' pages:
   - 0.7 speed under 60 health and 0.3 under 25, four rows (`SYS-WRECK-3.md` line 47)
   - the last pulse kills within 8 m and throws within 16 m, two rows (`SYS-RAID-DAY-1.md` line 36)
   - hanging 2, climbing 6.5 and a leap 12, three rows (`sys-carry-1/FIRST-TABLE.md` lines 25 to 27)
   - a work swing 2.25 stamina and 1.5 s, two rows (`SYS-COST-1.md` line 82)
   - searching a body 1.5 s (`SYS-WRECK-1.md` line 53)
   - the charger runs 34 m (`SYS-VEHICLE-1.md` line 364)
   
   Nobody decided them, so that part holds. The title, the picture and the sentence "Nobody has chosen them on a page" should say "nobody decided", or the rows should name their page.
4. **`patrol.machines` = 3 is marked DECIDED.** His word is a range, 3 to 5. The row says so in its words, but the mark and the value alone read as if he chose 3.
5. **58 is a count of rows, not of decisions.** "One big one after every 5 small" is three rows (`big.every`, `raid.ring1_big_after`, `raid.ring2_big_after`). "One core makes about 4 flashbangs" is two. Weak point 1 and the picture read as 58 separate numbers.
6. **Four numbers from DECISIONS.md have no row, and "Left out on purpose" does not name them:** a big falling stone takes 60 of 100 (line 237); the oil can is 10 litres (238); machines climb walls up to 1.5 m, left loose for now (230); less visibility while watched, about 60 m, a try (100).
7. **Today's wind rule has one row but two numbers.** `height.wind_now_share` holds 0.033. The cap, at most double (`windMaxGain` 2, `OneSnowSettings.asset` line 102), stands only in list 1.
8. **List 1 misses the thaw time.** The crash world has 120 s; `SwarmSleeper.cs` and the siege scene have 180 (Systems' own `SYS-SHEET-1.md` line 121).

Holds up:
- **All counts agree** between page, tables, CSV and picture: 441 rows, 58 / 5 / 245 / 119 / 14; names 108 / 115 / 218; 27 of the 58 not in the crash world; 43 rows in list 2; 26 lines in list 1.
- **The other DECIDED rows** match their note or DECISIONS line.
- **`jump.high_m` 0.51 is safe.** DECISIONS.md line 277 has "Jump height stays 0.51 m".
- **The wind curve is as Systems says:** decided on 24 Dec, and the game still has 0.033 for each 10 m, at most double.
- **The second patrol is off:** `patrol2On = false`, 7 machines at 22.5.
- **Spot checks in list 1 are right:** 20 matches and 10 sticks in the loop's code, bench 2.8 m and 4.5 m, pond edge 6 and 7.5 cm, cold healing 0.2 a second on SYS-STATE-1.

Not checked: the other lines of list 1; each of the 245 Systems' rows against its page; the Google sheet itself.

For the Lead:
- Systems asks if the 43 numbers go onto the sheet, on a tab of their own. After note 3, "nobody decided" is the right name for that tab; "on no page" is not.
