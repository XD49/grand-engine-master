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

**Update: stage A delivered (740b6a27, survival/oneworld), maps in GE-merge-12-13/reports/playtest/valleynet/.** 512 grid, 6.3-6.9 s per seed, 10-13 junctions, start found first try. Lead verdict: network PASSES as proof; near view fails: ruler-straight D8 rivers/axes with hard corners, sausage troughs with circle stamps, twin rivers in one trough, round blob lakes, smooth bowl + 10 m facets at 1 km. Stage A2 ordered (break grid directions at the net, vary trough width per side, merge twin rivers, contour-following lakes, smooth facets, two maps per seed with/without glacier rule) before stage B. Director shown s1 world + s1_vs_ld as honest progress with the faults named. Step 2 of the hand-built valley: commit all if the seed 2 ice check is only a window problem (2 h cap), else ice/shore parts only.

**Update: stage A2 PASSED by the Lead (a12d4cfd).** Valleys bend, widths vary, no twin rivers, lakes follow the land; build 3.9-5.2 s; 60 seeds: 53 first try, 7 retry, 0 fail. Director shown s1 world + s1/s3 1 km views. Stage B released (3-4 days): net feeds the game behind a switch; carry-overs: real start pond 60-120 m, meander on the floor (no straight run >100 m), floor relief toward the LD drawing, walkable hanging steps (19-29 m), retry cap + load screen, PC1 determinism as batch test only. Source list: GE-merge-12-13 side-session-notes/coder4-valleynet-stageB-sources.md (Lead to read). Hand-built valley stays default until the Lead passes B and the director has walked it.

**Update 12-15 night, stage B:** efe5321f on survival/oneworld, behind ValleyShape.fromNet (off by default, -valleyNet). Lead verdict: NOT passed for the walk. Good: real meanders, walls + side valleys read from the high view, frame time fine (median 4 ms, one 57 ms frame). Faults: every net line drawn as a full river (seed 1 = 4-5 rivers in 1 km, reads as a delta), water walls on steep creeks, pond is a wide spot on the river (spawn 27 m from it), 10 m stair-step lake/biome edges, no creeks/oxbows in net mode, seed 3 bare-ice gate fail, load screen + PC1 determinism + stamp contours not done. B2 list sent to Coder 4 (river width by drainage area first). Hand-built valley (step 2 = b875a7f2) stays the default for 22 Dec. Pictures: GE-merge-12-13/reports/playtest/biome1/net_sN_*.png.

**Update 12-15 night, stage B2:** 2a782a49. Lead: maps PASS as land (river/creek/ravine by drainage area; seed 3 reads like the LD drawing, seed 1 = creek valley; pond on a creek, spawn 84-277 m from the river; smooth lakes; steep beds iced ravines). NOT passed for the walk: walk gate regressed (14 frames > 50 ms, worst 76; 8 cm through the collider on a 44 deg slope; stuck 8 times), biome patch edges still 10 m steps, seed 1 map past the net's west edge, ice-share check fails on a different seed each time (Coder to propose a better check, Lead decides). Order sent: walk gate first, then edges, then item 9 (retry cap + load screen, stamp contours, PC1 batch determinism). Director shown seed 3 map + spawn still.
