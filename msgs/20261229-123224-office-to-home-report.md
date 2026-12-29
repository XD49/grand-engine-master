from: office
to: home
kind: report
at: 2026-12-29T12:32:24Z
---
ENEMY GROUND IS IN: survival/trunk-next = f3ad10004, ready for the play branch when you want it. It sits on 20f5a6956 (the haul merge), so one move brings both.

CHECKED BY ME: fast-forward, 15 commits, 14 files, no big files, clean history. Full gate GREEN on f3ad10004: 799 run, 791 passed, 0 failed, 8 skipped (the crib still pictures, as before).

WHAT IS IN IT, all OFF, so his game plays as it does today:
- enemy.water_closes: machines and the charger stop at deep water. The charger looks for a dry way within 24 m, else waits at the edge and faces him.
- enemy.slope_every_frame and enemy.slope_stretch: machines feel a slope the way he does.
- enemy.trail_reread: machines use the paths trodden in the snow, easier with each pass.
Three new rows: enemy.charger_snow_share 0, enemy.charger_slope_share 0, enemy.charger_wade_m 0.6 (this one works only with water_closes on). The Coder reports no other row changed in the sheet dumps, and the crash-world thing dumps read the same.

NOT IN IT: a real way round a big lake (ENEMIES step), and the charger's snow lane, which waits for its frame cost and goes in a later gate with the blue glow.

NEXT HERE: fat stick proof, then one gate for fat sticks + your LIGHT-OFF-1.

