# ART-CLIFF-4: the cliff kit, ready for the game

Page: `ART-CLIFF-4_sheet.png`. For the board: `cliff_A_day_70deg.png`, `cliff_B_day_70deg.png`, `cliff_night_70deg.png`.
**Take everything from one folder: `ArtSource/Props/CliffKit/v08_game/`.** `fbx/` holds 44 pieces and `tex/` holds 7 pictures. I wrote nothing into Unity.

**Changed by ART-CLIFF-9 on 24 Dec:** the six `Cliff_Steep_In_Row` and `Cliff_Steep_Out_Row` files are new. Only their solid shapes changed. See `reports/art/art-cliff-9/`.

**Changed by ART-CLIFF-8 on 24 Dec:** the two `Cliff_Snow_Cap_Hand_` files are new again. No bare strip shows behind the notch.

**Changed by ART-CLIFF-1f on 24 Dec:** the notch is twice as deep and both ways end at about 20 m. Take all six new `Cliff_Hand_` files, the two `Cliff_Snow_Cap_Hand_` files, and the `CliffNotch_` pictures. The `CliffRest_A` and `B` pictures are gone. `CliffRest_Cones` stays. See `reports/art/art-cliff-1f/`.

**Changed by ART-CLIFF-4b on 24 Dec:** way B has a third level rest, and both hand ways have calmer paint. The old `CliffRead_` pictures are gone. See `reports/art/art-cliff-4b/`.

## Cons and gaps first

1. Nothing has run in Unity. All pictures are Blender.
2. **The hill in the pictures is my mock-up.** Nobody has shown yet that our ground can take this shape.
3. **The new snow pieces have not been seen with the game's snow shader.** My pictures draw them in plain white.
4. **The end drifts are still soft shapes from close.** They have a crest and a hollow, but the shader must give them their rough skin.
5. The way up beside the cliff is not blocked. The ground must do that. My mock-up has banks of about 40 degrees there.
6. The inner corner for row 3 is a little blurrier than the rule: 53 px per metre in the middle, not 64.
7. No far version (LOD), no 15 degree wall and no step piece. The Level Designer asked for all three.

## What is new

- **12 snow caps** for the top edge, one shape for each kind of top piece.
- **2 snow drifts** for the ends, left and right.
- **A solid shape in every file.** Each FBX has the drawn mesh and a second mesh named `COL_` plus the piece's name.
- Rock solids have a quarter fewer triangles than the drawn rock. The surface moves 7 cm at most on most pieces. At one or two points it is more: 19 cm on Hand_A2, 14 on In_Row1, 12 on Ledge_4b, 10 on Ledge_2, 8 on Hand_A1. The climb tests pass.

## Placing rules

**Rows**

1. Each piece is 8 m wide. Its zero point is in the middle of its foot.
2. Three rows make the cliff. Each row is 8 m up and 2 m back from the row below. The top is 24 m over the foot.
3. Pieces in a row stand 8 m apart, all at the same level.
4. Rows sit straight above each other, so a wall stands on a wall.
5. Never scale or mirror a piece.
6. Give each piece only the row in its name or in this table.

| Row | Pieces |
|---|---|
| 1 | Steep_A, B, C, **Ledge_4b**, Ledge_6, End_L, End_R, Out_Row1, In_Row1, Hand_A1 or B1 |
| 2 | Steep_A, B, C, Ledge_4, End_L, End_R, Out_Row2, In_Row2, Hand_A2 or B2 |
| 3 | Top_A to Top_E, Ledge_2, Top_End_L, Top_End_R, Out_Row3, In_Row3, Hand_A3 or B3 |

**Neighbours**

7. Any wall, top or ledge may stand beside any other in its row.
8. **Two plain pieces on each side of a hand way in row 1.** Otherwise he steps from the cone onto a ledge.
9. Never put two hand ways side by side. Nobody has tested that.
10. **Never mix the letters:** A1, A2, A3 straight above each other, and the same for B. The Checker tested all eight mixes of ART-CLIFF-4b. At 3.2 m of reach all work. At 2.9 m only AAA, AAB, ABB and BBB reach the top; the others stop at 5.5 or 14.4 m.
11. Nothing stands on a row 3 piece.
12. Use Ledge_4b only where the ground meets its foot. From about 0.8 m of snow he can get onto it (at 3.2 m of reach). Where snow gets deep, use Ledge_6.

**Hand way**

13. Cone_A goes at the same place as A1, and Cone_B at the same place as B1.
14. Leave 10 m of room in front, on ground of 20 degrees or less. The 20 is the Level Designer's guess.
15. Cone_A is 14.6 m wide and 3.0 m high. Cone_B is 11.2 m wide and 2.7 m high.
16. The ground behind the notch dips about 4 m. It keeps that depth for about 5 m behind the edge and may be back at full height about 19 m behind the edge.
17. The dip is about 4.8 m wide at the bottom and 7 m at the top, for both ways. Its middle is 0.2 m left of the piece's middle, seen from the front.
18. Nothing dark may stand behind the notch where he sees it through the gap from below: no rock, tree or wreck.
19. The ground is back at full height where the piece ends.

**Ground**

20. Lay a level strip at the foot.
21. Plain walls may be buried by up to 2 m. Never bury a hand way or a Ledge_4b.
22. The hill behind stands at 24 m. In my mock-up it starts 7 m behind the front of row 1, and 8 m behind it at the hand way.
23. Hide the ends in the hill. In my mock-up each higher row is one piece longer at both ends, and a bank of about 40 degrees covers the steps.

**Snow pieces**

24. A cap goes at exactly the same place, height and turn as the row 3 piece under it.
25. Match the names: Top_A takes Cap_A, and so on to E. Top_End_L takes Cap_End_L. Hand_A3 takes Cap_Hand_A. Out_Row3 takes Cap_Out. Ledge_2 takes Cap_Plain.
26. A drift goes at the same place and turn as the end piece it leans on, in every row.
27. Lay each drift on the ground: add the ground's height to each point's height, as for the crash drifts of ART-BANK-1. Lay its `COL_` mesh the same way.
28. Snow pieces have no picture. Give them the game's snow material, `GE/Survival/GroundVertexLit`. Keep both UV sets when you lay a piece on the ground. They are filled as in ART-BANK-1, so the steep sides should not turn to bare rock.

**Solid shapes**

29. Use the `COL_` mesh in a mesh collider that is **not** convex. Never draw it.
30. The two cones are open underneath, so they must touch or sink into the ground.

## Numbers against our budgets

| | Drawn triangles | Solid triangles | Picture, px per metre |
|---|---|---|---|
| Plain walls and ledges | 804 | 602 | 62 to 64 |
| Top_A, B, C | 828 | 620 | 62 |
| Top_D, E | 804 | 602 | 64 |
| End pieces | 1054 to 1098 | 790 to 822 | 62 to 64 |
| Corners, outer | 878 | 658 | 66, 71, 81 for rows 1, 2, 3 |
| Corners, inner | 862 | 646 | 61, 57, 53 for rows 1, 2, 3 |
| Hand ways | 924 to 964 | 692 to 722 | 64 |
| Cones | 650, 615 | 486, 460 | 64 |
| Snow caps | 288 to 342 | 436 to 508 | none |
| Snow drifts | 238 | 380 | none |

- Our rule is 64 px per metre for large areas. The table shows the middle value on the faces he can see. The hidden backs have about 1, on purpose.
- Rock has 5 to 11 triangles on each square metre he can see. We have no fixed triangle limit for cliffs.
- One plain column of three rows with its cap is about 2,700 triangles.
- **The Level Designer's line of about 2,300 columns would be about 6 million triangles on the whole map.** A far version is still needed.
- 7 pictures of 2048 for the rock. Each piece uses one material.
- Snow edges are all under 2 m, because longer ones are cut by the ground.

## My tests, on the solid shapes read back from the FBX files

| Test | Result |
|---|---|
| Hand ways A and B, with their snow caps on, reach 3.2 m and 2.9 m | both reach the top, 0 floors outside the way |
| Steep walls, ledges, corners and ends: any bare-hand way? | none found |
| Sides of neighbouring rocks meet, solid shapes | worst gap 0.000 m |
| Sides of neighbouring caps meet | worst gap 0.000 m |
| Rock showing through a cap | none on straight and end pieces, up to 0.4% of the area on the two corners |
| Snow faces the shader could turn to rock, by its own rule | none |
| Solids closed and the right way out | all, except the two cones, which are open underneath |

- "Any bare-hand way" was tested without snow lying at the foot, without drifts and without his jump.
- **A drift does not help him up an end piece.** The Checker tested row 1 on flat ground, both ends: the highest he gets is 1.8 m, on the drift. On the banks of rows 2 and 3 it is not tested.
- The Checker also found: Ledge_4 and Ledge_2 may stand right beside a hand way in rows 2 and 3, and the snow caps open no way up on any wall, corner or end.
- The game's own ledge finder has not been tried on these shapes.

Rebuild: `game.py`, then `check8.py`, `dens8.py`, `render8.py`, `sheet8.py`.
