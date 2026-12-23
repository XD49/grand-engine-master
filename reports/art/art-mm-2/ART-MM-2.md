# ART-MM-2: lighter plate by day, larger plates, a post of its own

Sheets: `ART-MM-2_1_Day.png`, `ART-MM-2_2_Night.png`, `ART-MM-2_3_Scale_Post.png`.

## Cons and gaps
- **The texture alone cannot reach mood picture 04 by day.** The wall goes from about 26 to about 44 of 255. The picture's steel, with some snow in the crop, is about 80 to 105.
- **The rest is the game's light.** In the coder's stills the wall's face gets so little light that even pure white paint would only reach about 107, while the snow is 178. In a real snow field the ground throws a lot of light back onto a wall.
- **My recommendation: about twice the daylight on upright faces** (sky and bounce light), daytime only. The wall would then be about 64, and about 78 with three times. I would not make the paint paler still: it would look chalky by the fire.
- This lighting change also lifts everything else that stands upright, so it needs its own look at trees, props and the body.
- **The day pictures are estimates, not Unity.** I used the coder's flat brown wall as a light meter and put the new colours into that light. It was matched to their real dry plate on average. Bumps are not in it.
- The night pictures are Blender, with the wall and camera rebuilt to the coder's numbers. The fire's strength is matched by eye.
- By the fire the new wall is lighter and more even than the first version, with less deep black. If that is too much, darken the material's tint in Unity first, before changing the texture.
- The dark chips in the top plate still repeat every 1.6 m. The wall rule softens this but does not hide it.
- The frosted post shows very little frost. Its snow will have to come from the snow-on-top rule.
- The plain `IndustrialSheet` pictures got the same new colours. I did not test them.

## 1. Day look: numbers changed
| Average colour, 0 to 255 | First version | New |
|---|---|---|
| Dry plate | 76, 76, 73 | 113, 116, 120 |
| Frosted plate | 81, 81, 80 | 114, 116, 120 |
| Dry plate, light/dark spread | 20 | 15 |
| Frosted plate, light/dark spread | 34 | 17 |
| How metallic, dry plate | 0.16 | 0.06 |
| Dry post | none | 91, 93, 96 |

- Less metallic matters because metal shows only reflections, and by day that made it darker.
- The grey is slightly blue. A stronger blue turned purple by the fire in my test, so I took it back.
- Stains, rust and seams are paler and closer to the paint.

## 2. Scale
- **The tile stays 1.6 x 1.6 m at 128 px, which is 80 px per metre.** That is our standard.
- Before: four plates per tile, each 0.7 to 0.9 m wide and 0.6 to 1.0 m high. Beside a 1.8 m body this looked like patchwork.
- Now: three plates per tile. One is 1.6 m wide and 1.0 m high, with two below it, 0.9 and 0.7 m wide and 0.6 m high.
- Bolts were 3.7 cm across and are now 4.6 cm, still 20 cm apart. At 80 px per metre a smaller bolt is under 3 px and disappears.
- The heavy upright strip is 11 cm wide and comes every 1.6 m. The heavy level bar is 8 cm and comes every 1.6 m, so on this wall it sits at the foot and at 1.6 m.

## 3. Post
- New material: `IndustrialPost_Dry` and `IndustrialPost_Frosted`.
- Two thick flanges with one row of 5 cm bolts each, and a sunk web between them. Nothing runs across it.
- It is about 20 % darker than the wall, with bare dark steel along the edges.
- **One 128 px picture holds three post faces side by side**, each made for a 0.5 m wide face, all with different wear. This keeps 80 px per metre and stops neighbouring posts looking the same.

## 4. Bumps
- The normal map's strength went from 0.9 to 1.7. Bolts, bars and strips are also taller.
- Dark paint around bolts and in hollows went from 75 % to 30 %, and in seams from 95 % to 70 %. Some must stay, because flat daylight shows no bumps.
- The fine grain bumps are halved, to calm the spotty shine the coder saw.

## For the coder
- **No file was renamed.** Plate and Sheet pictures have new content, so import them again.
- **New files:** `IndustrialPost_Dry_*` and `IndustrialPost_Frosted_*`, with colour, metal, rough, normal and snowtop.
- **Plate mapping:** u = metres along the wall / 1.6, v = metres up / 1.6.
- **Post mapping:** u = (0.2667 + 0.5333 x face + x) / 1.6, v = metres up / 1.6. Here x is metres from the middle of the post's face (-0.25 to 0.25), and face is 0, 1 or 2, chosen per post side.
- **The wall rule has one change since ART-MM-1c:** colour x (0.78 + 0.44 x macro red). It was 0.50 + 1.0. The old one would be too contrasty by day.
- Unchanged: roughness + 0.30 x macro green - 0.15.
- Unchanged: ledge snow = clamp((macro blue + 0.35 x ledge - 0.82) x 9) x ledge, snow colour 0.56, 0.60, 0.66 linear, frosted plate only.
- The ledge snow now sits only on the level bar, because the short ledge is gone.
- **Snow on top faces:** snow = clamp((0.55 x up + snowtop - 0.93) x 12), where up is 1 on a face that looks straight up. Multiply by your 0 to 1 weather amount. Same snow colour, roughness 0.95, metal 0.
- The normal map is OpenGL style, as before.
- `_rough` is roughness, so smoothness = 1 - roughness.

## Files
- `ArtSource/Materials/MaterialMakerTrial/v2_frontier/`: graphs, `128/`, `512/` (only to compare).
- New scripts there: `wall_maps.py` (the mapping and wall rule in plain code), `relight_unity.py`, `render_gamewall.py`, `sheet_gamewall.py`.
