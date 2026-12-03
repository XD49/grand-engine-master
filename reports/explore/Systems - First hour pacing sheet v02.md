# First-hour pacing sheet v02 (Systems, explore)
office-Systems, 2026-12-03. **PROPOSED.** v01 is kept (`Systems - First hour pacing sheet.md`).

**What v02 changes** (director's rule via the Office Lead and GM):
- **No Seizer in hour 1 or at the factory.** The first meeting is on side 2, on the expedition raid. The hunt tools come at T6, and the intended hunt is side 3 (`Systems - Seizer arc numbers v01.md`).
- **Fits structure v02** (`Systems - Game structure v02.md`): side 1 runs 0–~3 h (T1–T3). There is **no face breach at Automation**: the warm ring grows instead (first-hour script v02, §2 #8).
- Nests are guarded by Knockers and Glowplugs only. Nest 2 = a Knocker pair.

Solo numbers. Co-op (1–4 players, host) scaling is a later sheet.

**Rules:**
- A **dead spot** is over 3 min with nothing new.
- A **spike** is two new threats at once.

## 0. The anchor
- **Automation at ~25 min** (bot runs: 19 / 25 / 36). The slow case is 36.
- Raids come from shipping Noise as before (`first_raid_min` 4; first raid at 5–7 min, then one every 2–4 min).
- **Tiers on side 1:**

| Tier | What it is | When |
|---|---|---|
| T1 | By hand → belts | 0–~25 |
| T2 | Automation, labs | ~25–~100 |
| T3 | Clinker | ~100–~180 |

  Build tier 1 (Automation) = T2. Build tier 2 ("Steel and the east") becomes T3 and **opens no side**.
- **Nests** use the §3 knobs (card of-sys-first-hour "all"): nest 1 at 300 s after Automation, then 600 s after each clear.

## 1. Minute by minute (Automation ~25, §3 knobs)
| Min | What's new | Threat | Notes |
|---|---|---|---|
| 0–1 | Gather coal and ore; feed the basins | — | Hands only |
| ~1 | First ignition: hold F, rev, shift ×3 | — | Heat starts at base 30 |
| ~2 | First ship; walk down for the bars | — | Carry-over starts. First 2 ships at `carry_frac` 0.3 (S1) |
| 3–5 | Drill, belt, inserter, combo | — | |
| ~5–6 | First cold possible | mild | A1 half speed and the strip warning |
| **~6** | **First base raid: Siphons only** | new | Glowplugs wait for raid 2 (S2) |
| **~9** | **Glowplugs join** | new | 3 min after the Siphons |
| 9–24 | Research picks; base raids every 2–4 min | same types | D1 fillers (Snatch ~16, Snap ~20, Hauler ~24) if picked |
| **~25** | **Automation + the warm ring grows** (T2) | — | Assembler and gears. A second frost roll-out; new veins thaw. **No pry bar, no breach** |
| **~30** | **Nest 1 + the herald Knocker** | chosen spike | The player picks the moment. The herald stands until you're within 20 m. Raids ×1.2 while it stands |
| ~31–36 | First Power Stroke; nest 1 cleared (the first raid out, in small) | — | −20% raid points for the next raids. The crater stays warm |
| **~35** | **Knockers join every 2nd base raid** | new | 5 min after nest 1 is spotted |
| **~42** | **Nest 2 + a Knocker pair** (2 Knockers + 1 Glowplug guard) | step-up | No new type: the Knocker has been in raids for 7 min |
| ~43–45 | Nest 2 cleared | — | **Pays 20 gears and a heat refill** (the old Seizer wreck reward). **The missing beats sound far off**: Sound only, nothing on screen |
| 45–60 | Labs, Electronics, Optics; heat upgrades open | same types | The factory keeps adding things every few minutes |
| any | Jump start only if integrity hits 0 | — | 0–1 times in hour 1 |

**Slow case (Automation at 36):** the ring at ~36, nest 1 at ~41, Knocker raids at ~46, nest 2 at ~53. That's still inside hour 1.
**Today's knobs (no §3):** nest 1 at ~35, nest 2 at ~50, Knocker raids at ~45. The S2 and D1 flags stay open.

## 2. Flags
| # | Kind | When | What | Fix |
|---|---|---|---|---|
| S1 | Spike (heat) | 2–3 | Re-igniting at once starts near the red | `carry_frac_first_ships` (unchanged from v01) |
| S2 | Spike (threats) | ~6 | Siphons and Glowplugs arrive together | `first_raid_hunter_share` 0 (unchanged) |
| D1 | Dead spot | 16–24 | Research is gated on parts | Nest 1 closer to Automation, plus the D1 fillers card (unchanged) |
| **S3 → closed** | — | ~42 | v01: Knocker raids, then the Seizer 5 min later. **The boss is gone.** Nest 2 is a pair of a type already met | Keep `knocker_half_after_nest_min` 5, so the Knocker is in raids 7 min before the pair |
| S4 | Chosen spike (OK) | ~30 | Nest 1 + the herald together | Keep |
| **N1** (new) | Check | ~45–50 | Without a boss, does nest 2 still feel like the hour's peak? (first-hour script, check 2) | Playtest point 2. If it's flat, add Glowplugs to nest 2's guard, not a boss |

## 3. Knob changes (proposed)
| Knob | Now | Proposed | Why |
|---|---|---|---|
| `first_raid_hunter_share` (new) | 0.25 | **0** | S2 |
| `carry_frac_first_ships` (new) | — | **2 ships at 0.3** | S1 |
| `nest_first_after_s` | 600 | **300** | D1: nest 1 at ~30 |
| `nest_every_s` | 900 | **600** (nests 1→2 only; see `nest_every_late_s` in the hours 2–3 sheet) | Nest 2 at ~42 |
| `knocker_half_after_nest_min` | 10 | **5** | The Knocker is known before the pair |
| `seizer_on_nest` (new) | (the Seizer guards nests 2+) | **0** | No Seizer at nests, ever |
| `nest2_guard` (new) | 1 Knocker + Seizer | **2 Knockers + 1 Glowplug** | The pair |
| `nest2_clear_gears` (new; was the wreck salvage) | — | **20** | The reward moves from the Seizer to nest 2 |
| `nest2_clear_heat` / `nest2_clear_lift` (renamed from `seizer_kill_heat` / `seizer_kill_lift`) | 90 / 1.5 | **90 / 1.5** | The heat refill moves too |
| `pry_on_tier_done` (new; today it's hard-coded on build tier 1) | 1 | **3** | No breach at Automation. The first pry comes with T3 done (~3 h) |
| `ring_grow_on_tier` (new) | — | **2, 3** | Automation (T2) and Clinker (T3) each push the warm ring out once |
| `research_time` | 1 | check only | If P1 shows Automation after 30, try 0.8 |

**Beats with §3:** Siphons ~6 · Glowplugs ~9 · Automation and the ring ~25 · nest 1 ~30 · Knocker raids ~35 · nest 2 pair ~42. Every new threat is ≥ 3 min from the next.

## 4. Bot check
**P1** in `Systems - Bot run brief P1+P2 v02.md`.

**Pass:**
- Automation at 22–30;
- **nest 2 cleared before 55 min;**
- **no Seizer spawn;**
- no face opens;
- no two new threat types within 3 min;
- no 8+ min stretch without something new.
