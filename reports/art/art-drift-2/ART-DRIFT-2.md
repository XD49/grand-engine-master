# ART-DRIFT-2: one level low bank outside, fallen lining inside the hull

These are for the closed gap cells round the crash. They replace the row of ART-DRIFT-1, which rose and fell by 0.6 m. Models: `ArtSource/Props/SnowDrifts/v02_low/`. All pictures are Blender, not the game. The 20:00 light is my own.

**Do not use the `LOW_` banks of this page for the closed gaps.** They are 2.1 to 2.8 m deep and the gaps are under about 1 m, so they come out behind thin walls. Use ART-DRIFT-3 (`reports/art/art-drift-3/ART-DRIFT-3.md`). The lining for inside the hull stays as it is.

## Weak points first
1. Nothing was tried in Unity.
2. **The short single bank still looks like a small mound from the front.** It is 2.4 m long and 0.8 m high. Many gaps are only one or two cells, so it will be used often.
3. **The bank stops nobody by itself.** The joining pieces have a steep side of about 52 degrees and a long side of about 30. The single banks are steeper: `LOW_Alone_A` is 40 degrees in the middle and 67 at the steepest, `LOW_Alone_B` 61 at the steepest. Keep the boxes. He then stops about at the crest.
4. The top of the game's box is 1.3 m over the ground and the bank is 0.8 m, so about 0.5 m of box is unseen. A shot over the bank may hit it. I did not check that.
5. **The torn tops of the lining are quite pointed**, and it is made of thin sheets.
6. The lining has no frost on it.
7. The large lining has 708 triangles.
8. The lining's collider must be the boxes, not the mesh. Its open corners could hold him.
9. **The short bank is much longer than its gap.** 1 to 3 cells are 0.25 to 0.75 m and the bank is 2.4 m. Its ends go into what stands beside the gap, so snow may show inside the hull. I have not looked at that. My picture shows a gap of 1.3 m.
10. I kept snow heaps out of the hull because of the Lead's rule. If a low snow piece was wanted under the steel after all, it is not here.

## Outside: the low bank
Left end, 4 m, 2 m, 1 m, right end. The crest stays between 0.75 and 0.85 m in the joining pieces.

![row](1_row.jpg)

The short single bank in a gap 1.3 m wide:

![alone](2_alone.jpg)

**It has snow on both sides.** The pieces of ART-DRIFT-1 had a flat back and needed a wall. A closed gap lies between two things and is seen from both sides.

## Inside: fallen lining
Large, medium and small, in a test room. On seed 1, 12 closed cells under the steel are walls he cannot see. These pieces give them a picture.

![lining](3_lining.jpg)

## The pieces
| Name | Use | Long | Deep | High | Triangles |
|---|---|---|---|---|---|
| LOW_Alone_A | 1 to 3 cells | 2.4 m | 2.1 m | 0.83 m | 94 |
| LOW_Alone_B | 4 to 6 cells | 3.2 m | 2.8 m | 0.76 m | 106 |
| LOW_Join_1, _2, _4 | joins | 1, 2, 4 m | 2.5 to 2.8 m | 0.82 to 0.85 m | 60, 84, 120 |
| LOW_End_Left, LOW_End_Right | close a row | 1.7 m | 2.5 m | 0.8 m | 83 each |
| WRECK_Lining_S | 1 or 2 cells | 0.7 m | 0.4 m | 1.35 m | 296 |
| WRECK_Lining_M | 3 to 5 cells | 1.4 m | 0.7 m | 1.48 m | 498 |
| WRECK_Lining_L | 6 to 8 cells | 2.0 m | 0.9 m | 1.54 m | 708 |

## For Coder 3
1. `SnowLow_v02.fbx` holds the banks and `WreckLining_v02.fbx` the lining. All stand on the same zero point. Take them by name.
2. Your hook `DriftArt` gives the runs (`PlugRuns`) and the cells in the hull (`HullPlugCells`). The Checker found that `HullPlugCells` is filled only after `DriftArt` returns, so that must be fixed first. Put one bank along each run and one lining on each group of touching cells in the hull.
3. **The zero point is the middle of the closed cells, on the ground.** The length runs along x. In Blender the long side of a bank is -y; I did not check the direction after a Unity import. Turn the long side to where he comes from.
4. Banks: the ground's own snow material. Keep both UV sets. Lay each corner on the ground, as you do with the `BERM_` parts. Do not weld corners.
5. Lining: material slot `HullSteel`. Put the hull's own steel on it. One picture tile covers 2 m, so 128 pixels give 64 a metre.
6. The lining's foot goes 10 cm under the floor. Stand it upright on the snow or tilt it with the hull; both work.
7. For cells in an L shape use two small pieces.
8. Leave the collision as it is, so your gap checks stay true.

## Checked, by reading the files back (`check.py`)
- All 16 ways to join two banks: no gap, and the shading differs by at most 0.8 degrees.
- No bank face is at risk of rock by the shader's rule, also with the rock starting 10 degrees earlier.

Rebuild: `low.py`. Pictures: `render.py`.
