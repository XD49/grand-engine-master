---
name: old-code-deletion-approved
description: "director approved 12-07 deleting the old Engine-loop code in two staged jobs (DEL-1 after C1-4, DEL-2 after C1-6)"
metadata:
  node_type: memory
  type: project
  originSessionId: b00e82ad-902f-4cbd-a34b-51e5cce59b34
  modified: 2026-12-06T20:09:44.647Z
---

Director, Mon 7 Dec 2026 ~04:00: "I approve deleting old code", in answer to the Lead's staged plan.

**Scope of the yes (the plan he approved, not a general licence to delete):** DEL-1 after job C1-4 merges = the old Engine smelting loop, its tests, old tutorial, old ore spots, the on/off knobs. DEL-2 after C1-6 merges = the old bot, the shipping-driven raid clock, fight code that assumes the Engine is the heat source. Kept until Milestone 2 decides: revving code, Engine body/view, the enemies switched off for M1.

**Why:** switched-off code leaked old rules into the new game (two found in the C1-1 review) and costs tokens on every job.

**How to apply:** each deletion is its own job with QA + review; done lists are in `reports/Lead - M1 v2 jobs.md` ("Deleting the old code"). Safety tag `last-old-engine-loop` (39a9986c). Anything outside this list still needs the director's yes. See [[team-structure-m1]].
