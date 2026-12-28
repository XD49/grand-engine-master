# ART-SLEEPER-SITE-1: the first sleeper's place

**The siege playground has no sleeper model.** It is a grey box in a glass box. So I built a stand-in: a dead machine sunk to one side, ice up its face, a snow drift over its back.

![sheet](sheet.jpg)

*Blender, not the game. The fire is a flat stand-in flame.*

**Newer: [ART-SLEEPER-ICE-1](../art-sleeper-ice-1/ART-SLEEPER-ICE-1.md)** has the thaw in four stages, a low drift and a far version. Use its files, not the one on this page.

## Cons first

1. **The machine is my own guess.** The director has approved it as a stand-in for the first play. The real one is chosen later. Its low dome head comes from the raiders, so that it belongs to them.
2. **From 100 m it is fainter than the dead trees.** It is 24 pixels tall and 45 wide on a 1920 x 1080 screen, and pale from ice and snow. He sees a low lump between trees, not a machine. Lit, its core and fire are a small yellow spot there.
3. **The ice needs new code.** Today the game resizes a box for the ice. My ice has its own shape, so the game must fade it out instead.
4. **The drift at its back is a way onto the roof.** It is under 42 degrees up to about 1.6 m, so he walks that far. Then it rises at up to 63 degrees to the roof at 2.5 m. The machines may use it too; not tested.
5. **The five trees are placed by hand** for the picture, about 16 to 45 m away. The Level Designer expects 6 to 7 within 100 m.
6. **The ground is flat in my pictures.** The Level Designer's places have up to 4 degrees. The snow's edge goes 0.5 m down. I did not test a slope.
7. **Nothing was tried in Unity,** and there is no far version yet.

## What the siege playground has

Read from the code on `survival/one-1`, and from its pictures.

| Thing | Today | Here |
|---|---|---|
| The sleeper | Grey boxes, 3.2 x 2.4 x 2.2 m | **New stand-in**, 704 triangles |
| Its ice | One clear box, thinner as it thaws | **New stand-in**, 305 |
| Its core | A ball, 0.55 m, 1.2 m up in the face | The same place, behind a round steel window, 96 |
| The core on his back | A ball, 0.32 m | Not touched |
| The fire's place | 8 grey blocks in a ring, 2.2 m in front of the face | Same place. 8 half-sunk stones, made for the picture only |
| The fire and the wood | The game's own wood: a laid fire of 11 pieces, a pile of 8 logs | Our campfire and log pile models stand in for them |
| Snow on it | None | **New**, 469 |
| Dead trees | The game's own | Our dead tree model |

## For the coder

`ArtSource/Props/SleeperSite/v01/fbx/Sleeper1_StandIn.fbx`, 1,574 triangles in all.

- `Sleeper1`, `Sleeper1_Ice`, `Sleeper1_Core` and `Sleeper1_Snow` are separate, so each can change by itself.
- `CORE_`, `FIRE_` and `LOGPILE_Sleeper1` mark the places. They are the playground's own numbers, so the thaw and the take should not need new ones.
- `COL_Sleeper1` and `COL_Sleeper1_Snow` are solid. The body is 5.0 x 4.2 m and the snow 12.6 x 9.1 m.
- **The code still tests "inside the sleeper" with the old 3.2 x 2.4 m box** (`SwarmSleeper.cs`, line 110). That must grow with the model.
- Materials to make: `Ice_Clear` (see-through) and `Core_Glow`. The rest are the wreck's steel and the ground's snow.

## Decided on 24 December

- The first sleeper may stay hard to see from 100 m for the first play (Lead).
- This model is approved as a stand-in (director).
