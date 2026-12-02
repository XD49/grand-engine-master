# Heat carry-over (Systems: numbers and curves)
office-Systems, 2026-12-03. For the director's playtest 2 brief (`reports/_brief - heat carry-over (from night).md`). **Explore only, nothing locked.** This is the Systems answer alone; other departments answer separately.

---

## 0. Short answer
- **It works.** It fixes the two things that felt wrong: the pistons dropping dead at the end of a rev, and every rev starting from cold. Most of the parts already exist in the build as separate timers: the after-ship lift (40 s), "keep it hot" (ignite within 10–20 s for +6% bars), and going cold (40 s idle = half speed). The idea folds them into **one number the player can see: engine heat.**
- **Recommendation: Option A, one heat curve.** After a ship, heat fades smoothly to a base level. The factory lift and the luck follow it, then after a long quiet the engine goes cold. Re-igniting picks up the heat you have, which brings the overheat risk on its own, with no extra rule.
- **The main risk:** "cold = power cut" can trap a player whose belts are stopped and who has no coal in hand. That is the same trap as integrity 0, so it ties to the queued jump-start work. Section 5 has a guard.

## 1. What the build does today (the parts we would merge)
| Today | Rule | Where |
|---|---|---|
| Rev heat | Starts at 5 (idle); each push adds 4–30 (growing); red band = ceiling mean 100 ± 20 (80–120); meltdown at a hidden limit inside the band; **reset to 5 at the ship** | `EngineCore.cs` Heat, `GameState.cs` |
| After-ship lift | Factory speed × the gear multiplier (1 + 0.25 per gear step), fading **linearly** to ×1 over 40 s. Speed only (Locked coder-heat-edge-ship) | `Power.OnShip`, `Power.Level` |
| Keep it hot | Ignite within `cool_grace` (20 s tier 0, 10 s later) after the last batch ends: each chained batch +6% bars (`HotStep`) | `EngineCore.cs` warm / HotLevel |
| Going cold | 40 s after the last batch with no ignition: machines at **half speed** | `EngineCore.ColdAfter`, `ColdPower` |
| Stage rewards | At each stage end, pick 1 of 3 from a flat pool (capacity, charges, belts, drill, mend +30%…) | `Shift.cs` RewardPool |

So the pistons slow down sharply because heat snaps from the red to 5 at the ship, while the factory lift is on its own timer. The player sees two different "heats".

## 2. Option A: one heat curve (recommended)
**Engine heat H** is the one number. The needle shows it at all times, also after the ship.

### Phases
| Phase | When | Pistons | Factory | Luck |
|---|---|---|---|---|
| **Revving** | During a rev, as today | Speed follows the needle (Coder 1's feel fix) | As today | n/a |
| **Hot** | From the ship until H is near base | Fast, speed set by H | Speed lift that follows H (Locked: speed only) | Banked at the ship (see below) |
| **Base** | H at base (30) | Steady standard cycle | ×1, no bonus | none |
| **Cooling** | From `cool_start_s` (130 s after the ship), with no ignition | Slowing | ×1 | none |
| **Cold** | H reaches 0 | **Stopped** | See section 5: half speed (pick A1) or cut (A2) | none |

### The curve (starting knobs)
- After the ship: **H(t) = base + (H_ship − base) × 0.5^(t / half_life)**, with base 30 and `heat_half_life_s` 15.
- **Factory lift:** lift(t) = 1 + (gear multiplier − 1) × (H(t) − base) / (H_ship − base). It is today's lift with a smooth exponential instead of a straight line. With a 15 s half-life, the **total bonus is about the same as today's 40 s linear lift** (0.6 × 21.6 lift-seconds vs 0.6 × 20 today, at ×1.6), so the economy doesn't move. It just feels better: a big kick, then a long visible tail.
- **Base hold:** with no ignition, cooling starts `cool_start_s` 130 s after the ship (about 70 s of steady base running), then H falls to 0 over `cool_fade_s` 20 s. Cold comes **about 2.5 min after a ship**, not 40 s after the last batch.

Example: a ship at H 100 with gear ×1.6.

```
H    100 |*
         | *
      80 |  *                       red band starts at 80
         |   *
      60 |     *
         |       *
      40 |          * *
  base30 |                * * * * * * * * * * * * * * *  (base, until 130 s)
         |                                               *
      10 |                                                 *
   cold 0+----+----+----+----+----+----+----+----+----+----*---> s
          0   15   30   45   60   75   90  105  120  135  150
lift  x1.60 x1.30 x1.15 x1.08 x1.04 x1.02  x1.00 ...
```

| t (s) | 0 | 15 | 30 | 45 | 60 | 90 | 130–150 | 150 |
|---|---|---|---|---|---|---|---|---|
| H | 100 | 65 | 47.5 | 38.8 | 34.4 | 31.1 | 30 → 0 | 0 = cold |
| Lift (×1.6 gear) | ×1.60 | ×1.30 | ×1.15 | ×1.08 | ×1.04 | ×1.01 | ×1.00 | n/a |
| Phase | Hot | Hot | Hot | Hot | ~Base | Base | Cooling | Cold |

### Re-igniting: the risk comes for free
- A new rev **starts at the heat you have**, scaled: start heat = base + `carry_frac` 0.6 × (H − base). Re-ignite at once after a hot ship (H 100) and you start at 72, just under the 80 red band. **The first push takes you into the red.** The red pays double but meltdowns live there, so that is the overheat risk the director asked for, made from existing rules.
- Re-ignite later and you start lower. At base you start at 30 (today 5), so every rev is a little quicker to the payoff than today, not slower.
- **Keep it hot** becomes "ignite while still Hot": the +6% bars per chained batch stays, keyed to H above base instead of a separate 10–20 s timer.
- A guard so it is never unfair: start heat never above `RedStart − 8` (never start in the red).

### Luck (stage rewards) follows heat, but banked
- Reading heat **at the stage end** would let the player rev just before it ends to farm luck. So **bank it at each ship** instead: luck += (H_ship − base) / 100, about 0.5–0.9 for a ship in the red.
- At the stage end, each 1.0 of banked luck turns one of the 3 offered rewards into a **better one** (a bigger pack of the same reward: belts 20 → 40, mend +30% → +50%). Luck resets each stage.
- This needs a "better" tier in the reward pool (new, small). These are engine words only: "a better pick", never casino words like odds or jackpot on screen.

### Upgrades that settle heat faster (director point 7)
| Upgrade (tech tree, later) | Changes | Effect |
|---|---|---|
| Heat sink I / II | `heat_half_life_s` 15 → 11 → 8 | Back to base sooner, so you can re-ignite without the red start sooner. The total lift shrinks a bit, which is the trade |
| Steady cycle | `carry_frac` 0.6 → 0.4 | Re-igniting hot is safer (start further below the red) |
| Banked fire | `cool_start_s` 130 → 190 | Longer before going cold: suits a player who builds a lot between ships |

## 3. Option B: four fixed steps (simpler to read)
Same idea, in steps instead of a curve. **Hot** (0–20 s after a ship): lift = full gear multiplier. **Warm** (20–40 s): half the lift. **Base** (40–130 s): ×1. **Cold** after that.
- Re-igniting while Hot starts the rev at 72, while Warm at 50, and at base at 30.
- **Good:** easy to show (four lamp states) and easy for Sound (four beds).
- **Bad:** the lift drops in steps, so the pistons and the factory jump at each step. That is a smaller version of the drop the director disliked.

**Pick A.** The smooth fade is exactly the fix for "the pistons suddenly slow down". UI can still show A as bands on the needle (hot / base / cold zones) without the logic being stepped.

## 4. Check against Locked
| Locked | Fit |
|---|---|
| **Heat bands** (lever box red zone from RedStart; needle = heat) | Fits and gets better: the needle now means one heat all the time. The red zone stays where it is. |
| **Power Stroke** (charged by ships; every call-down is revved, sys-revshift) | No change to charge. A call-down rev also starts from carried heat, so calling one right after a hot ship is riskier. That is consistent with "every call-down is revved". |
| **Stage rewards** | Today a flat pick of 3. Luck adds a "better pick" by banked heat (needs a small new tier). PROPOSED. |
| **After-ship lift is speed only** (coder-heat-edge-ship) | Kept: the lift stays factory speed only, with a different fade shape and about the same total. |
| **The warm edge never shrinks / a ship doesn't grow it** | Kept: heat carry-over never touches the build area. Going cold may show the drawn frost creeping in (look only, like the meltdown blackout), but what you can build and where power reaches never move. |
| **Integrity 0 = dark** | Dark overrides heat: at integrity 0, H drops to 0 and the engine is dark whatever its heat. After the mend + ship, it relights from 0 like a cold start. |
| **Meltdown (25 s blackout)** | Unchanged. After a meltdown H drops to 0. |
| **Cold** (today: half speed after 40 s) | Moves later (about 2.5 min) and becomes a phase of the curve. What cold does is section 5. |

## 5. Going cold: what it does (sub-pick)
| | A1: cold = half speed (as today, just later) ★ | A2: cold = power cut (director's idea) |
|---|---|---|
| Pistons | Stop | Stop |
| Factory | Half speed | Machines and belts stop (like the dark state); walls and chests unaffected |
| Risk | None new | **Soft lock:** belts stopped means no coal reaches the hopper. A player with no coal in hand can't relight. Same trap as integrity 0 (no jump start yet) |
| Feel | A mild nudge | A strong "the god went cold" moment, very on theme |

**Pick A1 now; A2 once the jump start exists.** If the director wants A2 now, add a guard: a cold engine can always be relit by hand-feeding any coal or ore into the hopper, and the drills next to the engine keep a trickle (`cold_trickle` 0.2) so coal can always be had.

## 6. New knobs (if built)
`heat_base` 30 · `heat_half_life_s` 15 · `cool_start_s` 130 · `cool_fade_s` 20 · `carry_frac` 0.6 · `carry_red_margin` 8 · `luck_per_heat` 0.01 · `cold_mode` (1 = half speed, 2 = power cut) · `cold_trickle` 0.2. They replace `ColdAfter`, `cool_grace_s` / `cool_grace_t1_s` and the 40 s `SurgeTime` line.

## 7. Bot checks (home, after Coder 1 builds it)
- **Same economy:** bars per hour within ±5% of today with the same bot. The half-life is the dial.
- **Overheat:** count meltdowns on re-ignitions within 20 s of a ship vs later. The risk should be real but not a trap: meltdown share on fast re-ignitions 2–3× the normal rate, not 10×.
- **Cold:** how often a bot goes cold, and (A2) whether any run gets stuck unable to relight. Zero stuck runs is the pass.
