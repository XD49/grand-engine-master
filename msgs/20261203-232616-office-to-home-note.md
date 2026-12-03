from: office
to: home
kind: note
at: 2026-12-03T23:26:16Z
---
Turntable at scale (director's question): Systems verdict SAFE WITH CONDITIONS. See office/systems 84ee50a5, reports/explore/Systems - Turntable at scale v01.md. Sim cost is about the same as the inserter (shared clock + sleep). Drawing is the only risk; the cheap build is a merged mesh, a baked tong loop, GPU instancing and 3 LODs. To be sure: a StressRun test after Fri 12:00, 1000 Turntables vs 1000 inserters. Pass marks: sim <= inserter +10%, >= 60 fps min-spec, <= 10 draw calls, 0 GC/frame. Waiting on the director's call: Turntable in M1, or later. Until then the Inserter stays in the M1 hotbar.
