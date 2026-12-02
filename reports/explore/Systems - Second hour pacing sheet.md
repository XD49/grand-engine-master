# Second-hour pacing sheet, minutes 60–120 (Systems, explore)
office-Systems, 2026-12-03. **PROPOSED.** Same method as the first-hour sheet. Uses only decided cards:
- raider ladder B;
- heat upgrades "four";
- nest raids "heat" (nests 1–5);
- jump start A (Lab crank, Default preset);
- heat carry-over A1;
- Seizer v2 "parts".

Build numbers come from `knobs.csv`, `techs.csv`, `tiers.csv`, `Director.cs` and `Fronts.cs`. The open first-hour changes (card of-sys-first-hour) are **not** assumed; §4 shows what they would do to hour 2.

**Rules (as hour 1):**
- A **dead spot** is over 3 min with nothing new.
- A **spike** is two new threats at once.
- New for hour 2: a **quiet stretch** is a long run with no new *threat type*, while research or buildings still give new things. It's not a dead spot, but it's worth watching.

---

## 0. The anchor, and how sure this is
- As in hour 1: Automation at **~25 min** (bot runs: 19 / 25 / 36). Nest 1 at ~35, cleared ~37.
- **Nests:** the next nest digs in `nest_every_s` 900 s (15 min) after the last one is cleared. Each assault takes ~3 min, so a new nest every ~18 min.
- **Knockers:** half the raids from 10 min after nest 1 is spotted (~45), **every raid** from 30 min after (`knocker_all_after_nest_min` 30, so **~65**).
- **Raid surge:** +3% per raid (`surge_ramp` 0.03), capped at ×1.5 (`surge_ramp_max` 0.5, `Director.cs:24`). The cap comes after ~17 raids, so at **~55–65 min**. After that, raids grow only with haul (`raid_size_base` 6 + 2.2 × haul^0.33) and with a standing nest (×1.25–1.4).
- **Tier 2 "Steel and the east"** opens with the second side (`sides:2`). `tiers.csv` targets 105. Bot runs beat the tier 1 target by ~5 min, so this sheet uses **~100** and gives a range of 95–110.
- **Research:** columns 2–5 are 15 techs, 4,330 s in a row (~72 min) on one lab. Hour 2 finishes one every ~5 min. Aurite is in the home yard, so optics and Lens aren't stuck on a side.
- These are estimates from the rules, not a playtest. Bot batch P2 (§5) checks them.

## 1. Minute by minute (Automation at ~25)
| Min | What's new | Threat | Notes |
|---|---|---|---|
| ~52–57 | (end of hour 1) Nest 2 + first Seizer (200 hp, 2 feeders); wreck salvaged, heat to 90 | boss | Starts hour 2 with the kill's heat high |
| 57–65 | Column 2 research (300 s each: fast belts, deep drill, sockets 2); heat upgrades bought (Water jackets, Banked fire) | same types | Surge reaches its ×1.5 cap around here |
| **~65** | **Knockers in every raid** | heavier raids | Each raid now needs the front plate answered (×0.25 from the front) |
| **~70** | **Nest 3**: Knocker + 2 Glowplug guards, Seizer 200 hp with **3 feeders** | ⚠ **spike** | 5 min after every-raid Knockers. Two step-ups close together (§2, S5) |
| 70–73 | Assault nest 3; strays 2 Siphons a minute while Hot as long as it stands | — | Cleared: −20% raid points for 2 raids |
| 73–88 | Column 3 research (400 s: refining 2, fast hands, capacity 3, tolerance 2); Governor and Relief valve need circuits, so they land here | same types | ⚠ **quiet stretch** for threats (§2, Q1) |
| **~88** | **Nest 4**: 2 Knockers + 2 Glowplugs, **Seizer 250 hp** | step-up | Same boss, more hp. Raids ×1.35 while it stands |
| 88–91 | Assault nest 4 | — | If ignored, the Seizer marches at ~98 |
| 91–100 | Column 4 research (150 s, short): **optics** (Lens recipe), refining 3, sockets 3; Running hot / Advanced timing | same types | New building recipe (Lens) keeps it fresh |
| **~100** (95–110) | **Tier 2 "Steel and the east"**: second side opens with the pry bar, a breach fight | breach | The big hour-2 beat |
| **~106** | **Nest 5**: 2 Knockers + 3 Glowplugs, **Seizer 300 hp** | ⚠ **stack risk** | Can land inside or right after the breach fight (§2, S6) |
| 106–110 | Assault nest 5 | — | |
| 110–120 | Column 5 research (240 s: charge forge, tolerance 3); the east side's ore | same types | |
| ~125 | Next nest = **nest 5 again** (the setup repeats from here) | — | Hour 3's problem (§2, Q2) |
| any | **Jump start**: heavier raids (all Knockers, raids ×1.3–1.4 near nests) make integrity 0 more likely | — | Expect 1–2 in hour 2. Default crank ~17–21 taps |
| any | **Cold**: rare while shipping; a long nest assault far from the engine can go cold (A1 half speed) | mild | Cooling pauses in raids, not in nest assaults |

**Slow case (Automation at 36):** add ~11 min. Nest 3 ~81, nest 4 ~99, nest 5 ~117. Tier 2 probably still ~105–115, so **nest 4's Seizer march (~109) or nest 5 lands on the breach**: the S6 stack gets more likely, not less.

## 2. Flags
| # | Kind | When | What | Fix |
|---|---|---|---|---|
| **S5** | Spike | ~65–70 | Knockers join every raid at ~65, then nest 3 (first 3-feeder Seizer, 2 Glowplug guards) at ~70. Two step-ups 5 min apart | Pull every-raid Knockers 5 min earlier (`knocker_all_after_nest_min` 30 → **25**, so ~60), right after the first Seizer kill, 10 min before nest 3 |
| **S6** | Stack risk | ~100–110 | The tier 2 breach fight (~100) can overlap nest 5 digging in (~106) **or** an ignored nest 4 Seizer marching (~98). In the slow case it's very likely | **Breach quiet**: no nest digs in and no Seizer march starts during a breach fight or for 3 min after it (`breach_quiet_s` 180). Timers pause, they don't reset |
| **Q1** | Quiet stretch | ~73–88 (and 91–100) | No new threat type in hour 2 after ~70. Nest 4 is the same Seizer with more hp | **OK if research and upgrades hold** one new thing every ~5 min (they do on paper). Bot checks it. Don't add a new enemy for this |
| Q2 | Note | ~125+ | After nest 5 every nest is nest 5 again | Hour 3 needs its own sheet. Not a hour-2 fix |
| G1 | Watch | 60–120 | After the surge cap (~60), raids grow only with haul and nest mults. `max_alive` 30 can pin the field near nests | Keep the cap at ×1.5. Bot logs raid points and time at 30 alive |
| — | Note | ~65+ | Heat strays (2 Siphons a minute while Hot) whenever a nest stands. Nests stand ~3 min each here, so it's light | Keep |
| — | Note | ~98 | Seizer march at 10 min if nest 4 is ignored. The march grips the engine (drains heat, no integrity damage) | Keep. S6's guard covers the breach case |

## 3. Knob changes (proposed)
| Knob | Now | Proposed | Why |
|---|---|---|---|
| `knocker_all_after_nest_min` | 30 | **25** | S5: every-raid Knockers ~60, not ~65, 10 min clear of nest 3 |
| `breach_quiet_s` (new) | — | **180** | S6: no nest dig-in or Seizer march during a breach fight or 3 min after |
| `surge_ramp_max` | 0.5 | **keep** | G1: raids already grow with haul and nests |
| `nest_every_late_s` (new) | — | **900** (only if of-sys-first-hour "all" is picked) | §4: keeps nests 3–5 spread over hour 2 when the first two come faster |

With these changes (Automation ~25):

| Min | Beat |
|---|---|
| ~55 | First Seizer killed |
| ~60 | Knockers in every raid |
| ~70 | Nest 3 (3 feeders) |
| ~88 | Nest 4 (Seizer 250) |
| ~100 | Tier 2 breach |
| ~109 | Nest 5 (Seizer 300), held 3 min past the breach |

Every new threat is ≥ 9 min from the next one.

## 4. If the first-hour changes are picked (card of-sys-first-hour, open)
"All" sets `nest_first_after_s` 300 and `nest_every_s` 600. Then nests come every ~13 min: nest 2 ~42, nest 3 ~55, nest 4 ~68, nest 5 ~81, and **nest 5 repeats from ~94**. Hour 2 would have no new nest after ~81: a 40-min loop.

**Fix:** `nest_every_late_s` 900 from nest 3 on. Nests 3–5 then land ~60, ~78, ~96. Nest 5 before the tier 2 breach, so S6 gets *easier*. This only matters if "all" is picked; "safe" leaves nests as they are.

## 5. Bot check (PC1, home)
**P2:** 120 min, seeds 0–3, three builds: today, with §3, with §3 + first-hour "all". Log the minute of:
- each nest dig-in, assault start and clear;
- each Seizer fight (length, parts broken) and each march;
- every-raid Knockers;
- the tier 2 breach (start, end);
- each research finish and heat upgrade bought;
- each jump start and each cold;

plus raid points per raid and seconds spent at `max_alive`.

**Pass:**
- tier 2 at 95–115;
- no two new threats (nest, march, breach, Knocker step) within 5 min of each other;
- no 8+ min stretch without a new research, upgrade, building or threat;
- raids in min 100–120 are 1.3–2× the points of raids in min 50–60;
- under 60 s per raid at `max_alive` outside a nest assault;
- jump starts ≤ 3 in hour 2; colds ≤ 1 per 20 min for a builder bot.

## Systems' pick
**All of §3.** Two small knobs fix the two hour-2 clashes (S5, S6). The quiet stretch (Q1) is fine as long as research holds, which P2 checks. `nest_every_late_s` only goes in if the first-hour "all" is picked.
