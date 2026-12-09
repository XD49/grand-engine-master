---
name: weather-system-approved
description: 12-09 approved - weather system (white day, white-out blizzard, dark night) as an in-depth system to explore more; WX-1 with Coder 3
metadata:
  type: project
---

Wed 9 Dec 2026, director sent two snow photos (ArtSource/Reference/Weather/): blizzard = near-total white-out with a dark figure; normal day = "similar looks, just we see a bit more into the distance"; night = the dark look we already have. After Coder 3's WX-0 still sheet he said: "Yes and i really like it. We should have it as a indepth system we explore more."

**Approved:** build the real weather system (WX-1, Coder 3, plan in `reports/Coder 3 - weather system plan.md`, 16-21 h): day/night clock (Lead start 20 min day, 10 min night), blizzard driven by the old STORM-1 (white by day, dark at night, colder, raids may land in it), smoke by day and fire by night, behind `ring1_weather_on`.

**Why:** the white day removes the hard horizon line, makes raiders and the colossus read as silhouettes, and the blizzard is the scary state he wants ([[dream-game-vision]], [[fog-and-crt-map]], [[snow-approved]]).

**How to apply:** treat weather as a growing table of states (room for more than three), effects through what things give off ([[systemic-game]]). Known breaks to fix: lights die by day, white HUD bars on white (UI seat), floor pattern too strong by day. Night does nothing to gameplay yet: open design call.
