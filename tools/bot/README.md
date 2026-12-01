# Bot and tutorial checks (for PC1)

You need Unity 6000.6.10f1 with the GrandEngine project open in the editor, plus the `unity` CLI on PATH (check with `unity status`, which should show the project as `ready`). Run everything from the repo root in Git Bash. Each check recompiles, enters Play mode, runs, leaves Play mode, and writes its logs to `reports/playtest/<date>_<check>.txt` and `.jsonl` (the game's telemetry for that run only).

| Check | Command | Real time | Pass |
|---|---|---|---|
| Tutorial walk-through | `./tools/bot/run.sh tutorial` | ~15 s | Step lines advance 1..12 in order, `done=True`, belt/drill/inserter/lab/wall unlocks all `True`, no exception in the console. Two screenshots: `_step1.png`, `_hint.png` |
| Bot, 20 min (first raid) | `./tools/bot/run.sh bot 20` | ~3 min | The first `RAID:` line is at 8–12 min (`first_raid_by_min` 12 forces it by 12). `RAID HELD` with 0 downs is a good sign. Report the minute |
| Bot, longer | `./tools/bot/run.sh bot 60` | ~8 min | As the item asks (raids held/lost, PACE line) |

Arguments: `bot [minutes] [speed]` (defaults 20 and 8; the speed is the time scale).
Any extra `knob=value` argument sets that knob for the run only (the file name gets `_knob-value`). It works for live knobs (raid, fight and bot knobs); world-build knobs (`world_seed`, `frozen_slots`, `ore_layout`) must be changed in knobs.csv.

## R3 smoke fronts: the six passes

Each pass is a 40-minute run so it sees about 3 tier-1 raids. `bot_wall_at_min=6` puts the test walls up at minute 6, before the first raid. Read the `RAID HELD/LOST` lines: `destroyed` is the number to compare.

| Pass | Command | Buildings destroyed per raid (Systems target) |
|---|---|---|
| No walls, undefended | `./tools/bot/run.sh bot 40 8 bot_hold_side=0` | 6–10 |
| Fully walled, undefended | `./tools/bot/run.sh bot 40 8 bot_hold_side=0 bot_wall_mode=1 bot_wall_at_min=6` | 3–6 |
| Port narrowed to 8 m, undefended | `./tools/bot/run.sh bot 40 8 bot_hold_side=0 bot_wall_mode=2 bot_wall_at_min=6` | 4–7 |
| No walls, defended | `./tools/bot/run.sh bot 40 8 bot_hold_side=1` | 1–3 |
| Fully walled, defended | `./tools/bot/run.sh bot 40 8 bot_hold_side=1 bot_wall_mode=1 bot_wall_at_min=6` | 0–2 |
| Port narrowed, defended | `./tools/bot/run.sh bot 40 8 bot_hold_side=1 bot_wall_mode=2 bot_wall_at_min=6` | 0–1 |

If "fully walled, undefended" loses fewer than 3, the wall is too strong (Systems: raise `front_holes_max` by 1 or cut `wall_hp` 60 to 45).
Also check per raid: the `RAID:` line shows `front <deg> deg, <width> m`; the front should move 30–60 deg between raids and stay on open faces (south only at the start).
The R3 knobs that matter: `raid_fronts` (0 = old raids, for an A/B), `front_w_m`, `front_holes_max`, `front_tell_far_s`, `front_tell_near_s`, `gap_seek_m`, `gap_cap_per_8m`, `front2_points`, `wall_hp`.

Knobs that matter (in `GrandEngine/Assets/_Game/Resources/Data/knobs.csv`; edit, save, then run again; no recompile needed for knobs):
- first-10 retune: `mine_time_s` 0.8, `burn_eat_s` 2.5, `cool_grace_s` 20 (tier 0), `first_burn_floor_s` 60, `ignite_min_load` 8, `ignite_needs_ore` 1, `first_raid_by_min` 12, `mine_rhythm` 1
- the world: `world_seed` (0 = random), `ore_layout` 4 (L2)
- the bot: `bot_hold_side`, `bot_think_lo/hi`, `bot_no_ship`
- the tutorial: `tutorial_on` (the bot always plays with it off)

Notes:
- The bot also writes its full log to `GrandEngine/PlaytestLogs/bot_*.txt` (git-ignored). The check copies it into `reports/playtest/`.
- If the editor stops answering (`unity status` shows `unreachable`), read the end of `GrandEngine/Logs/Editor.log` and copy the last 60 lines into `reports/playtest/<date>_<check>_HANG.txt` before closing Unity.
- PowerShell instead of Git Bash: `unity command script eval (Get-Content -Raw tools/bot/tutorial.cs) --timeout 120` after `unity command editor.playmode start`.
