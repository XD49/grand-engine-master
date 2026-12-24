# Check: ENV-1, holes freeze over again and are saved

**PASS WITH NOTES.** The growth follows the approved rule and the gate is green. A hole made during the night, or loaded during the night, stays open a whole day longer, and the page does not say so.

**Update, 24 Dec:** Systems answered note 6. Ice grows at night only (SYS-ENV-1 rule 6, `a0a376c63`). It is Systems' ruling, not the director's. Notes 1 and 2 are written into the rule; the code does not meet note 2 yet.
- **One new line there does not fit the game.** It says one small machine (60 kg) can cross at 4.1 cm, about 8 minutes into the night. The sum is right. But the code treats all ice under 5 cm as open water (`MinWalkIce`), so nothing crosses before dawn.

Checked at `14389bdc9` on `survival/env-1`: the page, the freezing code, the gate code, the green run, both red runs, the three re-runs and the three pictures. I ran no Unity. Notes 1 and 2 come from reading the code and doing its sum by hand.

1. **Only a hole made before dusk is shut at dawn.** The ice needs one whole night to reach 5 cm, and by day nothing grows.
   - Made 30 s into the 10 minute night: 4.8 cm at dawn. Made at midnight: 2.5 cm.
   - Both then stay open all the next day and shut during the second night.
   - Fights at night will make many such holes. The gate only makes holes by day.
2. **Loading at night loses up to a tenth of a night.** The code adds ice in ten steps a night. The part since the last step is not in the save, and loading sets it to 0.
   - A hole made before dusk can then have 4.5 to 4.97 cm at dawn, just under the 5 cm that carries. It stays open one day more.
   - The gate saves and loads by day only, so it cannot see this.
3. **`ice_night_0_hole.png` shows no hole.** It is captioned "the hole by day" and the page points to it. The gate takes the picture in the same frame as it makes the hole, which is probably why. The other two pictures do show what they say.
4. **"He crosses with no pack" was not walked.** The gate puts him on the 5 cm ice and he stands there for 3 s. It holds.
5. **Gap 3 of the page is out of date.** It still says the approved page has 2 m for adding up weights. The director approved 8 m on 24 Dec (SYS-ENV-1 line 5).
6. **"At night only" is not in the rule.** Rule 6 says "in one night". The table in section 2 says "Cold: grows back" (line 38), and the day is -12 degrees. The page marks it openly as the coder's reading. Systems should say yes or no, with note 1 in mind.

Holds up:
- 5 cm after one night, 10 after two and 15 after three on river ice. After three nights no point differs from before the hole.
- With a full pack he goes through one night's ice (180 kg on ice that holds 88).
- He is not shut in: 8 holes, two nights each, 0 stuck.
- A burning fire keeps its ice thin. When it is out, the ice grows back.
- 71 points saved and loaded with no difference. The save format did not change.
- Both red runs are kept, and "he was still climbing" is in the second one.
- The re-runs are green: 48 holes with 0 stuck, 0 of 5,760 frames over 50 ms, two Plays, fire through 15 cm in 13.8 min.
- The scenes in `14389bdc9` are the same as before the gate runs. Do not use `01cbf303e`.

Swarm faults and raid clock: my notes are closed. The UNPROVEN last line has not been seen in a run, and the page says so.

Not proved, and the page says so: a real close and restart of the game, a log or a dead machine in the hole, and the one world, which has no breaking ice yet.

---

## Older check: ENV-1 ice playground and the raid faults, second delivery

**PASS WITH NOTES.** Accept. What I sent back is answered.

Checked: `survival/env-1` at `07e432d09`: `ENV-1.md`, the gate files, `RAID-FAULTS.md` with its runs, the sound list, the swarm plan, and 2 of the stills. Nothing was run.

1. **The proof for 8 m is a run that failed.**
   - `patch_6m_against_8m.txt` ends "GATE FAILED". He was stuck in a hole, and a breaker did not get out.
   - The report quotes the file and does not say this.
   - The final gate is clean: 48 holes, nobody stuck.
2. **The approved page still says 2 m and 14 bodies on one patch.** The code says 8 m. Systems must correct SYS-ENV-1, and he should be told.
3. **Whole-game stops of 0.1 to 0.4 s are not explained.** The worst is 446 ms. "Not the ice" is stated, the cause is not found. The report says so.
4. **The bot dies in 1 of 10 siege runs.**
   - The fix changed the bot, not the check. The bot now sees machines and banks.
   - The gate can still go red by chance. The Lead must decide whether a fair death counts as red.
5. **The breaker fix has two full clean runs.** It is not on `survival/one-1` yet. The report says so.
6. **He has no shovel in the game, and the pack's weight on ice is a slider.** So the plan's first test, empty then full, is a slider test. The report says both.
7. **The swarm plan leaves out the raid at his base.** Decided: a raid called at the base still hits the base if he escapes (`the-watcher-idea`).
8. **The stills carry no mark on the picture.** Old body and old text HUD. The report says not to show them to him as the game.
9. **The slope check stops at 3 m.** It does not show a full 34 m charge. The report says so.

Fixed since the last check: the report and gate files are saved, the three bot questions are answered, the shovel opens ice in the code, the river mouth has its still. On slopes 8 of 8 breakers crashed before, and 8 of 8 run now.
