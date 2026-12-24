# ART-WRECK-S2: the tail wreck with a wider door, on a slope, with things inside, and its far version

**This is look T, second build.** The director has not picked T yet. Pictures are Blender, not the game.

**Changed since ART-WRECK-S1:**
- The door is 1.3 m wide instead of 1.0 m, and it goes down to the floor. There is no sill to step over.
- The fire stands 30 cm further back.
- The hanging tailplane is longer, so it reaches the snow on a slope.
- The front end must point up the hill.

![slope](slope.jpg)

## Cons first

1. **The ground under the hull must be lowered in the game.** Even on a 3 degree hill the snow comes up through the floor at the bed. The land under the hull must go about 35 cm below his floor. The snow banks hide the cut. Without that step the wreck cannot be used.
2. **The first build's door was too tight.** The game's body needs 39 cm from its middle: 35 cm and a 4 cm skin. I had measured with 30 cm. That door left 40 cm, so 1 cm to spare.
3. **The wreck can only be turned one way on a slope:** front end up the hill. Then the ground at the door is level with his feet on any slope. The Level Designer cannot turn it freely.
4. **The snow comes in two shapes, for 3 and for 11 degrees.** Between them, use the nearer one. How well that hides the join is not tested.
5. **A wider door costs shelter.** At 1.5 m the worst wind on the bed drops from 71 % stopped to 55 %. So I stopped at 1.3 m.
6. **He still needs a way to clear the snow from the door.**
7. **The roof hole over the fire is still there.**
8. **The snow caps are plain white** until they get the game's snow.
9. **The third-person camera in a tube this narrow is not tested,** and nothing here has been in Unity.

## The door

| Door | Room from his middle (he needs 0.39 m) | Headroom (he needs 1.84 m) | Wind stopped at the bed, average / worst | At the fire |
|---|---|---|---|---|
| First build, 1.0 m | 0.40 m | 1.93 m | 89 % / 71 % | 92 % / 75 % |
| **1.3 m, this one** | **0.58 m** | **2.22 m** | **89 % / 71 %** | **89 % / 68 %** |
| 1.5 m | 0.65 m | 2.22 m | 86 % / 55 % | 86 % / 55 % |
| 1.8 m | 0.65 m | 2.22 m | 85 % / 49 % | 85 % / 55 % |

![doors](doors.jpg)

- The look holds at all four widths. What stops it is the shelter, not the look. At 1.8 m his fire also shows through the door.
- The first build's fire stood 30 cm nearer the door, so its fire column is not quite the same spot.
- The pack reaches about 35 cm behind his middle. That is inside the game's round body, so it does not need more room. The game does not test the pack against walls.
- Standing beside the fire, the walls stop 87 % on average and 56 % at worst.
- Look N is wide enough for the real body too: its mouth and floor leave far more than 39 cm.

## What he finds inside

![inside](inside.jpg)

1. **A kit bag** on the bed.
2. **An ammo case** between the bed and the fire. It is the right height to sit on.
3. **An open locker** against the back wall.

All three are models we already have from the crash. What they hold is for Systems. The locker is in the dark corner, so he may miss it.

## The far version

626 triangles instead of 1,360. The door and the roof hole are painted dark. **Swap at 120 m.** From 16 directions on level snow, the worst patch is 2.4 at 120 m and 3.7 at 100 m. The limit is 3. At night, with a fire inside, I did not test the swap.

## The pilot's light in amber

![pilot](pilot-amber.jpg)

- The Lead asked for dull amber instead of red. It shows at 20 m, and as a tiny dot at 40 m.
- **Con:** at 40 m it has the same colour as the mast's lamp above it, so it can look like a part of the mast. The flicker has to tell them apart, and a still cannot show that.
- It hardly lights him. He stays a dark shape beside it.

## Files

`ArtSource/Props/SmallWreck/v02/fbx/`

- `Small_Wreck_T2.fbx`: 1,360 triangles. With the solid shape `COL_`, and points `LIGHT_`, `FIRE_`, `BED_` and three `PLACE_`.
- `Small_Wreck_T2_Snow_3deg.fbx` and `_Snow_11deg.fbx`: 378 triangles each, plus 32 for the snow in the door, as its own object.
- `Small_Wreck_T2_Far.fbx`: 626 triangles. It uses the same snow files.
- `tail2.py` builds, `check2.py` measures, `render2.py` draws and counts, `sheet2.py` makes the sheets. The amber light is in `ArtSource/Props/CrashPilot/v02_light/render_light.py`.

## Added after the Checker's read (24 December)

- **Snow on the fire:** the wind rule ignores roofs, but the fire has a roof rule: no snow lands on a fire under a roof (`WoodFire.cs`, lines 232 and 373). The Coder must enter the wreck's roof as a box, or snow will fall on the fire inside.
- **"Stops 92 %" is the game's shelter number.** The game counts 85 % of it, so he feels 78 % less wind.

- **The far version was counted with the door shut by snow.** ART-WRECK-S3 counts it with the door dug free too.
- **`slope.jpg`, "The wider door, dug free"** stands on level ground.
- **`doors.jpg`, the 1.0 m picture** is this build with a narrow door, not the first build of the table.
