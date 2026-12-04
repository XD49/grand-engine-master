# Art - Engine grey box v04 plan (Art, 2026-12-03)

Made after the director's answers on grey box v03 (Lead brief, 12-03). DRAFT and PROPOSAL until signed.

## Outputs
- `reports/art/engine_greybox/engine_greybox_v04.png`: crown E (ground view and step-2 close view) and the moved Lectern (deck view, and the plan with widths).
- Model: `tools/blender/make_art_engine_greybox_v04.py`, built on v03. It saves `ArtSource/Environment/EngineGreyBox/ART_EngineGreyBox_v04.blend` and the `*_v04.png` renders. The new camera `pulpit_tp` looks at the Lectern from the deck at eye height.
- Sheet: `tools/art2d/compose_engine_greybox_v04.py`.

## Changes
1. **Crown E: "Try A's ribs on C's wide base" (director).**
   - The 12 flat ribs follow C's profile: 5.2 m wide at the base, narrowing to the 2.6 m pipe 4 m up, then straight up to 8.2 m.
   - There are 4 hoops: at the base, at 2 m, at 4 m (where the taper ends) and at 7 m.
   - The governor (balls, sleeve, collar, cap) is the same as before.
   - The sheet shows the shift state with the beam lit, light from inside the post, and nothing lit from below (L14).
2. **Lectern moved back (director: it "might fix the feeling of small space").**
   - The Lectern, its slant top, the quadrant and the throw lever all move back 0.55 m.
   - The Lectern's back now sits on the deck's back edge (y 21.1).
   - The quadrant is trimmed at that edge.
   - The Inspection Port has not moved.

## For Home LD (m)

| Part | v03 | v04 |
|---|---|---|
| Clear deck in front of the Lectern (from the slant's front lip to the deck's front edge) | 1.60 | **2.15** |
| From the front of the Lectern body to the deck edge | 1.85 | 2.40 |
| Pulpit deck | 7.0 x 3.0, top 3.9 | same |

LD needs to move the Lectern collision and the lever trigger back 0.55 m.

## Still open
- Crown E is still DRAFT D3 until the director signs it.
- Everything else still open from the v03 plan.
