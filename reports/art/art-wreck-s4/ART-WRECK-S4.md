# ART-WRECK-S4: the small wreck with 10 pieces of wood and the light gun

![sheet](sheet.jpg)

*Blender, not the game. Nothing was tried in Unity.*

**Changed from version 3:** the places of the wood, the gun, and the ammo case, which moved beside the crewman. The wreck, its snow, its door and the crewman are the same.

**Corrected on 24 December, after the Checker.** The rag and the gun hung about 8 cm over the ammo case. They now lie on it. Take `Small_Wreck_T4.fbx` again; the snow and far files are the same.

**The director has since sent this wreck back.** He wants the whole aircraft designed first (ART-PLANE-1).

## Cons first

1. **The gun is small from the door,** at most about 60 pixels wide in a 1600 pixel picture. He sees a pale rag with something dark on it. The pictures marked "enlarged" show it three times bigger than he would see it.
2. **I read "light gun" as the pistol,** as SYS-FINDS-2 does. No coder has confirmed it for the crash world, where the code has only the rifle. Until then a rifle magazine can lie on the rag.
3. **The wood outside is on the door's side only.** If he comes from the far side of the wreck, he sees none of it until he walks round.
4. **From 15 m down the hill he sees fewer:** 3 of the 4 on 11 degrees, and 2 on 15 and 20.
5. **If he misses the four outside, the night is not safe.** That is Systems' warning; they would have put 8 inside. Your split of 2, 4 and 4 stands here.
6. **The loose wood lies close to the fire,** 0.85 and 1.31 m from its middle. The Checker read the fire code: a fire under 200 kW does not light it.
7. **The ashes glow in my pictures.** In the game they must be cold when he arrives.
8. **The wood is a plain stand-in.** The game has its own.
9. **The three magazines, the second match and the kindling have no model or mark here.** SYS-FINDS-2 puts the match and the kindling in the bundle under the bed.
10. **The case stands only 5 cm from the crewman** (the Checker's measure).

## The ten pieces

| Where | How many | Marks |
|---|---|---|
| Loose by the old ashes | 2 | `PLACE_Wood_Loose_1` to `2` |
| Under the bed | 4 | `PLACE_Wood_UnderBed_1` to `4` |
| Outside, in front of the broken end | 4 | `PLACE_Wood_Out_1` to `4`, with the slope in the name |

- The old second set (`PLACE_WoodOther_...`) is gone. I opened the exported files and checked.
- The outside marks are in the snow files, because the wood lies on that snow.

## The light gun

- It is the project's pistol, 244 triangles, with a new rusted, scratched and frosted picture.
- It lies on a pale rag on the closed ammo case, beside the crewman. Without the rag it disappears against the dark steel.
- Its mark is `PLACE_LightGun`. The rag is in the wreck file, 16 triangles, and needs a plain pale material, `Rag_Pale`.
- No light was put on it.

## Checked

- **He fits everywhere** with the wood and the moved case in place. He needs 0.39 m on each side of his middle. The tightest way is 0.46 m, to the locker.
- **All four outside pieces are in sight** on 3, 11, 15 and 20 degrees from three places: 8 m before the door, 4 m before it, and the foot of the ramp.
- Triangles are the same as in version 3: wreck 1,368, snow 412 and 32 in the door, far 632.
- Slopes, wind, roof hole and far swap were not measured again. The numbers in [ART-WRECK-S3](../art-wreck-s3/ART-WRECK-S3.md) still apply, but the wind was measured with the case in its old place.

## Files

- `ArtSource/Props/SmallWreck/v04/fbx/`: `Small_Wreck_T4`, `Small_Wreck_T4_Snow_3deg`, `_11deg`, `_15deg`, `_20deg`, and `Small_Wreck_T4_Far`. Use these instead of v03.
- The gun: model `ArtSource/Props/Pistol/d0_256_A/PistolA_d0_256.fbx`, picture `ArtSource/Props/Pistol/worn_v01/LightGun_Worn_256.png`.
- `tail4.py` builds, `render4.py` draws, `check4.py` measures.
