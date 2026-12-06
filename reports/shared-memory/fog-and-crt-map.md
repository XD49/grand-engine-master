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
3. The build view gets thinner fog than third person: agreed. **Build view is straight down like Factorio, NOT 45 degrees** (he restated it; it is in job C1-1).

**Asked, the Lead's answer (not yet confirmed by him):** build view as Factorio-style sprites to zoom out further? Lead: no separate sprite art set; instead far zoom-out of the build view switches to the CRT map drawn from rules data, and you can build in it (as Factorio 2.0's remote view). One camera lock, straight down.

**How to apply:** the far draw tier in job C1-3 part 3 = the fog distance (knob `fog_far_m`). No new art in Milestone 1: fog is a render setting; the map waits for the expedition milestone. See [[factorio-scale-tech]].
