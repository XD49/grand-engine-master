---
name: relic-build-state
description: "Where the relic work stands (2026-12-01 night): relic is IN the game with lever boxes, named mouths, x-ray cut and the director's camera glide"
metadata:
  node_type: memory
  type: project
  originSessionId: c126de09-73f6-400b-aa16-d570cc3a0e3a
  modified: 2026-12-01T05:03:11.548Z
---

State on 2026-12-01 (night), branch `night/engine-draft1-unity`. Commit f17f125 is the swap-in. Never merge to main.

**Who does what:** the director models in Blender. Claude exports, imports and writes the code that moves it. Relic = 4 straight-4 arms in a plus (vertical pistons; NOT V8). See [[engine-camera-cutaway]] and [[ps2-art-style]].

**Built (approved by the director, who said not to wait):** full write-up is in `reports/Plan - relic swap-in.md`.
- `Scripts/RelicBuild.cs`:
  - `RelicBuild.Make` builds 4 `RelicSide`s (per-side holder in south coordinates, `Turn(side)`), used by both the game and the bench.
  - `LeverBox`: primitives at south (1.5, 0, −15). The player stands at z −16.2, which is also the bot's EngineSpot.
  - `RelicView`: the director's camera pose and the x-ray toggle.
- `EngineCore.RelicOn` (true) replaces the graybox block in `Make`; `MakeRelic` rehomes the strips, pit glow, sockets and fire. Rules and footprint are unchanged.
- Mouths `Mouth_S_1..20` at x −12..−3 and 3..12, y −14.44, added by `tools/blender/add_relic_mouths.py` (FBX re-exported). The rule is still whole-side, which matches the director's "any mouth, anything; filter inserters sort".
- `Resources/Relic/Section.shader`: URP clip plane. Cut faces are lit orange; dark bore liners. It cuts Block, StackBases and Stack_* of the active side only.
- `IsoCamera.RelicGlideView`: during the burn view it glides over 1.1 s to the director's "Camera ref". That camera is in `ArtSource/_RelicReference/director_relic_upload1.blend`: 14 mm lens, 104° horizontal field of view, Blender (−9.861, −15.123, 2.189), forward (0.882, 0.383, 0.275).
- `RelicRig`: `Part()`, `Phase()`, and the crank stops when the engine isn't running.

**Tools:**
- Unity 6000.6.10f1. Batch: `Unity.exe -batchmode -projectPath GrandEngine -executeMethod GrandEngine.EditorTools.RelicBatch.Run -quit` (editor must be closed); renders go to `ArtSource/_RelicReference/unity_check/`.
- With the editor open, the `unity` CLI (unity-pipeline) works: `script run --file AgentScripts/BurnCheck.cs`, `capture game_view`, `BotPlayer.Run(speed, minutes)`.
- Python 3.11 is installed (checked 2026-12-01: `%LOCALAPPDATA%/Programs/Python/Python311`) but without numpy or PIL; use Blender's Python for image or mesh work. Blender is at `C:/Program Files/Blender Foundation/Blender 5.1/blender.exe`.

**Import facts:**
- Blender FBX lands turned 180° about Y. Fix: `Euler(0,180,0) * prefab.rotation` as the local rotation. After that, Blender (x,y,z) = Unity (x,z,y).

**Open / for the director:**
- Feedback on the in-game look, the cut colour and the lever box.
- Stray thin lines in the director's Deck/Pipes meshes (they show in Blender too).
- The burn HUD covers the stack tops in the camera framing.
- Steel textures are still placeholders.
- Per-side running is not built.
