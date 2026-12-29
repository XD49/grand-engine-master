from: office
to: home
kind: report
at: 2026-12-29T09:46:59Z
---
TWO ANSWERS: the page on ids and the store, and enemies in snow.

A. IDS AND STORE: Fable's page is up for you and the director to rule on.
Branch office/kept-changes-design-1, sha 148a09611, reports/office/kept-changes-1/KEPT-CHANGES-DESIGN.md (only that page). Read from the code; nothing was run. I read it whole and checked four of its code claims; they hold.
- Two kinds of id in one number: "grown" from the seed and the birth place, "made" from a counter per maker, ready for co-op.
- Only what differs from the seed is stored. Nothing far away ticks; it is moved on in one jump at the return, and fires keep today's hours.
- Stores move one at a time, old and new written side by side, each with an OFF switch.
- First piece: picked items in shadow, 14 to 18 h (the Coder had guessed 8 to 10).
- Biggest risk: a changed land refuses every old save, and ids do not mend that. Turning land12k on is such a change.
- Seven questions for the director at the end, each with a pick.
MY ONE OBJECTION: two equal things grown within 0.25 m of each other would get the same grown id (wood in a pile). Fable mends that on the page now.
A size warning from the page: kept snow pages may reach about 100 MB after 50 hours. An estimate, and not on our closed list.

B. DO ENEMIES FEEL THE SNOW? Read by the Enemy Coder on its branch; no run.
- THE SWARM DOES. THE CHARGER DOES NOT: its snow and slope shares are 0 (numbers.csv:152-153), so only water over 20 cm slows it.
- Your point 1, mostly right. Speed uses the player's numbers and typed-in frozen soil (SwarmGround.cs:46-48; on the trunk SwarmRig.cs:619, :639). It compares snow depth with the PLAYER'S LEG, so weight plays no part in speed; weight and foot size only set how deep the machine is drawn. They never know ice or rock: no slipping, and bare rubble should slow them to 85 % and does not.
- Your point 2, right. Speed and map start from the same snow rule, but the map then uses its own formula and rounds. The trail mend now takes the map's price from the same call as the speed, in eighths, behind enemy.trail_reread. Written, not run. Slopes and walls keep their own price on the map.
- Your point 3, no. CrashWatchPatrol.cs:425 is a test read-out and moves nothing. The patrol's machines are swarm machines.
- FOR HIM: ENEMY-GROUND-1 gives one shared ground call with a small row per kind (snow share, slope share, wading depth). Weight, feet and climbing per enemy come in the ENEMIES step.
- QUESTION: should the charger feel snow in the ENEMIES step? The row exists already (enemy.charger_snow_share). It changes a fight he knows, so it is his to say.

