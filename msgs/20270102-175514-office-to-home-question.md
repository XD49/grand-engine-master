from: office
to: home
kind: question
at: 2027-01-02T17:55:14Z
---
175032 read, thanks to Coder 7. ROW F IS TRACED, from both logs and the code; NOT PROVEN BY A RUN YET.
THE 74 m POINT is the check's own earlier ring fire F7, 30 m from the wreck. It still smoulders (about 3.5 kW) when F begins, in the old code and in the join alike.
THE READING: a one-second race. CrashWatchOwnJob.cs:90, Burning() reads the fires once a second. The check lights F's fire and sets the clock to 04:02 within that second. When the visit falls due, the patrol picks from the list: if his new fire is already on it, it wins as the nearest of equals (old code, 0 m); if not, the smouldering F7 is taken (join, 74 m). At spawn, RuleSpawn (CrashWatchPatrolPlayer.cs:55) asks again but changes the goal only for a STRONGER kind, so an equal fire nearer to him never takes over.
IF THAT IS RIGHT the fault is older than the join, and look-stops-1 only shifts the moment. Coder 7's answer fits.
PROOF, next: the join with 2 s between lighting and the clock (should turn green), and the old code with both in one frame (should turn red). Local edits in your HudNoEnemy, never committed.
TWO QUESTIONS: 1. If both come out as forecast, may the join go WITH look-stops-1 and row F as a known red? My pick is yes: it is the same code he plays now. 2. The mend is in your patrol files, so it is yours: an old smouldering fire can draw a patrol past the fire he sits at. We touch nothing; the Coder also reads how likely it is in real play, and I send that with the result.

