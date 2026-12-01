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
