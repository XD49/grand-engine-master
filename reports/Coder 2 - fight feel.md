# Coder 2 - fight feel (camera, starter gun, Knocker size, swarm pressure)

Coder 2, Sat 5 Dec 2026. Branch `coder2/fight-feel`, cut from main 85b5ef27. **Not merged.** The sha is in the mail to the Lead. Briefs: the Lead 14:26 (the director's camera / ammo / Knocker calls) and Systems' starter gun spec v01 (approved as written).

## 1. Fight camera: over the shoulder
- **Hip:** 1.2 m behind, 0.6 m right, 1.65 m up (the Diver is 1.8 m), FOV 60.
  - The Diver sits lower-left from the waist up, and the screen centre is clear.
  - Measured in Play mode: the chest is at (0.30, 0.25) of the screen, the waist at the bottom edge, the head at 0.61.
- **Aim (right mouse):**
  - 0.9 m behind, 0.55 m right, FOV x0.75 (60 to 45), in over 0.15 s (gun spec);
  - you move at x0.6.
  - I eased the aim distance from 0.75 to 0.9 m because the grey-box Diver filled a third of the screen.
- **The Build (iso) view is unchanged.** Only the third-person view's numbers moved.
- **Tuning:** Fight Gym (F4) has a "Fight camera" panel to the right of the main one.
  - 9 sliders change the knobs live: `fight_cam_back_m`, `_right_m`, `_up_m`, `_fov`, the `_aim_*` versions, `fight_ads_fov_mult` and `fight_ads_in_s`.
  - **Save to knobs.csv** writes them (editor only).
  - **Reset (file)** goes back to the file.
- **Shared-file hook: `IsoCamera.cs`, 3 lines in `FightView`.** The FOV, the pivot (up/right) and the distance now read `Fight.CamFov` / `CamUp` / `CamRight` / `CamBack`, where they used to be 60/42, 1.6/1.0 and 3.8/2.2. The wall sphere-cast is kept.

## 2. Starter gun v01
| | Was | Now | Knob |
|---|---|---|---|
| Mag | 10 | **45** | `clip_rounds` |
| Start clips | 5 (§15) | **6** (one loaded) | `start_clips` |
| Fire rate | 10/s | 10/s full auto | `fight_fire_rate` |
| Reload, rounds left | 1.8 s | **1.5 s** | `fight_reload_s` |
| Reload, empty | 1.8 s | **2.2 s** | `fight_reload_empty_s` (new) |
| Spread, hip | 2° | **2.5°** | `fight_spread_deg` |
| Spread, aimed | 2° | **0.8°** | `fight_spread_ads_deg` (new) |
| Bloom | none | **+0.08°/shot, max +2°, back 6°/s** | `fight_bloom_*` (new) |
| Recoil | 0.5°/shot | **0.3°** (x0.5 aimed, kept) | `fight_recoil_deg` |
| Aim | FOV 42, no move penalty | **FOV x0.75 in 0.15 s, move x0.6** | `fight_ads_fov_mult`, `fight_ads_in_s`, `fight_ads_move_mult` (new) |
| Sprint to fire | none | **0.15 s** | `fight_sprint_fire_s` (new) |
| Turret clips | 10 | **3** (135 rounds) | `turret_clips_max` (new row; Turret.cs reads it) |

- **Telemetry:** `reload` now carries `empty`.
- **Damage and falloff are unchanged** (1, full to 12 m).
- **Shared-file hook: `Engineer.cs`, 1 line.** The move speed's sprint multiplier is now `Fight.MoveMult` (sprint x the aim penalty).
- **The bot obeys the same rules:** sprint-to-fire, reloads and bloom.

## 3. Knocker size: 2.2 to 5.4 m
- `fight_knocker_model_m` 5.4. The model now stands 5.4 m (4.4 m wide).
- `Raider.KnockerK` = 5.4 / 2.2 = **2.45**. These scale by it:
  - the collider (now 3.9 x 4.9 x 3.4);
  - the strike reach (2.3 to 5.6 m) and the lunge (3 to 7.4 m);
  - the building smash range (+0.8 m x (K-1));
  - the look-ahead for what's in its way;
  - your bash reach on it;
  - its HUD tag height, the turret's aim point, and its tank and sack.
- Its hp, damage, speed and timings are unchanged.
- With `fight_knocker_model` 0 (the grey box), K is 1 and nothing changes.

## 4. Swarm pressure (gun spec §4)
- **Raid 1:** 40 Swarmlings in 2 packs of 20, 20 s and 45 s after the tell.
  - Knobs: `first_raid_swarm` 40, `first_raid_swarm_packs` 2, `swarm_pack_gap_s` 25.
- **Raid 2 on:** `swarm_share` 0.35 of the raid's points buys Swarmlings at `swarm_points` 0.25 each, out of the Siphons' points.
  - They come in packs of up to `swarm_pack_max` 40, 25 s apart.
  - The RAID line now says "+ n Swarmlings".
- **Alive cap:** `swarm_max_alive` 120. The rest of a pack waits and comes as room opens. A Caller's pack obeys the cap too.
  - A raid doesn't end while packs are still to come.
- **Frame budget** (Play mode, editor, this PC, 120 alive on the player):
  - the swarm sim costs **0.085 ms a frame**;
  - frames went from 6.7 ms (0 alive) to 6.3 ms (120 alive), so no visible cost.
  - The draw (instanced, 1 call) doesn't show in the frame time.
  - This is not a measurement of the director's PC.

## Checks
| Check | Result |
|---|---|
| Start | mag 45/45, 5 clips spare, 10/s |
| Reload | 1.50 s with rounds left, 2.20 s empty |
| Spread | 2.50 hip, 0.80 aimed; 45 shots: bloom +2.00, gone 0.4 s later |
| Aim | FOV 45, move x0.60 |
| Edit-mode tests | 54 passed, 0 failed |
| Tutorial | PASS |
| bot20 | see the mail to the Lead |

## Not done
- **The heavy rifle** (spec §5) is a later spec.
- **Swarmling behaviour** waits for the director's pick.
- **The bot's ADS and sprint rules** are Coder 1's (BotPlayer).
- **Not played by a human.**

## Files
- Mine: `Fight.cs`, `FightGym.cs`, `Raider.cs`, `Gleaner.cs`, `HudFight.cs`, `TurretFire.cs`, `knobs.csv`.
- Shared hooks: `IsoCamera.cs` (3 lines), `Engineer.cs` (1 line).

## bot20 (seeds 1-3, branch 141658ea)
| Seed | Raid 1 | Killed | Ore lost | Downs | Gun hits | Reloads (empty) | Ships |
|---|---|---|---|---|---|---|---|
| 1 | LOST | 6/13 | 19 | 18 | 36/90 | 1 (1) | 4 |
| 2 | LOST | 10/13 | 10 | 10 | 53/135 | 2 (2) | 5 |
| 3 | LOST | 9/13 | 22 | 20 | 44/135 | 2 (2) | 5 |

- **Downs: 16 per raid 1 on average (10-20)**, against the 0.5-1 target. The bot doesn't fight Swarmlings, and the main bot has no bot-fight yet.
- **Reloads:** 1-2 per raid, all empty. The spec wants 6 or more, with 20-40% empty. The bot fires only 90-135 shots a raid, so it barely gets through 3 mags.
- **Raid 2 at 20 min:** 6 Siphons + 2 Glowplugs + 21 Swarmlings (the share path works).
