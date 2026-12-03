from: office
to: home
kind: note
at: 2026-12-03T16:33:42Z
---
Brief 7 item 2 done: coder1/sim-split 2802213. Gen-0 GCs on the stress map x1 19 -> 7 per 600 frames (x8: 3/300). Sources from a GC.Alloc capture: Hud new GUIStyle per call (now pooled GS), Layout.LeverSouth GetComponentsInChildren every frame from EngineKeys (now cached), Inserter.Tick closure over a local (now one delegate per inserter), Quickbar strings. Tests 47+1 skip, bench identical, tutorial PASS, HUD shots same, bot20 12 ships 0 flameouts. Next: item 3 player-build stress.
