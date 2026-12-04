# Hours 2–3 pacing sheet v02, minutes 60–180 (Systems, explore)
office-Systems, 2026-12-03. **PROPOSED.** This sheet merges and replaces the second-hour and third-hour sheets, which are both kept.
- **The GROW pick on of-sys-third-hour (DECIDED 12-03) still holds,** minus its Seizer step (§3).

**What v02 changes:**
- **No Seizer at the factory.** The first meeting is on side 2, on the expedition raid, after this sheet ends (`Systems - Seizer arc numbers v01.md`).
- **Side 1 runs to ~3 h** (structure v02). Hour 2 is T2 into T3 at ~100. Hour 3 is T3 Clinker. **The old ~100 "tier 2 breach" is gone**: side 2 opens with a breach raid at ~3 h.
- Nests 3+ are Knockers and Glowplugs only (`Systems - Nest raids 1-5 v02.md`).

Solo numbers. Co-op (1–4) scaling is a later sheet.

**Rules:**
- **Dead spot:** over 3 min with nothing new.
- **Spike:** two new threats at once.
- **Quiet stretch:** no new threat type while other things are still new.

## 0. The anchor
- Automation ~25. Nest 2 (Knocker pair) is cleared at ~45. The first-hour v02 knobs are assumed.
- **Nests from nest 3:** `nest_every_late_s` **900** after each clear, plus ~3 min per assault, so a nest every ~18 min:

| Nest | 3 | 4 | 5 | 6 | 7 | 8 | 9 |
|---|---|---|---|---|---|---|---|
| Minute | ~60 | ~77 | ~95 | ~113 | ~131 | ~149 | ~167 |

  Nests 6+ use GROW.
- **The surge** caps at ×1.5 around ~55–65 (`Director.cs:24`). After that, raids grow with haul and the nest multiplier.
- **Research:** columns 2–5 run ~60–120, one finishing every ~5 min. **T3 Clinker columns aren't in the build yet** (R2).
- **The breach:** the first pry comes with T3 done (`pry_on_tier_done` 3). It can't be used before `breach_min` **165**. Then the breach raid (Pressure 2) goes to any sealed face, and side 2 opens at ~3 h.

## 1. Minute by minute
| Min | What's new | Threat | Notes |
|---|---|---|---|
| 45–60 | Column 2 research; heat upgrades (Water jackets, Banked fire) | same types | |
| **~50** | **Knockers in every base raid** | step-up | `knocker_all_after_nest_min` **20**: 8 min after the pair, 10 before nest 3 |
| **~60** | **Nest 3**: 2 Knockers + 2 Glowplugs, hp 75 | step-up | Raids ×1.3 while it stands. Strays (2 Siphons a minute) while you're Hot |
| 63–77 | Column 3 research; Governor and Relief valve | same types | Quiet stretch Q1: fine while research lands every ~5 min |
| **~77** | **Nest 4**: 3 Knockers + 2 Glowplugs, hp 90 | step-up | ×1.35 |
| 80–95 | Column 4 (optics, the Lens recipe); Running hot, Advanced timing | same types | |
| **~95** | **Nest 5**: 3 Knockers + 3 Glowplugs, hp 105 | step-up | ×1.4 |
| **~100** (95–110) | **T3 Clinker: the warm ring grows a third time.** Hot burns leave clinker, and the forge makes **hot bricks** (2 per clinker) | — | No fight here (it used to be the breach), so it can't stack with nest 5 |
| **~105** | **★ Pick P: first Pressure 1 raids** (Outskirts, 0.2–0.6 km, ~6 min, 2 bricks) | new (raid out) | Fills hour 3 and teaches bricks and banking before side 2 (§2 D2) |
| 110–120 | Column 5 (charge forge, tolerance 3); first Outskirts seams (Nickel, Graphite, Mica, thin) | — | Today's last research |
| **~113** | **Nest 6** (GROW): 3 Knockers + 4 Glowplugs, hp 120, ×1.45 | step-up | |
| 120–165 | **T3 Clinker columns** (needs a content sheet, R2); P1 raids for Salvage; stage gifts | — | |
| **~131** | **Nest 7**: 4 Knockers + 4 Glowplugs, hp 135, ×1.5 | step-up | |
| **~149** | **Nest 8**: 4 Knockers + 5 Glowplugs (the guard cap), hp 150, ×1.55 | step-up | |
| **~165** | **T3 done: the pry and the breach raid open** | — | `breach_min` 165 |
| **~167** | **Nest 9**: guards capped, hp 165, ×1.6 (the cap) | step-up | Lands near the breach (B1) |
| ~170–180 | **The breach raid (Pressure 2) to a sealed face** | raid out | Nest timers pause during it and for 180 s after (`breach_quiet_s`). Side 2 opens at ~3 h |
| 3 h + | Side 2: shafts. The expedition raid into the Wilds is **the first Seizer meeting** | — | Out of this sheet's scope |
| any | Jump start 1–2 in hour 2, rare in hour 3. Cold is rare while shipping; long P1 raids rely on bricks | — | |

**Slow case (Automation 36):** add ~11 min up to T3 (~110–120). The breach stays at ≥ 165, so side 2 still opens at ~3 h.
**Today's knobs (no first-hour v02):** nests every ~18 min from nest 2 at ~52 (3 at ~70, 4 at ~88, 5 at ~106, GROW from ~124). Same shape, ~10 min later.

## 2. Flags
| # | Kind | When | What | Fix |
|---|---|---|---|---|
| S5 | Spike | 50–60 | Every-raid Knockers vs nest 3 | `knocker_all_after_nest_min` 20 (v01 had 25, for a nest 3 at ~70) |
| ~~S6~~ | closed | ~100 | v01: the tier 2 breach fight stacked with nest 5. **T3 has no fight now** | — |
| **B1** (new) | Stack risk | ~165–180 | Nest 9 (~167) can be standing when the breach raid opens. Going out leaves the base under ×1.6 raid points, settled by the **away roll** while no player is near (brief 11 A1, end of page) | **The breach raid can't start while a nest stands**, plus `breach_quiet_s` 180 (timers pause, never reset) |
| Q1 | Quiet stretch | 63–95 | Nests step up, but no new type | OK while research lands every ~5 min. Bot P2 checks |
| **R2** | Runs dry (content) | 120–165 | Research ends at ~120. **T3 Clinker has no columns in the build** | **A T3 column sheet** (Systems + GM): the clinker and hot brick chain, forge recipes, and Outskirts ore uses. Until it's built, hour 3 rests on the ring, GROW, P1 raids and stage gifts |
| **D2** | Dead spot | 120–165 | Without R2's content or pick P, there's only GROW repeats and gifts | **Pick P** (Pressure 1 raids at T3), plus R2 |
| G1 | Watch | 113+ | GROW at the guard cap can pin `max_alive` 30 | Bot P2 logs time at 30 alive |
| ~~R1~~ | closed | — | v01: "no second pry bar". Now intended: the first pry comes with T3 done | `pry_on_tier_done` 3 |

## 3. Knob changes (proposed)
| Knob | Now | Proposed | Why |
|---|---|---|---|
| `knocker_all_after_nest_min` | 30 | **20** | S5 |
| `nest_every_late_s` (new) | — | **900** from nest 3 | Spreads nests 3–9 over hours 2–3 |
| `breach_quiet_s` (new) | — | **180**, applied to the **breach raid** (was the tier 2 breach fight) | B1 |
| `breach_needs_no_nest` (new) | — | **1** | B1 |
| `pry_on_tier_done` (new) | 1 | **3** | Side 1 runs to ~3 h |
| `breach_min` (new; replaces `tier2_pry_min`) | — | **165** | No early side 2 |
| `ring_grow_on_tier` (new) | — | **2, 3** | One ring per tier on side 1 |
| `p1_raids_from_tier` (new, pick P) | — | **3** (0 = off) | D2 |
| GROW: `nest_repeat_hp_step` 15 · `nest_repeat_mult_step` 0.05 · `nest_repeat_mult_max` 1.6 · `nest_repeat_guard_max` 9 | as decided | **keep** | DECIDED GROW |
| `nest_repeat_seizer_step` | 50 | **remove** | No Seizer at nests. The guard step carries the growth |
| `tier2_cols`, `tier2_pry_min` (v01 proposals) | — | **drop** | Replaced by `pry_on_tier_done` and `breach_min` |
| `tiers.csv` | build tier 2 has `sides:2` | **T2 and T3 on `sides:1`; T4 = `sides:2`** | Coder re-time to structure v02 |

## 4. Bot check
**P2** in `Systems - Bot run brief P1+P2 v02.md`: now 180 min, covering this sheet.

## Systems' pick
**All of §3, plus pick P.**
- The two knob fixes (S5, B1) keep the threats ≥ 8 min apart.
- Pick P is the cheapest fill for hour 3. It reuses raids, bricks and the Outskirts ring that side 2 needs anyway.
- R2 is a content job, not a knob.

## World-rules fix 12-04 (brief 11 A1): base raids while no player is near
- **Rule 4:** with no player near the base, no raiders walk in. A raid that comes due while **no player is within `raid_real_r` 150 m of the engine** is settled as a **sim roll** (once per raid, never per tick):
  - attack = the raid's points (with every multiplier: nests, Pressure, ×1.6) × `away_raid_scale` 1.0;
  - defence = wall tiles on that side × `away_wall_def` 0.5 + turrets × `away_turret_def` 4;
  - **lost = clamp((attack − defence) / `away_pts_per_building` 12, 0, `away_lost_max` 6)** buildings, wrecked from the outside in (walls first, then the nearest machines); plus stolen ore = (attack − defence) × `away_ore_per_pt` 3 from the nearest chests;
  - **a report on return** (the first time a player comes within 150 m): "While you were out: raid of N, lost X, ore taken Y", with the wrecks shown as rubble to rebuild.
- **A player comes within 150 m while a raid is due or running:** the points not yet rolled spawn as a real wave at the fronts (the normal rules).
- No change near a player. Co-op: any one player within 150 m makes the raid real.
