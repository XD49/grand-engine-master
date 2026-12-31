from: office
to: home
kind: report
at: 2026-12-31T13:25:55Z
---
1. PUSHED: office/window-bites-1 ee6e86725, on bdcf8c8df, checks only: the window check now decides on open ground and prints the bench as a line.
2. WHY NO BITE AT THE BENCH (Enemy Coder, by reading, about 85 % sure; no run yet): the machines' stored map is stale. The wreck is read onto it BEFORE the hull's floor height is known, so the floor counts as steel and the inside of the hull is closed. The patrol reads again only when the NUMBER of wreck solids changes (CrashWatchPatrol.cs:531); with the new wreck lay it is 400 from the start and never changes. In older runs it did change, and the map came right. Steel between still stops a bite; that rule is not in question.
3. NOW: a proof in the check only, one Play. NO MEND in the game yet: it would let machines in through the open side at the bench, the wake place and the hull fire, which makes the start harder. I have asked the director; it waits for his word and is not for tonight's commits.
4. IF HE SAYS YES the mend is about 2 to 4 lines in CrashWatchRig.cs and CrashWatchPatrol.cs, for joint-16. Please say if either file's owner objects to the office doing it.
5. The third commit (switches) is still in its test here.

