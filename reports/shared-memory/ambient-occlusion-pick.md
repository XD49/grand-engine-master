---
name: ambient-occlusion-pick
description: 1 Jan 2027 DECIDED - baked ambient occlusion on the character (PS2 way), a modest raise of screen AO for the world judged from before/after pictures
metadata:
  type: project
---

**1 Jan 2027 ~23:22 (director): "Can we add ambient occlusion in the shader too" then "Agree your pick".**

- CHARACTER: ambient occlusion is BAKED into the texture (soft painted shadow under chin, nose, brow, in the sockets), the PS2 way, no frame cost. Ordered at Art inside UNDER-10 (head from his scan), shown with and without. See [[modular-character-equipment]].
- WORLD: a MODEST raise of the screen ambient occlusion, judged by him from a before and after picture because it changes the approved day look ([[real-sun-path-day-look]]). Today PC_Renderer.asset has it active at intensity 0.4, direct 0.25, radius 0.3, samples 1 (read from the file, not checked in play). Ordered at Coder 7: switch OFF = today, panels TODAY / MODEST / STRONG at the wreck and in the forest, with frame cost. His verdict PENDING.

**Why:** baked shadow fits the PS2 look and is free; screen AO covers everything at once but costs frame time and can flicker or smear in fog and snow.

**How to apply:** never raise screen AO without his yes on a picture; for new characters and enemies bake occlusion from the low-poly mesh, not from scan wrinkles.

**VERDICT 1 Jan 2027 ~23:40 (director, after the TODAY / MODEST / STRONG picture): "Ambient occulsion leave it as today. Dont change".** World screen AO stays at today (0.4 / 0.3 / 0.25). The switches look.ao_more and look.ao_strong on survival/forest-look-1 068d5c139 stay OFF and are not to be turned on or offered again unless he raises it. The baked occlusion on the CHARACTER (Art, UNDER-10) is a separate pick and still stands.
