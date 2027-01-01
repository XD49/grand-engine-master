# Every wind in the game today, and who owns it (1 Jan 2027)

For the director's "one force in the game". A LIST ONLY: nothing here was changed. Gathered by reading code and assets in this worktree
(`GrandEngine/Assets/_Survival`); nothing was run. Owners from `OWNERS.md` (29 Dec).

## Short answer
- **There is one live world wind already.** Direction = `SnowRig.WindDeg` (`Snow/SnowRig.cs:62,71`). Speed = `SnowRig.Weather.WindMs`
  (`Snow/Felt.cs:57,70-79`). Almost all play code reads these two.
- **It is the same everywhere.** Only the cold and the fire lower it by place, each with its own shelter rule.
- **Direction never changes with the weather.** The camp sets it once per land (blowing from the land side); after that only debug keys or a save turn it.
- **Speed** = the weather row's wind + `WindAdd`. In the loop scenes the night rule writes `WindAdd` every frame (day 1.2, dusk 0.5, night 6 m/s), so a
  blizzard night blows 6, not the blizzard row's 15.
- **Winds that do NOT follow it:** the terrain's own wind field (per seed), the born snow (fixed 12 m/s), the crash's snow, the falling snow's own gusts,
  the unused `WeatherSim`, and my own fixed relief direction.
- **Nothing pushes a body.** Wind only slows walking. No downwash or rotor wind exists anywhere.
- **Six shelter rules exist and can disagree** (below).
- **Nothing outside `Look/Forest` reads my field.** The lees I draw are look only today: cold, fire and drift do not know them.

## Six shelter rules
1. Cold and fire: `SnowRig.Rays` (`Snow/SnowRig.cs:326-358`): 5 rays over +-40 deg upwind, 24 m, two heights; walls from `ExtraWalls`.
2. Snow drift: `Core/DriftRules.cs:226-249`: horizon 22 m, windward boost.
3. Forest: a flat share by place, no direction (`Camp/ForestWood.cs:53`).
4. The fire's cobble ring (`FireScene/FireRocks.cs:44-66`).
5. `WindField` / `WindBlock` in Look/Forest (look only; reads the same wall list as rule 1).
6. Land facts, when the land is made (`Terrain/LandGeo.cs:54,93-96`).

The fire takes the larger of 1+3, 2 and 4. Full shelter leaves a fire 0% of the wind but a body 15% (`shelterCut` 0.85).

## Seams already waiting for a wind that differs by place (nobody feeds them)
- `FireScene/FireWind.cs:20-30` `FireWind.At(place, home)`: only its `World` source is set.
- `Fire/WoodFire.cs:519` `WindHook`: set by nobody.
- `Terrain/TerrainSettings.cs:290` `windBend` 0.7: meant to bend the live wind to the terrain's field; no reader found.

## Things that will break with two players or a turning wind
- `CrashWatch/CrashWatchRig.cs:1856` rewrites the WORLD's night wind by ONE player's distance from the crash (2 m/s in the start zone).
- `Camp/WindShelter.cs` `BodyShelter` and `Quiet` are static: one player only.
- Many things are laid once along the wind at the start (camp, frozen dead, rock bank, loop props). If the wind later turns they do not move.
- The falling snow's gusts (up to 35%, and 18 deg of turn) exist only on screen: sound, cold and fire never feel them; my gusts are a third, separate set.
- Likely mismatch, seen in code, not checked in play: a wood fire behind a wall burns as sheltered, but its flames and smoke lean by the OPEN wind
  (`FireScene/WoodFireRig.cs:672`).
- Wind sound in a blizzard follows the weather KIND on a timer, not the speed (`Camp/LoopSfx.cs:80-86`).

## The table
| Place | File:line | What wind it uses | Follows the world wind? | Owner |
|---|---|---|---|---|
| World direction | Snow/SnowRig.cs:62,71 | one bearing | IS the origin | Snow, Coder 4 |
| World speed | Snow/Felt.cs:57,70-79 | weather row + WindAdd | IS the origin | Snow, Coder 4 |
| Start wind from the land | Camp/CampRig.cs:69; Terrain/LandSide.cs:11 | sets direction until the camp is planted | writer | Camp/Terrain, Coder 4 |
| Day/dusk/night speed | FireScene/Night/NightScene.cs:159-179 | 1.2 / 0.5 / 6 m/s, sheet rows | writer | FireScene, Lead holds |
| Hard-weather gusts | FireScene/Night/NightScene.cs:228-236 | noise 3 +- 3 m/s | writer (off in the loop) | FireScene, Lead holds |
| Starter mild | Snow/SnowRig.cs:125-131 | constant 2 m/s | writer | Snow, Coder 4 |
| Start-zone night wind | CrashWatch/CrashWatchRig.cs:1856 | 2 to 6 m/s by one player's distance | writer, one player | CrashWatch, Coder 3 |
| Old fire scene's rising wind | FireScene/FireRig.cs:335 | 0 to 7 m/s | writer (old scene) | FireScene, Lead holds |
| Bench wind switch | Loop/BuildPlay/BuildPlayRules.cs:86 | 0 or 6 | writer (bench) | Loop BuildPlay, office |
| WeatherSim | Weather/WeatherSim.cs:84-89 | own speed, gusts, veer | NO (unused) | Weather, Coder 4 |
| Terrain wind field | Terrain/ValleyMap.cs:923 | own direction + share, per seed | NO | Terrain, Coder 4 |
| Tree snow mounds | Terrain/DeadForestView.cs:93,118 | lee side of the terrain field | NO | Terrain, Coder 4 |
| Litter under trees | Camp/ForestLitter.cs:72 | lee side of the terrain field | NO | Camp, Coder 4 |
| Item placing | Items/LandFacts.cs:61; ItemPlacer.cs:308 | terrain field's share | NO | Items, office |
| Land-facts shelter | Terrain/LandGeo.cs:54,93 | 3 bearings, seed | NO | Terrain, Coder 4 |
| Born snow, valley | Core/ValleyGen.cs:169 | toward 90, 12 m/s, fixed | NO | Core, Coder 4 |
| Born snow, old World scene | World/BornSnow.cs:12; SurvivalWorld.cs:188 | from 285, 12 m/s, fixed | NO | World, Coder 4 |
| Crash snow and layout | CrashWatch/CrashLayout.cs:56,131,166 | land-side direction, fixed 12 m/s | partly | CrashWatch, Coder 3 |
| Live snow drift | Snow/SnowRig.cs:160,181,201; Core/DriftRules.cs | world wind, own shelter | yes | Snow/Core, Coder 4 |
| Wind chill | Snow/Felt.cs:13-50 | world x height x shelter | yes | Snow, Coder 4 |
| Shelter rays | Snow/SnowRig.cs:312-358 | world direction | yes | Snow, Coder 4 |
| Forest shelter | Camp/ForestWood.cs:53 | share, no direction | n/a | Camp, Coder 4 |
| Wind on a walker | Core/WalkerEnv.cs:63 | sheltered wind | yes | Core, Coder 4 |
| Old flakes | Snow/SnowRig.cs:427 | world x 0.8 | yes | Snow, Coder 4 |
| Falling and blown snow | Weather/Look/SnowIntensity.cs:87-166,234 | world + own gusts and turn | partly | Weather, Coder 4 |
| Night streaks, `_Wind` | FireScene/LookTest.cs:372-389; AirGlow.shader:85 | world +-15% | yes | FireScene, Lead holds |
| Fog banks | Camp/DayFog.cs:52 | world + slow noise | yes | Camp, Coder 4 |
| Forest look (mine) | Look/Forest/ForestLook.cs:79-85,105 | world; the only feeder of SnowLook | yes | Coder 7 |
| Snow relief (mine) | Look/Forest/SnowLook.cs:24 | toward 90, fixed on purpose | NO | Coder 7 |
| Wood fire burning | Fire/WoodFire.cs:521-523,875 | world x shelter | yes | Fire, Lead holds |
| Fire warmth kept | Camp/WindShelter.cs:73 | wind at fire and at body | yes, one player | Camp, Coder 4 |
| Cobble ring | FireScene/FireRocks.cs:44 | direction only | yes | FireScene, Lead holds |
| Flames, smoke, sparks | FireScene/FireView.cs:432,532 | OPEN world wind | yes, ignores shelter | FireScene, Lead holds |
| Drying steam, soot ring | FireScene/WoodDryView.cs:80; FireSoot.cs:385 | world | yes | FireScene, Lead holds |
| Box steam | Camp/Expedition.cs:116; WorldBoxes.cs:75 | world x 0.5 | yes | Camp, Coder 4 |
| Torch | Loop/LoopTorch.cs:189 | the wood fire's wind | yes | Loop, no named owner |
| Wind sound | Camp/LoopSfx.cs:80-86 | world speed; blizzard by kind | partly | Camp, Coder 4 |
| Walking speed | Move/MoveBody.cs:136; MoveRules.cs:43 | sheltered headwind slows, never pushes | yes | Move, Coder 6 |
| Climb stamina | Anim/Mix/FreeClimb/FreeClimber.cs:225 | body wind (off by default) | yes | FreeClimb, Coder 6 |
| Dead wood falling | FireScene/Night/Deadfall.cs:112 | open world wind, from 14 m/s | yes | FireScene, Lead holds |
| Hidden in a storm | Swarm/Hide/PoorSight.cs:75 | larger of live and night wind | partly | Swarm, office |
| HUD wind | Hud/World/WorldHud.cs:246; Snow/SnowHud.cs:44 | 3 s averages | yes | Hud, Coder 6 |
| Things laid once along the wind | CampRig, FrozenDead, WindShelter, LoopRig, LoopCraft, LoopHaul, IceHost, NightScene, ColdScene | direction at the start | at start only | several |

Particles that ignore wind altogether: breath, quench steam, enemy snow dust, landing puffs, dig crumbs, gun puffs, the snow-throw puff.

## Not verified
- All from reading; nothing run. "No reader" and "never created" rest on a text search of this worktree only (another branch may differ).
- Values from `.asset` files and sheet rows override code defaults; only the quoted ones were checked.
