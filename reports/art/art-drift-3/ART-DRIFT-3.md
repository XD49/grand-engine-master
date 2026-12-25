# ART-DRIFT-3: a snow bank that stays between its two walls

It replaces the `LOW_` banks of ART-DRIFT-2 for the closed gaps outside. The lining for inside the hull does not change. Models: `ArtSource/Props/SnowDrifts/v03_gap/`. All pictures are Blender, not the game.

## My mistake in ART-DRIFT-2
A closed gap is a passage under about 1 m wide between two things. I laid the bank's crest along the passage, and the bank is 2.1 to 2.8 m deep. So it goes far into the walls on both sides. Where a wall is thin steel, a mound of snow stands behind it. My page only warned about the ends of the short one; it is all of them.

![through](1_through_the_wall.jpg)

## Weak points first
1. Nothing was tried in Unity.
2. **I tested it between two flat walls, not at a real gap.** The game's reports do not print where its outside gaps are.
3. **The game has to measure each gap.** The bank only fits when it is turned across the gap and scaled to its width. If a side of the gap is a low crate or a slope, the bank's cut side may show there.
4. A wall thinner than 3 cm lets the edge of the snow show.
5. The slopes are steep, 59 to 62 degrees at the steepest. Keep the boxes as the collision.
6. The top of the box is 1.3 m over the ground and the snow is 0.8 to 0.9 m, so some unseen box is left, as before.
7. The snow is one plain surface, with no crust or dirt.

![three](2_three.jpg)

## The pieces
| Name | Use, cells along the passage | Across | Along | High, middle / at the walls | Triangles |
|---|---|---|---|---|---|
| LOW_Gap_S | 1 or 2 | 1.0 m | 1.85 m | 0.80 / 0.91 m | 48 |
| LOW_Gap_M | 3 or 4 | 1.0 m | 2.35 m | 0.79 / 0.89 m | 56 |
| LOW_Gap_L | 5 to 7 | 1.0 m | 3.1 m | 0.82 / 0.91 m | 64 |

On seed 1 the game has 7 outside runs over 12 cells, so most will be the small one.

## For Coder 3
1. File: `SnowGap_v03.fbx`. Take the pieces by name. The zero point is the middle of the run's cells, on the ground.
2. In Blender, x goes across the gap and y along the passage. I did not check the direction after a Unity import.
3. At the run's middle, cast a ray to both sides 0.6 m over the ground. Scale x to that distance plus 0.06 m, and put the bank in the middle between the two hits.
4. If one side hits nothing within 1 m, draw nothing there and print the place.
5. The ground's own snow material. Keep both UV sets. No collider on the bank.
6. Runs that bend: one small bank for each straight part.

## Checked
- Every face looks up. By the shader's rule no face turns to rock, also with the rock starting 10 degrees earlier (`stats.json`).
- I copied the game's gap rule into Blender (`gaps.py`), on the real wreck but on level ground. Inside the hull it finds 11 of the 12 cells the game prints for seed 1, within 0.4 m, but 34 cells in all. **Outside it finds none, where the game has 12**, so I could not use it for the outside.

Rebuild: `gap.py`. Pictures: `render.py`.
