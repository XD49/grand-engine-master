# ART-MAST-1: a broken mast to mark the nearest hand way

**A proposal. The director picks.** Two looks, each about 10 m over the snow, each with an empty lamp housing for one small light.

- **Look A:** a plated ship's mast. It leans, it is kinked, its head is torn open. One arm holds, one has snapped.
- **Look B:** a lattice radio mast, bent over at the top. Half its skin is gone and a broken dish still hangs on it.

![sheet](ART-MAST-1_sheet.png)

## Cons first

1. **From the crash it is small.** At 300 m it is 22 to 24 pixels tall on a 1080 screen. A player who looks along the cliff's top can find it. It will not call him.
2. **At 400 m it is close to the limit.** It is 17 to 18 pixels tall there, and paler.
3. **My stills have only sky behind the mast. The real land can stand behind it.** On seed 2 the land behind covers the sky for the lowest 8.5 m at 346 m, and it would take about 18 m to stand clear at 405 m (LD-FAR-1). The Level Designer now marks another way on seed 3, where 6 m of the 10 m show (LD-MARK-1).
4. **At night the mast itself cannot be seen at all, not even from 50 m.** Only the lamp shows.
5. **The night picture needs a glow that fog does not swallow.** Normal light is gone after about 55 m. The Coder already has such a glow for the old far light. I copied its shape and guessed its size and strength.
6. **The mast's own steel cuts a little out of the glow.** Look B at 300 m, look A at 50 m. The Coder should draw the glow a little nearer the camera.
7. **There may be two lights that say "come here".** The old far light on a pole does the same job. One of them should go, or they should differ.
8. **Look A can still look like a signpost.** My first version looked like a grave cross from far, so I set its arms at different heights.
9. **Look B can look like a guard tower.** Look B also costs more, 772 triangles against 298.
10. **I did not test whether he can climb or stand on it.** The solid shape is two plain blocks. The stay cables have no solid shape.

## My pick

Look B. It is a little darker and taller from the crash, its lamp sits at the highest point, and a radio mast with a dish says "crash" more than a post does. Look A has the simpler outline and is cheaper.

## Measured in the 300 m still

Compared with the same still without a mast. Grey steps are out of 255.

| | Look A | Look B |
|---|---|---|
| Height on a 1080 screen, 300 m | 22 pixels | 24 pixels |
| Darker than the sky, average, 300 m | 13 steps | 15 steps |
| Height, 400 m | 17 pixels | 18 pixels |
| Darker than the sky, average, 400 m | 10 steps | 12 steps |
| Lamp glow at night, 300 m | 19 pixels wide | 19 pixels wide |
| Triangles, steel | 298 | 772 |
| Triangles, snow foot | 96 | 96 |

The Level Designer takes about 7 grey steps as the least he can make out on a big shape. A mast is thin, so it needs more.

## Where it stands

- On the cliff's top, about 8 m to the right of the notch's middle and about 6 m behind the edge. It never stands in the notch.
- It goes about 1.4 m under the snow. Its zero point is on the snow.
- The test has the cliff's foot 25 m over the crash, as on the Level Designer's map. It uses the crash world's own fog, thinner with height.

## How it is made

- No new pictures. It uses our trim steel and plate pictures at 64 pixels a metre, made darker by the material (colour times 0.6) to sit with the crash metal.
- The snow foot uses the game's own snow material.
- `LIGHT_` in each file is an empty point in the lamp's cage. The light goes there.

## Not verified

- Nothing was tried in the game. The game's edge smoothing may treat a thin shape differently from Blender.
- Nothing was measured on real seeds. This is one test wall.
- The far version and three ways to make it show better by day are in ART-MAST-2.
- The script that counted the pixels for this page is not in the folder. `CrashMast/v02/count_mast.py` does it again: for look B it gives the same heights, 24 and 18 pixels, and 16 grey steps where this page says 15.

Files: `ArtSource/Props/CrashMast/v01/` (`fbx/Crash_Mast_A.fbx`, `Crash_Mast_B.fbx`; scripts `mast.py`, `render_mast.py`, `sheet_mast.py`). Full size stills are beside this page.
