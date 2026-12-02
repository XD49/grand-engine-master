# Jump start (Systems, explore)
office-Systems, 2026-12-03. **PROPOSED, explore only.** It is queued work, drafted ahead at the Office Lead's offer.

---

## 1. The problem
- **Locked (coder-integrity-0):** at integrity 0 the engine goes dark. All machines and belts stop (walls and chests don't). The Master mends it by hand-feeding parts and then shipping. "No jump start for now (option c)": a player with no gears can get stuck.
- **How mending works in the build:** parts fed into the hopper mend at the next ship. Each gear mends 0.5, each circuit 2, each lens 6 (`Ore.Mend`). A stage reward can also mend +30%.
- **The trap:** gears come from machines, and machines are stopped while dark. A player with no gears in hand or in chests can't mend, so can't relight, so can't make gears.
- **The same trap shows up again** if "cold = power cut" (heat carry-over A2) is ever picked: belts stopped, no coal reaches the hopper.

## 2. Options
| | **A. Hand crank rite** ★ | B. Scrap mend | C. Emergency kit |
|---|---|---|---|
| What | At the Pulpit, hold F and crank the engine over by hand: tap in time with the firing order 1-3-4-2, twice through | Hand-fed iron ore and iron bars also mend, but weakly | The Master always has a few spare gears, refilled each stage |
| Result | The engine relights at 10% integrity, at base heat (no lift) | Enough ore mends to 10%; then ship | 5 gears = 2.5%; then ship |
| Time | ~15–25 s at the Pulpit, exposed | Minutes of hand-mining | Instant |
| Fits the game | Yes: "the Master learns the rites by hand" (gm-lore); a rev-like skill moment; engine words | A grind; it teaches nothing | Feels like a menu fix; a kit too small to matter, or a free mend |
| Risk | Must not become a way to dodge the cost of 0. It doesn't: being dark already cost you the factory time, and 10% is low | A bot or player can farm it | It can be hoarded |

**Pick A.** It fits the rite theme, it's active and short, and it can't be farmed, because it only works at integrity 0.

## 3. A in numbers (starting knobs)
| Rule | Value | Knob (range, default) |
|---|---|---|
| When it's offered | Only when integrity is 0 (dark). Also when the engine is cold with no fuel in reach, if power-cut cold is ever picked | `jump_at_cold_nofuel` 0/1, 0 |
| The rite | 8 taps: the firing order 1-3-4-2 twice, each tap inside a timing window on the rev gauge | `jump_taps` 4–12, 8; `jump_window` 0.1–0.3, 0.18 (share of the dial) |
| A miss | That cycle restarts (4 taps back), no other cost | n/a |
| Time | ~1.5 s per tap with the crank swing, so 12 s clean, ~20–25 s with misses | `jump_tap_s` 1–2, 1.5 |
| Result | Integrity set to 10%; the engine relights at base heat; machines and belts restart | `jump_integrity` 5–25, 10 |
| After | Mending goes back to normal: feed parts and ship. A **Mend the engine +30%** stage pick still works | n/a |
| Limit | None needed: it only works at 0, and 0 is costly in itself | n/a |
| Raids | Raids keep coming while you crank (Noise rules unchanged). Cranking during a fight is a real risk | n/a |

**Why 10%:** it's enough to run and make gears, but low enough that one more meltdown sends you back to dark. So the lesson ("you pushed too far") stays.

## 4. Feel (for UI, Sound, Art to answer separately)
- UI: one line, "Crank the engine: hold F at the Pulpit", shown only while dark. The tap marks are on the rev gauge, so there's no new screen.
- Sound: each good tap is one cylinder firing in order; a miss is a dull clank. The relight is the first full turn of the engine.
- Art: the Master leans on a crank at the Pulpit; the needle lifts tap by tap.

## 5. Bot check
Force integrity 0 with no parts in 4 runs. **Pass:** the bot relights within 60 s every time, and no run gets stuck dark for over 2 min.
