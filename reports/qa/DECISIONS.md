# Decision list (QA)

Built from `reports/shared-memory/` at `0a915ce2c`, 24 Dec 2026. Newest first.
The source file wins over this list. File names are without `.md`.
Not covered: decisions from before 9 Dec about the old factory and Engine game, unless they still apply.
I read the newest files in full. For older files I read the description and the lines marked decided, so an older decision can be missing.

## 28 December

| Decision | Source |
|---|---|
| The Checker is retired for now, from 28 December. Deliveries go to the Lead alone. His words: "retire the checker for now". | the director, 28 Dec, relayed by the Lead |

## 27 December

| Decision | Source |
|---|---|
| First night mends, all three agreed: he wakes at the first hull with the ONE start fire in its lee; low wind as standard in the starting zone, higher only elsewhere; a fire holds its warmth better in wind, whole game. The rock bank stays out. | memory `first-night-fire-and-shelter`, 27 Dec late |
| First night, starting zone: a normal fire, fed a few times, carries him through the night. "a normal fire should carry him through the night too in the starting zone", "fire should need abit tending during first night". Never fed, it runs low. The night goes back to the one he approved on 24 Dec, no new tuning. The night is hard by patrols and by leaving the fire. That a hull needs a fire is learned later, at other hulls. The 12-20 "fire alone freezes" is WITHDRAWN there. Fire and cold are mended first, then he plays again. | first-night-fire-and-shelter (27 Dec); park-12-12-early (551) |
| Lead: patrol and raid machines leave by one rule: taken out at least 40 m off and out of his picture, or 150 m off even in his picture. Known weak point: on a clear day a machine can vanish in his picture at 150 m. That look is judged for raid and patrol together when clear air is tested, not now. | Lead message to the Checker, 27 Dec, on `reports/qa/one-world-1/CHECK.md` (`cb5667a19`) |
| F has one general rule, wider than the core: any action of F uses up the hold, and anything usable under the crosshair wins. It covers the sledge, a building frame, the buried box and a bench being placed. It goes in BEFORE the join, and Coder 3 takes only the commit the Checker passes. Built by Coder 4 (`ab4673bca`), gate not run yet, not passed yet. The Lead's ruling. | the Lead's message to the Checker, 27 Dec; reports/qa/core-f-1 |
| The red band's first look on a screen (numbers.csv missing, F12 closed) is the Lead's own, in the Lead's gate of the combined world. It does not hold the push. The Lead's ruling. | the Lead's message to the Checker, 27 Dec; park-12-12-early (493); reports/qa/sheet-proof-1 |
| A patrol machine left after midnight is taken out only when it is out of his picture AND at least 40 m away, the same rule as raid machines that leave. One nearer than 40 m must walk away, not stand still, until it is. This is mend 9b (Coder 3), not built yet. Mend 9 goes on the play branch without it. The Lead's ruling. | the Lead's message to the Checker, 27 Dec |
| Did the join change how soon the patrol gets him? Closed by the Lead as NOT SHOWN. It rests on only three runs a build. Coder 4 found no effect of WATER-1 on dry ground, and the values were equal in all six runs (their finding as the Lead gives it, not read by the Checker). | the Lead's message to the Checker, 27 Dec; reports/qa/sheet-proof-1 |
| F at a freed core: the thing under the crosshair wins. The core has F only with the crosshair on it or on nothing. A hold that was already used needs a new press, and the screen must show it. The Lead's rulings. The sizes (cm round the core and round things) are stand-ins. | park-12-12-early (481, 490, 491) |
| Fire words: when the plain count says yes but the count with the logs 30 cm apart says no, the fire shows a third state (not judged yet) until no stick under 5 cm burns. The Lead's reversible pick; a card to the director is owed, the words are a stand-in. | park-12-12-early (456) |
| Crib test: a rise may be counted anew from the height where the piece first sits over 1 cm inside another, if all 72 push outs are caught again. The Lead's ruling, test code only. | park-12-12-early (457) |

## 26 December

| Decision | Source |
|---|---|
| Daughters and other built landmarks are made from a few hand-made modules that connect by rule and seed. "I think we need a few hand made module that connect to gether like minecraft." The number of variants (2 to 3 each) is the Lead's. | one-building-kit, park add 445 |
| The steepest ground the world builds on (daughters, landmarks) is 35 degrees, with no cut into the rock. He was asked about "buildings", in a talk about daughters only. OPEN: whether the player gets a limit too (Systems' pick: none), and fortress posts (20 m typical, 38 m at worst, against 8 m from Systems). | one-building-kit, park add 441 |
| The 24 daughters are split 14 / 6 / 2 / 2 over tiers 1 to 4. At 35 degrees they fit on 49 of 50 study lands. Leaving the one land out is the Lead's stand-in. | one-building-kit, park add 441 |
| Daughters come in three states: running, crippled, dead. At least one of every type runs in each world. "Agree to daughter in 3 states and all ur suggestion in there." The counts (12/6/6) are the Lead's stand-ins. | landmark-variety, park add 439 |
| Landmarks come in layers, each by its own rule and seed: natural landmarks, scavenger nests near scrap, old rebel bases overlooking a daughter or a rail. They may overlap. The counts (10/8/6) are the Lead's stand-ins. | landmark-variety, park add 439 |
| A post must stand in the ground to be stable, like Valheim. A foundation block comes later. On paper only so far (SYS-POSTS-1). | one-building-kit, park add 429 |
| An easier first night is accepted. A fire in a shelter is the reward of a built home. The 5 to 6 wood trips of 22 Dec are no longer forced by the burn rate. | first-night-fire-and-shelter, park add 429 |
| Smoke must find its way out, like Valheim. On paper only so far (SYS-SMOKE-1). | first-night-fire-and-shelter, park add 429 |
| Building on slopes uses posts and steps together, for the daughters and for the player. Digging flat is the player's free choice. "I agree with post and step together and digging is player free choice". The steepest slope for the world is decided above, for the player it is open. OPEN: post length and weakness, cost. No code until he has played the combined world. | one-building-kit, park add 427 |
| A roof keeps falling snow off everything under it: fire, stored wood and ground. A world rule, not a hull rule. "Yes.. and that is how roof work everywhere". Not said: snow the wind drives in from the side. | first-night-fire-and-shelter, park add 425 |
| Wood does not burn faster to make the night harder. "Dont make wood burn faster". | first-night-fire-and-shelter, park add 425 |
| WISH, not designed: an indoor fire needs a way out for its smoke, "just like valheim". | first-night-fire-and-shelter, park add 425 |
| Compound or fortress is picked by the terrain, not the tier. Lone Hill and Wind Gap take the fortress form. Building on slopes is decided in the line above. | one-building-kit, park add 425 |
| The walled compound is about 250 m across. "Compound size 250". | one-building-kit, park add 422 |
| Higher daughters are not a compound but "more like fortress". The choice by tier is replaced the same day, see the terrain line above. | one-building-kit, park add 422 |
| The plane hull counts as a roof: falling snow does not reach a fire inside it. "Agree. Hull count as roof". Built as a general rule, ready for the lean-to. Unchanged: wind cover, the cold rules, and that the hull alone does not save him. | first-night-fire-and-shelter, park add 421 |
| The mountain top keeps the deep dip. Dip B is dropped, which replaces the dip B answer on card ld-world-1. | giant-is-a-massif, park add 419 |
| The director's requirement: inside the wall there is rail loading and a whole working foundry, and the compound has its own security system. "we should try have this one pass." Mechanic details come later. | one-building-kit, park add 415 |
| The whole daughter compound is walled. "So entering is entering the walled compound": crossing the wall starts the big raid. | one-building-kit, park add 414 |
| The daughter: the block kit is liked and stays. The one square building is too uniform. It becomes a dungeon-like compound of several station buildings with ways between, indoors and outdoors, bigger than a Minecraft village. Not decided: that she is her own small biome (he asked, the Lead said yes). | one-building-kit, park add 413 |
| One rail system for the machines and the player; theirs can be taken over. WORLD-RULES-1 lists it as decided, the older memory note says "not yet locked". OPEN: on the ground, or the hanging monorail of 24 December. | lead/WORLD-RULES-1, story-holy-foundry |
| The map card ld-foundry-1, yes to all six lines. Among them: the shared rail climbs up to 25 % with a cable or toothed track, and a daughter it cannot reach gets only masts. The rail loading requirement came after this. | park add 368, foundry-rules-1 line 20 |
| More daughters in tier 1 and fewer in the higher tiers, "if we can put it". Six per tier is no longer fixed. The split is decided above. | park add 399, stage-unlock-is-a-boss |
| OPEN: the dip beside the summit. At about 03:40 he liked "the last version more" (the deep dip). The card he answered later said dip B. The question is with him. | park add 293, 368 and 401 |
| The open water on the way to the first sleeper stays. "I want the ice and water to be true to itself and player learn from it." (The Lead ordered a crack and a warning before thin ice breaks, after the swimming step A.) | park add 371, memory swimming-and-current |
| The full map (ui-map-heat-1), yes to all picks: frost line gone all night; all contours from the start (this replaces "unwalked ground stays dark"); heat only within his range; no machines on the map; a 300 m step later. Not decided: the heights of the frost line. | park add 368 |
| Crafting and gear (ui-craft-1): gear is a list on the left; when comparing a find, green numbers for better and red for worse; only gear on a heap has a name. | park add 368 |
| Crafting (sys-craft-1), yes to all eight. Materials within 5 m of the bench count, chests included. Loot lies until night. | park add 368 |
| The raid sound as it plays now (snd-raid-7) is approved. | park add 368 |
| Three daughter foundries of each of the eight types, 24 in the world ("3 each"). The first kill of a type unlocks the stage, the rest are repeat raids. This replaces "no type twice". | park add 363, stage-unlock-is-a-boss |
| The map study ld-world-1, yes to all four: dip B, the crown needs climbing gear, a hand-drawn main shape, the sub-biome split. He asks to see the new top. | park add 368 |
| The two sides and the daughter (art-sides-1, art-daughter-1): the looks are right, the method changes. Everything is made from 1x1x1 blocks grown from the built wall mechanic; a daughter from small modules that each do one task and can be swapped. | park add 368, one-building-kit |
| Swimming and current, "I agree with all": wade to the waist, swim deeper than about the chest. Swimming costs stamina; empty = he goes under and loses health. In water he is fully wet at once, and cold is the real killer. A river moves everything in it (him, logs, bodies, loot, machines), stronger in the middle; past the knee it drags him, past the waist it can take him off his feet. No shooting while swimming. He cannot swim with a log or a core. Machines do not swim; the current carries small ones away. Being pulled under the ice is out for now. Not decided: whether a core sinks or floats, and every number. | swimming-and-current, park add 353 |
| Order (the Lead, reversible): water step A before the first play (he floats and swims at the surface, never under). Stamina, drowning, current, carrying and the ice edge come after. | park add 355, swimming-and-current |
| Worn clothes, two guns and the tool weigh nothing. Only metal and stone blocks are heavy on purpose. "Yes to all ABC", 23 Dec. | inventory-direction-12-16 |
| Away plan for 2 to 3 days approved: first the combined world, clean on five seeds, with the foundry map study, the two sides in Blender and the corpse count; then crafting on paper only; then kit pieces and one daughter study. Nothing is merged that the Checker has not passed. | park add 308 |
| Crafting and gear wait for the combined world. No crafting code, not even in a playground. | park add 307, one-combiner-mechanics-elsewhere |
| The foundries go onto the map as a STUDY PICTURE on the 12 km land, after the crown fix. It is not the game's land. | park add 305, story-holy-foundry |
| Foundries, the director's five answers: loot stays; scavenger robots are a new enemy role; a warm daughter calls a big raid at once on entry; machines built the foundries; a daughter taken is like a Factorio nest (fewer patrols, loot, maybe an outpost). How the two sides look is still to be seen in Blender | park add 300, story-holy-foundry |
| One building system for the world and the player. Giant landmarks may use the same system, but cannot be mined through | park add 299, one-building-kit |
| The hauler colossus comes only at night. Losing the loot is the only cost (no stronger raids) | park add 296, story-holy-foundry |
| Mountain crown: back to the last version (peak + dip); the fill and saddle B are withdrawn | park add 293, giant-is-a-massif |
| Concept pictures may be grand, and wide views are allowed. Only the level of the first rejected picture is too much. The Lead's rule "not grand, man's height only" is withdrawn. | concept-art-leads, park add 282 |
| New enemy designs in the Frontier manner. The old raid mechanics stay, the old looks go. Other enemies and slow colossi are wanted too. The director said YES to the Lead's proposal, with "moods of elden ring in this universe". | park add 278, 279; enemy-redo |
| Foundry pictures: a quiet mood, but each image must show the design of one thing, realistic, not epic. The Lead's rulings, not the director's: a running foundry shows by smoke and lit vents, which replaces the ring; the enemy in the concepts is the cloaked steel figure of Frontier v01. | park add 275, 277 |
| The halo ring belongs to the ENEMY MACHINES only. No ring on any building, mast, gate, stack or tower. This overrides the halo items in the approved foundry brief, also "lit halo = running"; what replaces that sign is open. | story-holy-foundry, park add 274 |
| Concept sets are MOOD SETS: many frames, one subject each, the real mood of the game, one frame per key art piece; never one wide shot with everything. Director on the first Codex picture: "felt too AI generate ... Doesnt need to show everything in one picture" (add 272). "Too AI" = centred, even, over-detailed is the Lead's reading. | concept-art-leads |
| Concept art leads and is made in Codex, not as grey Blender scripts. Art stops the Blender foundry pictures; one picture of the mother comes first as proof. | concept-art-leads, park add 269 |
| The world carries no written words. Art may use Codex for the foundry concepts. | story-holy-foundry, park add 267 |
| The world-building brief is approved ("Yes i like the idea"): machines are cast at the front; each daughter foundry has the same five parts and makes one part, which its region's enemies drop; works sleep near and run at the rim; the front lies in five layers, in one main valley; the blizzard ring is the shield. Not decided: the eight products by name ("working"), and how the story is told. | story-holy-foundry, park add 266 |
| The mother foundry must look like a fortress too, not medieval. | story-holy-foundry, park add 265 |
| The mountain is the mother foundry; the eight boss biomes are daughter foundries. No living human besides the player; corpses are allowed. The prisoner idea is parked. | story-holy-foundry, park add 264 |
| The map's story is the holy foundry: Earth after the machines won, a holy foundry-fortress at an old front line, thousands of dead humans and their robots, the shield already up. Not decided: "heat is sin" (the Lead's idea). | story-holy-foundry, park add 261 |
| The Lead's ruling, not the director's: the limit of the forest test CostOfABurningStand goes from 0.20 to 0.45 ms. | park add 262 |
| Eight different bosses, spread round the whole world, no type twice (**replaced** 26 Dec: three of each). Not decided: whether all eight must be beaten, and whether the keeper is a ninth. | stage-unlock-is-a-boss, park add 257 |
| One or two rare small boss biomes in each tier, about 8 bosses round the world. Not decided: one gate boss and one optional boss a tier (the Lead's proposal). | stage-unlock-is-a-boss, park add 256 |
| The top of the mountain is its own biome, the last one. Not decided: that tier 4 keeps its own boss below it, and where its edge is (the Lead's reading). | the-watcher-idea, park add 255 |
| The Lead's rulings, not the director's: saddle B (35 to 49 %), a third sub-biome in tier 4, and rail cuts and banks up to 8 m as a study limit. The mountain top is a question to the director on card ld-world-1. | park add 254 |

## 25 December

| Decision | Source |
|---|---|
| The Lead's rulings, not the director's: nothing is drawn inside the hull until Art's piece is there; the gap rule is laid once per life, when the black lifts, and loose wood and snow are not walls. | park add 243 |
| The Lead's rulings, not the director's: a new start region on the 12 km land is fine; the hand-drawn main shape of the mountain is fine, as the one hand-made place. Ordered for the next version: high ground back to 15 % or more, all 13 sub-biomes guaranteed by rule on 50 seeds, rail 6 % or less. | park add 241 |
| Lead's ruling: 3.1 to 3.2 s of standing picture after a load is accepted; snow within 60 m is drawn in the loading frame, farther tracks may come late | park add 239 |
| Lead's ruling: one continuous low snow bank for each run of gaps, no heap inside the hull; the rifle gets the approved ground-drop look in the fire's light; the core pulse goes through the world's sound factor | park add 239 |
| Bosses are met in order of distance from the start. The storm coast (the outer rim) is its own sub-biome. Not decided: the names of the sub-biomes, and whether the crown needs climbing gear. | biomes-by-rule-in-four-tiers, park-12-12-early (add 236) |
| **The world is 12 km across.** It replaces 8 km. Kept: the blizzard ring edge, fixed coordinates. Target for sub-biomes: Valheim's area, 600 m common, up to 1.5 km. Study only: the game keeps its old land until he has played the combined world. | island-world-idea, park-12-12-early (add 234) |
| The Watcher becomes a lighthouse-like tower on the summit of the massif, the final destination. The humanoid is its keeper, smaller, and the last fight. It replaces the 1000 m figure. The built Watcher does not change before he has played the combined world. Not decided: the tower's look and height, the keeper's size, how the light sweeps. | the-watcher-idea, park-12-12-early (add 233) |
| Attention rises only from what moves the player forward. Staying and camping at base must not raise it. Not decided: whether a running factory at home counts. | attention-follows-progress, park-12-12-early (add 233) |
| One raid curve: the level sets how much comes, the place sets which machines. Each action has its own starting level. Boss fights are hand-made and sit outside the curve. All numbers are open. | raid-never-ends-escape-gym, park-12-12-early (add 233) |
| He likes the massif's look. The Lead ordered a pass in which the flat pockets face the start. Still open: does the crown need climbing gear. | park-12-12-early (add 233, 234) |
| Biomes are placed by rule and seed only, never by chance. Every seed has every biome; the seed only moves them. The base is four tiers, far AND high. Sub-biomes with other resources lie inside each tier, and the far part of tier 1 is harder. Not decided: the steps, the sub-biomes and their sizes. | biomes-by-rule-in-four-tiers, park-12-12-early (add 232) |
| REPLACED the same day by 12 km. World size is OPEN again (8, 12 or 16 km to be compared). It replaces the 8 km of 16 Dec as a settled number. No change is ordered in the game. | biomes-by-rule-in-four-tiers, park-12-12-early (add 232) |
| The Lead's ruling, not the director's: the basins of the massif stay open. Still open with the director: is this the mountain, and does the crown need climbing gear. | giant-is-a-massif (25 Dec 16:30) |
| The boss lives in its own biome. He finds the biome, then the boss. It is not a guard at a pass. Not decided: the biome rule (far and high, or one biome per pair), the number of steps, and how the boss is found. | stage-unlock-is-a-boss, park-12-12-early (add 231) |
| The giant becomes an Everest-type massif: a wide, already high base with lower peaks and ridges, high and nearly flat basins, and a steep dark crown as the top third. LD-GIANT-2 is a study only. The game land does not change until he picks from pictures. | giant-is-a-massif, park-12-12-early (add 231) |
| Two progressions lie over each other. UP (height) is cold: heat gear lets him go higher. OUT (distance from the start) is harder enemies and better cores. Each feeds the other, and neither can be finished alone. Not decided: the number of steps, where the guardian stands, all numbers, and the biome rule (far AND high). | two-tracks-up-and-out, park-12-12-early (add 230) |
| One siege never unlocks a stage. Sieges repeat many times per tier and their cores feed gear. A stage is unlocked by something special, like a Valheim boss; its shape is open, and the guardian machine is only the Lead's proposal. | stage-unlock-is-a-boss, park-12-12-early (add 230) |
| Next after the combined world: crafting and gear. | stage-unlock-is-a-boss |
| The full map's look changes: black ground, many thin contour lines in one colour, no area colouring. Heat points are the only other colour, bigger when hotter, and a fire in open wind shows. One frost line: above it his clothes are not enough; better clothes move it up. Heat is seen only within a range that grows with gear. Machines as faint heat: a try, not decided. Replaces the look of ui-radar-4 (circle G). | map-heat-points-and-contours, park-12-12-early (add 228) |
| The sleeper is proven fun. What comes next is in the add 230 rows. | park-12-12-early (add 229) |
| The blast stuns the machines for 2 s, as built. | park-12-12-early (add 226) |
| The first clothes without the coat cost 6 cloth. | park-12-12-early (add 226) |
| The Lead's ruling, not the director's: after a death in the sleeper world the restart comes by itself, 3 s after the line, no key. 15 to 17 s from the line to standing is accepted. Alt+R stays. | park-12-12-early (add 225) |
| The endless rise replaces the siren, long and short: "I like the endless rise", then "A third" (of the first speed), at half the siren's last loudness (volume 0.20). Not heard by him: when it starts, stops and comes back (P4), and the rise together with the blast. (Told to Sound directly; not yet in the park notes.) | reports/sound/snd-pulse-2/SND-PULSE-2.md (31846aed3) |
| Bots look for bugs only. He judges fairness by playing. No bot runs for survival, run speed, what the light adds, or the cold on a walk; the Lead withdrew those orders. A bot death is a finding only when a bug caused it. | bots-check-bugs-only (25 Dec, second time), Lead's message |
| New blast sound `core_blast_big` ("Bigger"); it replaces `core_blast_boom_new`. Not heard by him yet: the fall with distance, and the blast without the ice crack. (Told to Sound directly; not yet in the park notes.) | reports/sound/snd-pulse-2/SND-PULSE-2.md (22acb41df) |
| REPLACED the same day by the endless rise. The siren is a third quieter: 0.23 instead of 0.34, long and short. (Told to Sound directly; not yet in the park notes.) | reports/sound/snd-pulse-2/SND-PULSE-2.md (610aab307) |
| The core pulse is the new one (snd-pulse-2: two files that take turns): "exactly what i want". It replaces pulse A and the short pulse. He keeps the Envato subscription until the game is finished. | envato-sounds-need-subscription, park-12-12-early (add 200) |
| The gate of the combined world is for bugs only. A bot that dies does not block it. | park-12-12-early (add 201) |
| Radar round 4 (ui-radar-4) is approved: circle G, heat 1 (only what warms him glows), and upgrades give range. Full map only. | park-12-12-early (add 190) |
| No small radar on the play screen until he asks again: "it start to crowd the play screen now". Only the full map is worked on. | board-answers-12-25-night, park-12-12-early (add 188) |
| The mantle card (art-cloth-2) is approved, both points yes. | board-answers-12-25-night, park-12-12-early (add 188) |
| Radar round 3 (ui-radar-3): "No, wrong direction". Back to "the latest circle version before we move to fan version". He meant G (add 190). | board-answers-12-25-night, park-12-12-early (add 187) |
| REPLACED 25 Dec by the new pulse and the endless rise. Raid sounds, round 5 (snd-raid-5) approved: pulse A and siren A, "one siren behind the mountains", 2.6 s after the blow. No thaw sound. | board-answers-12-25-night, park-12-12-early (add 187) |
| The full map is a new window over the whole screen, like holding the map device to his face. He cannot walk while he looks at it, and the game does not pause. A full round radar, not a fan, with less information. The small radar sits at the top right (**dropped for now**, add 188). A try: no fire icon, only the heat map and enemy marks. A sleeper in ash colour: yes. Replaces "a full-screen map he can walk under". | board-answers-12-25-night, park-12-12-early (add 184) |
| Raid sounds, round 4: core pulse A is locked. The siren: all three takes no; higher, and like a distant siren. The thaw has no sound for now. The siren 2.6 s after the blow: yes. | board-answers-12-25-night, park-12-12-early (add 184) |
| The clothes (ART-CLOTH-1) are approved. The dead: A, a blanket over him. The player: 2, the mantle, trousers included, feet bare until boots. Ochre means cloth. To fix: the cloth over the mouth has no hole. | board-answers-12-25-night, park-12-12-early (add 184) |
| The balance sheet (SYS-SHEET-2) is approved. "One number": a machine has the same health and bite time on patrol and in the raid. | board-answers-12-25-night, park-12-12-early (add 184) |
| The fire's words stay off in his play, behind F12, until FIRE-STATUS-1 passes. The Lead's ruling. | park-12-12-early (add 181) |
| Sound: the raid sounds go back whole. "I want the sound to sound cinematic. Imagine Dune. Something big." That this holds for all sound is the Lead's reading. The Watcher's Family A stays approved. | sound-cinematic-big, park-12-12-early (add 175) |
| The drop card (UI-DROP-MAP-2) is approved in full: light in frost, thermal map, teal, pick-up list. | park-12-12-early (add 175) |
| The radar stays pixelated and glitchy at every level. Upgrades give range and more data, never a higher resolution. A full-screen map he can walk under, and a small radar in the toolbar (**both replaced** by his answers above, add 184). | radar-and-charger-answers-12-25, park-12-12-early (add 174) |
| The charger's core goes to the back, so he must dodge first and then shoot. He plays it before the design goes on. Art holds the charger. | radar-and-charger-answers-12-25, park-12-12-early (add 174) |
| The first clothes cost the coat and 3 cloth, as built. | radar-and-charger-answers-12-25, park-12-12-early (add 174) |
| The balance sheet: one row for each number on the tabs he opens. The doubles go to their own tab. | radar-and-charger-answers-12-25, park-12-12-early (add 174) |
| Every cliff band keeps at least one path a barefoot player can walk: a rule of the world. Approved by the director on card art-cliff-real-3. | radar-and-charger-answers-12-25, park-12-12-early (add 174) |
| A rock with many ledges at every find is a try. The Lead's ruling; the director has not seen it. | park-12-12-early (add 172), ART-CLIFF-REAL-3 |
| The first gun is the rifle, found at the crash site: "we can have first gun as rifle right away in the crash site so it is fun because we can start with more overwhelming enemy more than pistol". It lies in the hull to pick up, not in his hands. No pistol is built. The first raid is sized for a rifle. Replaces the pistol of 24 Dec. | first-gun-rifle-and-restart, park-12-12-early (add 171) |
| Death in the sleeper world: back at the wake-up spot, same world, everything fresh, nothing carried. Alt+R does the same. | first-gun-rifle-and-restart, park-12-12-early (add 171) |
| The three test keys Alt+R, Alt+F5 and Alt+F9 stay live. The director's yes to the Lead's ruling below. | first-gun-rifle-and-restart, park-12-12-early (add 171) |
| Running uphill does not outrun the Watcher's light (1.8 against 2.3 m/s). It stays. | first-gun-rifle-and-restart, park-12-12-early (add 171) |
| The balance spreadsheet plan (SYS-SHEET-PLAN-1) is approved. Systems makes the sheet only. A coder makes the loader later. | park-12-12-early (add 168) |
| The bench screen (UI-BENCH-3): the bench on the right. | park-12-12-early (add 168) |
| The pack screen (UI-PACK-3): clicks. | park-12-12-early (add 168) |
| The vehicle design (UI-VEH-2): the firebox at the tail. Design only, vehicles are not built. | park-12-12-early (add 168) |
| Test keys with Alt go behind F12, except Alt+R, Alt+F5 and Alt+F9. The Lead's ruling, not the director's. | park-12-12-early (add 168) |
| Loot drops to the ground first, shiny, with colour and name like Path of Exile, also when he searches a corpse: "the item should drop to the ground first, so we see it as certain shiny objects and we pick it up." Drawings come before code. | raid-fog-brute-drops, park-12-12-early (add 158) |
| Materials and ammo are picked up by walking over them. Only gear needs a hand, and only gear gets the coloured name. Every drop has a light that reads through fog. Agreed. | raid-fog-brute-drops, park-12-12-early (add 159) |
| A bigger, faster and tougher swarm one, "one off that come in every 5 small swarm", that drops an item. Agreed ("Agree to all."): it is the marked body that carries the prize, not a small Knocker. Only the "every 5" is his number. Its health, speed and bite are stand-ins (SYS-BRUTE-1; corrected 26 Dec). | raid-fog-brute-drops, park-12-12-early (add 158, 159) |
| A try, agreed: less visibility only while he is being watched, about 60 m, and the swarm appears further out than that. Behind a switch. The numbers stay his to tune. The fog does NOT hide him from the Watcher. | raid-fog-brute-drops, park-12-12-early (add 158, 159) |
| An ammo case fills the pack up to 6 magazines, which is one slot. Holding F takes more. Agreed ("Agree to all."). | magazines-in-the-pack, park-12-12-early (add 157, 159) |
| Spare magazines live in the pack and stack, with no fixed cap: "as many as the stack can take". How many he carries is his own trade. Replaces 6 or 12. Magazines per slot is open; the Lead's stand-in was 5, now 6. | magazines-in-the-pack, park-12-12-early (add 156) |
| One proper combined world: "we should have one proper combine world. I expect more proper than this. UI is still not correct." The Lead's reading: no debug text in a build he plays, and the approved UI gets built. | one-proper-world, park-12-12-early (add 153) |
| The regroup order is agreed ("I agree to all 1/2/3/4"): the order of work, a try of swarm piling, the Knocker as the first sleeper (**replaced** by his board answer of 24 Dec, 22:13 to 22:56: the four-legged charger). The Lead put the piling behind a switch, off. | park-12-12-early (add 153, 154), REGROUP-12-25 |

## 24 December

| Decision | Source |
|---|---|
| The first sleeper is the four-legged charger he fought in the first raid: "I like its mechanic". Three frozen poses, so that sleepers do not repeat. The Knocker is only an idea for the second sleeper. Replaces "the Knocker as the first sleeper". | board-answers-12-24-night, park-12-12-early (add 167) |
| Drop colours: normal white, rare blue, special yellow or gold, unique orange or red. | board-answers-12-24-night, park-12-12-early (add 167) |
| The map: machines as dots that the sweep arm lights up are liked. Warmth like a thermal camera over the whole land was asked as a question; the UI Designer shows it. Not decided. | board-answers-12-24-night, park-12-12-early (add 167) |
| The cliff shapes are liked, but repeated rocks of the same size show. Wanted: random sizes, big and small together, some forming a path. | board-answers-12-24-night, park-12-12-early (add 167) |
| The plane (ART-PLANE-1) is approved. A live aircraft shot down during play is an idea, not to build. | board-answers-12-24-night, park-12-12-early (add 167) |
| The big swarm machine (SYS-BRUTE-1) is approved, both questions yes. Its health, speed and bite are still stand-ins. | board-answers-12-24-night, park-12-12-early (add 167) |
| The raid sounds (SND-RAID-2): no to all four. The core must be an intense sci-fi energy pulse with a bass drop. The siren idea is liked but too clean. | board-answers-12-24-night, park-12-12-early (add 167) |
| A night siege is hard only because more enemies patrol and because of the cold: "Only that". No bigger waves, no other night rule. How many more patrols is his number, still open. | night-siege-rule, park-12-12-early (add 163) |
| The first gun stays the rifle for now: "No rifle is okay for now". That it means "the rifle stays" is the Lead's reading. The pistol waits for the gun talk. Settled on 25 Dec, see above. | night-siege-rule, park-12-12-early (add 163) |
| Sound goes to him as one sound per short clip over a picture of its moment: "Second way now". No long files with many sounds. | sound-judged-by-clips, park-12-12-early (add 162) |
| The sleeper loop is played: "I played it. and I think it was fun". | sleeper-play-1-12-24, park-12-12-early (add 149) |
| One spreadsheet runs the balance, and the game loads it: "a way to load the sheet into the game, not putting in by hand one by one". How: approved with SYS-SHEET-PLAN-1 on 25 Dec. | one-balance-spreadsheet |
| The three near sleepers lie at least 30° apart, seen from the crash. Seeds 8, 9 and 35 stay below it. Seeds 8 and 35 are marked "not for a first play", because the first sleeper has little wood. The Lead's decisions. | park-12-12-early (add 135, 137, 139) |
| The first sleeper raid gets the ammo box of the 20 Dec raid: "Yes, ammo box at the sleeper". Behind a live switch. The five cases at the crash stay. Replaces "ammo stays" for the first play. | first-raid-verdict-12-20, park-12-12-early (add 128) |
| Only interesting things count for the 60 to 70%: made by people, or one-off nature. "Normal scattered rocks and trees shouldnt count in this." How many things that needs is being counted (LD-BEAT-4). | beat-rule-and-terrain-v2-12-14, on LD-BEAT-3 |
| Things to find may repeat. Placeholders go into the game now, each kind with its own colour or shape, so he can sense repeats on foot. 20 kinds is the Lead's first guess. | beat-rule-and-terrain-v2-12-14 |
| In the crash world the first wall starts the grid, with no slab of three stones. Old scenes keep the slab. The Lead's decision, can be taken back. | park-12-12-early (add 112), WALLS-CW-1 |
| The beat has a number: something he can explore is in sight about 60 to 70% of the time, and there is empty nature too. The card on finding the small wreck was sent back with this. That no special trail is built for one place is the Lead's reading. | beat-rule-and-terrain-v2-12-14, card ld-wreck-seen-1 |
| The first trip up is approved: a trip of two days, with the wreck unmarked. The mast's foot is approved. | board-answers-12-24-afternoon, cards ld-trip-up-1, art-mast-6 |
| The first sleeper raid: "take the core and run" is the right end, ammo stays for the first play, and the first play is by day. | board-answers-12-24-afternoon, card sleeper-raid-1 |
| The sleeper's ice melts in four steps. The core may be taken only when the ice is fully off. | board-answers-12-24-afternoon, card art-sleeper-ice-1 |
| The wind curve: as today to 20 m, +0.05 m/s for each metre to 50 m, then flat. The small wreck may lie at 80 to 110 m. | board-answers-12-24-afternoon, card sys-cold-gate-1 |
| Crafting stays part of the progress: "not all cloths are given but many some are crafts". How is not decided. | board-answers-12-24-afternoon, card sys-cold-gate-1 |
| Ten pieces of wood stay in the small wreck, and the fire warns him. The gun there is a pistol for now (**replaced** on 25 Dec: no pistol is built). A separate gun talk comes later. | board-answers-12-24-afternoon, card sys-finds-2 |
| The fire shows in words if it lasts: "Lasts the night" / "Will not last the night". No feed key, he feeds by hand. It counts again when the surroundings change. Until the sleeper verdict it counts the wind as it is now (the newest word; earlier the same day he wanted tonight's weather). | fire-status-and-forecast |
| Idea only, not started: a weather forecast tool, and with it very hard blizzards. It waits for the sleeper verdict. | fire-status-and-forecast |
| Idea only: the sleeper of one zone is the enemy of the next zone, and cores have eight tiers. Waits for the sleeper verdict. | sleeper-hints-next-zone |
| Free cliffs approved: the mast stands beside the pilot, the first finds lie on low open ground, finds on rock start with the suit, and a world with no rock near the crash is fine. | board-answers-12-24-afternoon, card ld-cliff-free-1 |
| The dead pilot: look B, in his torn-out seat, with the suit look and the dull amber light. Also approved: kindling stages and torn cloth (ART-SIGN-3). | board-answers-12-24-afternoon |
| The wanted line is settled: the old version, thick, with no shade and no gutter. | board-answers-12-24-afternoon, card UI-TOP-4 |
| The bench: yes to UI-BENCH-1's four questions. With many things: pictures in several tabs, and more information on pointing. | board-answers-12-24-afternoon |
| Approved: UI signs (eight states, white mark at 30 stamina), the build cost by the ghost with a grey hatch, and the pack (name line, "by hand" on top, keys 1 to 0). | board-answers-12-24-afternoon |
| The map is approved. He asks to explore a warmth mode, and enemy dots that show when the radar line passes. | board-answers-12-24-afternoon, card UI-MAP-2 |
| The vehicle UI: yes to both questions. He asks if the engine can show its state on the vehicle, where he also refuels. | board-answers-12-24-afternoon, card UI-VEH-1 |
| The small wreck's art waits: design the whole plane first. | board-answers-12-24-afternoon, card art-wreck-s1 |
| Found weapons, clothes and armour can carry random modifiers, so the same find can still be an upgrade. Recorded only. The first play's finds stay fixed (the Lead's reading). | loot-modifiers-on-finds |
| The stand-in sleeper is "good enough for first play". | park-12-12-early (add 86), card art-sleeper-site-1 |
| There are many sleepers, and they come back, never at the same place. They need no marker and need not be easy to find. How many and how often is open. | sleepers-many-and-respawn |
| The sleeper may stand in the open with machines from every side. The Watcher may see him in the first raid. | sleepers-many-and-respawn, park-12-12-early (add 85) |
| Ten pieces of wood at the small wreck. A worn light gun there as the prize of the first trip up, if a coder confirms that it exists in that world. "Yes to both lead pick". | park-12-12-early (add 83), card sys-finds-1, in chat |
| Clothes keep out light wind: made clothes up to 2 m/s, the flight suit up to 4. The wind grows with height, gradually, with no step at a cliff edge. High ground needs the suit. "Yes to both." The curve itself is Systems' proposal. | park-12-12-early (add 82), card sys-wreck-3, in chat |
| A crate of coal lasts three nights, and the pickaxe needs a machine part. "yes yes yes to both". | park-12-12-early (add 81), card sys-coal-2, in chat |
| No closed cliff line, no gates and no hand ways planned into the land. "This is too hand made." Cliffs come freely, where the land makes them. | cliffs-free-loot-on-cliffs, card ld-cliff-1 |
| **Cold is the main gate, not the cliff.** | cliffs-free-loot-on-cliffs, card ld-cliff-1 |
| Loot goes on the cliffs, not behind them. Rules for making the world stay simple. | cliffs-free-loot-on-cliffs, card ld-cliff-1 |
| The cliff look is not approved: "still too rigid", it looks like a straight plain. Research real cliffs first. Small ledges to climb: "a great idea, I like it". | cliffs-free-loot-on-cliffs, card art-cliff-1 |
| The sleeper road is approved: walls yes, winnable by day or dusk, no chase in the first proof. "Player shouldnt plan a siege at night anyway. Doing that should be very hard." | park-12-12-early (add 79), card sleeper-road-1 |
| The mast is approved, all seven answers: look B, 16 m, short cloth, amber lamp. His note: "the cloths is too blocky. Can we use texture alpha for edge tear?" | park-12-12-early (add 79), card ld-far-1 |
| The three small finds above the cliff are approved. His note: "make the fabric tear a bit more realistic". | park-12-12-early (add 68), ART-SIGN-1 |
| The Watcher's light: "All smoothed, small shadow". | park-12-12-early (add 68), watch-beam-light |
| The Watcher's gaze is approved (card watch-gaze-2). The Watcher has already shot the aircraft down, so it does not come to finish him. | park-12-12-early (add 68), watch-gaze-2 |
| The 8 km map card is approved (ld-map8-1). | park-12-12-early (add 68), ld-map8-1 |
| A log burns 7 minutes: yes. Coal is just a better fuel, longer and hotter. The end of feeding the fire every night is progress. The coal page must be done again. | park-12-12-early (add 68), SYS-COAL-1 |
| His breath and voice sounds must be done again: they sound like different voice actors. | park-12-12-early (add 68), SND-STATE-1 |
| Every tier repeats the loop of sleeper and raid, so sleepers get eight tiers too. (The eight is out of date: biomes have four tiers since 25 Dec. The number for sleepers has not been said again.) Only after tier 1 is proven fun. | watcher-is-not-a-destination |
| The Watcher and the top come last: about eight tiers of progress unlock them. He called it "like the last boss". No trip is planned to it. | watcher-is-not-a-destination |
| Crouching helps him hide from the Watcher. The code does not do it yet. | Approval Board, 24 Dec, relayed by the Lead, LD-ROCK-1 |
| Fields may stay fully bare, up to about 170 m from cover. About 30% of the ground is bare on purpose. | Approval Board, 24 Dec, relayed by the Lead, LD-ROCK-1 |
| The land generator may cut short ramps for the sled. His note: "The ramps need to looks natural okay". | Approval Board, 24 Dec, relayed by the Lead, LD-GEN-2 |
| The first sleeper lies about 400 m from the crash. | Approval Board, 24 Dec, relayed by the Lead, LD-CRASH-4 |
| Rocks to hide behind first, then the 8 km map. | Approval Board, 24 Dec, relayed by the Lead, LD-GEN-2 |
| The look of the cover rocks is approved (ART-ROCK-1 with the snow of 1b). | Approval Board, 24 Dec, relayed by the Lead, ART-ROCK-1, ART-ROCK-1b |
| A wall costs 3 sticks, a floor or roof 2. Replaces 6 of 18 Dec. | Approval Board card sys-cost-1, relayed by the Lead, SYS-COST-1 |
| The lean-to is made from 24 sticks, not long poles. Replaces the real pieces of 12 Dec. | Approval Board card sys-cost-1, relayed by the Lead, SYS-COST-1 |
| He may split logs at the tree and carry only sticks. | Approval Board card sys-cost-1, relayed by the Lead, SYS-COST-1 |
| Fire follows him only when he is oiled. | Approval Board card sys-state-1, relayed by the Lead, SYS-STATE-1 |
| Frostbite is over as soon as he is warm again. | Approval Board card sys-state-1, relayed by the Lead, SYS-STATE-1 |
| The out-of-breath sign goes. The stamina glass shows on the ground too. | Approval Board card sys-state-1, relayed by the Lead, SYS-STATE-1 |
| Oil on him wears off after 90 s. Water never washes it off. | Approval Board card sys-state-1, relayed by the Lead, SYS-STATE-1 |
| He is free only when wanted reaches 0, not when he breaks line of sight. | Approval Board card sys-watch-1, relayed by the Lead, SYS-WATCH-1 |
| Wanted falls twice as fast behind hard cover (30 s) as in trees or a blizzard (60 s). | Approval Board card sys-watch-1, relayed by the Lead, SYS-WATCH-1 |
| A scout may find an open camp fire and bring a raid, never on the first night. Changes the calm camp of 19 Dec. | Approval Board card sys-watch-1, relayed by the Lead, SYS-WATCH-1 |
| The last vehicle step is a hanging monorail. Replaces the ground train of 5 Dec. | Approval Board card vehicle-questions-1, relayed by the Lead, SYS-VEHICLE-1 |
| Each vehicle brings home the part for the next one. | Approval Board card vehicle-questions-1, relayed by the Lead, SYS-VEHICLE-1 |
| Vehicle modules are changed only at home. | Approval Board card vehicle-questions-1, relayed by the Lead, SYS-VEHICLE-1 |
| A running engine draws machines, as a fire does. | Approval Board card vehicle-questions-1, relayed by the Lead, SYS-VEHICLE-1 |
| Fires at home may burn coal, as a comfort only. | Approval Board card vehicle-questions-1, relayed by the Lead, SYS-VEHICLE-1 |
| Weight on ice adds up over 8 m. Replaces 2 m of 23 Dec. | Approval Board card sys-env-1-ice, relayed by the Lead, SYS-ENV-1 |
| The Watcher's voice = family A. | park-12-12-early (365 add 3), Approval Board card snd-watch-1, relayed by the Lead |
| State signs hang on a thin rail at the top, layout C, clear of the halo. | lead/MORNING-12-24 item 2, park-12-12-early (365), UI-TOP-3 (`4f98a6bea`) |
| The wanted line is 8 px. | lead/MORNING-12-24 item 2, park-12-12-early (365), UI-TOP-3 (`4f98a6bea`) |
| Times on the state signs are a line that gets shorter, not numbers. Replaces "countdown only" of 23 Dec for the signs. | lead/MORNING-12-24 item 2, park-12-12-early (365), UI-TOP-3 (`4f98a6bea`) |
| Sign order: bad on the left, good on the right, what hurts him nearest the ring. | lead/MORNING-12-24 item 2, park-12-12-early (365), UI-TOP-3 (`4f98a6bea`) |
| The Watcher's light is white only, searching and locked. The orange lock test is closed. The 6 m pool, the sound and the dimming tell him he is caught. | the-watcher-idea |
| Lock light approved (`63fb1f1ad`): white, 6 m radius pool, one-sided from its eye, cast shadows, strength 4, only while locked. | the-watcher-idea |
| While it searches, his earlier approved light stays unchanged. | the-watcher-idea |
| Weather piece = UI-TOP-2 version A: a ring round the feels-like number, top centre. | ui-ammo-and-stamina-picks |
| The Watcher's attention = version 5: a white halo closing round that ring. The wanted line may be a bit thicker. | ui-ammo-and-stamina-picks |
| All state signs go to the top, small. Bottom left keeps only the life and warmth bars. Replaces the state row bottom left. | ui-ammo-and-stamina-picks |
| HUD look of UI-PSD-1 v4 approved. | ui-ammo-and-stamina-picks |
| Stamina = option B, glass by his hands. Replaces the 1A line. | ui-ammo-and-stamina-picks |
| Cold = a second, amber bar under the life bar. Replaces "ice over the red" of 14 Dec. | ui-ammo-and-stamina-picks, exploration-and-cold-pillars |
| The v4 gun block with the separate injector above it stays. The taller block is rejected. | ui-ammo-and-stamina-picks |
| UI-TOP-1 rejected. Feels-like and wind go back to the top middle, in one piece if possible. | ui-ammo-and-stamina-picks |
| Dials and needles are fine if drawn well and fitting the world. Only comic execution is rejected. | no-comic-gauges |

## 23 December

| Decision | Source |
|---|---|
| Only the director changes what he approved. A test, a coder or the Lead never overrides it, not even for a moment in a still. A change is a proposal that needs his yes first. | look-before-sending-stills |
| No still may show a forced look as the game. Anything forced (sky, fog, light) is written on the still. | look-before-sending-stills |
| The world dims only while the gaze is on him. It fades in and out and is also the found signal. No permanent day dimming. | the-watcher-idea |
| The raid keeps coming after the fire is gone. | the-watcher-idea |
| A blizzard and trees help hide him. Fog alone does not. | the-watcher-idea |
| He carries two flashbangs at most. | the-watcher-idea |
| HUD look accepted: the rendered metal of ART-HUD-1, full dirt version. | ui-ammo-and-stamina-picks |
| The HUD needs alignment: fewer heights, one grid. The injector count looks like an item count. Ten slots stay. | ui-ammo-and-stamina-picks |
| One character first, then the joined world (climb, crash site, raid), playgrounds beside it. Every new playground has the same player, keys, inventory and UI. Debug on top is fine. | one-body-one-world-first |
| One UI source. A change shows everywhere at once. Placeholder look until the final look is chosen. | one-body-one-world-first |
| The core's pulse calls the Watcher, and that starts the raid. After that the core plays no part. | the-watcher-idea |
| Found = the gaze follows him and the raid goes on. Free = the wanted level runs down. ("Breaks line of sight" is dropped, 24 Dec.) | the-watcher-idea |
| A raid called at the base still hits the base if he escapes. | the-watcher-idea |
| Wanted is shown by beam, scouts and sound first. A small plain mark is only the fallback. | the-watcher-idea |
| Nothing in the game or the HUD may look clean or new (standing verdict). | ui-ammo-and-stamina-picks, art-density-and-stages |
| HUD quality bar: detailed, real grime, belongs in this world. Drawn metal brackets are rejected as "cheap graphic". | ui-ammo-and-stamina-picks |
| Item bar flush on the bottom screen edge, no gap. | ui-ammo-and-stamina-picks |
| Pack = 40 places: 10 on the bar, 30 in the pack. Replaces 10 + 20. | inventory-direction-12-16 |
| Over 500 he is slow: no run, jump or dodge. Stamina does not come back. Top 600. Climbing costs double stamina. | inventory-direction-12-16, park-12-12-early (359), commit e96fb0f0c |
| 64 px per metre for buildings and large areas, 128 for small props, at every stage. Replaces the 1 Dec line. | art-density-and-stages |
| Machines climb walls up to 1.5 m. Left loose for now. | enemy-must-be-aggressive |
| The M map sweeps like an old, worn, low-res radar. Glitches get fewer with upgrades. (25 Dec: the look stays pixelated at every level. Upgrades give range and more data.) | park-12-12-early (359), ui-ammo-and-stamina-picks |
| Game day = 30 minutes, 20 + 10 (the Lead's ruling). | park-12-12-early (359) |
| Only the environment is realistic: cold, fire, snow, wind, weather, terrain. It must stay dependable. The player, weapons, buildings and vehicles are judged by fun and readability. | realistic-world-free-player |
| Walls are 64 px per metre (128 px for 2 m), fitted to the 1 m grid: wood, stone and steel. | art-density-and-stages |
| Ice and water plan approved. Falling in does not kill him, he climbs out soaked. | realistic-world-free-player |
| Water kills small machines and only slows a breaker. | realistic-world-free-player |
| Fallen stones stay for good. A rock fall kills him only if he is already hurt; a big stone takes 60 of 100. | realistic-world-free-player |
| The oil can is 10 litres. | realistic-world-free-player |
| Environment build order: ice and water first, falling stone next, oil last. | realistic-world-free-player |
| Tools may have unreal logic, but they must look serious and cool. Never silly or comic. | realistic-world-free-player |
| Always create demand. An early material works but falls short on purpose. Wood in a turret is not enough; coal is the answer. | game-concept-12-23 |
| Carry limit about 500, on Valheim's weight scale (Valheim: 300). It need not be realistic. | inventory-direction-12-16 |
| HUD look: the full cold tube (B) is superseded. | ui-ammo-and-stamina-picks |
| No minimap. The full map opens on M only, and it is the CRT radar. (Changed twice on 25 Dec; since add 188 there is again no small radar, and he cannot walk under the full map.) | ui-ammo-and-stamina-picks |
| Pack = places, stacks and a weight limit, like Valheim but generous. Everyday items never feel tight. Only bulk (logs, stone, metal, heavy base parts) hits the limit. | inventory-direction-12-16 |
| The first engine vehicle comes after the second base. | game-concept-12-23 |
| Engines can burn logs, but coal or better is the proper fuel. | game-concept-12-23 |
| Vehicle modules never add speed. | game-concept-12-23 |
| A broken vehicle stays where it stopped. It is never lost. | game-concept-12-23 |
| He can spend a night in the crawler. No crafting in it. | game-concept-12-23 |
| A turret fires at a quarter speed by itself, full when held. The number is tuned in play. | game-concept-12-23 |
| Guns fire by themselves only at home, never on a vehicle. | game-concept-12-23 |
| A wrecked mount leaves the gun unhurt. Each mount costs a core. | game-concept-12-23 |
| An automatic turret is loaded with fuel and stops when it runs out. Same fuels as the engines. Not a fire close by. | game-concept-12-23 |
| The layout of the whole screen is approved: what sits where. Its alignment was reopened that night. | ui-ammo-and-stamina-picks |
| On the wall the camera follows the mouse only. It is never forced behind him. | climb-play-verdict-12-22 |
| Low things (0.4 to 0.6 m) are cleared by a normal jump. Sprint only on the ground. | climb-play-verdict-12-22 |
| One weapon system for hand gun, base turret and vehicle mount: same items, slots and mods. | game-concept-12-23 |
| Gun block at the far right edge. Injector square above it. Its countdown above the square. | ui-ammo-and-stamina-picks |
| Only the heater stays on his body. Gun, ammo and injectors go on the right of the screen. Replaces 2A and the glowing magazine line. | ui-ammo-and-stamina-picks |
| States are plain signs like Valheim: Fed, Heated, Sheltered. Countdown only, no names. Names and detail go in the inventory. (On 24 Dec their place changed, and a shortening line replaced the countdown.) | food-and-healing-system |
| A familiar UI first when it is practical. "On the body" is an idea, not a rule. | practical-ui-first |
| Every body-UI page must include the heat pack. | ui-ammo-and-stamina-picks |
| After any hurt, fire and food healing wait 5 s. The injector does not. | food-and-healing-system |
| Carry 2 injectors, 15 s apart, 50 health in 2.5 s. | food-and-healing-system |
| No natural healing at feels-like 0 or colder. | food-and-healing-system |
| Hot food: warmth, stamina, health. Cold food: stamina and health only, less effective. | food-and-healing-system, wreck-finds-decisions |
| The meal's time counts from when he eats. No hunger bar. No heat tracking on carried food. | food-and-healing-system |
| Food is found first. Fishing, picking and farming later. | food-and-healing-system |
| A dead man's coat can be worn at once (+3). The bench makes it full clothes (+6). | wreck-finds-decisions |
| A thrown flare pulls machines. Scarf, gloves and goggles are cut for now. | wreck-finds-decisions |
| Metal look = the Frontier v01 pictures. "Metal Slug" is withdrawn. | military-painted-metal |
| Material Maker for walls, not props. | military-painted-metal |
| Wall by day: not too much contrast. Check the scale. Columns get their own texture. | military-painted-metal |
| Player-built wall tiers: wood first, stone later (mined and hauled), steel late. Mining and stone hauling are not designed yet. | military-painted-metal |
| Grey-box crash props approved. The textured ones have no recorded answer. | story-v5-rebel-crash |
| Jump height stays 0.51 m, more air time first. Gap catch with bare hands. | climb-play-verdict-12-22 |
| Space at an edge jumps. Walking off climbs down. No push-off into another ledge for now. | climb-play-verdict-12-22 |
| Out of stamina = he falls and takes fall damage. | free-climb-by-gear |
| Out of stamina on a slope of 42 to 60 degrees = he tumbles and is hurt by the height he loses (the Lead's rule, he agreed). How much is still open. | free-climb-by-gear |

## 22 December

| Decision | Source |
|---|---|
| Bare hands climb to 60 degrees. Gear is needed above that. The crawl is removed. | free-climb-by-gear |
| Dodge on Ctrl only. Jump on Space. | climb-play-verdict-12-22 |
| First night: wake at 20:00 with the rifle and about two magazines. A patrol of 3 to 5 comes. Nothing attacks after midnight. | story-v5-rebel-crash |
| Crash fires last long but not all night, and go out at different times. | story-v5-rebel-crash |
| No tree to fell near the crash. The axe may cut wreck pieces into sticks. | story-v5-rebel-crash |
| The hull and fire night needs about 5 to 6 wood trips. | first-night-fire-and-shelter |

## 18 to 20 December

| Decision | Source |
|---|---|
| Rebel mechanic, plane crash start, goal = open the Dome shield. No Engine. | story-v5-rebel-crash |
| The game starts at night, fully dark. | story-v5-rebel-crash |
| Hull alone freezes, fire alone freezes, hull and fed fire survives. **"Fire alone freezes" WITHDRAWN for the starting zone on 27 Dec.** | first-night-fire-and-shelter |
| The flash stuns everyone 2 s, the Watcher longer. 1 core = about 4 flashbangs. | flashbang-escape-idea |
| The Watcher has the one-eye face. | the-watcher-idea |
| Player animation comes from Mixamo. | animation-redo-mixamo |
| Floors on any wall height, 3 m cantilever. A 2 m fall costs 10 health. (10 more for each further metre is the Lead's number.) | floor-and-structure-decisions-12-20 |
| A placed ammo box refills his magazines when he stands near it. | first-raid-one-fun |
| Six gun types, eight levels, guns are found. Two guns and one melee tool carried. No wear. | weapon-loot-decisions-12-19 |
| The first sieges send one breaker. | balance-tiers-coop-decisions |
| Building is one grid-block system. Fences are the Minecraft wall shape, in wood. | build-grid-block-idea |
| Enemies drop components, wrecks give metal. Each enemy type drops exactly one named part (confirmed by the Lead, 23 Dec). | scrap-and-raw-materials-talk |
| The flat day feels -6 without clothes, and made clothes give +6. Set by the director on 19 Dec, replaces -4 / +4. In the code all air is shifted by -6.5, so the night is -10.5 to -20.5. | loop-play-verdict-12-19 |
| No cold by day on low ground (once clothed). Cold by height, night and storm. | free-day-hard-night, frozen-soldiers-first-clothes |
| Weight and snow rejected as the siege fight. The fight is shooting, swarm and reload. | thaw-siege-design |
| First clothes come from frozen soldiers. | frozen-soldiers-first-clothes |
| Mods run in a fixed order first. Mods are limited by kind. One burst blast per enemy per trigger pull. | weapon-slots-direction |
| Every playground uses the game's own code and settings. No playground-only copies. | playground-standard |
| Every player action has a seen or heard answer. | every-action-answers |

## 9 to 17 December

| Decision | Source |
|---|---|
| 8 km world, rough circle, blizzard ring at the edge. | island-world-idea |
| Ice and wet rules approved (15 Dec): thick in the middle, thin near shore and moving water. It cracks and warns, then breaks under any load. Axe or shovel breaks it. A hole freezes over slowly. Wading or falling in = wet, and wet makes cold much stronger. | ice-and-wet-decisions-12-15 |
| Fire brief approved (10 Dec): wind feeds big fires and blows out small flames. Oil is a liquid fuel on the ground. | fire-realistic-oil-weapon |
| Full inventory with a bar of 10. Size and weight were changed on 23 Dec. | inventory-direction-12-16 |
| Basket rule: ore, coal and charcoal travel in bulk only in a container that is itself hauled. A few loose lumps may sit in the pack. | inventory-direction-12-16 |
| Trees never come back. | gathering-rules-12-16 |
| No unexplained pale patches on metal. | texture-every-light-area-explains-itself |
| Life and warmth must be two separate reads. | exploration-and-cold-pillars |
| Bots prove no bugs. Balance is the director's. | bots-check-bugs-only |
| Dark is wanted. Add or tune lights, never ambient light. | dark-world-light-is-the-tool |
| Trains (late): raiders don't hunt trains, only the wagon that players ride. (Made for the ground train, which the monorail replaced on 24 Dec. Whether it holds for the monorail is open.) | train-system-approved |

## Standing rules

| Rule | Source |
|---|---|
| No one waits on the Lead. Each delivery goes to the Checker and the Lead at once, and the department starts its next job. Faults go straight back to the department (24 Dec). | no-one-waits-on-lead |
| Frank, cons first, no praise. | always-frank |
| One point per sentence. | one-point-per-sentence |
| No build before his yes to the plan. | plan-needs-approval |
| Every still is shot in the approved look: weather, body and HUD. | look-before-sending-stills |
| Pictures for every visual choice, one for each item he approves. | cards-need-visuals |
| No casino words in player text. | hide-casino-words |
| Low poly. Texture density follows the 64/128 rule of 23 Dec. | ps2-art-style |
| No mp4 in commits. | no-videos-in-commits |

## How the checker uses "realistic world, free player"

- Not a finding: a tool, weapon, building or vehicle rule that is unrealistic.
- A finding: anything that makes cold, fire or weather less dependable.
- Source: the Lead's ruling, 23 Dec, from realistic-world-free-player.

## Open: do not treat as decided

- Which states get a sign (SYS-STATE-1). The four rules on them were decided on 24 Dec.
- Whether edge parts other than the item bar also stand on the edges. The Lead's reading, shown for his check.
- The Watcher: +10 wanted for a new lock, and 5 s on the lost spot (SYS-WATCH-1).
- The climbing price (25 stamina for 25 m), and machines that leave when they cannot reach him (SYS-CLIMB-1). Held by the Lead, 27 Dec: asked only after he has played the combined world. The machine rule stays off until then.
- What the lock light costs with a real raid in the pool. Not measured.
- Where the sleeper raid sits in the crash world.
- The blue flame: hotter, and hurts machines. His idea, 23 Dec. SYS-ENV-1 section 6a is a proposal.
- Texture density of creatures and characters, and where "small prop" ends.
- Wall trim pieces (ART-MM-4). Not approved or rejected.
- Heater ring = warmth, and orange = heat only (food-and-healing-system: "he did not answer those two").
- The font. B612 Bold is a stand-in (park-12-12-early, updates 354 and 355).
- Verdict on the textured crash props (park-12-12-early, update 354).
- Food details he was not asked about: eating time, heating time, injector crafting, berries.
- The vehicle and turret rules he was never asked about: 23 are listed in SYS-VEHICLE-1, section 9, and sorted in VEHICLE-QUESTIONS-1. Its five questions were decided on 24 Dec.
- Whether the monorail draws machines like any running engine, or is left alone except where players ride, as the ground train was (SYS-VEHICLE-1, section 5).
- What each item weighs (SYS-CARRY-1).
- The price of stairs. The code uses 3 sticks; the card of 24 Dec did not ask about it (SYS-COST-1).
- Oil as the fuel after coal, and whether the first turret waits for coal (SYS-DEMAND-1).
- The rock-free 200 m across at the crash (LD-ROCK-1). The decided 120 m of 17 Dec is the flat ground, not this.
- A closed cliff line round the start (LD-CLIFF-1). On 14 Dec he asked for a mountain foot he can simply walk up from the start (terrain-direction-12-14). "One way on foot always stays open" is the Level Designer's own rule, not a decision. **Settled 24 Dec: he rejected the closed line.**
- Whether his body weight and heavy movement may be loosened. The Lead reads the liked feel as staying (realistic-world-free-player: "do not loosen them without asking").
- Gun mod sequence, gun building from parts, leagues, swarm boss.

## Records that clash

- Settled: day length is 30 minutes. SYS-ENV-1, SYS-CARRY-1 and SYS-VEHICLE-1 all use it since `fc4ff3860`.
- `reports/Studio - Locked.md` stops at 8 December. The stale lines are in `reports/qa/locks-stale/LIST.md`.
- `food-and-healing-system` still puts the injector square bottom left. `ui-ammo-and-stamina-picks` is later and puts it on the right. The Lead confirmed the right side on 23 Dec.
- The description line of `ui-ammo-and-stamina-picks` still names 2A and the glowing line. Its own text replaces them.
- `gathering-rules-12-16` says trees never come back. `thaw-siege-design` says they grow back. Lead's ruling, 23 Dec: they never come back, and `thaw-siege-design` is a design note, not a decision.
