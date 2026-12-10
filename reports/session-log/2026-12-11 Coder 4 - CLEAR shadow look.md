# CLEAR shadow look: softer blue, longer shadows (Coder 4, 11 Dec)

- **Branch:** survival/clearlook, off the trunk explore/frontier-ring1 at 5a2b3624.
- **Asked:** the director said "soften the shadow blue a bit" in CLEAR. Only the CLEAR preset changes.
- **Stills:** `reports/playtest/2026-12-11_clearlook/` has 11-13 new, and each with a `_before` copy from 11 Dec to compare side by side.
- **Checks:** ONE CHECK PASSED (0 errors, 0 rule fails). Full EditMode suite: 789 tests, 788 passed, 0 failed, 1 skipped (the old casino-words test).

## Cons first
- The ACES tonemapping still pushes the shadow a little bluer than the fill colour. It reads grey-blue now, not paint. If the director wants it greyer still, it is two colours in `OneDaySettings` (`noonAmbient`, `goldAmbient`), no code.
- The longer shadows cost a little: **1.54 ms → 1.73 ms a frame** (+0.19 ms) for a 1920x1080 midday render on the ridge (render plus GPU wait, batch, this PC). They are only on in CLEAR.
- The far cascade now covers 27-150 m with the same 2048 map, so far shadows are softer and blockier than near ones. The near cascades keep their size in metres (the player's own shadow is as sharp as before).
- The shadow distance is set on the shared URP asset while CLEAR is up. OneRig keeps the asset's own values and puts them back when CLEAR goes or the scene ends (checked: back to 50 m in calm). If Unity crashes during CLEAR in the Editor, the asset could keep 150 m in memory until the Editor restarts; nothing was written to disk in the runs.
- Not chased, as asked: flat valley edges and missing peaks (terrain, later).

## What changed
- **The shadow fill (the light in shadow):**
  - first and last light: 0.30 0.40 0.68 → **0.42 0.47 0.60**
  - midday: 0.36 0.46 0.68 → **0.47 0.52 0.62**
  - Saturation went from 0.56 to 0.30 at first light and from 0.47 to 0.24 at midday. Each is about 12-17% lighter.
- **Not changed:** the deep blue sky (zenith 0.05 0.22 0.58), the orange sun at first and last light, the night, the stars and the other three weathers.
- **Shadow distance in CLEAR:** 50 m → **150 m**. The setting is `ClearLookSettings.shadowDistance`; 0 leaves the pipeline's own. It blends in with the weather's clear share. The 4 cascade splits are re-cut so the near ones keep their metres.
- **Tests:**
  - `TheShadowIsASoftGreyBlueNotPaint`: still blue-ish, saturation under 0.32, under 60% of before, 5-30% lighter. The sky is untouched.
  - `ClearShadowsReachFurtherAndTheNearCascadesKeepTheirSize`
  - The old "blue shadow" test now asks for b > 1.2 r (it was 2 r).
- **In the scene check:** the new saturation line, the shadow distance, the cost line, and the 50 m restored after CLEAR.

## Files
- `One/ClearLook.cs`: the colours, `shadowDistance`, `Saturation`, `ShadowDistance` and `Cascade4`.
- `One/OneRig.cs`: `ClearShadows` and `RestoreShadows`.
- `One/Settings/OneDaySettings.asset`
- `One/Tests/ClearLookTests.cs`
- `One/Editor/OneSceneTools.cs`
- The two One asmdefs now reference the URP runtime.
