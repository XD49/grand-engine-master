# UI-NEEDS-1: what the first clothes still need

For CLOTHES-CRAFT-1, asked for by Coder 4. Drawings only. **Not approved yet: it is new on the approved HUD, so it is a proposal.** Nothing approved moves.

![the row](1_needs_row.png)

## Weak points first

- The game has no such row today. It has a line of text at the bench.
- The first time it can be read as "make a bench out of a coat". The coat in front has to teach it.
- The wood counts what lies on the bench, not what is in the slots below it.
- The cloth and the dead wood pictures are my stand-ins. Art has not made them.
- The wood need is the bench of 4 pieces, as Coder 4 gave it. The bench of 12 sticks would need the stick picture and 12 short pieces in the line.
- The snow, the body and the man are my scene, not a game still.

## My pick: one need at a time

| Moment | The row shows |
|---|---|
| Cloth is missing | coat, cloth, 0/3 to 3/3 |
| Cloth is enough | 3/3 stays for 1 second, then the wood |
| Wood is missing | coat, dead wood, 0/4 to 4/4 |
| Bench already built | the wood is left out |
| Ready | coat and bench, no number |

- It shows when a number changes, or when he looks at a cloth, a frozen body, the bench or its ghost.
- It stays 3 seconds after the last change or look, then fades in half a second.
- It does not show while the pack is open, while he aims, or once the clothes are made.
- No words. The hold F prompt stays beside the thing in the world.

## For Coder 6 (px on 1920 x 1080, anchor centre bottom)

| Part | Left | Top | Size |
|---|---|---|---|
| Coat tile | 838 | 876 | 67 x 67 |
| Need plate, the plate of UI-BUILD-COST-1 | 911 | 876 | 171 x 52 |
| Its line, one short piece for each | 911 | 928 | 171 x 15 |
| Ready: coat tile, bench tile | 890, 963 | 876 | 67 x 67 each |

- Item picture in the plate: 42 px, 8 from the left and 3 from the top. In a tile: 51 px, 8 from both.
- Number: B612 Bold 32 px, middle at 112 from the plate's left and 25 from its top. White 228 234 240. Always both numbers, "2/3".
- Line: pieces 7 px high from 56 below the plate's top, 7 in from each side, 3 px between them. Full = white, empty = 74 80 88.
- It ends at 943. The message line begins at 952, so both fit.
- Pictures: `reports/ui/ui-frame-1/_items/cloth.png`, `deadwood.png`, `coat.png`, `bench.png` (276 px).
- Contrast of the number: 9.8 by day, 10.9 at night.

## The other two

- **Both needs together:** he sees the whole price at once. But it is almost twice as wide, and the wood tells him nothing before he has the cloth.
- **At the right edge, over the gun:** the middle stays free. But the pick-up list of UI-DROP-1 wants the same place.

## For the director

One need at a time, in the middle over the slots: yes (my pick) or no?

Whole screens: [cloth by day](2_cloth_day_1080p.png), [wood at night](3_wood_night_1080p.png), [ready at night](4_ready_night_1080p.png).
Made by `tools/ui-mockups/ui_needs_1.py`. The two new pictures come from `ui_frame_1_items.py`.
