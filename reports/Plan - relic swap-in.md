# Plan: put the relic into the game (waiting for approval)

Branch `night/engine-draft1-unity`. Nothing here is built until the director says yes.

## Goal
Replace the graybox engine block in the Graybox scene with the director's relic: four copies of the south arm, a quarter turn apart. The game rules stay exactly as they are.

## What changes
1. **The look.** In `EngineCore.Make`, stop building the plinth, pillars, crown, walls, mouth panels and core box. Instead, build the four arms. The arm-building code moves out of `RelicPreview` into one shared maker, so the bench scene and the game use the same code. Each arm gets a `RelicRig` that reads the engine's rev and fire tier, which it already does. All four arms share the one engine for now.
2. **What stays the same.**
   - The 31×31 footprint, the grid, belts, inserters and the engine window.
   - Raids, side opening and every number in Tune.
   - The relic sits at ground level like the belts, so the 1.6 m plinth is gone.
3. **The old block's signals get new homes.**

| Signal | Was | Becomes |
|---|---|---|
| Side open or closed | orange rim on the plinth | a thin glow strip along each side's pipe ends (orange = open, dark = closed) |
| Heat glow and light | glowing core box | glow in the centre beam pit, with the light moved there |
| Core pulse | core box shakes | dropped: the crank and flames already show it |
| Catalyst sockets (6) | spheres on the crown, 17 m up | a ring around the beam pit |
| Fire bursts | 9.6 m up the south face | the beam pit |

## Mouths: any mouth, anything
Today every tile along an open side's outer row already works as a mouth. An inserter or belt there can:
- put in coal, ore or parts;
- take bars out.

Filter inserters do the sorting. That is the "any mouth, anything" rule, so **no rule change is needed**. The pipe bundles are the art for it. The middle 5 tiles of each side (the lever box, with no pipes) also work under this rule. We can narrow it down later, when you decide.

## How I'll check it
- Extend the batch render to shoot the Graybox scene from the top-down and 3rd-person views, plus a burn in progress.
- Check that the player still reaches the engine from every side, and that belts and inserters still line up with the pipe ends.
- Check that the raid walls still sit outside the platform.
- Play a short run, or run the bot if it works in batch mode. Report anything that broke, with pictures.

## Not in this step (later, each with its own plan)
- The x-ray section cut, and the camera glide on F.
- Running each side on its own.
- The lever box doing anything.
- `Mouth_S_n` names, so code can find each pipe end.
- Real steel textures.
