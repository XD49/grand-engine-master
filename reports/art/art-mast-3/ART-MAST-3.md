# ART-MAST-3: the mast's cloth, readable from its end

**Proposal.** It changes the 16 m mast with cloth that is on the director's card. That mast's files are not touched. All pictures are Blender, not the game.

- **Two crossed cloths (my pick):** the same torn cloth, plus a second one on its own stay cable, at a right angle to the first.
- **Wound sheet:** no sail. One torn sheet wound round the upper mast.

![close](close.jpg)

**Corrected again 24 Dec: swap this mast to its far file at 260 m from the mast.** From 16 directions, 240 m still fails from one (3.4, limit 3). At 260 m the worst is 2.0 (the Checker's number). ART-MAST-4 breaks the tent look. My table below measured 210 m from the cliff's foot, which is about 11 m further from the mast. Measured again from the mast itself, all the way round, it fails at 210 m.

## Cons first

1. **From one corner the two cloths look like a tent.** That is the view turned 45 degrees, and also 22 and 247. A player may expect a shelter there.
2. **It is no louder than the single cloth's best view.** It only removes the bad view. At 300 m it is still a small mark on the skyline.
3. **It needs more room.** Each cloth's stay cable meets flat ground about 15 m from the mast, on two sides. If the ground drops there, the cable ends in the air.
4. **In the view turned 90 degrees the new stay runs over the hand way.** The cloth's lowest corner is 2.9 m above the mast's foot. The Level Designer should turn the mast so no stay crosses the path.
5. **Two hanging cloths now need to sway,** not one.
6. **The cloths and stays have no solid shape,** as before.
7. **It costs more:** 1,422 triangles near instead of 1,248, and 516 far instead of 348.
8. **The fog counts are from four directions,** 45 degrees apart. The far file is now measured from eight.
9. **Not tried in Unity.**

## My pick

Two crossed cloths. The Level Designer no longer has to aim the mast at the crash. They only have to find room for the stays.

The wound sheet needs no extra room, but it is weak. From its end it is only 15 % stronger than the single cloth, and from the front it loses almost half.

![fog](fog.jpg)

## Measured, day fog

Same rule as ART-MAST-2: a pixel counts when it is 3 or more grey steps off the same still without a mast. "Turned 90" is the single cloth seen from its end.

| Pixels changed | Turned 0 | 45 | 90 | 135 |
|---|---|---|---|---|
| One cloth, 300 m | 445 | 399 | **239** | 396 |
| Two crossed, 300 m | 443 | 571 | **465** | 450 |
| Wound sheet, 300 m | 257 | 291 | **276** | 315 |
| One cloth, 400 m | 260 | 233 | **131** | 232 |
| Two crossed, 400 m | 256 | 333 | **260** | 263 |
| Wound sheet, 400 m | 158 | 170 | **150** | 176 |

The two crossed cloths are 20 to 21 steps darker than the sky at 300 m, and 17 at 400 m, from all four directions.

![whole](whole.jpg)

## The far version, and a fault in the old one

**The far file of ART-MAST-2 is over the limit from 10 of 16 directions** (the Checker's count). I had measured only one direction then. Turned 90 degrees at 210 m, its worst patch is 4.5 grey steps. The limit is 3. Its upper bars did not follow the near model's bars.

The new far file has the near model's own bars.

Measured from the mast, eight sides, 45 degrees apart (`ring3.py`):

| Worst patch of the eight (limit 3) | 210 m | 240 m | 270 m |
|---|---|---|---|
| One cloth, old far file | 4.5 | 3.8 | 3.0 |
| Two crossed, new far file | **3.9** | **2.8** | 2.3 |

The first test, 210 m from the cliff's foot, about 221 m from the mast:

| Worst patch (limit 3) | Turned 0 | 45 | 90 | 135 |
|---|---|---|---|---|
| One cloth, old far file | 2.2 | 3.0 | **4.5** | 3.0 |
| Two crossed, new far file | 2.2 | 2.7 | 2.8 | 2.9 |
| Wound sheet | 2.9 | 3.6 | 3.1 | 4.6 |

- The wound sheet's far version is not good enough yet, so I did not write a far file for it.
- If the director keeps the single cloth, its far file needs the same repair. The tall mast without cloth probably does too, because it uses the same far bars. I did not measure that one.

![far](far.jpg)

## Files

`ArtSource/Props/CrashMast/v03/`

- `fbx/Crash_Mast_B_TX.fbx` and `_TX_Far`: the two crossed cloths. The near file has the steel, snow foot, `COL_` solid shape and `LIGHT_` point.
- `fbx/Crash_Mast_B_TW.fbx`: the wound sheet, near only.
- The cloth picture is `v02/tex/Tarp_Dark_128.png`, unchanged.
- `mast3.py` builds, `render_mast3.py` draws, `count3.py` counts, `sheet_mast3.py` makes the sheets.
