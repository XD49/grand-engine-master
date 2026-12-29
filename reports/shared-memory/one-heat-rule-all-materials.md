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

**29 Dec, office size + scope (Lead agreed):** ~12 h in two commits (rocks on the shared rule 8 h, wood moved onto it 4 h with proof). Finding: wood's Heat 0..1 is progress to catching, fed by ~a dozen special rules. SCOPE: shared by all = the heat step (take/lose/hold) + what happens at the top, numbers from MATERIALS, no material named; rocks/oil/cloth/metal also share one simple "heat reaching this spot"; WOOD calls the shared step with its row but keeps its own reach/drying/snow/ember/catch rules. Proof: wood bit for bit identical (fire tests + one standard fire logged every step), with the one-weight switch OFF. Cost est. 0.05-0.1 ms with 50 hot stones. Queue: thing table, one weight, wind shield, fire.away_wind, HEAT-1. Lead's condition: wet and snow written so cloth can use them later; a page listing wood's special rules.
