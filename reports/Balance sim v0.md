# Grand Engine balance sim v0: findings

Phase 0 gate: "the sim shows the ship-or-push choice is never obvious." **Gate not passed yet.** The core works, but one simple rule plays almost perfectly, so the choice would be solved within a few hours of play.

## What the sim found

1. **One rule plays perfectly.** The rule "keep pushing while the meltdown odds are under 50%" scores 100% of optimal play in the base engine, and 93–98% in every variant. A player who learns it never faces a real decision again. This happens because ×2 per cycle is a double-or-nothing bet. With honest odds the answer is always "push below 50%, ship above it".
2. **Close calls are rare.** At the moment of shipping, pushing once more is within 15% of shipping's value in only about 10% of runs. The rest are clear-cut.
3. **Redline ×3 is far too generous.** Under optimal play, Redline triggers in about 73% of runs, so the "rare" bonus becomes the normal payout. Even at ×1.5 it triggers in 64% of runs, because the best moment to ship is exactly when the next cycle would probably melt. Redline needs a different trigger (see below).
4. **Fill pressure works.** The best fill sits in the middle (about 80 fuel, with 60–160 all within 10%), so "how much fuel to load" is a real choice. Heavier pressure moves the sweet spot down, as intended.
5. **Modules change the answer, which is good.** Coolant moves the usual ship point from cycle 3–4 to 4–5. Overclock moves it to 3 and raises meltdowns to about 32%. Different builds really do play differently.
6. **About 20% of runs melt down under optimal play.** That sits in a healthy range: meltdowns are common enough to fear and rare enough not to feel like punishment.

## What to change next (sim v1)

The plan already has the fix: the user's original idea that **ore keeps arriving while the engine runs**. "Wait a little more for more ore" makes it a two-axis choice: more cycles (×2) against more fuel (+value but +heat), timed against arriving belts. Then no single odds threshold is optimal. Sim v1 will add:

- **Ore arrival during overdrive.** Belts keep feeding the engine during the burn, with lumpy arrivals from the paylines.
- **A vent action.** Spend some fuel to drop heat, which adds a third option beyond ship or push.
- **A new Redline trigger.** Pay the bonus only if you ship while the displayed odds are between 35% and 50%, the brave-but-not-greedy band. That rewards nerve without becoming the default.
- **Pass/fail targets.** The best simple rule must score at most 90% of optimal, close calls must reach at least 25%, and Redline must trigger in 5–15% of runs.

Raw tables follow. Source: `tools/balance-sim/sim.js`. Rerun with `node tools/balance-sim/sim.js --runs 200000 --md "reports/Balance sim v0.md"`; the findings above are hand-written and will be overwritten.

---

# Grand Engine balance sim v0

Runs per row: 200,000. Generated 2026-11-28.

"Close call" = share of shipped runs where, at the moment of shipping, pushing once more was within 15% EV of shipping. Higher is better: the choice is not obvious.

## Base engine

| Fuel | Start heat | EV/fuel | Meltdown | Redline | Close calls | Payout/min |
|---|---|---|---|---|---|---|
| 20 | 7 | 19.53 | 20.5% | 63.6% | 10% | 69.8 |
| 40 | 9 | 18.35 | 20.6% | 63.3% | 9% | 96.8 |
| 60 | 11 | 17.44 | 20.1% | 64.2% | 10% | 109.3 |
| 80 | 13 | 16.60 | 19.9% | 63.8% | 10% | 114.8 |
| 120 | 17 | 14.63 | 20.7% | 63.8% | 9% | 113.0 |
| 160 | 21 | 13.19 | 19.6% | 64.4% | 10% | 108.2 |
| 200 | 25 | 11.58 | 19.6% | 63.5% | 10% | 98.6 |
| 260 | 31 | 9.65 | 19.0% | 63.5% | 9% | 85.2 |
| 320 | 37 | 8.12 | 17.8% | 64.4% | 9% | 73.4 |

Best fill ≈ 80 fuel. Fills within 10% of best: 60, 80, 120, 160.

Optimal play at fill 80: meltdown 19.8%, Redline 64.0%, close calls 9%.
Ship cycle spread (cycle:share): 3:39%  4:49%  5:11%

| Player | EV vs optimal | Meltdown |
|---|---|---|
| Optimal | 100% | 19.8% |
| Ship at 2 cycles | 24% | 0.0% |
| Ship at 3 cycles | 56% | 1.9% |
| Ship at 4 cycles | 77% | 37.9% |
| Ship at 5 cycles | 38% | 82.6% |
| Push while meltdown odds < 25% | 89% | 4.4% |
| Push while meltdown odds < 50% | 100% | 17.3% |
| Ship when heat > 70 | 96% | 8.6% |

## Redline ×3 (plan v1 value)

| Fuel | Start heat | EV/fuel | Meltdown | Redline | Close calls | Payout/min |
|---|---|---|---|---|---|---|
| 20 | 7 | 37.06 | 26.1% | 62.0% | 11% | 132.2 |
| 40 | 9 | 35.17 | 26.2% | 62.0% | 10% | 185.2 |
| 60 | 11 | 33.49 | 25.7% | 62.8% | 10% | 209.7 |
| 80 | 13 | 31.87 | 25.5% | 62.5% | 10% | 220.3 |
| 120 | 17 | 27.82 | 26.0% | 62.2% | 10% | 214.7 |
| 160 | 21 | 25.21 | 25.6% | 62.6% | 10% | 206.6 |
| 200 | 25 | 22.33 | 25.6% | 62.2% | 11% | 190.0 |
| 260 | 31 | 18.53 | 24.8% | 62.4% | 10% | 163.6 |
| 320 | 37 | 15.74 | 23.5% | 63.5% | 10% | 142.2 |

Best fill ≈ 80 fuel. Fills within 10% of best: 60, 80, 120, 160.

Optimal play at fill 80: meltdown 25.3%, Redline 62.6%, close calls 10%.
Ship cycle spread (cycle:share): 3:35%  4:51%  5:14%

| Player | EV vs optimal | Meltdown |
|---|---|---|
| Optimal | 100% | 25.3% |
| Ship at 2 cycles | 13% | 0.0% |
| Ship at 3 cycles | 43% | 1.9% |
| Ship at 4 cycles | 74% | 37.9% |
| Ship at 5 cycles | 43% | 82.6% |
| Push while meltdown odds < 25% | 81% | 4.4% |
| Push while meltdown odds < 50% | 98% | 17.3% |
| Ship when heat > 70 | 90% | 8.6% |

## Coolant module (inc ×0.8)

| Fuel | Start heat | EV/fuel | Meltdown | Redline | Close calls | Payout/min |
|---|---|---|---|---|---|---|
| 20 | 7 | 35.43 | 21.5% | 63.0% | 10% | 123.8 |
| 40 | 9 | 33.30 | 21.5% | 63.7% | 10% | 172.7 |
| 60 | 11 | 31.37 | 21.0% | 63.9% | 10% | 194.1 |
| 80 | 13 | 29.58 | 21.3% | 63.5% | 10% | 202.5 |
| 120 | 17 | 25.85 | 21.3% | 63.7% | 10% | 198.1 |
| 160 | 21 | 22.89 | 20.8% | 63.9% | 10% | 186.6 |
| 200 | 25 | 19.80 | 20.4% | 63.9% | 10% | 167.8 |
| 260 | 31 | 16.18 | 19.9% | 64.3% | 9% | 142.3 |
| 320 | 37 | 13.16 | 20.3% | 63.7% | 9% | 118.5 |

Best fill ≈ 80 fuel. Fills within 10% of best: 60, 80, 120, 160.

Optimal play at fill 80: meltdown 21.4%, Redline 63.5%, close calls 10%.
Ship cycle spread (cycle:share): 3:3%  4:47%  5:40%  6:9%

| Player | EV vs optimal | Meltdown |
|---|---|---|
| Optimal | 100% | 21.4% |
| Ship at 2 cycles | 14% | 0.0% |
| Ship at 3 cycles | 28% | 0.0% |
| Ship at 4 cycles | 62% | 6.6% |
| Ship at 5 cycles | 73% | 48.7% |
| Push while meltdown odds < 25% | 89% | 4.4% |
| Push while meltdown odds < 50% | 99% | 18.1% |
| Ship when heat > 70 | 88% | 3.4% |

## Overclock stake (×3, inc ×1.3)

| Fuel | Start heat | EV/fuel | Meltdown | Redline | Close calls | Payout/min |
|---|---|---|---|---|---|---|
| 20 | 7 | 47.76 | 33.3% | 58.2% | 10% | 173.8 |
| 40 | 9 | 44.19 | 33.1% | 58.4% | 11% | 236.2 |
| 60 | 11 | 40.99 | 32.4% | 58.8% | 10% | 259.6 |
| 80 | 13 | 38.04 | 32.2% | 58.9% | 10% | 265.5 |
| 120 | 17 | 32.08 | 31.2% | 60.1% | 9% | 249.4 |
| 160 | 21 | 27.47 | 30.1% | 60.8% | 9% | 226.4 |
| 200 | 25 | 23.26 | 29.7% | 61.2% | 9% | 198.8 |
| 260 | 31 | 17.85 | 30.2% | 60.6% | 8% | 158.0 |
| 320 | 37 | 13.96 | 31.7% | 59.4% | 7% | 126.4 |

Best fill ≈ 80 fuel. Fills within 10% of best: 60, 80, 120.

Optimal play at fill 80: meltdown 32.2%, Redline 59.1%, close calls 10%.
Ship cycle spread (cycle:share): 2:17%  3:59%  4:21%  5:2%

| Player | EV vs optimal | Meltdown |
|---|---|---|
| Optimal | 100% | 32.2% |
| Ship at 2 cycles | 27% | 0.0% |
| Ship at 3 cycles | 68% | 26.7% |
| Ship at 4 cycles | 60% | 77.7% |
| Ship at 5 cycles | 16% | 97.2% |
| Push while meltdown odds < 25% | 72% | 4.0% |
| Push while meltdown odds < 50% | 93% | 17.5% |
| Ship when heat > 70 | 95% | 16.7% |

## Heavy fill pressure (0.3/unit)

| Fuel | Start heat | EV/fuel | Meltdown | Redline | Close calls | Payout/min |
|---|---|---|---|---|---|---|
| 20 | 11 | 17.64 | 19.5% | 64.5% | 9% | 63.3 |
| 40 | 17 | 14.91 | 20.0% | 64.8% | 9% | 79.1 |
| 60 | 23 | 12.38 | 19.5% | 64.1% | 9% | 78.2 |
| 80 | 29 | 10.38 | 19.2% | 63.5% | 10% | 72.5 |
| 120 | 41 | 7.06 | 16.9% | 65.1% | 9% | 55.1 |
| 160 | 53 | 4.60 | 16.7% | 61.9% | 12% | 38.1 |
| 200 | 65 | 3.06 | 10.1% | 66.4% | 8% | 26.3 |
| 260 | 83 | 1.25 | 0.0% | 50.0% | 0% | 11.2 |

Best fill ≈ 40 fuel. Fills within 10% of best: 40, 60, 80.

Optimal play at fill 40: meltdown 20.0%, Redline 64.2%, close calls 9%.
Ship cycle spread (cycle:share): 3:49%  4:43%  5:8%

| Player | EV vs optimal | Meltdown |
|---|---|---|
| Optimal | 100% | 20.0% |
| Ship at 2 cycles | 28% | 0.0% |
| Ship at 3 cycles | 62% | 4.2% |
| Ship at 4 cycles | 74% | 46.2% |
| Ship at 5 cycles | 29% | 87.1% |
| Push while meltdown odds < 25% | 89% | 4.4% |
| Push while meltdown odds < 50% | 100% | 17.9% |
| Ship when heat > 70 | 95% | 7.8% |

## Verdict

- **Base engine**: best fill 80, meltdown 20%, close calls 9%, ships at 3:39%  4:49%  5:11%
- **Redline ×3 (plan v1 value)**: best fill 80, meltdown 25%, close calls 10%, ships at 3:35%  4:51%  5:14%
- **Coolant module (inc ×0.8)**: best fill 80, meltdown 21%, close calls 10%, ships at 3:3%  4:47%  5:40%  6:9%
- **Overclock stake (×3, inc ×1.3)**: best fill 80, meltdown 32%, close calls 10%, ships at 2:17%  3:59%  4:21%  5:2%
- **Heavy fill pressure (0.3/unit)**: best fill 40, meltdown 20%, close calls 9%, ships at 3:49%  4:43%  5:8%
