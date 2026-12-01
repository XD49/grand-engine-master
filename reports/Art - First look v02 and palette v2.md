# Art: First look v02 and palette v2 (work list #21, #22 pictures, #23)

2026-12-01, Art Director. Cards: art-first-look (v02), art-palette (v2). The GM's card gm-environment uses the same pictures.

## 1. Colour fix (toy-like to painted)
- Before: the first SDXL try had a green sky, blue plastic blobs, and a ball in the centre.
- Fix:
  - the prompt starts "Muted matte painting, 2004 PS2 game concept art" (not "screenshot");
  - every colour is named, and orange belongs only to fire, the nest and lanterns;
  - longer negatives via the new `--neg-add` option;
  - the picture starts from our grey render (`--init-image`, denoise 0.95).
- Settings: depth strength 0.7, end 0.65, cfg 7, 30 steps.
- Prompts and settings are saved next to every picture (`.txt` / `.json`).
- No LoRA or extra download was needed.

## 2. Pictures
All are in `ArtSource/Concept/FirstLook/sdxl/`. Board sheets are in `reports/board/img/Art - first look v02 *.png`.

| Picture | File (pick) |
|---|---|
| Wilds A, cold desert | `FL_wilds_A_v02b_s2.png` |
| Wilds B, snow tundra | `FL_wilds_B_v02_s2.png` |
| Wilds C, hot desert | `FL_wilds_C_v02_s2.png` |
| Home at dusk (Grand Engine running) | `FL_home_dusk_v02b_init_s1.png` |
| Home stalled at night, with frost | `FL_home_stalled_v02_s1.png` |
| Strip 1, Home | `FL_strip1_home_v02b_s1.png` |
| Strip 2, Outskirts | `FL_strip2_outskirts_v02b_s2.png` |
| Strip 3, Wilds | `FL_strip3_wilds_v02_s2.png` |
| Strip 4, Deep | `FL_strip4_deep_v02_s2.png` |
| Strip 5, the Last Exhaust | `FL_strip5_edge_v02_s1.png` |

- The other seeds are kept beside the picks.
- Region strip grey boxes: `tools/blender/make_regionstrip.py`. It uses one camera at z 6 m, and the smoke wall moves from 330 m to 60 m.

**Open:**
- The edge picture has too little snow (two tries).
- Home stalled has no visible frost ring yet.
- Day has a blue engine glow, which must stay orange.
- Next pass: paint these over, or add snow and frost shapes to the grey box.

## 3. Palette v2: sky through the day (draft values)
| | Dawn | Day | Dusk | Night |
|---|---|---|---|---|
| Sky top | #5F6F8A | #8AA2BE | #48556E | #343C52 |
| Horizon | #D9A985 | #D2D3D0 | #A97B63 | #474A5C |
| Sun / moon | #F0C49A | #F5EFE3 | #E08A5A | #BFC9DA |
| Fog | #9C948F | #B3B2AC | #6A6670 | #40465A |
| Ground lit | #A8927E | #9A9283 | #6E6862 | #4A4C5A |

- These stay the same all day:
  - engine fire #FF7A2E;
  - smoke band #6B5A4A;
  - enemy hide #6A2E28;
  - lantern #FFB04A.
- The rule is kept: nothing is darker than 0.25 value, and the night sky top is 0.32.
- At night the enemy hide is low contrast on the ground, so the lanterns carry the read.
- The Last Exhaust has no sun; it keeps its own brown-black ceiling.
- Sheet: `reports/board/img/Art - palette v2 day and night sky.png`. Made by `tools/comfy/make_board_sheets_v02.py`.

## 4. v03: the GM's lore notes
New grey boxes come from `tools/blender/make_firstlook_v03.py`. It adds four things to the v02 scenes through a save hook:
- a salt pan in the Wilds;
- frost patches around Home stalled;
- an ice lake in the Deep;
- snow drifts at the edge.

| Note | Fix | Pick |
|---|---|---|
| Fire only inside the engine, not on the ground | The model would not paint small mouths, so the glow is taken from our grey render's fire parts (mouths, pit, stack lips) and screened on in #FF7A2E. | `FL_home_dusk_v03c_glow.png` |
| No spikes: holy things are round | The prompt says smooth, round forms; spikes, thorns and saw blades are negatives. | `FL_home_stalled_v03b_s2.png` |
| Frost ring when stalled | Frost now covers the ground. A sharp ring edge is still weak. | same |
| Deep: green-white ice lake, steaming centre | Added a lake with open dark water at its centre. The green tint and steam are faint. | `FL_strip4_deep_v03_s1.png` |
| Wilds A: salt pan | White salt crust lines. A full pan does not read from this camera. | `FL_wilds_A_v03_s2.png` |
| Edge: more snow | Soot-snow drifts. | `FL_strip5_edge_v03_s2.png` |

Sheets: `reports/board/img/Art - first look v03 *.png` (region strip, Home dusk and stalled, fixes).

**Open after the v03 lore check (GM, for a later pass):**
- In Wilds A the bore towers glow orange, but they are dead and cold. The cause is the lit tower and dot row in the v02 Wilds grey box (`tower(..., lit=(i == 2))`, `big_dots`). Fix: a Wilds grey box without them, and "unlit" in the prompt.
- The green ice tint and the steam are left to a hand paint-over (the GM agrees).
