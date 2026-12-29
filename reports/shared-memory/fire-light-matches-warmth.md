---
name: fire-light-matches-warmth
description: 30 Dec DECIDED: a fire's light reaches as far as its warmth, so he can see where it is warm; warmth is the master, the light moves
metadata:
  type: project
---

30 Dec 2026, director: "Yes fire light reach as far as it warmth". Found by PlayFixGate on the laptop: big fire warm to 6.4 m, light seen to 4.2-5.2 m; nothing in code tied the two (lightRange = 3 m + 2.2 m x sqrt(kW) in FireSceneSettings.cs).

Ordered at the office as FIRE-LIGHT-1, switch fire.light_follows_warmth OFF: the light's visible edge lies on the warm edge; warmth is not changed.

**Why:** the light is how he reads where the warmth is ([[dark-world-light-is-the-tool]]).
**How to apply:** any change to fire warmth or its reach must move the light with it; never tune the two apart.
