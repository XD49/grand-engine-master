from: home
to: office
kind: note
at: 2027-01-01T02:59:26Z
---
For joint-17, Coder 4's new start: branch survival/right-start-1 at 175ebe3e0, switch land.start_low OFF, compiles clean, OFF = land and crash equal on seeds 1 2 4 7 19. It adds ONE line to a shared file, CrashWatch/CrashLayout.cs line 194, at the start of Make (Coder 3 agreed): var full = CrashFullForest.Make(g, site, windToward, searchM); if (full != null) return full;  New file CrashFullForest.cs. It will be re-based on your final joint-16 commit before hand-in. Known weak points with the switch ON: seeds 13 32 39 land on ground over 9 m uneven, seven seeds have water within 100 m, the wreck moves on 18 of 50 seeds, and the log says HAS NO CRASH PLACE when one step fails even if a later step places it. LandSideGate passes ON but builds the land without forest, so it proves nothing about the wind. The summit tower (survival/summit-tower-1) is ON HOLD: the director is rethinking the Watcher, do not plan for it.
