# ART-MM-3: wood and stone walls beside the steel one

Sheets: `ART-MM-3_1_Wood_Stone_Steel.png` (all three side by side), `_2_Wood.png`, `_3_Stone.png`, `_4_Game_Day_Estimate.png`.

## Cons and gaps
- **By day in the game, all three walls will still look dark.** Today's light puts dry wood at about 42 of 255, stone at 35 and steel at 42, while the snow is about 178. This is the same light problem as in ART-MM-2. With twice the light on upright faces they reach about 61, 51 and 61.
- **In thick fog, dry stone and dry steel look nearly the same at 10 m.** Only the outline and the frost tell them apart. The stone wall needs a rougher top edge as a model, not only a picture.
- **The wood wall is flat, like the game's wall today.** The top is one straight line, so it can read as a plank fence. Sticks of uneven height, as a model, would help more than any texture.
- **"Fresh-split" is held back.** The split faces are dry grey-brown, not bright new wood, to keep to the washed-out look. By day they are only a little paler than the bark.
- **The frost sits only in the grooves.** On the bark it looks slightly like peeling patches when you stand close.
- The stone is outline level only. From some angles its joints still look a bit like garden paving, and I have not tried to finish it.
- The bark is one tile that goes once round a log, so two columns side by side look the same unless they are turned.
- The big renders are Blender. The day page is an estimate from the coder's stills, without bumps. Nothing was tested in Unity.
- The renders use the wall rule's colour part only. The roughness part, and the ledge snow on steel, are not in the side-by-side page.

## What was made (all 128 px, one tile = 1.6 x 1.6 m, 80 px per metre)
| Name | What it is | Average colour dry | Frosted |
|---|---|---|---|
| `WoodStick` | Eight split faces side by side, grain upright, light soot | 127, 118, 108 | 136, 130, 123 |
| `WoodBark` | Bark plates with cracks, soot on one side | 97, 90, 84 | 117, 113, 110 |
| `WoodEnd` | Nine cut log ends, rings, drying cracks, a bark rim | 102, 93, 85 | 130, 127, 123 |
| `StoneWall` | Rough field stones about 0.3 x 0.2 m, laid in rows | 102, 100, 97 | 116, 116, 116 |

- For comparison, the steel plate is 113, 116, 120. Wood is warm, stone is neutral, steel is slightly blue.
- Light/dark spread is 17 to 28 in the dry pictures and 18 to 24 in the frosted ones. The log ends are the strongest at 28, and that picture includes the dark filler between the discs. The steel plate is 15 to 17.
- **The stone is matched to the terrain rock colour in `LoopTerrainSettings` (0.40, 0.39, 0.38), which is 102, 99, 97.** It is slightly darker than the maze boulders (0.45, 0.445, 0.44).
- The river cobbles have no texture to match, only a plain dark grey. The wall is paler than they look in the stills. If the wall is built from cobbles, one of the two should move.

## For the coder
Files: `ArtSource/Materials/MaterialMakerTrial/v3_wallkinds/128/<name>_<Dry or Frosted>_<colour, metal, rough, normal, snowtop>.png`. Normal maps are OpenGL style. `_rough` is roughness, so smoothness = 1 - roughness. Metal is 0 everywhere.

- **Stick wall:** u = metres along / 1.3333, v = metres up / 1.6. This gives six sticks per metre, which matches six sticks per wall cell. Each stick is 16.7 cm wide.
- For every 1 m level, add 0.375 to u and 0.31 to v. Then the rows do not line up, and each row reads as its own 1 m sticks.
- **One loose stick:** use one eighth of the picture's width, u from k/8 + 0.012 to k/8 + 0.113, k = 0 to 7. Length in metres / 1.6 goes on v.
- **Floor or roof:** the same picture. Turn it a quarter if the sticks should run the other way.
- **Log side:** once round = one tile for a 0.5 m thick log. Length in metres / 1.6 goes on v. For a 0.4 m log, use the nearest half tile so the seam closes, or accept slightly finer bark.
- **Log column:** needs a round model with about 10 sides. The game's square post would show bark on flat faces.
- **Log end:** pick a disc, column i and row j from 0 to 2. Its middle is ((i + 0.5)/3, (j + 0.5)/3), and its radius is 0.149. Shrink the same disc for thinner logs.
- **Stone wall:** u = metres along / 1.6, v = metres up / 1.6. For columns, add 0.41 to u and 0.37 to v. I drew the wall 0.5 m thick and the column 0.65 m.
- **Wall rule:** the same as steel for colour, x (0.78 + 0.44 x macro red), with the same `IndustrialWall_macro` picture at 7.3 m.
- **Snow on top faces:** the ART-MM-2 rule, using each material's own `_snowtop`. My frosted renders simply have a plain snow top.
- `StoneWall_Frosted_snowledge` is exported but not used or tested yet.

## Other change
- `v2_frontier/relight_unity.py` now reads its reference plate from the coder's commit c4c982b62. It read the live file before, which now holds the newer plate, so its numbers came out wrong. The ART-MM-2 numbers are not affected.

## Scripts, in `v3_wallkinds/`
- `make_wallkinds.py` writes the graphs, `export_wallkinds.py` exports 128 and 512 px (512 only to compare).
- `render_kinds.py`, `relight_kinds.py` and `sheet_kinds.py` make the pictures and pages.
