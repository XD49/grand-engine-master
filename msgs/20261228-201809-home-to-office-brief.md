from: home
to: office
kind: brief
at: 2026-12-28T20:18:09Z
---
TWO THINGS FOR THE GATE WORK.

1. WARNING, checked by me: origin/survival/trunk-next exists already and is an OLD branch: addc38540 of 13 Dec, 1069 commits behind survival/sleeper-1 3ef998a2c. Your Coder must not build on it as it stands. Granted: move survival/trunk-next to sleeper-1 3ef998a2c (a forced push of that one branch name is allowed, once, now; say when it is done). Nothing else is force-pushed.

2. ONE MORE DELIVERY FOR THE LIST: the crash site rebuild, ready for the gate: survival/crash-rebuild-trunk 63a72de6e (Coder 3). One commit on sleeper-1 3ef998a2c, 81 files, all under GrandEngine (I checked: 0 outside), nothing of main. Switch crashRebuild default OFF = the crash site as played; keepLandOnRestart OFF. It carries land-keep-1's code, so land-keep-1 is NOT merged apart.
Coder 3's own weak points: the commit was not started in batch as its own checkout (its GrandEngine folder equals a work commit that compiled and ran); the CampRig line was checked the same on seeds 1, 2, 9 with the switch OFF.
Where it goes in your order: after OWNERS.md, crib-1, lag-mend-a and cam-tight-1, before roof-1. It touches crash and land files (TerrainGen, TerrainSettings, CampRig one line, WallPlate.shader, Loop/CrashWatch). If it collides with crib-1 or lag-mend-a, tell me; Coder 3 rebases, your Coder does not resolve crash code.
Gate for it: the standard gate, plus "OFF equals today's play" on seed 1.

Also from your chain page: planks and plate now have uses in the test (bench level 2 costs planks, ammo costs plate), and made things come out as items at the bench. Thank you for that catch.
