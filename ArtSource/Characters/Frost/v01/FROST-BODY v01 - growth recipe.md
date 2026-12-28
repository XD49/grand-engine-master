# FROST-BODY v01: rime on the player body (Art and Layout, 2026-12-13)

Sheet: `ArtSource/Characters/Frost/v01/frost_body_sheet_v01.png`.
Body A in Eevee at 10/30/60/100 %, by day and under a night flashlight, with the old noise look on the left.

## Real-world facts (the director has never seen snow)
- Breath is warm, wet air. It freezes on the first cold thing it touches: the mask, the respirator, the hood rim, brows and lashes. This happens first, and it happens even when the rest of the body is clean.
- Hoarfrost grows from vapour onto points, edges, seams and loose fibres first. Flat smooth faces come later.
- Rime is fog or blown snow freezing on contact. It builds on the side facing INTO the wind as small feathers pointing upwind.
- Snow settles on surfaces that face up: the hood top, the shoulders and the top of the pack.
- Body heat keeps the inner layers warm, so frost is late on the chest under the arms, the inner legs and the armpits. Kit away from the body freezes early: the pack, straps, tubes, cuffs and boots.
- It looks white-grey and matte with fine sparkle. It is never glossy ice. Glossy ice only appears where something melted and froze again.

## Files (all in ArtSource/Characters/Frost/v01/)
| file | what |
|---|---|
| rime_albedo_128.png (+ _256) | sRGB, tileable, white-grey with a cold blue tint |
| rime_normal_128.png | linear, OpenGL (+Y up, Unity default) |
| rime_rough_128.png | linear, 0.85-0.95, sparkle grains lower |
| rime_grow_128.png | linear, THRESHOLD map: black = the first needles, grey = clusters, white = the last crust. Rank-equalised, so growth g covers about g of the texels. |
| frost_prio_BodyA_256.png | linear, in Body A's own UV0. R = area priority (1 = freezes first), G = breath zone, B = openness (0 = sheltered) |
| rime_pieces_v01.fbx | stage 2 pieces: rime_clump 20 tris, rime_feather 16, icicle_short 18, icicle_row3 45 |
| gen_rime_tex_v01.py / frost_mockup_v01.py | generators (re-run for other bodies) |
| frost_mockup_v01.blend | the mockup scene; the node setup is the reference |

## Shader rule (one number F = 0..1, today's ColdBody.FrostShown)
```
prio  = tex(frost_prio, uv0)                       // R area, G breath
P     = saturate(prio.r + 0.25*max(n.y,0) + 0.15*max(dot(n, -windDir),0))   // world normal; facing up and into the wind
start = 0.75 * (1 - P)                             // each area starts on its own
g     = saturate((F - start) / 0.35)
g     = max(g, saturate(4*F) * prio.g)             // breath frost leads
th    = triplanar(rime_grow, objectPos * 6)        // ~0.17 m tile; object space so it sticks to the body
cover = saturate((g - th + 0.02) * 25)             // soft 0.04 edge
albedo = lerp(base, triplanar(rime_albedo), cover); same lerp for normal (to the rime normal) and roughness.
```
- Use **triplanar in object/bone space**, never Body A's UVs: the Tripo atlas is cut into tiny islands, so a tiling texture breaks there.
- The priority map is the only part that uses UV0. It is a smooth value, so the island seams do not show.
- With no wind, set windDir to zero or drop that term.
- Stage 2 pieces: switch them on from F = 0.9 at points with high R that face up (clumps and feathers, turned with the tip into the wind). Icicles go under the pack and the mask, pointing straight down. The mockup places 14 clumps/feathers and 4 icicles.
- The old height-from-feet term and the world noise in BodyFrost.shader go away.
