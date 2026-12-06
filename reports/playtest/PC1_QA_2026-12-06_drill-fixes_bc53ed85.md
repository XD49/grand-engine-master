# PC1 QA - coder2/drill-fixes bc53ed85 (2026-12-06)
Verdict: **PASS** (one thing not testable).
- Compile 0 errors. Tests 76 passed, 0 failed, 1 skipped (casino words, known). Includes SwarmDrawCacheTests. Tutorial PASS (2026-12-06_16-15_tutorial).
- Drill start in the Gym (no teleport by me): Driver AtLever True, gun holstered (Fight.On False), pos (0.94, 3.98, -22.73), facing the engine (dot 1.00).
- Cranking with 40 taps at 150 ms (player speed) caught on the first crank; drill ran 110 s at 26.5% bar, 0 console errors.
- Two more Play sessions in a row (Gym + drill + swarm, 12 s each): 0 errors, 8 gleaners each. The destroyed-Material errors are gone.
- Not tested: re-crank after a second stall. The engine never stalled in 110 s without revs (stalls 0), so no second crank happened. Log: PC1_2026-12-06_drillfixes_bc53ed85.txt
