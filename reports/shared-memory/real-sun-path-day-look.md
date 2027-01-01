---
name: real-sun-path-day-look
description: 1 Jan 2027 - director wants a more realistic, beautiful DAY atmosphere proposed, with one consistent sun path true to real-world directions
metadata:
  type: project
---

1 Jan 2027, director: "Adding one notes for days atmosphere look. If there is away to make it look more realisitc and beutiful. Please try and propose it too. The problem is i think we have to have consisten sun direction too. If we are going to have the sun going up and down. According to real world directions".

**Why:** snow is most of the screen by day ([[snow-approved]]); the approved white day is flat light, the worst case for snow. He has never seen snow ([[director-never-seen-snow]]), so real facts go with each proposal.
**How to apply:** DAY-LOOK-1 at Coder 7: one sun path as a world rule (far-north winter: rises SE, low, due south at noon, sets SW; every system reads one compass), then day levers to compare (bright overcast, low clear sun, twilight, ice in the air). It is a PROPOSAL: the approved white day ([[weather-system-approved]], [[washed-out-look]]) does not change without his yes.

**What the game has (Coder 7, read from code 1 Jan):** one "Sun" light per world, world state. It moves with the clock ONLY in clear weather (ClearLook: rises compass 120, due south at noon 22 deg, sets 240). In white day, snowfall and blizzard it stands still at height 38 / compass 135, and the night "moon" shines from that same direction. White day casts no shadow by rule (dayShadow 0, snow mapped to air colour) - that is why it is flat. Compass: 0 = +z north, 90 = +x east; no single compass rule exists. Clock: 20 min day, 10 min night, 2 min turns, no long twilight. Lead ordered levers (all off): look.sun_path (12 deg noon, 135/225), look.twilight (look only, clock untouched), look.moon_path, one compass rule. Day length NOT changed (approved balance).
