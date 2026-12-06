# M1-08: fight knob review v01 (Systems)
Systems, Sun 6 Dec 2026. **PROPOSAL.**
- **The source:** Coder 2's last 21 rows of knobs.csv on `coder2/siphon-kneel`.
- **What it's judged against:**
  - `Systems - M1 on one page v03.md`;
  - Locked lead-enemy-attacks-v01;
  - "make it hard": 100% = the stage's optimum.
- **The base it assumes:** the Master has 100 hp and regens 8/s after 4 s (fight numbers v1). The optimum player hits 70%, a first-timer 35%. The pistol fires 10 rounds/s.

| Knob | Coder 2 | Systems | Why |
|---|---|---|---|
| `fight_kindler_cling` | 1 | KEEP | Locked: the Kindler clings |
| `fight_kindler_crouch_s` | 0.6 | KEEP | Locked 0.6 s warning |
| `fight_kindler_leap_dmg` | 8 | **15** | It's the enemy that "tries to kill you" (director 12-01). At 8, a leap is shrugged off. At 15, two Kindlers that land twice each, plus their drains, down a first-timer about once in raid 1 (v03 §8: ~0.5-1 down). An optimum player rolls and takes 0 |
| `fight_kindler_drain_hp_s` | 3 | **5** | v03 §8 assumed 5/s. With 3/s, a 4 s cling (12 hp) is less than regen gives back. With 5/s, a 4 s cling = 20 hp + the leap = 35 hp: one cling hurts, and three kill |
| `fight_kindler_drain_tick` | 1.5 | **2.5** | At 5/s that's 2 hurt flashes a second, under the 0.33 s flash gap (≤ 3/s). A tick of 1.5 would ask for 3.3 a second, and the gap would swallow flashes |
| `fight_kindler_roll_s` | 0.25 | KEEP | A tight window after a 0.6 s tell. A roll timed into the crouch works; a panic roll mostly doesn't |
| `fight_kindler_shake_m` | 1.5 | KEEP | |
| `fight_kindler_shaken_s` | 1.2 | **0.9** | The stun is the kill window. Kindler = 6 hits. At 70% (optimum), 0.9 s ≈ 6.3 hits: an optimum player only just kills it inside the stun. At 35% a first-timer lands ~3, so it leaps again. A window of 1.2 s gives the optimum player 2 spare hits, which is a gift |
| `fight_kindler_cling_max_s` | 0 | KEEP | It never lets go by itself. Only a roll or a hit frees you (locked) |
| `fight_kindler_cling_back_m` / `_up_m` | 1.3 / 0.7 | KEEP | How it looks on you, not a rule |
| `fight_kindler_engine_after_s` | 12 | **8** | v03 §6: dark + still 3 s loses it, and then it searches for 10 s. With 8 s it goes to the Engine during that search, so hiding moves the drain onto the COLD timer (×4). Going dark saves your body but costs warmth. That's the trade, not a free hide |
| `fight_siphon_thief` | 1 | KEEP | Locked: a thief, never hunts |
| `fight_siphon_shoulder_m` | 1.1 | KEEP | |
| `fight_siphon_shoulder_knock` | 5 | KEEP | ~1-1.5 m shove. That's enough to break a body-block, but not a launch |
| `fight_siphon_shoulder_dmg` | 4 | **8** | Standing in a stream of 8 Siphons: at 4 = 32 hp, which regen hides, so body-blocking becomes the free answer to 24 thieves. At 8 = 64 hp, so you must shoot, not stand. It stays small against its claw (25) |
| `fight_siphon_shoulder_cd_s` | 1 | KEEP | |
| `fight_siphon_corner_m` | 1.6 | KEEP | One claw swing (fight_siphon_hit 25, locked fight numbers v1), then it runs |
| `fight_hitstop_flash_gap_s` | 0.33 | KEEP | The Lead's no-strobe rule. The drain tick above is set to fit under it |
| `fight_siphon_kneel` | 1 | KEEP | Locked: it kneels once per raid at a running fire |
| `fight_siphon_kneel_s` | 5 | KEEP | Locked 5 s. Hits don't break it: it's the free shooting window in v03 §1 |

**Changes: 6 rows.**

| Knob | From | To |
|---|---|---|
| `leap_dmg` | 8 | 15 |
| `drain_hp_s` | 3 | 5 |
| `drain_tick` | 1.5 | 2.5 |
| `shaken_s` | 1.2 | 0.9 |
| `engine_after_s` | 12 | 8 |
| `shoulder_dmg` | 4 | 8 |

**The check (bot raid 1, then a human):**
- An optimum human: 0 coal lost, ≤ 1 down.
- The bot: 0.5-1 down per run.
- If a human first-timer goes down ≥ 2 times in raid 1, soften in this order: `shaken_s` back to 1.1 → `drain_hp_s` 4. **Never `leap_dmg` first:** the leap is the Kindler's threat.
