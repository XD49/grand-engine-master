# 2026-12-11 Coder 4 - SMOOTH-1 (drawing only: soft snow edge, no stair steps, grey-brown ground)

Branch `survival/smooth`, made from trunk ab212867. Trunk 4201538c (PACKED-BASE) is merged in. No grid, cell layout or rule was changed. The walker and the dig tools read the same GroundData as before.

## Cons first

1. **The game draws in the "review look", not the valley look.**
   - Survival_One and Survival_Fire start with the review light on: Dig3Settings / MoveSettings `reviewLook`. That look replaces `OneValleySettings.look` for the chunks.
   - My first colour change went into the valley look only, so it did nothing on screen. The ground colours are now raised in both places:
     - `Dig3Settings.asset` reviewLook
     - the `MoveSettings.ReviewLookDefaults()` code defaults
     - `OneValleySettings.asset` (used when the review light is off) and the `LookSettings` defaults
   - Other scenes' look assets (Dig2, Move, Snow, Anim, Valley, World) keep their old dark colours.
2. **The chunks leave the SRP batcher.** Each chunk renderer carries a MaterialPropertyBlock (the snow colour), so that is 56 draws.
3. **Extra shader cost per pixel on ground chunks:**
   - two value-noise lookups for the edge
   - the additional-light loop (from the fire job)
   - not measured on the laptop GPU
4. **Shade floor (`_BareShadeFloor` 0.6).** Bare ground facing away from the sun keeps at least 60% of the light that flat open ground gets.
   - This is a lighting cheat.
   - In calm it does not kick in at this spot; the rock is simply dim, as overcast is.
5. **Other users of `GroundChunks.ChunkArrays`** (`World/PieceView`, `WorldStreamer`) now get the cover in uv0 too, so the shader cuts their snow edge as well. Not checked in Survival_World.
6. **The triangle split now follows the slope.** Each quad is split along the diagonal with the smaller height step.
   - When `CollideOnFirm` is off, this also moves the collider by centimetres.
   - The walker and the dig tools read the data, not the mesh.
7. **`GroundChunks.OldDrawing` is a static debug switch.** It is used only by the before/after tool, and the tool always resets it.
8. **Loose-to-packed boundary.** PACKED-BASE packed crust counts as full snow colour, so it shows no colour edge at all. I saw no blocks there, so I added nothing for it.
9. **The dome's low-poly facets still show in CLEAR.** That shape is in the data, 0.5 m cells.

## What changed

- **Snow edge per pixel.**
  - Each vertex carries a snow cover value 0..1 in uv0, and the vertex colour is now only the bare ground colour.
  - The shader cuts snow over ground on a soft line (cover 0.5 ± 0.1). The line is shifted by two octaves of world-space value noise (1.3 cycles/m, ±0.35 cover).
  - So the edge wanders inside cells instead of following cell borders.
- **No saw teeth on slopes.** Each quad is split along its flatter diagonal. The drawn mesh and the firm collider share `Triangles()`.
- **Ground colour.** Frozen soil is (0.66, 0.6, 0.53), rubble (0.67, 0.64, 0.6) and rock (0.6, 0.58, 0.55). The old values were about 0.2-0.36.
- **Fix: the snow was double-linearised.** `SetColor` already turns sRGB into linear. After the fix the snow matches the old brightness.

## Rebuild cost (Survival_One, 56 chunks of 64x64 cells, medians of 3, batch editor)

| | mesh arrays | whole rebuild with colliders |
|---|---|---|
| before | 96.1 ms (1.72 ms/chunk) | 169.6 ms (3.03 ms/chunk) |
| after | 92.5 ms (1.65 ms/chunk) | 180.5 ms (3.22 ms/chunk) |

The difference is within noise (other runs gave 177-195 ms after and 187 ms before). SMOOTH-1 adds no CPU rebuild cost. The worst frames of 138-823 ms do not come from this mesh code.

## Stills (same spot (-5.0, 41.5), 24 m from the start, midday)

Folder: `reports/playtest/2026-12-11_smooth/`. Files: `before_|after_` × `calm|clear` × `close|far`.

"Before" is the old drawing on the same PACKED-BASE world (`SmoothTools.Both`).

Pixel samples on the bare rock dome:

| | before | after |
|---|---|---|
| calm | ~20 | ~66 (grey-brown) |
| CLEAR | ~59 | ~145 |

The snow is unchanged: 115 in calm, 193 in CLEAR. The edge saw teeth are gone in both close shots.

## Keys / tools

`GE.Survival.Smooth.EditorTools.SmoothTools.Before | After | Both` (batch). Log lines start with `SMOOTH`.

## Tests

`Core/Tests/SmoothDrawTests.cs`:
- the cover rides in uv0 and the vertex colour is the ground colour
- a diagonal step splits along the step
- all triangles face up

The existing `FirmGroundTests` (drawn and firm meshes share triangles) and `ChunkMeshesMeetWithoutASeam` are still in the suite.
