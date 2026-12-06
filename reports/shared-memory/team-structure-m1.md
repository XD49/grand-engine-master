---
name: team-structure-m1
description: "12-07 director approved a lean team for Milestone 1 to save tokens — 4 chats always on + 1 on call, tiered review, Lead no longer reads every diff"
metadata:
  node_type: memory
  type: project
  originSessionId: b00e82ad-902f-4cbd-a34b-51e5cce59b34
  modified: 2026-12-06T19:29:05.455Z
---

Mon 7 Dec 2026 ~05:30, director approved ("I agree with the new structure, please follow the plan") the Lead's lean team for the new Milestone 1. His reason: too many agents ran at once, tokens ran out fast, and when they run out all work stalls until the reset. Goal: reach M1 the quickest without wasting tokens.

**Team for M1:**
- Always on (4): **Lead** (also does design + numbers; Grand Mechanist and Systems fold into the Lead), **Coder 1** (factory + the HUD; no separate UI chat), **Coder 2** (fight), **QA on PC1**.
- On call (1): **Art and Layout** = Art Director + Level Designer as one chat, started per job and closed after; grey boxes are enough for M1.
- **Parked:** UI, Sound, Grand Mechanist, Systems. Sound and UI polish return for the feel pass after the loop is fun.

**Review chain (replaces "Lead reads every diff"):** brief carries a tickable done-checklist -> coder ticks it -> PC1 runs tests/bot runs -> a short-lived reviewer on a cheaper model reads the diff against the brief -> Lead reads the verdict and only risky files (shared files, anything touching saved data), then merges. Lead still checks design, merges, and everything that goes to the director.

**Token rules:** M1 = the loop only (grey box, no new sound, no polish); clear each chat after each job (brief + hand-over live in files); cheaper models for QA/review/on-call art, top model for the Lead and the hardest coding; daily budget per chat with ~15% of the week kept in reserve, on-call chats stop first and coders last; mail wake every 30-60 min; one board for director decisions (not Approval Board + Sheet both).

**Lead's own doubts (told to him):** the Lead may become the bottleneck carrying design + numbers (then one cheaper Design chat returns); test the cheaper reviewer on the three waiting coder branches first.

**How to apply:** the structure takes effect when the director releases the team (planning finished). Until then the hold in [[direction-rethink-12-06]] stands. Supersedes the 8-role setup in [[team-agents-proposal]] and the "my own diff read on everything" part of [[coder-split-and-merge-check]]. Related: [[lead-token-management]].
