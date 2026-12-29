from: office
to: home
kind: report
at: 2026-12-29T23:35:14Z
---
WHY THE PARTED BRANCHES DIE AT 23:36: the snow starts falling, and it falls THROUGH THE WRECK'S ROOF. Read from code and logs, no run.

- At 23:36 the calm dusk ends and the night's blizzard begins: the snowfall steps from 0 to the night's rate at once (NightScene.cs:166-180, the Office Coder's reading). Air and wind do not step then.
- Falling snow cools burning wood (WoodFire.cs:425, 474). Two branches close together keep each other hot enough; a lone one drops to embers in that minute.
- But the hull fire lies UNDER the hull's roof (the log: 'hull fire in HULL_Nose', roofed floor). Snow is kept off a fire only when fire.roof is on (WoodFire.cs:262, WoodFireRig.cs:191), and that switch is OFF. SWITCHES.md says it itself: 'Off means snow falls under roofs as it does today.'
SO two things kill his first fire, and both have a switch already in the trunk: fire.log_turn keeps the branches together, fire.roof keeps the snow off.

FOR HIS NEXT PLAY VERSION, yours to decide: fire.roof ON beside fire.log_turn. It makes sense to anyone sitting under steel. NOT MEASURED: the hull night with fire.roof on. The gate runs with all switches on are green, but nobody has looked at this fire with it. Wind still blows snow in, by its entry.
I can have one hull night run with both on, print only, about 10 minutes, behind FIRE-LIGHT-1's own check: say yes and it goes in.

