# ART-MM-3: wood and stone walls beside the steel one

## Update 12-24: both walls complete, at 64 px per metre

Sheets: `ART-MM-3_5_Wood_Wall_Complete.png` and `ART-MM-3_6_Stone_Wall_Complete.png`, cons at the top of each.

- **No new model or texture in this update.** The pieces were delivered in ART-MM-4 (`5e6a2fc08`). These two pages show them per wall, with the cons on the page.
- Not in Unity yet.
- Wood has its own round log column with rope, a top rail and slanted braces.
- Stone has its own block column and a row of cap stones on top. It has no slanted brace; that is my choice, because a dry stone wall has none.
- How to place the pieces: `reports/art/art-mm-4/ART-MM-4.md`, "For the coder". Use the `Grid` textures there, not the 80 px ones below.

Everything below is the first delivery, at 80 px per metre.

Sheets: `ART-MM-3_1_Wood_Stone_Steel.png` (all three side by side), `_2_Wood.png`, `_3_Stone.png`, `_4_Game_Day_Estimate.png`.

## Cons and gaps
- **By day in the game, all three walls will still look dark.** Today's light puts dry wood at about 42 of 255, stone at 36 and steel at 42, while the snow is about 178. This is the same light problem as in ART-MM-2. With twice the light on upright faces they reach about 61, 53 and 61.
- **In thick fog, dry stone and dry steel look nearly the same at 10 m.** Only the outline and the frost tell them apart. The stone wall needs a rougher top edge as a model, not only a picture.
- **The wood wall is flat, like the game's wall today.** The top is one straight line, so it can read as a plank fence. Sticks of uneven height, as a model, would help more than any texture.
- **"Fresh-split" is held back.** The split faces are dry grey-brown, not bright new wood, to keep to the washed-out look. By day they are only a little paler than the bark.
- **The frost sits only in the grooves.** On the bark it looks slightly like peeling patches when you stand close.
- **The stone wall's outline is still a flat box.** A few uneven top blocks as a model would make it read as stacked stone from far away.
- The block pattern repeats every 1.6 m. The wall rule softens this, but on a long wall you can find the same long block with drill marks again.
- The joints are painted and bumped, not real gaps, so at the wall's end and top the edge stays straight.
- The two loose blocks in the pictures are stand-ins with stretched sides. The mined block needs its own small model.
- The bark is one tile that goes once round a log, so two columns side by side look the same unless they are turned.
- The big renders are Blender. The day page is an estimate from the coder's stills, without bumps. Nothing was tested in Unity.
- The renders use the wall rule's colour part only. The roughness part, and the ledge snow on steel, are not in the side-by-side page.

## What was made (all 128 px, one tile = 1.6 x 1.6 m, 80 px per metre)
| Name | What it is | Average colour dry | Frosted |
|---|---|---|---|
| `WoodStick` | Eight split faces side by side, grain upright, light soot | 127, 118, 108 | 136, 130, 123 |
| `WoodBark` | Bark plates with cracks, soot on one side | 97, 90, 84 | 117, 113, 110 |
| `WoodEnd` | Nine cut log ends, rings, drying cracks, a bark rim | 102, 93, 85 | 130, 127, 123 |
| `StoneBlock` | Mined, rough-cut blocks in level rows, dry-stacked | 106, 104, 102 | 115, 114, 113 |
| `StoneColumn` | Two column or corner faces of larger blocks | 106, 104, 101 | 114, 113, 112 |
| `StoneWall` | Rough field stones, now only for ruins | 102, 100, 97 | 116, 116, 116 |

- For comparison, the steel plate is 113, 116, 120. Wood is warm, stone is neutral, steel is slightly blue.
- Light/dark spread is 17 to 28 in the dry pictures and 18 to 24 in the frosted ones. The log ends are the strongest at 28, and that picture includes the dark filler between the discs. The steel plate is 15 to 17.

## Stone: the middle tier, mined and built by the player
- **It is matched to the rock colour of the terrain in the game**, `rockColour` in `LoopTerrainSettings` (0.40, 0.39, 0.38), which is 102, 99, 97. The blocks are 106, 104, 102.
- They are a touch paler on purpose, because a freshly broken face is paler than weathered rock.
- The terrain rock has a colour but no texture, so only the colour could be matched. The stone page shows a lump of that exact colour beside the wall.
- The maze boulders (0.45, 0.445, 0.44) are slightly paler than the wall. If those can be mined too, they are close enough.
- **Some blocks keep half-round drill marks along the top,** from splitting them off the rock. This is what says "mined" and not "found".
- Blocks are 0.2 to 0.4 m high and mostly 0.25 to 0.65 m long.
- Dry: dark open joints, no mortar. Frosted: snow and ice packed into about half of the joints. When every joint was filled it looked like white mortar, so I took it back.
- **Rows are 0.4, 0.3, 0.3, 0.4 and 0.2 m high from the ground.** A joint therefore falls on the 1, 2 and 3 m wall levels, so a block is never cut there. At 4 m it would be.

## For the coder
Files: `ArtSource/Materials/MaterialMakerTrial/v3_wallkinds/128/<name>_<Dry or Frosted>_<colour, metal, rough, normal, snowtop>.png`. Normal maps are OpenGL style. `_rough` is roughness, so smoothness = 1 - roughness. Metal is 0 everywhere.

- **Stick wall:** u = metres along / 1.3333, v = metres up / 1.6. This gives six sticks per metre, which matches six sticks per wall cell. Each stick is 16.7 cm wide.
- For every 1 m level, add 0.375 to u and 0.31 to v. Then the rows do not line up, and each row reads as its own 1 m sticks.
- **One loose stick:** use one eighth of the picture's width, u from k/8 + 0.012 to k/8 + 0.113, k = 0 to 7. Length in metres / 1.6 goes on v.
- **Floor or roof:** the same picture. Turn it a quarter if the sticks should run the other way.
- **Log side:** once round = one tile for a 0.5 m thick log. Length in metres / 1.6 goes on v. For a 0.4 m log, use the nearest half tile so the seam closes, or accept slightly finer bark.
- **Log column:** needs a round model with about 10 sides. The game's square post would show bark on flat faces.
- **Log end:** pick a disc, column i and row j from 0 to 2. Its middle is ((i + 0.5)/3, (j + 0.5)/3), and its radius is 0.149. Shrink the same disc for thinner logs.
- **Stone wall, `StoneBlock`:** u = metres along / 1.6, v = metres up from the ground / 1.6. Do not restart v at each wall level.
- **Stone column or corner, `StoneColumn`:** u = (0.4 + 0.8 x face + x) / 1.6, v = metres up from the ground / 1.6. Here x is metres from the middle of the face, and face is 0 or 1. Use 0 and 1 on neighbouring sides.
- The rows of the column and the wall are the same height, so they run on round the corner.
- The column works for any width up to about 0.7 m. In the pictures the wall is 0.5 m thick and the column 0.65 m, which is my suggestion for "thicker than wood". It also fits the game's 0.5 m post.
- **Wall rule:** the same as steel for colour, x (0.78 + 0.44 x macro red), with the same `IndustrialWall_macro` picture at 7.3 m.
- **Snow on top faces:** the ART-MM-2 rule, using each material's own `_snowtop`. My frosted renders simply have a plain snow top.
- `StoneWall_Frosted_snowledge` belongs to the ruins stone. It is not used or tested yet.

## Other change
- `v2_frontier/relight_unity.py` now reads its reference plate from the coder's commit c4c982b62. It read the live file before, which now holds the newer plate, so its numbers came out wrong. The ART-MM-2 numbers are not affected.

## Scripts, in `v3_wallkinds/`
- `make_wallkinds.py` writes the graphs, `export_wallkinds.py` exports 128 and 512 px (512 only to compare).
- `render_kinds.py`, `relight_kinds.py` and `sheet_kinds.py` make the pictures and pages.
