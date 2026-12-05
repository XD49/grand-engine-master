# Coder 2 - the ranged raider (E3f, working name)

Coder 2, Sat 5 Dec 2026. Branch `coder2/ranged`, on top of `coder2/caller`. **Not merged.** The sha is in the mail to the Lead. The rules are spec E3 §8. Per the director's "start hard" mindset, some numbers are **harder than the spec** (marked "hard pick" below and in knobs.csv). The grey box follows the LD's s0.

## What it does
- **A new raider in the plain-data Raider sim** (`Raider.ranged`, `RangedTick`). 15 hp; very slow, 1.5 m/s.
- **Target:**
  1. the player, if within 38 m;
  2. else the nearest turret (Coder 1's Turret, matched by type name);
  3. else the nearest building;
  4. else the engine centre.
- **Shooting:**
  - It walks in to about 35 m, stops, and plants for 1 s: the tube rises and the muzzle glows.
  - Then it lobs a shell at where the target is when it fires, every 3.5 s.
  - Inside 8 m of the player it can't fire, and backs off at 1.5 m/s, so you catch it.
- **The shell (`RangedShells.cs`, new; plain data, stepped in the sim):**
  - a 1.2 s arc, 9 m high;
  - a **red ground ring (r 3 m) for the last 1.0 s** (the tell), with a fill that grows to impact;
  - on impact: **35 damage + a knock-back** to the player inside the ring, and **20** to every building the blast touches;
  - a blast flash and the boom sound.
- **Muzzle flash + smoke puff** on each shot, so you can find where it's firing from.
- **It leaves after 180 s**, so a raid can end.
- **Live raids: OFF** (`ranged_in_raids` 0). With it set to 1: from raid `ranged_from_raid` (2), 1 a raid, 2 after 75 min, at 5 points each.
  - The spec's gate is "after the turret research"; that waits for Coder 1's turret tech.
- **Telemetry:** `ranged_shot` (target, hit player, buildings hit), `ranged_killed` (`ran_m` = how far the player went from where the first shell found them; shots; age).

## Grey box (Gleaner.cs view)
- A wide, low shell on 4 legs, with a mortar tube.
- Walking: the tube lies back 40 deg.
- Planting: the legs spread, the body drops, the tube rises and the muzzle pulses.

## Fight Gym F2
- A "ranged" row: 1@30, 1@45, 3@45.
- A line showing shells fired, hits on you and building hits.

## Hard picks vs the spec
| Knob | Spec | Now |
|---|---|---|
| `ranged_range_m` | 35 | **38** |
| `ranged_every_s` | 4 | **3.5** |
| `ranged_dmg` | 30 | **35** (+ knock-back 4) |
| `ranged_splash_m` | 2.5 | **3** |
| `ranged_bld_dmg` | 15 | **20** (a 60 hp wall takes 3 shells) |

All the others are as the spec says: hp 15, speed 1.5, min 8, plant 1 s, flight 1.2 s, tell 1.0 s, points 5.

## Checks (Play mode, editor)
| Check | Result |
|---|---|
| Player stands still, it spawns 48 m out | it walks in; first shell after 9.8 s, from 34.9 m. Then in 12 s: 3 shells, **3 hits, 105 damage** |
| Player steps 5 m sideways when the ring shows | 3 shells, **0 hits** |
| Player runs at it at sprint (6.75 m/s) | 35 m closed in 5.6 s; it backed off and fired 0 shells inside 8 m; **15 rounds kill it** |
| Player out of range, 3 walls | it stood 34.9 m off and shelled the walls; each shell hit all 3 |
| Edit-mode tests | 49 passed, 1 skipped |

## Not done / notes
- **No line-of-sight check** ("in sight" in the spec). It shells over walls; it's a mortar.
- **The building damage source is `DmgSource.Brute`.** The enum is in `Cmd.cs`, a shared file, so there's no "Ranged" source.
- **The bot doesn't chase it.** That's BotPlayer, Coder 1's file.
- **Not played by a human.**

## Files
`RangedShells.cs` (new), `Raider.cs`, `Gleaner.cs`, `Fight.cs`, `FightGym.cs`, `knobs.csv` (rows at the end). No shared files.
