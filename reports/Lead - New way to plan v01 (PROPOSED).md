# New way to plan v02 (APPROVED 5 Dec 15:17)
> **Director, 5 Dec 15:17:** yes to all three: QA = grow Playtester PC1 into QA; queue depth ~1 day per coder; QA checks every merge. Confirmed: the home Lead is the planner (no new Planner seat).
Lead, Sat 5 Dec 10:16 Bangkok. From the director's 8 points (PA mail 10:30) and his chosen version (PA mail ~10:15 UTC 03:15). It starts once the PA's planning prompt arrives and he OKs it.

**The problem (his words):** "every time last time they plan it 4 weeks, it finished in 1 day... which is everyone waiting on me."

## Who does what
- **Home Lead = planner + runs the team.** Talks direction with him, keeps the roadmap, writes the tasks. No new Planner seat.
- **QA chat = checks every result** against the plan and his brief before it reaches him. **Lead's proposal: grow Playtester (PC1) into QA.** It already runs the bots, has its own machine, and isn't a coder, so it checks work it didn't write.
- **Systems** = numbers. **GM** = story. **PA** = his day and his time.

## The 8 rules
1. **The plan is a list of his decisions,** at the top of ROADMAP.md (in a file, so a compact never loses it). Each row: the decision, its slot, what it unlocks, how much ready work sits behind it.
2. **A deep queue of ready, APPROVED work,** ~1 day per coder (about 3% weekly of tokens), filled early: approved roadmap items, throwaway tests he asked for, 2-3 options of a design so his pick is fast.
3. **Only approved work runs.** Any new plan from any chat (the Lead's too) waits for his yes.
4. **Tech choices are shown.** Inside approved work the Lead picks a default and keeps going. Each report has a **Tech choices** box (the choice, why, the other option), collected in the next check-up.
5. **Tokens are the clock:** ~100% weekly by Fri 22:00. Under pace = pull approved work forward.
6. **Learn real speed:** `reports/Lead - estimate log.md`, planned vs actual per job; a speed factor every Sunday.
7. **Planning slot:** the first ~15 min of each GE block.
8. **Approved work runs out:** the Lead mails the PA, and the PA brings him the next plan.

## QA, the Lead's proposal
- **Who:** Playtester (PC1), renamed QA.
- **What it checks, for every coder result before the merge:**
  - tests pass, the tutorial completes, a bot 20 run;
  - the brief's "done when" list, one line each, pass or fail;
  - a 5-min hand play of the changed feature + 1 screenshot;
  - "does this match what he asked for": quote his words from the brief.
- **Out:** a short QA note in reports/playtest/. The Lead merges only on a QA pass. Coder 1 stops doing merge checks, which frees Coder 1 time.
- **Cost:** about one bot run plus a short check per merge. It's idle between merges.

## Questions for 13:15 (Lead's pick first)
1. QA = Playtester PC1 / a new chat on the home PC.
2. Queue depth ~1 day per coder / ~2 days.
3. QA checks every merge / only the big ones.
