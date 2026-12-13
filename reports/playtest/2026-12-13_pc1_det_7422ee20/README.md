# PC1 full run: survival/gate-determinism 7422ee20 (2026-12-13)

## Differences from home
- Suite: 1052 pass / 1 fail / 10 skip of 1063 (home 1053/1063, 0 failed). The fail is the speed test
  ForestStandTests.CostOfABurningStand, 0.274 ms against a 0.2 limit (laptop speed).
- Embers: no difference. All 3 runs match home.
- Gates cut / wood fire / smother / lean-to / cold: all PASS, same as home.
- Unity rewrote the 5 Resources/Frost/*.png.meta files again: frost_meta.patch (apply from the repo root).

## Embers, 3 identical runs (wind 10.0 m/s toward (1, 0))
| branch | result |
|---|---|
| down 1.2 m | lit at 22 s, fire P 333 |
| down 1.5 m | not lit, 0.93 of ignition |
| down 1.9 m | not lit, 0.66 of ignition |
| info 2.2 m | not lit, 0.19 |
Fire: highest P 373, over the threshold 113 s of 300. "1 of 3", checks 3 of 4, FAIL (expected).
The WOODGATE done line now says FAIL.

Only the embers stills are here; the other stills are kept on PC1.
