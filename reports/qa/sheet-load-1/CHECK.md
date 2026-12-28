# Check: SHEET-LOAD-1 joined with `395e1f927`, and cw34's new check 7

**PASS WITH NOTES. The loader changes nothing in the game with today's file, and I found no fault of its own. cw34 is red on purpose until the climb is mended.**

Checked at `f8db1673c` (`survival/sheet-load-1`), 27 December, park read to add 486. I read the page, the four gate logs, the cw34 night with check 7, the nine walks, the code against `395e1f927`, and two panel pictures. I ran no Unity.

1. **The five cw41 runs on this join have no run log in the folder.** The older joins have theirs (`runs/cw41_321f8f238_*.txt`). Here the proof is a line in `gates.txt`, new panel pictures, and facts files that are the same as the old ones to the byte. Files that did not change cannot show that a new run was made. Please add the five logs.
2. **The page counts nine walks, but there were eleven.** The two full nights are first walks too, both with the loader and the file: stuck 3 times and once. So with the file it is 1, 1, 0, 3, 1. This is still too few to say that the loader makes it more frequent. It belongs beside the table.
3. **Check 7 has never said ok.** The page says so. Until it does, it is not shown that the check can go green. It should be run again on the build with the climb mend.
4. **A red check 7 must be read by its place.** The page gives the rule: check 7 alone, at one of the two places on the bank. A stick at any other place is a new fault.
5. **It is not joined with today's play branch `4ec04a121`.** I looked: three files differ, one game file (`CrashWatchRestart.cs`) and two test files. None has a loader hook. Coder 3's join `343d49fe9` has both, but not check 7.

**Holds up**

- The join: one clash, one line in `CwProbe.cs`, both sides kept.
- The loader's code is the same as in the join I passed (`0b8a037ba`). Its lines in `CrashWatchPatrol.cs` are the same too.
- cw22 32 ok, cw29 22, cw31 16, cw34 6 and to 07:12. No red line and no exception.
- cw34 with check 7: checks 1 to 6 ok, check 7 red, 1 stick at (-21.2, -153.5).
- The walks: 1, 1, 0 with the file; 0, 2, 1 with it off; 0, 0, 1 without the loader. At all six sticks the free climb was on, with "no hold that way", and he touched `COL_BERM_Wedge_Nose_Open`.
- The game's `numbers.csv` is the same file as Systems' on `main`.

**Not proved (the page says so):** any seed but 1; cw30 on a joined build; a bad file in the real place; the F keys.

---

## Older check

### Check: SHEET-LOAD-1 joined with the settled play commit `321f8f238`

**PASS WITH NOTES. The loader may be merged as far as this check goes. The hold on it is the Lead's (add 223).**

Checked at `0b8a037ba` (`survival/sheet-load-1`), 27 Dec, park read to add 462: the page, all nine new logs, the code against `321f8f238` and against the join I passed. I ran no Unity.

1. **It must be joined once more.** Coder 3's mend 7 (`67556663d`) changes `CrashWatchPatrol.cs`, where the loader has hooks. Then cw41 again. The page says so.
2. **One seed, one run of each gate.** The page says so.
3. **The hull walk in cw34 is not free of sticks.** "Stuck 0 times" is the trips for wood. On the way to his place in the hull he stuck 2 times in 28 s. That is the open question of what stops him in the hull mouth, not the loader. The page should say which part the 0 counts.

**Holds up:**
- **The clash.** Line 45 of `CwProbe.cs` keeps both sides: the two gates of the play branch come first, then cw41, then the rest unchanged.
- Apart from that one test line, every line the loader adds or removes is the same as in the join I passed (`32ff6ca2a`).
- All nine runs: PASS, no FAIL line, no exception. cw22 32 ok, cw29 22, cw31 16. cw34 ran to 07:12.
- File on against file off: 101 values, none differ.
- After a death: 122 lines compared, 0 differ, with health 40 and with all 101 changed. A bad file: the last good one, 4 hits.
- The game's `numbers.csv` is the same file as Systems' on `main`.
- `gates.txt` now has the nine lines that were missing.

**Not proved (the page says so):** any seed but 1; cw30 on a joined build; a bad file in the real place; the F key.

---

## Older check

### Check: SHEET-LOAD-1 joined with the play branch at `55bfdd8e6`

**PASS WITH NOTES. Every rerun I asked for is done and green. The loader has no open fault that I know of on this join.**

Checked at `32ff6ca2a` (`survival/sheet-load-1`), 26 Dec, park read to add 268: the page, all nine logs, the code against `55bfdd8e6`, two panel pictures. I ran no Unity.

1. **This is not yet the settled play branch.** `55bfdd8e6` was sent back (`reports/qa/one-world-1/CHECK.md`) and more commits are coming. The page says so. The next join needs the gates again, at least for the files that clash.
2. **`gates.txt` has no line for this join.** The page says it has "one line per run". It ends at `e355da9f3`. The nine new logs are in `runs/`, so nothing is lost.
3. **"The first beat after the thaw is full" holds only while the fire keeps its heat.** `SwarmSleeper.cs` fixes the blast one beat ahead, from the thaw's speed at that moment, and then sets the thaw to 1. If the fire weakens in that last gap but still burns, the ice breaks a little before the thaw is full. From the code only. This is for the line to Systems, not a loader fault.

**Holds up:**
- All nine runs: PASS, no FAIL line, no exception. The counts are right: cw22 32, cw29 22, cw31 16.
- cw34 ran to 07:12, stuck 0 times, the probe helped 0 times, 5 pieces fed.
- File on against file off: I compared the two result files, 101 values each, none differ.
- Health 40 and all 101 changed: 101 read back before and after the death, 122 lines compared, 0 differ, the restart by itself after 3.0 s.
- Bad file: refused, the last good one in use, 4 hits on patrol and in the raid. The panel picture shows it.
- **The join lost nothing of Coder 3's.** Against `55bfdd8e6` the game code differs only by the loader, its hooks, and a few sums moved into their own functions with the same rule.
- The game's `numbers.csv` is the same file as Systems' newest on `main`.

**Not proved (the page says so):** any seed but 1; cw30 on any joined build; a bad file in the real place; the F key.

**For the Lead:** the hold is yours (add 223). If it is lifted, the order matters: the loader goes in after Coder 3's next commit passes, with one more join.

---

## Older check

### Check: SHEET-LOAD-1 joined with `0b3b40d4e` (interim)

**PASS WITH NOTES as an interim commit: both join points of my last check are closed. Not for the merge; the page and the coder say the same.**

Checked at `0000dcd94` (`survival/sheet-load-1`), 25 Dec: the join code, the changed gate, the three cw41 logs, the page. I ran no Unity.

1. **On `0b3b40d4e` only cw41 was run.** cw22, cw29, cw31, cw34, the file-off comparison and the last good file are from `e355da9f3`. They must be run again on the settled commit. The page says so.
2. **The pick-up and the death are the gate's own.** It moves him to the rifle, calls the pick-up and kills him. The page says so.

Holds up:
- The start rounds are counted at the pick-up (`CrashWatchMags.cs`), or at the arming when the rifle starts in his hands. Logs: 90 at the start and 315 with the crash cases, as the sheet says.
- Health 40, killed with a raid machine alive: the restart came by itself after 3.0 s. 101 of 101 numbers and 4 hits, before and after.
- All 101 numbers changed, then a death with no raid: 101 of 101 in both worlds.
- Both runs: 122 lines compared between the worlds, 0 differ.
- Today's file: 0 written, 21 of 21 results as the sheet says.

Not proved: the F key and a death by cold or bite with a changed file; any seed but 1.

For the Lead: whether the HOLD stays is yours.

## Older check

### Check: SHEET-LOAD-1 on `e355da9f3`, the last good file and the control nights

**PASS WITH NOTES for the loader on `e355da9f3`. Not ready to merge: it clashes with the play branch, as the page says. Two things to settle at the join are not on the page (1 and 2).**

Checked at `822a91d55` (`survival/sheet-load-1`), 25 Dec: the page, the code changed since `d9c307aa3`, the logs behind each table, the last-good panel picture. The play branch is at `0b3b40d4e`. I ran no Unity.

1. **At the join, the call that counts his rounds must move to the pick-up of the rifle.** The loader works out `check.rounds_start` and `check.rounds_crash` when the crash world arms him (`CrashWatchPatrol.cs`, the clashing lines). On `0b3b40d4e` the rifle then lies in the hull and the pack has no magazine. Left there, the panel would count 45 rounds for the sheet's 90. The page names the clash and the magazines, but not this. From the code only.
2. **The loader has not met the restart after a death, and the page does not say so.** On the play branch a death loads the scene again. The loader then puts the old numbers back, starts again and writes the file's numbers a second time. No run covers that. Wanted with the join: one run with a changed file, a death, and all 101 numbers read back in the restarted world.
3. **The last good file was proved with hand-given paths only, not with a bad file in the real place.** The page says so. The code for the real place is the same lines with another path.

Holds up:
- **The stick is not the loader's on `e355da9f3`.** I read all eight nights: 3 without the loader code, 2 with the code and the file off, 3 with the file. Each PASS, each to 07:12, each one stick at (-22.7, -152.2) between 02:23 and 02:27 on the way to the pile, the probe never helped.
- Coder 3's counts are right: 7 older nights, 6 with no stick and 1 with 11; three later ones with none. A fourth on `0b3b40d4e` (`cw34_r2`) also has none.
- The last good file: health 40 was kept, a bad file was given, and a machine still took 4 hits on patrol and in the raid. The panel names the bad row.
- With no last good file the game keeps its own numbers and says why.
- 101 of 101 numbers read back, with today's file (0 written) and with all changed. The clock began at 21:01.
- The game's `numbers.csv` is the same as Systems' newest on main.
- cw22, cw29 and cw31 PASS on `e355da9f3`, full logs in `runs/`. The 60.96 minutes is in its log.
- My six older notes are answered.

Not proved:
- Why Coder 3's folder shows no stick and this one always shows one.
- Whether the loader made the heavy stick on `1f88dd04e` worse (the page says so).
- cw30 on any joined build (the page says so).

For the Lead: whether the HOLD stays is yours.

## Older check

### Check: SHEET-LOAD-1, correction to my own finding 1

**My finding 1 below left out a red run.** I wrote that the play branch passes cw34 without the loader. That is true of 8 full seed 1 nights in Coder 3's logs. A ninth, `cw34_1e.log` (25 Dec 04:19, no loader), stuck 11 times at the same place, and the probe had to help once.

1. The places match: (-22.8, -151.7) toward (-22.6, -152.3) there; (-22.7, -151.8) and (-22.7, -151.9) toward (-22.7, -152.3) on the loader branch. Same leg, the way back with a lath.
2. So the loader did not create this fault. It is an open bug of the play branch.
3. The loader branch stuck in 2 of 2 nights, the play branch in 1 of 9. Two runs are too few to say whether the loader makes it more frequent.
4. The verdict on the loader stays PASS WITH NOTES. Whether the HOLD stays is the Lead's call. The red cw34 alone no longer shows a fault in the loader.

The other findings below stand.

## Older check

### Check: SHEET-LOAD-1, the game reads the balance sheet (raider coder)

**PASS WITH NOTES for the loader itself. Not ready to merge.** The night gate cw34 is red on this branch, and the play branch passes it without the loader. The page does not say the second half.

Checked at `d9c307aa3` (`survival/sheet-load-1`): the page, the loader, the hooks in the game's code, all logs, one of the two panel pictures. I ran no Unity. Newest park note: add 223, loader on HOLD.

1. **cw34 passes on the play branch, and the page leaves that out.** Weak point 8 says "red on this build, and also without the file". That reads as if the loader has no part in it. The saved runs, all seed 1:

| Build | Loader code | Result | Stuck on the wood trips |
|---|---|---|---|
| `4ed8d7a66`, before the join point | no | PASS | 0 |
| `511666a63`, the join point `1f88dd04e` plus the old boulders taken out | no | PASS | 0 |
| `d9c307aa3` without the file | **yes** | 2 failed, dead at 04:45 | 27 |
| `d9c307aa3` with the file | **yes** | 1 failed | 15 |

   "Without the file" switches off the file, not the loader's changes in the game and in the test. So the branch itself is not cleared. No run exists of `1f88dd04e` alone: the first passing run is older but has the boulders, the second is newer but has them out. Chance, the join point and the branch are all still open.
2. **"It touches the hull nose and the snow bank" is more than the log says.** The log lists what lies within 0.7 m of him. The same list has the lath he holds and the unseen capsule round his body (`Hold (hosted)/branch`, `body keep-out`); the page names the lath but not the capsule. And, as the coder says, only the run without the file has this list.
3. **A bad file does not keep the last good one.** The format asks for that: "Refuses the whole file, keeps the last good one". The loader falls back to the numbers in the code and assets. Today they are the same. Once the sheet has been changed, one bad row takes the whole game back to the old balance. The page says "The format asks for this", which is true only of the refusing. The notice is on the F12 panel and in the log, so a player who does not press F12 does not see it.
4. **Only two numbers were changed and seen to act:** `swarm.health` and `swarm.bite_every_s`. For the other 98 the proof is that the setting holds the new number, and for some a worked-out result. The start hour is one of them: no run starts at 19 or 21. The heading "A changed number takes effect" should say this.
5. **"60.96 minutes with two burning neighbours" is in no log on the branch.** A remark in the code says 61.
6. **For the older gates there is one line per run** (`gates.txt`, `cw30_runs.txt`), not the logs. I could read cw41 and cw34 only.

**Holds up:**
- The game's `numbers.csv` is the same as Systems' newest on main, with the start hour 20 and limits 19 to 21.
- Today's file: 0 written, and all 100 numbers are the same with and without it. I compared the two lists. 21 of 21 results match.
- Health 40: 4 hits on patrol and in the raid, against 2. Bite times are as in the table.
- Nine bad files refused, each with its reason. The start hour 12 is refused.
- Both machines' health and bite time come from one number, as the director decided.
- The code changes in the raid, the charger, the swarm and the night air only move a sum into a function. I found no changed rule.
- It joins the play branch at `e355da9f3` without a clash.

**Not proved:** that a play with a changed sheet feels as the sheet says; that F12 opens the panel by key (the page says so); the saved clothes price beating the sheet (read in the code by the coder, and I read the same).
