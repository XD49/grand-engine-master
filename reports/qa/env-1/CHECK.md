# Check: ENV-1 ice playground and the raid faults, second delivery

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
