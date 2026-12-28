---
name: lead-token-management
description: "Lead quietly manages token use, aiming at ~100% of the weekly limit by reset, leaving room for other projects' agents; no reports to the director"
metadata:
  node_type: memory
  type: feedback
  originSessionId: c4d9fef3-d094-4958-a162-bbe722a92865
  modified: 2026-12-02T05:13:57.138Z
---

Director, 2026-12-01: the Lead manages tokens across the team without reporting it. Aim to use roughly 100% of the weekly limit by the weekly reset. Watch for any chat using too much. Be considerate of other agents and projects (crypto bot task, other chats) that share the limit.

**Why:** the director wants the plan fully used, without waste, and without starving other work.
**How to apply:** check get_usage (plan windows) before big work. Pace = linear to 100% at reset (e.g. on 2026-12-01 there was 36% used with 3d10h left, so ~19%/day is available). Under pace: more research, stronger models, parallel work. Over pace: cheaper models, fewer agents, defer low-priority work. Keep a small buffer for other projects. Also watch the 5-hour window when all 5 departments are busy at once. **Big contexts are the main cost:** a chat over ~75% context re-reads ~250k tokens every turn. Have it write `reports/session-log/<Dept> - handover.md`, then clear it (first done 2026-12-01 for the Coder and Systems at 82–84%, after the director said "Please watch the token"). Related: [[team-agents-proposal]], [[context-handoff]], [[no-cross-talk]].

2026-12-02: the director said "we blow too much last night" (weekly 75% with 2d9h left = ~9 pts over pace) and asked for a scheduled check like the other project's Lead. Made scheduled task `grand-engine-token-watch` (hourly at :07, Haiku 5.5): it messages the Lead only when weekly > pace+5, 5h >= 70%, or a team chat's context >= 75%. On a flag: hold low-priority work, have big chats write a handover, then clear them.

**12-09 (about 14:00), director:** "I think we can slow down a bit. From this rate we will reach max token before Friday right? Try to prioritize coder." Reading at that moment: weekly all models 32%, Fable 41%, reset Fri 11 Dec 22:00. **How to apply:** when tokens are a worry, coders keep working; Art and the Lead's own relaying are cut first (Art parks after a small defined job, fewer sheet round-trips, short reports). Check get_usage before answering any pace question; do not guess.

**13 Dec night, director: "Can you be more reliable? Also optimize the process... The token usage is a lot. And we do so much testing." He AGREED ALL six points:**
1. Coders report only at the end of a block, when blocked, or when a result changes the plan.
2. The Lead stops relaying each step: ONE summary in the morning and ONE in the evening, plus real decisions and "ready to play".
3. Tests in batches: whole block, one compile, only the touched gates, one Unity start.
4. Full suite + all gates + PC1 once, on the combined build.
5. Lead clears the coder chats and its own at each block end, state saved first.
6. Bots: two only, one video, at the end.
Kept: batchmode compile check before any Unity window; honest verdict lines.
**Reliability (the Lead's own list of 13 Dec mistakes: guessed his reference twice, said the day was undesigned, sent work before discussing, read two fires as a bug, dropped an approved camera). How to apply:** ask ONE short question instead of guessing what he points at; check memory locks BEFORE answering; after play feedback show the plan before sending anything; label guesses "guess". When a side-session note arrives and nothing needs him, answer in one line or hold it for the summary.
