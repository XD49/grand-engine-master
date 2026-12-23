# ART-HUD-1, second round: salvaged metal, standing on the screen edges

A try, not decided. Nothing is in Unity. No Tripo, nothing paid. Use `ArtSource/UI/Hud3D/v02/`. `v01` is the first round, kept only to compare.

## Cons first
- **It still hides more than the drawn one.** On the fight screen full covers 6.6 %, the first round 7.2 %, drawn 6.0 %, light 5.6 % (only 2.2 % of that is solid).
- **It is busier.** More dirt and more edges can pull the eye. I judged this from stills. Nobody has played with it.
- **Sharper than the world.** We see the HUD up close, so its chips are crisp. The locker's are soft. They match in colour and wear, not in sharpness.
- **Small marks are hard to read at 1080p.** The stamped numbers on the item bar and gun block read as marks, not as text. They are clear at 4K.
- **Light carries little of the grime.** It is only thin rails over a smoked sheet, so there is little metal to be dirty.
- **Numbers on snow.** In full every number passes: lowest small text 5.0 against a line of 4.5, red rounds 3.9 against 3. In light the key number is 4.4 in the blizzard, just under the line.
- **Ice no longer means cold by itself.** It is on every top edge now. The life bar has icicles and the rest does not.
- **The light on it is fixed.** It comes from the top left. A fire will not light it. At night it is only dimmed.
- **The grey-box rifle and stand-in pictures look plainer** in this metal.

## What it is matched to
The crash field locker, `CF_Locker_Standing_Closed`, with the dark steel paint from `v03_frontier`. I took the paint, bare steel, rust and stencil colours from its texture, then rendered it in the HUD's light. Two things still differ: the HUD has more brown rust, and the locker has bigger bare patches.

## What is on the metal, and why
- **Fasteners:** hex bolts, slotted screws, socket caps, rivets, and holes where one is gone. Not evenly spaced.
- **Repairs:** weld beads, a patch on the "by hand" panel stamped REP 2, a top strap mended from four bits.
- **Stubs:** a cut cable on the item bar, a heating pipe on its right end, hoses into the gun block and injector.
- **Marks:** stamped serials worn half away, and the locker's stencil 07.
- **Knocks:** bent corners on most large pieces.
- **Chipped paint** starts at edges, bolts, scratches and knocks. A few bare patches inside plates have no single cause.
- **Rust** starts where paint is gone and runs down. **Oil** runs from some bolts. **Meltwater** runs below ice. **Soot** sits above the vents. **Hands** have polished the latch, the key and the map ring.
- **Glass:** frost creeps from the corners, with some fog and scratches. The map glass is the UI Designer's and is unchanged.
- Grime is held back where numbers and item pictures sit.

## On the edges
| Part | Now stands on |
|---|---|
| Item bar | bottom. No lower rim, the slots end on the edge |
| Gun block | right and bottom |
| Injector and its clock | right, standing on the gun block |
| Life bar | left and bottom |
| State row | left only |
| State list, pack open | left |

Not possible, or not done:
- **State row to the bottom:** the life bar and the food clock are under it.
- **Healing plus:** it is on the bottom edge, beside the bar, so not in the corner.
- **Life bar's lower icicles** are off the screen. Only the crust shows there.
- **Pack, "by hand", map, prompt, climb line** are mid-screen, so they stay. The gap between pack and item bar is bigger now.
- **Not tried:** 21:9 screens, and TVs that crop the picture edge.

## My pick
Full. The grime and the match to the locker need real metal to sit on. If it feels heavy in play, use light for the state tiles only.

## Still open
- Full or light?
- Ten slots or eight? I made 10, because UI-FRAME-1 has 10 and the layout does not move. Eight means one more render.

## Look at
1. `1_beside_the_locker.png`
2. `2_every_piece_100.png`: every piece at 100 %, then larger.
3. `3_on_the_edges.png`: drawn, first round, now.
4. `4_four_lights.png`
5. `5_pack_map_climb_prompt.png`
6. `6_reading_and_scaling.png`
7. `true_size_drawn.png`, `true_size_full.png`, `true_size_light.png`: one whole screen at 100 %.

## For the UI Designer
- `ArtSource/UI/Hud3D/v02/png/`: 18 pieces in full, 16 in light, each also at `@2x`. 8 MB in all.
- `positions.md` and `positions.csv` give left and top for each file. Edge pieces run past the screen: let the screen cut them.
- The state tile now has three versions, a, b, c, so a row does not repeat the same bolts.
- Text, item pictures, state pictures, red, white fill and map glass are not in the sprites. A soft shadow is.
- Life ice is one strip. Show its left part, 358 px times cold.
- My screens darken empty slots with a black square, 26 % in full and 12 % in light. It is not in the sprite.
- Scale by screen height. Only the prompt plate and hold bar stretch, in the middle. Any other new size is a new render.

## How to build
In `v02`: `bash build.sh <scratch folder>` models, renders, exports and composes, about 6 minutes. Then `render_prop.py` for the locker and `sheets.py` for the sheets. `sheets.py` also needs the first-round screen, `V1_day.png`, in the scratch folder.
