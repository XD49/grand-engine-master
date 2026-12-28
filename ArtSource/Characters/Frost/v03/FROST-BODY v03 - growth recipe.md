# FROST-BODY v03: coverage from the shape (Art and Layout, 2026-12-13)

Sheet: `ArtSource/Characters/Frost/v03/frost_body_sheet_v03.png`.

Facts, albedo, normal, roughness and rime pieces are the v01 files. New in v03:
- `rime_grain_v03_128.png`: fine 2-scale threshold grain, about 0.8 cm and 2 cm on a 0.17 m tile. It only breaks the edge.
- `frost_prio_BodyA_v03_256.png`: the v01 priority, smoothed more.

## Shader rule v03 (one number F = 0..1)
```
prio  = tex(frost_prio_BodyA_v03_256, uv0)        // R area (smoothed), G breath, B openness
P     = saturate(prio.r + 0.35*max(n.y,0))
g     = saturate((F - 0.8*(1-P)) / 0.5)
g     = max(g, saturate(3*F) * prio.g)            // breath frost on the mask
pile  = saturate((n.y - 0.45) * 3.3) * prio.b     // facing up and open: hood top, shoulder tops, pack top
g     = max(g, saturate((F - 0.12) / 0.45) * pile)  // near-solid cap that thins down the sides
grain = triplanar(rime_grain_v03, objectPos * 6)
cover = saturate((g*1.1 + (grain-0.5)*0.4 - 0.18) * 1.15)   // grain shifts the edge by +-0.2 only
crease= 0.5 + 0.5*prio.b
cover = cover * crease * 0.85
frostAlbedo = lerp(rime_albedo, (0.74,0.78,0.83), 0.6) * crease
albedo = lerp(base, frostAlbedo, cover); roughness the same; rime normal at strength 0.4.
```
Generators: `gen_grain_v03.py` and `frost_mockup_v03.py`. Reference nodes: `frost_mockup_v03.blend`.
