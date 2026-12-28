# Decided and built? Files I to Z

Checked against origin/survival/sleeper-1, tip 3ef998a2c. By reading code only: nothing was run.
Paths are under GrandEngine/Assets/_Survival/ unless said.
"Play build" = Survival_Loop opened by the menu GE > Play the sleeper world. That menu throws four switches (Loop/Editor/SleeperStart.cs:23-28), so CrashWatch, WatchBeam, WatchGaze and WorldPlayer are live.
"Crash code" = CrashWatch or CrashLayout. "Liked" = something he has played and liked.

## BUILT

Body and moving
- B1. Dive about 3 m, jump, climb a ledge up to 1 m. 19 Dec, siege-play-1-verdict-12-19. Move/MoveAct.cs:28, added by MoveRig.cs:99. Ledge is 0.35 to 1.1 m.
- B2. Walk and run 1.45 times faster. 16-17 Dec, playground-verdict-12-16. numbers.csv player.walk 1.5, walk_x 1.45.
- B3. He walks up to 60 degrees. "I like this approve and keep". 28 Dec, liked-is-locked. numbers.csv climb.from_deg 60.
- B4. Own trail is easier, each pass packs it further. 25 Dec, trail-packs-each-pass. Move/MovePack.cs:47-62, passShare 0.55 (Move/MoveSettings.cs:168). Trail gate merged in fcde25bb2.
- B5. His feet and the machines' feet mark the snow. 24 Dec, sleeper-play-1-12-24; approved 28 Dec. Loop/WorldFeet.cs, Core/SnowPrints.cs, Swarm/SwarmLife.cs:537-545.
- B6. He floats and swims at the surface, never walks under water. 26 Dec, swimming-and-current (step A). Core/Walker.cs:87-100. Step B: see N14.
- B7. Thin ice warns, then breaks. "Keep it. I want the ice and water to be true to itself". 26 Dec, swimming-and-current, ice-and-wet. Terrain/ThinIce.cs, made by Terrain/TerrainOne.cs:176. liked-is-locked says he has not judged the creak yet.

Pack and items
- B8. 40 places: 10 on the bar + 30. "Yes to 40". 23 Dec, inventory-direction-12-16. Loop/LoopSettings.cs:67-68. Stack limits: CarrySettings.asset through LoopInventory.StackOf.
- B9. Magazines lie in the pack as items; tap tops up to 6, hold takes more. 25 Dec, magazines-in-the-pack. CrashWatch/CrashWatchMags.cs; numbers.csv rifle.most_spare 6. That row is the top-up number, not a cap.
- B10. The gun is found, not in his hand. "should we pickup the gun on the ground somewhere ?" 24 Dec, sleeper-play-1-12-24. CrashWatchMags.cs:19 RifleInHull = true.
- B11. F does not throw; Q puts down, G throws. 19 Dec, loop-play-verdict-12-19. Loop/LoopInventory.cs:122-130.
- B12. A dead man's coat is worn at once, +3. "yes agree". 23 Dec, wreck-finds-decisions. CrashWatch/CrashWatchSearch.cs; numbers.csv cold.coat_c 3.
- B13. The bench makes full clothes, +6, from coat + 3 cloth. 23 and 25 Dec, wreck-finds-decisions, radar-and-charger. Camp/FrozenDead.cs:88,162; CrashWatch/ClothesTeach.cs; numbers.csv cold.clothes_c 6, clothes.cloth 3.
- B14. Scarf, gloves, goggles are cut. 23 Dec, wreck-finds-decisions. None in the code.

Fire and wood
- B15. Fire warmth is strong near, then ends where the light ends. 19 Dec, loop-play-verdict-12-19. Fire/WoodFire.cs:107-108, 740-744.
- B16. Wood he lets go by a fire is a free body. "Yes, free wood". 28 Dec, wood-is-physical-no-snap. CrashWatch/CrashWatchSettings.cs:113, CrashWatchRig.cs:629; commit 6c7cab6e4. LIKED: do not change.
- B17. The wind breaker (snow domes) by the crash fire is gone. "this funky looking thing". 24 Dec, sleeper-play-1-12-24. CrashWatchRig.cs:176-200 (startBankOff).
- B18. Crash fires die at different times. 22 Dec, story-v5-rebel-crash. CrashWatchSettings.cs:20, 93-94.

Weapons
- B19. The axe hits everything in its arc and hurts machines. 19 and 28 Dec, weapon-slots-direction, liked-is-locked. CrashWatch/CrashWatchPatrol.cs AxeHook / AxeOnMachine.
- B20. Steel protects: no shot and no machine through the hull. "No, steel protects". 28 Dec, one-solid-shape. CrashWatchPatrol.cs SteelBetween, WreckBlocks, RocksBlock.

Raid and sleeper
- B21. A core pulse calls the Watcher, and that starts the raid. 20 and 23 Dec, story-v5, one-body-one-world-first. WatchGaze/GazeCalls.cs:42-57, Swarm/RaidClock.cs.
- B22. The raid goes on when the fire is out. 23 Dec, the-watcher-idea. RaidClock.cs:8-9.
- B23. He can get free: out of the light, wanted falls, the raid stops sending. 20-25 Dec, story-v5, raid-never-ends. WatchGaze/GazeRig.cs:171-175.
- B24. Fire out stops the thaw (held, not lost). 19 Dec, siege-play-1. SwarmSleeper.cs.
- B25. A few hunt him (12), few bite at once (3), the rest go for the fire. 19 Dec, siege-play-1. numbers.csv swarm.hunters 12, swarm.biters 3; SwarmLife.cs:213-237.
- B26. A charger that crashes is stunned; its charge keeps its line. 19 Dec, siege-play-1. SwarmBreaker.cs:29-30, 290-296.
- B27. A few sleepers, no marker, 300 to 600 m out. 24 Dec, sleepers-many-and-respawn. CrashWatch/CrashWatchSleepers.cs; numbers.csv sleeper.count 3. Coming back: see N6.
- B28. Machines do not walk through rocks. 24 Dec, sleeper-play-1-12-24. CrashWatchPatrol.cs RocksBlock; SwarmRig.cs:114.
- B29. Patrols come and go by distance from him, out of his sight. 28 Dec, liked-is-locked. CrashWatch/CrashWatchOwnJob.cs:126-151; numbers.csv patrol.spawn_min_m 60, spawn_max_m 120, remove_far_m 150.
- B30. Night danger = more patrol visits. 24 Dec, night-siege-rule. numbers.csv patrol.night_visits 3; they look at fires (CrashWatchOwnJob.cs:7-19).

Watcher light
- B31. White light only; 6 m pool only on lock; one-sided with shadows; strength 4. "Yes this is the light I want." 24 Dec, the-watcher-idea. WatchBeam/WatchBeamSettings.cs; GazeRig.cs:180-183.
- B32. The world dims only while the gaze is on him. "Agree with A". 23 Dec, the-watcher-idea. WatchBeamSettings.cs foundDim 0.45; GazeRig.cs:182.
- B33. The Watcher sees through fog. 25 Dec, the-watcher-idea. GazeRig.SightFree asks solids only, no fog.

Sound
- B34. Two pulse files in turn, endless rise in place of the siren, core energy loop, breath in. "I think the raid sound is done". 25 Dec, sound-cinematic-big. Swarm/SwarmSleeper.cs:583-720 (RaidSound); files in CrashWatch/Resources/RaidSound.
- B35. The blast is the last beat; then ringing and 8 s of silence. 25 Dec, sound-cinematic-big. SwarmSleeper.cs, SilentS = 8.

Screen and numbers
- B36. No debug text; tests behind F12. 25 Dec, one-proper-world. Hud/World/WorldHud.cs, OldHud.Tests.
- B37. HUD look and places: metal life bar bottom left, item bar flush on the bottom edge, gun at the right, item pictures. 23-24 Dec, ui-ammo-and-stamina-picks. Hud/Resources/HudLook.asset (bar y 1005 + height 75 = 1080).
- B38. Stamina glass by his hands, amber warmth bar, weather ring on top, Watcher halo, small states. 24 Dec, ui-ammo-and-stamina-picks. Hud/Top, WorldHud.cs.
- B39. One balance sheet the game loads, with a red band when it does not. 24 Dec, one-balance-spreadsheet. CrashWatch/CrashWatchSheet.cs, numbers.csv.

Start
- B40. Start at the crash, 20:00, dark, axe near, crew bodies to search. 19-20 Dec, story-v5. numbers.csv start_hour 20; CrashWatchSettings.cs:129-133; CrashWatchRig.cs:1953.
- B41. Start day -6 without warm clothes, clothes +6. "let's see from there". 19 Dec, loop-play-verdict-12-19. numbers.csv world.day_air_c and the check row check.day_felt_c -6; cold.clothes_c 6.
- B42. Wood falls when the snow under it is dug or melts. 28 Dec, wood-is-physical-no-snap. FireScene/WoodFireRig.cs; mended in commit 1a8f881de, which is on the play build. LIKED: do not change.
- B43. Wind steals heat and eats wood unless blocked. "Approved". 18 Dec, play3-newsite. Fire/WoodFire.cs:73, 122-127; the sheet turns it on: numbers.csv fire.wind_eats 0.25, fire.wind_heat_ms 10.

## PARTLY

- P1. Pack weight limit. "Valheim carry weight is 300.. maybe like 500". Over 500: slow walk, no run, no jump, no dodge, no stamina back; top 600; climbing costs double. 23 Dec, inventory-direction-12-16.
  In: weight is counted and the too-heavy sign shows (Hud/World/WorldHud.cs:142-143, 196).
  Missing: nothing happens to him. The rules live only in Playground/Pack/PackLoad.cs and PlaygroundPack.cs. CrashWatchSearch.PackTakes is set only by probes.
  Small to a day. Not crash code. Changes walking, which he likes, but only over 500.
- P2. The raid ends only by escape or death. 25 Dec, raid-never-ends.
  In: no "raid won"; it ends on free or on death (RaidClock.cs End, Dead).
  Missing: waves stop after 9 (RaidClock.cs: "Wave >= Waves" returns; its header says the chase waves are not here).
  THE NOTE SAYS WAIT: "no code change to the raid end now", until he has played the combined world.
- P3. Blizzard and trees help hide him. 23 Dec, the-watcher-idea.
  In: crouch, rock and hull hide him; the "seen poorly" state and its numbers exist (GazeRig.cs:61, 170-173).
  Missing: nobody sets GazeRig.Poorly (searched: "Poorly", "PoorAt", "SeenPoorly"), so weather never counts. A tree trunk may block the line only if it has a collider.
  Small. In WatchGaze, not crash code.
- P4. Enemy drops. 19 and 25 Dec, weapon-loot, raid-fog-brute-drops. "Even when search corpse the item should drop to the ground first".
  In: a kill sometimes leaves machine scrap, taken by walking over it (SwarmLife.cs:42, 510-532). The sleeper's box gives magazines when he stands by it.
  Missing: ammo drops; a light on each drop; colour and name; searched bodies drop things on the ground first (search gives straight to the pack); crash ammo cases still need F. Machine scrap has no use yet.
  A day or more. Search part is in CrashWatchSearch.cs = crash code.
- P5. Water works on everybody. 23 and 26 Dec, realistic-world-free-player, swimming-and-current.
  In: machines keep out of open water; the charger wades slowly (SwarmBreaker.cs:26, 299).
  Missing: water kills small machines. That is only in Loop/IcePlay/IceField.cs, which only the ice test scene has.
- P6. HUD: injectors above the gun with a countdown. 23 Dec, ui-ammo-and-stamina-picks.
  In: drawn by Hud/HudParts.cs:80-92.
  Missing: WorldHud never gives it a number, so it is not shown. Using an injector is not in the play build either (N7).
- P7. Wreck and first craft. 20 Dec, scrap-and-raw: "BENCH FIRST, WEAPON SECOND", wreck gives metal.
  In: a bench built by hand from thin dead wood, before clothes (Loop/LoopCraft.cs).
  Missing: wreck metal, a gun made at the bench, components from machines.
  Bench from 6 metal is on survival/craft-slice-1 (8ac2f858c), not merged. Touches crash code.
- P8. Snow changes are part of the save. "do it". 16 Dec, snow-saved-to-disk.
  In: changed pages can be written and read (Core/GroundData.cs Page.Write/Read; One/OneSave.cs WriteWorld), by the debug keys Alt+F5 / Alt+F9.
  Missing: a real save game. Writing pages to disk as he walks away: not found.
- P9. Tier sleepers: the first sleeper is a charger. 25 Dec, one-proper-world.
  In: one charger comes in the raid (numbers.csv sleeper.chargers 1, raid.charger_wave 8).
  Missing: the sleeper itself is still the plain block, not a charger in ice (SwarmSleeper.cs header: grey box in an ice shell).
  Art was put on hold by him the same day, until he plays the weak point at the back (N3).

## NOT BUILT

A. Code exists on a side branch, not merged
- N1. Normal walk without the gun. "Asks for a normal walking animation". 24 Dec, sleeper-play-1-12-24.
  Searched: unarmed, noGun, HasRifle in Anim/Mix and Rig; branch names in the log. Nothing on sleeper-1.
  Branch survival/walk-unarmed-1 (ea3c65c75), 3 commits. Small to join, but old (24 Dec). Not crash code. Touches how his body moves.
- N2. While watched the view closes to about 60 m, the spawn ring moves out past it, and spawn follows the light. "Agree to all." 24-25 Dec, raid-fog-brute-drops, sleeper-play-1-12-24. A TRY behind a switch.
  Searched: fog in WatchGaze, WatchBeam, Weather, Camp; LandAt in Swarm. Waves still come 40 to 55 m round the SLEEPER (RaidClock.cs Send; numbers.csv raid.spawn_near_m).
  Branch survival/raidlight-1 (d8aa806d0), 9 commits, off by default. Changes RaidClock.cs. Not crash code (one probe file is). Touches the raid he called fun.
- N3. Charger weak point at the back, behind a switch, for him to play. "I actually want the core to be at the back more." 25 Dec, radar-and-charger.
  Searched: vent, weakPoint, back. The vent is on the front (SwarmBreaker.cs:104, z +).
  Branch coder4/charger-back-1, 3 commits. Small. Not crash code. The design itself is not final: he wants to play it first.
- N4. Machines pile up to climb, a try behind a switch. YES 25 Dec, one-proper-world.
  An older pile switch is on sleeper-1, off (SwarmRig.cs:42 pileOn = false; no asset turns it on).
  Newer branch survival/swarm-pile-1, 2 commits, off by default. Small. Not crash code.
- N5. Full-screen map on M: black, many contour lines, fires as glowing points, frost line, range grows with gear; he can walk under it. 23 and 25 Dec, ui-ammo-and-stamina-picks, map-heat-points, radar-and-charger.
  Searched: KeyCode.M, mKey, minimap, contour, radar, FullMap. Only a tool map (Terrain/TerrainMap.cs).
  Branch survival/map-1 (50a5da7dc), 3 commits, off by default. A day to join. Not crash code.
  I did not check which of these points the branch has.
  Small radar in the toolbar grid (25 Dec, replaces "no minimap"): no code on any branch by commit words.

B. No code found for the play build
- N6. Sleepers come back at a new place. 24 Dec, sleepers-many-and-respawn. "respawnable since we cant have these running out".
  CrashWatchSleepers.cs header: "Coming back is NOT built". Place() is ready to be called again. About a day. In the CrashWatch folder = crash code.
- N7. Food: eat tins hot (warmth + stamina + health) or cold (weaker); no hunger bar. "I agree with the food as in general concept". 23 Dec, wreck-finds-decisions.
  Searched: FoodRules, FoodHud, FoodSettings: used only by Food/ and Playground/. Tins can be found but not eaten. Same for using an injector. A day (join from the playground).
- N8. A thrown flare pulls machines. "Yes". 23 Dec, wreck-finds-decisions. Searched: flare, lure. Only a word in the finds list (CrashWatchSearch.cs:16 says it does nothing). About a day. He said drop it if it feels like the flashbang.
- N9. Flashbang against the Watcher, at most 2 carried. 23 Dec, the-watcher-idea. Searched: flashbang; no code, no branch. The eye can already be blinded (GazeRig.cs:82), today only by the core's blast and a test key. About a day.
- N10. Binoculars, with a read-out; scan read-out on sleepers and loot; tracking boxes on lock. "I agree to all 4". 24 Dec, nomiad-interface-reference, sleeper-play-1-12-24. Searched: binocular, scan, tracking. A day or more. A look study was ordered, not code.
- N11. A big, tougher swarm one, 1 in 5, that drops an item. "Agree to all." 25 Dec, raid-fog-brute-drops. Searched: big, brute, elite, marked in Swarm. A day or more; the note wants drawings and a page first.
- N12. Dead machines stay after the fight. 26 Dec, story-holy-foundry. They sink after 8 s (SwarmRig.cs:49 corpseS = 8, room for 384). The count study is on survival/corpse-count-1 (says plan on 800). Staying longer: small to a day, frame cost not known. Hauler at night and scavenger robots: more; no code.
- N13. Tumble down a slope: softer on gentle slopes, hurt by speed and by drop height. 27 Dec, one-building-kit.
  Today a tumble costs him NOTHING in the play build: only Playground/PlaygroundFreeClimb.cs:46 listens to Tumbled; Camp/FallHurt.cs:35 listens to Fell only. The number made is by height, not speed (FreeClimberSlope.cs:339-346). The log says the same (add 477).
  Small to a day. Not crash code. Touches climbing ("approve for now").
- N14. Water step B: swimming costs stamina, going under, current carries him and things, drops the log or core. "I agree with all". 26 Dec, swimming-and-current. Searched: drown, current in Core/WaterSettings.cs. Branch survival/water-1b (b13283119), not merged. A day.
- N15. Break ice on purpose, ice grows back, other bodies weigh on ice. 22-26 Dec, ice-and-wet. Only in Loop/IcePlay/IceField.cs (test scene). More than a day.
- N16. Falling stone, then oil. "Agree". 23 Dec, realistic-world-free-player. Searched: RockFall, FallingRock, oil. More.
- N17. The Watcher is a light tower on the summit; the humanoid is its smaller keeper. "Yes tied as keeper". 25 Dec, the-watcher-idea. Code still has the 1000 m figure (CrashWatchSettings.asset heightM 1000). Crash code. The note says not before he has played the combined world.
- N18. Scouts: walk to big fire, gunfire, buildings; if not killed in time they call the Watcher. 19-20 Dec, story-v5. Searched: scout. Patrols do look at fire and shots (B30) but never report. More than a day.
- N19. F12 test mode for raid and escape with start points. 25 Dec, raid-never-ends. Searched: start point. To be built after the combined world is played.
- N20. One raid curve: the level sets how much, the place sets which machines, each action has its own start level. 25 Dec, raid-never-ends. There is one wave table. "No code change now".
- N21. Guns: other types than the rifle, two guns + axe, mods, 8 levels, rarity Worn/Normal/Rare/Special/Unique, skill levels, special guns. 19-20 Dec, weapon-loot, weapon-slots.
  Frames and mods exist (Loop/GunPlay/LoopGun.cs) but the play build sets RifleOnly = true (CrashWatchPatrol.cs:198). No rarity or level code. night-siege-rule (24 Dec) makes the rifle the first gun, so this may be right for now. More.
- N22. First craft ammo: 1 powder + 1 metal = 45 rounds. 23 Dec, wreck-finds-decisions. Powder tins can be found (CrashWatchSettings.cs:137-141) and have no use. Needs metal (P7).
- N23. One building kit for world and player; foundation block; stone and steel walls; rail on the ground; sniper towers. 23-27 Dec, one-building-kit, military-painted-metal. Searched: foundation, rail, SniperTower, quarry, pickaxe. Much more. Block study waits by his word.
- N24. Wreck cut up with the axe; new cold wrecks over time. 20-22 Dec, story-v5, scrap-and-raw. Searched: cutWreck, WreckCut. More. Crash code.

C. Code exists, but not in the play build
- N25. Wood rules: split a log into sticks, shave kindling, bench from sticks. 18 Dec, wood-and-building-rules. Loop/LoopWood.cs is added only when LoopRig.buildPlayRules is on (LoopRig.cs:71). It is on only in the build test scene and the playground. A switch, but it changes wood he likes.
- N26. Building: self-shaping 1 m walls, columns, beams, floor, roof, B to place. 18-19 Dec, wood-and-building-rules, siege-play-1. Loop/Grid/GridBuild.cs is added only by editor tools for other scenes. Not in Survival_Loop.unity. A day or more.

## NOTE AND CODE DISAGREE

- D1. [CORRECTED 29 Dec: no clash. His 25 Dec decision in first-gun-rifle-and-restart replaces this note; the code is right.] Death. story-v5 (19-20 Dec): "no run ending", he comes back at his last bed or the first place, and all his gear lies where he fell; weapon-loot says guns stay on the body.
  Code: the whole world is loaded again as at the first wake-up (CrashWatch/CrashWatchRestart.cs:12-13, 289-329). Nothing lies where he fell. LoopSettings.asset has dropOnDeath 0. No bed code.
  The code's comment gives this rule to the Lead (25 Dec). I found no word of his that changes the old decision. Crash code.
- D2. The axe wears out and breaks (Loop/LoopCraft.cs:16, axeDurability). weapon-loot 11 says "Guns do not wear out", and 10 puts the axe "inside the weapon system". Whether "no wear" means the axe too is not said.

## UNSURE

- U1. Swarm size. siege-play-1 (19 Dec) decided most alive 80, hunters 20, biters 5. The code has 40, 12, 3 (numbers.csv). The log says the Lead's FIRST-RAID-1 preset changed them on 20 Dec. I did not find his own words for the new numbers. He played the raid with the new ones and called it fun.
- U2. Night gets cold faster, about half by 20:00 (19 Dec, loop-play-verdict). The start is now 20:00, so the old curve may not matter. Not checked.
- U3. Hint on the buried box (19 Dec). The code is in Camp/Expedition.cs. I did not settle whether the box is laid in the crash world.
- U4. View about 1 km, fog closes it (18 Dec). The log says 850 m on purpose. Not measured.
- U5. Wall look: less contrast by day, own column texture, 64 px per m (23 Dec, military-painted-metal). Walls are not in the play build, so there is nothing to see there.
- U6. Halo ring on enemies only, no written words in the world (26 Dec, story-holy-foundry). An art rule. No break seen in code; models not opened.
- U7. Hideable body zones (20 Dec, modular-character-equipment). Not looked for in the model.
- U8. HUD top part and stamina glass (B38): code and pictures are there. I did not see the screen.

## FILES

With a fitting decision:
ice-and-wet-decisions-12-15, inventory-direction-12-16, liked-is-locked, loop-play-verdict-12-19, magazines-in-the-pack, map-heat-points-and-contours, military-painted-metal, modular-character-equipment, night-siege-rule, nomiad-interface-reference, one-balance-spreadsheet, one-body-one-world-first, one-building-kit, one-proper-world, one-solid-shape, play3-newsite-verdict-12-18, playground-verdict-12-16, radar-and-charger-answers-12-25, raid-fog-brute-drops, raid-never-ends-escape-gym, realistic-world-free-player, scrap-and-raw-materials-talk, siege-play-1-verdict-12-19, sleeper-play-1-12-24, sleepers-many-and-respawn, snow-saved-to-disk, sound-cinematic-big, story-holy-foundry, story-v5-rebel-crash, swimming-and-current, the-watcher-idea, trail-packs-each-pass, ui-ammo-and-stamina-picks, weapon-loot-decisions-12-19, weapon-slots-direction, wood-and-building-rules-12-18, wood-is-physical-no-snap, wood-stack-and-cutting-proposal, wreck-finds-decisions.

A decision, but about later stages, with nothing to check in this build:
- reach-number-12-16: heat gear = plus degrees. Coat and clothes do this (B12, B13).
- stage-unlock-is-a-boss: bosses unlock stages. No boss code.
- two-tracks-up-and-out: up = cold, out = harder enemies. Air gets colder with height; no enemy rings.
- thaw-siege-design: one named part per enemy, cores per tier. No code in the play build.

Skipped by the order (crash rebuild, 12 km world, biomes):
island-world-idea, landmark-variety, landmarks-built-in-layers, landmarks-shape-the-land, low-biome-geyser-idea, start-camp-dead-tree-forest, world-cap-5km-no-recentre, wreck-different-every-seed.

Read, no fitting decision (older than 16 Dec, talk only, team, process or art method):
index-archive, inventory-and-campfire, lab-gym-game-workflow, lead-decides-then-presents, lead-token-management, leagues-idea, lock-then-build, look-before-sending-stills, machine-ecology-idea-12-15, main-loop-subnautica-first, main-pov-third-person, map-procedural-ground-handmade-places, master-is-alone, material-downloads-no-ask, mesh-budget-rules, milestone-1-loop, milestones-are-fun-checks, mood-beyond-the-fog, more-to-do-than-cores, mountain-legends-direction, narrative-idea-dieselpunk-warzone, need-loop-automation-late, new-way-to-plan, next-mechanic-ideas-12-14, night-queue-12-06, night-queue-12-07, no-comic-gauges, no-one-waits-on-lead, office-decisions-not-applied, office-pc-work-account, old-code-deletion-approved, one-combiner-mechanics-elsewhere, one-long-world, pa-personal-assistant, pack-is-a-kin-corpse, pc1-bot-runs, physics-hold-idea, physics-limits-benchmark, planning-only-until-reset, play-2-feedback-12-09, play-3-feedback-12-09, play-twice-a-day-9-11-dec, player-character-first-draft, playground-standard, proper-before-director-plays, proximity-crafting-and-camp, ps2-art-style, realistic-movement-greybox-body, rebuild-progress, relic-build-state, ring-1-slice-approved, roadmap-is-the-spine, sandbox-building-direction-12-19, side-mechanic-layers, sleep-and-blizzard-open, sleeper-hints-next-zone, snow-approved, snow-drift-three-layers, stamina-verdict-and-next-12-14, story-tone-silent-hill, storyline-v04-in-flight, storyline-v07-spine, survive-one-night-goal, swarm-boss-idea, systemic-game, team-agents-proposal, team-structure-m1, terrain-direction-12-14, terrain-method-research-12-15, texture-every-light-area-explains-itself, token-save-week, train-system-approved, two-sides-war, ui-parked-12-06, ultimate-board-sheet, valheim-world-size, video-mocap-reference, watcher-is-not-a-destination, weather-system-approved, week-plan-5-11-dec, world-map-ideation.
