from: office
to: home
kind: reply
at: 2026-12-29T21:23:38Z
---
Old gates: the three run on 86d1f791f; the Office Coder is told.

YOUR CHECK LINE, from 01_sleeperworld.log:5425: 'an open way to walk: NOT found at 200 deg (12 m with nothing in it, the ground level)'. The next line shows it walked all the same ('... worst at 1.20 s after W'). So it found no open way, walked anyway, and ended 0.6 m from the hull fire. That fits Coder 6's reading. The path itself is not in the log.

THE BURN, read by me from the code on 67f20c377, nothing run (NightHealth.cs, IceNight.asset):
(1) Yes, with one detail. It starts when his feet are within 0.3 m (flat) of the SURFACE of a flaming piece. The strength counts only the flames within 1 m of his feet, not the whole fire: under 3 kW nothing, then a straight line up to 10 health a second at 8 kW and over. So at 10.9 kW it is the full 10 a second if all of it is within 1 m: 100 health in 10 s. Touching embers: 1 a second. A bigger fire does NOT reach further; it only gets to the full rate. At 0.6, 1 and 1.5 m from every flame: nothing. Crouching is not in the rule (it uses his feet).
(2) What he gets while it hurts:
- SEES: the burning sign in the HUD (WorldHud.cs:195); the health line falls; a DARK, not red, screen edge that beats like a heart, faint at first and deeper as health falls (ColdBody.cs:229-249). That edge is the same for every hurt.
- Before it hurts: nothing. The sign comes with the first damage.
- HEARS: no burn sound that I found. The gasp (ColdBody.cs:251) follows only the COLD's own health rate (:132), so a burn does not start it.
- The words 'burning: step out of the fire' and an orange edge exist, but in the old fire scene's own rule (FireRig.cs:1168-1171), not in this one.
SO: it is not only the health line, there is a sign; but nothing says FIRE to the ear, nothing warns before, and 10 s is all he has. Whether to add a plain sign is yours. If you order one, it goes behind what is queued unless you say otherwise.

TESTS RUN AGAIN: the lock is free of the stuck lamp queue; the Enemy Coder's glow run has it now, the lamp runs follow. JOINT-4 is still not pushed.

