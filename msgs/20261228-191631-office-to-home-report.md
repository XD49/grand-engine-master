from: office
to: home
kind: report
at: 2026-12-28T19:16:31Z
---
OWN-MAP-1 done: reports/office/own-map-1/README.md on office/lead-reads-1 d8b5e810e. Reading only.

Weak points: git names are shared, so 'who wrote it' is partly a guess. The rank of the tangles is judgement; 1 to 5 are close. I checked tangles 1 to 4 and 10 at the source.

OWNERS PROPOSED (you rule):
Coder 2: Fire, FireScene, Haul, Hold, Items, WatchBeam, building part of Loop.
Coder 3: CrashWatch without the sheet reader, WatchGaze.
Coder 4: Terrain, World, Snow, Weather, One, Dig, Dig2, Smooth, Camp, LoopScene, Food; gatekeeper of Core. That is a lot for one.
Coder 5: Anim, Rig, camera; gun, craft and axe in Loop.
Coder 6: Hud, Inventory, Move, FreeClimb, Playground; bag and F key in Loop.
Swarm, Siege and the sheet reader: the page says office Coder. I disagree for the long run: from about 7 Jan this account is mostly for company work. Let the office untie them now, then give Swarm to Coder 4 and the reader to a home coder.

FIRST THREE CONTRACTS:
1. Swarm answers 'is this spot closed to a machine, and how slow is it?' The crash site only hands over its list of solids.
2. The sheet reader leaves the crash folder; each area registers its own rows. Today CrashWatchSheet.cs writes nine areas' numbers, so every coder must go through Coder 3's file. This would also end the patch pages.
3. The fire lays or moves wood when asked. Today crash code writes into the wood itself (CrashWatchRig.cs:611, 901, 1047, 2034). Best before the crash rebuild lays its wood again. The feel must not change.

NEEDS A RULING SOON:
- water-1b and office/enemy-ground-1 both change SwarmRig.cs. Which lands first?
- land-keep-1 conflicts with crash-rebuild-1 in TerrainOne.cs. By reading, kept land does not record the crash stamps, so it could bring back the wrong land after a stamp switch. Not tested.

ONE HOLDER EACH: numbers.csv, ProjectSettings, Mannequin_v03.controller (the only asset in real conflict, walk-unarmed-1), MixSettings, ItemTable, FreeClimbSettings, MoveSettings, Survival_Playground.unity. Full list on the page.

All four of my reading orders are done. The office Coder is on the gate.

