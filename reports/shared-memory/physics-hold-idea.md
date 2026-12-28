---
name: physics-hold-idea
description: 12-12 director idea (asked "is it possible"): physics-based grab-at-the-aimed-point as the foundation for carrying wood, torches, logs; swing and release to throw
metadata:
  type: project
---

Sat 12 Dec, director before sleep, an idea and a question, not a decision: a physics-based pickup as a foundation. Aim the crosshair at a big stick that burns at one end, pick up the other end, carry the physical object with the fire still on it (same fire system; wind can put it out). Another item: a stick with cloth and oil around it, tip held in the fire to light it. The same physics hold could serve log hauling and all pickups; rotate quickly and release to throw what is in the hands.

Lead's answer: possible; recommended a small grey bench first (like the snow), cons: jitter/clipping in third person, deforming snow as a collision surface, co-op (host-authoritative physics), many loose bodies must sleep. Coder 3 told to keep fire step 1 independent of how pieces are moved. Bench NOT started: needs his yes.

Related: [[fire-v2-direction]], [[wood-and-tree-cutting-feedback]], [[coop-plan]].

**Decided 12-12:** build BOTH in parallel to compare: HOLD-A physics (Coder 4, right after FLAME-5, survival/hold-bench, scene Survival_Hold) and HOLD-B Coder 3's non-physics slide (same bench, Tab swaps, after fire step 1). He compares when both pass the Lead's gate.

Coder 3's read-only view (12-12): full physics breaks on changing snow colliders, shrinking burning piles, 500 awake pieces, and co-op streaming; recommends physics only for the held piece + shortly after release, rule-based rest and piles. Coder 4 asked to test both on the bench. Fire step 1 model (WoodFire.cs) is mover-neutral: pieces = two end points A/B.
