# ART-CLIFF-7: walls that turn 15 degrees

Two new wall columns are ready: one turns away from the player (Out), one turns towards the player (In). Each has three rows, a snow cap, solid shapes and `_Far` pieces. The near pieces meet every other piece at 0.000 m.

**Changed on approved pieces:** nothing. **A fault found in an older piece:** fixed in ART-CLIFF-9.

![sheet](ART-CLIFF-7_sheet.png)

*Blender, not the game.*

## Cons first

1. **They carry the same rock as the straight walls.** I bent finished walls, so no new picture is needed. Out uses C, A and Top_D; In uses B, C and Top_E. Do not put the same letter right beside or above them.
2. **There is one look for each way.** In a long bow made only of 15 degree pieces the repeat will show. A second look came with ART-CLIFF-10.
3. **15 cannot replace 45.** With 15 alone the wall line runs away from the cliff by kilometres on seeds 2 and 3. On seed 1 it is milder: 1.2 m off in the middle, 23 m in the worst twentieth.
4. **The ground still steps.** With 15 and 45 together, 28 to 35% of the joints still step more than 0.5 m.
5. The snow and hill behind the wall in the pictures are my test ground.
6. Nothing was tried in the game.

## Which angles does the line need?

I ran the Level Designer's own line and laying rule on three 8 km worlds (m 1, 2, 3), with a cost of 6 for each turn.

| Angles in the kit | Off the line, middle | Off the line, worst twentieth | Pieces that turn | Ground steps over 0.5 m |
|---|---|---|---|---|
| 45 (today) | 1.6 m | 4.5 to 4.7 m | 25 to 29% | 56 to 61% |
| **15 and 45** | **0.9 m** | **3.0 to 3.3 m** | 22 to 28% | **28 to 35%** |
| 15, 30 and 45 | 0.8 to 0.9 m | 2.6 to 2.9 m | 21 to 27% | 28 to 35% |
| 15, 45 and 90 | 0.8 to 0.9 m | 2.8 to 3.0 m | 21 to 26% | 28 to 35% |
| 10 and 45 | 0.7 to 0.8 m | 2.6 to 3.0 m | 24 to 31% | 23 to 32% |
| 7.5, 15 and 45 | 0.6 to 0.7 m | 2.1 to 2.8 m | 25 to 30% | 17 to 28% |

- **My advice: stop at 15 and 45.** That is the big step.
- 30 and 90 add almost nothing.
- If the ground steps still look bad after this, the next piece to make is 7.5. It is the same script with another number.
- The Checker's older numbers (0.8 m, 18 to 20%, 39 to 48%) came from the old 4 km land. On the 8 km worlds the Checker gets these numbers too.

## How to place them

- The pieces stand like the 45 corners: 8 m wide, rows 8 m up and 2 m back, crease in the middle.
- The next piece stands past the crease, turned by 15 degrees: Out +15, In -15 in Blender, the same sense as the 45 corners.
- Rows have fixed places: Row1 at the foot, Row2, Row3 on top with its own cap.

## Checked

- Sides read back from the game files: walls, near caps, their solid shapes (the Checker tested the caps' ones) and far walls, 0.000 m to the others.
- The far caps are up to 0.04 m off, depending on the neighbour. The older far caps differ from each other in the same way.
- All solid shapes are closed.
- Bare hands: no hold off the shelves, on drawn and solid shapes. Tried one turn alone, and two in a row in all four orders, between straight walls. My first Out top failed here (12 holds under a dip), so I changed it to Top_D.
- Snow caps: rock shows on 0.0% (Out) and 0.1% (In) of the top. The In spots are at places where my test ray found no snow at all; I see no bare rock in the picture from the top.
- Swap at 210 m in day fog, worst patch, limit 3: 1.0 to 1.6 with the foot 30 m up, 1.3 to 2.0 with it 40 m up.
- Beside hand ways A and B, tested by the Checker in all four mixes: the top is reached, and no floor outside the hand column.
- Not tested: next to the ledge pieces in a climb, the swap without fog, the frame cost in the game.

Triangles, one column with cap: Out 3,020, In 2,996. Far: 215 each.

## Fault in an older piece, fixed in ART-CLIFF-9

The solid shape of the 45 degree In corner was up to 0.19 m off on its turned side. See `reports/art/art-cliff-9/`.

Files: `ArtSource/Props/CliffKit/v14_turn15/fbx/` (16 files), scripts beside it.
