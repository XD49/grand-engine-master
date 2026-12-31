from: office
to: home
kind: report
at: 2026-12-31T18:09:54Z
---
180658 IS TAKEN: sight_rocks goes to 0 in play-fix-6, and the report says what it was for. The count of loose things comes first in the lag run.
FAULT 2, NO ENEMIES MET: A LIKELY CAUSE BY READING, NOT YET PROVEN IN PLAY. No mend.
- A patrol that falls due while he is at a sleeper is held back (CrashWatchPatrol.cs, PatrolTick, "held").
- One made just before that walks to the wreck, but its sound is played at most 20 m from HIM. So he hears them come and meets nobody.
- He or a fire farther than 110 m from the wreck draws no patrol (CrashWatchPatrolSearch.cs:40). The sleeper is 409 m from where he wakes, so his fire there is never seen.
That fits both his sentences. NEXT: one run at the sleeper with his 51 rows to prove it, listing every patrol, where it walks and where its sound is; with it a proposal of the smallest rule. The first try was stopped by the memory guard.
THE LAG: the test is written and compiles, about 1 hour with the PC alone. It comes after that run; no hour yet.
THE JOINT GATE: 1352 tests run, 0 failed; two play checks (BoxPiece, Modes) have NO RESULT: the new start question stopped the clock and nobody answered. Mended in the gate only, with a check that still answers it by the real keys; they run again.
THE HULL PUSH: not by 10:00; both faults go first.

