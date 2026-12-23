# UI-LOOK-1: three looks for the approved layout

Director, 12-23: the layout of the whole screen is approved, the look is too clean. Here are three looks for the same layout. Nothing has moved, and the glyphs and sizes are the same.

**My pick: A, worn steel with old paint.** These are pictures only. Nothing is built.

## Cons first

**A, worn steel, old paint (my pick)**
- The plates are solid. They hide a little more of the world than today.
- Twenty small steel plates can look busy when the pack is open. I did not draw the open pack.
- Orange paint does not glow like heat.
- Steel panels are common in survival games.
- The gaps in the big number make it a little slower to read than today.

**B, cold tube**
- He has no screen on him. Nothing in the world explains it.
- The lines and the second picture soften the small numbers.
- It can look like a computer.
- It clashes with the locked scope style (see Locks).

**C, iced glass**
- Ice on the life bar already means cold. Ice on everything makes that harder to read.
- The red number is the weakest of the three.
- On white snow the plates lose their shape.
- The blur behind the glass costs a little every frame.

## Why A

- It is closest to the Frontier v01 pictures: dark, worn, bolted steel.
- The life bar in the game is already worn steel with ice. A makes the rest match it.
- The red number is as strong in the blizzard as it is today.

## Can he read it?

Contrast of the mark against its plate, measured on my pictures. 3 is the usual lowest for big text, 4.5 for small text.

| | today | A | B | C |
|---|---|---|---|---|
| Red rounds, blizzard | 3.7 | 3.7 | 4.6 | 3.4 |
| Red rounds, lowest of the four lights | 3.6 | 3.6 | 4.6 | 3.4 |
| Countdown, blizzard | 10.1 | 10.4 | 8.8 | 11.8 |
| Countdown, lowest of the four lights | 9.8 | 7.5 | 7.1 | 9.6 |

## Pictures

- [0_three_looks.png](0_three_looks.png): today and the three looks side by side, the numbers, the target picture
- [A_worn_steel.png](A_worn_steel.png)
- [B_cold_tube.png](B_cold_tube.png)
- [C_iced_glass.png](C_iced_glass.png)

Each look has a close-up, both corners at true size in four lights, and the whole screen in four lights.

## One thing I added

Each countdown has a small plate behind it, 64 x 24. Without it the white numbers stand on white snow with only a dark rim. The numbers are at the same place and size.

## If A is picked

- One steel texture, cut to each size. I used Art's `IndustrialSheet_Dry` at a quarter to a half of its brightness.
- The snow edge and the bolts are separate pieces. Only the gun plate has bolts.
- The chips are part of the glyph pictures.
- The red number, the magazine, the injector and all small numbers have no chips.
- The big number has stencil gaps in 0, 6, 8 and 9. These are cut into B612, our stand-in font, so they must be redone if he picks another.

## Real or drawn

- The white day, fire and dark scenes are game stills with my HUD on top. His body and gun are placed in by me.
- **There is no game still of a blizzard.** I made it from the fog still, whiter, with snow I drew.
- The plates darken and warm with the light by hand. In the game the HUD does not know the light yet.
- The life bar is my drawing of the one in the game, not a copy.
- I have not seen any of this moving. B's lines can flicker, and driven snow can hide more than a still shows.

## Locks

Checked against locks. A and C clash with none that I found. B is near the scope style of 2026-12-06: one bluish white glow colour, no typed text, no computer look. B needs red, orange and typed numbers, so picking it means changing that rule.

Script: `tools/ui-mockups/ui_look_1.py`
