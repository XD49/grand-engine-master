# FROST-BODY v02: changes to the v01 recipe (Art and Layout, 2026-12-13)

Sheet: `ArtSource/Characters/Frost/v02/frost_body_sheet_v02.png`.

Textures, priority map and rime pieces are the v01 files. See `../v01/FROST-BODY v01 - growth recipe.md` for the facts and the file list.

## Shader rule v02 (one number F = 0..1)
```
prio  = tex(frost_prio_BodyA_256, uv0)            // R area, G breath, B openness
P     = saturate(prio.r + 0.25*max(n.y,0))        // no windward term in v02
start = 0.8 * (1 - P)
g     = saturate((F - start) / 0.5)               // slower spread than v01
g     = max(g, saturate(3*F) * prio.g)            // breath frost leads
th    = triplanar(rime_grow, objectPos * 6)
dust  = saturate((g + 0.35 - th) * 3) * 0.45 * min(g*6, 1)   // thin translucent fringe AHEAD of the crust
crust = saturate((g - th) / 0.3)                  // opacity ramps in over a band, no 1-bit cut
crease= 0.5 + 0.5 * prio.b                        // sheltered folds stay thinner and darker
cover = max(dust, crust) * crease * 0.85          // cap: the suit always shows through
frostAlbedo = rime_albedo * crease                // keeps AO in folds
albedo = lerp(base, frostAlbedo, cover); roughness lerp the same; rime normal at strength 0.6, lerped by cover over the suit normal.
```
Generator: `frost_mockup_v02.py`, with the reference nodes in `frost_mockup_v02.blend`.
