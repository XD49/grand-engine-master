# WATER-LOOK-1: does open water look different from ice on the way to sleeper 1?

**Red lines first**
- **At 150 m: NO.** The water ahead of him is not in the picture.
- **At 100 m: NO.** The water is there, but only as a line 1 to 2 pixels high. I did not see it until I painted it red.
- **At 74 m: NO.** The water shows as a faint pale line, about 100 pixels wide and 1 to 5 high.
- **At 50 m: NO.** The water is a pale blue strip, 805 pixels in a field of 136 x 12, in a 1280 x 720 picture. I see a slightly bluer line, not water.
- **At 24 m (the Level Designer's spot): YES, but weak.** It is a clear pale blue patch, but it could pass for smooth ice.
- **At 10 m: YES.** Strong blue against white and grey.
- **So he can tell only in roughly the last 25 m.** I took no still between 50 m and 24 m, so where it turns is not known.
- **The water is a stand-in.** It is a flat blue-grey sheet: one colour, shiny, no picture on it, no waves, no movement.
- **What tells him is only the blue colour.** Nothing on the sheet says "wet", and real ice can also be blue.
- **The Level Designer's numbers are not contradicted.** That list measures from the crash, this page measures before the water (174 m from the crash). "All of it from 150 m" is my 24 m still, and water shows there. "Two thirds from 100 m" is my 74 m still: part of the water does show there. The strip is too thin to measure whether that is two thirds.

These are my own judgments from stills. No person played it.

| Before the water | From the crash | Can he tell water from ice? | Water in the picture | Water colour | Ice colour near it |
|---|---|---|---|---|---|
| 150 m | 24 m | **No** | 0 ahead (5 far right) | - | 170, 174, 180 |
| 100 m | 74 m | **No** | 92 ahead (109 far right) | 177, 183, 188 | 162, 164, 167 |
| 74 m | 100 m | **No** | 236 pixels | 177, 189, 198 | not measured |
| 50 m | 124 m | **No** | 805 pixels | 164, 178, 187 | 171, 173, 176 |
| 24 m, scene (16, 20) | 150 m | **Yes, weak** | at least 5,769 pixels | 145, 164, 179 | 171, 173, 176 |
| 10 m | 164 m | **Yes** | at least 57,929 pixels | 96, 120, 143 | 159, 161, 165 |

At 24 m and 10 m his body covers part of the water, because the camera points at the sleeper. Those two counts are low for that reason too.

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
- At 100 m the line puts him on top of a wreck, so he stands higher than on the snow. Even so the water is only a line 1 to 2 pixels high.
- The sky is bluer in the 150 m and 74 m stills than in the others. I did not look into why.
- The first run was thrown away: the camera had not turned. In the run used, the camera direction was checked for every still.
- A throwaway test script took them. It is not committed. No game code changed.
- The 74 m still was taken later the same day, in a second run of the same build. A fire was near him (the screen reads "fire +29").
- Only 12:00, only seed 1, only the straight line. Dusk, night and other seeds were not looked at.

## Stills
| | |
|---|---|
| ![](1_150m.png) | ![](2_100m.png) |
| ![](3b_74m.png) | ![](3b_74m_zoom.png) |
| ![](3_50m.png) | ![](3_50m_zoom.png) |
| ![](5_ld_spot.png) | ![](4_10m.png) |
| ![](6_left_creek.png) | ![](7_right_lake.png) |

Test pictures, water painted red: [150 m](1_150m_test.png), [100 m](2_100m_test.png), [74 m](3b_74m_test.png), [50 m](3_50m_test.png).

## Corrected on 12-24, after the Checker's note
- **The comparison with the Level Designer was my mistake.** I read distances from the crash as distances before the water.
- **The far water counts were too low.** My colour cut missed red that the haze had faded. At 50 m the page said 372, it is 805. At 100 m it said 0, it is 201 in all. At 150 m it said 0, it is 5.
- **The 24 m and 10 m counts still use the old cut,** because I did not keep their test pictures. They are "at least" numbers.
- The yes and no answers did not change.
