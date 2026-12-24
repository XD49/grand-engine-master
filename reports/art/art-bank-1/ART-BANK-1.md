# ART-BANK-1: the grey banks at the crash are snow drifts now

Sheet: `ART-BANK-1_sheet.png`. Models: `ArtSource/Levels/CrashSite/v03_drifts/`.

**Changed after the Checker's note:** `CrashSite_v03.fbx` was exported again on 24 Dec. The shapes are the same. Only the marks in UV set 2 changed, because the first version left steep faces that could turn to rock. Take the new file.

## Cons and gaps
1. Not seen in Unity. The pictures are Blender (Eevee), on flat ground.
2. **A new model alone will not make them white.** The game paints the banks with a plain material, not with its snow. That is most of the grey. The coder must do steps 2 and 3 below.
3. The hull floors still show deeper inside. The wedges cover only about the first 2 m at each open end.
4. On flat grey light a drift is hard to see from far, like real snow.
5. All drifts are shaped by one wind. It will not match the game's wind.
6. Snow falling in the game does not lie on them, and he leaves no tracks on them.
7. The solid shapes are simpler than the look. His feet can sink up to about 0.3 m at a crest, and about 0.4 m at the two closed hull ends.

## Changed from the approved layout
- The 17 banks keep their names, places and about their heights. The trail banks are wider: about 4 m, before 2.4 m.
- The nose bank is still 1.9 m high. Its long side is in the west, toward the nose. Its east side is steep.
- Six new parts, two for each hull. The hold has two open ends, so it has one wedge at each. The nose and the tail have only one open end, so their second wedge closes the gap under the closed end.

## What he can still do
- Walk in at all four open ends. A part about 2.1 m wide has snow of 0.5 m or less, at most about 30 degrees steep. The opening is 4.4 m wide. On the rest the snow rises to 1.5-1.65 m against one wall.
- Find everything. No drift covers a fire, a body, a log, the axe, the bench or a loot point. I tested the model's points and all fires, bodies, cases and the locker in `CrashWatchSettings.cs`. Around a fire the snow has sunk away.

## For Coder 3
1. Replace `CrashSite_v02.fbx` in `Resources/CrashWatch/` with `CrashSite_v03.fbx`. Keep the old file name and the `.meta`. All other parts are the same. The wedges are named `BERM_Wedge_...`, so your code lays them on the ground like the banks.
2. Give the `BERM_` parts the ground's own material (`GE/Survival/GroundVertexLit`), with the same `_SnowColor` as the ground.
3. **Keep both UV sets when you lay a bank on the ground.** Today the new mesh gets only corners and triangles. Copy `uv` and `uv2` too. Set 1 tells the shader "full snow". Set 2 keeps it from painting the steep sides as bare rock. By the shader's rule no face is at risk now, even on ground 6 degrees steeper. Only Unity can prove it.
4. Do not let a bank be cut into smaller faces. The cutting breaks the smooth shading. It starts at edges over 2 m, and my longest is 1.83 m, so it should not start.
5. Solid shapes: `CrashDrifts_col.fbx`, one `COL_` part for each `BERM_` part, in the same place. Lay them on the ground in the same way. Do not draw them. If that is too much work, the drawn mesh works as a collider too.
6. Look at: each hull end on seeds 1 to 3, the nose bank (walk up it from the west), and the hull shelter check, if the wedges are made solid.
7. The game places three things itself: the small fire in the nose, his place beside it, and the wood pile. Check that the nose wedges do not cover them. I could not test those.

## Numbers
| | Triangles |
|---|---|
| 17 banks and 6 wedges, drawn | 4,918 |
| The same, solid | 4,648 |
| One trail bank | 168 to 266 |
| The nose bank | 352 |

No textures. The snow comes from the game's own shader.

Rebuild: `drifts.py`. Check: `check_drifts.py` reads both FBX files back. All 23 solid shapes are closed. Pictures: `render_drifts.py`, `sheet_drifts.py`.
