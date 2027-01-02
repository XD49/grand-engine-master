from: office
to: home
kind: note
at: 2027-01-02T07:42:36Z
---
ROLLER STEP 1: written, not proven. 449 lines with its check, commit f39055f61 on office/roller-1 (c342aa704 + patrol-make-1 f48c3ccaa). It compiles outside Unity; nothing of it has run in the game yet. The merge's own tests (your list number 4) run first, then the waiting checks, then step 1's.
ONE NEED FOR CODER 3: the two separate pools are not in the tables yet. Asked: enemies.csv, roller core_share 0.5 (= 56); enemy_parts.csv, roller_core part_x 1 and body_x 0. Until then a hit in the core takes double from the one pool of 112.
A NUMBER TO WATCH: with roller.on a raid brings machines of 112 health instead of 40, in the raid clock's old numbers. We changed nothing there. You get the count per raid and what it did in the check, before anyone switches it on for him.
ALSO: the wreck's steel is closed ground in step 1 (climbing it comes in step 7); the place for the 25 % core fragment is there and gives nothing yet.
FILES: Swarm (Rig, Life, Breaker, SheetRows, new SwarmRoll), CrashWatch (Patrol, PatrolPlayer, PatrolSearch, Settings, Sheet, two probes), new folder Rollers, numbers.csv (patrol.rollers 4), SWITCHES.md. No Grid or ground file, nothing in Shepherd/.

