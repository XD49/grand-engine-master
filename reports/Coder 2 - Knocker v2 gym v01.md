# Coder 2: Knocker v2 in the Fight Gym (v01)
Built to `reports/explore/Systems - Knocker v2 spec v01.md` (approved for now, 5 Dec), with the 0.8 s charge tell and a 5.4 m Knocker. **Fight Gym only.**

## How to call it up
- Fight Gym, **F4** panel, row **"knocker v2"**: `1@15`, `1@30`, `3@30` (count @ metres ahead, facing you). The old row "knocker" is still the live v1 Knocker, for comparison.
- The line under the row is live:
  - hp, state (Walk / Tell / Charge / Brake / Stumble / Stun / Kick), LIMP, shin and leg hp, charge cool-down;
  - counts of tells, charges (hit you / walls / last overshoot), smashes, kicks, broken legs;
  - shots and damage per armour zone.
- **Clear** (swarm arena) resets the counts.
- **Gated:** only that Gym row sets the v2 flag (`Raider.MakeV2`). Real-game Knockers, the Director and the raid mix don't change.
- Where the spec changes a live `fight_knocker_*` row, v2 reads its own `knocker_v2_*` copy: hp 60, walk 3, tell 0.8, charge 13 and charge hit 60. The live Locked 0.6 s tell and the other live rows are unchanged.

## What the tell and charge look like (today, on the Knocker A model)
- **Walking:**
  - it comes for you at 3 m/s within 30 m when it can see you;
  - it turns to face you at 90°/s, so circling it works but is slow.
- **The tell (0.8 s):**
  - it plants and plays the hit-react clip;
  - the whole body glows hot (the existing tell glow);
  - three knocks, each with a body lunge and a puff of dust at its feet; the existing three-knock sound plays;
  - it tracks you at 120°/s;
  - the slit is open and shootable for the whole tell and during a smash wind-up.
- **The charge:**
  - it accelerates to 13 m/s in 0.5 s and turns only 25°/s;
  - the body lunges in a fast drum (the "thunder");
  - Siphons in the way are shoved aside, and small buildings (belts, inserters, poles) are trampled.
- **The overshoot and stumble:**
  - it brakes at 10 m/s² and skids **8.3 m** past you, with dust puffs;
  - it then stands for 1.6 s turning back at 60°/s, with its back to you.
- **A wall or other solid building in the way:** the building takes 20, debris flies, the camera kicks, and the Knocker is stunned 2.5 s with a dazed body rattle.
- **The back-kick:** if you stay within 3 m of its back for 1 s, it hisses (placeholder sound), the foot lifts back for 0.5 s, then it kicks for 20 and a 4 m shove.
- **The sounds, VFX and slit flare** in spec §6 are mostly placeholders:
  - the bounce "ping" is the pick chip;
  - the kick hiss is the cough;
  - the slit flare is the whole-body tell glow.
  - These need Sound and Art.

## The hit numbers (Play mode, real raycasts against the new collider: capsule r 1.25 h 5 + the hammer box)
- **Zones** (shots from 12 m):

| Shot at | Zone |
|---|---|
| Front chest | plate (bounce) |
| Front head | head (bounce) |
| Slit height, closed | head (bounce) |
| Slit, open in a tell | slit ×2 (0.1 m above it is head: a hard skill shot) |
| Front shin | shin |
| 45° front | plate |
| Hammer side | arm (bounce) |
| Claw side | side |
| Back | back |
| Back core | core |
| Back leg | leg |

- **Shots to kill** (1 damage each = the starter gun):

| Aimed at | Shots | Result |
|---|---|---|
| Back core | **24** | dead |
| Back frame | **40** | dead |
| Side | **60** | dead |
| Front chest | 100 | no damage (all bounce) |
| Front leg | **30** | limp: ×0.5 speed, no charge; 20 to strip the shin plate, then 10 to break the leg |

- **Charges** (player 100 hp, god mode off):

| Case | Result |
|---|---|
| Stand still 15 m in front | tell **0.80 s**, top speed **13.0 m/s**, hit for **60**, shoved **5.9 m**; it runs on past, 8.3 m overshoot, stumble 1.6 s |
| Late sidestep, 3.5 m, 0.25 s before contact (20 m) | **miss**; overshoot 8.3 m; stumble |
| Early sidestep, 3.5 m, as it starts (20 m) | **hit** for 60: at 25°/s it turns onto you |
| Late sidestep with your wall 2.5 m behind you (20 m) | **miss**, it rams the wall: **stunned 2.5 s** |

- **Back-kick:** if you keep to its back at 2.5 m, it kicks once in 2.5 s for **20**.
- **The punish window:** about 1.3 s of braking plus the 1.6 s stumble = **~2.9 s** (spec ≈ 2.4 s). The spec's "8 m at 10 m/s²" takes 1.3 s, not 0.8 s; I kept the brake knob, and Systems can raise it to shorten the window.

## Not done / needs a call
- **The 1.2 s knockdown on a charge hit** needs an Engineer hook (shared file): there is no player stun today. The knob `knocker_knockdown_s` is in the CSV but not wired; you get the 60 damage and the 6 m shove only.
- **Knob names:** the spec used `knocker_charge_max_m` twice: once for the cone's 26 m and once for the 30 m run. They are now `knocker_charge_cone_min_m` / `knocker_charge_cone_max_m` (6 / 26) and `knocker_charge_run_m` (30).
- **Turret charges:** the code charges a grid turret in its cone, and a charge into a turret counts as a wall hit. The Gym's practice turrets aren't grid buildings, so I couldn't test that path in the Gym.
- **Turret fire uses the zones:** a turret round has no hit point, so it lands on the body surface facing the turret at 1.9 m. Front = bounce, side ×1, back ×1.5. It never hits the core.
- **Not tuned yet:** the spec's M1-F bot checks (25-50 s kills, 2-3 charges per kill, etc.) need the bot to fight a v2. That comes once v2 has a place in the game.
- **Telemetry:** `knocker_tell`, `knocker_charge_start`, `knocker_charge` (hit / miss / wall / turret), `knocker_zone_hit` (zone, dmg, bounce), `knocker_shin_break`, `knocker_leg_break`, `knocker_kick`, `knocker_trample`.
- Tests 60/0. Tutorial PASS.

## Pass 2 (Lead's calls + Systems spec v02)
- **Spec v02 numbers:** `knocker_overshoot_brake` 10 → **13**, `knocker_stumble_s` 1.6 → **1.4**.
  - Gym check (stand still, 15 m): overshoot **6.4 m**; the status line reads **punish window 2.4 s**.
  - The status line now shows the window: from the moment it passes you (or hits a wall) to walking again.
- **Knockdown hook (no shared file touched):** `Raider.KnockedDown(playerId)` is true for `knocker_knockdown_s` (1.2) after a charge hit. `Raider.OnPlayerKnockdown(id, s)` fires for a fall anim or camera later.
  - Checked in the Gym: true at the hit, false again 1.20 s later.
  - **The one line for Coder 1**, in `Engineer.cs` → `Move()`, its first line:
    `var m = RevLock || Raider.KnockedDown(id) ? Vector2.zero : In.Move();`
    (was `var m = RevLock ? Vector2.zero : In.Move();`)
- **Grid turret Gym row:** F4 → "grid turret" `@10`, `@20`, `clear`. It places a real 2×2 grid Turret (Coder 1's public `Turret.Make`; no shared file touched).
  - It doesn't fire in the Gym, because turrets fire only in the engine's heat. The practice turrets still fire.
  - **The charge-at-turret path works:** a v2 18 m from a grid turret (you outside its cone) tells, charges and rams it. The turret takes 20, then a 10 smash right after the stun (60 → 30), and the Knocker is stunned 2.5 s. Same on two runs.
  - **Bug found and fixed:** the line-of-sight check counted the turret's own 2×2 tiles as a wall in the way, so the Knocker charged you instead. Line of sight now ignores its target's tiles.
- Tests 60/0. Tutorial PASS.
