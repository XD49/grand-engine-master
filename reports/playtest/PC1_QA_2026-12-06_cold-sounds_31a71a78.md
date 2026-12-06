# PC1 QA - coder1/cold-sounds 31a71a78 (2026-12-06)
Verdict: **FAIL (2 tests, tutorial bot).**
- Compile 0 errors. Resources/Sfx/Cold: no import errors or console messages, and git shows no rewritten .meta files after the import.
- Tests 114 passed / 2 failed:
  - AuditFixTests.Tutorial_SmeltColdOpensHandMining (AuditFixTests.cs:105): Expected True, was False.
  - SmelterTests.Tutorial_ColdSteps_TitleLineAndDone: "no count on the line": Expected "Bring coal to the fire", was "Crank the Engine awake".
  (main 9f43b7aa passes 114/0; these two are in the HUD/audit stack.)
- Tutorial bot (19-16): done=False, stuck at "Mine iron ore (0/10)" (step 6b): the bot does not mine iron, so the tutorial check cannot pass on this stack until the bot handles step 6b.
- Not done by me: the five by-hand/by-ear items and the frame-time check (1-7 in the Lead's list), LoudLog levels. Need the director or a longer scripted pass.
