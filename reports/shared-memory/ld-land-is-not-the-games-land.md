---
name: ld-land-is-not-the-games-land
description: 12-24 fault found: the Level Designer's pages are counted on the round 8 km land (make_round.py, LD tools only); the game's crash world still runs the older land, so LD positions do not fit the game
metadata:
  type: project
---

12-24, found by the Level Designer during LD-RAID-GROUND-1: the round 8 km land change (`make_round.py`) lives only in the Level Designer's tools. It is NOT in `ValleyNet.cs` on Coder 3's branch, so the crash world in the game runs the older land. (The "4413 m apart" once given for seed 1 was wrong: two different coordinate systems. The game's crash is at (8, -130) from the land's own start, the LD's is at the start itself.) The differences and the coder brief: reports/level/ld-land-gap-1/README.md. Six of nine sleeper proof places fail the game's own slope check there.

Hit by this: every LD position counted on the 8 km land (sleepers.json v3/v3.1, LD-CLIFF-FREE-1 finds, the cliff patch for Art, the small wreck, the pilot).

**Lead's ruling 12-24:** the director's first sleeper play is on the land the game has NOW. The 8 km land goes into the game later, as its own coder job, not in front of the play. LD makes `sleepers_game_land.json` for seeds 1 to 3.

**How to apply:** before passing any Level Designer position or number to a coder, check which land it was counted on; every LD page must say so on its first line. Do not tell the director that an LD count holds "in the game" until the 8 km land is in ValleyNet.cs. Not yet told to the director as a decision: when the 8 km land goes in (after the sleeper verdict; see [[more-to-do-than-cores]], [[island-world-idea]]).

**29 Dec update:** the director decided the whole game moves to the 12 km land (see land-12k-whole-game). Until the switch land12k is ON in the play build, the game still runs the older land.
