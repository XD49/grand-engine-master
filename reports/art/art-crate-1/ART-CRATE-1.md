# ART-CRATE-1: the supply crate is closed

Sheet: `ART-CRATE-1_sheet.png`. Model: `ArtSource/Props/Pickups/SupplyCrate/v02_closed/SupplyCrateA_v02.fbx`.

## Changes to the crate
- A 3 cm base board now closes the bottom.
- The lower edge was dented. It is now straight.
- The backs of the two carrying handles are closed.
- Everything else, and the texture file, is the same.

## Cons and gaps
1. Not seen in Unity. I checked it in Blender with back faces hidden, as Unity hides them.
2. **The new model alone does not finish the test scene.** The crate there will still have no texture (see below).
3. The texture stays at 73 px per metre, below the 128 rule for small props.
4. The base board borrows the back wall's texture, so its underside shows the same bands as the back.
5. 895 triangles, 846 before.
6. A few single pixels still show between small metal parts: 141 pixels over 56 views. Before it was 935,751.

## Why it looked hollow
- The model never had a bottom. Lying down, nobody sees that.
- The light test stands it on its end, so the open bottom faced the camera.
- The test sets the crate's turn to (0, 25, 0). That wipes the turn the old file needed to lie flat (`WatchBeamTools.cs` line 158).

## For the coder
- Replace the file `SupplyCrateA.fbx` with `SupplyCrateA_v02.fbx`. Keep the old texture.
- The axis turn is now inside the mesh, so (0, 25, 0) should leave it lying flat. Not tried in Unity.
- The crate is now one object named `SupplyCrateA`. The old file had an empty parent and a child `SupplyCrateA_Body`.
- In the stills the crate is plain grey. Put `SupplyCrateA_atlas.png` on its material.
- The test makes the crate 0.9 m high. Lying flat it is 0.8 m, so it will be about 1.8 m long.

## Found while checking other models
- The crash site's three grey hulls (`CrashSite_v02.fbx`: HULL_Nose, HULL_Mid, HULL_Tail) are inside out in the file. The game may show their far inner walls. I did not change them; they are the Level Designer's.
- Bench, drill, field burner, scrap pile and ore rocks have open bottoms too. That is fine while they stand on the ground.
- Kindling and the wall pieces are fine.

Rebuild: `close_crate.py`, `render_crate.py`, `sheet_crate.py`. Hole pictures: `check_holes.py`.
