# Check: LD-FAR-1, second check

**PASS.** All my notes are in.

Checked at `53e16f2a2`: the README. I also ran `far1.py` again on seeds 1 and 2: same distances and same shares through the fog.

- It says the closed line is not decided.
- It says the fog's height rule is on Coder 3's branch only.
- It names both ways on seed 2: 8.5 m of mast for the one at 346 m, 18 m for the one at 405 m.
- It says the mast is not ready to decide.

---

## Older check: LD-FAR-1, what he sees of the cliff line

**PASS WITH NOTES.** Both answers hold on the calculated land. Nobody has looked in the game.

Checked at `791ffe569`: the README, the three views, `far1.py`. I ran the script again on seeds 1 to 3: same numbers, and the pictures match pixel for pixel. I read the fog on the Coder's branch (`1e017d397`). I ran no Unity.

1. **A 10 m mast is enough for one hand way on seed 2, not both.** The way at 346 m needs about 8.5 m, the one at 405 m about 18 m. The README says only "seeds 1 and 2".
2. **The mast itself was not calculated through the fog.** 20 to 22% of the wall comes through at those ways. The README says it does not know if a thin mast reads. So it is a question for a test, not yet a choice for the director.
3. **The fog table is up to 3 points too kind near 150 m.** The script joins the fog's points with straight lines, the game with a curve. Half way up the cliff at 150 m I get 29%, not 31%. No answer changes.
4. **The closed cliff line is not decided.** The README does not say so.
5. **The 10% limit and the 4 grey steps are guesses.** The README says so. Only a still from the game can settle them.

Holds up:
- No place for a hand way stands on the skyline from the crash, on any of the three seeds. The 8 spots around the crash give none either.
- The hand ways in open sight are 1, 2 and 0 from the crash, and 0, 1 and 2 from coal.
- The nearest top, its height in view and its share through the fog all repeat.
- The faults come first, and the pictures say "Not the game".

**For the Lead:** the day fog's height rule is on the Coder's branch only, not on `main`. Until it is merged, this answer describes a game that `main` does not have.
