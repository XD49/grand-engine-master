# PERF-1: laptop performance of the snow scenes (Coder 4, Fri 11 Dec)

Branch `survival/perf1`, from trunk 8448382e. Six commits; the Lead merges.

| commit | what |
|---|---|
| bc15b655 | (a) redraw a chunk only once its drawn surface moved past 3 mm since it was built; band marks sent once per step |
| d5b0462f | (b) finding: the fire's melt writes quietly and marks its box once |
| 28841bca | (c)+(d) reuse the rebuild arrays; bake the collider only when its shape changed, near a body or after 0.5 s |
| 11a0082b | (e) the snow HUD rebuilds a line only when what it shows changed; the drift's closures are cached |
| 6a90f58b / 1be71ff8 | (f) out in the fog, redraw on a coarser step; the stills pairs |

## Cons first

- **The probe numbers are not laptop fps.** They are batch-mode CPU time on the home PC, at a fixed 1/60 s step, with no GPU work counted. PC1 must measure again after the merge.
- **(c) and (d) are one commit.** They share Rebuild and Build, and splitting them would have left a version nobody tested.
- **The redraw lags the snow, on purpose:**
  - Up to 3 mm near the player.
  - Up to 3 cm from 6 m past the fog's start out to its end and beyond. In a blizzard the fog runs 1-14 m, so that is everything 20 m or more away.
  - The fire's melt patch shows once it has moved 3 mm.
  - When the fog lifts, the far chunks are sharpened by a sweep of 2 chunks a frame (56 chunks in about 0.5 s), then the 2-per-frame rebuild budget. It shows as one burst of about 20 rebuilds at the start of "clear".
- **A collider far from every body can be stale for up to 0.5 s.** Dig2 aims a 60 m raycast, so a dig aimed far away within 0.5 s of a far change can hit the old surface. A body arriving by teleport is safe: a step at order -100 bakes its chunk before any walker moves (tested).
- **A loose-only drift does not re-bake the firm collider, even when it changes the quad's split diagonal.** The firm triangles keep their old split until the firm heights next change. This is a few millimetres on gentle slopes, and the walker reads its support bilinearly anyway.
- **The strong-wind blizzard is still the heaviest weather.** In Fire with the full scene wind (22 m/s): 160 rebuilds per 300 frames, 3.8 ms a frame.
- **The drift p99 is not below the limit for sure.** I did not touch the drift. Blizzard drift p99 per ONE run, against the 2.00 ms limit (1.98 before PERF-1):
  - 1.96 standing / 1.90 walking (before (f));
  - 2.07 / 2.07 (final PERF-1 code);
  - 1.90 / 1.95 (merged tree, first run);
  - 1.90 / 1.95 (merged tree, rerun).
  None of these runs was quiet: another Unity editor (PID 125556, Survival_Fire, the GE-raider checkout) was open and busy through all of them; it used 20-140 s of CPU during each check. Two more idle editors (6572, 45812) were open too. I had no quiet run on this PC. PC1 gives the real number. The ONE check does not fail on the drift p99.
- **About 82 KB a frame is still allocated.** It was about 970. I did not chase the rest.
- **The batch editor on this PC sometimes freezes for about 60 s.**
  - Seen 4 times today: during walks with either bake rule, and once in a probe ("one clear" avg 204 ms, p50 2.6).
  - Timing showed it is not in the chunks' bake or update. It is outside PERF-1 and I did not find its cause.
  - The ONE check's 20 m walk gives up after 60 s of real time, so when the freeze lands there the check fails with a short walk ("walk 20 m in 3.4 s", then "the track" FAIL). A rerun passes.
- **The scene checks rewrite the committed stills** in s0one, s0fire and s0dig2. I restored them and did not commit them.

## Before / after: 300 frames per weather

Rebuilds / avg ms per frame / KB per frame. Batch CPU at a fixed 1/60 s step (see the first con).

| scene | weather | before (trunk) | after (a) | after all, (f) included |
|---|---|---|---|---|
| Fire | calm | 62 / 2.7 / 179 | 2 / 1.9 / 91 | 11 / 2.0 / 83 |
| Fire | snowfall | 588 / 10.8 p50 / 963 | 302 / 7.0 / 541 | 12 / 2.3 / 83 |
| Fire | blizzard | 600 / 10.9 / 978 | 508 / 10.2 / 844 | 123 / 3.5 / 83 |
| Fire | clear | 600 / 10.6 / 969 | 307 / 6.9 / 537 | 21 / 2.7 / 83 |
| One | calm | 104 / 3.2 / 234 | 31 / 2.1 / 132 | 14 / 2.2 / 81 |
| One | snowfall | 586 / 10.9 / 956 | 35 / 2.5 / 145 | 11 / 2.1 / 81 |
| One | blizzard | 600 / 11.0 / 975 | 236 / 5.9 / 442 | 122 / 3.4 / 81 |
| One | clear | 486 / 8.9 / 798 | 37 / 2.1 / 137 | 21 / 2.6 p50 / 82 |
| Fire, full wind | calm (8 m/s) | 582 (old marks) | 332 | 61 / 2.6 / 83 |
| Fire, full wind | snowfall (12 m/s) | 600 | 431 | 96 / 3.1 / 83 |
| Fire, full wind | blizzard (22 m/s) | 600 | 591 | 160 / 3.8 / 83 |
| Fire, full wind | clear (7.5 m/s) | 600 | 313 | 27 / 2.6 / 83 |

Notes on the table:
- For the full-wind rows, the before and after (a) columns give rebuilds only.
- "Full wind" is the scene's own wind at full rise. That is (b): PC1 saw Survival_Fire calm at 49 fps because Survival_Fire adds a wind that rises from 0 to 7 m/s over 360 game s, in every weather. The probe measured calm in the first 5 s, but PC1 ran 180 s per weather.
- The steady one-rebuild-a-frame in fire snowfall was the melt (the d5b0462f commit).

Probe: `FireScene/Editor/PerfProbe.cs` (committed after the merge). It takes `-perfScene one|fire`, `-perfFullWind`, `-perfOldMarks` and `-perfStacks`.

## Checks

- **EditMode suite:** 876 passed, 0 failed, 1 skipped (skipped before PERF-1 too).
- **ONE check:** passed on the final code. Drift p99 in that run: 2.07 ms in blizzard standing, 2.07 walking, 1.76 / 1.59 in snowfall, 1.58 in calm. The run before (code from before (f)) gave 1.96 / 1.90 / 1.87 / 1.58 / 1.54. One earlier run failed on the 60 s freeze (see the cons).
- **Survival_Fire check:** passed.
- **Dig2 check:** passed.
- **New `One/Editor/PerfCheckTools.Check`:** passed.
  - The ONE walk, once with every collider baked at once (as before) and once with the new rule. Both: 19.2 m, no jump, feet 0.00..0.05 m above their support.
  - A body teleported onto a fresh pit and onto a fresh 0.6 m drift, about 45 m away, with the firm collider and with the drawn collider. Each time the collider is right on the body's first frame there, and the body never sinks through or floats.
  - Two stills pairs, at midday in a blizzard, each comparing the PERF-1 drawing with a full redraw of the same moment: at the feet, and out to the fog. Both are pixel-identical. They are in `reports/playtest/2026-12-11_perf1/`, together with the earlier night pair.

## Merged with the trunk (b4e9a503, Coder 3's trunk4)

The merge was clean, with no file overlaps. On the merged tree:
- **EditMode suite:** 884 cases, 883 passed, 0 failed, 1 skipped.
- **PerfCheckTools.Check:** passed; both stills pairs are pixel-identical again.
- **Survival_Fire check:** passed.
- **Dig2 check:** passed.
- **ONE check:** failed once, then passed on the rerun.
  - The failure: the 20 m walk stopped at 4.6 s because the 60 s real-time limit ran out, so "the track" failed. That is the same freeze as before.
  - The rerun walked the full 20 m in 16.9 s. Drift p99: 1.84 ms over the whole check; 1.90 blizzard standing, 1.95 walking.
- **PerfProbe on Survival_One:** blizzard 118 rebuilds / 3.26 ms / 81 KB; calm 14 / 2.12; snowfall 11 / 2.06; clear 21 / 2.48. The same as before the merge.

### Do the felled trunk and the rounds read a stale collider? (report only)
- **They don't.** `TrunkRules.Settle` / `Lie` put the trunk on `GroundData.SurfaceHeight` (the data), and the dragging step (`Step`) does the same. `FireRig.Drop` puts a round, log or twig on `bound.SurfaceHeight` through `OnSurface`; its cylinder's collider is destroyed. `TrunkSnow` digs the groove in the data. Nothing in Haul raycasts the ground.
- The trunk has its own capsule (`TrunkView.Solid`), for bodies to bump into. It is not ground, and the chunk bake doesn't touch it.
- **One raycast in FireRig does reach the ground collider:** `Shoot` (K) casts up to 60 m. Within 0.5 s of a change far from every body (a dig there, or a round's groove), a shot could hit the old surface, off by the size of that change. It is the same con as Dig2's 60 m aim, and the effect is a spark a few cm off. It needs no fix.
- `DigRig` and `Dig2Rig` cast from the camera; the bodies near the player keep those chunks baked at once.

### Does `WalkerEnv.All` cover every walker? (report only)
- **Yes, for every walker today.** `Walker.OnEnable` joins `WalkerEnv`, and `OnDisable` leaves it.
- Every body in `_Survival` is a `Walker`: the player (`SurvivalValley` and `SurvivalWorld`) and the capsule from `MoveRig.Spawn`. The ONE check counts 2 walkers, 0 without the rules.
- There are no enemies in `_Survival` yet. A future enemy built on `Walker` is covered automatically. One that moves by any other body (its own `CharacterController` or `Rigidbody` without `Walker`) would not be: it must join `WalkerEnv`, or `NearBody` won't see it and it could stand on a collider up to 0.5 s stale.

### The probe is committed
`FireScene/Editor/PerfProbe.cs` is now an editor tool, with usage in its header. It resets its state on each run and disposes its recorder. Its flags are listed under the table above.
