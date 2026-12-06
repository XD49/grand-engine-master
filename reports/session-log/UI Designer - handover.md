# UI Designer: hand-over (parked for the new Milestone 1, 7 Dec 2026)
The older notes from 2 Dec are in git history (this file before 7 Dec).

## Uncommitted work
- None. Everything up to the HUD shots check is committed (last commit 981ee715).

## Done and committed (the specs Coder 1 builds the HUD from)
- Revving screen v04 (approved with T1) + build sheet v01. Textures in `ArtSource/UI/RevScreen/`.
- Lean HUD build sheet v01 (8f1a7e20): ring states, freeze steps, edge frost. Textures in `ArtSource/UI/HUD/`.
- Windows build sheet v01: engine window, TAB craft/Fight, research, and the lamp mark (dark-only, the Lead's change). Textures in `ArtSource/UI/Windows/`.
- Tutorial lines build sheet v01 (1b4b65f0): title / objective / hint slots and the wait rules.
- HUD shots check v01 (981ee715): 17 PC1 shots (6a04fa82) vs the 3 sheets. Layout PASS; 7 must-fix + 10 can-wait lines for Coder 1.
- All are in `reports/explore/ui/`. Scripts are in `tools/ui-mockups/` (`rev_screen_*`, `hud_build_v01`, `windows_build_v01`, `tutorial_lines_v01`, `hud_shots_check_v01`); they draw on real captures.

## Unfinished / open
- The HUD shots check fixes: not confirmed in the build. The tut_c2_hint shot needs a recapture about 3.5 s later (the hint pill is unproven).
- Raid frames R1-R12: never captured, so not done.
- New screen parts never shown to the director: the freeze steps panel, the cold arc as "warm area left", the edge frost, the integrity row, the Fight/Clip tab, and the lamp mark.
- Office lock of-art-ps2-pixel (pixel UI pass, font): not applied anywhere yet.
- The research nodes' "can start" look and the red cost marker are open in the shots check (can-wait #9, #10).

## On return (feel pass)
- Read ROADMAP.md and `reports/Studio - Locked.md` first.
- Get fresh captures from the real build, then redo the shots check against whatever Coder 1 changed during Milestone 1.
