# UI-STATE-1: state row, version 1

A plain, familiar row first, as the director asked on 12-23. Nothing is built. Checked against locks: nothing there covers this.

The five earlier looks are dropped. They are in git at `860594051`.

## Cons

- It looks like Valheim. That is the choice for now.
- Four names is a lot of words for our quiet screen.
- Fed shows for the whole meal, so the corner is rarely empty after eating.
- When one state ends, the ones to its right move over.
- On a phone-size picture the names are hard to read.
- Names need translating later. A longer word will not fit the 112 px spacing.

## The spec

Picture: [1_state_row_v1.png](1_state_row_v1.png). All sizes are px at 1920 x 1080, and scale with the screen height.

**The tiles, left to right**

| Tile | Glyph | Colour | Countdown | Shows while |
|---|---|---|---|---|
| Fed hot | `glyph_pot` | orange | yes, from 1:30 | a hot meal lasts |
| Fed cold | `glyph_pot` | pale | yes, from 0:45 | a cold meal lasts |
| Heated | `glyph_flame` | orange | no | a fire warms him |
| Sheltered | `glyph_roof` | pale | no | the cold rule counts him as sheltered |
| Injector | `glyph_tube` | pale | yes, from 0:15 | he must wait for the next one |

- Fed hot and Fed cold share one place. He has one meal at a time.
- The times come from SYS-FOOD-2 (tin, injector). Read them from the game, do not write them into the UI.

**Place and size**

| Part | Value |
|---|---|
| First square | 40 from the left, top at 888 |
| Square | 64 x 64, corner radius 4 |
| Square to square | 112, left edge to left edge |
| Glyph | the PNG covers the whole square, tinted |
| Name | 20 px, centred under the square, middle at y 966 |
| Countdown | 22 px, centred, middle at y 991, written `1:12` |
| Life bar, as now | 40 from the left, top at 1016 |

The row keeps its place when the life bar is hidden.

**Colours and backing**

| Part | Value |
|---|---|
| Square | 14, 16, 19 at 86 % |
| Square edge | 1 px, 96, 104, 114 at 80 % |
| Orange | 232, 138, 40 |
| Pale | 190, 208, 224 |
| Text | 228, 234, 240 |
| Text outline | 2 px, near black, 85 %, slightly soft. This is what makes it read on snow |
| Dark night | glyphs and text at 80 % brightness |

**Type:** B612 Bold, as a stand-in. The game's font is not picked yet.

**When it shows**

- A tile is there while its state is true. It appears and goes with a 0.2 s fade.
- No state, no row.
- When one goes, the rest close up to the left.
- Heated and Sheltered wait 1 s before they change. If not, they blink at the edge of a fire or a roof.
- In the last 10 s, the Fed tile blinks slowly, once a second.
- A new meal restarts the countdown in the same tile.
- The countdown rounds up, so it never shows 0:00.

**Two switches from the start:** numbers on or off, names on or off. Then the later version needs no new work on the layout.

**Not in version 1:** wet, wind and blizzard. Each can be one more tile.

## Later, if he wants it less familiar

Picture: [2_later_less_familiar.png](2_later_less_familiar.png)
- **Numbers off:** the colour in the square sinks instead. Con: he sees about how much, not how many seconds.
- **Names off too:** con: he must know the glyphs by then.

## On his body

- **Stays:** heater ring = warmth, and the ammo.
- **Goes:** the meal line on the hood. The row has the meal.
- **The injector tubes on his arm** still show how many he carries. The wait is now in the row.
- Nothing new goes on the body for this.

## What is real and what is drawn

- **Real:** the places and his body are game stills.
- **Put together by me:** his body and Art's heater pack, placed in the scenes.
- **Drawn by me:** the row and glyphs. The life bar is my copy of the one in the game.
- **No still of him inside a shelter.** The "as if under a roof" picture shows him outside.
- **Not tested:** the fades, the blink and the 1 s wait are my starting numbers. Nothing was seen in motion.

## Files

- Glyphs, white on clear, 256 x 256: `glyph_pot.png`, `glyph_flame.png`, `glyph_roof.png`, `glyph_tube.png`
- Font: `reports/ui/ui-ammo-2/_fonts/B612-Bold.ttf`
- Script: `tools/ui-mockups/ui_state_1.py`
