# UI-STATE-1: state row, version 1

Approved by the director on 12-23 with two changes, both done here: no names in the row, and a detailed list in the inventory. The injector moved to the bottom right the same day, see [UI-HUD-1](../ui-hud-1/UI-HUD-1.md). Corrected on 12-23 after the check in `reports/qa/ui-state-1/CHECK.md`: section 2 is redrawn on the real inventory.

**Built so far:** the row, in the playground on Coder 6's branch (`bf2bfdd03`, FOOD-1), off by default. The list is not built. Checked against locks: nothing there covers this.

## Cons

- He must learn four glyphs. Their names are only in the inventory.
- The snowflake on Fed cold can read as "you are cold".
- In the list, "faster" does not say how much.
- The pack as built is light grey and the list is dark. They do not match yet.
- Up to three lines is a lot of text at once.
- The row still looks like Valheim. That is the choice for now.
- The list takes the left side, and the by-hand box has the right. Clothes and pack gear have no place yet.
- On a phone-size picture the small line in the list is hard to read.

## 1. The row

Picture: [1_state_row_v1.png](1_state_row_v1.png). All sizes are px at 1920 x 1080, and scale with the screen height.

**The tiles, left to right**

| Tile | Glyph | Colour | Countdown | Shows while |
|---|---|---|---|---|
| Fed hot | `glyph_fed_hot`, a bowl with steam | orange | yes, from 1:30 | a hot meal lasts |
| Fed cold | `glyph_fed_cold`, a bowl with a snowflake | pale | yes, from 0:45 | a cold meal lasts |
| Heated | `glyph_flame` | orange | no | a fire gives him 1 degree or more, as built |
| Sheltered | `glyph_roof` | pale | no | he stands under a roof, as built in the playground |

- Fed hot and Fed cold share one place. He has one meal at a time. They differ by shape, not only by colour.
- **Sheltered in the real cold rule** is a scale from 0 to 1, not yes or no. My start for the night scenes: show it from 0.5. Not tested.
- The times are for a tin, from SYS-FOOD-2. Other meals last longer. Read them from the game, do not write them into the UI.

**Place and size**

| Part | Value |
|---|---|
| First square | 40 from the left, top at 912 |
| Square | 64 x 64, corner radius 4 |
| Square to square | 76, left edge to left edge |
| Glyph | the PNG covers the whole square, tinted |
| Countdown | 22 px, centred under the square, middle at y 993, written `1:12` |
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
| Text outline | 2 px, near black, 85 %, slightly soft. This makes it read on snow |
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

**One switch from the start:** numbers on or off. With numbers off, the colour in the square sinks instead (end of the picture page).

## 2. The list in the inventory

Picture: [2_inventory_detail.png](2_inventory_detail.png)

**The words**

| Name | Time | Line |
|---|---|---|
| Fed hot | yes | +4 degrees, stamina and health return faster |
| Fed cold | yes | Stamina and health return faster, no warmth |
| Heated | no | A fire warms you. Warmer heals faster |
| Sheltered | no | Less wind, so you lose warmth slower |

- For 5 s after a hurt, fire and food heal nothing, but these lines stay the same. The plus beside the life bar says it, see [UI-HUD-1](../ui-hud-1/UI-HUD-1.md).
- The degrees come from the meal: +4 for a tin and an officer's ration, +2 for a ration bar.
- "Warmer heals faster" needs the warmth rule. The director said yes to it on 12-23. It is built in the playground.

**The numbers behind "faster"** (SYS-FOOD-2)

| Meal | Hot | Cold | Health while fed |
|---|---|---|---|
| Tin | +2 stamina a second | +1 | 0.4 a second |
| Ration bar | +1.5 | +1.5 | 0.4 a second |
| Officer's ration | +2 | +1 | 0.4 a second |

They are not on the screen, because "0.4 health a second" means little to a player.

**Place and size**

| Part | Value |
|---|---|
| List plate | 40 from the left, top at 516, 565 wide. The top is level with the top of the pack |
| Height | 88 for each state |
| Square | 64, the same one as in the row, 12 from the plate's edge |
| Name | 24 px, 90 from the plate's left |
| Time | 24 px, against the right side, 16 from the edge |
| Line | 20 px, colour 176, 186, 197, under the name |

- The order is the same as in the row.
- The small row hides while the inventory is open. The list replaces it.
- The time keeps counting in the list.
- Tab opens the pack and the list together.
- The pack never moves, with or without states.
- No state, no list.
- The injector has no line here. Its square stays at the bottom right while the inventory is open, and he sees the item in his pack.

**The pack in the picture is the built one**

I was wrong before: the survival game has an inventory. It is `Inventory/Inventory.cs` and `Loop/LoopInventory.cs` on the coder branches. I read it at `bf2bfdd03`. Its numbers are for 1280 x 720, so here they are 1.5 times larger.

| Part | At 1920 x 1080 |
|---|---|
| Bar | 10 places, keys 1 to 0, left 588, top 915, 744 wide |
| Pack | 20 places, 5 wide and 4 high, left 763, top 516, 393 x 354 |
| One place | 69 x 69, 75 from edge to edge |
| By-hand box | left 1179, top 687, 405 x 183 |
| Free area left of the pack | 723 x 354. The list takes 565, so 158 stay free |

- An item is its name and its count, as built. There are no item pictures yet.
- The stacks follow the code: 20 matches, 20 kindling, 50 sticks where the wood rules are on, 5 of most others.
- The items are examples.
- The two by-hand rows show only their names here. In the game they also say what they need.
- **Later:** the pack in the same dark colours as the list. Only the colours change. The last picture on the page shows it.

## On his body

- **Stays:** the heater ring, for warmth.
- **Gone:** the meal line, the ammo lines and the injector tubes.

## What is real and what is drawn

- **Real:** the places and his body are game stills.
- **Put together by me:** his body and Art's heater pack, placed in the scenes.
- **Drawn by me:** the row, glyphs, list, pack, bar and by-hand box. The last three copy the sizes and greys in the code. The life bar is my copy of the one in the game.
- **No still of him inside a shelter.** The "as if under a roof" picture shows him outside.
- **Left out:** the whole-screen pictures of the row do not show the gun block, though he holds a rifle.
- **Not tested:** the fades, the blink and the 1 s wait are my starting numbers. Nothing was seen in motion, and nobody new has been asked what the glyphs mean.

## Files

- Glyphs, white on clear, 256 x 256: `glyph_fed_hot.png`, `glyph_fed_cold.png`, `glyph_flame.png`, `glyph_roof.png`
- Font: `reports/ui/ui-ammo-2/_fonts/B612-Bold.ttf`
- Script: `tools/ui-mockups/ui_state_1.py`
- Earlier versions are in git: with the injector in the row at `b6823d2e9`, names in the row at `a7aa391aa`, the five looks at `860594051`
