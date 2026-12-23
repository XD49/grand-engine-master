# UI-GRID-1: one grid for the whole screen

12-23, UI Designer. For the director's word: "There are so many heights and no alignment."

The metal in these pictures is plain blocks, drawn by me, to judge the places. Art makes the real metal in the look you picked.

## Cons first
- The life tube is shorter: 243 px. The bar was 340. It is twice as high.
- The rounds number is 60 px. It was 64.
- The rifle picture is 118 px wide. It was 160. It now points right, so the spare count does not sit on it.
- The red rounds number has the lowest contrast, 3.1. My floor for the big number is 3.
- Straight lines can look like a panel, not like scrap. Art's cables, pipes and hoses no longer stick out. The dirt, frost and dents must carry the look.
- Half of "by hand" is empty, because he knows two things.
- The open pack hides his body up to the neck.

## What changed
| | Before | After |
|---|---|---|
| Different top edges while playing | 8 (873, 904, 952, 980, 1005, 1019, 1055, 1056) | 3 (894, 930, 1005) |
| Bottom row | life, items and gun all different heights | all 75 px high |
| Gaps | different | 6 px everywhere |
| Left and right corner | not related | mirrors: 294 px wide blocks, 69 px tiles, clocks on top |
| Injector count | on its own small screen | same size and style as an item count, in the same corner |
| Fed clock | under its tile | above its tile, like the injector's |
| Life and cold | flat bars | two sight glasses with a liquid |

## The grid
- One slot is 69 px. One gap is 6 px. One step is 75 px. Every metal rim is 6 px.
- Every number divides by 3, so 720p, 1080p, 1440p and 4K all land on whole pixels.
- The left block, item bar and right block keep to their own edge on a wider or narrower screen.
- The open pack stands on the item bar. Its slots are in line with slots 1 to 5, and "by hand" with 6 to 0.
- The state list takes the place of the state tiles, with the same bottom line.
- The map's middle is 960, 501.

## How low reads
- The liquid falls from right to left. A mark cut in the glass stands at a quarter.
- Under the mark the liquid trembles and slowly glows brighter and darker. This is my idea, not shown moving, and not tested.
- Warmth: frost grows from the empty end up to the liquid. It never covers the liquid.
- Warmth at zero: frost climbs into the life tube too, because the cold now takes life.
- The plus is lit while life rises. The flame is lit while warmth rises.

## Pictures
1. `1_before_after.png`: before, after, and both with every top edge drawn over
2. `2_pack_map_climb.png`: pack, map, climbing, picking up
3. `3_life_and_warmth.png`: the two tubes, from well to frozen
4. `4_four_lights.png`: day, blizzard, fire, dark night
- `true_size_after.png`: the screen at true size

## For Art and the coders
`positions.json`: every piece with left, top, width, height, the corner it holds to, and when it shows. Every text with place, side and size. Boxes are the metal alone, without shadow or frost. Frost may stick out 6 px at top edges, nothing else.

## Checked by the script
- Only three top lines while playing. All gaps 6 px. No overlaps. Left and right mirror. It stops if one fails.
- At 16:10, 16:9 and 21:9 the blocks and the open pack stay apart (by the numbers, not drawn).
- Contrast in four lights: small text 5.7 or more (floor 4.5), white rounds 5.6, red rounds 3.1 (floor 3).

## Not checked
- Not seen in the game.

## Later the same night: Art's metal landed (bf9eea6a7, ee1b84309)
- The same check passes on it: small text 6.1 or more, white rounds 6.0, red rounds 3.1.
- Small feet and joints stand in the 6 px gaps, and the open panels have a 4 px lip. I keep them: they show what holds the pieces, and no line moves.
- The injector's feet show only with the gun block.
- The .psd files are on the grid now: `reports/ui/ui-psd-1`, v4.

## Checked against locks
ui-hud-1 (12-23): states over life, item bar at the bottom, gun far right, injector above it, no minimap, map on M only, climb line beside him, states without names while playing. All kept.

Made by `tools/ui-mockups/ui_grid_1.py`.

## 24 December: 30 places, and stamina B
- **The pack is 3 rows of 10**, in the same ten columns as the item bar. Its rows are the same three lines as the state list: 780, 855, 930.
- **"By hand" is one row above it**, with two things. A third thing needs one more row, 75 px higher.
- **The weight** stands at the right end of the pack title. Over 500 it turns red. The place is my proposal.
- **Stamina is the glass by his hands** (B, decided). `climb_line` is out of the table.
- **Warmth as a second tube is a change.** The approved rule of 14 December was ice over the red life bar. This page did not say so. **He approved the amber bar on 24 December.**
- **The one-line message** ("too heavy to jump") stands above the item bar: middle 960 / 964.5, size 24, at most 744 px wide.
  - That is the middle of the state row and of the injector. Coder 6 has it at 956, so it moves down 8.5 px.
  - With the pack open that place is covered. Then the line stands one row above the pack: middle 960 / 574.5.
  - It has no metal behind it. On snow the white alone is too weak (1.8 to 2.3, the floor is 4.5), so **the dark edge around the letters must stay.**
- Contrast on Art's metal: every word and small number is 5.3 or more.
- Sheet: `5_pack_30_places.png`. Table: `positions.json`, now written by `tools/ui-mockups/ui_pack_30.py`. Do not run `ui_grid_1.py` alone: it writes the old pack.
- Sheets 1 to 4 still show the old pack and plain metal.
- Picture: `6_message_place.png`, from the top: white day, blizzard, dark, climbing, pack open. Old stills, the line is drawn in.
