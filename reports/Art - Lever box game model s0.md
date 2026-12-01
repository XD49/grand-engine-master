# Art: Pulpit lever box (the Lectern), stage-0 game model v01

Art Director, 2026-12-02. This builds the UI Designer's layout (`reports/board/img/UI Designer - Pulpit instruments.png`) as a game model. The Lead said "Start the lever box". The Pulpit stays at x ±2, top 3.9 (trays-out A).

**Placement is held until Systems confirms the stairs (they may move 1 tile).** The model has its own pivot, so the Coder can wire the parts now and place it later.

- **FBX:** `GrandEngine/Assets/_Game/Art/Props/PH_LeverBox_s0_v01.fbx`
  - 2,060 verts, 3,512 tris, 43 nodes.
  - 1 m units, Y up, forward −Z, FBX_SCALE_ALL, the same as the Gasket.
- **Blend:** `ArtSource/Props/LeverBox/PH_LeverBox_s0_v01.blend`
- **Script:** `tools/blender/make_leverbox_s0.py`
- **Renders:** `ArtSource/Props/LeverBox/renders/LB_{face,player,scale}_v01.png`
- **Card:** `reports/board/img/Art - Pulpit lever box v01.png` (script `tools/comfy/make_leverbox_sheet.py`)

## Shape
- **Body.** The box is 1.16 m wide and 0.7 m deep. The top is 0.60 m at the front and 1.30 m at the back, so the face slopes up at 45° toward the player. There is a brass plus sign on the front (engine-worship mark).
- **Front.** The −Y side of the model, the low edge, is where the player stands. Turn the root so −Y faces the walkway, and the face then looks toward the F camera.
- **Lever.** A tall floor throw on the right side, in one notched brass quadrant rail. The grip (a brass T-bar) sits at about 1.25 m.
  - This reads as an engine room or signal box.
  - It replaced a short side arm with a ball, which read as a slot machine (see the hide-casino-words rule).

## Nodes to drive (all children of `Face`, except the lever)
`Face` is an empty at the middle of the slope, rotated −45° about X. In its frame, x = across, z = up the face, and −y = out of the face.

| Node | Pivot | How to drive |
|---|---|---|
| `Needle` | Dial centre | Turns about the face normal (local Y). At rest it points straight up (mid revs). Sweep ±90° for 0..max revs. |
| `Dial_Ring` | – | The shift window shader. UV u = 0 at the left end of the arc and 1 at the right end. Draw the orange window and the gold perfect core at a u range set by the code. |
| `Dial_Red` | – | Static red zone (t 0.86–1.0). Make it emissive or pulse it on over-rev if wanted. |
| `Dial_Face`, `Dial_Ticks`, `Dial_Bezel` | – | Static. The face is haze #3A3F46. |
| `Lamp_Shift_0..6` | Lamp centre | 3 green, 2 amber, 2 red (emissive). Turn the emission on or off per lamp as revs climb. |
| `Lamp_Fire_1`, `_3`, `_4`, `_2` | Lamp centre | Firing order row (lamp_off material). Light one per shift in its grade colour. |
| `FuelFill` | Bottom of the glass | Scale local Z from 0 to 1. There are 12 marks (`FuelMarks`). |
| `Drum_Ratio_0..2`, `Drum_Bars_0..2` | Wheel axle (local X) | UV v runs round the wheel for a 10-digit strip (0–9). Roll it with a 0.25 s ease, or turn the node 36° per digit. `Drum_Ratio_Dot` is the decimal point. |
| `Lever` (+ child `Lever_Grip`) | Boss near the floor (x = 0.74, y 0.10, z 0.16 in root space) | At rest it leans 12° back. Turn it about local X toward the player (−Y), about 50°, to ship. Hold F to pull it down. The quadrant has 9 teeth, if you want a notch tick. |
| `Plates` | – | 4 blank glyph plates. Decals come later. |

## Materials
Each `M_LB_*` material has its Base Color set to the sRGB hex: Body, BodyDark, Panel, DialFace, Bezel, DialRing, DialRed, Ticks, Brass, LampGreen/Amber/Red/Off, Glass, FuelFill, DrumDigits, Plate. The style is stage 0 grey box with colour; PS2 textures come later.

## Open
- Placement on the Pulpit waits for Systems' stairs check.
- The UI Designer should check the part order and sizes against the layout. The dial is 0.66 m across, about the "world dial 0.6 m" in their note.
- Later: digit and glyph textures, and the window shader (Coder/UI).

## v02: glyph plates, drum digits, moving red zone (2026-12-02, the Lead's OK)
Same box as v01: every node name and pivot is kept. v01 is kept as it was.
- **Files** (nothing goes into Assets; the Coder places them):
  - `ArtSource/Props/LeverBox/PH_LeverBox_s0_v02.fbx` + `.blend` (made by `tools/blender/make_leverbox_s0.py -- --ver v02`; 2228 verts, 3792 tris, 44 nodes).
  - `tools/unity/LeverBox/T_LB_Glyphs_v02.png` (256 x 128 atlas, 4 x 2 cells of 64: fuel, ratio, bars, revs / lever, plus, blank, blank) and `T_LB_Digits_v02.png` (64 x 256, digit d at v = 0.75 + 0.1 d; Point filter). Both are made by `tools/comfy/make_leverbox_decals_v02.py`.
  - `tools/unity/LeverBox/LB_DialBand.shader` (`GrandEngine/LB_DialBand`).
- **Dial_Red** is now the full arc (UV u 0..1, the same as Dial_Ring). LB_DialBand draws only u in [_RedStart, _RedEnd] (alpha clip). The units are dial units. HudBurn draws the dial as Heat / e.RedEnd, so today `_RedStart = e.RedStart / e.RedEnd` and `_RedEnd = 1`. Optional: `_Pulse` 0..1 (for example e.Closeness while InRed) adds a throbbing glow.
- **Plates** (one node, `Plates`, material `M_LB_Glyphs`, which takes T_LB_Glyphs_v02). They are 0.05 m square brass:
  - fuel, above the glass;
  - ratio and bars, under their drum windows;
  - revs, under the dial (clear of the needle tail);
  - a blank tag by the lamps.
  The v01 boxes with reversed z are gone.
- **New node:** `Lever_Plate` (the lever glyph, on the box front, right side, next to the throw; the quadrant post hid it).
- **Drums:** `M_LB_DrumDigits` takes T_LB_Digits_v02; the UVs are unchanged. The renders show 9 / **0** / 1 reading up the window.
- **Renders:** `ArtSource/Props/LeverBox/renders/LB_{face,player,scale,close,lever}_v02.png`. They are Workbench renders, so the red zone is cut at 0.78 to fake the shader.
- **Sheet:** `reports/board/img/Art - Lever box v02 glyphs and red zone.png`, for the director's card.
- **Not checked in Unity:** the shader compile and the FBX import are the Coder's check (the Art no-editor rule).
- **First try:** a first v02 try, with the lever plate hidden behind the quadrant post, is kept in `ArtSource/Props/LeverBox/_superseded_tryouts/`. Don't use it.

## Glyphs v04 (2026-12-02): the GM's Lexicon marks
The UI style check passed, but three v02 glyphs were pictures. The Ancients write in timing marks (`reports/Mechanist - Lexicon v0.md`, rows 5–7), so those three are redrawn. v03 is a step in between and is superseded. **Use `tools/unity/LeverBox/T_LB_Glyphs_v04.png`** (made by `tools/comfy/make_leverbox_decals_v04.py`). The cells are the same as v02, so the v02 FBX UVs fit. Only the texture on M_LB_Glyphs changes.
- **Fuel cell, the Thirst Glass:** the open-valve mark, a dot over an open notch.
- **Bars cell, the Offering Tally:** the plus inside a ring.
- **Lever cell, the Throw:** the four-stroke glyph with the power panel filled. It reads **clockwise**, like the crank (the GM): intake top left (down chevron), squeeze top right (two bars), **power bottom right (filled)**, breathe bottom left (up chevron). The same order is used everywhere: `make_board_visuals.sym_glyph` is fixed to match, and the Inspection Port grate should follow it too.
- **Kept:** ratio, as two gears (the GM: that is the Reckoner's mark, a gear pair); revs, as the dial; the plus.
- **Renders:** `renders/LB_*_v02_g04.png`. The script's new `--glyphs v04 --renders-only` mode renders without exporting.
- **Sheet:** `reports/board/img/Art - Lever box glyphs v04 and red zone.png`. The v02 sheet is superseded.
