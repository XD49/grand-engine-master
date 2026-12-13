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

**12-10 (director, after playing Survival_Snow):** approved a WIND-1 test for the queue (after the one-snow-grid merge): wind affects locomotion (slower and more tiring upwind, small gain downwind, lean into the wind, gusts, arm shielding the face; wind slides you only on ice). Idea for later, NOT decided: weather that differs by place at the same time (some areas in a blizzard, some calm), with blizzards of different strength and stronger/more likely the deeper you go. As of 12-10 the test scene has only three fixed global presets (calm, snowfall, blizzard).

**12-11 (just after midnight), approved:** a CLEAR weather (sun + sky visible, whole valley in view) as a really rare event; his idea for the trigger: the morning after a very strong blizzard that lasted many days, and even then only sometimes. Added to Survival_One as a fourth preset to judge the look first; rarity/trigger is a later weather-system decision. Lead's points he did not object to: clear = the coldest weather (clear nights worst), pale cold sky to stay in the washed-out family, never on the first day, it exposes the far view the fog hides.
Director's correction the same night (two mountain photos, saved in ArtSource/Board/Reference/clear_weather/): because it is rare, the clear day may have a REAL blue sky, and its first light an orange sunrise/sunset glow on the snow: "real reward for the player". This is a deliberate exception to [[washed-out-look]]; the Lead agreed and withdrew "keep it pale".

**13 Dec, director's decision for the one-night scene:** weather = simple SIMULATION (wind rises, sky closes, snow, clears), "every playtest is not the same", not a script. Designed per zone: the starting area has wind and temperature designed for it; blizzard can happen there but rarely; further from the start = more frequent, harder, longer. The blizzard itself is a problem for the NEXT bigger loop (when we design the player's solution to it), not this stage. Lead agreed; built as a climate profile per zone, only the start profile now, distance scaling with the map stage. Coder 4 puts it in the Survival_Night1 plan.
- 13 Dec, same talk: YES, clear calm night = coldest. Start zone must already be "a bit challenging" by itself (no blizzard needed); overcoming it leads to the next zone's new challenge. "Let's see it from the playtest first" = tune from play, no more talk before the build. Lead's aim given to Coder 4: unprepared dies in the night, prepared survives with little margin (Lead's interpretation of "a bit challenging" + make-it-hard).
