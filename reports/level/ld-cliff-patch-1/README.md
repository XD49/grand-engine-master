# LD-CLIFF-PATCH-1: a real piece of land for Art's rock (seed 2)

**Counted on the new round 8 km land, which is not in the game yet.** These places do not fit the land the game runs today (24 Dec). 

Faults first:

1. **The land has no ledges.** It is a smooth slope, at most 58 degrees in the patch, even at 0.5 m. The wide piece goes to 72. All walls, steps and ledges must come from Art's rock.
2. **All five finds lie on 47 to 55 degrees.** Our rule puts a find on the nearest ledge. So the rock needs a ledge within a few metres of each blue mark.
3. **This is the plain ground.** Drifted snow, trees and the game's rock colours are not in it.
4. **It was made outside Unity, by the game's own land code (Coder 3's copy) with the round 8 km world put in.** It has my crash place and agrees with my older 9.8 m numbers to about 1 m, 6 m at most, in the patch. The wide piece differs by up to 27 m in one place, 250 m east and 110 m south of the crash. The rest is the game's own small shapes. Nobody has compared it with the running game.

## How to load it

1. **Quick way:** in Blender, Scripting tab, open `load_patch.py`, press Run. It makes Patch (0.5 m), Wide (the land around it, 2 m), and a marker at every find, the small wreck and the crash. Tested in Blender 5.1. In a new file, delete Blender's own cube, lamp and camera.
2. **By hand:** `patch_height16.png` is 16-bit, 801 x 801 pixels, **0.5 m per pixel**, 400 x 400 m. Set the image to Non-Color.
3. **Height:** black = **45.903 m**, white = **182.629 m**, so the displace strength is **136.727** with midlevel 0, then lift the plane by 45.903.
4. **Directions:** north is the top of the picture. X = east, Y = north, Z = up, 1 unit = 1 m. The patch's south-west corner is 400 m east and 190 m south of the crash.
5. **Masks and finds:** `patch_steep42.png` is white where the ground is steeper than 42 degrees (18% of the patch). In the loaded mesh it is the attribute `steep42`. Find spots are in `patch.json`, `patch_xy` in metres from the south-west corner.

Around it: `wide_height16.png`, 801 x 801, 2 m per pixel, 1600 x 1600 m, black = 1.020 m, white = 295.988 m. Use it as the view behind the rock. A thin crack can show where the two meet.

## The finds

| Find | East, north in the patch | Height | Rock to climb | Slope there |
|---|---|---|---|---|
| 1 | 237, 92 | 118 m | 23 m | 51 |
| 2 | 335, 82 | 140 m | 9 m | 51 |
| 3 | 41, 327 | 89 m | 14 m | 47 |
| 4 | 110, 386 | 114 m | 12 m | 55 |
| 5 | 149, 376 | 95 m | 13 m | 49 |

One bar of stamina climbs about 13 m. So find 1 needs a ledge to rest on, and so does find 3 (13.8 m). Find 5 (13.1 m) is right at the limit.

![map](patch_map.png)
![in Blender](patch_in_blender.png)

Made again with `tools/level/ld_gen8/patch/` (`build.sh`, `patch_files.py`, `patch_map.py`).
