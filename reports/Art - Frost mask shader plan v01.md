# Art: frost mask shader, plan v01 (for the Lead's OK; not built)
2026-12-02. This follows the Lead's brief: "not Power.Covers, a 3 m blend, warmth tints the inside". The look reference is `reports/board/img/Art - Heat build reference v05.png`, which uses the locked R 50 + 15 a stage. The numbers come from `reports/engine-brief/Systems - Radial heat (frost) mechanic.md`, "LOCKED 2026-12-02".

## What it is
- A ground shader, `GrandEngine/FrostGround` (URP, hand-written HLSL in the same style as `Resources/Wall/WallFade.shader`).
- It replaces the material on Bootstrap's `Ground` plane. Today that plane is a 1 m checker.
- It draws warm ground inside the heat and frost crust outside it, with the edge exactly on the build line.
- The maths lives in a shared include, `Resources/Frost/Heat.hlsl` (`HeatS(worldPos)`, `FrostAmount(worldPos)`). Later materials can then frost themselves with the same line: ore Frost nodes, ruins, props.

## The mask: one rule, the same as the C# check
- **Globals,** set each frame by the Coder's heat script:
  - `_HeatR` (float4): R per face N / E / S / W, in metres from the engine centre. Each value already includes the stage, the burn swell, the 2 m/s roll-out of a newly opened face and the 25 s blackout creep. A sealed face = 0.
  - `_HeatCentre` (xz).
  - `_HeatWarmth` (0..1).
  - `_HeatLine` (0/1): the orange edge line, shown in build mode only.
- **Per pixel** (the same steps as `warm_s` in `tools/comfy/heat_frost_lib.py`):
  1. Find the pixel's quarter by `|z| >= |x|`.
  2. Compute `s = R_quarter - distance`.
  3. If the next face round is sealed, clip `s` to the straight diagonal; do the same for the previous face.
- **Gameplay rule:** `s >= 0` means warm, and you can build there. The Coder's C# `Heat.Warm(p)` must be this same formula, not `Power.Covers`, which is the old square field.
  - Placement uses it for every building except walls on the Gasket footing.
  - Power uses it too.
- **The look stays inside R. The frost never shows past the build line, and it never hides a buildable tile.**
  - Frost = 1 where `s <= 0`.
  - It fades to 0 over the **3 m blend**, inward.
  - A 128 px noise pushes the fade further inward only (0..2 m, as in v04).
  - The diagonal edge into a sealed quarter uses the same 3 m blend.
  - The damp ring is `R-3..R`: darker albedo and a little more smoothness (thaw water).

## Warmth tints the inside
- `_HeatWarmth` (0..1) comes from the power level (burn) and is 0 in a blackout.
- It multiplies a faint warm tint (amber, about 8% at 1) into the ground **inside** `s > 0`, strongest near the engine and fading out toward R.
- It never moves the line and never touches the frost.

## Textures (PS2 budget, 128 px)
- Warm ground: the existing court ground albedo. If the Lead wants the build grid kept, the 1 m checker can be a faint overlay shown only in build mode.
- Frost: the frozen crust tile from the FrostCrust work (`ArtSource/Environment/FrostCrust`), tiled at 4 m, plus one 128 px noise for the blend and the wobble. That makes 3 small textures in all.

## Who does what
1. **Art:**
   - `Heat.hlsl`, `FrostGround.shader`, the material and the 2 textures under `Assets/_Game/Resources/Frost/`.
   - A tiny editor-only `FrostPreview` driver that sets the globals from sliders, so I can match the v05 reference top views at stages 0–4 before hand-off.
   - Screenshots to the Lead.
2. **Coder:**
   - `Heat.cs`: R per face from the knobs `heat_base_m` 50 / `heat_per_stage_m` 15 / `heat_warm_mps` 2, plus the burn swell, roll-out and blackout. It sets the globals and gives `Heat.Warm(p)`.
   - Swap the Ground material.
   - Placement and power use `Heat.Warm` instead of `Power.Covers`.
3. **Systems:** checks that the line matches the build check (a ghost turns red exactly at the orange line).

## Questions for the Lead
- Keep the 1 m build grid on the warm ground in build mode only, or drop it?
- OK to put the shader under `Resources/Frost/` (it's an Art-owned file in the game tree, like the Relic Section shader)?
