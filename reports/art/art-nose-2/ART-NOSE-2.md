# ART-NOSE-2: he walks from the wood pile into the nose without stopping

**I chose OPEN.** Take v05. **Do not take v04 (ART-NOSE-1): in my new test it still stops him.** I was wrong there. The width of the gap was not the main fault.

**What held him:** the end of the nose's right wall. The hull leans on the slope, so that end leans back. His foot comes down on the steel. Unity then does the move again without its step, and in that second try every slope counts as a wall. The steel and the rising snow then held him between them.

**What I changed**
1. The end of the right wall is torn back on a ragged slant: 1.6 m at the snow, nothing at the top. It now hangs over, so there is nothing for his foot to land on.
2. The snow wedge ends short of that wall, as in v04.

**This changes two approved things:** the shape of the nose's right wall end, and the drift in the opening.

Models: `ArtSource/Levels/CrashSite/v05_nose/`. "Right" is as seen from outside, looking in.

## Weak points first
1. **Not tried in Unity.** I replayed the walks in Blender with a body that moves as I understand Unity's does.
2. That body fits the office's push tests well: 70 of 72 pushes come within 10 cm of the game's, 2 cm off on average. It is still a copy, not the game.
3. **The very steep sites are not all cured.** On a 27 degree slope that rises straight across the opening, all 10 walks still stop, because the whole wall leans into the way. Three other slopes of 27 degrees keep 1 to 3 stops in 10. I do not know which way seed 2's nose leans.
4. The test aims at fixed points, as the office's bot does. It does not find its own way round, so those steep results may look worse than a real way does.
5. The nose is more open on the right side. I did not check what that does to the wind shelter inside.
6. The hull has 266 triangles, it had 156.
7. **The same fault can happen at any steel that leans back, on any rising ground.** The seed 2 holds at `HULL_Mid` look like it. I did not test those.

## Top view with the colliders
As the hull lies on seed 1. The lines are the office's 14 walks, replayed. The first part of the way is my reading of their log, not their exact points.

![top view](1_top_view.jpg)

## The look
Blender, not the game.

![the wall end](2_the_wall_end.jpg)

## Measured, seed 1
| | v03, in the game now | v04 | **v05** |
|---|---|---|---|
| The office's 14 walks: how many stop | 8 | 11 | **0** |
| 60 scattered walks in: how many stop | 53 | 55 | **0** |
| 40 scattered walks out to the pile: how many stop | 26 | 38 | **0** |
| Solid snow to the right wall, as laid | 0 m | 1.79 m | **1.83 m** |

The office counted 12 stopped walks of 14 in the game, my replay 8. The places are the same: (-23.0 to -23.3, -151.6).

On 18 slopes (seed 1, flat, 13 and 27 degrees in 8 directions), 10 walks each: v03 stops 117 of 180, v05 stops 19.

## The second place, `HULL_Nose` at (-25.8, -156.5)
I changed nothing there. He stood outside the hull and pressed straight at the wall. The bot had skipped its point in the opening and aimed at his place, 2.8 m away behind the steel. Every other direction is free there, and the office's S test freed him too. With the opening mended, the bot should not end up there.

## For Coder 3
1. Swap both files together: `CrashSite_v05.fbx` over the game's `CrashSite_v02.fbx`, and `CrashDrifts_col.fbx` over the file of the same name. Keep the `.meta` files. Names and places are as before.
2. Only `HULL_Nose` and the wedge `BERM_Wedge_Nose_Open` with its `COL_` shape differ from what the game has.
3. Please have cw43 walked again on seed 1, and the nose on seed 2.
4. **A small code change may cure this everywhere.** In my test I turned the controller's slope limit up from 55 to 89 degrees. With the old models, seed 1 then went from 6 stopped walks of 10 to 0. Your own rules already refuse steep ground, as the note in `MoveRig.cs` says. I did not test what else it would let him climb, so it is a thing to try, not a finished answer.

Rebuild: `build.py`. Walk test: `check_walk.py`. Pictures: `render.py`, `top_view.py`.
