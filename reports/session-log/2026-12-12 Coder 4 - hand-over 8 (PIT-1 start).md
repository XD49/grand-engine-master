# Coder 4 hand-over 8 (12 Dec): PIT-1 starts in a fresh chat

## Where things stand
- **Worktree:** `D:\Game Dev\Dopamine Factory\.claude\worktrees\coder4-tur-1-77b5c4`.
- **Branch:** `survival/pit-1`, made from trunk 5e53176f. It holds only this note and the plan.
- **Merged into the trunk:** PILE-1, PILE-2 (a/b/c/d), FLAME-3 and FLAME-4.
- **The flame look is frozen** until the director has seen it in the game. No look passes unless asked.
- **Next job:** PIT-1. The plan is `reports/session-log/2026-12-12 Coder 4 - PIT-1 plan.md`, approved by the Lead with three changes:
  1. The cap never flattens a patch under a living fire, under the player or in view. When the cap is hit, the oldest far, unseen patch goes. Report what the player would notice.
  2. Even fill by drift is fine for the checkpoint. Note "upwind fills first" as a later item.
  3. Show the outer-ring join in a close still, and a walker crossing it in the real-keys run.
- **Checkpoint:**
  - a real-keys run: dig a 1.5 m pit, lay and light a fire in it at dusk;
  - stills from the player camera (3 m) and 70° down, against the bonfire photo (`ArtSource/Board/Reference/_src/fire/2026-12-12_director_teepee_bonfire_in_snow.webp`);
  - then a blizzard drifting it in;
  - report ms and memory per patch and the live-patch cap, inside the PerfCheck budget.
- The shovel feel stays as locked: hold = one big scoop, release = throw.

## Files I own
Snow grid, chunks, Dig2 (for PIT-1), and in FireScene:
- FireView.cs
- FirePieces.cs
- FirePile.cs
- FireCrowd.cs
- Resources/FlameBody.shader
- Editor/FlameSheet.cs
- Editor/FireCrowdMenu.cs
- Tests/PileTests.cs
- Tests/TeepeeProbe.cs

Not mine: FireRig.cs and FireRigTrunksAndOil.cs (Coder 3). Burn.cs is shared; Coder 3 is changing poured oil to per litre and removing the catch threshold.

## Burn.cs / FireView facts
- **Draw:** `Burn.DrawOf(s)` = 1 + (drawMax − 1) × clamp01((n − 1) / 4) × hot.
  - n = lit standing pieces (1 ≤ Cm < 12).
  - hot = clamp01((Kw − 8) / (22 − 8)).
  - drawMax = 1.5; 1 turns it off.
  - In `One()`: windFeed = max(1 + 0.06 × windAt × fed, DrawOf).
- **NearKw** (Coder 3) sits in the heat term: heatFactor uses Kw + NearKw. The draw sits in the air term, so the two multiply.
- **Dug-pit shelter** comes from the shelter rays (`SnowRig.Rays` over the real surface height), not from Burn. Test `A_fire_in_a_dug_pit_is_sheltered_by_its_walls`: shelter 0.59, so 8 m/s open becomes 3.3 m/s at the fire. A melted pit may count twice (rays + `SinkM` pit term in `Burn.WindAt`); that is reported to Coder 3 and not changed.
- **FireView switches** (statics):
  - OneBody, TightGlow, BodyShader, Crown, SteepFace;
  - FullNear = 4, LightNear = 8;
  - per view: `PoolRadius` (> 0 = an oil patch, always cheap).
- **The cheap path:** fires are ranked by distance to the eye. Past FullNear, the wood is placed every 4th call, 2 cards, no licks, no crown. Past LightNear, no light.
  - 25 fires x 30 pieces: CPU 3.38 → 1.27 ms a frame.
- **The flame body** (FlameBody.shader) is driven by `_Wind` (x shear, y flicker speed, z sideways pan, w tearing) and `_Seed`.
- **SurvivalLook** already has bloom (threshold 0.95) and ACES. The VFX Graph package is not installed and not needed.

## PC1 GPU steps
- Steps: `reports/session-log/2026-12-12 Coder 4 - FLAME-3 GPU steps for PC1.md`.
- Menu: GE > Survival > Fire > Crowd 25 (in Play, fire lit and fed).
- No numbers back yet.

## Open asks to Coder 3 (via the Lead)
1. FireRig's spill loop, before `sp.V.Show`: add `sp.V.PoolRadius = r;` (r = SpillShowR).
2. A melted pit may count its shelter twice (rays + SinkM).
3. The trunk segment in the fire (two end points + kW), for `FireView.ShowAlong(a, b, kw)`. That will be a small side commit when it lands.

## Tests and checks
- Suite on 3f686aa1: 940/945 passed (4 skipped).
- `WorldDriftTests.APassIsSpreadOverFramesInsideTheBudget` failed once on a 4.6 ms editor hiccup and passed on rerun. It sits at its limit; **tell the Lead if it fails again.**
- Fire check: `-executeMethod GE.Survival.FireScene.EditorTools.FireSceneTools.Check`.
- Sheets: `-executeMethod GE.Survival.FireScene.EditorTools.FlameSheet.Run -flameTag <tag> -flameSet teepee|pile`.
  - The teepee set covers wind, oil, the dug pit and the logged body card.
  - The pile set covers cost and the 25-fire crowd.

## Gotchas
- **Before any batch run, recompile or branch switch:** check the editor is not in Play, and that no Unity.exe has "coder4" in its command line. A GE-raider Unity is often open; it is not ours.
- **Never commit:**
  - `ProjectSettings/TimeManager.asset` (`git checkout` it);
  - the rewritten `reports/playtest/2026-12-11_s0fire` stills (`git checkout -- reports/playtest/2026-12-11_s0fire`);
  - videos;
  - the untracked flakes/night stills, or the old PERF-1 hand-over and `perf1_DirtyProbe.cs.txt`.
- **Never put a `//` comment in the middle of a line that still has code after it.** It cost FLAME-3 the body width.
- In Python that writes C#, write `"\n"` with chr(92)+'n'.
- Never use bare `git stash`. Rebase with `--onto` when the trunk has the merged commits.
- Commit messages end with "Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>".
- The Lead merges, not me. Report cons first. Each try goes on its own branch with before/after stills.
- Unity: `"/c/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Unity.exe" -batchMode -projectPath "$(pwd -W)"` from GrandEngine.
