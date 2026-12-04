# Engine ruin v05 (log)

**Brief.** The Lead's GO, from GM's spec d53ee992. The director wants to see the ruin before deciding whether to park it. Built on the v04 v02 ruin; v03b, v04 and the milestone are untouched.

**Script.** `tools/blender/make_art_engine_ruin_v05.py`, seed 505. It writes:
- `ART_EngineRuinV05_OpenBore_v01.blend`;
- 23 renders and the check json in `ArtSource/Environment/EngineGreyBox/renders`;
- the sheet and the 6 frames, made by `compose_v01.py`.

## What changed from v04
- **Corner notches,** each at its own height:

  | Corner | Height | Depth |
  |---|---|---|
  | NE | 6.5–13.6 m | 4.4 m |
  | SE | 8.6–15.8 m | 6.0 m |
  | SW | 10.6–22.0 m | 7.5 m |
  | NW | 15.4–22.0 m | 4.4 m |

  Course ends are broken in groups of 1–3, the break faces are fresh light stone, and there is soot and frost around the breaks. The notch lines keep at least 2 m of stone beside a court wall and 1.6 m beside a cut.
- **Summit:** the line is stepped down through the full depth (NW, SW and the NE outer half). The seat centre and the Turn are kept.
- **Slumps on N and W:** a scoop, plus a fan of Choke-size blocks on the courses. Nothing is on the 4.4 m landing, and the fans stay 1.5 m or more from the lanes, the stairs and the court walls.
- **Silhouette removed:** far S 4.8%, far E 4.9%, plaza 4.2%, iso 3.1%.
- **See-behind mock-ups:**
  - Look round (hidden, then turned);
  - Chalk line;
  - High view at 35 and 70 degrees;
  - Plan cut at 4.6 m.

  The Plan cut also slices kept pieces that stand more than 3 m over the cut, because the 8.5 m N flywheel hid the Master. The Master is now seen by 17 of 18 rays.
- **Function check:** ALL PASS.
  - 2b compares surface hits on courses 0–1: 800 face rays, 0 differ.
  - 3b uses true surface distances to the play meshes.

## Notes
- The ruined body is one baked mesh, TG_body_ruin. TG_body and COL_Engine are unchanged.
- The old body is built from stacked course slabs. The union removes their hidden faces, so the check rays start 0.3 m above each tread.
- Still showing: the v04 dark hole and chip marks on the kept stone. The SE close-up reads a bit busy.
