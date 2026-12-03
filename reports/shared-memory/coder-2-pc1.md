---
name: coder-2-pc1
description: "Coder 2 runs on the PC1 laptop over Remote Control, on its own branch coder2/ore-and-bars; the Lead merges it"
metadata:
  node_type: memory
  type: project
  originSessionId: c4d9fef3-d094-4958-a162-bbe722a92865
  modified: 2026-12-02T05:59:07.824Z
---

On 2026-12-02 the director turned on "Coder 2" on the PC1 playtester laptop. It is a Remote Control session; SendMessage to "Coder 2" reaches it, but its replies may not come back.

Rules I gave it:
- Branch coder2/ore-and-bars, cut from night/engine-draft1-unity.
- It may commit and push ONLY to that branch. The Lead pulls and merges.
- It must not touch Coder 1's files (Engineer, LeverStand, HudBurn, HudV1, Tutorial, EngineVoice, Deposit).

First jobs: ore cluster variation, then the bar drop and sparks fountain, plus the v08 grey box import.

**Why:** the director wanted multiple coders in parallel. PC1 is a separate machine, so two Unity editors don't slow the main PC or skew its fps numbers.
**How to apply:** give Coder 2 only jobs that touch different files from Coder 1. Check its branch with git fetch. Clear it when its jobs are done, because it doubles coding tokens. Related: [[team-agents-proposal]], [[pc1-bot-runs]], [[lead-token-management]].

**2026-12-03 restart (director "Yes, restart"):** Coder 2 is fight feel during the factory rebuild, on a fresh coder2/fight cut from the night tip. Order: tier 2 pry bar bug (Fight.cs ~573) → fight feel on fight numbers v1 (hunter pounce/dash, gun punch, tells) → Knocker A live. Hands off: the raid director structure (rewritten later), walls, Building, Grid, belts. Replies over Remote Control may not arrive, so check `git fetch` origin/coder2/fight.
