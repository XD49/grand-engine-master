---
name: soot-on-snow-one-effect
description: 30 Dec: director wants the wreck's dark patch and fire ash to be ONE effect on the snow, a shader layer, not a new mesh; Lead's soot-layer proposal awaits his yes
metadata:
  type: project
---

30 Dec 2026, director: "I think i want the dark patch from the wreck and the ash to be same effect on the snow. So it is not a new mesh but more of shader?"

Facts then: wreck dark = ground kind TornEarth painted into the ground's colours (Core/GroundChunks, Coder 3), seen only where snow is gone, hard jagged edge in stills; ash pile = its own mesh with a stand-in URP Lit material (FireScene/AshPiles.cs, Coder 6, survival/ash-1); buried box dug patch = a third dark hard-edged patch (Coder 4).

Lead's proposal (NOT approved yet): one "soot" value per snow cell, drawn by the snow shader with soft noisy edges; written by the crash at world start, by fires as they burn, by dropped torches; new snowfall slowly covers it. Ash heap mesh stays only if ash is a thing he picks up.

**Why:** three dark-patch looks made three ways read as hand made and each has a hard edge.
**How to apply:** any new darkening of snow (burn, soot, ash, blast) writes to the one layer; no new dark meshes or decals. Related: [[systemic-game]], [[snow-drift-three-layers]].

**30 Dec DECIDED:** "I want as you propose". SOOT-1 ordered at Coder 4 (plan first, switch snow.soot OFF); ash pile mesh goes, ASH-1 (survival/ash-1) does not go to the trunk as it is, its logic becomes the soot writer (Coder 6). Ash is NOT a pickable material; nothing is crafted from it (checked: ash_pile row is "made, fixed", no recipe table exists yet). He raised charcoal from a burnt camp fire as the pickable thing instead: NOT decided, Lead proposed it as better fuel.
