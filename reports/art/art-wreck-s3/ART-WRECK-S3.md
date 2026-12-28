# ART-WRECK-S3: the wreck T, third version

**This is not the current version. Use [ART-WRECK-S4](../art-wreck-s4/ART-WRECK-S4.md):** same wreck, new places for the wood and the gun.

![sheet](sheet.jpg)

*Blender, not the game. Inside: firelight. Outside: clear day light. Nothing was tried in Unity.*

**Changed from version 2:** the roof hole moved to the side. The hill is no longer cut: the wreck is lifted until its front end lies on the snow. The 1.3 m door and the outside shape stay.

## Cons first

1. **At 15 and 20 degrees the low end stands high.** The hill is 2.0 m under the tail at 15 degrees and 2.7 m at 20. A drift fills most of it.
2. **From below, at 20 degrees, it is weakest.** He sees the wreck's belly on a mound, not a wreck lying in the snow. This is where I say it breaks: **15 is fine, 20 is the limit, and above 20 it needs another spot.**
3. **The mound gets big.** At 20 degrees its foot reaches 8 m to the side and 14.5 m down the hill. That ground must be free.
4. **The pistol is hard to see.** From the door it is a few pixels by his foot.
5. **Four pieces in, four out does not match the newer Systems page,** SYS-FINDS-2 version 3: 2 loose and 8 under the bed. I built places for both. The Lead has decided since: 2 loose, 4 under the bed, 4 outside. See S4.
6. **The roof does not stop the snow by itself.** The game needs the wreck's roof entered as a roof, or it will snow on the fire.
7. **A very low, driven snow still gets in.** When it flies 45 degrees or flatter, about 5 % of the lines reach the fire, mostly through the door. Version 2 had about the same.
8. **The slope runs only along the wreck.** A hill that also leans sideways was not tested.
9. **There is no picture of a slope between two files,** such as 7 degrees with the 3 or the 11 degree snow.
10. **The solid shape is the full model,** 1,368 triangles.

## What you asked

| Asked | Answer |
|---|---|
| Hole beside the fire | Its near edge is 1.4 m to the side of the fire, in the slanted part of the roof. You said about 1 m; the flat roof ends there |
| Smoke's way out | Up to the ceiling at 2.7 m, along it, and out. The hole's top edge is 7 cm under the ceiling. This is from the shape only; no smoke was tested |
| Snow on the fire | Straight down: 0 % of the lines reach it, and 0 % up to 30 degrees. Version 2 let in 67 % straight down |
| Locker | Behind the fire, open, lit by it |
| Crewman and pistol | He sits against the far wall, straight ahead from the door. Approved since, as a worn light gun; see S4 |
| Wood inside | Four loose pieces by the wall, 2.5 to 2.6 m from the fire. Eight more fit under the bed, 1.7 to 1.9 m from it. They cannot catch because of the game's rule, not because of the distance |
| Wood outside | Four at the broken end, in front of it |

## The lift on each slope

| Slope | Floor over the hill at the door | Snow ramp to the door | Hill under the tail |
|---|---|---|---|
| 3 | 0.5 m | 1.2 m long | 0.4 m |
| 11 | 0.9 m | 1.8 m | 1.4 m |
| 15 | 1.0 m | 2.2 m | 2.0 m |
| 20 | 1.3 m | 2.7 m | 2.7 m |

The ramp's steepest part is 27 degrees. He walks up to 42.

## Room and wind

- **He fits everywhere.** He needs 0.39 m on each side of his middle. The tightest way is to the locker, 0.46 m, with everything in place.
- **Wind stopped,** average of all directions: 88 % at the fire, 86 % beside it, 87 % at the bed. The worst direction is 56 %, beside the fire.

## Far version

**Swap at 120 m.** A difference over 3 grey steps can be seen. The worst of 16 directions in day fog, on the 3 degree slope:

| | 100 m | 120 m | 140 m |
|---|---|---|---|
| Door full of snow | 7.3 | **2.8** | 3.0 |
| Dug free | 7.3 | **2.7** | 3.0 |

120 m is close to the limit, and the far version was not counted on the steeper slopes.

## Files

`ArtSource/Props/SmallWreck/v03/fbx/`

- `Small_Wreck_T3`: 1,368 triangles, with `PLACE_` points for the finds and both wood plans, and the `BED_`, `FIRE_`, `SMOKE_` and `LIGHT_` points.
- `Small_Wreck_T3_Snow_3deg`, `_11deg`, `_15deg`, `_20deg`: the snow for each slope, 412 triangles, and 32 in the door that he digs away. Use the nearest file; the `GROUND_` point sits on the hill.
- `Small_Wreck_T3_Far`: 632 triangles.
- `tail3.py` builds, `render3.py` draws and `check3.py` measures.

## The wood, changed on 24 December

**Two pieces lie loose by the old ashes and eight lie under the bed** (SYS-FINDS-2). The Lead has changed this since; see S4.

- The marks in the files are `PLACE_Wood_Loose_1` to `2` and `PLACE_Wood_UnderBed_1` to `8`.
- My older plan, four inside and four outside, is still there as `PLACE_WoodOther_...`. **Use only one of the two.**
- The loose pieces lie about 1.1 m from the middle of the fire. I did not test whether they catch if he lights it first.
- The bundle is not tied in the picture, and the ashes still glow there. In the game they must be cold.

![wood](wood.jpg)
