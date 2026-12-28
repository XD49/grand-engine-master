---
name: art-density-and-stages
description: Director 2026-12-01 — art budgets are density-based (texels/m, vertices/m), modeling goes core-mechanic model first then detail stages; keep every version and LOD
metadata:
  type: feedback
---
- Detail budgets are **per metre, not per object**: texel density (pixels/m) and vertex density (vertices/m). Big creatures and buildings get more in total, so detail looks consistent across sizes.
- Modeling goes in stages. **Stage 0 core model:** mechanic only (size, collision, moving parts and pivots, interaction spots). It is also the director's guide if they model the piece themself. Only when it works in game: stage 1, 2… with more vertices, then higher-resolution textures.
- **Texel density DECIDED 2026-12-23:** "64 for buildings and large areas, 128 for small props." Texture pixels per metre. This replaces the 12-01 line (64 at stage 1, 128 at stage 2 for everything): a building stays at 64 at every stage. Walls fit the 1 m grid (128 px for 2 m). Not decided: creatures and characters, where "small" ends, wall trim pieces.
- **"Too clean" verdict 2026-12-23 (standing):** "Currently everything looks too clean. That is all I ask." Nothing in the game or the HUD may look clean or new.
- **Save every version and every LOD**; never overwrite.

**Why:** the director wants consistent detail across scales, and a mechanic-first base that proves the gameplay before art time is spent.
**How to apply:** texel density follows the 64/128 rule above, vertex density goes up per stage (Style Guide section 5); check every render at 100 % for clean areas before showing it; version files (e.g. _s0, _s1) plus LOD meshes. Related: [[ps2-art-style]], [[team-agents-proposal]].
