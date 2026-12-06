---
name: art-method-rigid-machines
description: "Director's art feedback 6 Dec 2026 — Knocker outcome rejected, image-to-3D 9k model was best, decimation broke it; enemies need rigid mechanical animation; Lead may take art over if it can"
metadata:
  node_type: memory
  type: feedback
  originSessionId: b00e82ad-902f-4cbd-a34b-51e5cce59b34
  modified: 2026-12-06T05:50:03.441Z
---

Director, Sun 6 Dec 2026, on enemy art (the Knocker went furthest and he does not like it):
- The process is OK in his view, but every approved step's result was still not good enough.
- The best version was his image-to-3D model (~9,000 vertices). Reducing the mesh broke it and nobody could fix it, which is why he said he would do the art himself. **If the Lead/Claude can do it, he does not want to do it** (this relaxes "no Claude art agents in M1" from [[week-plan-5-11-dec]], pending the Knocker test).
- Every enemy needs its own animation method. They are iron machines: **no normal weight-painted skinning, it looks elastic. Iron must stay rigid and mechanical.** Meshy/Mixamo stock animations cannot be used.

**Why:** the script-built Knocker lost the concept's shape; the 4 verts/m budget forced a destructive decimate.

**How to apply (Lead's proposed method, on the Roadmap page section 6, NOT yet approved or proven):**
- Keep the ~9k model for big enemies (only the swarm must be light); needs his yes because it changes the art density lock ([[art-density-and-stages]]).
- Cut into rigid parts first, clean/reduce per part, never change the silhouette; LODs automatic.
- Texture by projecting the approved picture, bake to PS2 size, no posterize; one shared material set.
- Rig: each iron part bound 100% to one bone; hinges, pistons, chains, wheels from one "motion kit"; only sack/straps/cloth bend; heavy hold-then-slam timing.
- The Lead compares every render to the target in the game camera before he sees it.
- First proof: the Knocker test (objectives M1-A1, M1-A2). Where his 9k model file lives was not located yet; ask or search ArtSource/Creatures/Knocker and reports/art/meshy.

Related: [[milestones-are-fun-checks]], [[ps2-art-style]], [[models-not-code]], [[enemy-redo]].
