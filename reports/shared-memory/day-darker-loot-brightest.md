---
name: day-darker-loot-brightest
description: 30 Dec director: day light a little darker so loot beams and enemy lights are the brightest things on screen
metadata:
  type: project
---

Director, 30 Dec 2026, on the white rifle beam being pale by day: "maybe the day time need to be abit darker. So the loot and enemy light become the brightest things. Can we adjust days time light alittle bit".

**Why:** on the white day the snow and fog are as bright as the beam, so loot and machine lights do not stand out.

**How to apply:** a LITTLE darker, not a new look; the white day stays ([[weather-system-approved]], [[washed-out-look]]). Rule for the look from now: emissive things (loot beams, enemy eyes/glow, fire) must be the brightest pixels by day too. Lead ordered three steps from Coder 4 behind a switch (`look.day_dim`, rows), stills at the wreck with the beam at 12 m and 30 m; he picks by eye. Related: [[dark-world-light-is-the-tool]], [[interesting-without-fog]].

**30 Dec DECIDED (director), after the sheet (today / 0.9 / 0.8 / 0.7, noon, seed 1): "I pick 0.8".** -> look.day_dim_x = 0.8 (survival/day-dim-1 21dd009d4, switch look.day_dim OFF by default). Known weak points told to him: faint far hills show through the sky at 0.8 (far land does not follow the dimming: Coder 3's code), a blizzard by day looks brighter than a calm day, dusk in play not looked at.
