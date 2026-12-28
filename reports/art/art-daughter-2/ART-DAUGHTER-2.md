# ART-DAUGHTER-2: a second daughter foundry from the same kit, on a slope

It uses the same poured pieces as the first, and none was changed or added for it. Blender stills, made with Eevee. Nothing is in Unity.

## Does the kit make daughters that never feel the same?

Partly. The outline, the route and the levels are clearly different from the first one. Up close the two look the same, because the walls, the doorways, the heart and the stack are the same pieces with the same surface.

Two layouts by one hand do not prove "never". They prove that the kit does not force one plan.

## Weak points first

1. The heart and the stack look the same in both daughters. They are what a player sees first from far away, so this is the biggest risk.
2. Nothing carries the castings from the moulds to the press. A player must guess that they go down the ramp.
3. The solid mass that holds the hill is 77 single blocks. They are 43% of the 178 pieces that show without the roof, and most of their faces are never seen.
4. The way in from the hill is a 4 m drop, or a climb down blocks in steps of 1 m. There is no stair and no ramp there.
5. The passage behind the heart is almost black at night.
6. The court is bare. It has a ramp and two stacks of blanks.
7. The hall roof is one flat white sheet from above.
8. The ground is a hillside made for this picture. It is not the game's land.
9. There are no enemies and no sign of our dead in it.
10. Nobody has walked it. The routes were tested by the script `check_routes.py`, and the free heights only by the measured sizes.

## The flow of the metal

The metal goes downhill in an S. The floor drops 2 m between the heart and the press, and the snow at the way out is 1 m lower again.

| Step | Place | What you see |
|---|---|---|
| In | Top of the hill | The trough starts level with the snow, so the hill does the work of the ramps |
| Melt | Upper terrace | The heart stands in a pit cut 4 m into the hill, the stack on its downhill side |
| Cast | Closed hall beside the heart | The channel comes in under a lid, turns, splits, and fills two moulds direct |
| Join | Low hall under the stack, 2 m down | The press with a hot part on its block |
| Out | Foot of the hill | Two gates side by side, each with a ramp: one from the hall, one from the court |

`plan_no_roof.jpg` shows the whole route from above. The top of the hill is at the bottom of that picture.

## Against the first one

| | First | Second |
|---|---|---|
| Ground | Flat | Falls 7 m from the back wall to the gates |
| Halls | One, for casting and joining | Two, on two levels |
| Open space | A yard at the way in | A pit round the heart, and a court near the way out |
| Way in | Four ramps up | The hill itself |
| Casting | Two pots pour into a double mould | The channel splits and fills two moulds; no pots |
| Way out | One gate | Two gates |
| Kit pieces placed | 161, of 23 kinds | 251, of 23 kinds |
| Triangles in those pieces | 6,404 | 6,982 |

The triangles leave out the snow, the slag and the loose blanks.

## Built as if hot metal burns him

He never has to step over an open channel here.

| Room | His way past the metal |
|---|---|
| Pit round the heart | The short channel to the hall is under a lid from end to end |
| Casting hall | He comes in on the lid, keeps left of the channel, passes between the left mould and the wall, 1 m wide, and goes out by the downhill door |
| Casting hall, far side | He crosses on the lid by the door and walks round the right mould, also 1 m wide |
| Joining hall | No channel. The only hot thing is the part on the press |
| Court and gates | No metal |

The lowest place he walks through is the archway under the trough, 2.40 m. The doorways leave 2.65 m at their corners.

## Mended after a finer test

1. A stack of blanks left less than 1 m to the far side of the casting hall. It is gone from there.
2. Two stacks stuck 10 to 20 cm into walls and into the press. They moved.

## Pieces I lacked

In the order I would make them:

1. Something that carries a casting from the mould to the press: a rail, a hook or a sledge way.
2. A tall solid block, 2 x 2 x 4, to hold a hillside. One would do the work of four or eight of the present blocks.
3. A channel that drops one level, so the metal itself can fall down a slope.
4. A stair, one cell wide, for 1 m steps.
5. A second heart and a second stack with another outline.
6. A low wall or rail for the edge of a drop.
7. A doorway 2 cells wide in all. The present one is 4 wide, so it eats a short wall.

## Pictures, each by day and by night

`overview`, `way_in`, `feeding_mouth`, `passage`, `casting_hall`, `joining_hall`, `court`, `way_out`, `side_and_flue`

The court stands in for the first one's `yard`, and `side_and_flue` for its `flue`.

## Files

`ArtSource/Buildings/TwoSides/v03/Daughter_Slope_v01.blend`. The layout is the function `daughter2` in `scene.py` there.
