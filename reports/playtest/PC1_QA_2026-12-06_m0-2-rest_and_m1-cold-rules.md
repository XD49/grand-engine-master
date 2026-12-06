# PC1 QA, 2026-12-06: m0-2-rest 6a40a53c and m1-cold-rules e1632487

## (1) coder1/m0-2-rest 6a40a53c: PASS
- Compile 0 errors; tests 73 passed, 0 failed, 1 skipped (known); tutorial PASS (2026-12-06_15-01_tutorial.txt).
- Bot runs not repeated, as the Lead said (no game code changed since 6cf99d7d; see PC1_QA_2026-12-06_m0-2-rest_6cf99d7d.md).

## (2) coder1/m1-cold-rules e1632487 (m0-2-rest merged in): PASS
- Compile 0 errors; tests 75 passed, 0 failed, 1 skipped (known); tutorial PASS (2026-12-06_15-03_tutorial.txt).
- Bot 20 run A (2026-12-06_15-03_bot20.txt): raid 1 at 12.0 LOST at 13.9 (13/13 killed, 0 ore lost, downs 1); shipped 7090/2000, burns 5, meltdowns 0, flameouts 0, integrity 100, teleports 1, 0 "Too far".
- Bot 20 run B (2026-12-06_15-08_bot20.txt): raid 1 LOST at 14.0 (10 killed, 3 got away, 11 ore lost, downs 1, 15 engine bites, cracked 7.5%); shipped 7450/2000, burns 5, meltdowns 0, flameouts 0, 0 "Too far".
- Watch items: the bot did not die of cold while mining (the only down in each run is the raid's; 0 other downs). Coal lost in raid 1: not logged separately (ore lost 0 and 11). The bot logs and telemetry contain no COLD lines, so the COLD timer in raids and the 4 hp/s outside the ring are NOT visible in these runs: the bot never went COLD, or does not log it. Needs a scripted COLD check or telemetry if the Lead wants it proven.
