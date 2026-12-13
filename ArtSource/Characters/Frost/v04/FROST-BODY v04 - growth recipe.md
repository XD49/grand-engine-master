# FROST-BODY v04: the v01 look, rescaled (Art and Layout, 2026-12-13)

Sheet: `ArtSource/Characters/Frost/v04/frost_body_sheet_v04.png`.

The shader is exactly `../v01/FROST-BODY v01 - growth recipe.md`: the crisp threshold, the area-ordered start and the v01 textures, priority map and windward term. v02 and v03 are dropped.

The only change is the input:
```
F_shader = FMAX * F_game        // F_game = ColdBody.FrostShown, 0..1
FMAX = 0.60                     // end state = v01's 60 % panel (~68 % body cover by day)
FMAX = 0.42                     // OPTION: end state ~38 % body cover
```
Rime pieces are off; they don't read at these levels.
Generator: `frost_mockup_v04.py`. Reference nodes: `frost_mockup_v04.blend`.
