# Coder 3 hand-over, Wed 9 Dec 2026, ~14:20

Worktree: `D:/Game Dev/GE-raider`. Never write in GE-c5. Use batch Unity only, launched hidden. **No Unity until the director's evening play is over.**

## On the trunk from me (trunk 724f19fc)
- **WX-2:** the fire glow cue (FireGlow, behind `wx_fire_cue_on`) and the home heat glow.
- **LOOK-3:** the washed-out look.
  - `LookWash.cs`, behind `ring1_look_wash` with 30 `ring1_look_wash*` knobs. `BaseArt.WashMul`.
  - Stills tool `Look3Tools.cs`. Flags: `-l3knob`, `-l3tag`, and `-l3hh` (home heat only, 2 m / 10 m).
  - Script: `tools/coder/look3_stills.sh`.
- **THU-PACK (coder3/thu-pack).** Merged with the trunk; the merge resolved conflicts against TUR-1/ART-IN/WX-2/INV-1/GATHER-1:
  - HEAVY-1 heavy raider. `Ring1Heavy.HomeVisits` forwards to `Ring1Visits.HomeVisits` (one count). "Home" = `Ring1Visits.IsHome`, so the knob `ring1_heavy_home_m` is no longer read.
  - The heavy's speed takes `Ring1Pace.EnemyMult`.
  - BASE-0b plain start: the save field `plain`; the plain fire light/glow/pool on the grey-box home heat.
  - The HeavyTests check now compares the heavy with the nearest raider (FUN-1d spreads the raid out).
- **Campfire glow:** one line in CampfireView (Coder 4's file), plus WX2 test `Campfire_has_the_glow_too`.
- **Home heat D0** (Art d0_512), behind `ring1_art_base`, under the stable names in `Resources/Base/HomeHeat`. Notes:
  - Art's emit is 256 px; it sits under the `emit_512` name.
  - The `_out` atlas is made by me: D0's atlas with the glow areas set to the old soot colour.
- Suite on the pack: 550 passed / 0 failed / 1 skipped.

## Not checked (nobody has looked yet)
- **D0 lit fuel slots and fire mouth glow.** They faced away from both stills. The lit/out material swap, the slot lighting and the smoke ran with 0 errors but were not seen.
- **Campfire glow:** the test only; no still, not played.
- **The pack was never played.** No Play run after the merges; the suite only.
- Stills: `reports/playtest/2026-12-09_hhd0_sheet.png`.

## Open look items (no tuning until the director's verdict on the LOOK-3 stills)
- Raider in the wash: the frost skin reads pale against the darker sky. Raider lift is set to 0; not solved.
- The "light rectangle" at the chimney: not found. The only renderer above the rim is the chimney smoke. I asked the Lead for a screenshot.
- The ground (`_GE_Wx`) is dimmed by `ring1_look_wash_ground_dim` 0.62, so the snow is not brighter than the sky. That is a guess and needs the director's eye.
- Notes: `reports/session-log/2026-12-09 LOOK-3.md`.

## Next job (fresh chat, after the play, only when the director says the model is good to rig)
- Rig the new raider: `ArtSource/Creatures/Raider5/model_v01/` (fbx, blend, atlas, eye emit, ring).
- Measured leg lengths are in `Raider5_model_v01_numbers.json`.
- Copy from the main checkout; write only in GE-raider.

## Habits that saved time
- Tests: run `Unity -runTests` hidden, in batch; read the `<test-run` line from the xml.
- knobs.csv: CRLF, edit with Python bytes, never `sed -i`. Before a push, `cut -d, -f1 knobs.csv | sort | uniq -d` must print nothing.
- Before a commit, check out `UniversalRenderPipelineGlobalSettings.asset`, `TimeManager.asset` and `DynamicsManager.asset` (Unity rewrites them).
