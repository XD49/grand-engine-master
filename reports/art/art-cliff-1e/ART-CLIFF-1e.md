# ART-CLIFF-1e: a notch and a cone twice as big, shape only

Art, 24 Dec 2026. For the Lead, the Checker and the Level Designer. This is a test in Blender, not a finished piece.

**Answer:** by day, yes. **The double notch is the far sign.** At 150 m it can be found in the whole view, not enlarged. The cone is not a far sign. At night neither works.

![Today and double](ART-CLIFF-1e_sheet.png)

For the board, whole view at 150 m, today above and double below: `far150_wayA_today_double.png`, `far150_wayB_today_double.png`.

## Faults first

1. **At night there is no far sign at all.** The night fog hides the top line from about 25 m on. From 35 m almost nothing of the cliff is left. No shape can fix that, only a light could.
2. **At 150 m it is still faint.** Sky and rock are only 8 grey steps of 255 apart. At 120 m it is 18, at 90 m it is 37. He must look at the top line to find it.
3. **The rock in the pictures is the old piece, bent.** The steps near the top are squeezed closer together. Nobody tested if he can climb it. A real piece must be built and tested again.
4. **The double cone buries the first 5 to 6 m of the way.** It is 22 to 26 m wide and reaches about 11 m out. It covers the foot of the pieces on both sides, and the lowest rests of the way.
5. **The wall was shown alone.** Finding the notch in a long line of cliff was not tested.
6. **The cliff's foot was at the crash's height.** The real feet stand 14 to 41 m higher, where the fog is thinner. That should make the day sign clearer. I did not draw it.
7. The fog is my copy of Coder 3's numbers. The sky is one flat tone. Not seen in Unity.

## How big it looks, 1920 x 1080, 70 degree view

| | Today, way A | Double, way A | Today, way B | Double, way B | Normal bumps in the top line |
|---|---|---|---|---|---|
| 150 m | 9 px deep, 15 wide | **19 deep, 26 wide** | 9 deep, 17 wide | **19 deep, 24 wide** | up to 6 px |
| 120 m | 12 deep, 17 wide | 23 deep, 33 wide | 13 deep, 19 wide | 23 deep, 30 wide | up to 8 px |
| 90 m | 14 deep, 21 wide | 28 deep, 41 wide | 15 deep, 24 wide | 29 deep, 39 wide | up to 11 px |

- **Why it works:** today's notch is only 1.5 times as deep as the normal bumps. The double one is 3 times as deep, with steep sides.
- **The cone:** at 150 m the fog hides about 94% of it low down. It is a faint smudge. From 60 m and nearer it helps, and at night at 25 m it is the clearest thing there.

## What the ground behind must do

1. **It must dip with the notch.** The floor is about 4 m below the top line (2 m today), so he can walk out of it.
2. **It may climb back to full height soon.** I tested the hill at its old height again 16 m behind the edge. The notch looked just as deep at 150 m, because far snow has the colour of the sky.
3. **Nothing dark may stand in the gap:** no rock, tree or wreck behind it, as seen from below. This follows from point 2. I did not draw it.
4. The dip is about 4.5 m wide at the floor and 7 m at the top.

## What I suggest

- Build the double notch for real, in both ways.
- Keep the cone at its size today.
- The way up gets 2 m shorter: about 20 m instead of 22 m.
- If the hand way must be found at night, it needs a light. That is a question for the Lead or the director.

Files: `ArtSource/Props/CliffKit/v12_sign/` (`sign.py`, `sheet12.py`). No new models.
