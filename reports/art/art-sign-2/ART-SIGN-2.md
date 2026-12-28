# ART-SIGN-2: the wing lies low, the camp is half buried, and all three finds have a far version

**Changed on approved pieces:** the torn wing and the soldier's camp have new shapes, as the Lead asked. The crate under the chute is the same model as before.

- **Torn wing:** it lies on the snow with one end about 2 m up. It no longer stands like the small wreck's fin.
- **Dead soldier's camp:** snow has piled against the windbreak on the wind side, up to about half its height. The camp stands on a 5 degree slope.
- **Far versions:** one for each find.

![sheet](sheet.jpg)

*Blender, not the game. Day light. The two small pictures are cut out and made 4 times larger.*

## Cons first

1. **The wing is harder to see now.** At 40 m it is about 54 pixels tall on a 1080 screen. The standing one was 76. From its worst side it changes 608 pixels, and before it was 858.
2. **The camp is still the lowest find,** about 45 pixels tall at 40 m. A small rise can hide it.
3. **From behind, the camp is mostly a snow heap** with a strip of dark cloth on top. He should come from the open side or from the side.
4. **The far versions save little.** The camp's far file has 412 triangles, and the near camp with its soldier, bag and case has about 1,680 without the fire. The chute goes from 507 to 459 only. The wing goes from 387 with its bag to 137.
5. **The far versions switch far out:** 60, 100 and 120 m. Nearer than that the change shows.
6. **The camp's cloth is solid now.** In the first version it was not, so it stopped no wind. How much wind it stops in the game is not tested.
7. **The camp must be turned to the wind.** The snow side (`+Y` in the Blender file) faces where the wind comes from.
8. **None has a light,** so they still do not work at night.
9. **Nothing was tried in Unity.**

## How well they show, day fog

A pixel counts when it is 3 or more grey steps off the same picture without the find. Screen 1920 x 1080, seen from 8 sides.

| Pixels changed, worst side to best side | 40 m | 80 m |
|---|---|---|
| Wing | 608 to 2,588 | 173 to 644 |
| Camp | 1,035 to 2,537 | 192 to 616 |

I did not count at 120 m this time, and I did not test with a hill behind.

## Where to switch to the far version

I compared near and far from 16 directions in day fog. The number is the worst patch, in grey steps. Over 3 can be seen.

| Find | 60 m | 80 m | 100 m | 120 m | Switch at |
|---|---|---|---|---|---|
| Crate and chute | 2.6 | 1.2 | 1.0 | - | **60 m** |
| Wing | 7.6 | 3.8 | 1.7 | - | **100 m** |
| Camp | - | 6.2 | 3.8 | 2.6 | **120 m** |

The camp at 100 m fails from one direction of the 16.

## Files

`ArtSource/Props/SmallSigns/v02/fbx/`

| File | Triangles | Snow |
|---|---|---|
| `Sign_Wing2` | 105 | 144 |
| `Sign_Wing2_Far` | 137, with the bag | near snow stays on |
| `Sign_Chute_Far` | 459, with the crate; the near model is `v01/fbx/Sign_Chute` | near snow stays on |
| `Sign_Camp2` | 190 | 286 |
| `Sign_Camp2_Far` | 412, with soldier, bag, case and burnt logs | near snow stays on |

- **Keep the near file's snow part drawn at every distance.** The far files have no snow.
- The near files hold `PLACE_` points for the soldier, bag, case and fire. The far files have them built in, so hide the placed ones at the switch.
- `COL_` parts are the solid shapes.
- `signs2.py` builds. `render_signs2.py` draws, counts and tests the far versions.

## A fault in my test pictures

The burnt campfire was drawn without fog in my earlier pictures. I fixed it and counted ART-SIGN-1's camp again. The numbers move by 3 pixels or less. I also drew look N of the small wreck again at night: it looks the same.

## Added after the Checker's read (24 December)

- **The snow heap behind the camp is not solid in these files.** It is up to 1.49 m high, and he would walk into it. The files of ART-SIGN-3 (`v03`) fix this for all three finds.
- **The snow covers 55 to 76 % of the standing cloth** over most of the width, not "up to about half".
- **The wing's highest point is 2.63 m** above flat ground, not "about 2 m".
- **At 120 m the Checker counted** 82 to 278 pixels for the wing and 57 to 274 for the camp. The first camp had 106 at its weakest, so the new one is fainter there.
- **The camp was tested on 5 degrees only.** ART-SIGN-3 has it on 12.
