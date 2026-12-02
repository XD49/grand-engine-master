# First-hour pacing sheet (Systems, explore)
office-Systems, 2026-12-03. **PROPOSED.** What a new player meets, minute by minute, using only decided cards and tuned numbers:
- raider ladder B;
- heat upgrades "four";
- nest raids "heat";
- jump start A (Lab crank, Default preset);
- heat carry-over A1;
- Seizer v2 "parts".

Build numbers come from `knobs.csv`, `techs.csv`, `tiers.csv` and `tutorial.csv`.

**Rules:**
- A **dead spot** is over 3 min with nothing new.
- A **spike** is two new threats at once.

---

## 0. The anchor, and how sure this is
- Everything after the first raid hangs on **when Automation lands**. `tiers.csv` targets minute 30. Bot runs have reached it at 19, 25 and 36 min. This sheet uses **~25 min** and gives the slow case (36) where it matters.
- **Raids:** none before `first_raid_min` 4. Noise fills 7 per ship plus 2 a minute, and raids come at 100. The build log puts the first raid at 5–7 min, then one every 2–4 min.
- **Nests:** the first nest digs in `nest_first_after_s` 600 s after Automation. The next comes `nest_every_s` 900 s after a nest is cleared. The Seizer guards nest 2 onward.
- These are estimates from the rules, not a playtest. Bot batch P1 (§4) checks them.

## 1. Minute by minute (Automation at ~25)
| Min | What's new | Threat | Notes |
|---|---|---|---|
| 0–1 | Gather spilled coal and ore; feed the basins (tutorial 1–2) | — | Hands only |
| ~1 | **First ignition**: hold F, the rev, shift ×3 (tutorial 3–4) | — | Heat starts at base 30, not 5 (carry-over) |
| ~2 | **First ship**; walk down for the bars (tutorial 5) | — | **Heat carry-over starts here**: Hot ~60 s on the strip, pistons fast and easing |
| 2–3 | Mine coal; "Feed it again before it cools" (tutorial 6–7) | ⚠ **overheat** | Re-igniting at once starts the rev at ~72, just under the red. Step 7 sends a brand-new player straight into meltdown risk (§2, S1) |
| 3–5 | Place a drill, belt it, inserter, combo (tutorial 8–11) | — | Running heat holds ~2 min |
| ~5–6 | **First cold possible** if they stay at the drills (~3.5 min after a ship) | mild | A1: half-speed factory, the strip's "cooling" warning, Sound's cough. A gentle first lesson |
| **~6** | **First raid: Siphons + Glowplugs** | ⚠ **spike** | ~13 points: ~10 Siphons + 1–2 Glowplugs, 3 waves 14 s apart. Two new enemy types at once (§2, S2) |
| 7–9 | Relax 120 s; first research picks (belts, inserters, drills: 60 s each) | — | |
| 9–16 | Raids every 2–4 min (+3% each); strays after 150 s of calm; queue / capacity research | same types | The factory is still new every few minutes |
| **16–24** | Waiting on gears for smelt1, labs and logistics (180 s each) and Automation's parts | same types | ⚠ **dead spot** (~8 min): no new enemy, research gated on parts (§2, D1) |
| **~25** | **Automation** (tier 1): assemblers and gears. **First pry-bar face** (one per tier) | breach fight | A big new beat: new building plus a breach fight |
| 25–35 | Electronics and labs; the heat upgrade tree opens (after Automation) | same types | Upgrades are new every few minutes, so no dead spot |
| **~35** | **First nest** digs in, guarded by the **herald Knocker** | ⚠ chosen spike | Two new things (the nest and the Knocker), but the player goes to them and picks when. Raids ×1.2 while it stands |
| 35–40 | Assault nest 1 (60–90 s); first Power Stroke use likely | — | Nest cleared: −20% raid points for the next raids |
| ~45 | **Knockers join raids** (every 2nd raid, 10 min after spotting) | new | |
| ~50 | **Nest 2 + the first Seizer** (15 min after nest 1 cleared) | new boss | ~5 min after Knocker raids start: close, but in a different place (§2, S3) |
| 50–60 | Seizer fight (60–120 s with parts), the wreck salvaged for 20 gears; heat refill on the kill | — | Marches on the base 10 min after it wakes if ignored |
| any | **Jump start**: only if integrity hits 0 | — | Default crank ~17–21 taps (~8 s). Likely 0–1 times in hour 1; can land in a raid on purpose |

**Slow case (Automation at 36):** nest 1 at ~46 and the Seizer at ~63, outside the first hour. The 16–24 dead spot stretches to ~16–35.

## 2. Flags
| # | Kind | When | What | Fix |
|---|---|---|---|---|
| **S1** | Spike (heat) | 2–3 min | Tutorial step 7 says "Feed it again before it cools". With carry-over, re-igniting at once starts near the red, so a new player's 2nd or 3rd rev risks a 25 s meltdown before they know what heat is | Gentler carry for the first 2 ships (`carry_frac_first_ships`), and GM/UI reword step 7 (e.g. "Feed it again while it runs") |
| **S2** | Spike (threats) | ~6 min | The first raid brings Siphons **and** Glowplugs, two new types | First raid Siphons only; Glowplugs from raid 2 (ladder L2 was testing 3 vs 2 Glowplugs here) |
| **D1** | Dead spot | ~16–24 (to 35 if slow) | No new threat; research waits on parts | Pull the first nest closer to Automation, and check research parts (Coder's open "research is slow" item) |
| **S3** | Near-spike | ~45–50 | Knocker raids, then the first Seizer 5 min later | Start Knocker raids sooner after spotting, so the heavy is known well before the boss |
| S4 | Chosen spike (OK) | ~35 | Nest + herald Knocker together | Keep: the player chooses the moment. The herald stays put until the player is within 20 m |
| — | Note | ~5–6 | First cold can come mid-tutorial while laying belts | Keep: A1 is mild and the strip warns. Tutorial text should mention cold once (GM/UI) |
| — | Note | hour 1 | The Seizer lands at ~50 only if Automation is ≤ ~27 min | Tied to D1's fix |

## 3. Knob changes (proposed)
| Knob | Now | Proposed | Why |
|---|---|---|---|
| `first_raid_hunter_share` (new) | — (uses `hunter_share` 0.25) | **0** | S2: the first raid is Siphons only |
| `carry_frac_first_ships` (new) | — | **2 ships at `carry_frac` 0.3** | S1: no near-red re-ignite in the tutorial |
| `nest_first_after_s` | 600 | **300** | D1: nest 1 at ~30, not ~35 (~41 in the slow case, not ~46) |
| `nest_every_s` | 900 | **600** | Brings the first Seizer to ~42–45 min, inside hour 1 even if Automation slips a bit |
| `knocker_half_after_nest_min` | 10 | **5** | S3: Knocker raids from ~35, so ~7 min before the Seizer |
| `research_time` (global) | 1 | **check only** | D1: if bot P1 shows Automation after 30 min, try 0.8 before touching nests further |

With these changes:

| Min | Beat |
|---|---|
| ~6 | Siphon raid |
| ~9 | Glowplugs |
| ~25 | Automation |
| ~30 | Nest 1 + herald |
| ~35 | Knocker raids |
| ~42 | First Seizer |

Nothing new lands within 3 min of another threat, and the longest gap with no new threat (9 → 25) is filled by research and the factory.

## 4. Bot check (PC1, home)
**P1:** 60 min, seeds 0–3, with and without §3. Log the minute of each first:
- ignition and ship;
- cold;
- each raid type;
- face;
- nest;
- Knocker raid;
- Seizer;
- jump start.

**Pass:**
- Automation at 22–30;
- first Seizer before 55 min;
- no two firsts of new threat types within 3 min of each other;
- no 8+ min stretch without a new building, research or threat.
