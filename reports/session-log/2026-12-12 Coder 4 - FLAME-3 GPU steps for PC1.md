# FLAME-3: measuring the fire's GPU cost on PC1 (steps for the playtester)

Batch mode has no GPU timer, so these steps need the editor on PC1 with the Game view.

## Setup
1. Pull `survival/flame-3` (or the trunk once it is merged) and open GrandEngine in Unity 6000.6.10f1.
2. Open the scene `Assets/_Survival/FireScene/FireScene.unity`. Set the Game view to 1920x1080, with no Scale zoom.
3. In Edit > Project Settings > Quality, use the PC level (PC_RPAsset).
4. Close the Scene view, so only the Game view draws.

## Measuring
For each case below:
1. Enter Play. Wait 10 seconds.
2. Open Window > Analysis > Profiler and choose the GPU Usage module. If it says "not supported", use the Frame Debugger route at the end.
3. Record 300 frames. Then in the GPU module, select the frames and read:
   - total GPU ms a frame (mean over the 300);
   - "Render Transparent" / "DrawTransparentObjects" ms: this is the flame, halo, smoke and sparks;
   - "Render Opaques" ms: this is the wood pieces;
   - the lights: the "Forward+ light culling" / "Build light list" pass ms.
4. Also note the fps the Stats panel shows (Game view > Stats).

Cases, using the fire scene's own keys:
- **A: no fire.** Stand 3 m from the fire spot with nothing lit. This is the baseline.
- **B: one fire of 30 pieces.** Light the fire and feed it 30 pieces until it is Big. Stand 3 m away at the player camera.
- **C: one fire of 30 pieces, 70° down.** The same fire with the camera pitched down.
- **D: 25 fires.** Run the menu item `GE > Survival > Fire > Crowd 25` if it is there. If not, ask the Coder: the sheet's crowd test makes 25 fires in a 5 x 5 grid 5 m apart, and it can be put on a menu item. Measure it twice:
  - D1 with `FireView.FullNear = 99`, `LightNear = 99` (all full, 25 lights);
  - D2 with the defaults `FullNear = 4`, `LightNear = 8`.

## Frame Debugger route (if the GPU profiler is not supported)
Window > Analysis > Frame Debugger > Enable. Count the draw calls under DrawTransparentObjects for cases A, B and D, and send screenshots. Then use RenderDoc (Load RenderDoc in the Game view's menu, capture a frame, Event Browser > timings) to get the ms.

## What to send back
A small table: case, GPU ms mean, transparent ms, opaque ms, light-culling ms, fps, plus the PC1 GPU model. Put it in `reports/playtest/<date>_flame_gpu/`.

## Thresholds the Coder will judge by
- One fire should cost under 0.5 ms of GPU at 1080p. Overdraw from the flame cards is the risk at the player camera.
- 25 fires (D2) should cost under 3 ms. If not, the far fires drop the body shader for the painted card.
