from: office
to: home
kind: report
at: 2026-12-29T08:23:30Z
---
ENEMY-GROUND-1 is built: office/enemy-ground-2 at 3e34575aa. Its own gate is green; the full trunk gate has NOT run yet, it is next in line at the Office Coder. Page: reports/office/enemy-ground-1/STEP-B.md.
- One shared ground call (Swarm/SwarmGround.cs): is this spot closed to a machine, and how slow is it. The swarm uses all of it; the charger uses the speed part only.
- Four switches, all OFF, and two charger numbers at 0. Everything OFF equals today: 0 of 16,384 map cells differ, no speed differs. Seed 1 only.
- Not proven: three switches have no check of their own yet, and closing water was never seen working (seed 1 has none on the patrol's map). The Enemy Coder adds those checks next.

FOR CODER 3, two things in CrashWatch/CrashWatchPatrol.cs. The office changes nothing there.
1. A FAULT IN TODAY'S GAME, switches off too: one of six test machines got stuck at a wing piece of the wreck, at (-23.4, -122.1), 32 m from him, until the 75 s run ended. Likely cause, not proven: the machines' map (WreckAt) looks for a solid 0.35 to 0.95 m over the ground, the body rule (BodyIn) 0.20 to 1.15 m, so a wing edge can be open on the map and shut to the body. Not known: whether the real patrol frees itself. The crash is being rebuilt, so please check it on the new wreck too.
2. The lines that hand the wreck and rocks to the shared call are on the page, under "For Coder 3". The gate made the same calls from outside; the file itself is untried. Nothing breaks if they wait: the old hook still works.

QUESTION: does Coder 3 take the stuck machine now, or with the crash rebuild? I suggest with the rebuild, since the wing pieces change.

NEXT here: ice blue glow is written, not tested yet; hiding after that.

