# Art - Engine grey box v03 plan (Art, 2026-12-03)

Made after the director's notes on grey box v02 (Lead brief, 12-03). DRAFT and PROPOSAL until signed.

**Director OK in principle:**
- the piston shafts;
- the pyramid top to 13.2 m;
- the hollow crown idea.

## Outputs
- `reports/art/engine_greybox/engine_greybox_v03.png`: the whole engine with the v03 changes, labels, and the widths for LD.
- `reports/art/engine_greybox/engine_crown_options_v01.png`: crown options A-D in the shift state.
- Model: `tools/blender/make_art_engine_greybox_v03.py`, built on v02. It saves `ArtSource/Environment/EngineGreyBox/ART_EngineGreyBox_v03.blend` and the `*_v03.png` renders.
- Sheets: `tools/art2d/compose_engine_greybox_v03.py` and `compose_engine_crown_options_v01.py`.

## The four notes and what changed
1. **Crown post "too closed in" (D3).** There are now 4 see-through options. Every option keeps the same governor (balls, sleeve, collar, cap).
   - A: rib cage, 12 ribs and 3 hoops. **This is Art's pick.**
   - B: the v02 pipe with 3 rows of 8 window slots.
   - C: tapered louvres, 5.2 m wide at the base and narrowing to the pipe 4 m up, as rings with gaps.
   - D: a diamond lattice.

   The light: 3 point lights and a soft glow sit inside the post, 1.6-7.2 m above the 13.2 m top. Nothing lights from below (L14). The options sheet uses a dusk sky so the light reads; the main sheet keeps the v02 daylight.
2. **Piston towers float.** The 4 corner towers stood centred on the top step's corners, so half of each hung 2.2 m over step 2. They now carry on down to step 2 (6.6 m) on a 4.2 m plinth. The 4 cylinder arms already reach down through the crankcase to 0.45 m.
3. **Intake mouth.** The arched tray throats, their hoods and valves are gone. `Step0` is rebuilt as one plain block, with only the locked cuts (Casting Wheel slot, flywheel pocket, bar openings) and the new stair trenches. The trays stay in the ground in front of the wall and feed down, under it.
4. **Stairs and rev platform.** The stairs and the Pulpit are now the SAME width, 3.0 m, and meet at full width with no landing. That removes the old 0.35-0.45 m corner where a 1.2 m stair met a 2.0 m deck. Rails run on the long edges only.

## Widths for Home LD (m)

| Part | Value |
|---|---|
| Stairs, clear width | 3.0 |
| Pulpit deck, width out from the wall | 3.0 |
| Pulpit deck, length | 7.0 (was 4.0 x 2.0) |
| Deck top | 3.9 |
| Risers | 20 x 0.195 |
| Tread depth | 0.28 (about 35 deg) |
| Stair run, deck edge to foot | 5.6 (foot at 9.1 m from the face centre line) |
| Deck past the wall face | 0.6 |
| Rail height | 1.0 |
| Stair trench in Step0 | x 5.6-9.5 m |

The deck had to grow outward, because the Casting Wheel edge sits at 21.05 m, just behind the deck's back edge at 21.1 m.

The deck edge is now 0.6 m past the wall, so LD's collision, the Pulpit triggers and the Inspection Port need moving to match. LD v08 still has the old stairs.

## Still open
- Pick a crown option. A mix to try next: A's ribs on C's wide base.
- The guide rail (~17 m), the corner towers and the exhaust are still DRAFT.
- L13 shelf top brass.
- The L28 crank exit is not drawn.
- The Lectern and Inspection Port are still proxies.
- The pistons are at the same phase in every state.
