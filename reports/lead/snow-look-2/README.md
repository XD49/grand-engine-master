# SNOW-LOOK-2: the snow in the game (a proposal, every switch OFF)

Coder 7, 1 Jan. Branch `survival/forest-look-1`, not merged. Sheets sit in this folder on the home PC (pictures are kept out of git by this PC's rule).

## Weak points first

1. **The day is better, not transformed.** In the forest the pick clearly beats today: the trunks sit in blue-grey wells, the ground has low swells, white stays white. On flat open ground with no trunk near, the gain is small: soft swells and a fine grain, nothing more. Real relief needs real geometry, and that is not mine (see hooks).
2. **The blue at big trunks is a flat polygon.** The blue lever tints the shade the game already draws. That shade is a hard-edged shape at the largest trunks, and blue makes the shape easier to see (`pairs_all.png`, open ground row).
3. **Wells, tails and drift swells are drawn only.** His feet do not sink into them and snow depth does not know them. Real ones need BornDrift.
4. **No raised rim on tracks.** The dent is the game's; I only shade it blue and add crumbs. A rim needs SnowPrints.
5. **Night pick leaves dark smears** beside two trunks right of the fire (`pairs_all.png`, night row). Cause not found yet; it comes from the levers together, not from one.
6. **Blown snow cannot be judged from a still.** Look at it in motion before taking it. It shows only above 4 m/s wind, so the clip (calm day) does not show it either.
7. **Cost numbers were not taken alone.** One other editor was open (no timing run). Treat them as upper bounds.
8. **The clip is an animated picture (webp), not mp4**: this PC has no video encoder. `walk_pick.webp` is in this folder on the home PC only (the commit guard keeps it out of git).
9. **Ice is not done** (no ice on this ground yet; water is another system).

## The levers

Every lever is its own switch, OFF by default. All use the game's own snow data (surface, loose, pressed, crust from GroundData); no second snow system. Cost is the graphics card per camera draw at 1920x1080 (RTX 5060 Ti, today 5.7 ms day, 5.9 ms night). Single levers are inside the noise (about 0.15 ms).

| Switch | In nature | Cost (card) | Pick |
|---|---|---|---|
| `look.snow_form` | Closed cloud lights from the whole sky: no shadow. A hollow sees less sky and is a tone darker. | +0.1 ms | yes |
| `look.snow_blue` | Shaded snow is lit only by the sky, so it takes the sky's colour: blue-grey, never neutral grey or black. Blue from inside the snow shows only in deep holes (corrected 1 Jan from the Lead's reference). | about 0 | yes |
| `look.snow_kinds` | Powder is matt; wind crust is harder with a slight sheen and fine ridges; a trodden trail is denser, darker, bluer. | +0.1 ms | yes |
| `look.snow_contact` | Snow beside a trunk or rock sees less sky: a soft dark line. Uses the renderer's own occlusion pass. | +0.2 ms | yes |
| `look.snow_tracks` | A footprint is lit only through the snow: blue inside; crumbs at its edge. | about 0 | yes |
| `look.snow_drifts` | Wind lays long low swells across its path. Drawn only. | +0.3 ms | yes |
| `look.snow_wells` | Wind digs a well round each trunk foot and lays a tail behind it. Drawn only. UNVERIFIED: no source found for the shapes. | +0.2 ms | yes, by day |
| `look.snow_fire` | Firelight soaks into snow and wraps a drift; a glazed melt ring by the fire mirrors the flame. | +0.3 ms | yes |
| `look.snow_sparkle` | Crystals flash only when a small bright light, crystal and eye line up: by fire, almost never under cloud. | about 0 | leave out for now |
| `look.snow_blown` | In wind the loose top streams ankle high and softens the surface. | about 0 | judge in motion first |

All together: **+0.4 ms day, +0.4 ms night** on the card.

**Processor:** the levers read a 128 m window of the snow grid, copied when the camera moves 24 m: 2 to 4 ms in all, spread over several frames (64 rows a frame in the game; the bench copies at once). The trees' feet cost 1 to 4 ms once per window. On the laptop (processor-bound) this is the cost to watch; not measured there.

**Left out of the pick:** sparkle (reads as embers on the ground, wrong at this strength), blown snow until seen moving. Bark levers are not in the pick (Art's).

## Proof that OFF changes nothing

- Off/on/off pixel check: day (2 places), trail, night eye camera identical in every pixel. Blizzard differs in 14 and 490 pixels (moving snow), night game camera in 26,460 (moving flames). `off_again_check.txt`.
- Bench: no look object, no material on a bench shader, no snow window left after switching off.
- EditMode tests: 218 of 218 passed.
- Still working and untouched: tracks, trail packing, melt, born drift, snow depth slowing him (the levers only draw).

## Hooks the office would need (none made by me)

- `Core/Shaders/GroundVertexLit.shader`: the snow lines of my copy `Look/Forest/Resources/ForestGround.shader` (marked SNOW-LOOK-2), and `#pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION` for contact.
- `BornDrift`: real wells, tails and swells in the snow heights, so feet and depth know them.
- `SnowPrints`: a raised rim on each press.
- Mobile renderer: no occlusion pass there; contact would be off.
- `reports/gate/SWITCHES.md`: the ten `look.snow_*` rows.

## Files

`pairs_all.png` (today against the pick: day forest, day open ground, trail, blizzard x2, night x2), `lever_*.png` (one per lever), `walk_pick.webp`, `cost.csv`, `bench_*.txt`, `make_snow_sheets.py`, `cams.txt`.
