# Nest raids 1–5 v02 (Systems, explore)
office-Systems, 2026-12-03. **PROPOSED changes to a DECIDED card.** v01 is kept (`Systems - Nest raids 1-5.md`). Card of-sys-nest-raids = "heat" (director 12-02) and of-sys-third-hour = GROW (12-03) still hold.
- **The change:** the director's rule (12-03), **no Seizer at nests or the factory**, so nests are guarded by Knockers and Glowplugs only. The Seizer now lives in the Wilds: `Systems - Seizer arc numbers v01.md`.
- **The Coder list** (`reports/Systems - Nest raids Coder list.md`) needs the §5 knob changes when the director signs.

## 1. What a nest raid is (unchanged, minus the Seizer)
- **The assault:** go out and clear it: its guards, plus the Siphons it sends while hit.
- **The pressure while it stands:** base raids are bigger (`nest_raid_mult`), and the fog front leans toward it.
- Raids still come from shipping Noise (Locked).

**Timing:**
- Nest 1 at `nest_first_after_s` 300 after Automation.
- Nest 2 at `nest_every_s` 600 after nest 1 is cleared.
- From nest 3: `nest_every_late_s` 900.
- Spots outside the Gasket, past ring 2, on the fog side.

## 2. Nests 1–5
Raid points as ladder v1: Siphon 1, Glowplug 2, Knocker 14.

| Nest | ~Min | Nest hp | Guards | Sent while hit (every 10 s) | Raids while it stands | Assault | Clear reward |
|---|---|---|---|---|---|---|---|
| **1** | ~30 | 45 | 1 herald Knocker | 3 Siphons | ×1.2 | 60–90 s | −20% raid points; warm crater |
| **2** | ~42 | 60 | **2 Knockers (the pair) + 1 Glowplug** | 3 Siphons + 1 Glowplug every 2nd wave | ×1.25 | 90–120 s | **+20 gears and a heat refill** (moved from the Seizer wreck); **the far missing beats** (Sound) |
| **3** | ~60 | 75 | 2 Knockers + 2 Glowplugs | 4 Siphons + 1 Glowplug | ×1.3 | ~2 min | −20% |
| **4** | ~77 | 90 | **3 Knockers** + 2 Glowplugs | 4 Siphons + 1 Glowplug | ×1.35 | 2–3 min | −20% |
| **5** | ~95 | 105 | **3 Knockers + 3 Glowplugs** | 5 Siphons + 2 Glowplugs | ×1.4 | ~3 min | −20% |

**The idea per step:**
- Nest 1 teaches the heavy (flank the Knocker) and the Power Stroke.
- **Nest 2 is the side 1 peak: two Knockers at once.**
- Nests 3–5 add more of the known pieces. Nests 4 and 5 get one more Knocker each than in v01 to take the Seizer's weight. They're shorter fights than v01's, because there's no boss phase.
- The gun's ×0.2 against the nest itself stays, so a nest is always a "bring a Stroke" target.

## 3. Nest 6 and on: GROW (DECIDED), without the Seizer step
Each repeat:
- +15 nest hp;
- +0.05 raid mult (capped at ×1.6);
- one more guard, alternating Glowplug and Knocker, capped at **4 Knockers + 5 Glowplugs**.

| Nest | 6 | 7 | 8 | 9 | 10+ |
|---|---|---|---|---|---|
| ~Min | ~113 | ~131 | ~149 | ~167 | after the breach |
| Guards | 3K + 4G | 4K + 4G | 4K + 5G (cap) | cap | cap |
| Nest hp | 120 | 135 | 150 | 165 | +15 each |
| Mult | ×1.45 | ×1.5 | ×1.55 | ×1.6 (cap) | ×1.6 |

- **The +50 Seizer hp step is removed.** The guard step and nest hp carry the growth.
- On side 2 and later, nests keep growing at the cap. A per-side nest family (new guards) is a later sheet.

## 4. Nests and heat
| Rule | v02 | Knobs |
|---|---|---|
| **The nest smells heat** | Unchanged: while you're Hot, a standing nest sends 2 Siphons a minute | `nest_heat_strays_per_min` 2, `nest_heat_margin` 10 |
| **A meltdown is loud** | Unchanged | `meltdown_noise` 15 |
| ~~The Seizer steals heat~~ | **Removed from nests.** A Seizer seizing buildings only happens in side 4 base raids and the Vigil (Seizer arc §5) | `seizer_engine_drain_s`: unused before side 4 |
| **The fire comes home** | **Moves to nest 2's clear:** heat refilled to Hot (×1.5 lift), with no rev and no overheat risk | `nest2_clear_heat` 90, `nest2_clear_lift` 1.5 (renamed from `seizer_kill_*`) |

## 5. Knobs: v01 → v02
| v01 | v02 |
|---|---|
| `seizer_hp_by_nest` 200/200/250/300 | **remove** |
| `seizer_feeders_by_nest` 2/3/3/4 | **remove** |
| (the Seizer spawns at nests 2+) | `seizer_on_nest` **0** |
| `nest_guard_knockers` 1/1/1/2/2 | **1/2/2/3/3** |
| `nest_guard_hunters` 0/0/2/2/3 | **0/1/2/2/3** |
| `seizer_kill_heat` 90 · `seizer_kill_lift` 1.5 | `nest2_clear_heat` 90 · `nest2_clear_lift` 1.5 |
| (the wreck salvage, 20 gears) | `nest2_clear_gears` **20** |
| `nest_repeat_seizer_step` 50 | **remove** |
| `nest_first_after_s` 600 · `nest_every_s` 900 | 300 · 600, plus `nest_every_late_s` 900 from nest 3 |
| `nest_hp_base` 45 · `nest_hp_per` 15 · `nest_spawn` 3 · `nest_spawn_per` 0.5 · `nest_raid_mult_base` 1.2 · `nest_raid_mult_per` 0.05 · `nest_count_max` 5 | unchanged |

## 6. Bot checks
**P2** in `Systems - Bot run brief P1+P2 v02.md`: 180 min, seeds 0–3.

**Pass:**
- **no Seizer spawn;**
- each assault within its target length ±50%;
- ≤ 1 down per assault from nest 2 on;
- strays while Hot ≤ 15% of raider kills;
- GROW fights rise with each nest but stay under 180 s;
- < 60 s per raid at `max_alive` outside an assault.
