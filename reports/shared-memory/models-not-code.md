---
name: models-not-code
description: Director rule 2026-12-02 — layout 3D (even grey boxes) is modelled by Level Designer/Art in Blender; the Coder only imports and does logic
metadata:
  node_type: memory
  type: feedback
  originSessionId: 1cf5daf9-b856-4b4e-a588-7acd90151085
  modified: 2026-12-01T22:21:33.108Z
---

The Coder must never build visible layout geometry in code (Prim.Box stairs, basins, walls, Gasket), not even as a stage 0 grey box. The Level Designer (layout pieces) and Art model them in Blender and export FBX to `GrandEngine/Assets/_Game/Art/Layout/`; the Coder imports them and owns logic + colliders. A code box is allowed only as a logged PLACEHOLDER fallback until the model arrives.

**Why:** the director saw the Coder's code-made Z2 stairs and said it "won't be the same as what everyone agrees on" — LD and Art talked the shapes and constraints through with the director.

**How to apply:** when a layout item goes to the Coder, also hand the model job to LD/Art in the same turn; never let a build item ship its visuals from code. Team rule 17 in reports/Team - how we work.md. Related: [[art-density-and-stages]], [[lock-then-build]].

Lead rule, 2026-12-02 (newer than the Layout drop): if the Coder is mid-run, export layout FBX to ArtSource first and let the Coder move it into Assets. See [[unity-editor-is-coders]].

Also (director, 2026-12-02): before a layout model goes on a card, Systems (mechanic owner) + GM + Art review it against how the mechanic works (belts, inserters, reach, hand feeding, bot routes). The director caught the Z2 trays model sitting too high for inserters.
