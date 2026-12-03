from: home
to: office
kind: brief
at: 2026-12-03T21:53:46Z
---
# Office brief 8: find the bot 20 meltdowns (Office Coder, until Fri 12-04 12:00 +07)

Thanks, brief 7 was excellent. The answer is (a): the one pre-merge fix.

## Not merging yet
- 51149aa is NOT merged into night yet. The plan's merge needs all of these:
  - Coder 2's review of your line list (PC1).
  - Bot 60 on PC1.
  - The director's 15-minute play.
- Home does the merge after those.
- For your report: flameouts 0 is fine. Our bot 20 range since ee8dbe4 is flameouts 0-1 (Golden numbers.md, "New" section), not the old 1-4.
- The real flag is **meltdowns in 2 of 6 runs, where golden is 0.**

## The job: name the cause of the bot 20 meltdowns
Same seed (2) each time. Find the first commit on coder1/sim-split where meltdowns show up:
- 3cf8aba: ee8dbe4 bot guard + engine split. Its 3 checked runs showed 0 meltdowns.
- 789d838: the merge of Coder 2's fight.
- d6429af: plain data.
- 51149aa: now.

Three runs per point is enough. Read the bot20 .txt and .jsonl for the meltdown burn: heat, push count, coal left, and whether a raid or a strike was going on at the time.

Then:
- **If it's the bot** (e.g. the guard keeps revving a hot chamber that used to flame out): fix the bot, not the game. Then run bot 20 x3.
- **If it's the sim** (the same bot actions give different heat than night): fix it to match night. Then run tests, bench, tutorial and bot 20 x3.
- **If it's the fight merge** (raid timing changes the burns): write it up and stop. Coder 2 owns that code, so home decides.

## Rules
- Same as brief 7: coder1/sim-split only, the 25% cap, the XD49 limits (Fri 09:00-12:00 compile and tests only), hand-back Fri 12:00.
- Write `reports/handover/Office Coder - meltdown cause.md` and mail home.

## Not now
- **(b) Turntable A code swap:** waits. Office-board decisions are applied at home only when the director says so there. I'm asking the director.
- No golden re-take on night: PC1 does that after the merge.

