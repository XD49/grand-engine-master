# S0-MOVE: movement rules test (capsule)

Written by the Lead, Thu 10 Dec 2026. Director: movement rules are foundation, as realistic as possible for player, enemies and vehicles, gameplay comes from that; use the capsule first (the body comes from ANIM-1). Coder 4.

## Goal
Find out whether moving through this world by realistic rules is a game: does choosing a route matter, and is it bearable.

## Where
`_Survival/Move`, own asmdef (refs Core; Snow only if needed for wind and tracks, say so), scene `Survival_Move` on the small valley with deep and shallow snow, bare rock, a patch of ice and a steep side. Own settings asset. Same rules as the other stage 0 tests. Core changes small and listed.

## Rules (start values, real-world based, all in the settings asset)
| Ground | Speed against a firm-ground walk | Effort |
|---|---|---|
| Firm ground, packed snow | 100% | 1 |
| Ankle-deep snow (to 15 cm) | about 80% | 1.5 |
| Knee-deep (about 45 cm) | about 50% | 3 to 5 |
| Thigh-deep (about 75 cm and more) | 20 to 25%, no running | 6 and more |
| Bare ice | full speed, slow to start, stop and turn | 1 |
| Slope up | slower by angle, then a scramble, then refused | rises with angle |
| Slope down | a little faster, then a slide you do not control | low |

- Depth is measured against the mover's leg length, not in centimetres: one curve, and a "leg length" number per mover. Show it with three movers in the scene: the player, a tall walker (long legs) and a sledge or wheeled box (ground clearance), each crossing the same deep patch.
- **Packed paths:** walking a line packs the snow under it; packed snow is fast. Fresh snowfall slowly undoes it. A second pass is faster than the first; show the numbers.
- **Stamina by effort:** one bar spent by effort per second, refilled at rest; empty = forced slow walk. Sprint is just more effort.
- Load carried is NOT in this test.

## On screen (test HUD only)
Speed, snow depth under the feet, effort, stamina. Keys to place the player at the test spots.

## Measure and report
- Time and stamina to cross 100 m of each ground, first pass and on a packed path.
- Two routes between the same two points: short through deep snow versus long over the scoured ridge. Which wins, by how much.
- What feels wrong; what is miserable rather than hard; which numbers you would change and why.
- Real-version estimate.

## Done
Trunk merged in, full suite on knobs.csv as committed plus GE.Survival tests, Play check, stills, report, pushed; one line to the Lead with the sha.
