# New knobs for the Coder (Systems, explore)
office-Systems, 2026-12-03. **PROPOSED.** Everything here is PROPOSED. It's a spec only: no code is changed. These knobs make the bot run builds in `Systems - Bot run brief P1+P2.md` possible.

**Where they live:** every knob is one new row in `GrandEngine/Assets/_Game/Resources/Data/knobs.csv` (`knob,value,what it does`), read with `Knobs.Get` / `Knobs.GetI` with the same default in code. Add each row to the F12 tuning block like the other knobs.

**Today's behaviour:** each default below keeps the game as it is now. The value to set for the bot run is in the "Run value" column.

**Test style:** each test is a seeded bot or debug run reading telemetry. "Log" means add a telemetry event if there isn't one.

---

## 1. First hour (card of-sys-first-hour)
| Knob | Type | Default (today) | Run value | Rule | Test |
|---|---|---|---|---|---|
| `first_raid_hunter_share` | float 0–1, −1 = off | **−1** (use `hunter_share`) | 0 | For the session's first raid only, `RaidHunters` uses this share instead of `hunter_share` (`Fight.cs:256`; first = `Director.SessionRaids == 0`) | Seeds 0–3 at 0: raid 1 has 0 Glowplugs, raid 2 has ≥ 1. At −1: same counts as today |
| `carry_frac_first_ships` | int ≥ 0 | **0** (off) | 2 | For the first N ships of the session, a re-ignite uses `carry_frac_first` instead of `carry_frac` | Ship, re-ignite at once: start heat on ships 1–2 = base + 0.3 × (H − base); ship 3 uses 0.6. At 0: all use 0.6 |
| `carry_frac_first` | float 0–0.8 | **0.6** (same as `carry_frac`) | 0.3 | The carry share used by the knob above | As above |

**Needs first:** `carry_frac` is part of heat carry-over A1 (`Systems - Heat carry-over Coder list.md`, Step 3) and isn't in code yet. Build A1 Step 3 before these two.

## 2. D1 fillers (card of-sys-d1-fillers)
Each filler fires once per session. **Off by default:** `*_at_min` 0 = never.

| Knob | Type | Default (today) | Run value | Rule | Test |
|---|---|---|---|---|---|
| `snatch_at_min` | float min | **0** (off) | 16 | At this minute, the next Noise raid becomes the Snatch (it replaces that raid; no extra raid) | Log `filler_snatch` once at ≥ 16 min, on a raid; raid count per hour same as today |
| `snatch_size` | int | 7 | 7 | Siphons in the Snatch, no Glowplugs | Spawned = 7 Siphons, 0 Glowplugs |
| `snatch_target` | string | shelf | shelf | The Snatch Siphons target the bar shelf, not buildings | No building damage from Snatch Siphons; shelf count drops |
| `snatch_trail_drop` | float 0–1 | 0.5 | 0.5 | Share of the bars an escaping Siphon drops on its way out (`Spill.MakeAt`) | Bars dropped ≈ 50% of bars stolen (±1 per Siphon) |
| `snatch_trail_toward_nest` | 0/1 | 1 | 1 | The escape heads for the side where nest 1 will dig in; it comes from an unopened side (as `group_offline_share`) | Nest 1 later digs in on the same side as the trail, ≥ 3 of 4 seeds |
| `snap_at_min` | float min | **0** (off) | 20 | The Cold Snap starts at this minute | Log `filler_snap` start and end once |
| `snap_s` | float s | 120 | 120 | How long it lasts | End − start = 120 s (+ any raid pause) |
| `snap_cool_mult` | float 1.5–3 | 2 | 2 | Running hold and Cooling run this much faster. **Never the half-life** | During the Snap, time ship → cold ≈ 105 s, not ~210; the 15 s half-life is the same |
| `snap_min_hold_s` | float s | 60 | 60 | The Running hold never drops under this during the Snap (after `heat_time_scale`) | Set `heat_time_scale` 0.5: the hold is still ≥ 60 s |
| `snap_ship_charge` | float 0–0.1 | 0.05 | 0.05 | Extra Power Stroke charge per ship during the Snap | Charge per ship during the Snap = usual + 0.05 |
| `snap_frost_look` | 0/1 | 1 | 1 | The frost look creeps in at the edge, as a look only: no change to warm ground | Build area and power area are unchanged during the Snap |
| `snap_pause_in_raid` | 0/1 | 1 | 1 | The Snap timer pauses while a raid is on | Raid during the Snap: end time moves back by the raid's length |
| `hauler_at_min` | float min | **0** (off) | 24 | The Spilled Hauler appears at this minute | Log `filler_hauler` spawn once |
| `hauler_dist_m` | float m | 20 | 20 | How far past the warm edge it spawns | Distance from the warm edge = 20 ± 2 m |
| `hauler_gears` / `hauler_copper_bars` | int | 8 / 20 | 8 / 20 | What the spill holds (`Spill.MakeMixed`) | Gathered fully: +8 gears, +20 copper bars |
| `hauler_stray_s` | float s | 30 | 30 | While someone is out at the hauler, a stray comes after this long (in place of `stray_after_s` 150) | Bot at the hauler: first stray ≤ 30 s after arriving |
| `hauler_after_snap_s` | float s | 120 | 120 | The hauler waits until this long after the Snap ends | Snap at 20, hauler set to 21: it spawns ≥ 2 min after the Snap ends |
| `d1_scale_to_tier` | 0/1 | **0** | 1 | If 1, the three fire at 40% / 60% / 80% of the way from the first raid to Automation, not at fixed minutes | Automation at 36: fillers at ~16 / ~24 / ~31; all before Automation |

## 3. Second hour (card of-sys-second-hour)
| Knob | Type | Default (today) | Run value | Rule | Test |
|---|---|---|---|---|---|
| `breach_quiet_s` | float s | **0** (as today) | 180 | After a breach ends (opened or failed, `Fight.cs:610/645`), no nest digs in for this long. Today `Nest.cs:48` only waits *during* the breach | Set a nest timer to land mid-breach: it digs in ≥ 180 s after the breach ends. At 0: right after, as today |
| (same knob) | | | | When the Seizer march is built (Seizer Coder list, Step 5), the march timer also holds through the breach and this window. Timers pause, they don't reset | Ignore nest 4 through a breach: the march starts ≥ 180 s after the breach ends |
| `nest_every_late_s` | float s, −1 = off | **−1** (use `nest_every_s`) | 900 | From nest 3 on (`Nest.Killed ≥ 2`), the gap after a clear uses this in place of `nest_every_s` (`Nest.cs:171`) | `nest_every_s` 600 + this 900: gap after nests 1–2 = 600 s, after nest 3+ = 900 s. At −1: all gaps = `nest_every_s` |

**Note:** `breach_quiet_s` is new and separate from the hard-coded `Fight.BreachQuiet` 60 s (the raid quiet after a breach). Don't merge them.

## Done when
- Every row is in `knobs.csv` with the default above.
- One bot run on build T (all defaults) matches today's timings: the same raid, nest and Automation minutes on seeds 0–3.
- Each test above passes with the run value.
