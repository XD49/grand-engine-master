# Playtest 1 — graybox v1

Date: 2026-11-29. Tester: creative director (laptop build `graybox-v1`).

## Verdict

The loop works. Progression already gives the dopamine hit. Sound and visuals in the burn read as "very intense". **Fun gate: passed for the core burn.**

## Feedback (creative director's words, condensed)

| # | Feedback | Response | Status |
|---|---|---|---|
| 1 | Progression feels good; the dopamine hit is there. | Keep the pacing as the baseline. | Keep |
| 2 | Belts need a puzzle. Each engine intake accepts only certain ore. A variety bonus for more ore types inside. Some ore must be processed first, and processed ore pays more. That creates "spaghetti" routing. | Intakes become typed. A variety multiplier is added. A smelter makes processed ore. Sorter arms filter by type. This uses the PaylineReader and SorterArm already on the art list. | Graybox v2 |
| 3 | Buy belts per unit and lay them yourself, like Factorio. More money means more growth. | Belts are bought as tiles. The engineer places tiles on the 1 m grid within reach, by mouse and drag, with rotation. | Graybox v2 |
| 4 | Overflow and spill collection is not fun: too many chores. When full, the line should halt, like Factorio. | Drop spills. A full engine backs up the belts and the drills stop. A halted factory is the cost of waiting. | Graybox v2 (reverses the 29 Nov spill decision) |
| 5 | Expand to farther land, bigger drills, trains to the main engine. The Grand Engine is a huge relic left by an old civilisation, restored step by step, starting with plain ore. | The relic engine is the meta-progression spine. Outposts and trains form the mid-game. | Plan doc; later |
| 6 | Overdrive as a toggle. SPACE engages and heat climbs on its own. The multiplier ticks up ×2, ×3, ×4, ×8, ×16. Ship by ear and eye, like a time attack. | Try it in v2. Once engaged it can't be paused (otherwise waiting is free). Each run needs randomness in the ramp, or the right moment becomes a fixed timing. Sim v2 checks this. | Graybox v2 + sim v2 |
| 7 | Needs another urgency; right now you can just stand and overdrive. Something like Factorio enemies. | Options are on the board (quota, heat attracts threats, contracts, storms). | Board card |
| 8 | What is the end goal? Brainstorm. | Options are on the board. | Board card |

## Notes for sim v2

- Continuous ramp: heat rate per second rises over time, with a hidden ceiling of N(mean, 10). Surges add variance. The multiplier steps at heat thresholds or time thresholds.
- Check that no fixed "ship at t seconds" rule gets more than 90% of skilled play (same gate as v1).
- Halting instead of spilling: capacity sets how long the factory can run before it must burn.
- Variety multiplier and processed-ore value: tune so a mixed and processed fill beats a raw single-ore fill by enough to justify the routing work.
