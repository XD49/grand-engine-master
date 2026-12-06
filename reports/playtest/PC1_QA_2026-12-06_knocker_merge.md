# PC1 QA, 2026-12-06: Knocker v2 merged with main

Build: origin/main a62e3899 + origin/coder2/knocker-v2 363c104f, merged locally (6d24b45c, not pushed). Clean merge, no compile errors.

| Check | Result | Log |
|---|---|---|
| Edit-mode tests | PASS: 60 passed, 0 failed, 1 skipped (PlayerText_HasNoCasinoWords, known) | console only |
| tutorial | PASS | 2026-12-06_02-10_tutorial.txt / .jsonl |
| fight | PASS (FIGHT PASS) | PC1_2026-12-06_02-12_fight.txt |
| bot 10 | PASS: finished, shipped 3750/2000, burns 3, meltdowns 0, flameouts 0, teleports 0, integrity 100 | 2026-12-06_02-11_bot10.txt / .jsonl |
| Fight Gym, knocker v2, 2 min | PASS: 0 console errors, 0 warnings; 10 spawns, 16 knockers | PC1_2026-12-06_gym_knocker2.txt |
| Live Knocker unchanged | PASS by tests and code: MakeV2 is called only from FightGym | |

Limits:
- bot 10 ends before the first raid (12 min), so it did not exercise a live Knocker.
- The Gym run was scripted (same spawn call as the F4 buttons, Driver moved and shooting by script), not hand played.
- The live v1 Knocker was measured in play on 12-05 on the branch alone (tell 0.58 s, hp 12), not re-measured on this merge.
