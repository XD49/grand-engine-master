# Check: SYS-ICE-2 again, the cold

**PASS WITH NOTES.** The new times come out of the script, with the game's day and night air.

Checked at `e900b791d`: section 3 only, and `sums.py`, run again.

1. **The midnight rows use the slow night clock** (see the check of SYS-COAL-1, point 1). At midnight the air hardly changes in the minute or two that counts. So I expect a change of seconds, not of meaning. Run it again when the file is fixed.

---

## Older check: SYS-ICE-2 again, the notes and the air

**PASS WITH NOTES.** My notes are in. One table needs new numbers, because it starts from air that is too warm. I missed that the first time.

Checked at `69e0f4cd3`.

1. **The air is -6 by day and -10.5 to -20.5 at night in the game,** not -4 and -4 to -14 (`sums.py`, `wet`; page line 96). The director set it on 19 December (`loop-play-verdict-12-19`). Section 3, in made clothes, dead after:

| | The page | With the game's air |
|---|---|---|
| Day, 0.3 m | Never | Never |
| Day, 1 m | 3.2 min | 2.5 min |
| Day, 1.2 m | 2.3 min | 2.0 min |
| Midnight, 0.3 m | 2.9 min | 1.6 min |
| Midnight, 1 m | 1.4 min | 1.1 min |
| Midnight, 1.2 m | 1.3 min | 1.0 min |

2. **In the coat, a wet leg by day kills him** after 7.2 minutes (line 54). The page says 61 health left after 15.

Holds up:
- The result does not change: by day the near shore, 1.5 minutes away, is still in reach. At night it is not.
- The coat's first row, seed 3's 14 m of open water and the sheet are corrected as I asked.

---

## Older check: SYS-ICE-2, the frozen lakes on the way

**PASS WITH NOTES.** All the numbers I ran again repeat, and the correction of SYS-ENV-1 is honest.

Checked at `104a971ef`: the page, the sheet, `sums.py`. I made the land files again with `sys-wreck-2/land.py` and ran the sums on them.

1. **"In the coat every time is about a quarter shorter" has one bad exception.** By day, knee deep, the page says "Never" for made clothes. In the coat his warmth is empty after 10.8 minutes, and after 15 minutes he has 61 health left. Line 54 hides that.
2. **The time saved has no line in the scripts.** `sums.py` and `land.py` do not print the 5, 19 and 8 seconds (line 24). I worked them out myself: 5.2, 19.5 and 7.5. So they are right, but the next reader cannot repeat them.
3. **The creak is weaker than the rule he approved.** Approved on 15 December: "It cracks and warns, then breaks". The page says openly that near a mouth the creak gives 0.3 m, and that the crack gives 1.2 s. The crack still keeps the rule. The Lead should know that it hangs on the crack alone.
4. **After all five changes, seed 3 still has 14 m of open water on his line.** Only change 5, moving the way, mends that. Changes 1 to 4 do not, and the page does not say so.
5. **Seed 2's lake is on the way to the Watcher,** and that way now ends at 300 m, not 820. With the new way I get 115 m of ice, not 112. Nothing else changes.
6. **At night "he cannot tell dark ice" is a guess.** The page says so (line 95). Two rows of the table rest on it.

**The open water and break metres you asked about:** all repeat. Seed 1: 0 and 0 today, 2 and 6 with your edge. Seed 3 to the gate: 14 and 1, then 14 and 6. Seed 3 to the sleeper: 0 and 1, then 7 and 56, and 6 with the 2 m edge.

Holds up: 12.5 m of open water at a mouth, breaks to 13.4 m, creaks to 13.7 m. The dark ring is 3 m today and 9 m with your change. All death times repeat.

**For the Lead:** the thin edge of 2 m instead of 4 changes a number of the SYS-ENV-1 plan. His yes on the board that I have on record is for the 8 m weight rule. I found no yes or no to the width.
