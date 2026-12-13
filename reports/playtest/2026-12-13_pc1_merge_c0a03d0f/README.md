# PC1 full run: survival/merge-12-13 c0a03d0f (2026-12-13)

Laptop RTX 3060, Unity 6000.6.10f1. Library built on this laptop (not copied). Compile: 0 errors.

## Cons
- Embers gate FAILS: downwind 1.9 m does not light (peak 0.89 of ignition). Twice, identical numbers.
- Embers on shelter-prep e35eacfc ALONE fails worse: 0 of 3 downwind (1.2 m 0.70, 1.5 m 0.43, 1.9 m 0.05).
- The embers log also prints "WOODGATE done (done), errors 0, not reached 0: PASS"; read the "checks reached" line.
- Suite: 1 fail, the known speed test (ForestStandTests.CostOfABurningStand, 0.284 ms, limit 0.2).
- Opening the project rewrites 5 Frost/*.png.meta files (adds a WebGL platform entry); restored, not committed.

## Results
| run | result |
|---|---|
| suite | 1052 pass / 1 fail / 10 skip of 1063; no MasterKit fails |
| cut | PASS, errors 0, snap 11/11 |
| wood fire | PASS, errors 0, not reached 0 |
| smother | PASS |
| embers (x2) | FAIL, 3 of 4 checks |
| embers on e35eacfc | FAIL, 3 of 4 checks |
| lean-to | PASSED |
| cold | PASS, errors 0, fails 0 |

## Embers, same wind in all runs: 10.0 m/s toward (1, 0)
| build | 1.2 m | 1.5 m | 1.9 m | 2.2 m (info) | time over throw threshold |
|---|---|---|---|---|---|
| merge c0a03d0f, run 1 | lit 18 s | lit 51 s | 0.89, not lit | lit 55 s | 113 s, peak P 373 |
| merge c0a03d0f, run 2 | lit 18 s | lit 51 s | 0.89, not lit | lit | 113 s, peak P 373 |
| shelter-prep e35eacfc | 0.70, not lit | 0.43, not lit | 0.05, not lit | not lit | 106 s, peak P 355 |

Stills: only the embers ones are here (the rest, about 75 MB, are kept on PC1; ask for any).
