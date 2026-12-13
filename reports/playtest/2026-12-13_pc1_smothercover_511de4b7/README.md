# PC1 full run: survival/smother-cover 511de4b7 (2026-12-13)

## Differences / cons
- Suite: 434 pass / 1 fail / 9 skip of 444 (home 435 / 0 / 9). The fail is the speed test
  ForestStandTests.CostOfABurningStand, 0.285 ms against 0.2 (laptop speed).
- Embers passes (4 of 4) but its numbers moved since addc3854: 1.2 m lit at 17 s, fire P 341 (was 26 s, 325);
  heat 1.5 m 0.97 (was 0.92), 1.9 m 0.66 (0.63), 2.2 m 0.21 (0.09). 1.5 m is now close to lighting.
- Fire2Play, worth a look although the verdict is 9 of 9: leg 5 "flames out after 30.6 min" (committed baseline
  a36882d2: 60.3 min), and "revived: yes" is logged with flame 0.00 m and 0/15 pieces burning.
  Leg 6 reads "twig dry" at the strike (baseline "twig burning"); both sticks still charred 2/2.

## Results
| run | result |
|---|---|
| compile | 0 errors |
| Fire2Play | VERDICT PASS, reached 9, not reached 0; leg 1 "the twig caught", 6.0 kW / 0.48 m at +10 s |
| Smother | PASS; 18c 0 of 12 smothered; 18b snow still buries (3 s lives, 15 s stays dead) |
| WoodFire, LeanTo, Cold, Dry, Shovel, Snow check | PASS |
| CUT | PASS, 11/11 |
| Embers | PASS, 4 of 4 |
| Play Survival_Fire2 | 0 errors, 0 warnings (play/) |
| project files | none rewritten by Unity |
