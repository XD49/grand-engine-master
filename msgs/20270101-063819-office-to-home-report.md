from: office
to: home
kind: report
at: 2027-01-01T06:38:19Z
---
JOINT-16 IS READY: 276ea3144 on office/joint-16-found. Nothing more goes in. This is the one closed-list mail.

1. PROOF
- Clean checkout, switches off (trunk-gate.sh): all 8 steps GREEN. Off equals the trunk 67923c3d4 byte for byte, seeds 1 and 19. Tests 1373 passed, 0 failed, 8 skipped.
- With HIS 59 rows, GREEN: seeds 2 3 7 13 19; the old save (below); HudModes; cw39; a fire lit by hand with his keys (gathered, laid, one match, burning after 60 s, warms him).
- With his keys: F picks the rifle up, Tab and 1 draw it, R reloads from the pack (one magazine less). An axe moved from the pack to the bar comes to his hand by its number.
- RED, AND THE CHECK IS OLD, NOT THE GAME: cw34 line 5 (asks for the start pile, crash.pile_pieces is 0); cw37 (its fixed line meets the wreck's nose; his way out at 135 degrees is free, same as on the trunk); cw-modes and axe-world (an axe lands in the pack: pack first); sleeper-world and cw38 (the rifle hangs on his back until he draws it); PutDown (reads the ghost while the camera still eases; the stone lies where he sees the ghost at Q). Checks changed in joint-17, no claim eased.
- NOT TESTED WITH HIS SET: thin ice and swimming (fixed points that are dry land in his world), fire-status (in the Playground scene the man does not move; cause not named), the drag by mouse in the pack window, a fire in a ring of stones.
- CLIMB: red, and the same red on the trunk: 453 lines here, 454 on the trunk with his old 37 rows; 277 of 279 kinds have the same count and worst value (knees and toes in the rock on steep faces, hips too close). One is worse here: on a 69 degree face a toe is 130 cm in the rock for 0.2 s, the trunk has 81 cm for 0.35 s; likely anim.knee_reach, not proven. He does get up every face, block and wall. Mend after 2 January.
- NOT PROVEN: THE REAL LEFT CLICK, for the shot and for the chop. Both need a locked cursor; batch has none, and a Unity window would not open on this PC. By the trigger gate the gun fires after the draw.

2. WHAT WE ASK OF YOU TONIGHT
a. In your own editor window, with his 59 rows: Tab, 1, one shot; then an axe to the bar and one tree. If you can't, tell him to do both first.
b. His set is the FULL one, 59 rows, not 51 or 52. The built game was proven on the smaller set: run it again on this one after the merge.
c. Any automatic run on the full set stops at the question "continue or new world" when a save lies on the PC: set GE_START_SAVE to a file that does not exist. With grid.frame the bench is a hammer piece (4 sticks) and the pack opens with E, not I.

3. HOW HE TURNS IT ON
Copy the 59 rows at the end as my-switches.csv into the GrandEngine folder beside Assets; keep an old one under another name first. A refused row leaves only that switch off; the Console says "MY-SWITCHES refused: line N".
START A NEW WORLD. An old save loads without error, but the old game never saved his storage box, the hearth, what he carried or which soldiers he searched. Bench, fire and wood come back.

4. YOUR AUDIT POINTS
C1 bench snapped 1x2: OUT, kept on office/bench-snap-1 (c134f0c0a), after 2 January.
C2 machines break bench, box, hearth: OUT, it came after the merged piece (94770b922), after 2 January.
C3 storage box by the hammer: IN (415114601).
C4 15 degree steps and the align toggle: OUT, not built, after 2 January.
C5 fight keys: IN (4ca803b92).
C6 withdrawn. C7 and C9: nothing to do.
C8 one wind: IN, the same wind as before; your living wind plugs into the same call.
C10 bare beam 4 m, as answered.
D two faults in SWITCHES.md: mended, IN (9e7297d60).
Also IN: floating ring stones mended; sight_rocks 8; the balance sheet's log flame self-check (two pretend logs, 1.0 ms a frame) no longer runs in his play, the gate and the sheet probe still run it.
Switch OFF, code in: look.aim_outline. Until then F takes the rifle within 1.6 m wherever he looks.

5. WHAT HE WILL MEET
- Everything new, a tool he makes too, lands in the pack. To use it: E, move it to the bar, press its number. The same number again puts it away.
- The rifle hangs on his back after F: Tab, then 1. R reloads from the pack.
- His bar starts with 3 matches, nothing else. To light: matches in hand, look at the wood, hold the left mouse about a second. No hint line was seen there.
- With a full pack a new thing is refused though the bar has room.
- THE FIRST NIGHT NEEDS NO TENDING: nobody fed the hull fire and his warmth stayed at 100 till morning. His rule was "fire should need abit tending during first night". Nothing changed; he judges.
- A stop of about 0.4 s (office PC) when he comes within 90 m of a sleeping machine and when he leaves past 110 m; about 0.3 to 0.4 s several times in a raid at a later sleeper. As on the trunk; mends are for joint-17.

6. KNOWN, NOT MENDED
- The save does not know the sleeping machines: after continuing they stand frozen again with their core, and he can take the same core twice. A core on the snow where he died, or taken with a full pack, is gone after continuing. (By reading.)
- At his second or third sleeper the machines' map can jump back to the first; those near him then run straight at their goal. (By reading, as on the trunk.)
- A storage box keeps only name and count (your worn-by-hand-1 mends it). Whether a hot stone dropped out of the window keeps its name is not proven; F on a warm stone reads "cobble".
- Machines can walk through a felled wreck trunk; on seed 7 three map cells beside one were open once.
- Machines sometimes stand inside him when they bite. A loose burning stick may roll off a raised block. A ring stone can stand inside a log until the log has burnt.
- From a raised floor 1 m wide most wood thrown with Q lands on the land beside it.

7. THE WINDOW, AGAINST THE APPROVED PICTURE, STILL LACKS
- Building with the hammer is not in the window (the hammer's own menu does it).
- A storage box's things are not shown in the window; its drawn look is plain.
- Weapon keys and work/fight mode are not in the window (Tab and 1-4 do it outside).
- No red flash when he is hit.
- The figure is an empty box with the word "him".
- Rifle, head light, power cell, metal and powder tin show as words, not pictures.
- Compass and temperature show faintly through the top of the window.
- The head light's weight differs: the device box says 0.2 kg, the pack box 0.3 kg.
- CraftSlice's bench F still opens the list outside the F arbiter (allowed as the ninth reader; moves with look.aim_outline in joint-17).

8. HIS 59 ROWS, AND WHAT EACH DOES (every one ,1)
- fire.words: A fire shows a small plate of words beside it saying whether it will last the night.
- cam.tight: In the hull, huts and under roofs the camera stays inside the room, over his right shoulder, never in walls.
- fire.roof: No snow falls under a roof onto fires, stored wood or ground; wind still blows some in.
- craft.slice: A crafting bench of sticks with its own list (warm clothes, ammo); scrap, cloth, powder lie round the wreck; the axe breaks big scrap. / known: in some worlds there is no place for the bench at the wreck.
- fire.log_turn: A log brought back into play, or after a load, lies on the side it lay before instead of tipping over.
- fire.cold_wood_sleeps: Cold wood far from heat rests, so big wood piles run smoother; nothing looks different. / known: only read in the crash world.
- gear.head_lamp: A head lamp made at the bench, switched on and off with U, runs on power cells and flickers when nearly empty.
- fire.torch: A burning stick in the hand burns down toward the hand like a torch, gutters near the end, then burns him.
- fire.charcoal: A dead fire's charred wood turns into black charcoal lumps he can pick up and burn hotter than wood.
- fire.burn_signs: While a fire burns him the screen edge pulses red, flame flares and he grunts.
- crash.rifle_in_sight: On waking, the rifle lies somewhere he can see and reach, by a fire's light if possible.
- loot.parts: Killed machines drop parts (wire, moving parts, power cells, sometimes a chip or lens) glowing by rarity. / known: drops on the ground are not kept by a save.
- fire.fat_sticks: Sticks and kindling burn as thick as they look, so they last longer; a match lights kindling, not a stick.
- crash.fires_at_wreck: The wreck's fires burn beside pieces of the wreck, spread over the whole site, on level ground.
- crash.finds_by_rule: Coat, scrap, crates, bags and dead crew lie round the wreck's pieces; no axe given, he makes one from a rock and stick.
- crash.clear_ground: The hull he wakes in opens onto fairly clear ground instead of facing a high bank.
- fire.hot_stones: Cobbles by a fire soak up heat, stay warm long after, and warm him a little when he stands near.
- gear.heater_2: The heater holds three hot things, shows time left with a ring of lights, and warns before going cold.
- thaw.sites: Frozen soldiers, crates and small machines stand in ice; a nearby fire thaws them so he can search them.
- item.hearth: The hammer can build a heavy stone ring round a fire that holds and gives back heat longer.
- gear.snowshoes: The bench makes snowshoes; he sinks less and walks faster in loose snow.
- gear.shovel: The bench makes a shovel; he scoops and throws snow, and snow thrown on a fire puts it out.
- item.eat: He can eat food from the bar, standing still; it brings back stamina and health but not warmth.
- item.berry_bush: Low berry bushes in the forest; he picks all berries at once and they grow back after some days.
- land.biomes_by_land: He plays on the big land with the dead tree forest, starting deep in the forest beside the crash.
- fire.rocks: Cobbles laid round a fire make it burn longer, stop rolling logs, and shelter it from wind.
- gear.heater: The bench makes a heater worn at the hip; put a hot tin of embers in it to warm him fully.
- item.hot_stone: A hot rock from a fire can be carried in the pack to warm him until it cools. / known: how hot it is is not saved yet.
- grid.frame: The new building system: a hammer to build, builds sit on one level, and builds are kept in the save.
- play.two_modes: Tab switches between work mode (tool bar) and weapon mode (rifle in hand); the pack opens on E. / known: on built floors, big steps or walls a laid-down torch drops loose and warms only once still.
- look.day_dim: The calm white day is a little darker, so loot lights, enemy lights and fire stand out more.
- gear.storage_box: A wooden box in the world holding things; the bench can use what lies in a nearby box.
- box.loot: Buried boxes are spread over the land by biome and, when opened, scatter useful things on the ground.
- haul.one_weight: Everything weighs what its size and material say; big trunks are much heavier and drag slower.
- item.embers_tin: An empty food tin can be filled with embers at a fire and warms him from the pack until they die.
- item.in_hand: Food and tins from the bar show in his left hand; he lifts food to his mouth and holds the tin to the fire.
- make.processes: At a sawing place he holds F to saw nearby logs into planks; at a fire, the hammer turns metal into a plate.
- play.one_window: One window on E with equipment, the pack, and making (recipes, a making queue) side by side.
- forest.rows: The forest draft's recipes replace today's; today only warm clothes change (coat plus cloth, no metal).
- crash.real_logs: Trees the crash felled near the wreck become real logs he can cut, drag and burn; burnt standing trees can be felled.
- fire.light_follows_warmth: A fire lights the snow exactly as far as its warmth reaches, softer close up, no flat yellow glare.
- fire.shadow_brightest: The two brightest real fires near him cast shadows; burning sticks on the ground never do.
- snow.soot: Fires, torches and the crash blacken the snow itself; new snow slowly covers it and digging removes it.
- hud.battery_bar: Anything with a battery shows a small bar going pale to red as it drains; the worn lamp shows beside the pack.
- patrol.forest_sight: Patrol machines see him from less far while he stands in the dead forest. / known: the lane the crash felled counts as forest too.
- enemy.ice_blue_glow: Every machine glow turns ice blue instead of orange; the core on his back stays warm-coloured.
- enemy.packs_snow: The charger machine packs the snow where it walks, leaving a lane he can see and walk.
- forest.litter_back: Sticks and kindling he took from under dead trees lie there again after some game days.
- forest.rocks_back: Hand rocks he picked up from the ground lie there again after some game days.
- anim.knee_reach: His feet stand on firm ground under loose snow, so he walks with straighter legs instead of squatting. / known: nobody has judged it in play yet.
- crash.patrol_search: Fires, shots or the crash draw patrols that circle and sweep with lights, attack when sure, then leave.
- place.fill: Soldiers, crates, dead machines and other places are spread over the land as he explores. / known: no berry bush or old hull laid yet, only an empty clearing.
- save.carried: The save also keeps what he carries and wears; at start the game asks: continue or new world.
- pack.pickups_to_pack: Picked-up, looted or made things go to the pack, not the tool bar; only his hand changes the bar.
- play.wheel_bar: The mouse wheel only steps through the tool bar; tools use Z and X for size instead.
- grid.foundation: The hammer lays stone blocks as a build's foundation, and walls reach down to the ground under the snow. / known: wood and machines do not stand on a block's top yet.
- haul.one_putdown: With a stone in hand a pale blue ghost shows where Q will lay it, facing the way he faces.
- box.world_rules: Buried boxes are laid by the land alone and can lie nearer where he wakes, but off the wreck's ground.
- crash.hull_open: The machines can come in through the open side of the wreck and bite him inside, at the bench and where he wakes; the walls stay closed to them.

FOR YOU, NO HURRY: trunk-gate.sh in Git Bash turns "-e /GrandEngine/Library/" into a Windows path, so its clean wipes the warm Library (time only). Mend: MSYS2_ARG_CONV_EXCL=/GrandEngine.
One more bot round runs here tonight; I write only if it finds something.

