# UI-KIT-1: the build menu, and the test panel behind F12

Pictures only. Nothing was made or run in Unity.

# 1. The build menu

![The build menu](1_build_menu_1080p.png)

## Cons first
- **Keys the game does not have:** 1 to 0 for the piece, and the mouse wheel for the material. Today only B exists: it steps through the pieces one by one.
- **The combined world has no building at all yet.** The build code runs only in the test scenes. Coder 4's wall branch for the crash world is not merged.
- **It changes something approved.** While he builds, the ten pieces stand in the ten places of the item bar. When he leaves with B, his things are back. This is a proposal.
- While he builds, he cannot see or use the things in his bar.
- Ten places are all used. An eleventh piece needs a second page.
- Small pictures of floor and roof look alike. The place (6 and 7) tells them apart, and so does the ghost.
- The wheel may clash: the older code for carried wood reads it too, in a test bench. A coder must check.

## How it works
1. **B:** the bar turns into the build menu. B again: his things are back.
2. **1 to 0:** the piece. The white frame moves to it and the ghost changes.
3. **Mouse wheel:** the material. The strip over the bar shows wood, bolted steel or concrete. All ten pictures change.
4. **Left click** sets the piece, **right click** takes the aimed one back, **R** turns a stair. These three are as in the build.

**The same place is always the same kind of piece.** 1 is a wall in every material, 6 is a floor. His fingers learn it once.

![Answers](2_build_answers.png)

## What he reads in one glance
Which piece, which material, and the price at the ghost.

## What each action shows and sounds like
| He does | He sees | He hears |
|---|---|---|
| Opens with B | The strip rises, the ten pictures change | A light rattle of metal |
| Picks a piece | The white frame moves, the ghost changes | A soft click |
| Picks a place with no such piece | The hatched picture blinks twice, the frame stays | The refused thud |
| Turns the wheel | The strip's frame moves, the pictures change | A rattle, a different one for each material |
| Sets it | The ghost becomes the piece | A knock of that material |
| Has too little | Grey hatch and 1/3 on the plate (approved, UI-BUILD-COST-1) | The refused thud |

Sounds are described, not made. The blink is described, not drawn.

## Which pieces are in
| Place | Wood | Bolted steel | Concrete |
|---|---|---|---|
| 1 | Wall | Wall | Wall, short |
| 2 | none | Wall with window | none |
| 3 | none | Low wall | Solid block |
| 4 | none | Doorway | Doorway |
| 5 | none | Post | Pier |
| 6 | Floor | Floor | Floor |
| 7 | none | Roof | Roof |
| 8 | Stair | Stair | Ramp |
| 9 | Ammo box | the same | the same |
| 0 | Stone slab | the same | the same |

Wood shows only what the build code has. The 8 m test slab is left out.

## What I left out, and why
- **The corner:** in the build code, corners form by themselves where walls meet.
- **The machines' own works** (heart, stack, melt pot, press, intake, channel floors): they are the daughter's. My reading, not a decision.
- **The two-cell walls:** the short wall does the same job.
- **Names of pieces:** the picture and the ghost say it.
- **How much steel and concrete he has:** nobody has said what he pays with. Only the sticks are counted.

## Open, not for me to decide
- The price of steel and concrete pieces, and what he pays with. The plate shows "?".
- When steel and concrete become available. The picture shows all three open. An older decision has the order wood, stone, steel. The kit has concrete instead of stone.
- The build code sets only pieces one cell wide. The concrete doorway is 4 cells, and block, floor, roof and ramp are 2 x 2.
- The heights differ too. The build's wall is 1 m and he stacks them. The steel wall is 2 m in one piece, the short concrete wall 3 m, the pier and the concrete doorway 4 m.

# 2. The test panel behind F12

![The test panel](3_test_panel_1080p.png)

## Cons first
- **The build has no raid levels and no enemies by place.** Two of the five rows can do nothing until both exist.
- **F12 already does something:** it shows test text and switches the test keys on. I would let F12 open this panel in place of the text. That needs the Lead's word.
- **Then the old switch needs a new home.** The fire's words, the test text and the Alt test keys all wait for it, in about 30 places in the code. My proposal: a sixth row, "Test text and keys", On or Off. It starts Off, and it stays as he set it when the panel closes. **This row is not drawn.** Alt+R, Alt+F5 and Alt+F9 work without it, as now.
- While the panel is open the mouse is free, so he cannot look round or shoot. He closes it to fight, and the raid goes on.
- A new seed loads the big world again. How long that takes is not measured.
- It covers the snow at the lower left. On a narrower screen it comes close to his body.

## The five rows
1. **Raid:** Start or Stop. While it runs, the row counts the wave and the machines alive.
2. **Start level:** minus and plus. No highest level is drawn, because none is decided. It is locked while a raid runs.
3. **Enemies of:** Here, or 1 to 4. Here = where he stands. The four tiers of the world are decided. That each tier has its own set of enemies is my reading: the decision says only that the place, by distance, sets which machines come.
4. **Time:** a line he drags over 24 hours.
5. **Seed:** he types a number, then clicks New world. A click by mistake on the number changes nothing. While he types, the item bar must ignore the number keys, or it picks things too.

![Answers](4_test_answers.png)

- **Stop** means what it means in the code now: no new wave, and the living machines hunt what is near, then leave.
- **Ten seeds are refused by the build** (8, 12, 20, 21, 25, 26, 30, 35, 38, 40). He hears the refused thud and the old number comes back.
- Every click has one plain click sound. Start and Stop change their word at once.

## What he reads in one glance
Is a raid running, and at what level it starts.

## What I left out, and why
- Wave pace, number of machines and lose-sight time: they were in the earlier idea for this mode, but not in this order. They would be more rows of the same kind.
- Start points (thaw, core taken) and quick restart: same reason.
- Alt+R, Alt+F5 and Alt+F9 stay as they are.

# What is real
- Both worlds are one real still of the combined world. The HUD on it is the game's own.
- The steel and concrete pieces are Art's models from `TwoSides_Kit_v03.blend`, not changed. I rendered them and laid them in with a shadow.
- The wood pieces, the box and the slab are grey boxes of mine, after the build's shapes.
- In the game the ghost stands at the crosshair. In the picture it stands to the right, because the fire is in the middle of the still.
- 8 sticks, level 3, 13:00, seed 7 and 9, wave 4 and 13 alive are examples. The 3 sticks for a wood wall are the build's price.
- Night was not drawn.

Scripts: `tools/ui-mockups/ui_kit_1.py`, `ui_kit_1_render.py`. The renders in `_stills` are not in git (27 MB); the second script makes them again.
