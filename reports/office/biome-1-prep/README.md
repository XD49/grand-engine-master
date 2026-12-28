# First biome: what is written (prep for the talk)

State: 29 Dec 2026. Sources: `origin/main:reports/shared-memory/`, `origin/survival/crash-rebuild-1:.../LAYERS.md`. Only collected. Nothing here is a proposal.
From the log = the log `park-12-12-early`, with entry number. A quote is his words unless the line says otherwise.

**Counts (before the additions at the end):** 70 decided, 22 open, 2 clashes, 4 maybe a clash, 3 questions.
**What blocks the first biome most:** nobody has said how far the dead tree forest reaches. All rules for trees, loot, machines and border need that area first.

## The smallest set of questions

**Update, 29 Dec, after this page (`biome-1-dead-forest-decisions`): questions 1 and 2 are answered, question 3 is open in a new form. Details at the end.** The counts above are from before.

1. [ANSWERED 29 Dec: one part of the low land, placed by the rules] **How far does the dead tree forest reach: is it all of the near, low land (tier 1), or one part of tier 1 with other parts beside it?**
   Reason: every placing rule needs its area, and it also decides if the tier 1 boss and daughters stand in this biome. Blocks GENERATION, then ENEMY.
   Choices in the notes: "Some might be same difficulty but have different resources. Like Minecraft." (`biomes-by-rule-in-four-tiers`); the Level Designer's study parts, not his words: Valley floor, Open slopes, Low ridges, Far low land. Never asked.
2. [ANSWERED 29 Dec: the whole game moves to the 12 km land] **Is it built on the land the game has now, or on the new 12 km land?**
   Reason: tiers and biome parts exist only on the 12 km study land; the game still runs the old land of about 5 km. Blocks GENERATION.
   Choices in the notes: these two lands (`island-world-idea`, `ld-land-is-not-the-games-land`). Never asked as a question for this biome.
3. [OPEN, new form: first the tier 1 craft list, then materials, then placing] **What does each wreck piece hold?**
   Reason: layer 8 of the crash (contents) has no approved list. Blocks LOOT.
   Choices in the notes: the Lead's list, see L-O1. Asked 28 Dec, not answered (from the log 640 to 655).

Not on this list, because building can start without them: swarm size, tree speed, ore, forest fire, first thing made.

## What the 28 Dec word on the forest overrules

His words, 28 Dec (`start-camp-dead-tree-forest`): "This comments overrule anything said before that block this..."
- Start land "a burned northern river valley" (14 Dec, `terrain-direction-12-14`): now the dead tree forest. The file does not say if the river valley stays under it.
- Camp at the forest EDGE (11 Dec, `start-camp-dead-tree-forest`; the Lead's reading of "Yes to 1 and 2"): now the wreck goes INTO the forest.
- No fellable tree near the crash (22 Dec, `story-v5-rebel-crash`): now plenty of wood nearby.
- Only 2-3 thin burnt trees by the fire (18 Dec, `first-loop-play-12-18`): same.
Not overruled: the locked first night, the wake place, the crash types.

## 1 GENERATION

### Decided: first biome
- **G-D1** Start biome = dead tree forest. "I have decided that the first and easy biome we are in is the dead tree forest... where wood is easy.. so we teach the player start from the easiest place and go on out from there..." 28 Dec, `start-camp-dead-tree-forest`.
- **G-D2** The crash goes into it, the forest comes in a later pass. "I think it need to crash into a dead tree forest.." and "we add the forest in in the later pass tho..." 28 Dec, `start-camp-dead-tree-forest`.
- **G-D3** Trees near, none at the hull, by seed: 'at the hull there is no tree.. nearby we need plenty of tree so it is easy to learn about tending fire.. procedurally generated through seed'. 28 Dec, from the log 556. Replaces "no fellable tree" (22 Dec). Numbers (12 trees at 8 to 40 m, 8 lying pieces) are the Lead's stand-ins.
- **G-D4** New crash layout every seed, same wake place. "it need to always be different layout.. we can still wake up at the same position nearby the same item.. but they outside that need to be different always" 28 Dec, `wreck-different-every-seed`.
- **G-D5** Three crash types. "yes more crash types" 28 Dec, `wreck-different-every-seed`.
- **G-D6** Water near the crash has no rule. "leave it to chance.." 28 Dec, `wreck-different-every-seed`. Replaces the 17 Dec camp rule beside water (`biomes-are-a-system`).
- **G-D7** Lone old hulls belong to this biome. "a low chance we can find a hull just around the forest.. so it is not link to the crash site.. but a characteristic of this biome" 28 Dec, `wreck-different-every-seed`.
- **G-D8** Hulls on their side: "yes built side lying hulls in to layer 3", "yes 50%". 29 Dec, `wreck-different-every-seed`.
- **G-D9** The crash may lie on a slope and cuts a flat shelf. "if the angle is high.. cant we just place it on that angle ?" then yes. 29 Dec, `landmarks-built-in-layers`. Replaces the flat 120 m start (17 Dec, `biomes-are-a-system`).
- **G-D10** Thick trees are rare near camp and more common farther out; near camp mostly thin poles. "so it spawn more in further rings" 12 Dec, `wood-stack-and-cutting-proposal`. Older than the forest word; nothing in that word speaks against it.
- **G-D11** Layers 1 to 4 passed. "yes pass layer 4" 29 Dec, `landmarks-built-in-layers`.

### Decided: whole world (also holds here)
- **G-D12** Biomes are a system, the start may be an exception. "I want the biome to be a system. However I think our starting area can be an exception. For other biomes it should be a system." 17 Dec, `biomes-are-a-system`.
- **G-D13** Biome and tier go together. "The biome and tier progression have to be thought out together." 17 Dec, `biomes-are-a-system`.
- **G-D14** By rule, not luck. "I think it should be by rule only. And we random it only with seed. So it position change but dont need chances." 25 Dec, `biomes-by-rule-in-four-tiers`.
- **G-D15** Four tiers are the base. Tier 1 is very big and its far part has harder enemies. 25 Dec, `biomes-by-rule-in-four-tiers`.
- **G-D16** Landmarks shape the land. "Yes crash shape the land. All thing can shape the land to help the biomes or its land mark procedule generation". 28 Dec, `landmarks-shape-the-land`.
- **G-D17** Cliffs stand free, no gates. "Try to have a more simle rule. Instead of putting cliff between where there is loot. Try putting loot on the cliffs. So we can spawn cliff more freely." 24 Dec, `cliffs-free-loot-on-cliffs`.
- **G-D18** Every cliff keeps one path you can walk without gear. 25 Dec, `radar-and-charger-answers-12-25`.
- **G-D19** World is 12 km across, blizzard ring at the edge. "Agree 12 km" 25 Dec, `island-world-idea`. Replaces 8 km and the island (16 Dec). Study land only so far.
- **G-D20** Slope limit for buildings 35 degrees; 24 daughters split 14/6/2/2 over tiers 1 to 4. 26 Dec, `one-building-kit`. Replaces six per tier. So tier 1 has 14.
- **G-D21** More landmark layers: natural places, scavenger nests, old rebel bases; daughters running, crippled or dead. "Agree to daughter in 3 states and all ur suggestion in there." 26 Dec, `landmark-variety`. Counts are the Lead's stand-ins.

### Open
- [ANSWERED 29 Dec] **G-O1** How far the forest reaches and what borders it. Never asked. (Question 1)
- [ANSWERED 29 Dec] **G-O2** On which land it is built. Never asked for this biome. (Question 2)
- **G-O3** How dense the forest is. Never asked as a rule. A look target exists: his picture of 11 Dec, thin bare poles 2-5 m apart (`start-camp-dead-tree-forest`). Tunable.
- **G-O4** The crash cuts a lane of felled and burnt trees. Lead's plan (28 Dec), not his words (`start-camp-dead-tree-forest`).
- **G-O5** Does the first biome use the biome system, or stay the exception of G-D12? Never asked after 28 Dec.
- **G-O6** Which natural landmarks, nests or rebel bases stand in the first biome. Never asked. Only world counts exist (stand-ins).

### Clash: none found
### Maybe a clash
- **G-M1** A: "dont need chances" (25 Dec, `biomes-by-rule-in-four-tiers`). B: "a low chance we can find a hull" (28 Dec, `wreck-different-every-seed`). Not both if A also covers small things; both if A is only about biomes. B is newer.

## 2 RULES

### Decided: first biome
- **R-D1** LOCKED: the first night as played 28 Dec. "the walk feel right..with how cold the night is.." and "this is the rigth feeling.. lock it.." About -19 between fires; the other wreck fires burn on as safe points. `first-night-fire-and-shelter`. Replaces crash fires dying one by one (22 Dec, `story-v5-rebel-crash`).
- **R-D2** A normal fire is enough here. "a normal fire should carry him through the night too in the starting zone... it should be that easy first.." 27 Dec, `first-night-fire-and-shelter`. Replaces the 20 Dec reading that fire alone freezes.
- **R-D3** The fire needs care. "fire should need abit tending during first night" 27 Dec, `first-night-fire-and-shelter`.
- **R-D4** Low wind. "starting zone should have lower wind as standard. only have higher wind in other zone" 27 Dec, `first-night-fire-and-shelter`.
- **R-D5** The start area is predictable, mild weather. 13 Dec, `cold-zero-rule`. No blizzard at home: 16 Dec, `exploration-design-talk-12-16`; replaces "The blizzard at 2% at the starting point is okay for me." (13 Dec, `weather-system-approved`). See R-M1.
- **R-D6** The start is the warmest place of the map. 15 Dec talk, `terrain-direction-12-14` (exact day of the rule not clear in the file).
- **R-D7** By day it drains a little until clothes are made; clothes unlock the free day. "that would unlock the feel of free exploration" 24 Dec, `sleeper-play-1-12-24`; flat day about -4, `frozen-soldiers-first-clothes` (18 Dec). Goes with "No rope during the day now." (19 Dec, `free-day-hard-night`): the free day is now earned.
- **R-D8** The game starts at night, 20:00. "dont need to give more time" 22 Dec, `story-v5-rebel-crash`.

### Decided: whole world
- **R-D9** Cold is the gate. "Cold is the main thing." 24 Dec, `cliffs-free-loot-on-cliffs`. Height = colder (`two-tracks-up-and-out`, 25 Dec).
- **R-D10** Night is hard by two things. "Night seige is hard because - more enemy patroling and - the cold. Only that" 24 Dec, `night-siege-rule`.
- **R-D11** Night length. "10 minutes night is okay." 22 Dec, `story-v5-rebel-crash`.
- **R-D12** Things grow back: sticks and rocks, and "at the end trees have to grow back too". 18 Dec, `thaw-siege-design`. Replaces "Trees never come back" (16 Dec, `gathering-rules-12-16`; the note's wording).
- **R-D13** Twigs lie everywhere, more under trees. "we can always walk a bit out and grab twigs and branches; it is always around you, just that there are many under the trees" 17 Dec, `gathering-rules-12-16`. Amount cut to about 1/3 on 18 Dec, `first-loop-play-12-18`.
- **R-D14** Snow does not hide things to gather. "I don't think we should have snow hide things for gathering." 16 Dec, `gathering-rules-12-16`.
- **R-D15** A roof keeps snow off fire, wood and ground. "Yes.. and that is how roof work everywhere" 26 Dec, `first-night-fire-and-shelter`.
- **R-D16** Forest fire uses its own simple rule per tree. 12 Dec, `forest-fire-two-rule-sets`. Direction only; its brief still needs his yes. A forest should burn only from an unreasonably big fire, with enough wind and trees near; a dry windy day was not approved (12 Dec midday, from the log, no entry number; the log's words). Flying embers: later (13 Dec, same file).
- **R-D17** Rocks round the fire come first, then logs may tip and creep. "we have to build a way so we can put rocks around the campfire first.." 29 Dec, `campfire-rock-ring`.

### Open
- **R-O1** Can the start forest burn, and when is that built? What it takes is known (R-D16). For this biome: never asked. Not blocking.
- **R-O2** How fast trees grow back. Slowly is the Lead's word (18 Dec, `thaw-siege-design`). Not answered. Tunable.
- **R-O3** Does the forest change wind, snow depth or sight? Lead's proposal of 11 Dec (`start-camp-dead-tree-forest`): deeper snow, less wind, less sight. His yes is not in the file.
- **R-O4** What grows in the forest besides dead trees. Living spruce as "ISLANDS" got his yes on 15 Dec (`terrain-direction-12-14`; the note's word), for the older start land. For the forest: never asked.

### Clash: none found
### Maybe a clash
- **R-M1** A: no blizzard at home (16 Dec, `exploration-design-talk-12-16`), low wind (27 Dec, `first-night-fire-and-shelter`). B: blizzards uncover new wrecks, yes (20 Dec, `scrap-and-raw-materials-talk`); he also wished for blizzards at the camp (19 Dec, `pull1-play-verdict-12-19`). Not both for the land close to the start: with no blizzard, nothing new is uncovered there. Both if the biome is bigger than "home". The low wind is newest, but it does not name blizzards.

## 3 LOOT AND MATERIALS

### Decided: first biome
- **L-D1** Wood is the first material. "this means many of wood nearby so we teach player that wood can be use for fire.. with axe..." 28 Dec, `start-camp-dead-tree-forest`.
- **L-D2** More to find near the hull. "More stuffs near hull to loot" 28 Dec, `first-night-fire-and-shelter`. What it is: L-O1.
- **L-D3** The axe may cut wreck pieces. "Allow it" 22 Dec, `story-v5-rebel-crash`.
- **L-D4** Six items of the first wreck: coat, tin of food, matches, flare, blanket, ammo case. 23 Dec, `wreck-finds-decisions`. Which piece holds which: L-O1.
- [CHANGED 29 Dec: the cloth for the first warm clothes lies near the wreck] **L-D5** First clothes come from frozen soldiers. "yes frozen soldiers as the source of the first cloths." 18 Dec, `frozen-soldiers-first-clothes`. Changed 23 Dec: a dead man's coat may be worn at once at half strength (`wreck-finds-decisions`).
- **L-D6** The gun is found, not in the hand. "should we pickup the gun on the ground somewhere ? not in the hand already like this ?" 24 Dec, `sleeper-play-1-12-24`. Replaces waking with the rifle (22 Dec, `story-v5-rebel-crash`). It is the rifle in the hull: Lead's reading, `night-siege-rule`.
- **L-D7** First finds may lie frozen near the crash and thaw with a small fire. "that can be like a more easier task" 24 Dec, `more-to-do-than-cores`. His idea, no build order.

### Decided: whole world
- **L-D8** Wrecks give metal, machines give components; quite a few old cold wrecks lie on the map, all by seed. 20 Dec, `scrap-and-raw-materials-talk`.
- **L-D9** Gather by size: small = pick up, medium = work it, big = haul. "I agree to all. Only some notes." 16 Dec, `gathering-rules-12-16`.
- **L-D10** Bulk pieces have kilos. "we can add the item unit (eg. 3 rocks. / 5 logs.) but add overall weight at the end too (35kg)" and "yes I think it stay physical pieces... and we call it log and how many kg each have." 29 Dec, `weight-units-and-kilos`.
- **L-D11** One system for wood, rocks, ore. "should be the same system" 29 Dec, `weight-units-and-kilos`.
- **L-D12** Rocks are as common as sticks. 18 Dec, `first-loop-play-12-18`.
- **L-D13** Each kind of place has one common thing and one rare thing. "good to know it exists" 19 Dec, `free-day-hard-night`.
- **L-D14** Loot on cliffs, not behind them. 24 Dec, `cliffs-free-loot-on-cliffs`.
- **L-D15** Colour only on human things, loot, machines; loot by grade: white, blue, gold, orange-red. "I think in nature if there are important loot then it is exception too" 28 Dec, `colour-marks-what-he-reacts-with`.
- **L-D16** Food: hot gives warmth, stamina, health; cold gives less. "Food cold give only stamina + health regen and it is less effective." 23 Dec, `wreck-finds-decisions`. Replaces eating at the fire only (same day, same file).
- **L-D17** Cores from far, high finds for weapons: "The two tracks feed each other." 25 Dec, `two-tracks-up-and-out`. Later tiers.
- **L-D18** Sticks, worn cloth, loot and components are counted, with no weight in recipes; only logs, rock, ore and metal use kilos there (the Lead's wording, also in the mail `msgs/20261228-193717-home-to-office-brief.md` on `origin/inbox`). His words cover sticks and cloth: "agree that loots like stick and worn cloths are counted items with no weight in recipes" 29 Dec, `weight-units-and-kilos`. Settles the Lead's proposal of the same day.

### Open
- [29 Dec: the Lead's list is NOT approved] **L-O1** What each wreck piece holds. Asked 28 Dec, not answered. (Question 3) Lead's list, from the log 640: Nose = wake, start fire, axe, rifle, bench; Mid = main loot; Tail = far reward; Engine = long fire; small parts = shelter, landmark, metal.
- **L-O2** What a lone old hull in the forest holds. Never asked. For other old wrecks: metal (L-D8).
- **L-O3** The forest's own common thing and rare thing (L-D13). Common = wood follows from L-D1. The rare one: never asked.
- [ANSWERED 29 Dec: no ore] **L-O4** Is there ore in the first biome? Never asked. Known: "Iron mining comes later for bulk metal" (20 Dec, `scrap-and-raw-materials-talk`; the note's words). Ore colour also not decided.
- [SOURCE ANSWERED 29 Dec: hand rocks everywhere in the forest, big rocks only in the river; the ring's price is still open] **L-O5** Where rocks come from, and what a rock ring costs. Asked, not answered (from the log 681).
- [ANSWERED 29 Dec: logs + wreck metal by kilos; prices are stand-ins; same note] **L-O6** Bench made of logs or of wreck metal; craft prices. Asked, he moved it to the crafting talk (from the log 678 and 681). Round 1 was put to him on 29 Dec with the Lead's stand-in of logs plus wreck metal, unanswered (from the log 684).

### Clash
- [ANSWERED 29 Dec: axe, bench, clothes, ammo; `crafting-round-1-12-29`] **L-C1** The first thing made. Asked, not answered (from the log 678); put to him again on 29 Dec, with the Lead's pick axe, bench, clothes, ammo, still unanswered (from the log 684).
  - A: "BENCH FIRST, WEAPON SECOND." (the note's words for his decision) 20 Dec, `scrap-and-raw-materials-talk`.
  - B: clothes first (18 Dec, `frozen-soldiers-first-clothes`), and "we might need to teach the first craft item as the first feels like 0 clothes. This would be awesome" 24 Dec, `sleeper-play-1-12-24`.
  - Not both: weapon and clothes cannot both be the first thing made at the bench. It decides what must lie near the crash: metal or cloth. B is newer, but his "we might need to" (same file `sleeper-play-1-12-24`) is not a firm order.
  - Between them: on 22 Dec weapon-first was dropped, with ammo as the Lead's pick (`story-v5-rebel-crash`).

### Maybe a clash
None left. Ore in the next hauling test is for a playground (from the log 683), so it does not speak against iron coming later.

## 4 ENEMY

### Decided: first biome
- **E-D1** The first night has a small patrol: 3 to 5 weak units, winnable by anyone. "Agree to all. You are spot on on what I want" 22 Dec, `story-v5-rebel-crash`.
- **E-D2** Machines keep coming all night. "More enemy through out the night." 28 Dec, `first-night-fire-and-shelter`. Replaces nothing after midnight (22 Dec). Three visits is the Lead's number (from the log 563).
- **E-D3** Each visit brings new ones, up to about nine alive. "partrl can be more than six.. if it spawn quite far then lets do around 9 first" 28 Dec, `enemy-ai-method`. Replaces at most 3, then 6.
- **E-D4** The first sleeper is the four-legged charger. "I like its mechanic" 24 Dec, `board-answers-12-24-night`. Replaces the Knocker.

### Decided: whole world
- **E-D5** Machines do their own job; he chooses the fight. "I think just have them come as it's own behaviour.. and let the player choose if they want to fight or not" 28 Dec, `enemy-ai-method`.
- **E-D6** They look at fires and gunshots. "the enemy check the fire and check area around it.. like curious and looking around .. curious of what happen" 28 Dec, `enemy-ai-method`.
- **E-D7** Snow and slope slow them too. "every thing slow movement player have enemy should have something similar" 28 Dec, `enemy-ai-method`.
- **E-D8** Sleepers: many, not marked, come back elsewhere. "we might need many of them and also respawnable" and "it shouldnt respawn at the same place too" 24 Dec, `sleepers-many-and-respawn`.
- **E-D9** One siege does not unlock a stage; a boss does, in its own biome. "Agree with boss have its own biomes." 25 Dec, `stage-unlock-is-a-boss`. The tier 1 boss is the nearest.
- **E-D10** Old wrecks: sometimes a scout or a few machines, never a siege. 20 Dec, `scrap-and-raw-materials-talk`.
- **E-D11** Staying home is safe from the Watcher. "Just staying and camping at base shouldnt raise attention." 25 Dec, `attention-follows-progress`.
- **E-D12** Loot lies until night, then the hauler comes; scavenger robots roam. "I think the hauler can come only at night." 26 Dec, `story-holy-foundry`.
- **E-D13** Bases of the machine faith stand in the world, some active. "So we can choose to raid it. Or not." 26 Dec, `enemy-territory-bases`. Direction.
- **E-D14** Machines glow ice blue only. "The enemy use only Ice blue for their glowy energy source.." 28 Dec, `colour-marks-what-he-reacts-with`.

### Open
- **E-O1** Which machine kinds live in the forest, and is any kind only there? Never asked. Known kinds: patrol units, charger, raid swarm, scavengers, hauler. Building can use the patrols of today.
- **E-O2** Do the tier 1 boss and daughters stand in the forest? Never asked. Follows from question 1.
- **E-O3** How many sleepers, how far, how often they return. The note says not decided. 3 within 300-600 m is the Lead's number for the first test (`sleepers-many-and-respawn`).
- **E-O4** Patrols after the first night. In the build of 28 Dec, later nights had none (from the log 563). His rule R-D10 says night = more patrols. Never asked as a number.
- **E-O5** Own special behaviour per machine kind. He said "After this play", so it waits (28 Dec, `enemy-ai-method`).
- **E-O6** The Lead's site plan (post, base, great site; one job per region). 26 Dec, asked, not answered in `enemy-territory-bases`; the daughters (G-D20) cover a part.

### Clash
- **E-C1** Swarm size in the raid. Named as open with him (from the log 681).
  - A: 80 alive, 20 hunting, 5 biting. Decided after play 2, 19 Dec, `siege-play-1-verdict-12-19`; no exact words in the file.
  - B: 40/12/3 in the numbers sheet, 'played + liked, stays'. 29 Dec, from the log 681; the log's words, not his.
  - Not both: one raid has one size. B is newer. Does not block the biome.

### Maybe a clash
- **E-M1** A: "Just staying and camping at base shouldnt raise attention." (25 Dec, `attention-follows-progress`). B: "patrol or walk to fire and observe fire.. and if they see us they try to kill us" (28 Dec, `enemy-ai-method`). Both if A is only about the Watcher and B only about patrols. B is newer.
- **E-M2** A: "Sleeper is the hint of the enemy in the next zone." (24 Dec, `sleeper-hints-next-zone`; an idea). B: the first sleeper is the charger he already fought in the first raid (24 Dec night, `board-answers-12-24-night`). Not both if the sleeper must show an enemy he has not met. B is newer.

## Already built or passed (do not ask again)

From `LAYERS`, branch `survival/crash-rebuild-1`; not yet in the build he plays.
- Wind direction from the land. Site search up to 200 m, 10 m from water.
- Three crash types by seed, on twelve seeds. Side-lying hulls at 50% on the tumbled type.
- Fixed wake place, start fire, wood pile.
- Land shaped by the crash: furrow, banks, beds, burnt ground, flat shelf.
- NOT built: layers 5 to 9 (5 is in work), the forest, lone hulls.
In the build he plays (from the log): patrols with own job, longer hull fire, trees by seed near the hull.

## Notes used and not read

**Searched or read in part, not in full:** `foundation-terrain-decisions`, `weather-system-approved`, `siege-play-1-verdict-12-19`, `the-watcher-idea`, `pull1-play-verdict-12-19`, `story-holy-foundry`, `wood-stack-and-cutting-proposal`, `low-biome-geyser-idea`, `one-building-kit`, `sleep-and-blizzard-open`, log entries before 640.
Also searched this way: `night-loop-and-matches-idea`, `proximity-crafting-and-camp`, `survival-progression-principles`, `mountains-look-nice-by-nature`, `systemic-game`.
**Read in full, nothing used for this biome:** `map-procedural-ground-handmade-places` (a liked direction, not a locked plan), `reach-number-12-16` (tiers by cold, later steps).
**On this subject, not read:** `wood-and-tree-cutting-feedback`, `inventory-direction-12-16`, `snow-drift-three-layers`, `valheim-world-size`, `balance-tiers-coop-decisions`, `enemy-redo`, `two-sides-war`, `ice-and-wet-decisions-12-15`, `trail-packs-each-pass`, `crafting-mechanic-12-16` (only searched), `fire-play-feedback-12-11`.

## Weak points of this page

- The notes are the Lead's. Without quote marks it is the note's wording of his decision.
- The names first biome, starting zone, starting area, home and tier 1 are used as if they were one. No note says they are. Question 1 is about this.
- Never asked = not found in the shared notes. A talk that was never written down would be missed.
- Which question blocks is this page's judgement, not his word.
- From the log before 640 only search hits were read. A small answer there can be missing.
- The Office's own prep page on crafting (from the log 678) was not opened.

## Added by the Office Lead (after reading the page)

- **Loot, missed above:** `item-sheet-decisions`, 16 Dec. A first list of 11 things on the ground got his "Agree": cobble, edge rock, log jam, reed heads, dead twigs, boughs, dead trees, charred bark, grass tufts, dead machine, lone boulder. Each has a place rule from the land. It was made for the older start land (river bank, burned stand, open floor), so which of them lie in the dead tree forest was never asked. The forest word overrules only what blocks it.
- **Same note:** dead machines lie where their heat ran out (cold open places), "totally agree". Fire starter is one counted item, kindling, with a different source per place. An axe is stick and rock only.
- **Rules, missed above:** `leave-camp-proposal-12-15`, 15 Dec. No placed goal or story beat as the reason to go out ("still a scripted game"). The near area must hold things on the ground, designed "per sub-biome of the first biome" (the note's words). So the first biome was once thought of as having parts. That supports asking question 1; it doesn't answer it.
- **E-C1 swarm size:** ruled by the home Lead on 29 Dec: 40/12/3 stays. Not his own word.
- Checked: no shared note I found says how far the forest reaches or on which land it is built.
- **Crafting answers of 29 Dec** came after this page: L-C1 and L-O6 are settled. So the near ground must hold what the axe, the bench (logs, wreck metal) and the clothes (a coat, cloth) need.
- **Daughters, 29 Dec** (`molten-metal-and-stolen-machines`): a daughter foundry is a place to steal a machine from; hauled home it teaches recipes. This matters here only if daughters stand in the forest (question 1).

## His decisions of 29 Dec, after this page

Source: `biome-1-dead-forest-decisions` on main, and home's mail `20261228-210043`. Without quote marks it is the note's wording.

- **Place:** the forest is one part of the low land (about 600 m is the Lead's figure), placed by the rules, not by hand. "We can start putting one of the biomes in the low land is this deadtree forest."
- **Land:** the whole game moves to the 12 km land. "I think A is okay. Im traveling. No need to test that often". Built behind a switch, OFF at first.
- **Weather:** always sheltered from wind. "Dead forest should always be this temperature because wind get stuck from the trees." The note reads this as: cold comes from the night, not from wind.
- **Rocks:** hand rocks everywhere in the forest, big ones only in the river. "rock has to be every where too".
- **Ore:** none in the forest.
- **First warm clothes:** the cloth lies near the wreck. "So it only reward exploration not try to risk our whole life on first night".
- **With the coat:** he walks the whole forest by day.
- **Way out:** the pickaxe. It brings iron, and later better and faster vehicles.
- **Hot food in tier 1:** yes, his idea is a tin can. Details not designed.
- **Look:** sticks, kindling and small rocks get fatter.
- **Agreed from the Lead's small picks:** machines are today's patrols plus the charger as a sleeper; the crash cut a lane of felled and burnt trees; deeper snow and shorter sight.
- **Still open:** the tier 1 craft list, what each wreck piece holds, what a rock ring costs, and whether the tier 1 boss and daughters stand in this forest (E-O2; no answer found).
