# Playtest 2 — graybox v2

Date: 2026-11-29. Tester: creative director, on the laptop build `graybox-v2`. Relayed by Playtester (PC1).

## Verdict

The new systems are in, but the early game broke. Starter veins ran dry before the first belt line was finished, and picking up a belt destroyed the ore on it. Money never came in, so catalysts were never staked. The ramp overdrive was too easy to predict, so the tension from v1 was lost.

## Feedback (creative director's words, condensed)

| # | Feedback | Response | Status |
|---|---|---|---|
| 1 | Rotate should be R. Belts should work like Factorio first. The sorter is very confusing. | R rotates the build cursor, and also the belt under the cursor. Belts now hold several items per tile and compress. A belt fed from its side becomes a corner. The sorter is replaced by a Factorio-style **splitter**: 2 wide, it alternates outputs and has an optional filter. Veins are now **one ore type each**, like Factorio patches, so most lines need no sorting. | Graybox v3 |
| 2 | Overdrive on SPACE only: SPACE starts it and SPACE ships. | SPACE at the engine ignites. While burning, tap SPACE to push and hold SPACE to ship. F and R are no longer used for the burn. | Graybox v3 (card: confirm the scheme) |
| 3 | The ramp is predictable, too easy. I was more on edge before, so go back to the previous mechanic. | The discrete pushes from v1 are back: each push is ×2, with a random heat jump that grows each push. The ramp code is kept behind a switch for later. | Graybox v3 |
| 4 | Don't let veins run out. Small veins should just be too slow for later quotas, so you expand to bigger veins and bigger drills. A vein running dry before the belt was finished was a really bad experience. | Veins are infinite. A vein's size sets its rate: small 2×2 starter veins are slow; big 3×3 veins far out are fast and need the **big drill**. Quotas grow past what the starter veins can supply. | Graybox v3 |
| 5 | Never got to stake catalysts: no money, because the vein ran out. Deleting a belt with ore on it destroyed the ore. | Picking up a belt, splitter, smelter or drill puts its ore into your carry stack, like Factorio. The economy is fixed by the infinite veins. | Graybox v3 |

## Open question

Single-type veins remove most of the luck in the ore itself. Luck now comes from the hidden ceiling, push sizes, vein rates and omens. Should every vein also have a small chance of a rare aurite chunk? That would bring back sorting, but as an occasional bonus rather than a chore. (Board card.)
