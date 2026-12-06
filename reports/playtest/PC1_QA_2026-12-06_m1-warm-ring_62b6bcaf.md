# PC1 QA - coder1/m1-warm-ring 62b6bcaf re-test (2026-12-06)
Verdict: **bot/cold proof PASS, tests 1 FAIL.**
- Compile 0 errors. Tutorial PASS (16-21).
- Tests: 79 passed, 1 failed, 1 skipped. WarmRing_FreezesPastTheEdge_Thaws now passes. **WarmRing_NoDeadSave still fails at SmelterTests.cs:347**: a reachable spot is found now, but `Put` by hand (8 coal, Via.Hand, into e.Dock) returns not-Ok while Power.Frozen. If that Put is meant to work in a full freeze, this is a game bug, not a test-world bug.
- Cold proof (bot_cold_at_min=6 bot_cold_dry=1 bot_cold_hold_s=5 ring_fall_s=60), log 2026-12-06_16-22_bot20_*:
  - fire out 6.0 min (gt 360); ring_zero gt 420; jump start caught gt 464 (44 taps, 15 s, at the lever True).
  - **Engine at zero 44 s; whole cold 104 s (1.7 min)**, thaw back to 50 m at gt 503. Before the fix: ~10 min.
  - No "placed on the deck" line in the log, no stuck-walk teleport; the catch came without it.
  - 1 cold_hurt, 0 downs. Raid at 12.0 HELD (13/13 killed, 0 ore lost, downs 0). Shipped 6190/2000, research 2/21, labs 1.
