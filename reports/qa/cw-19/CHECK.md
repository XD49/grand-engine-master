# Check: WORLD-CW-19

**PASS WITH NOTES.** The table matches the bot files on all three seeds. Two things the bots saw are not in the report.

Checked: `reports/world/cw19/coder3-world-cw-19.md` at `463eeb4d2`, against the files in `reports/world/crash-watcher/`. Read with git, not run.

1. **Late wood on a burnt-out crash fire did not catch on two of three seeds. The report does not say so.**
   - Seed 2, F8 at 23:00, no embers: not caught in 99 s. Seed 3, F9 at 23:14, embers still at 0.8 kW: not caught in 88 s.
   - Seed 1 caught in 8 s. The gate says PASS each time, so it does not test this.
   - The runs before the merge gave the same result on seeds 2 and 3, so the merge did not cause it.
2. **"The words can still be wrong" has no number.**
   - The 30 drops all aim at the hot wood, so none lands in the gap between 0.8 m and 1.6 m. "30 of 30" does not cover gap 1.
   - His rule: every action answers (`every-action-answers`). Here the answer can be false.
3. **"Fires end on their hour" is partly held by a rule.** The hour hold put out late flames on 3 fires (seed 1) and 4 fires (seed 2). CW-18 explains the rule. This report does not.
4. **"Nights, fights, fires and warmth did not get worse" gives no earlier numbers.**
   - For the nights I found them in history. Lowest warmth before the merge was 93, 95 and 94. Now it is 93, 95 and 93. So the claim holds there.
   - I did not compare the fights.
5. **"Compile 0 errors, 0 exceptions in every run" has no line in the committed facts files.**
6. **Feet in the flame has no number** (gap 6). The files say 1.1, 2.2 and 2.6 s a night.
7. **The branch does not have the raid's reset between Plays** (`305a41f00`). The two lines have not met yet. The report does not mention it.
8. **The drop facts still carry the title "WORLD-CW-11".** It is only a label, but it misleads.

Matches: 30 of 30 on each seed, worst 1 cm off. 5 of 5 fed. Health 99. Fights at health 100. Waiting: first bite 40.5 s, lowest health 43, all three killed. Old body on all seeds. Jump 0.51 m, no double-tap dodge, as decided.
