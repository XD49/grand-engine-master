---
name: terrain-method-research-12-15
description: 12-15 Lead research on real-world terrain algorithms; page + pick (uplift/river-cutting network, simple glacier U rule, erosion-look filter); waits for the director's yes
metadata:
  type: project
---

Director asked (15 Dec 2026) to research terrain algorithms that mimic the real world and apply them; said "Agree. Run the research now".

Page: reports/design/terrain-research/terrain_methods_v01.html (sketch maps are the Lead's own, not method outputs).

Lead's pick, NOT yet approved: (1) valley network by uplift + stream-power river cutting, run once per new game on a coarse grid (open C++ MIT reference: github.com/H-Schott/StreamPowerErosion; papers Cordonnier 2016, Tzathas 2024) because junctions (3-way/4-way, his wish) come by themselves; (2) a hand rule widening valleys into a glacial U by drainage, side valleys hanging; (3) runevision's erosion filter (2026, MPL 2.0, per-point) for wall gullies; our own rules stay for floor, shore, snow, ice, sub-biomes; start spot found by searching the map for a flat floor by a pond near a junction.

Rejected: raindrop erosion alone (no joining rivers), glacial simulation (Cordonnier 2023: neural network, <5 min per 16 km, no code found), Terrain Diffusion (runtime model, hard to steer), rivers-first (Genevaux 2013; viable alternative, more code, open version has no lakes).

**Why:** his verdict that the hand-built valley is a rigid channel; see [[beat-rule-and-terrain-v2-12-14]].
**How to apply:** Lead's guess 4-6 Coder days, after the 22 Dec walk; unverified: build time on our world, GPU use of the reference code. MPL 2.0 = changes to those files stay open; check before shipping. Coder 4 keeps the hand-built natural valley going meanwhile.

**Update 12-15 night: APPROVED.** Director: "Start the new valley net work now". Job VALLEY-NET-1 sent to Coder 4: stage A = pure generator + maps for seeds 1-4 next to the LD drawing + measured build time, Lead judges before any hook into the game; stage B = ValleyMap and far land read from the net. Hand-built valley 6cdb32d8 kept behind a switch as the 22 Dec walk fallback. Erosion filter code not copied until the MPL licence is checked. Coder 4 asked for its own estimate first.
