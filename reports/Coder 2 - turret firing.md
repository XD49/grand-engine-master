# Coder 2 - turret firing (before the Turret record lands)

Coder 2, Sat 5 Dec 2026. Branch `coder2/turret-fire`, cut from `coder2/evo-ammo`. **Not merged.** The spec is E3 §9 and the split agreed with Coder 1.

## What's in
- **`TurretFire.cs` (new) is the turret's gun.** `TurretFire.Step(key, pos, ref yaw, ref targetId, heated, useRound, muzzle, dt)` runs one turret for one step:
  - picks a target, turns the head, fires, applies damage, draws the tracer and plays the sound.
  - Coder 1's `Turret.FireTick` gets wired to it with one line once Turret.cs is on main.
- **Target order:**
  1. a raider that bit a building or the engine in the last 1.2 s (`Raider.Biting`)
  2. the nearest raider
  3. the nearest Swarmling
  - It keeps its target while that target is alive and in range, and looks for a better one every `turret_repick_s`.
- **It fires only inside heat** (the `heated` flag; for real turrets it will be `Power.At(t) > 0`). When cold, it stops where it points.
- **It fires only when facing the target** (within `turret_aim_deg`), at `turret_rate` rounds a second, and needs `UseRound()` to return true.
- **A Knocker's front plate** cuts a round to x0.25.
- **The shot sound** plays only within 25 m of the player.
- **Counters:** `TurretFire.Kills / Shots / Hits`, plus `turret_kill` telemetry.
- **`Raider.cs`:** a stable `id` (for `targetId`) and `Biting`.
- **Fight Gym F4:** a turret row with:
  - Place 8 m (a stand-in turret with 100 rounds)
  - +1 clip
  - Clear
  - a Heat toggle
  - a status line (turrets, rounds, kills, shots)
- **knobs.csv rows:** `turret_range_m` 18, `turret_rate` 4, `turret_dmg` 1, `turret_turn_dps` 180, `turret_acc` 0.9, `turret_aim_deg` 6, `turret_repick_s` 0.5, `turret_plate_mult` 0.25, `turret_plate_cos` 0.5, `turret_sound_m` 25.

## Checks (Play mode, stand-in turret)
| Check | Result |
|---|---|
| 3 Siphons 12 m to the side | it turned 45 to -154 deg; 11 shots, 9 hits, 3 kills in 6 s; 89 rounds left |
| Heat off, Siphon at 10 m | 0 shots, no target |
| Siphon at 25 m (out of range) | 0 shots |
| Biting raider at 14 m vs a plain one at 6 m | it picks the biting one; with no bite, the nearest |
| Raider and Swarmlings both in range | it picks the raider |
| 5 Swarmlings only | 6 shots, 5 kills |
| Knocker at 12 m | 11 hits took 5.75 hp (front-plate hits at 0.25, side hits full) |
| Edit-mode tests | 49 passed, 1 skipped |

## Waits on Coder 1's Turret.cs
- `Turret.FireTick = TurretFire.Tick` (it calls Step with t.id, t.Centre, t.yaw, t.targetId, `Power.At(t) > 0`, t.UseRound, TurretView.Muzzle)
- Turret in `Gleaner.Solid`
- The Knocker-first rule (a Knocker goes for a turret first)

## Not done / notes
- **No bot run:** nothing in the 20 min game places a turret yet, so the bot path is unchanged apart from the raider id.
- **Not played by a human.**

## Files
`TurretFire.cs` (new), `Raider.cs`, `Fight.cs` (one reset call), `FightGym.cs`, `knobs.csv` (rows at the end). No shared files.
