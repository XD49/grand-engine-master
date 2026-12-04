# Third-hour pacing sheet, minutes 120–180 (Systems, explore)
office-Systems, 2026-12-03. **PROPOSED; §4 DECIDED: the director picked GROW on of-sys-third-hour (2026-12-03 20:16).** Same method as the first- and second-hour sheets. It uses only decided cards plus what's in the build today (`Fight.cs`, `Nest.cs`, `Shift.cs`, `techs.csv`, `tiers.csv`, `knobs.csv`). The second-hour fixes (S-all) are not assumed.

**Rules:**
- **Dead spot:** over 3 min with nothing new.
- **Spike:** two new threats at once.
- **Quiet stretch:** no new threat type while other things are still new.
- New for hour 3: **runs dry** means a system that has nothing left to give.

---

## 0. What's left at minute 120
| System | State at ~120 | Source |
|---|---|---|
| Research | **Done.** Columns 3–5 finish ~110–120. `techs.csv` has nothing past column 5 (26 techs in all) | techs.csv |
| Heat upgrades ("four") | **All bought** by ~100 (they need circuits, which are plentiful by then) | heat upgrade tree |
| Enemy ladder (B) | **Done.** Siphon, Glowplug, Knocker, Seizer are all met by ~55 | raider ladder B |
| Nests | **Nest 5 repeats.** Every ~18 min (15 min timer + ~3 min assault): ~125, ~143, ~161, ~179 | nest raids, `Nest.cs:171` |
| Tiers | **Stuck at tier 2.** Only tier 1 complete earns a pry bar (`Fight.cs:573`, `Tier1Done`). Nothing earns a second one, so side 3 never opens and tier 3 (`sides:3`) can't be reached | `Fight.cs:565–576` |
| Raid surge | Capped at ×1.5 since ~60 | `Director.cs:24` |
| Raid size | Grows only with haul (`haul^0.33`), so slowly | knobs |
| Shipping stages | Still running: each stage wants more (`quota` growth), the warm ground grows per stage, a gift pick at each stage end | `Shift.cs` |
| "Steel" | Tier 2 is called "Steel and the east", but there's no steel ore or part (`OreType` has none) | `GameState.cs:230` |

## 1. Minute by minute (Automation at ~25)
| Min | What's new | Threat | Notes |
|---|---|---|---|
| 110–120 | Last research (column 5: charge forge, tolerance 3) | — | The last new building recipe in the game today |
| ~125 | Nest 6 = nest 5 again (Seizer 300 hp) | repeat | Same setup the player beat 20 min ago |
| 128–143 | Stage gifts; building out the east side | — | ⚠ **dead spot** for threats, research and buildings |
| ~143 | Nest 7 = nest 5 | repeat | |
| 146–161 | Same | — | ⚠ **dead spot** |
| ~161 | Nest 8 = nest 5 | repeat | |
| 164–179 | Same | — | ⚠ **dead spot** |
| ~179 | Nest 9 = nest 5 | repeat | |
| any | Jump start / cold | — | Rare: a mature base holds out, and heat is easy to keep up |

**Slow case (Automation at 36):** add ~11 min. Research ends ~130, and the loop is the same from there.

**With first-hour "all" and no `nest_every_late_s`:** nest 5 repeats from ~94, so the loop starts in hour 2.

## 2. Flags
| # | Kind | When | What | Fix |
|---|---|---|---|---|
| **R1** | Runs dry (build gap) | from ~110 | **No second pry bar.** The Locked rule is "one pry bar per tier complete", but code only gives one for tier 1. Tier 3 can never come | Coder: tier 2 complete (columns 3–5 researched) earns a pry bar, the same as tier 1. Follows the Locked rule, so no pick is needed |
| **R2** | Runs dry (content) | from ~120 | **Research is done**, and tier 3 "The new resource" has no resource, recipes or columns yet. If R1 is fixed, side 3 opens at ~125 (the tiers.csv target is 210) into an empty tier | **A content plan is needed** (Systems + GM): research columns 6+ and the tier 3 resource. Not a knob. Until then, hold R1's pry bar behind a gate (§3) so tier 3 doesn't open empty |
| **R3** | Runs dry (threat) | ~125+ | **The nest 5 loop.** Every 18 min, the same nest, 300 hp Seizer, the same guards. Nothing grows: the surge is capped and raids grow only with haul | **Needs a pick:** card of-sys-third-hour (§4) |
| D2 | Dead spot | 128–180 | No new research, building, upgrade or threat type. Only stage gifts and nest repeats | R2 + R3 together. Stage gifts alone are too thin |
| — | Note | — | "Steel" is a name with nothing behind it | Part of R2's content plan (GM: tier 2's name vs what's built) |
| — | Note | — | Heat and jump start go quiet: a mature base rarely goes dark or cold | Fine. Their job is the first two hours |

## 3. Knob changes (proposed)
| Knob | Default (today) | Proposed | Why |
|---|---|---|---|
| `tier2_cols` (new, Coder) | — | **5** | R1: tier 2 complete = columns 3–5 researched, earns a pry bar (like `Tier1Cols` 2) |
| `tier2_pry_min` (new) | — | **0** for now; **195** until tier 3 content exists | R2: the tier 2 pry bar can't be used before this minute, so side 3 doesn't open into an empty tier (195 lands tier 3 near its 210 target) |
| Nest repeat knobs | — | per the card pick (§4) | R3 |

## 4. The pick: what happens after nest 5 (card of-sys-third-hour) — DECIDED: GROW
All three use only decided enemies and nests. Numbers continue the nest 1–5 steps (+15 nest hp, +50 Seizer hp, +0.05 raid mult per nest).

| Option | What happens from nest 6 on | Knobs |
|---|---|---|
| **Grow** ★ | Each repeat is a step harder: +15 nest hp, +50 Seizer hp, +0.05 raid mult (capped at ×1.6), and one more guard, alternating Glowplug and Knocker (capped at 4 Knockers + 5 Glowplugs). Nest 9 ≈ Seizer 500 hp | `nest_repeat_hp_step` 15, `nest_repeat_seizer_step` 50, `nest_repeat_mult_step` 0.05, `nest_repeat_mult_max` 1.6, `nest_repeat_guard_max` 9 |
| **Calm** | After nest 5, nests stop until tier 3 opens. Hour 3 becomes a building hour: raids only (still Knockers in every raid) | `nest_pause_after` 5 (until tier 3) |
| **Pair** | From nest 6, two nests stand at once on different sides (tier 2 has two open sides). Each is nest 5. Double the heat strays and raid sources | `nest_pair_from` 6 |

**Systems' pick: Grow.** It keeps a reason to fight every 18 min with no new art, and the step size is the one the player already knows. Calm makes D2 worse unless R2's content lands. Pair doubles strays and can pin `max_alive` 30 near both nests.

**Guard for every option:** Grow can push the field to `max_alive` 30. Bot P3 checks it.

## 5. Bot check (PC1, home)
**P3:** 180 min, seeds 0–3. Builds: today; Grow; Calm; Pair. Add the R1 fix (with `tier2_pry_min` 195) where the build has it. Log as P2, plus:
- each stage end, its gift and minute;
- each nest's number, hp and Seizer fight length;
- tier 2 complete and pry bar minutes;
- seconds at `max_alive`;
- bars per hour in each hour.

**Pass:**
- no 8+ min stretch without a new research, upgrade, building, threat step or stage gift;
- Grow: Seizer fight length rises with each nest but stays under 180 s; ≤ 1 down per nest fight;
- < 60 s per raid at `max_alive` outside a nest assault;
- bars per hour in hour 3 ≥ hour 2 (the base keeps growing).
