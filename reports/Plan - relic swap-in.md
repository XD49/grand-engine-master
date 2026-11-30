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

---

## Approved and built (night of 2026-12-01)
The director approved the swap-in and added the x-ray cut, their Blender camera, the lever box and mouth names, all to be done without waiting. Commit `f17f125` on `night/engine-draft1-unity`.

### What's in
- **Relic in the game.** `RelicBuild.Make` builds the four sides for both the game and the bench scene; `EngineCore.RelicOn` (default on) keeps the old graybox path. Rules, footprint and numbers are unchanged. An invisible 31×31×3 m collider stands in for the old plinth. The crank stops when the engine isn't running.
- **Signals rehomed:**
  - The side open/closed strip runs along each edge in front of the pipe mouths.
  - The heat glow and its light sit in the beam pit.
  - The 6 catalyst sockets form a ring in the pit.
  - Fire bursts come from the pit.
- **Mouths.** Your pipes already end on whole tile columns, so I put `Mouth_S_1..20` at x = −12..−3 and 3..12, y = −14.44. Each has its origin on the opening floor, with +Y pointing out of the square. Script: `tools/blender/add_relic_mouths.py`. I re-exported the FBX. All four sides report 20 mouths. Rule: anything goes in or out at any tile of an open side (unchanged).
- **Lever box**, one per side at the outer end: south coordinates (1.5, 0, −15.0), with the player at z −16.2. That's the bot's existing engine spot. It has:
  - a throttle that follows the revs;
  - a gear lever that throws across the gate on every shift;
  - a lamp: dark = side closed, slow amber pulse = open and ready, hot and brightening with the revs = this side is running.
  Low-poly primitives for now; it can be modelled in Blender later.
- **Your camera.** "Camera ref" from your upload, now saved as `ArtSource/_RelicReference/director_relic_upload1.blend`: 14 mm lens, 104° horizontal field of view, at (−9.86, −15.12, 2.19) in Blender. In a burn at the engine (the old burn view, toggled with Y), the camera glides in perspective over 1.1 s to that pose on the side you stand at. It glides back out when you walk off or the burn ends.
- **X-ray section cut.** `Resources/Relic/Section.shader` (URP) cuts away the camera-side half of that arm's Block, StackBases and Stacks, through the bore centres. The exposed inside faces are lit in a cut colour (orange). Dark bore liners show the pistons running in their cylinders. The pistons, rods and crank stay whole. Pipes and deck are left uncut, to keep your framing.

### Checked
- **Batch bench renders** (`ArtSource/_RelicReference/unity_check/`): overview, your camera plain and cut, east side cut, lever box close-up, top view.
- **Graybox scene in Play mode** (`ArtSource/_RelicReference/game_check/`):
  - iso view with the relic;
  - burn → glide to your camera with the cut;
  - rev;
  - walk away → back to iso, cut off.
  No console errors.
- **Bot playthrough:** see the end of this file.

### Known and left for you
- Thin stray lines show at the deck edges in every view. They're in the model (thin faces in the `Deck`/`Pipes` meshes), not the code.
- The burn HUD panel at the top covers the stack tops in your framing. Moving the HUD is its own task.
- The cut colour (orange) and the lever box look are first passes. Steel textures are still placeholders.

### Bot playthrough (Graybox scene, Play mode, `BotPlayer.Run(8, 20)`)
The bot played 20 game minutes with no console errors and reached stage 3 (7260/18000 shipped).
- **Burns:** 23 (20 shipped, 2 flameouts, 0 meltdowns), 319 bars forged.
- **Belts and inserters:** the coal and iron lines fed through the south edge, and the output inserter pulled bars out.
- **Raids:** 5. The bot won 2 breaches, so 3 sides are open, and it lost 0 times. Engine bites: 0.
- **Getting stuck:** the bot was stuck walking 3 times and teleported. I have no graybox baseline for that number.
