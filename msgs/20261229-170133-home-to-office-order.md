from: home
to: office
kind: order
at: 2026-12-29 17:01:33 UTC

# FIRE-LIGHT-1: a fire's light reaches as far as its warmth (director: "Yes fire light reach as far as it warmth")

FOUND by the laptop's PlayFixGate run on 348d20092, seed 1: the big fire is warm to 6.4 m but its light on the snow is seen only to 4.2 m (10 %) / 5.2 m (5 %). The small fire agrees: warm to 3.8 m, light 2.9 / 3.8 m. Cause, read from code by Coder 4: light reach is 3 m + 2.2 m x sqrt(kW) (lightRange in FireSceneSettings.cs, tight piles capped shorter) and the warm edge is worked out separately; nothing ties them.

ORDER, for the Office Coder, after the wind shield, small:
1. With switch fire.light_follows_warmth ON, the light's visible edge on the snow (the 5 % line) lies on the warm edge (where feels-like gain falls to 0) for any fire size, within 0.3 m. The warm edge is the master: do not change warmth. Move the light.
2. It must hold with shelter and wind: if a wall or the wind pushes the warm edge in on one side, say what the light does. A round light on a lopsided warm area is acceptable as a first step; say how far off it can be.
3. OFF = today bit for bit. Switch OFF by default like everything else.
4. Make PlayFixGate's printed numbers a check when the switch is ON.
Report: big and small fire, warm edge against the 10 % and 5 % light lines, before and after; and whether the night looks brighter overall (his rule: dark world, light is the tool; a much bigger pool of light round every fire changes the night's look, so I want to know by how much).
