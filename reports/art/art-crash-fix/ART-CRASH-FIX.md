# ART-CRASH-FIX: the crash hulls face outward again

Sheet: `ART-CRASH-FIX_sheet.png`. New file: `ArtSource/Levels/CrashSite/v02b_faces/CrashSite_v02.fbx`.

## Cons and gaps
1. Not seen in Unity. The pictures are Blender (Eevee) with back faces hidden, as Unity hides them.
2. **I turned more than the three hulls.** The 16 snow banks beside the trail had the same fault, so I turned them too. They will look fuller.
3. The look changes a little: the outer skin, the thick torn edge and the hull floor now show.
4. The hull floor may show in patches through the snow. The game sinks the hulls 25 cm and the floor is 18 cm up, so on average it lies 7 cm under the snow.
5. It is still the grey box. No detail was added.
6. A corner of the nose hull's inner wall sticks out through its roof. That was there before. I left it.

## What was wrong
- The hulls are double shells, 18 cm thick. Every face pointed the wrong way.
- So the game drew the far skin of each wall and left out the near one.
- The first builder script lists the corners of those shapes in the wrong order.

## What I checked
- Old and new file have the same 132 objects, names, places, shapes and material names.
- Inside-out parts: 19 before, 0 after.

## For the coder
1. Replace `GrandEngine/Assets/_Survival/CrashWatch/Resources/CrashWatch/CrashSite_v02.fbx` with the new file. The name is the same.
2. Keep the old `.meta` file, so the import settings stay.
3. No code change is needed. `BothSides()` in `CrashWatchRig.cs` can stay. It is for rays and shelter, not for drawing.
4. Look at: each hull from outside, the floor inside each hull, and the snow banks.
5. Run the hull shelter check again. The colliders use the same mesh.
6. Test the snow banks too, not only their look. A bank he can stand on gets its collider from this mesh (`CrashWatchRig.cs` line 299 on `survival/one-1`), and it is not made two-sided like the hulls. Walk on them, shoot at them and climb them.
7. Run the playground yard's checks again. `PlaygroundYard.cs` line 81 loads the same model.

## For the Level Designer
`tools/blender/make_ld_crashsite_v02.py` still has the fault, in `fuselage()` and `ridge()`. I did not change the script. If it is run again, run `flip_faces.py` after it.

Rebuild: `flip_faces.py`. Check: `compare.py`. Pictures: `render_hulls.py`, `sheet_hulls.py`.
