# TEX-2 part 1: true texel density (pixels per metre)

Measured 2026-12-10 in Blender 5.1 in the background on the CPU, on the game FBX exports (scale as exported). Script: `measure.py` in the Art scratchpad (`tex2/`).

Method:
- Density of each triangle = T x sqrt(UV area / world area), where T is the texture size. The mean is area-weighted, and the spread is the 10th–90th percentile of surface area.
- "Unique" = T x sqrt(covered UV fraction / total area). The covered fraction comes from rasterising the UVs at 1024, so overlapping or tiled UVs count once.
- When the per-triangle number is higher than "unique", the UVs overlap or tile (for example, repeated stones).

## Character: Body A2b

The texture file is **2048** (`BodyA2b_basecolor.png`, and `Color.jpg` inside the FBX), not 1024. Both are given below; 1024 is exactly half.

- Surface: 5.44 m², size 1.33 x 0.68 x 1.81 m (T-pose).
- UV coverage: 56.5%, so 44% of the sheet is empty. No overlaps.

| Region | Area m² | px/m at 2048 (mean, p10–p90) | **px/m at 1024** |
|---|---|---|---|
| Head | 0.36 | 663 (571–718) | **332** |
| Torso | 0.68 | 674 (540–754) | **337** |
| Arms + hands | 1.23 | 657 (556–728) | **328** |
| Legs | 2.11 | 659 (551–738) | **330** |
| Pack + gear | 1.06 | 660 (547–749) | **330** |
| **Whole body** | 5.44 | **660** | **330** |

The generated UVs are more even than expected: every region is within ±3%, and 80% of the surface is within about ±17%. No region is starved.

The pack/torso split is by bone and depth (torso-bone faces more than 14 cm behind the centre count as pack), so it is approximate.

## Props

The target is the character at 1024, which is **330 px/m**.

| Object | Real size (m) | Texture | px/m (mean / p50) | Spread p10–p90 | Texture to MATCH 330 px/m |
|---|---|---|---|---|---|
| Axe (hand tool) | 0.04 x 0.21 x 0.85 | 256 | 382 / 339 (unique 332) | 309–356 | **256 (already matches)** |
| Pick (hand tool) | 0.14 x 0.60 x 0.59 | 256 | 331 / 329 | 282–370 | **256 (already matches)** |
| Campfire | 1.41 x 1.24 x 0.36 | 256 (+64 ember) | 398 / 383 (stones share UVs; unique 171) | 335–464 | **256 (matches visually)** |
| Field burner | 0.73 x 0.65 x 0.90 | 512 | 214 / 216 | 212–216 | 790 → **1024** |
| Bench | 0.68 x 1.70 x 1.10 | 512 | 161 / 162 | 158–162 | 1049 → **1024** |
| Sledge | 0.89 x 2.27 x 0.60 | 512 | 160 / 163 | 153–163 | 1056 → **1024** |
| Drill (building) | 2.43 x 2.54 x 2.60 | 512 | 68 / 69 | 68–69 | 2485 → **2048** (still 0.8x) or 4096 |
| Scrap pile | 2.49 x 2.19 x 1.00 | 256 + 512x256 | 139 / 53 | 32–207 | about **2048**: unreliable, see note |

Scrap pile note: it mixes two materials (a Tripo 512x256 sheet and a 256 atlas), and the Tripo part has 30 m² of surface, much of it hidden inside the pile. Its numbers are rough. The pile needs its hidden faces cut before any number means much.

Match formula: T_match = T x 330 / px/m, rounded to a power of two.

For the 2048 body (660 px/m), double every match size: the axe needs 512, the bench and sledge 2048, the drill 4096+.

## What the screen actually needs

At 1080p and a 60° vertical field of view, one metre at distance d covers about 935 / d pixels:
- 1.5 m: 620 px/m
- 3 m: 310 px/m
- 5 m: 190 px/m
- 10 m: 94 px/m

Our third-person camera sits about 3–5 m from the player, so:
- **Character at 1024 (330 px/m) is right.** It is pixel-sharp at the camera distance. The 2048 sheet only pays off closer than about 1.5 m, so ship 1024.
- Small props are seen at about the same distance as the character, so they should match it. They already do: axe, pick and campfire.
- Bench, sledge and burner sit at half density (160–214). That is fine past about 5 m but visibly softer beside the player. One step up to 1024 fixes it.

## View: big objects (buildings)

Frankly, a single unique texture cannot match the character on anything larger than about 2 m: the drill would need 4096 for 330 px/m. Two choices:

1. **Accept lower density on big objects.** This is cheap and is what we do now (the drill at 68 px/m). It reads as soft and blurry next to the crisp player, which hurts most at the base, where the player stands next to buildings. I don't recommend it below about 150 px/m.
2. **Two layers (recommended): a unique "macro" texture plus a tiling detail.**
   - Macro: a small unique atlas (512–1024) carries the shape, AO, dirt, scorch and wear, at about 60–150 px/m.
   - Detail: a shared tiling material or trim sheet (plate steel, rivet rows, weld seams, rust, planks), 512 per family at 330 px/m, repeated across all buildings.
   - Cost: one extra texture sample per pixel. The detail sheets are shared, so memory goes down as the building count grows.

What that changes in how I make props:
- **Small props (under about 1.5 m)** keep one unique atlas. Unwrap to a fixed **330 px/m** at stage 1, so the texture size follows from the size. Tripo bakes are fine here.
- **Buildings** stop relying on one Tripo bake. I'd make each one as:
  - a kit of pieces UV'd onto shared trim sheets (steel plate, pipes, bolts, wood) at 330 px/m;
  - a small unique macro map for wear and AO.
  - This takes more hand work per building, but every building then looks the same quality and all of them get cheaper in memory.
- **Body sheet:** 44% of it is empty. A re-pack would give the same 330 px/m on a smaller sheet, or about +30% density on the same one. That's a cheap win for later, not urgent.
- **The old memory rule** ("128 px realistic textures", PS2 style) does not fit a 330 px/m character. That style rule needs a refresh before stage 1 work.
