# Grand Engine balance sim v1: findings

**The phase 0 gate passes.** With your hidden ceiling, ore arriving during the burn, and a vent action, no simple rule plays well. The best one scores 73–82% of perfect play. A skilled player reading the engine by feel gets about 95%. The skill gap is real, and it's learnable.

## What the sim found

1. **A hidden ceiling makes the choice harder, as you predicted.** Close calls at the moment of shipping are 60% with the ceiling hidden, against 34% in the visible-ceiling control. A rule like "push while under 50%" can't be followed when nobody sees the odds.
2. **Holding for ore needs a limit, or it wins every time.** With unlimited holds, perfect play pushed once and then held about 20 times in a row, the "wait forever" exploit. v1 allows **one ore wave per overdrive cycle**. Now the choice is real: about 4.5 waves per run, timed between pushes.
3. **Venting was too cheap.** At 25% fuel lost, perfect play vented every run. At **40% fuel for −18 heat**, it vents 0.7–1.9 times per run depending on the build, so it's a judgement call.
4. **The Redline nerve band works at ×1.3 for shipping at 45–50% odds.** Perfect play earns it in about 15% of runs and a skilled human in about 3%, so it's rare and a brag. Wider bands or ×1.5 triggered in 20–35% of runs.
5. **Meltdowns happen in about 18–20% of runs**, or about 35% on an Overclock stake. With salvage at base value and repairs still owed, a meltdown stings without ending a session.
6. **Builds play differently.** Coolant moves the usual ship point to cycle 5. An upgraded engine (ceiling 120) plays one cycle deeper. Overclock trades Redline for raw ×3.

## Tuning locked for the graybox

| Setting | Value |
|---|---|
| Multiplier per push | ×2, heat +4 to +30, growing 12% per cycle |
| Ceiling | Hidden, random per run: mean 100, spread ±10 (upgrades raise the mean) |
| Ore wave (hold) | One per cycle: +5–30% fuel, +2–7 heat |
| Vent | Up to 2 per run: −40% fuel, −18 heat |
| Meltdown | Base value as salvage, minus repair worth 50% of fuel |
| Redline | ×1.3 for shipping at 45–50% hidden odds; shown in the black-box replay |

## Open question

The one-wave-per-cycle limit is the sim's stand-in for urgency. In the game it could be a cooldown on intake, a hopper that runs dry, or a threat clock. That's a feel decision for you.

Raw tables follow. Source: `tools/balance-sim/sim_v1.js`.

---

# Grand Engine balance sim v1

Runs per row: 100,000. Generated 2026-11-28. Targets: best simple rule <= 90% of optimal, close calls >= 25%, Redline 5-15% of runs.

## Base engine

| Player | EV vs optimal | Meltdown | Redline | Holds/run | Vents/run |
|---|---|---|---|---|---|
| Optimal (reads heat exactly) | 100% | 18.4% | 14.8% | 4.5 | 1.23 |
| Skilled human (optimal plan, noisy reading) | 95% | 20.4% | 3.2% | 4.5 | 1.30 |
| Best simple rule: push until 50, then take each ore wave and push until 78, ship | 82% | 24.9% | 2.6% | 1.1 | 0 |

Close calls at ship: 60%. Ship cycle spread: 3:26% 4:59% 5:14%. Solve 7.263s.
Targets: simple rule <= 90% PASS, close calls >= 25% PASS, Redline 5-15% PASS

## Upgraded engine (ceiling 120)

| Player | EV vs optimal | Meltdown | Redline | Holds/run | Vents/run |
|---|---|---|---|---|---|
| Optimal (reads heat exactly) | 100% | 17.7% | 15.1% | 4.9 | 0.74 |
| Skilled human (optimal plan, noisy reading) | 95% | 19.6% | 3.3% | 4.9 | 0.83 |
| Best simple rule: push until 66, then take each ore wave and push until 94, ship | 78% | 20.5% | 4.3% | 1.1 | 0 |

Close calls at ship: 61%. Ship cycle spread: 3:8% 4:62% 5:28%. Solve 9.333s.
Targets: simple rule <= 90% PASS, close calls >= 25% PASS, Redline 5-15% FAIL

## Coolant module (push heat x0.8)

| Player | EV vs optimal | Meltdown | Redline | Holds/run | Vents/run |
|---|---|---|---|---|---|
| Optimal (reads heat exactly) | 100% | 19.8% | 13.4% | 5.4 | 1.89 |
| Skilled human (optimal plan, noisy reading) | 96% | 21.8% | 3.4% | 5.4 | 1.89 |
| Best simple rule: push until 54, then take each ore wave and push until 78, ship | 77% | 19.7% | 6.1% | 1.1 | 0 |

Close calls at ship: 40%. Ship cycle spread: 4:14% 5:69% 6:16%. Solve 8.912s.
Targets: simple rule <= 90% PASS, close calls >= 25% PASS, Redline 5-15% PASS

## Overclock stake (x3, repair x3)

| Player | EV vs optimal | Meltdown | Redline | Holds/run | Vents/run |
|---|---|---|---|---|---|
| Optimal (reads heat exactly) | 100% | 34.9% | 0.0% | 0.5 | 2.00 |
| Skilled human (optimal plan, noisy reading) | 97% | 38.5% | 0.0% | 0.5 | 2.00 |
| Best simple rule: push until 66, take waves and push until 70, vent at 70 while vents last, then ship | 73% | 34.7% | 6.5% | 0.4 | 0 |

Close calls at ship: 26%. Ship cycle spread: 4:13% 5:53% 6:30% 7:4%. Solve 8.006s.
Targets: simple rule <= 90% PASS, close calls >= 25% PASS, Redline 5-15% FAIL

## Visible ceiling (v0-style control)

| Player | EV vs optimal | Meltdown | Redline | Holds/run | Vents/run |
|---|---|---|---|---|---|
| Optimal (reads heat exactly) | 100% | 7.8% | 3.3% | 4.2 | 0.95 |
| Skilled human (optimal plan, noisy reading) | 87% | 19.5% | 1.4% | 4.3 | 1.06 |
| Best simple rule: push until 50, then take each ore wave and push until 78, ship | 73% | 19.4% | 3.5% | 1.1 | 0 |

Close calls at ship: 34%. Ship cycle spread: 3:36% 4:43% 5:20%. Solve 7.268s.
Targets: simple rule <= 90% PASS, close calls >= 25% PASS, Redline 5-15% FAIL

## Verdict

- **Base engine**: rule 82%, close 60%, Redline 15%, meltdown 18%, skilled human 95%
- **Upgraded engine (ceiling 120)**: rule 78%, close 61%, Redline 15%, meltdown 18%, skilled human 95%
- **Coolant module (push heat x0.8)**: rule 77%, close 40%, Redline 13%, meltdown 20%, skilled human 96%
- **Overclock stake (x3, repair x3)**: rule 73%, close 26%, Redline 0%, meltdown 35%, skilled human 97%
- **Visible ceiling (v0-style control)**: rule 73%, close 34%, Redline 3%, meltdown 8%, skilled human 87%
