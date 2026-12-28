# Decided vs built, notes A to H and digits

Play build read: origin/survival/sleeper-1 at 3ef998a2c. Read only. By reading code, not by playing.
"P/" = GrandEngine/Assets/_Survival/. "csv" = Balance/numbers.csv (line number).
How he plays: menu "GE > Play the sleeper world" (P/Loop/Editor/SleeperStart.cs) opens Survival_Loop and turns on 4 things for that Play:
new body (WorldPlayer), crash (CrashWatchRig), Watcher light (WatchBeamRig), gaze (GazeRig).
So items marked "crash world" run in Survival_Loop only through that start line. Pressing Play on the bare scene does not give them.
Words in quotes are the director's. No quote = the note only says he agreed.

## BUILT

B1. Axe = 1 stick + 1 stone, one step, no flake. "rock and wood into X is already enough... It is a game." 18 Dec. first-loop-play-12-18.
  P/Loop/LoopSettings.cs:96 (axeSticks 1, axeStones 1). In the crash world an axe also lies near his wake place (approved 28 Dec).
B2. Tools wear out. 18 Dec. first-loop-play-12-18. P/Loop/LoopSettings.cs:97 (axeDurability 120), wear in P/Loop/LoopCraft.cs, bar on the item icon.
B3. Fist fells a thin burnt tree whole. 18 Dec. P/Loop/LoopSettings.cs:14 (fistMaxButtCm 16).
B4. Tab opens the pack; keys 1-0 choose from the bar; Minecraft mouse handling; "by hand" row on top. 18 + 24 Dec. first-loop-play, board-answers-12-24-afternoon.
  P/Loop/LoopInventory.cs, P/Hud/World/WorldHud.cs.
B5. Bench is placed as a ghost; clicking on it crafts; it shows only the next tier. 16 Dec. crafting-mechanic-12-16, exploration-design-talk-12-16.
  P/Loop/LoopCraft.cs:360-385 (BenchList: SLEDGE, else "nothing more yet"), clothes through P/Camp/FrozenDead.cs:89.
  Craft from wreck metal is a separate later slice, see N3.
B6. Day fog: near fade, long faint tail, end drifts with the wind, rare lift. "I agree. Order it now." 18 Dec. drifting-fog-design.
  P/Camp/DayFog.cs, added by CampRig.cs:53.
B7. Frozen soldiers give the first cloth; clothes are MADE at the bench; lost on death; each soldier has an upright marker.
  "yes frozen soldiers as the source of the first cloths." 18 Dec. frozen-soldiers-first-clothes.
  P/Camp/FrozenDead.cs (:34 marker, :296 rifle stuck upright, :155-172 make and lose), csv 34-35, 65-66 (clothes.cloth 3, without coat 6).
B8. Loop look like Night1. 18 Dec. first-loop-play. P/LoopScene/Settings/LoopTerrainSettings.asset:30-31 (bloom 1.2, exposure 0.55).
B9. No cold rope by day on low ground; colder with height and at night. "Yes, I think you found the solution. Please try this." 19 Dec. free-day-hard-night (start made colder until he has clothes, see B7).
  P/Loop/Settings/LoopNight.asset (dayAirC 0.5, flatAir, night -4 to -14), P/One/Settings/OneSnowSettings.asset:100 (coolPerM 0.06), used by P/Snow/Felt.cs:21.
B10. Camp anywhere with matches. 19 Dec. free-day-hard-night. P/Loop/LoopInventory.cs:131 (key C), start matches 3.
B11. Camera clip rule. "Don't fade the character. But do the rest." 19 Dec. camera-clipping-research.
  P/Core/FollowCameraClip.cs (camClip on; thin things do not block and fade; fast in, slow out; side feelers; snow). Never fades him.
B12. Axe swing also hurts machines and wears the axe. 19 Dec, item 12 approved 28 Dec. gun-play-2-verdict-12-19. P/CrashWatch/CrashWatchPatrol.cs:226-240, csv 55.
B13. First sieges send one breaker. 19 Dec. balance-tiers-coop-decisions. csv 87 (raid.charger_wave 8), 143 (sleeper.chargers 1).
B14. All player animation from Mixamo on the v03 body; plain grey look. "This is the final method." 20 Dec. animation-redo-mixamo, first-raid-verdict.
  P/Rig/PlayerRig.cs:84, started by P/Loop/WorldPlayer.cs (crash world, through SleeperStart).
B15. Aim only while the right mouse is held; body twist has a limit. 20 Dec. animation-redo-mixamo. P/Loop/WorldPlayer.cs:54; P/Anim/Mix/MixSettings.cs:70 (twistMax 70).
B16. Rifle on the back with axe and when carrying; away on tall climbs. 20 + 22 Dec. animation-redo-mixamo. P/Loop/WorldPlayer.cs, P/Anim/Mix/FreeClimb/FreeClimberRifle.cs, MixSettings.cs:142.
B17. Dodge = one running roll in every direction, on Left Ctrl only; Space = jump. 20 + 22 Dec. animation-redo-mixamo, climb-play-verdict. P/Move/MoveAct.cs:116, 158; P/Anim/Mix/MixClimberWorld.cs:136, 226.
B18. Crouch is slower than walk, follows the clip. 20 Dec. animation-redo-mixamo. P/Anim/Mix/MixBody.cs:606.
B19. Axe chop redone with Mixamo. "Please fix axe chopping too. Animation is really bad. Try mixamo ?" 25 Dec. animation-redo-mixamo. AXE-MIX-1 commits are on the branch; P/Loop/LoopCraft.cs:165 names it.
B20. Player speed x1.45; horde walks at his walk; same value in every scene. 20 Dec. first-raid-one-fun. P/Move/Settings/MoveSettings.asset:89; csv 74-75, 72-73.
B21. Fall hurt: 10 health at 2 m, +10 per metre, free under 1.5 m. "10 health for a 2 m drop" (his part; the rest is the lead's shape). 20 Dec. floor-and-structure. P/Move/MoveSettings.cs:128-136, P/Camp/FallHurt.cs.
B22. Last pulse is a blast: kills near, pushes, stuns about 2 s. 20 Dec. first-raid-verdict. P/Swarm/SwarmSleeper.cs:41 (lastBlast true; kill 8 m, push 16 m).
B23. Thaw needs a real flame, embers do not count. 20 Dec. first-raid-verdict. P/Swarm/SwarmSleeper.cs (FireLit).
B24. Swarm pile-climb stays a try, off, old way kept. 20 Dec. first-raid-verdict. P/Swarm/SwarmRig.cs:42 (pileOn false). As decided: he does not see it.
B25. Ammo box at the sleeper, 10 magazines, refills by standing near. "Yes, ammo box at the sleeper". 20 + 24 Dec. first-raid-one-fun, first-raid-verdict. P/CrashWatch/CrashWatchPatrol.cs:129-172; csv 58.
B26. The core's blast blinds the Watcher and breaks the lock. 20 Dec. flashbang-escape-idea. P/WatchGaze/GazeCalls.cs:44, GazeRig.cs:82-87. (Only the core. The carried flashbang: N2.)
B27. Climb play answers of 22-23 Dec: crawl gone; jump 0.51 m, 0.65 s; sprint only from the ground; gap catch; over the edge without the leg push; soft push-off. climb-play-verdict-12-22.
  P/Move/MoveAct.cs:26-27 (0.51 m, 0.65 s); P/Core/Walker.cs:187-203; P/Anim/Mix/MixClimberWorld.cs:174 (GapCatch).
B28. His liked sliders are defaults: shake 0.22, push-off 0.70, over-edge 0.37 s, line 0.63 / -0.26 / 0.32 / 8.19, wall fall C, slope tumble A, get-up B. 23 Dec. climb-play-verdict.
  P/Anim/Mix/FreeClimb/Resources/FreeClimbSettings.asset:10634-10720.
B29. Out of stamina on a wall = fall with damage, warning on the body first. "when we ran out of stamina we should fall not slide down" 23 Dec. free-climb-by-gear. FreeClimberWarn.cs, FreeClimberFallPick.cs. Matters little until he can get gear, see N4.
B30. Walk up to one number, slowed; steeper needs gear; no bare-hand slope climb. "just have it as slow walk. and anything steeper need climbing gear" 28 Dec. climb-play-verdict. csv 77-78 (60 deg, x0.6). P/Anim/Mix/FreeClimb/FreeClimberSlope.cs:12.
B31. Wanted line: old look, thick, no shade, round the ring. "The thick line already make it better so it is okay". 24 Dec. board-answers-12-24-afternoon. P/Hud/Top/HudTop.cs:309-314, fed by WorldHud.cs:228. (Look itself not seen by me.)
B32. Second, amber warmth bar on the HUD. 24 Dec. exploration-and-cold-pillars. P/Hud/World/WorldHud.cs.
B33. Core can be taken only when the ice is fully off. 24 Dec. board-answers-12-24-afternoon. P/Swarm/SwarmSleeper.cs:64, 252. (Ice in four looks: N6.)
B34. "Take the core and run" ends the raid. 24 Dec. P/Swarm/SwarmSleeper.cs (Taken, Escaped), SwarmLeave.cs.
B35. Fire says in words if it lasts the night; no feed key; recounts when things change. "I agree with lead suggestion." 24 Dec. fire-status-and-forecast. P/FireScene/WoodFireLast.cs, WorldHud.cs FireWords. (Tonight's weather: P5.)
B36. First gun = the rifle, lying in the hull; no pistol. "we can have first gun as rifle right away in the crash site" 25 Dec. first-gun-rifle-and-restart. P/CrashWatch/CrashWatchPatrol.cs:198 (RifleOnly).
B37. Death and Alt+R = same world, wake spot, everything fresh. 25 Dec. first-gun-rifle-and-restart. P/CrashWatch/CrashWatchRestart.cs. ("keep the land" from 28 Dec is on survival/land-keep-1, not merged.)
B38. Test keys: Alt+R, Alt+F5, Alt+F9 live, others need F12. 25 Dec. P/Core/ViewOptions.cs:13.
B39. The Watcher's light follows at 2.3 m/s, faster than an uphill sprint. 25 Dec. P/WatchGaze/WatchGazeSettings.cs:19.
B40. No thaw sound. "we can have it as no sound for now". 25 Dec. board-answers-12-25-night. No ice sound wired; blast has none (SwarmSleeper.cs:585).
B41. Core pulse and siren: BOTH answers in this note were replaced the same day. New pulse accepted; "endless rise replaces the siren" (log 365 add 200 and add 211).
  The new ones are in: P/Swarm/SwarmSleeper.cs:581-655 (pulse_3_big / pulse_1_big, rise_loop_slow, energy_loop, blast on the beat). So "siren not built" would be a wrong job.
B42. Low night wind in the starting zone, higher outside. "starting zone should have lower wind as standard" 27 Dec. first-night-fire-and-shelter. csv 13-14 (6 / 2 m/s), CrashWatchRig.cs:1756-1760.
B43. Wake at the first hull, start fire in its lee; fire warmth holds better in wind. 27 Dec. csv 45-46; commit 978068266.
B44. Longer hull fire, other wreck fires last longer, no flakes seen inside the hull, more patrols at night, more to loot near the hull. 28 Dec. first-night-fire-and-shelter.
  P/CrashWatch/CrashWatchSettings.cs:178-180; csv 95 (3 night visits). LOCKED: do not soften.
B45. Log prompt shows at the end he looks at. 28 Dec. first-night-fire-and-shelter. P/Hud/World/WorldHud.cs (EndNearCross).
B46. Machines have their own job, attack only when they see him; fire watcher looks round; one search behaviour for fire and gunshot. 28 Dec. enemy-ai-method. P/CrashWatch/CrashWatchOwnJob.cs; csv 97-126.
B47. Appear 60-120 m, removed at 150 m unseen; later visits bring new ones; at most 9. "lets do around 9 first" 28 Dec. enemy-ai-method. csv 127-130, 135.
B48. Machines obey his ground rules (snow, slope) and go round banks. "every thing slow movement player have enemy should have something similar" 28 Dec. enemy-ai-method. P/Swarm/SwarmRig.cs:58, 196-206, 578; csv 134. (An office audit for gaps was ordered 29 Dec.)
B49. Machines climb walls up to 1.5 m. "Keep it as loose for now." 23 Dec. enemy-must-be-aggressive. SwarmRig.cs:35.
B50. Fewer sticks on the ground, stones common, one fallen thin tree by the fire. 18 Dec. first-loop-play. LoopSettings.cs (fallenCount 1, scatter), CampSettings.cs:45-50.

## PARTLY

P1. The axe must ALWAYS swing, target or not. 19 Dec. gun-play-2-verdict-12-19.
  IN: swings at wood in reach, at a machine in its arc, at ground in reach.
  MISSING: with the crosshair on something out of reach (far ground, far wood) the press is refused: P/Dig2/Dig2Rig.cs:406-408 ("too far"), P/Loop/LoopCraft.cs:165 ("nothing to cut there").
  Part of the refusal was a lead's choice on 25 Dec (AXE-MIX-1). Small. Not crash code. Touches the axe, whose hits he approved 28 Dec: ask first.
P2. A roof keeps snow off fire, stored wood and ground, everywhere. "that is how roof work everywhere" 26 Dec. first-night-fire-and-shelter.
  IN: flakes stop at solids, wind cover (P/Camp/WindShelter.cs, CrashWatchSettings.cs:178).
  MISSING: the rule itself. It is on survival/roof-1 (6eb9fa995), not merged. More than a day (old base). Touches the hull and the locked night.
P3. Camera in tight spaces as a general rule. "Yes fix camera in tight space." 27 Dec. camera-tight-spaces.
  IN: the room rule in P/Core/FollowCameraClip.cs (roomOn). MISSING: the mend on survival/cam-tight-1 (6e76af571), not merged. His verdict on the present camera is open ("let me try first").
P4. HUD states in words of signs: eight states. 24 Dec. board-answers-12-24-afternoon.
  IN and shown in the world: burning, frostbite, wet, too heavy, heated, sheltered (P/Hud/World/WorldHud.cs).
  MISSING: oiled, fed hot, fed cold are drawn but never given, as nothing in the world oils or feeds him. Waits for N1.
P5. Fire words must count tonight's weather. "this should be planable" 24 Dec. fire-status-and-forecast.
  IN: the words, wind as now. MISSING: tonight's wind (TonightWindMs is empty in P/FireScene/WoodFireLast.cs). On survival/fire-words-1 (0416a8b41), not merged.
  Note: later the same day he put the FORECAST tool after the sleeper verdict; until then "the wind as it is now" is right.
P6. Wind grows with height: as now to 20 m, +0.05 m/s per metre to 50 m, then flat. "Agree all." 24 Dec. board-answers-12-24-afternoon.
  IN: an older, weaker rule: +3.3 % per 10 m, at most x2 (P/One/Settings/OneSnowSettings.asset:101-102, P/Snow/Felt.cs:25).
  MISSING: the approved curve. At 50 m up with 1.2 m/s wind: built about 1.4, approved 2.7. Small. Not crash code. Low ground (first 20 m) would not change.
P7. Free climb unlocked by gear. "Unlock by gear." 22 Dec. free-climb-by-gear.
  IN: the climbing itself, on his body (P/Anim/Mix/FreeClimb). MISSING: any way to get gear, see N4.
P8. Colour only on human-made things, loot and machines. "we can high ligh the human made things.. loot.. machine." 28 Dec. colour-marks.
  IN: a teal light on the ammo box (stand-in, CrashWatchPatrol.cs:132). Yellow hull marks are art for the hull rebuild (skip). MISSING: ice blue machines (N5), loot grade colours (N7).
P9. Death of the grey-box look: Watcher with one eye, smooth mask, halo. 20 Dec. first-raid-one-fun.
  IN: Watcher_v04_greybox with eye and halo (P/CrashWatch/CrashWatchRig.cs:2115-2132). MISSING: the v03 face as art.
P10. First sleeper = the four-legged charger, with 3 frozen poses. "I like its mechanic". 24 Dec. board-answers-12-24-night.
  IN: the charger comes in the sleeper raid (csv 142-143, P/Swarm/SwarmBreaker.cs). MISSING: the sleeper itself is a plain block in ice (SwarmSleeper.cs:165), no pose. Needs art.
P11. Food and healing: hot/cold fed, injector 50 health in 2.5 s, carry 2, 15 s apart, 5 s wait after a hurt, no hunger bar. 23 Dec. food-and-healing-system.
  IN the world: injectors are found and carried, most 2 (csv 59-62). No hunger bar. MISSING: using them. See N1.

## NOT BUILT

N1. Using the injector; eating; Fed state; 5 s wait before health returns. 23 Dec. food-and-healing-system. "Maybe like half the health bar in 2-3 seconds".
  Searched: injector, Fed, eat, food. P/CrashWatch/CrashWatchSearch.cs:16 says what these DO is not built. A working version sits in P/Playground/Food (test world, off by default); newer work on coder4/food-2.
  Size: a day. Crash code: no. Liked: health and warmth at the fire, take care.
N2. Carried flashbang from core material, 1 core = about 4. "it is decided". 20 Dec. flashbang-escape-idea.
  Searched: flash, flashbang, grenade, throw. Only the core's own blast blinds. Size: more than a day. Crash code: no. Liked: no. No branch.
N3. First crafting slice: wreck scrap, bench built by hand from metal, warm clothes and ammo at the bench. "approve" 28 Dec (log 365 add 617; from the talk in hauling-one-system).
  On survival/craft-slice-1 (8ac2f858c), 7 commits ahead, not merged; seed 2 had an open fault (F picks nothing up). Size: a merge + that fault. Touches the wake hull's bench spot = crash code.
N4. Climbing gear to find or make. 22 Dec. free-climb-by-gear.
  Searched: Gear, climbing gear, crampon, pick. The switch is set only in P/Playground/PlaygroundFreeClimb.cs (N key). No item. So nothing over 60 degrees can be free climbed in the play build. (Ledge climbs with Space work.)
  Size: small for an item that sets the switch; WHERE it is found is not decided. Crash code: no, unless placed in the wreck. Liked: walk to 60 stays as is.
N5. Machines glow ICE BLUE only (ring, eye, core). "The enemy use only Ice blue for their glowy energy source.." 28 Dec. colour-marks.
  Code is orange: P/Swarm/SwarmRig.cs:999 (eye), SwarmBreaker.cs:77 (vent), SwarmSleeper.cs:152, 181 (core, ring). The Watcher's eye is already pale blue.
  Size: small. Crash code: no. Liked: changes the look, not the behaviour, of machines he has played. No branch.
N6. Sleeper ice in four steps. 24 Dec. board-answers-12-24-afternoon. Searched: iceStep, four, stage. The shell only gets clearer (SwarmSleeper.cs:401). Size: small in code, needs art. Crash code: no. Liked: raid look only.
N7. Drop grades: normal white, rare blue, special gold, unique orange-red. 24 Dec. board-answers-12-24-night. With guns as drops, normal / rare. 19 Dec. gun-building-idea.
  Searched: Rarity, LootGrade, dropColour, GradeColour: 0. No graded loot exists. Size: more. "a bit of" random lines = details later.
N8. Full map on M: whole screen, old circle G, glitchy, warm spots only, no fire icon, cannot walk, game not paused, 80 / 120 / 160 m. "Yes, build from this". 23 + 25 Dec. fog-and-crt-map, board-answers-12-25-night.
  Searched: radar, sweep, mKey: none in play. Built on survival/map-1 (50a5da7dc, +3 commits), switch off by default. Size: merge + switch on (a day with checks). Crash code: no. Liked: no.
N9. Grid building: stone hearth slab, two rings, fence walls that join and stack, windows, crumbling floor (3 m reach), stair block 0.25 m steps, ammo box as a block, cost at the ghost. "agree to all" 19-20 Dec. build-grid-block-idea, floor-and-structure, gun-play-2.
  Code exists (P/Loop/Grid) but no GridBuild in Survival_Loop and nothing adds it: only Survival_GridPlay / SiegePlay / BuildPlay. Size: more. Crash code: maybe (ground at the hull). Only the old lean-to frame (key L) is in the world.
N10. Bench as icon grid in tabs, details on hover. "it should be an array of item icon that categorize in multiple tabs." 24 Dec. board-answers-12-24-afternoon.
  Bench is still a text list (LoopCraft.cs:370). Size: a day or more. Overlaps N3.
N11. Fabric in the wind; torn cloth. 24 Dec: "Order a small test now" = a TEST only, not a decision for the game. cloth-reacts-to-wind. On coder4/cloth-wind-1.
N12. Interesting things in sight 60-70 % of walking time; 20 placeholder kinds in the game now. "We can put it in right now as place holder first". 24 Dec. beat-rule.
  Searched: beat place, K01. On survival/beat-place-1 (+12). Size: a day or more, land has moved since. Crash code: no.
N13. Loot ON cliffs, cliffs free in the land. "Try putting loot on the cliffs." 24 Dec. cliffs-free-loot. No cliff loot found. Terrain has a cliff landform (P/Terrain/TerrainGen.cs:9). Size: more; ties to the new land work.
N14. Mast with lamp and torn cloth; small wreck 80-110 m up; first trip up; two-day trip. 24 Dec. board-answers-12-24-afternoon. Searched: mast, small wreck: 0. Size: more, art + land.
N15. Dead pilot look B: torn-out seat, suit, dull amber light. 24 Dec. Same note. The pilot is the common crewman model (CrashWatchSettings.cs:133). Size: art + small. TOUCHES crash code.
N16. Clothes on the body: mantle with trousers, feet bare, mouth covered; dead under a blanket. 25 Dec. board-answers-12-25-night. No such model in the branch; clothes only change numbers and add a grey wrap (FrozenDead.cs:176). Size: art + a day.
N17. Kindling burn stages. 24 Dec. board-answers-12-24-afternoon. Searched: burnStage, charStage: 0. General charring exists, so I may have missed a part. Size: small + art. Touches fire he likes.
N18. Sleep: no gate, you sleep and may wake to a dying fire. 16 Dec. exploration-design-talk. Searched: sleep, bed, skip night: 0. Old; the permadeath fire around it was replaced 19 Dec. Check with him before ordering. Size: a day or more.
N19. Hauling a body home gives something special; one hauling system for log, body, sledge. "yes I agree that hauling body home give seomthing spacial" 28 Dec. hauling-one-system. Dead machines sink after 8 s (SwarmRig.cs:49). Size: more. The note says: after the crafting slice.
N20. Indoor fire needs a way out for smoke. "burning indoor should consider the ventilation for smoke just like valheim" 26 Dec. first-night-fire-and-shelter. Paper only by the note. Size: more. Touches fire and the hull night.
N21. Signature behaviour per enemy type; new enemy looks (Bare one, Ram, Bearer...). 26 + 28 Dec. enemy-ai-method, enemy-redo. He said: after he has played the own-job behaviour. Not started, rightly.
N22. Elements heat, cold, oil on guns; heat build-up instead of chance burst; full homing with a drawback. 19 Dec. gun-building-idea. Searched: homing, element, heat build: 0. Size: more. Later talk owed.
N23. Balance ladder: health x1.3 a tier, gun x1.7 at tiers 2/4/6, armour at 3/5, co-op scaling. "let's try this number first." 19 Dec. balance-tiers. No tiers and no co-op in the build, only a player list (SwarmLife.cs:131). Size: more.
N24. Vehicles, turrets, one weapon system for all three; engine shown on the vehicle; coal as the proper fuel. 23-24 Dec. game-concept-12-23, board-answers-12-24-afternoon. Not in the play build. Vehicle work on coder4/veh-1, veh-2. Size: more.
N25. Brute enemy (sys-brute-1), "approved, both yes". 24 Dec. board-answers-12-24-night. Searched: brute: 0 in the world. Size: more.

## NOTE AND CODE DISAGREE

D1. One number for a machine. Note: "One number", same health AND bite on patrol and in the raid. 25 Dec. board-answers-12-25-night.
  Code: health is one row (csv 67, CrashWatchSheet.cs:149). Bite is two: swarm.bite 14 (csv 68), patrol.bite 8 (csv 69). The bite TIME (1.1 s, csv 70) is one. The note says "health and bite time", so 14 / 8 may be meant.
D2. Climb start angle. free-climb-by-gear still says walk to 42, bare hands to 60. Code and the newer note say walk to 60, then gear. The newer one (28 Dec) wins; the old note is stale.
D3. Bench text. LoopCraft.cs:22 says the sledge "cannot be made"; LoopCraft.cs:369-384 makes it. The comment is old.

## UNSURE

U1. Can the sledge really be made in the crash world? The code is live and wants 4 big logs + 6 reeds (LoopSettings.cs:104). CampRig lays only 3 reed tufts, and I did not settle if they are laid in the crash world. Decided 16 Dec.
U2. Stamina glass "fades after 1 s" and white mark at 30 (24 Dec). The mark shows only when he is out of breath (P/Hud/Top/HudGround.cs). At full stamina the code stops giving the glass at once; I found no 1 s wait, but did not read all of the drawing code.
U3. "Wood + gun: keep 10 pieces, the fire warns" (24 Dec). From the log this is about wood at the small wreck (365 add 83) more than a limit. "The fire warns" may be the fire words (B35). Not settled.
U4. "No natural healing at feels-like 0 or colder" (23 Dec). Code heals at warmth 50 and up when he is not losing warmth (P/Fire/Cold.cs:82-86). Often the same result, not the same rule.
U5. Nothing may look clean; 64 px/m for big things, 128 for small (23 Dec, art-density-and-stages). Look rule; cannot be judged from code. Much in the play build is still grey box.
U6. Real first wind that lowers his warmth, with signs (16 Dec). Replaced in part by "low wind in the starting zone" (27 Dec). I would not count it as open.
U7. "First tests" of the land shape, basin and valley arms (15-16 Dec): left out, they belong to the land work.

## Replaced decisions (do not order these)

- Permadeath of the start fire (16 Dec): replaced 19 Dec. LoopSettings.asset:29 runEndsWhenFireDies 0 is right.
- 5-6 wood trips in the first night, "fire alone freezes" (20-22 Dec): withdrawn 27 Dec.
- Half-speed walk with the map open (23 Dec): replaced 25 Dec, cannot walk.
- Siren A and pulse A (25 Dec): replaced the same day (B41).
- Small radar on the play screen: removed 25 Dec.
- Closed cliff line as a gate: rejected 24 Dec.

## Files read

With fitting decisions: after-reset-list-12-19, animation-redo-mixamo, art-density-and-stages, balance-tiers-coop-decisions, beat-rule-and-terrain-v2-12-14, board-answers-12-24-afternoon, board-answers-12-24-night, board-answers-12-25-night, build-grid-block-idea, camera-clipping-research, camera-tight-spaces, cliffs-free-loot-on-cliffs, climb-play-verdict-12-22, cloth-reacts-to-wind, colour-marks-what-he-reacts-with, crafting-mechanic-12-16, drifting-fog-design, enemy-ai-method, enemy-must-be-aggressive, enemy-redo, exploration-and-cold-pillars, exploration-design-talk-12-16, fire-status-and-forecast, first-gun-rifle-and-restart, first-loop-play-12-18, first-night-fire-and-shelter, first-raid-one-fun, first-raid-verdict-12-20, flashbang-escape-idea, floor-and-structure-decisions-12-20, fog-and-crt-map, food-and-healing-system, free-climb-by-gear, free-day-hard-night, frozen-soldiers-first-clothes, game-concept-12-23, gun-building-idea-12-19, gun-play-2-verdict-12-19, hauling-one-system.

Read, no fitting decision (process, idea, older than 16 Dec, replaced, or skipped by the order): art-method-rigid-machines, art-session-state, avalanche-idea, base-defence-turret-ladder, biomes-by-rule-in-four-tiers, build-in-the-one-world, camp-npc-idea, character-motion-heavy-loaded, checker-session, coder1-ring1-jobs, cold-hurts-and-back-gauge, cold-look-reference-bioshock-teaser, cold-zero-rule, concept-art-leads, consolidate-and-delete-old-code, dark-world-light-is-the-tool, decisions-12-12-night, direction-rethink-12-06, direction-v4-survival-first, enemy-territory-bases, engine-found-second-base, expedition-test-week, final-push-and-ending, fire-play-feedback-12-11, fire-realistic-oil-weapon, fire-snow-decisions-12-12, first-30-minutes-plan, first-heater-unlock-idea, first-loop-before-big-map, foundation-terrain-decisions, fuel-day-clock-big-rounds, gather-play-plan, gather-verb-question, giant-is-a-massif, hand-cut-building-idea, heat-dilemma, hold-bench-verdict-12-12.

No line dated 16 Dec or later, only checked for that: approval-board, boulder-giant-idea, check-locks-before-presenting, coder-split-and-merge-check, coop-plan, dig-feedback-12-10, discuss-before-fixing, dream-game-vision, engine-camera-cutaway, engine-draft-1, engine-face-layout-locks, engine-objectives-sheet, fire-v2-direction, grand-engine-project, hand-crank-progression, housekeeping-no-approval.
