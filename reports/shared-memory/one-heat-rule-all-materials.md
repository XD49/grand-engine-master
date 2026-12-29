---
name: one-heat-rule-all-materials
description: 29 Dec APPROVED - one shared heat rule for every thing near a fire; behaviour per material row (wood catches, stone stores, oil flares); wood + rocks first, oil next
metadata:
  type: project
---

Director's idea, 29 Dec 2026: the fire heats wood by a rising heat value; "Can we use this as the same system for the rocks too, where each material have different behavior from the heating? ... wood, it catch on fire ... rocks ... keep the heat long after ... maybe oil is also does something when it heats." Lead proposed, he answered **"I approve"**.

**Decided:** ONE heat rule for every thing lying near a fire. Each thing takes heat the same way; what happens comes from its MATERIALS row: how fast it takes heat, how much it holds, how fast it loses it, and what happens at the top (burns / melts / nothing). Order: (1) rocks built on the shared rule from the start, wood moved onto it and PROVEN unchanged; (2) oil (today its own code, Fire/OilAndSpread.cs) moves onto it; (3) cloth, metal, snow come as rows when a feature needs them.

**Why:** his rule [[build-systems-properly-once]]; new materials become rows, not code.

**How to apply:** this replaces FIRE-ROCKS-2 rule 2's narrower "a laid thing can hold heat" as the frame; owner is the office (fire rocks + REWORK-1). Today: WoodFire.cs Heat 0..1 per piece, catchKjPerCm, wetSlow, wood only. Risks told to him: rewrite of fire code he likes (prove wood identical first), bigger than the 7 h sized, per-frame cost. Related: [[fire-v2-direction]], [[fire-realistic-oil-weapon]], [[feel-is-the-directors-to-judge]].
