# Check: SYS-DEMAND-1, wood to coal to oil

**PASS.** Second version (`37358a278`). Systems' part of all seven notes is fixed. It can go to the director.

Checked: the page and the sheet.

- **The first coal** comes home on foot with the sledge, now in SYS-VEHICLE-1 too.
- **The sledge cannot carry a crate yet.** This is now weak point 5 on the page. The sheet does not show it.
- **The sheet** now says what is decided, that the numbers are proposals, that the night's fuel is a guess, and that the kills will be lower in play.
- **Still open, for the Level Designer:** LD-GEN-2 line 107 puts the first coal "one step out, on a sled road". It must be in reach on foot.

For the director: the page's three questions.

---

## Earlier check

**PASS WITH NOTES.** What is marked as decided is right, and the sums are right. Three pages disagree about how the first coal comes home.

Checked: the page, the sheet and `sums.py` at `6d67a42ac`, against the decisions, SYS-VEHICLE-1, SYS-CARRY-1 and LD-GEN-2.

1. **The first coal: three pages, two answers.**
   - This page: on foot with the sledge, the same day as the first turret. The motor sled comes later.
   - SYS-VEHICLE-1 line 133: "The first coal comes home on logs", on a motor sled, from 2.2 km.
   - LD-GEN-2 line 107: "one step out, on a sled road".
   - The motor sled comes after the second base (decided 23 Dec). So the other two would leave the first turret without coal.
   - Your own SYS-VEHICLE-1 needs the fix, and the Level Designer needs to know the rule.
2. **The sledge cannot carry a crate today.** SYS-CARRY-1 line 254 says it takes logs only. The page needs it for the first coal and does not say so.
3. **The "exactly full" crawler rests on guesses.** 12 loads of coal and 8 of oil follow from the inputs. But SYS-VEHICLE-1 line 405 calls the 8 logs a night one of "three crawler numbers" that "are guesses with no sum behind them". This page does not repeat that.
4. **The sheet does not say the numbers are proposals.** The page does. On the sheet they read as facts, and nothing shows what is decided.
5. **"Kills 2" and "kills 4" lost their warning.** SYS-VEHICLE-1 says both "will be lower in play", because slow turning and misses are not counted.
6. **"Full speed" can mislead.** A turret by itself fires at a quarter speed (decided 23 Dec). Coal gives that, not the speed when he holds it.
7. **"Two thirds of a big tree" is right with 6 logs.** SYS-VEHICLE-1 line 310 still says half.

**What is decided:** correct. Wood too weak for the turret, and logs as the poor engine fuel, are both his words in `game-concept-12-23`. Oil as the third fuel is openly marked as your choice.

Holds up: all crawler and turret sums, the two feedings a night, and the weak points first.

For the director: only the page's own three questions.
