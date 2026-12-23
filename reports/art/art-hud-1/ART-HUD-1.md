# ART-HUD-1: the HUD as rendered 3D hardware

A try, not decided. Nothing is in Unity. No Tripo, nothing paid.

## Cons first
- **Screen area.** On the fight screen, full covers 7.2 % of the screen, the drawn one 6.0 %, light 5.8 %. Light is see-through in most of that: only 2.2 % is solid.
- **Full is bigger than the layout.** Slots, numbers and pictures sit in the same places inside each piece. The rims grow 3 to 15 px past the drawn ones. The injector and its clock now touch the gun block.
- **Eyes on the world.** Full has more small detail at the edges, so I expect it to pull the eye more than light. This is my judgement from stills. Nobody has played with it.
- **Numbers on snow.** Most numbers are a little weaker than on the drawn one. Light is weakest: key numbers 4.5 in the blizzard, countdown 4.7 on white day. The line for small text is 4.5. The red rounds are 4.1, as before, against a line of 3.
- **Ice has lost its meaning.** Until now ice was only on the life bar, where it means cold. You asked for frost on every upper edge, so now it is everywhere. Life bar ice has spikes and the rest does not, but that is a small difference.
- **Life bar is the same family, not the same picture.** Same box, slot, red and end bolts. The steel is darker and the ice is new. The small needles at the cold front are not made.
- **Item pictures look plainer now.** The grey-box rifle and the stand-ins sit in worn steel, so the gap shows.
- **Lighting is fixed.** The light always comes from the top left. A fire on the right will not light the metal. At night the sprites are only dimmed, as the UI Designer does.

## Two things to settle
- **Ten slots, not eight.** The job says 8. UI-FRAME-1 has 10 keys, and you said the layout does not move, so I made 10. Eight means a narrower strip and one more render.
- **Item bar on the bottom edge.** I followed the director's later word, so its lower rail sits on the screen edge. The other parts stay at their UI-FRAME-1 places. The drawn picture still shows the old gap.

## My pick
Full. It answers "cheap graphic" better: slots read as holes in one steel strip and the rounds sit behind glass. Light hides less, but its smoked sheets look flat again. If full feels heavy in play, keep full for the gun and item bar and use light for the state tiles.

## Look at
1. `1_drawn_against_rendered.png`: phone size, drawn, full and light.
2. `2_four_lights.png`: the four stills.
3. `3_pack_map_climb_prompt.png`: pack, map on M, climbing, picking up.
4. `4_reading_and_scaling.png`: number strength, stretching, other screens.
5. `true_size_drawn.png`, `true_size_full.png`, `true_size_light.png`: one screen at 100 %.

## For the UI Designer
- Files are in `ArtSource/UI/Hud3D/v01/png/`: 16 pieces in full and 14 in light, each also at `@2x`.
- `positions.md` and `positions.csv` give left and top for each file.
- Text, item pictures, state pictures, red, white fill and map glass are not in the sprites.
- A soft shadow is inside each sprite, so do not add another.
- Life ice is one strip. Show its left part, 358 px times cold.
- Empty slots are darkened in my screens by a black square, 26 % in full and 12 % in light. It is not in the sprite.

## Scaling
- Scale everything by screen height. The `@2x` file is exact for 2160p and scales down cleanly to 1440p, 1080p and 720p on the sheet.
- Prompt plate and hold bar: keep the ends and stretch the middle. At 1.6 times the dents and ice stretch a little and it still holds.
- Item bar, gun block, panels and map ring are fixed pictures. A new size means a new render, because bolts and dividers would smear.
- Wider screens: pin each group to its own edge. I have not tried 21:9.

## Cost of a new piece
- A new piece is a few lines of code in `pieces.py`, plus a render. All 30 rendered and exported in under 7 minutes on this PC.
- The PNGs are 7.6 MB in all, both sizes. Memory in the game has not been measured.

## How it is made
- Each piece is real relief: a mesh with chamfers, bolts, welds, dents, chipped paint and ice, 4 points per screen pixel.
- Colour and roughness come from our Material Maker steel, 512 texels over 320 screen px.
- Blender, Eevee with ray tracing, straight down. One sun and one soft light from the top left, the same for all.
- Pale areas are ice on edges that face up, rubbed corners, the glass mirroring a lamp, or the clamp on the slot in his hand.
- Order: `pieces.py`, `render_hud.py`, `finish.py`, `make_screens.py` (uses `compose.py`), `sheets.py`.
