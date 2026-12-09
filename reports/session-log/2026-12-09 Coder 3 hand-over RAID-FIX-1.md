# Coder 3 hand-over: RAID-FIX-1 (not started), Wed 9 Dec evening

Written because Coder 3's context passed 60% before RAID-FIX-1 started, as the Lead asked. **Nothing is coded yet.**

## State of my branches
- **coder3/import-1 = 46fd08c5.** IMPORT-1 plus the start-tree trunk collider, with trunk f3c02fb8 merged in. Suite 575/0/1. Waiting for the Lead's merge.
- **coder3/build-thu = 7838ea6b**, off import-1. It holds the BuildThuCheck driver and `reports/playtest/2026-12-09_buildthu/` (README with verdict, prompts and stills).
- knobs.csv is restored. Worktree D:/Game Dev/GE-raider is clean.

## The job (the Lead's brief, 12-09; for Thursday EVENING's play)
The director's words, from build a8ea30aa (Raider4 walker rig):
- "all the enemies come in lines ... overlap each other ... looks very cheap"
- "wonky animation where it rotates its body upside down, maybe the attack animation is inverted; look at it frame by frame in Unity"

1. **Spacing only, no new states.**
   - Separation: raiders keep at least a body width apart and steer round each other.
   - Fan-out: each raider takes its own approach angle round its target.
   - A small stagger in arrivals.
   - Knobs for the separation radius and the fan angle. Default ON, plus a knob to bring the old behaviour back.
2. **Attack flip.**
   - Step the lunge/stab frame by frame (the bench scene is fine). Find the body flip or roll and fix it.
   - Make an 8-frame strip, before and after.
   - Check the Raider4 and Raider5 looks and the gallop.
3. **Stills or a frame strip** of a 4-raider raid from above, showing the spread.

Branch **coder3/raid-fix-1 off the trunk**, then the suite and a short report.

## Where to look (I only skimmed)
- **`Scripts/Raider.cs` (1218 lines).**
  - `StepAll(dt)` at line ~117 is the per-frame loop over all raiders. That is the place for a separation pass: a neighbour push using the `Raider.All` positions, applied before each `Step`.
  - Movement goes through `void Step(Vector3 dir, float dt, float mult)` at ~613, which slerps `rot` to `LookRotation(dir)`. Line ~643 sets the position directly when `free`.
  - The target and approach direction are chosen per raider. Fan-out means offsetting each raider's approach point by an angle, seeded by its index, round the target.
- **`Scripts/Raider4/Raider4Rig.cs` (423 lines).** The rig's pose blend is the likely home of the flip.
  - Look for a `LookRotation` with up = Vector3.up while the lunge direction is near vertical.
  - Look for a `Quaternion.Slerp` between poses whose dot product is negative (the shortest-path sign).
  - Look for Euler angles crossing ±180.
- **`Scripts/Raider4/Raider4Bench.cs`** and the `Raider4/Editor` folder: the bench scene to step frames in. Raider5's look is in `Raider4/Raider5Look.cs` (knob ring1_raider5).
- **Tests:** add a separation test (two raiders spawned at one point move apart within N frames) and a fan test (4 raiders get 4 distinct approach angles). Add a flip test: sample the rig through the attack and assert the body's up vector stays above the horizon (`Vector3.Dot(up, Vector3.up) > 0`).

## Tools and gotchas
- Batch Unity runs hidden through the scratchpad `hu.ps1`/`u.sh`/`t7.sh`. These may be gone after a reboot; the Unity invocation pattern is in `reports/session-log/2026-12-09 Coder 3 - IMPORT-1 hand-over.md`.
- Check that no Unity holds GE-raider before a run. Never touch the GE-c5 editor.
- Stills with the HUD:
  - Hold the batch editor in Play (UiTrimHost, or BuildThuCheck's ready/go files).
  - Capture with `unity command capture game_view --project-path <wt>/GrandEngine --width 1920 --height 1080 --source screen --output-path x.png`.
  - Take it twice, because the first can come out black.
- **A hidden batch editor has `Application.isFocused` false.** Fight's own trigger never fires there, so a bot must send `Cmds.Shoot` itself. (In run 3 the ammo still dropped, so focus may vary.)
- Before every commit run `git checkout -- TimeManager.asset UniversalRenderPipelineGlobalSettings.asset DynamicsManager.asset`. knobs.csv must be LF with no duplicate keys.
