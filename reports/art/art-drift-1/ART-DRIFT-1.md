# ART-DRIFT-1: snow drifts that bank against the wreck

Models: `ArtSource/Props/SnowDrifts/v01/`. All pictures are Blender, not the game. The 20:00 light is my own, not the game's.

## Weak points first
1. Nothing was tried in Unity.
2. **The small piece alone still looks like a mound.** 0.6 m high on 2 m of length leaves no room for a long shape. Use it only for a short gap, or use the joining pieces.
3. **They need room in front.** The long side reaches 1.5 to 3.1 m out from the wall. In a tight place it can cover a case, a fire or a path.
4. **The long side looks like a slope he can walk up.** It rises at about 33 degrees. The boxes that close the gaps today would stop him in the middle of it.
5. By day the front of a drift is nearly the same white as the ground. What shows is its crest against the dark steel.
6. The joined row still rises and falls a little. The same order twice in a row will be noticed.
7. A row is straight. At a corner, push two end pieces into each other.
8. The single pieces are a little longer than you asked: 2.0, 3.4 and 5.4 m. The ends need that to thin out. The joining pieces are 1.5, 3 and 5 m exactly.

## The pictures

![small](1_small.jpg)

![medium](2_medium.jpg)

![long](3_long.jpg)

End, medium, long, small, end:

![row](4_joined_row.jpg)

![crest](5_crest.jpg)

![inside](6_inside.jpg)

## The pieces
"Alone" = both ends sink into the ground. "Joins" = both ends are open and fit any other joining piece or an end piece.

| Name | Use | Long | Out from the wall | High | Triangles |
|---|---|---|---|---|---|
| DRIFT_S | alone | 2.0 m | 1.5 m | 0.6 m | 82 |
| DRIFT_M | alone | 3.4 m | 2.0 m | 0.85 m | 118 |
| DRIFT_L | alone | 5.4 m | 2.6 m | 1.15 m | 154 |
| DRIFT_S_Join | joins | 1.5 m | 1.9 m | 0.8 m | 72 |
| DRIFT_M_Join | joins | 3.0 m | 2.4 m | 1.05 m | 96 |
| DRIFT_L_Join | joins | 5.0 m | 3.1 m | 1.4 m | 120 |
| DRIFT_End_Left, DRIFT_End_Right | close a row | 2.2 m | 1.9 m | 0.8 m | 83 each |
| SNOW_Inside | on a hull floor | 3.6 m into the hull | 2.2 m wide | 0.2 m | 50 |

- The shape follows a real wind drift: a long side, a sharp crest, a short steep side toward the wall, no lumps.
- The drifts have no picture of their own, so the 64 pixels a metre rule does not apply to them. They take the ground's snow.
- **SNOW_Inside has its own small picture**, 256 x 128, 64 pixels a metre. The ground's snow cannot be dirty or show the steel through it.

## For Coder 3
1. Files: `SnowDrifts_v01.fbx` holds the eight drifts, all at the same zero point. Take them by name. `SnowInside_v01.fbx` goes with `SnowInside_256.png`.
2. The zero point is the middle of the flat back, at ground height. The back lies on the wall. The snow is all on one side of it: in Blender that is -y, with the length along x. I did not check the direction after a Unity import.
3. Left and right are as seen when you stand in front and look at the wall.
4. Lay each corner on the ground, as you do with the `BERM_` parts. Free edges go 15 cm under the ground.
5. Use the ground's own material and settings block. **Keep both UV sets.** Set 1 means full snow. Set 2 keeps the shader from painting steep snow as rock.
6. Do not weld corners. The crest has two corners in one place, and that keeps it sharp when Unity makes the normals again.
7. A drift can be mirrored (length x -1), so its tail points the other way. Turn the faces back if you build the mesh in code.
8. Collision is your choice. The drawn mesh is light enough to be the collider. With only your boxes, he stops in the middle of the slope.
9. SNOW_Inside: a normal lit material, cut-out at 0.5. Put its back on the wall under the hole. It lies 1.5 cm over the floor.

## Checked, by reading the files back (`check.py`)
- All 16 ways to join two pieces: no gap. The shading differs by at most 0.6 degrees, also on sloping ground.
- By the shader's rule for rock, as in ART-BANK-1, no drift face is at risk. That also holds with the rock starting 10 degrees earlier.
- The longest edge is 1.13 m. Your code cuts faces from 2 m, so it leaves these whole.

Rebuild: `inside_tex.py`, `drifts.py`, `check.py`, `render.py`, `sheet.py`.
