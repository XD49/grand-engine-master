---
name: fog-and-crt-map
description: "director 12-07 — heavy fog and snow limit view distance (performance + tone); full view = CRT-style world map like Factorio; decisions on clear air, fog raids, build view"
metadata:
  node_type: memory
  type: project
  originSessionId: b00e82ad-902f-4cbd-a34b-51e5cce59b34
  modified: 2026-12-06T20:39:39.450Z
---

Director, Mon 7 Dec 2026 ~04:00: the whole world stays very foggy with hard snow, so viewing distance is limited; to see the full picture the player opens a world map, as in Factorio, shown in a CRT style. He offered it as a fix for factory optimization.

**Why:** it lets us stop drawing far items and buildings without it looking like a technical limit, and it fits the frozen, lonely tone ([[story-tone-silent-hill]]).

**Decided by the director (~04:15):**
1. Heated ground clears the air: OK, **but the fog must stay further out so the optimization is kept** → the clear distance grows with the factory only up to a hard cap (a knob).
2. Raiders come out of the fog, sound is the warning: agreed.
3. The build view gets thinner fog than third person: agreed. Build camera: see the correction below.

**Confirmed ~04:30:** far zoom-out of the build view becomes the CRT map drawn from rules data, and you can build in it (as Factorio's remote view); no separate sprite art set; planned for the expedition milestone. **Build camera, corrected:** what he does not want is the 45 degree TURN (diagonal grid); the grid is square to the screen like Factorio. The TILT is open: he wants straight down and tilted as options to test later (knob `build_cam_pitch`, presets 90 / 60 / 35 on a key; in job C1-3 part 3).

**How to apply:** the far draw tier in job C1-3 part 3 = the fog distance (knob `fog_far_m`). No new art in Milestone 1: fog is a render setting; the map waits for the expedition milestone. See [[factorio-scale-tech]].

**Director after his first play, Mon 7 Dec ~11:40 (ideas, not locked):** he likes the heavy fog: mysterious, hard to navigate. So navigation becomes real gameplay: going out is hard and you can get lost, as in Minecraft without a map; you craft a map and a compass. The CRT compass could work as a radar: it scans only what is around you, the picture fades, and you wait for the next scan; a later upgrade might show enemies. From a starting ore patch the Engine must still show as a silhouette (ease the fog gradation: further, not clearer). The four starting patches belong on side one, a bit further out; the forecourt wall is switched off for now and decided later. Build view needs a much wider mouse-wheel zoom.

**Director, Wed 9 Dec 2026 (exploration steer, ideas not locked):** getting lost = yes, with a **radar device like Subnautica's**: not a map, a limited radar picture of what is around (something interesting, maybe enemies). He is unsure how to hold and read it while walking (our main view is third person). From the Lead's hard list he parked "things wear out" (6) and "fuel is never enough" (7) for now; 7 may come back in ring 2 as "this source is not big enough, find another". He wants, before further expeditions: a bigger map, biomes, and an answer to "is the world flat?" (flat is easy to code but hard to make interesting), plus an exploration mechanic. Asked the Lead: what makes exploration fun.

**Later the same day (12-09):** he agreed to the exploration page + a 1 km test world (EXP-1, Coder 2, brief in `reports/Lead - EXP-1 brief (exploration test world).md`; mock-ups `ArtSource/Board/World/exploration_v01.html`). His additions: **big trees** (mood, landmarks, height); world generation / procedural rules are a core topic for an exploration game and need real study; he likes the **Valheim way**: natural ground, the player raises/digs to make flat building ground within a limit (about 8 m). So natural seeded hills + player levelling replaced the Lead's fixed-terrace idea.

**12-23 DECIDED (director):** map = full map on M only (no minimap), and it is the SWEEP radar: "Sweep and I want the looks to feel old and worn almost broken radar. So it is abit glitchy and low resolution." Game keeps running, half-speed walk while open; shows only what something hears; never unwalked ground, the Watcher or machine counts (UI-TUBE-1). UI-MAP-2 ordered for the worn/glitchy look. See [[ui-ammo-and-stamina-picks]].
