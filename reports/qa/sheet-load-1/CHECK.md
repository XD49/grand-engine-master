# Check: SHEET-LOAD-1, correction to my own finding 1

**My finding 1 below left out a red run.** I wrote that the play branch passes cw34 without the loader. That is true of 8 full seed 1 nights in Coder 3's logs. A ninth, `cw34_1e.log` (25 Dec 04:19, no loader), stuck 11 times at the same place, and the probe had to help once.

1. The places match: (-22.8, -151.7) toward (-22.6, -152.3) there; (-22.7, -151.8) and (-22.7, -151.9) toward (-22.7, -152.3) on the loader branch. Same leg, the way back with a lath.
2. So the loader did not create this fault. It is an open bug of the play branch.
3. The loader branch stuck in 2 of 2 nights, the play branch in 1 of 9. Two runs are too few to say whether the loader makes it more frequent.
4. The verdict on the loader stays PASS WITH NOTES. Whether the HOLD stays is the Lead's call. The red cw34 alone no longer shows a fault in the loader.

The other findings below stand.

## Older check

# Check: SHEET-LOAD-1, the game reads the balance sheet (raider coder)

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
