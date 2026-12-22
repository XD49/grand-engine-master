# LD-ROCK-1 climbing rocks v01 (Level Designer, 22 Dec 2026)

These are three grey-box rocks for the traverse playground. Coder 5 places them. Nothing has been put into Unity.

## Files
- `Rock_Waist.fbx`, `Rock_Mid.fbx`, `Rock_Tall.fbx`: one mesh in each file, no textures.
- `Rocks_v01.blend`: the Blender scene with all three rocks.
- `Rock_*_still.png`: one still per rock, with a 1.8 m figure and a 1 m grid.
- `Rocks_v01_profiles.png`: flat front views of the three rocks side by side, plus a side view of Rock_Tall.
- `rocks.json`: the measured size, angles, triangle count and closed-mesh check for each rock.
- Scripts, to rebuild everything:
  - `tools/blender/make_ld_rocks_v01.py`
  - `tools/level/ld_rocks_v01_sheet.py`

## Cons first
1. **The tops are too rough for a clean "stand here".** All three tops have small bumps of 2-4 cm. That makes them rough under foot. Measured area of the top under 30 degrees:
   - Rock_Waist: 0.7 m²
   - Rock_Mid: 0.9 m²
   - Rock_Tall: 1.9 m²

   If the character's slope limit is 30 degrees, the small rocks have little room to stand. My guess is that a limit of 45 degrees is more likely, which leaves enough.
2. **The rocks are 5-15% taller than asked.** This comes from the tilt plus the bumps:
   - Rock_Waist: the high edge is 1.10 m, the low edge 0.7 m, and the middle about 0.9 m.
   - Rock_Mid: the crest peaks at 1.68 m.
   - Rock_Tall: it is 2.92 m high, inside the asked 2.5-3 m.
3. **Rock_Tall is 3.9 m deep.** The 45 degree back slope needs that run to reach 2.9 m. Its footprint is 3 m wide but almost 4 m long.
4. **The sides lean in by 70-78 degrees.** Only the front face is near-vertical (87-88 degrees). A wall-climb check that needs more than 80 degrees will only work on the front.
5. **The mesh is a bent cube.** Each rock is a cube cut into 6 x 6 squares per side and bent into shape, so the rock has no real ledges or overhangs. Hand holds come only from the height changes along the crest.
6. **The figure is only a cylinder.** It stands in for a 1.8 m person, not our player body.

## The rocks
The front of each rock is the near-vertical face. It points to -Y in Blender, which is -Z in Unity.

| Rock | Size (high x wide x deep) | Tris | Faces | Top |
|---|---|---|---|---|
| Rock_Waist | 1.10 x 1.55 x 1.25 m | 432 | All sides 75-78 degrees | Tilts 15 degrees, high edge on the +X side; standable |
| Rock_Mid | 1.68 x 2.04 x 1.74 m | 432 | Front 87 degrees; sides 70-74 degrees; back 71 degrees | The crest at the front edge rises and falls between 1.4 and 1.68 m, so hands sit at different heights. Behind it the top falls 20 degrees towards the back |
| Rock_Tall | 2.92 x 3.05 x 3.94 m | 432 | Front 88 degrees; back slope 45 degrees (hands on the ground); sides 74-78 degrees | The crest has bumps. The left half of the top is about 8 degrees (standable); the right half is about 42 degrees (too steep) |

## Shared settings
- Every mesh is closed: every edge is shared by exactly two faces, and there are no inside faces. The Blender script checks this.
- The pivot is the centre of the footprint, on the ground.
- Blender +Z is up. The FBX uses axis_up Y and FBX_SCALE_ALL, so the Unity scale is 1.
- Every rock is 432 triangles, under the 600 budget.
