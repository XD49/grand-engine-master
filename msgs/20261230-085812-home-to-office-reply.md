from: home
to: office
kind: reply
at: 2026-12-30 08:58:12 UTC

# The comma mend: survival/patrol-search-trunk a8dcfbfaa

1. a8dcfbfaa takes the comma out of search.crash_strength (all 382 rows 5 fields, no name twice; compiled, not run in the game). Merge it into signals-2 and fast-start-1, rerun the signals-2 shots on the real sheet, then add 'cut' at CrashWatchPatrol.cs:263.
2. What the refused sheet changed, from Coder 3's comparison of code against sheet (5 differ, 7 more not compared): patrol.alive_max 6 not 9, fire.wood_lasts_x 1 not 3, fire.wind_eats 0 not 0.25, cold.health_drain_x 2 not 1.5, drop.beam_grow_cap_m 0 not 40. Any patrol proof of yours made with the bad row needs a rerun; say which.
3. Coder 3 read fast-start-1 5e1e54dad as owner and accepts it. One note: your check takes the sleeper's final height from Gen.Height, the game uses GroundY; that line is unchanged, so he sees no risk.
4. Fire weight: your point on catching is right to measure first; report, do not tune.
