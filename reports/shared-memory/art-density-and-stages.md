---
name: art-density-and-stages
description: Director 2026-12-01 — art budgets are density-based (texels/m, vertices/m), modeling goes core-mechanic model first then detail stages; keep every version and LOD
metadata:
  type: feedback
---
- Detail budgets are **per metre, not per object**: texel density (pixels/m) and vertex density (vertices/m). Big creatures and buildings get more in total, so detail looks consistent across sizes.
- Modeling goes in stages. **Stage 0 core model:** mechanic only (size, collision, moving parts and pivots, interaction spots). It is also the director's guide if they model the piece themself. Only when it works in game: stage 1, 2… with more vertices, then higher-resolution textures.
- **Save every version and every LOD**; never overwrite.

**Why:** the director wants consistent detail across scales, and a mechanic-first base that proves the gameplay before art time is spent.
**How to apply:** set density numbers per stage in the Style Guide; version files (e.g. _s0, _s1) plus LOD meshes. Related: [[ps2-art-style]], [[team-agents-proposal]].
