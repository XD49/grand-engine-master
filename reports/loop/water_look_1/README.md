# WATER-LOOK-1: does open water look different from ice on the way to sleeper 1?

**Red lines first**
- **At 150 m and 100 m: NO.** No open water is in the picture at all.
- **At 50 m: NO.** The water is a pale blue strip about 120 x 5 pixels in a 1280 x 720 picture. I see a slightly bluer line, not water.
- **At 24 m (the Level Designer's spot): YES, but weak.** It is a clear pale blue patch, but it could pass for smooth ice.
- **At 10 m: YES.** Strong blue against white and grey.
- **So he can tell only in roughly the last 25 m.** I took no still between 50 m and 24 m, so where it turns is not known.
- **The water is a stand-in.** It is a flat blue-grey sheet: one colour, shiny, no picture on it, no waves, no movement.
- **What tells him is only the blue colour.** Nothing on the sheet says "wet", and real ice can also be blue.
- **This does not agree with the Level Designer's list.** It says about two thirds of the water shows from 100 m and all of it from 150 m. At his own camera I found none.

These are my own judgments from stills. No person played it.

| Before the water | From the crash | Can he tell water from ice? | Water in the picture | Water colour | Ice colour near it |
|---|---|---|---|---|---|
| 150 m | 24 m | **No** | 0 pixels | - | 170, 174, 180 |
| 100 m | 74 m | **No** | 0 pixels | - | 162, 164, 167 |
| 50 m | 124 m | **No** | 372 pixels | 161, 176, 186 | 171, 173, 176 |
| 24 m, scene (16, 20) | 150 m | **Yes, weak** | 5,769 pixels | 145, 164, 179 | 171, 173, 176 |
| 10 m | 164 m | **Yes** | 57,929 pixels | 96, 120, 143 | 159, 161, 165 |

Colours are the average red, green, blue of the picture, 0 to 255. The ice average is taken over all ice in the picture; its area comes from the land map, so it is approximate.

## The two side looks, from the 10 m bank
- **Left, the creek ice:** open water lies in front, strong blue. The ice crossing behind it is a thin white band with grey specks. Water and ice are easy to tell apart. The band is hard to tell from the snow around it, and nothing marks it as the way across.
- **Right, the lake:** white with grey streaks, easy to tell from the blue water in front of it.

## Why he does not see it earlier
- The water is hidden or seen almost edge-on: his camera is only about 2 m above the snow.
- Fog is not the reason. It starts at 180 m here, and the water is nearer than that.
- Far away the sheet mirrors the pale sky, so it goes pale. Close by it shows its own blue.

## What the water is made of now
- `Terrain/WaterSurfaces.cs`, called from `TerrainOne`: one flat sheet per lake, and one for the river.
- Unity's standard Lit material, colour (0.28, 0.42, 0.52), smoothness 0.85, no texture. I read these values back in Play.
- The code itself calls it "a marked flat blue-grey so it reads as 'water goes here, look not done'".
- Ice has no sheet of its own. It is drawn as ground, white with grey where the snow is thin.

## How the stills were made
- `origin/survival/sleeper-1` at `8ca10b18a`, crash world, seed 1, in my own project folder.
- Straight line from the crash (8, -130) to sleeper 1 (28, 230). Open water on it from 174 to 193 m, then ice to 203 m.
- **Forced:** his position, where the camera points, the clock (12:00), and his warmth and health kept full.
- **Not forced:** fog (starts at 180 m, full at 850 m), weather, camera height and distance.
- At 100 m the line puts him on top of a wreck, so he stands higher than on the snow. He still sees no water.
- The sky is bluer in the 150 m still than in the others. I did not look into why.
- The first run was thrown away: the camera had not turned. In the run used, the camera direction was checked for every still.
- A throwaway test script took them. It is not committed. No game code changed.
- Only 12:00, only seed 1, only the straight line. Dusk, night and other seeds were not looked at.

## Stills
| | |
|---|---|
| ![](1_150m.png) | ![](2_100m.png) |
| ![](3_50m.png) | ![](3_50m_zoom.png) |
| ![](5_ld_spot.png) | ![](4_10m.png) |
| ![](6_left_creek.png) | ![](7_right_lake.png) |

Test pictures, water painted red: [150 m](1_150m_test.png), [100 m](2_100m_test.png), [50 m](3_50m_test.png).
