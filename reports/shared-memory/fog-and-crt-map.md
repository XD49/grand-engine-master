---
name: fog-and-crt-map
description: "director idea 12-07 — heavy fog and snow limit view distance (also a performance fix); the full picture comes from a CRT-style world map like Factorio's"
metadata:
  node_type: memory
  type: project
  originSessionId: b00e82ad-902f-4cbd-a34b-51e5cce59b34
  modified: 2026-12-06T20:31:42.602Z
---

Director, Mon 7 Dec 2026 ~04:00: the whole world stays very foggy with hard snow, so viewing distance is limited; to see the full picture the player opens a world map, as in Factorio, shown in a CRT style. He offered it as a fix for factory optimization.

**Why:** it lets us stop drawing far items and buildings without it looking like a technical limit, and it fits the frozen, lonely tone ([[story-tone-silent-hill]]).

**How to apply:** the far draw tier in job C1-3 part 3 = the fog distance (one knob). The Lead's proposals, NOT yet approved by the director: fog is thinner on heated ground (your factory clears its own air), thick in the cold; raiders come out of the fog, so sound tells matter; the CRT map is drawn from rules data only (no 3D), first simple version with the expedition milestone. No new art in Milestone 1: fog is a render setting, the map waits. See [[factorio-scale-tech]].
