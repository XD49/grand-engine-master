# ART-WRECK-S1: the small wreck for the first night above the cliff

**Two looks. The director picks.** All pictures are Blender, not the game.

- **T, the tail (my pick):** the back end of a transport, closed at both ends. He gets in by the side door, and snow fills it until he digs it out. The lamp is on the tail fin.
- **N, the nose:** the front end, torn open at the back. That open mouth is the way in. A torn wing stands on end beside it and carries the lamp.

![close](close.jpg)

## Cons first

1. **T hides his fire.** At night at 60 m only the lamp shows. That is good against scouts, but he cannot find his way home by his own fire.
2. **T needs a digging action at the door,** or the game must let him walk the snow down. I do not know which the Coder has. If he cannot clear it, he freezes outside.
3. **T's roof has a hole over the fire.** The smoke goes out there, but snow can fall on the fire. How the game treats that is not tested.
4. **T's door is tight. Corrected 24 Dec:** the game's body needs 39 cm from its middle, not 30. Measured to the walls the door leaves 40 cm, so 1 cm to spare. ART-WRECK-S2 has a wider door. He also steps over a sill of about 30 cm. The Coder should try it with the real body before anything is painted.
5. **N does not save the fire if the wind blows into its mouth.** Then the walls stop only 11 % of it. The Level Designer would have to turn N away from the storm, or he must hang the blanket.
6. **The blanket does not close N well.** With a sheet 2.1 m high over the mouth, the worst wind still gets through by half. The mouth is about 3.7 m wide, so one blanket may not even cover it.
7. **At 60 m in day fog both are small:** a dark hull and a tall tick. The lamp has to do the calling from further away.
8. **The standing wing of N needs a reason.** Somebody must have raised it, or it fell that way. T's fin needs no reason.
9. **The big snow caps on the roofs are plain white and flat.** They need the game's own snow surface.
10. **There is no far version,** and no loot, lockers or dead crew inside yet. Inside, the light is only the fire.
11. **I drew them on flat snow.** The real place slopes 2 to 11 degrees. The floor has to be set level and the drift has to fill the low side.
12. **Not tried in Unity.**

## My pick

T. It keeps out the wind from every side, so the Level Designer may turn it any way. The snowed-in door gives him one clear thing to do before dark. The tail fin says "plane" from far off.

![inside](inside.jpg)

## Does he fit?

| | N | T |
|---|---|---|
| Floor, width x length | about 2.6 x 4.7 m | about 2.6 x 4.9 m |
| Headroom where he stands (he is 1.79 m) | 2.6 m | 2.7 m |
| Tightest place on the way in, from his middle (corrected: he needs 0.39 m; walls only, not the floor or sill) | 0.90 m or more | 0.40 m |
| Fire to bed | 1.4 m | 1.3 m |
| Lamp above the snow (the Level Designer counts on 8 m) | 8.1 m | 7.9 m |

The bed is a fold-down bunk, 0.75 x 1.95 m. The fire is our approved campfire model at full size.

## How much wind do the walls stop?

I ran the game's own rule from its code on these models: five rays into the wind, at two heights. 100 % is full shelter. Wind from 24 directions.

| | Average | Worst direction |
|---|---|---|
| N open, on the bed | 84 % | 37 % |
| N open, the fire | 71 % | **11 %** |
| N with the blanket, on the bed | 90 % | 56 % |
| N with the blanket, the fire | 85 % | 50 % |
| T door dug free, on the bed | 89 % | 71 % |
| T door dug free, beside the fire | 83 % | 57 % |
| T door dug free, the fire | **92 %** | **75 %** |
| T snow still in the door, the fire | 93 % | 68 % |

- The Level Designer counts on 89 %, the same as the crash hull. T gives that on the bed. N does not, unless he hangs the blanket.
- The rule does not look at the roof at all. A roof changes nothing in the game today.
- I left the snow banks outside out of the test. They can only help.

## In day fog

![fog](fog.jpg)

## At night, by its lamp

![night](night.jpg)

The lamp's glow is drawn over the fog, as the game's no-fog glow does. Its size is my guess. Coder 3 is testing the lamp, so I did not tune it.

## Files

`ArtSource/Props/SmallWreck/v01/`

- `fbx/Small_Wreck_N.fbx`: 1,101 triangles, plus 438 of snow.
- `fbx/Small_Wreck_T.fbx`: 1,352 triangles, plus 378 of snow, plus 32 for the snow in the door. The door's snow is its own object, so it can be taken away.
- Each has a `COL_` solid shape, and points `LIGHT_`, `FIRE_` and `BED_`.
- Paint: the steel of the mast and cliff, 64 pixels per metre. The floor uses it without snow.
- `wreck.py` builds, `check_wreck.py` measures, `render_wreck.py` draws, `sheet_wreck.py` makes the sheets.

## Corrections after the Checker's read (24 December)

- **Snow on the fire:** the wind rule ignores roofs, but the fire has a roof rule: no snow lands on a fire under a roof (`WoodFire.cs`, lines 232 and 373). The Coder must enter the wreck's roof as a box, or snow will fall on the fire inside.
- **"Stops 92 %" is the game's shelter number.** The game counts 85 % of it, so he feels 78 % less wind.
- T's sill is 0.34 m at its highest point, not 0.30. Version 2 has no sill.
