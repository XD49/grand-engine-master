# UI-BUILD-COST-1: what it costs, while he places it

![What it costs](1_what_it_costs.png)

## Cons first
- One more thing in the middle of the picture, and it moves with the ghost.
- For the lean-to the 24 pieces of the line are too small to count. He reads the number.
- The grey ghost is the same for a bad place and for too few sticks. The white bar on the plate tells them apart.
- Why a place does not fit is still a line of text in the game. That is a job of its own.

## A fault in the game now
- **The ghost stays green when he has too few sticks.** When he picks a piece with B, a line of text gives the price and what he has. Then the ghost says yes anyway, and the click says no (`GridBuild.cs`, `Left()`, on `survival/one-1`).
- **The game shows red for "does not fit".** A lock of 2 December says dim steel grey with a hatch. That lock is from the old factory game.

## Question for the director
- Does the grey hatch for "cannot be built" still hold? I drew it as if it does.

## My pick: 1, the price by the ghost
- He has enough: a stick and the price. Wall 3, floor 2, lean-to 24.
- He lacks some: "1/3", a white bar on top, and the ghost turns grey with a hatch.
- One short piece of the line for every stick. The empty ones are what he lacks.
- The other pieces work the same: stair 3 sticks, ammo box 2, stone slab 3 stones with a stone on the plate. The stair's price is still open.
- It is the approved plate of the F prompt, with a stick in place of the key.

## The other one
- **2, always above the item bar:** the middle stays free, but he has to look down for every piece, and it covers his body.

## What is real
- The worlds are real game stills with the old body. The painted-out test words left smears.
- The green wall ghost is the game's own.
- The floor ghost, the lean-to ghost and every grey ghost are drawn by me.
- The lean-to's shape is the one in the code since 13 December (`LeanTo.cs`): 21 real pieces of wood. The price of 24 sticks is newer, so the shape may change.
- The night picture is a day still that I darkened.
- Contrast: number 10, pieces 7 by day and 10 at night.

Whole screens: `2_*_1080p.png`. Script: `tools/ui-mockups/ui_build_cost_1.py`.
