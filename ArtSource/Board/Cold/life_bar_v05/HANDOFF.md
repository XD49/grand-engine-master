# LIFE-BAR v05 — hand-off for the Coder

The director approved v05 as it is on 2026-12-14. The reference is `life_bar_v05.png` and the source is `tools/art/life_bar_board_v05.py`, function `bar()`; every number below comes from there.

Sizes are in px at 1080p. Scale them by screen height / 1080. Colours are sRGB 0-255, and alpha is 0-255.

## Size and place
- **Anchor:** bottom-left of the screen. The left end of the slot sits at x = 52 and the bar centre at y = 1024 (56 px above the bottom edge).
- **Slot:** 340 × 12. Life and cold both run inside it from the left.
- **Housing:** 358 × 24, which is the slot plus 9 px left/right and 6 px top/bottom, with a corner radius of 5.
- **With frost:** spikes stick out up to 8 px above and below the housing, so the bar is about 40 px tall.

## Layer order (bottom to top)
1. **Housing:** steel (100,104,110) a240.
   - Light bevel line on top (152,158,166), dark bevel on the bottom (52,54,58), both 1 px.
   - Brushed streaks 2-6 px long, (82,86,92) a160.
   - Two rivets, r 2, 4.5 px in from each end: (132,138,144) with a (48,50,54) outline.
2. **Slot back wall:** grey steel (66,70,76).
   - Streaks 6-20 px long, (78,82,88) a200.
   - Quarter notches at 25 / 50 / 75 %: 1 px wide, 3 px tall at the bottom edge, (44,46,50).
3. **Food stretch:** (190,128,118) a150, from the life end to life + food.
4. **Life:** solid red (138,40,34) from the left to life × 340.
5. **Inner shadow:** a 2 px line along the top of the slot, (20,20,22) a190, full length.
6. **Frost on the red:** a texture of fern sprigs and speckle in ICE (222,232,242).
   - Strength 15 %: strokes at a122, branches ×0.8, dots ×0.9.
   - About 26 sprigs and 220 dots over the full length.
   - Only where both red and cold are present.
7. **Frost on the bare back wall:** only between the life end and the cold front.
   - A flat ICE layer at 40 % (a102).
   - On top of it, the same fern and speckle texture at a163 (about 30 sprigs and 240 dots per full length).
   - The front is ragged: 6 small needles 2-6 px long at a178.
8. **Rim crust:** broken ICE dots on the top and bottom rims, from the housing's left end to the cold front.
   - Coverage 50 %: about 1.8 dots per px of length per rim.
   - Ellipses r 0.45-1.2 px, 1.4× wider than tall, a225.
   - Densest at the outer edge, thinning inward across the 5 px rim (density falls off as rand^2.4).
   - A 1 px ICE line at a195 hugs the outer edge.
9. **Spikes:** about 46 per rim over the full length, pointing outward.
   - Height 2.5-8 px, base half-width 0.8-2 px, tip lean ±1.8 px, ICE a228.
   - Small grains on the edge: about 40 per rim, r 0.5-1.1, a200.
   - The steel shows between the spikes.
10. **Front needles** (cold below 100 % only): 4 per rim at the cold front, pointing right, 4-9 px long, a240.
11. **Ice cap** (cold 100 % only):
    - An ICE rounded box a248 over the right end: x from the housing end −9 to +2, 3 px above and below the housing, radius 3.
    - 7 needles of 3-8 px poke out to the right.
12. **Melt drips** (warming only): 6 vertical drips of 4-9 px under the bottom rim, in the last 16 px behind the front, a170.

**Cold front position:**
- On the housing: housing left + 358 × cold.
- Inside the slot: slot left + 340 × cold.
- These two match within 9 px.

## The 13 states (what changes)

| State | Life | Cold | Shows |
|---|---|---|---|
| 1 | 100 | 0 | bare bar (fades out, see below) |
| 2 | 100 | 30 | crust + spikes over the left 30 %, faint frost on the red, needle front |
| 3 | 100 | 70 | same, to 70 % |
| 4 | 100 | 100 | crust + spikes full length, ice cap |
| 5 | 40 | 0 | red to 40 %, bare grey back (a wound, no frost) |
| 6 | 40 | 30 | frost on the red only; the back is still bare |
| 7 | 40 | 70 | red frost to 40 %, 40 % back frost from 40 to 70 %, bare back after |
| 8 | 40 | 100 | back frost to the end, ice cap |
| 9-11 | 70 / 40 / 15 | 100 | frozen; cold hurts, so the red shrinks from the right |
| 12 | 40 | 60, falling | warming: front moving back left, melt drips |
| 13 | 40 + food | 0 | pale food stretch ahead of the red |

Cold is measured on the full track and does not depend on life. Cold only hurts at 100 %.

## What must animate
- **Frost front creep:**
  - The front slides smoothly with cold; it never jumps.
  - Spikes and crust must stay fixed in place as it moves, so reveal a pre-made strip; do not regenerate it.
  - The front needles ride on the front.
- **Melt-back:**
  - When cold falls, the front slides left and the drips show under it.
  - The revealed part fades out in about 0.3 s instead of cutting.
- **Ice cap pulse:** a slow pulse while frozen (cold hurts). Brightness and alpha about 85-100 % at about 0.5 Hz. This is my suggestion; the director has not tuned it.
- **Food stretch:** the pale stretch appears on eating, and the red grows into it as the food is digested.
- **Life change:** the red end slides; a hit shrinks it from the right. No hit flash has been designed.
- **Fade out:** when life is 100, cold is 0 and there is no food, wait about 3 s, then fade the whole bar out over about 1 s. Show it again at once on any change. These timings are my suggestion, not tuned.

## Texture vs shader (my recommendation)
- **Textures** (painted once at 1080p, alpha PNG):
  - the housing, 9-sliced;
  - the slot back wall;
  - the top and bottom crust + spike strips, each 358 px wide, the full frozen look;
  - one tiling fern + speckle frost tile;
  - the front-needle sprite;
  - the ice cap sprite;
  - the drip sprite.
- **One UI shader** driven by `life`, `cold`, `food` (0-1) and `pulse`:
  - the solid red and food fills (cut at x);
  - the frost tile over the red at 15 %;
  - the 40 % flat layer plus the frost tile on the back wall, between life and cold;
  - the crust and spike strips revealed left of the cold front with a hard cut;
  - the cap shown at cold = 1 with the pulse;
  - the whole-bar alpha for the fade.
- **Moved as sprites:** the front needles and the drips, placed at the front.
- **Flat UI:** the bar is screen UI and is not lit by the scene.
- Art can export these PNGs from the board script if wanted. I have not done that yet.

## Texture files (`textures/`, exported by `tools/art/life_bar_textures_v05.py`)
Every file is a transparent PNG at 1080p size. Each also has an `@2x` copy for 4K. Offsets below are measured from the housing's top-left corner (0,0).

- `lb_housing.png`: 358 × 24, at (0,0). Steel, bevels, streaks, rivets. Its centre is covered by the back wall.
- `lb_backwall.png`: 340 × 12, at (9,6). Grey steel back wall with the quarter notches.
- `lb_inner_shadow.png`: 340 × 12, at (9,6). Goes over the red and the food.
- `lb_frost_tile.png`: 68 × 12, tiles 5× across the slot at (9,6).
  - Full alpha: the shader multiplies it by 122/255 over the red and by 163/255 over the bare back.
  - The bare back also gets a flat ICE (222,232,242) layer at a102 under the tile.
- `lb_slot_front.png`: 8 × 12, left edge at the slot cold front (9 + 340·cold, 6). Ragged frost front inside the slot.
- `lb_rim_top.png`: 358 × 16, at (0,−8).
  - Rows 0-7 are the spikes; the housing outer edge is row 8; the crust is rows 8-13.
  - Reveal columns 0 … 358·cold with a hard cut.
- `lb_rim_bottom.png`: 358 × 16, at (0,16). The crust is rows 2-7, the edge is row 8, the spikes are rows 8-15. Same reveal.
- `lb_front_needles.png`: 12 × 6, left edge at the housing cold front.
  - Top: at (358·cold − 1, −5).
  - Bottom: flip it vertically and place it at (358·cold − 1, 23).
- `lb_ice_cap.png`: 20 × 30, at (349,−3). Shown at cold 100 % only; pulse its alpha.
- `lb_drips.png`: 16 × 10, at (358·cold − 16, 25). Warming only; fade it out about 1 s after the front stops moving (my suggestion).
- **Solid colours, no file:** red (138,40,34) and food (190,128,118) a150.

Check: rebuilding the bar from these files at life 40 / cold 70 matches the approved v05 sheet.
