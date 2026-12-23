# ART-HUD-3: the gun block taller and narrower, with the injector inside

**CLOSED 12-24. The director said no to A and to B. The gun block of the approved screen stays, with the injector above it.** Do not import `v04_gun`. Only the pack panel at the end of this report is in use.

Pictures are on an old still, not the game.

- Sheets: `1_gun_block_two_ways.png`, `2_four_lights.png`
- Full screens: `A_1` to `A_5`, `B_1` to `B_5`
- Places: `positions_gun_block.json`
- Metal: `ArtSource/UI/Hud3D/v04_gun/png/`, normal and `@2x`

## Cons first

- The gun part stands 75 px higher than today. That is where he looks for things on the ground to his right.
- The gun picture is hardly bigger: 122 px in A and 120 in B. It was 118. Being narrow costs that.
- One more column would make the gun 207 px wide. It would cover about 11,000 px more.
- When he puts the gun away, the injector jumps to the corner.
- A: on countdown the injector picture shrinks from 50 to 38 px.
- B: the injector lies down in the strip but stands in the corner.
- B: the small screen is empty while the injector is ready.
- B: the gun and the spare magazines are close together.
- The red number in B is right at our floor of 3.0. In A it is 3.2.
- The grey number while reloading is 2.9 to 3.1. It is pale on purpose.

## Covered screen, in pixels

| | gun in hand | injector on countdown | no gun |
|---|---|---|---|
| Today | 27,032 | 29,216 | 4,762 |
| His sketch, my measure of his lines | 45,652 | 45,652 | not drawn |
| A, step | 27,304 | 27,304 | 5,675 |
| B, strip on top | 21,684 | 21,684 | 5,675 |

- A covers the same as today. It is 40 % less than the sketch.
- B covers 20 % less than today. It is 53 % less than the sketch.
- His sketch is 380 px wide. A is 219 and B is 144.

## What is the same in both

- The top is at 930, the line of the state row. The left edges are on the 75 px columns.
- Nothing stands above the block any more. The line at 894 is gone on the right.
- The rounds number, the spare count and the injector count keep their approved size.
- Reloading: the old number goes grey and a bar fills. This is the rule from UI-HUD-1.
- No gun in hand: only the injector is left, one 75 px square in the corner.

## My pick was A (written before his no)

- It is his sketch.
- The injector has its own place and a bigger picture.
- It costs no more screen than today.
- B is the pick if covering less matters most.

## Also in this change: the real pack panel

- `v03/png/pack_panel.png` is now 3 rows of 10, 756 x 384, as the UI Designer asked.
- `hud3.py` now uses `ui_pack_30.py`, so the pack and the stamina glass come from one place.
- `reports/art/art-hud-2/` still shows the old pack of 6 rows of 5.
