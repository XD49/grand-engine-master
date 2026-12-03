# Engine shape grey box v01: plan (JOB 4, step 1)

Art, 2026-12-03. The director called the engine-20 concepts "too clean": no pyramid top and no piston shafts. He wants the grey box settled first, then silhouettes (step 2 waits for his sign-off).

## Built on (kept as they are)
- Outline v13 (`PH_EngineOutline_s0_v13.fbx`): 4 steps of 2.2 m, 47/37/27/17 m, top at 8.8 m. Locks L01 and L02.
- LD grey box v08 (`LD_EngineGB_s0_row73_v08.fbx`): trays, shelf, 3 bar openings, stairs, Pulpit, Lectern, flywheel and Casting Wheel. Mirrored to all 4 faces. Locks L03-L12.
- GM cylinder numbers (12-02 gm-cylinder-camera A, "1.5x plus crest"). Each face has one arm of 4 vertical cylinders at r 4.5/7.5/10.5/13.5.
  - Crank at h 4.5; jackets a +-1.3, h 7.3-13.05; heads +4.25 m above the top. Lock L11.
- West = the Drive End (L28): a crank stub comes out of the west flywheel.

## Added (what the director missed)
| Part | Shape | Status |
|---|---|---|
| Cylinder crest | 4 square jackets per arm on a crankcase, bolted head plates | Locked numbers (L11) |
| **Piston shafts** | One tail rod per piston through the head. Each carries a crosshead block that runs in a guide rail along the arm at ~17 m. Drawn at 1-3-4-2 phase: 1 and 4 up, 2 and 3 down. They move in play and read from the factory camera | **Art's proposal**, for the director |
| **Pyramid top** | Two more 2.2 m steps (5.8 m, then 3.8 m wide) between the four arms, up to 13.2 m, with a dark beam mouth on top | **Art's proposal**, for the director |
| Crown (the Governor) | Spindle to ~22 m, 4 balls on arms; the beam goes up through it | DRAFT (D3), drawn blue-grey |
| Corner towers + exhaust | Round towers on the top-step corners; each arm's exhaust collector runs to its tower | DRAFT (WB ch3), drawn blue-grey |

## Sheet
- **Third person (main view, director's locked rule 12-03, Home fe7dc78):** eye height over the Master's shoulder on the ground. A second player is in shot (co-op 2-4). Silhouette and read are judged here; iso is only build mode.
- Front (south), side (west, the Drive End), 3/4 and top views: ortho, flat grey (workbench).
- The Master, 1.8 m, at the Pulpit and on the ground.
- Colour key: grey = locked, warm grey = new, blue-grey = DRAFT.

## Files (new names, checked free 04:20 UTC)
- Script: `tools/blender/make_art_engine_shape_gb_v01.py`
- Blend: `ArtSource/Environment/EngineGreyBox/ART_EngineShapeGB_v01.blend`
- Sheet: `reports/board/img/Art - Engine shape grey box v01.png`

## Rules
- No Blender before 11:00 UTC. One headless run (well under 15 min), done by 01:00 UTC.
- Nothing goes into GrandEngine/Assets. No Codex for this step.
