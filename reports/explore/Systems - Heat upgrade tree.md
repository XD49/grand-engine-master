# Heat upgrade tree (Systems, explore)
office-Systems, 2026-12-03, night sprint. **PROPOSED, explore only.** It builds on the heat carry-over draft, Option A: after a ship, heat fades to base (half-life 15 s), cooling starts at 190 s, the engine goes cold ~20 s later, and a re-ignite starts from 0.6 of the heat above base. Director point 7: *"later upgrades make the engine run more at standard heat… after a rev, the heat falls back faster to normal, so you can ignite again sooner."*

Costs use the same parts as the build's tech tree (`techs.csv`: gears, iron bars, copper bars, circuits, embers, research time), plus **fuel** (coal; crude later) because these are engine upgrades. Engine words only, never casino words.

---

## 1. The four branches
| Branch | What it's for | Who wants it |
|---|---|---|
| **Settle** | Heat falls back to base faster, so you can re-ignite sooner and safer | The player who ships often |
| **Banked fire** | Longer steady running before the engine goes cold | The builder who goes out to build or fight between ships |
| **Guards** | Lower the overheat risk of a hot re-ignite | The player who chains revs |
| **Hot pay** | More from a hot engine | The risk-taker |

## 2. The tree
Unlocks after **Automation** (tier 1). Each branch's second node needs its first.

| Node | Branch | Effect (knob: today → after) | Cost | Research |
|---|---|---|---|---|
| **Heat sink I** | Settle | `heat_half_life_s` 15 → 11 | Gear 4 · Iron bar 30 · Copper bar 15 · Coal 20 | 90 s |
| **Heat sink II** | Settle | 11 → 8; the pistons settle to the standard cycle visibly faster | Gear 15 · Iron bar 40 · Copper bar 25 · Coal 40 · Embers 1 | 180 s |
| **Banked fire I** | Banked fire | `cool_start_s` 190 → 250 | Gear 4 · Iron bar 30 · Coal 30 | 90 s |
| **Banked fire II** | Banked fire | 250 → 310, and `cool_fade_s` 20 → 40 (a longer warning) | Gear 15 · Iron bar 40 · Copper bar 25 · Coal 50 · Embers 1 | 180 s |
| **Steady cycle** | Guards | `carry_frac` 0.6 → 0.4: a hot re-ignite starts further from the red | Gear 6 · Iron bar 40 · Copper bar 20 | 120 s |
| **Relief valve** | Guards | Once per stage, a meltdown becomes a **near-melt**: heat drops to base, no 25 s blackout, no meltdown penalty | Gear 30 · Iron bar 60 · Circuit 6 · Coal 40 · Embers 4 | 300 s |
| **Hot hands** | Hot pay | While heat is in the top part of Hot (≥ 70), hand-mining and hand-feeding are 15% faster | Gear 6 · Iron bar 40 · Copper bar 20 · Coal 20 | 120 s |
| **Better picks** | Hot pay | Luck banked per ship ×1.5 (`luck_per_heat` 0.01 → 0.015): better stage picks come more often | Gear 30 · Iron bar 60 · Circuit 6 · Crude 10 · Embers 4 | 300 s |
| **Cold start** (later, ties to the jump start) | Banked fire | A cold engine relights from 1 hand-fed coal, and the cold factory runs at 0.7 instead of 0.5 | Circuit 8 · Gear 30 · Coal 60 · Embers 6 | 300 s |

**Costs are pitched against the build's tree:** the first nodes cost like the tier 1 "Better belts" group, the second nodes like refining I, and the guard and luck tops like tolerance I. The coal in each cost is the engine's own fuel, and it's a small sink that makes these feel like engine work.

## 3. The trade-offs (why it isn't just "buy everything")
- **Heat sink shrinks the total after-ship lift.** A shorter half-life means a shorter tail. With Heat sink II you get about half today's total lift per ship, but you can ship again sooner without the red start. It suits the frequent shipper and hurts the slow one.
- **Banked fire** has no economy cost; it removes nagging only. That's why it's cheap.
- **Relief valve** saves you one meltdown a stage. It's strong, so it sits behind circuits and embers.
- **Better picks** compounds over a run, so it's priced at the top.

## 4. Knobs (ranges for the slider, defaults = no upgrade)
| Knob | Range | Default | After full branch |
|---|---|---|---|
| `heat_half_life_s` | 6–30 s | 15 | 8 |
| `cool_start_s` | 90–360 s | 190 | 310 |
| `cool_fade_s` | 10–60 s | 20 | 40 |
| `carry_frac` | 0–0.8 | 0.6 | 0.4 |
| `relief_valve_per_stage` | 0–2 | 0 | 1 |
| `hot_hands_mult` | 1–1.3 | 1 | 1.15 |
| `hot_hands_at` | 50–90 | 70 | n/a |
| `luck_per_heat` | 0.005–0.03 | 0.01 | 0.015 |
| `cold_power` | 0.3–1 | 0.5 | 0.7 |

## 5. Open points
- **Where it lives:** in the research tree (techs.csv), or in the engine tree (G, engine points). My pick is the research tree, because it's paid in parts and fuel like other factory upgrades.
- **Names:** "Heat sink", "Banked fire", "Relief valve", "Steady cycle" are real engine words. GM to confirm or rename (ch 6 rule R1).
- **The jump start** (queued, not started) would most naturally be the Cold start node, or come before it.
- **Bot checks:** bars per hour with each branch maxed vs none; meltdowns per hour with Guards vs none. Pass: no single branch adds more than +10% bars per hour.
