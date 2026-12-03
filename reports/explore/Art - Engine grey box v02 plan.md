# Engine grey box v02: plan note (the whole current engine, for the director's sign-off)

Art, 2026-12-03. Lead brief 12-03 (director's job). Built on grey box v01 (d0e2ef8, `make_art_engine_shape_gb_v03.py`).

## What v02 adds
- **The crown (D3, DRAFT) with a HOLLOW post.** The beam (D4, DRAFT) comes out of the beam mouth on the 13.2 m pyramid top and runs straight up the middle of the post. The 4 balls hang on arms hinged at the top collar, *outside* the post, so they never cross the beam. A sleeve rides up the post as the balls swing out, as in a real governor.
- **Three states**, each in third person and front view:
  - a) Idle: balls hang low (10 deg), no beam, lever up.
  - b) Full rev: balls swung out wide (55 deg), sleeve up, pistons at 1-3-4-2 (1 and 4 up).
  - c) Shift: lever thrown, the beam is firing straight up. The sheet marks "throw, then the beam +1.6 s" (L23).
- **Labels:** every part has its L-row, or PROPOSAL / DRAFT. Anchors come from the 3D model, with a hidden-part check per view, so a label never points at something you can't see.
- **Side panel:** all locked rows (L01-L29, with how each is shown), plus the open items: piston shafts, pyramid top, beam mouth, crown, beam, corner towers, exhaust, shelf top brass (L13), and the Drive End crank exit (L28).
- **Lectern (L09) and Inspection Port (L10)** are added as plain proxies; LD v08 has the deck, not these two.

## Kept
- The colour key: grey = locked, warm grey = proposal, blue-grey = DRAFT.
- Third person at eye height with 2 players is the main view; iso is a small extra.
- No glow from below (L14): one high sun plus the sky. The beam is the only light source, and it points up.
- Eevee only, with ray tracing and Freestyle outlines.

## Files
- Script: `tools/blender/make_art_engine_greybox_v02.py`. Renders `ART_EngineGreyBox_<state>_<view>_v02b.png`, blend `ART_EngineGreyBox_v02b.blend`.
  - The first run (`*_v02.png`) had no outlines and was over-bright; it is kept as is.
  - Labels: `ART_EngineGreyBox_labels_v02c.json`, recomputed from the v02b blend with fixed anchor points.
- Sheet: `tools/art2d/compose_engine_greybox_v02.py` makes `reports/art/engine_greybox/engine_greybox_v02.png`.

## Known limits
- Every state draws the pistons at the same moment (1-3-4-2, with 1 and 4 up).
- The L28 crank exit is not drawn yet; it must clear the Pulpit.
- L17 (the Gasket) and L18 (the heat ring) are not in this model.
