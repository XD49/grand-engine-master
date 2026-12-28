# Check: OFFICE-GATEFIX-1, the 15 gate runs

**PASS.** 15 of 15 logs say PASS, with no FAIL line and no exception.

Checked at `e22bd3cb7` on `office/gatefix-1`: the new section and all 15 logs. I ran no Unity. Newest park note: add 211.

- cw24, cw25 and cw28 ran on seeds 1, 2, 3, 7 and 13, on `eb6c80a9f` with the relock commit `1ab6ccb21`. This closes the older note 1 for that build.
- **They are not runs of the newest build.** The page says so. The play branch is at `5db476ec6`, and the snow fix comes on top.
- A relock between 1 and 5 s after the loss still has no case of its own. The page says so.

## Older check

# Check: OFFICE-GATEFIX-1 follow-ups

**PASS.** The three small repairs are done, and the logs show them.

Checked at `3a0ebf362` on `office/gatefix-1`, against `435f80b8c`. I ran no Unity.

- **The number of safe places tried is printed now** (note 5 below). On seed 1 all seven rocks hid him at the first place tried, with 0 that showed him, and the gate passes. Only seed 1 was run with the new line.
- **Bad case 2 was run again on the final probe.** It is still red, 1 FAILED, with the same message.
- **The page says the red pole log was not kept** and quotes the one line that is left. That line cannot be checked, and the page is open about it.

Still open from the check below:
- Note 1: the gates have not run on today's play build. That waits for Coder 3's merge.
- Note 3: the Lead ruled that the whole 5 s is the same lock. The gate does not have it yet.
- Notes 2, 4, 6 and 7 are accepted limits; nothing changed there.

---

## Older check

# Check: OFFICE-GATEFIX-1, the repaired cw24, cw25 and cw28 gates

**PASS WITH NOTES.** The repair is sound and the bad cases go red. The green results are for the older play build, so the three gates must run again on today's build.

Checked at `435f80b8c4` on `office/gatefix-1` (gate change alone: `077df4601`): the page, the whole code change, and the result lines of all 23 logs. I ran no Unity. Newest park note: add 164.

1. **No repaired gate has run on today's play build.** The runs are on the game of `923aeb373`. `70c76666c` changed the crash world (`CrashWatchRig.cs`, `CrashWatchRocks.cs`, `CrashWatchPatrol.cs`). The page proves only that the change can be taken over without a conflict; I repeated that and it is true. Run cw24, cw25 and cw28 on seeds 1, 2, 3, 7 and 13 after the merge.
2. **cw24 is weaker for running away, and the page says so.** It takes the flattest or most downhill of up to 48 ways. The old gate took the first good one. So a pass now means "he can outrun the light on a good way", not "he can outrun it". On seed 2 he is faster by only 0.04 m a second (2.34 against 2.3). Uphill he was slower (1.81, OFFICE-TRACE-1).
3. **The game's "same lock" lasts 5 s, the ruling says 1 s.** In `GazeRig.cs` (state Lost) he is locked again without a new count at any time in the 5 s wait, if he is back in the pool and in sight. The gate tests only the first second. If it happened between 1 and 5 s, the gate would say "NO SECOND LOCK", which would be wrong. The Lead must say which is right.
4. **The flash check is weaker for a slow search.** The expected time now contains the measured search, so it tests only the 5 s wait. The search itself may take up to 11 s; before, about 4 s was the most. This follows the ruling, and the page says so. The longest seen is 7.4 s.
5. **cw28 can hide a bad place.** If up to five safe places show him and the sixth does not, it passes and prints nothing. Print the number tried. With 1 of 1 it goes red, as the bad case shows.
6. **cw28: a place at the edge of the searched field counts as safe on its unsearched side.** `GfSafe` treats a neighbour outside the grid like one with no room. The check at his real feet covers most of this.
7. **The +10 is tested loosely, as before.** Any rise of more than 1 passes (`lockAdds - 9`). The logs show 11.1 to 11.2, so nothing is wrong today.

The five points Office Lead asked about:

| Asked | Answer |
|---|---|
| Uphill not tested | Yes, weaker: note 2 |
| Quick relock only with a pole, before the last path change | Accepted. The sprint loop is what it tests. It has no natural case on five seeds, so it is not covered by the normal runs |
| Runs on for up to 1 s | Accepted. It can only help him into the open; if he is still hidden he fails, and a relock is checked |
| Bad cases before the last two changes | Accepted for the messages they test. One rerun of cw24 bad 2 on the final probe would close it, because the 1 s run-on sits just before that check |
| cw28 tries up to 6 places | Note 5 |

Holds up:
- 15 of 15 final logs say PASS, with no FAIL line. Every log names the graphics card.
- The four deliberate or older bad logs each say 1 FAILED with the message the page quotes.
- All numbers in the cw24 table agree with the logs.
- The copied sight test follows the game's own rays for a standing man.
- cw25 keeps its 0.01 tolerance and waits at most 0.43 s.
- No game code is changed.

For the Lead:
- **Same lock: 1 s or the whole 5 s wait?** My pick is the 5 s, because the game already does it; then only the gate's wording changes.
- **For the director, already open:** may the light be faster than he is uphill?

Not proved: anything on `70c76666c`; the pole case on the final probe; the red pole run before the 1 s run-on (the page quotes it, its log is not in the commit).
