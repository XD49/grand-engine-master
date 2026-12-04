---
name: grand-engine-latest-version
description: main is the ONE trunk since 2026-12-04 (89f788f); night is read-only; old joint version = tag graybox-v7.4
metadata:
  node_type: memory
  type: project
  originSessionId: ba2c1fd1-bc09-4954-b574-19449ba39c58
  modified: 2026-12-04T08:49:10.879Z
---

**Since 2026-12-04 (the director's direct "Yes, push it"):** `main` is the one trunk. main = 89f788f = night + the 6 office dept branches + ROADMAP.md (recode first) at the root.
- `night/engine-draft1-unity` points at the same commit and is READ-ONLY.
- The old main (graybox-v7.4, the last joint version) is kept as the tag `graybox-v7.4`.
- The home checkout is on `main`.

**Why:** the 1-3 Dec chaos had ~20 unmerged branches and no single source of truth. The PA's 5 points plus the Lead's retro led to one trunk and one ROADMAP.md.

**How to apply:**
- Cut every work branch from main.
- The Lead merges into main at least daily.
- The recode code stack (coder1/sim-split → third-person → recode-signoff; m1-greybox is paused) joins main only after the 3 sign-off checks: Coder 2's review, PC1 bot 20/60, the director's 15-min play.
- Keep ROADMAP.md current; every brief names its item.

Related: [[pa-personal-assistant]], [[rebuild-progress]].
