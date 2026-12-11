# Coder 4: FLAME LOOK (JOB 4), hand-over, 2026-12-11

Branch `survival/flame` (from main 0d196f59), worktree `.claude/worktrees/coder4-tur-1-77b5c4`.
Checkpoint 1 (item 1) = b2787ca7. Checkpoint 2 (items 2-3 + the Lead's item-1 notes) = the commit after it.

## Files (all mine; FireRig, FireDrive, FireSceneTools and the Fire rules untouched)
- `GrandEngine/Assets/_Survival/FireScene/FireView.cs`: the flame, glow, bed, light, smoke, steam and sparks. It reads one Burn.
  It finds its Burn once in `FireRig.Fires` (by `f.V == this`) or takes `FireView.Source` from a tool.
  Without a Burn it draws stand-in pieces from the totals that FireRig passes to `Show`.
- `GrandEngine/Assets/_Survival/FireScene/FirePieces.cs` (new): each FuelPiece drawn as itself.
  - Shape: a cylinder sized from Cm and the mass at 480 kg/m3. Pieces of 12 cm or more (rounds) lie across the bed; sticks lean in as a teepee.
  - It shrinks as mass^(1/3) as it burns.
  - Skin: brown, darker when wet, charring with the share burned. Glow sits in the crack texture only while the piece is lit.
  - Pieces are matched to slots by order, because the rules only append and remove.
- `GrandEngine/Assets/_Survival/FireScene/Resources/Flame.shader`: unlit; lets part of the fog through (`_Pierce`).
- `GrandEngine/Assets/_Survival/FireScene/Editor/FlameSheet.cs`, `-executeMethod GE.Survival.FireScene.EditorTools.FlameSheet.Run [-flameTag x] [-flameSet sizes|pieces|clip]`:
  - `sizes`: Ember/Small/Steady/Big.
  - `pieces`: a 15 kg round in 7 states.
  - `clip`: a real burn from a match to embers, 900 frames plus captions.txt.
  - Encode the clip with `blender -b --factory-startup -P tools/anim/make_video.py -- <clip dir> <out.mp4> 30 20 30`.
- `tools/flame/sheet.py <stills dir> <out.png> "title"`: composes the sheet. Rows come from the file names.

## Waiting / open
- Coder 3's trunk5 will add a "went out, wood left" state. When it lands, read it in `FirePieces.Show`.
  Today "out" = `Lit == false` with some of the mass burned.
- The 30 s clip runs on bare ground (PoolKg cleared each frame); with no snow under it, the meltwater would read as drowning.
- The rules reach Big within about 1 s of a strike (burn clock x48), so the clip's first 3 s run at 0.05 s of game time a frame.
- Restore after any check run: `git checkout -- reports/playtest/2026-12-11_s0fire GrandEngine/ProjectSettings/TimeManager.asset`.
- Leave untracked: `reports/session-log/2026-12-11 Coder 4 - hand-over 7 PERF-1 traced.md`, `reports/session-log/perf1_DirtyProbe.cs.txt`.
