# Engine ruin v04 on v03b Open Bore + Heart view mock-up (v01 outputs)

Built on ART_EngineV03b_OpenBore_v03.blend (read only). Script: tools/blender/make_art_engine_ruin_v04_openbore.py. Blockout, Eevee. The grey-box Master is a placeholder. The milestone, engine-terraces-v02 and ruin v03 are untouched.

## The ruin (one set per face)
- **S (frozen):** ice on the jackets, icicles, frost on the rockers and grates, snow on the deck, heads and bridges. The S tower is whole but cracked, with a cap gap and a fallen cap block.
- **N / E / W (choked):** the Choke is rubble from the cut back at about 21 m, sloping down to head 2. Head 1 is clear. Nothing sits in front of o -11 or below 4.4 m. A few stones spill onto the courses beside the cut lips. Head 2 has a bent rocker.
- **The towers:** stubs broken at 25.3 m (N), 26.4 m (E) and 25.8 m (W), with jagged teeth, the crane cut above the break, and fallen stones on the summit.
- **The summit:** a bare seat with the Turn carved in it and the 1-3-4-2 dots dark. The bridges are sooted, there are burn rays, and the corners are chipped.
- **The Governor fallen:** four pieces in the N plaza corners, sunk 0.18 m, each with a crater:
  - the head with two bent arms;
  - the ball, half buried;
  - a crushed cage piece;
  - a length of the spindle.
- **Terraces and stairs:** S0 terraces shown, with coolant stains and N frost drifts. Stairs A have worn steps and a rubble slope; the colliders are unchanged.
- **One wake frame (E, halfway):** the crane lifts a Choke block and head 3 shows.
- **The sets:** each face is its own collection (Ruin_S / E / N / W) that lists the woken parts it hides; Ruin_common holds the shared state.

## Heart view mock-up (PROPOSED name)
- Stone is cut by a clean box along the camera-to-Master line.
- The cut is filled dark and rough, edged with a thin dark-bronze section line (0.09 m).
- Cast parts are never cut. Where cast hides the Master, a silhouette outline from a Master-only mask shows them. No tint, light or pulse.
- Four frames: S foot, N foot (choked), the stairs A edge close-up, and the Master behind the S flywheel.

## Fixes made during the build (from the test runs)
- **Check 2:** the spill now tests its whole footprint against the court, not just its centre.
- **Check 4:** the beam (Beam_core / Beam_halo) is hidden, and the S0 ice terrace gets an object-linked copy of its material with no emission.
- **Check 5:** the Governor head moved to y -36, which puts it 1.8 m from the bot feed rows.
- **Check 6:** the lower stair steps (TG_step_lower) are tagged as stone, and SA_worn as a decal.
- **Heart view:** masks for all four frames, so every frame gets the outline (frames 1, 2 and 4 are hidden by cast).

Function check: ALL PASS (1-8a), see renders/ART_EngineRuinV04_OpenBore_check_v01.json.

## Files
- **Sheet and compose:** ruin_v04_openbore_v01_sheet.png (compose_v01.py), heart4_outline_v01.png.
- **Renders:** ArtSource/Environment/EngineGreyBox/renders/ART_EngineRuinV04_OpenBore_*_v01.png (19 images) plus the check json.
- **Blend:** ArtSource/Environment/EngineGreyBox/ART_EngineRuinV04_OpenBore_v01.blend.
