---
name: consolidate-and-delete-old-code
description: 12-13 director approved: merge branches to the trunk fast, one-night scene = the single home with one player rig, delete the old factory/engine code from the survival line (tag first)
metadata:
  type: project
---

Director said "agree all, yes" (night of Sat 12 Dec 2026, into the 13th) to the Lead's three steps against slow coding:
1. Merge survival/fire-stepcap to the trunk as soon as he accepts the carry bench; then cut-1 and cold-1 right after.
2. The one-night scene is the single place where everything lives, with ONE player rig; benches only for testing new feel (today HoldRig and WoodFireRig are separate, so one-key carry is missing in the fire scene).
3. Delete the old factory and engine code (~57,000 of ~99,000 C# lines) from the survival line; a git tag keeps it recoverable.

**Why:** he feels everything takes longer to code; causes named by the Lead: five unmerged branches, duplicate rigs, cross-system rechecks, proof runs, feel-tuning rounds. Survival code = ~42k lines (8k tests) written since 12-10.

**How to apply:** deletion order: merges first, then tag the trunk, then one coder lists what survival still references in the old code before deleting, suite green after. Supersedes the older two-job plan in [[old-code-deletion-approved]]. See [[code-health-check-12-10]], [[direction-v4-survival-first]].
