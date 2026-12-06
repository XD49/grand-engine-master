# Helldivers 2 combat data (Terminid front)

Research sheet, compiled 2026-12-07. Game: Helldivers 2 (Arrowhead Game Studios, released 8 Feb 2024).

**How to read this sheet**

- **[wiki]** = read from helldivers.wiki.gg on 2026-12-07 (page linked in the section's sources).
- **[computed]** = my own arithmetic from wiki numbers, using the wiki damage formula. Not tested in game.
- **[memory]** = from my own knowledge of the game, not confirmed by a source today. Treat as a lead, not a fact.
- **[forum]** = a player's claim on a forum. Anecdote, not data.
- **Patch version:** weapon and stratagem numbers come from the wiki's data tables, which are stamped **"Current Version: 1.007.203"**. Enemy pages carry no version stamp (they are the wiki's current state). The patrol-spawn study is from patch **1.001.104** (Oct 2024) and the wiki itself has archived it as "outdated and unverifiable" - see section 2.
- Armor words used by the wiki data tables: Unarmored = AP0, Very Light = AP1, **Light = AP2, Medium = AP3, Heavy = AP4**, Anti-Tank I = AP5, Anti-Tank II = AP6, Anti-Tank III = AP7.

---

## 1. Mission structure

**Squad and lives** [wiki]
- Squad: 1-4 players.
- Reinforcement budget: **5 per player**, pooled (20 for a full squad). +1 per player with the Increased Reinforcement Budget booster (24).
- When the pool is empty, **1 ticket regenerates every 2:00** (1:30 with the Flexible Reinforcement Budget booster).
- Whole squad dead with no ticket and the main objective not done = mission failed, and the whole operation fails with it. Whole squad dead after the main objective is done = still a success.
- Reinforce is a stratagem (5 inputs, no cooldown). The dead player steers the drop pod and can land on enemies to kill them.

**Mission timer** [wiki]
- Standard mission: **40 minutes**. Blitz: 12. Eradicate: 15. Defense: 25.
- At 0:00 the ship leaves orbit: no more stratagems, no more reinforcements, and the extraction shuttle is called automatically.

**Operations** [wiki]
- An operation is 1-3 missions. Fail one mission and the rest of the operation fails.
- Missions per operation: 1 (difficulty 1-2), 2 (difficulty 3-4), 3 (difficulty 5-10).

**Objectives** [wiki]
- Main objectives: reward 500 Requisition + 100 XP each (before the difficulty multiplier).
- Tactical (optional/side) objectives: up to 5 on a map, 200 Requisition + 50 XP each. Some remove a map hazard (Spore Spewer, Shrieker Nest, Stalker Lair).
- Nests (outposts): light 5 XP / 50 Req, medium 10 / 100, heavy 20 / 150, mega 40 / 200.
- Stars: 1st = main objective, 2nd = all optional objectives, 3rd-5th = share of nests destroyed / full clear.

**Bug nests and bug holes** [wiki]
- A nest is finished when every bug hole in it is closed. Holes keep producing bugs until closed.
- Holes per nest: **light 1-3, medium 4-5, heavy 3-10, mega 11-14**. Stalker Lair 1-2 holes. Shrieker Nest 2-3 mushroom towers.
- How a hole is closed:
  - an **explosive inside the hole** with Demolition Force 20+ (any explosive grenade, Grenade Launcher, Grenade Pistol, Autocannon, Eruptor, Crossbow, Recoilless), or
  - anything with **Demolition Force 40+ on the outside** (Eagle Airstrike, 500kg, Orbital Precision Strike, Orbital Laser, barrages, a drop pod landing on it).
  - Smoke, Stun grenades and throwing knives do not close holes.
- Bile Titan holes (big holes in some heavy/mega nests, difficulty 6+ per one page, 8+ per another) need Demolition Force 40.
- A nest holds idle bugs. When they see a player they try to call a Bug Breach and the holes start producing reinforcements.
- Nests also hold samples and sometimes a crashed pod with a support weapon or backpack.

**Extraction** [wiki]
- Available after all main objectives are done. Go within 50 m of the beacon, use the terminal, enter a direction code.
- **Wait: 2 minutes** (3 with one operation modifier; -30% with the Expert Extraction Pilot booster).
- At least one player must stay inside the 50 m circle the whole time. Leave and there are 20 seconds to come back or the call is cancelled.
- The shuttle (Pelican-1) gives covering fire while it lands. It will not land while enemies block the pad.
- It waits until the first player boards. Then a 20 second countdown starts and it leaves. Reinforcing is off once one player is aboard.
- Samples only count if the player carrying them boards.
- Active extraction point = the hottest patrol-spawn zone on the map (see section 2).

**The 10 difficulty levels** [wiki, names 7-9 from memory]

| # | Name | Missions / op | Main obj. | Optional obj. | Nests on map | New Terminid types (regular spawn pool) | Notes | Reward bonus |
|---|---|---|---|---|---|---|---|---|
| 1 | Trivial | 1 | 1 | 0 | none | Scavenger, Warrior (+ Caustic Spitter) | map radius 250 m | 0% |
| 2 | Easy | 1 | 1-3 | 1 | 4 light | Hive Guard, Pouncer | 300 m; nests and optional objectives start | 0% |
| 3 | Medium | 2 | 1-3 | 2 | 5-9 (3-6 light, 2-3 medium) | Hunter, Bile (Caustic) Spewer, Nursing Spewer, Brood Commander | 350 m; medium nests | +25% |
| 4 | Challenging | 2 | 1-3 | 2-3 | 4-9 (2-5 L, 1-3 M, 1 heavy) | Charger, Stalker (lair), Shrieker (nest), Bile Warrior | 400 m; rare samples; heavy nests; bugs guard small points of interest | +50% |
| 5 | Hard | 3 | 1-3 | 2-3 | 4-9 (3-5 L, 0-3 M, 1-2 H) | Bile Titan (the wiki's Bile Titan page says regular spawns start at 6) | first operation modifier | +75% |
| 6 | Extreme | 3 | 2-3 | 3-4 | 2-9 (1-4 L, 0-4 M, 1-2 H) | Impaler | super samples; Bile Titan holes | +100% |
| 7 | Suicide Mission | 3 | 3 | 3-4 | 2-7 (1-4 L, 0-4 M, 1-2 H) | Charger Behemoth, Spore/Caustic Charger; heavies now guard heavy nests | | +150% |
| 8 | Impossible | 3 | 3-4 | 3-4 | 4-7 (1-3 L, 1-2 M, 2-3 H) | Alpha Commander (replaces Brood Commander), Alpha Warrior | second operation modifier | +200% |
| 9 | Helldive | 3 | 3-4 | 4-5 | 4-7 (0-2 L, 1-3 M, 1-4 H) | - | | +250% |
| 10 | Super Helldive | 3 | 3-4 | 3-5 | 4-9 (0-3 L, 1-3 M, 1-3 H, 0-1 mega) | - | mega nests | +300% |

What changes with difficulty, in one list [wiki]: enemy count and types, **patrol spawn frequency**, shorter Bug Breach cooldown, more main sub-objectives, more optional objectives, more and bigger nests, bigger map (250 m to 400 m radius, capped from difficulty 4), sample types, operation modifiers, reward multiplier.

Sources:
- https://helldivers.wiki.gg/wiki/Missions
- https://helldivers.wiki.gg/wiki/Difficulty
- https://helldivers.wiki.gg/wiki/Bug_Nest
- https://helldivers.wiki.gg/wiki/Bug_Hole
- https://helldivers.wiki.gg/wiki/Extraction
- https://helldivers.wiki.gg/wiki/Reinforce
- https://helldivers.wiki.gg/wiki/Super_Destroyer (mission timers)
- https://helldivers.wiki.gg/wiki/Levels (XP values)

---

## 2. Enemy spawning

**Warning on this section:** the only numeric study is a community test series (Reddit users gergination, Psyker101, GreyMaria, Lexlocatelli), last updated for patch 1.001.104. The wiki has blanked the live page and kept the text as an archive marked "outdated and unverifiable". Use the shapes, not the exact numbers.

**Four kinds of spawn** [wiki archive]
1. **Static** - enemies placed at nests, objectives and points of interest.
2. **Nest spawns** - bug holes produce bugs that stand near the hole until alerted.
3. **Reinforcements** - Bug Breaches.
4. **Patrols** - groups that appear out of thin air and walk across the map.

**Patrols** [wiki archive]
- Appear **~125 m** from the player (seen range 90-140 m), never inside a ~75-85 m "safety bubble" around any player.
- Their path is aimed to pass on or near the player's position at spawn time. They are not alerted when they spawn.
- They spawn on the side facing a random active nest (or the nearest map edge if no nests are left). Nests do not "produce" them.
- They despawn when 175 m+ from every player and not in combat.
- Composition: random pick from templates tied to faction and mission type. Player count changes the composition. No player action was found that changes it.
- Timing model: a "bucket" fills over time; when full, one patrol spawns. Baseline seconds between patrols, **solo, Terminids**:

| Difficulty | 3 | 4 | 5 | 6 | 7 | 8 | 9 |
|---|---|---|---|---|---|---|---|
| Seconds between patrols | 174 | 174 | 155 | 136 | 125 | 113 | 99 |

- Player count: x0.83 with 2 players, x0.75 with 3 (4 not tested).
- **Each group of players more than 75 m apart gets its own patrol timer.** A squad split four ways gets roughly four times the patrols.
- Things that make patrols come faster:
  - Standing near an unfinished objective or a medium/heavy nest (150 m area, full strength inside 50 m): up to ~50% faster.
  - Each nest destroyed: ~10% faster after the first, up to 25% faster with all destroyed (map-wide, permanent). The same act removes that nest's local hot zone. The Bug Nest page also says destroying half the nests raises patrol spawns.
  - **Main objective complete: x0.75 interval (33% more patrols), map-wide.**
  - **Active extraction point: up to ~5.4x faster inside 100 m**, fading out to 250 m. Calling the shuttle itself changes nothing; being near the point does.
  - Spending a reinforcement adds a random amount to the bucket (sometimes up to 6x faster next patrol).
- Things that do **not** change the patrol rate: time spent in the mission, being in combat, stratagem use, using terminals, planet.
- There is a global population cap: with too many enemies alive, no new patrols spawn.
- Worked example from the study (solo, difficulty 9 bots, 110 s baseline): all outposts destroyed 88 s, then main objective done 66 s, then standing in a hot zone 30 s.

**Bug Breach (the alert mechanic)** [wiki]
- A breach is the bug version of calling reinforcements. It happens when a bug has seen and engaged a player (or a sentry / exosuit).
- **Who can call:** Scavenger, Bile Spitter, Pouncer, Hunter, Warrior, Hive Guard, Brood Commander (and their variants). Chargers, Spewers, Stalkers, Titans cannot.
- **Tell:** the caller stops, takes a special stance, makes a retching call and releases an **orange pheromone mist**. Killing or staggering it before the animation ends cancels the call.
- **Cooldown:** one global internal cooldown; while it runs no bug can call. It gets shorter at higher difficulty. Exact values are not on the wiki. Forum claims: about 3 minutes minimum early in the game's life; "roughly 2.5 minutes" at difficulty 9; one tester saw 250 s at difficulty 1 and 150 s as the shortest [forum, 2024].
- The Localization Confusion booster lengthens the cooldown (10% in the study; 35-40% claimed on the forum).
- A breach close to the next patrol spawn can delay that patrol by up to ~1/6 of the baseline.
- **What arrives** [memory]: the ground cracks open at the caller's position and bugs climb out in waves for roughly 20-30 seconds - mostly Scavengers, Hunters and Warriors, with Spewers, Commanders, Chargers and (difficulty 6+) Bile Titans and Impalers mixed in at higher difficulty. Delay from mist to first bugs: a few seconds [memory]. Not found in a source today.
- Some objectives (flag raising, geological survey) trigger scripted breaches that ignore the cooldown [wiki + forum].

**Stealth, sight and noise** [wiki]
- Enemies detect by **sound, then sight**. Sprinting is most visible, prone is least. A prone player can get very close.
- Three states: **Suspicion** (heard something, searches the spot 15-20 s, then goes back), **Alert** (saw a player briefly; quick to call reinforcements if alerted again), **Engaged** (attacking the player or the last known position; nearby enemies join).
- Weapons have a noise radius in the data: Small ~33 m (pistols, SMG, Grenade Launcher, Flamethrower), Medium ~48 m (rifles, shotguns, machine guns), Large ~58 m (Autocannon), Huge ~68 m (Recoilless, EAT).
- Drop pods are loud. Eagle and orbital strikes put idle enemies straight into Engaged, but they only know the direction it came from.
- Night lowers detection range by about 10 m (tested on bots). Fog, blizzards and sandstorms lower it too.
- Killing one member of a patrol alerts the whole patrol. Advice on the wiki: leave patrols alone.
- Shriekers spawn only when a player within ~130-150 m of a Shrieker Nest has been detected. Stalker Lairs spawn Stalkers at intervals while players are nearby; Stalkers come already hunting the player.

**What happens over a mission** [wiki archive + inference]
- There is no time-based escalation. Pressure rises because the squad's own progress raises it: each nest destroyed, the main objective, and above all waiting at extraction.
- Deaths raise it too (reinforcing can pull the next patrol forward), which is how squads fall into a "death spiral".
- The last 2 minutes at extraction are designed to be the peak.

Sources:
- https://helldivers.wiki.gg/wiki/Spawn_Mechanics (blanked)
- https://helldivers.wiki.gg/wiki/Spawn_Mechanics/Archive
- https://www.reddit.com/r/Helldivers/comments/1bdudf3/lets_talk_about_patrols_an_in_depth_analysis_of/ (cited by the wiki; not opened by me)
- https://www.reddit.com/r/Helldivers/comments/1gbepyy/lets_talk_about_patrols_part_3_patch_1001104/ (cited by the wiki; not opened by me)
- https://helldivers.wiki.gg/wiki/Bug_Breach
- https://helldivers.wiki.gg/wiki/Stealth
- https://helldivers.wiki.gg/wiki/Shrieker_Nest , https://helldivers.wiki.gg/wiki/Stalker_Lair
- https://steamcommunity.com/app/553850/discussions/0/6554498588626722462 (breach cooldown forum claims, Mar 2024)

---

## 3. Terminid roster

Columns: AV = armor value of the part (see section 4). "Dur" = durability % of the main body. Weak points are listed as *part: health, AV*. **Movement speed is not on the wiki; the speed column is my memory in words only.** "First difficulty" = first appearance in the regular spawn pool (some appear earlier as a mission target).

Note: in the current game the wiki renames the old "Bile" family to "Caustic" (Bile Spewer = Caustic Spewer, Bile Spitter = Caustic Spitter, Bile Warrior = Caustic Warrior, Spore Charger = Caustic Charger).

| Name | Role | Health: main (AV, dur) + key parts | Attack damage | Speed [memory] | First diff. | Stagger threshold | How players kill it |
|---|---|---|---|---|---|---|---|
| Scavenger | Fodder; **calls breaches** | 60 (AV0, 0%). Head 20 | 40 slash | medium | 1 | 1 | One bullet from anything. Kill first, before it calls. |
| Bile (Caustic) Spitter | Ranged fodder; calls breaches | 60 (AV0). Head 20 | 15 spit + 3/s acid for 4 s; 85 death burst | medium | 1 | 1 | One bullet. Acid slows the player. |
| Pouncer | Leaping fodder; calls breaches | 60 (AV0). Head 20 | 40 slash | fast, jumps | 2 | 1 | One bullet. |
| Hunter | Fast flanker; leaps, tongue slows; calls breaches | 130 at diff 1-3, **160 at diff 4+** (AV0, 0%). Head 40 | 35 slash, 35 pounce, 30 tongue + acid | fast, leaps | 3 (page says 2) | 15 | 2 rifle bullets, or 1 to the head. Shotguns and machine guns. The main killer of players in a swarm. |
| Warrior | Line melee; calls breaches | 250 at diff 1-3, **325 at diff 4+** (AV1, 20%). Head 110/150 (AV1). Legs 75/100 | 55 slash | medium | 1 | 20 | ~5 rifle bullets to the body. Head off = keeps fighting ~3 s then dies (head-loss bleed 200 at 70/s). |
| Bile (Caustic) Warrior | Warrior that bursts acid on death | 325 (AV1, 20%). Head 150 | 55 slash; 85 death burst + acid | medium | 4 (Caustic planets, from 2) | 20 | Same as Warrior; kill at range. |
| Alpha Warrior | Tougher-headed Warrior, summoned in threes by Alpha Commander | 325 (AV1, 20%). Head 150, only 50% to main | 55 slash | medium | 8 | 20 | Body shots. |
| Hive Guard | Armored blocker; hunkers behind front plates | 500 (AV2, 30%). **Head 250, AV3**. Front leg plates 125, AV3. Legs AV1 | 55 slash | slow | 2 | 20 | Medium penetration (AP3) from the front, or shoot the sides/back and legs. Explosives. |
| Brood Commander | Mini-boss; charges; **summons 3 Warriors**; calls breaches | 800 (AV2, 60%). Head 200 (AV2). Legs 170 (AV1) | 70 rush, 55 slash | medium, fast charge | 3 | 25 | Medium-pen weapons, shotguns, legs. Head off = fights on ~4 s (bleed 300 at 75/s). |
| Alpha Commander | Bigger Brood Commander; summons Alpha Warriors | 1,000 (AV2, 70%). Head 250 | 70 rush, 55 slash | medium, fast charge | 8 (replaces Brood Commander) | 25 | As above, more of it. |
| Stalker | Cloaked hunter from a lair; knocks players flying | 800 (AV1, 50%). **Head 175, AV1, fatal**. Back armor AV2 | 35 tongue, 50 strike | very fast, cloaks, retreats | 4 (needs a Stalker Lair) | 30 | Stagger it (Punisher/shotguns), 2 rifle headshots or ~15 body shots. Real fix: find and close the lair. |
| Bile (Caustic) Spewer | Acid stream; some variants lob artillery | 750 (AV2, 50%; AV3 at diff 6+). Head 300 (AV2/3). **Mouth 250, AV0**. Butt 750, AV0, 100% dur | stream 50 + acid; mortar 500 direct / 200 area; 300 death burst | slow | 3 | 30 | Head shots with medium pen, explosives into the sac, Grenade Launcher, Autocannon. Stream kills a player in about a second. |
| Nursing Spewer | Unarmored-looking Spewer, short stream | 750 (AV2, 50%). Head 300 (AV2). Mouth 250 AV0. Butt 750 AV0 100% dur | 50/s stream + acid; 300 death burst; 55 slash | slow | 3 | 30 | Same as Bile Spewer. |
| Charger | Heavy; charges, turns slowly | **2,400 (AV4, 100%)**. Head 1,200 (AV4, 75%, fatal). Leg armor 800 (AV4) over leg flesh 800 (AV2, fatal). **Butt 950, AV0, 80% dur** - destroying it downs the Charger, which then bleeds out | 350 stomp, 90 trample, 30 end of charge | fast in a straight line | 4 | 38 | Anti-tank to the head (1 shot). Or strip a leg with a rocket and shoot the flesh. Or ~28 rifle bullets into the butt. Dodge sideways; it overshoots. |
| Charger Behemoth | Heavier Charger | **3,000 (AV4)**. Head 1,600 (100% dur). Leg armor 1,000. Butt 950 but only 50% to main | same as Charger | fast | 7 (replaces some Chargers) | 38 | Anti-tank to the head. Butt strategy is much weaker. |
| Spore (Caustic) Charger | Charger in a fog cloud, acid death burst | 2,400 (AV4). Head 1,200 | Charger + 300 death burst | fast | 7 (page says 6) | 38 | As Charger; hard to see. |
| Bile Titan | Walking boss; acid spew, stomps | **6,500 (AV4, 100%)**. Head 1,500 (AV4, 95% dur, fatal). Belly sacs 750 each (AV0). Underside 4,000 (AV2) | spew 60 + 85 area + acid; **stomp 1,000** | slow walk, long stride | 5-6 | 50 | Anti-tank to the head; 500kg bomb, Orbital Railcannon, Precision Strike. Popping the sacs stops the spew. |
| Impaler | Burrows its face in; tentacles erupt under players at long range | **4,000 (AV4, 100%)**. **Head 1,250, AV1 (exposed only while tentacles are out), 150% to main**. Tentacle flesh 500 AV1 | 350 stomp; tentacle 35 + 150 explosive | slow | 6 | 50 | Shoot the exposed face with anything while it is attacking; anti-tank otherwise. |
| Shrieker | Flying diver from Shrieker Nests | 80 (AV0). Wings 20, fatal | 50 dive; body falling on a player 40 | fast flyer | 4 (needs a Shrieker Nest) | - | Any gun; shotguns. Destroy the nest towers from range. |
| Dragonroach | Flying fire-breather (sub-faction, replaces Bile Titans where present) | 6,500 (AV4). Head 1,500. Wings 1,500 each AV0 | fire breath, ~100/s burn | flies | 5 | 38 | Anti-tank to the head; wings. |
| Hive Lord | Giant worm, set-piece (sub-faction) | 150,000 (AV5) | rock throws, bile rain, body slam | - | 7 | - | Sustained anti-tank from the whole squad. |

Sub-faction variants that swap in on some planets [wiki]: **Predator Strain** (Predator Hunter 175 HP; Predator Stalker 650 HP, spawns in normal patrols without a lair), **Spore Burst Strain** (fodder that explodes on death), **Rupture Strain** (Warriors, Spewers and Chargers that burrow; Rupture Warrior head and claws AV3), **Caustic Strain**.

How hard they hit, for scale: the player has 125 health. In medium armor a Scavenger kills in 4 hits, a Hunter in 4, a Warrior in 3 [computed, ignoring limb rules]. A Charger stomp or Bile Titan stomp is instant death.

Sources: each enemy's page, e.g.
- https://helldivers.wiki.gg/wiki/Scavenger , /Pouncer , /Hunter , /Warrior , /Hive_Guard , /Brood_Commander , /Alpha_Commander , /Alpha_Warrior
- https://helldivers.wiki.gg/wiki/Stalker , /Caustic_Spewer , /Nursing_Spewer , /Caustic_Spitter , /Caustic_Warrior
- https://helldivers.wiki.gg/wiki/Charger , /Charger_Behemoth , /Caustic_Charger , /Bile_Titan , /Impaler , /Shrieker
- https://helldivers.wiki.gg/wiki/Dragonroach , /Hive_Lord , /Predator_Hunter , /Predator_Stalker , /Rupture_Warrior
- https://helldivers.wiki.gg/wiki/Status_Effects (stagger thresholds)
- https://helldivers.wiki.gg/wiki/Difficulty (first appearance)

---

## 4. Armor and penetration system

All [wiki], Damage page. The page says its damage maths was confirmed as of version 1.001.001.

**The one rule**
- Every enemy *part* has an Armor Value (AV 0-10). Every attack has an Armor Penetration value (AP 0-10).
- **AP > AV: 100% damage** (red hit marker).
- **AP = AV: 65% damage** (white hit marker).
- **AP < AV: no damage, the shot ricochets.**

**What the in-game words mean**

| In-game label | AP | Examples | Can hurt (full / reduced) |
|---|---|---|---|
| Light | 2 | Liberator, Breaker, Punisher, Defender, Diligence, Sickle, Stalwart, Peacemaker | full on AV0-1 (Scavenger, Hunter, Warrior, Stalker), 65% on AV2 (Hive Guard body, Commander, Spewer head) |
| Medium | 3 | Liberator Penetrator, Slugger, Scorcher blast, Machine Gun, Grenade Launcher | full on AV0-2, 65% on AV3 (Hive Guard head) |
| Heavy | 4 | Autocannon, Heavy Machine Gun, Flamethrower, Senator, HE grenade, Anti-Materiel Rifle | full on AV0-3, **65% on AV4 (Charger, Bile Titan, Impaler)** |
| Anti-Tank I | 5 | Railgun, Eagle Strafing Run | full on AV4 |
| Anti-Tank II | 6 | Recoilless Rifle, EAT, Quasar, Orbital Laser | full on AV4-5 |
| Anti-Tank III+ | 7-8 | Thermite, Arc Thrower, Spear, Eagle Airstrike/500kg, Railcannon (7); Precision Strike, 380mm (8) | everything normal |
| - | 10 | Hellbomb, drop pod impact | everything |

Terminid armor in short: AV0 = Scavenger, Pouncer, Hunter, Shrieker, soft sacs. AV1 = Warrior, Stalker. AV2 = Hive Guard body, Commanders, Spewer bodies. AV3 = Hive Guard head and front plates. **AV4 = Charger, Bile Titan, Impaler shells.**

**Angle and ricochet**
- Each weapon has 4 penetration values by hit angle: under 25 degrees, 26-60, 61-80, 81-90. The first three are usually the same; at the extreme angle most guns drop to "Unarmored" and bounce.

**Parts, not a health bar**
- An enemy is a set of parts. Each has its own health, AV, durability, a "% to main" (how much of the damage also goes to the main health pool) and a "fatal" flag.
- The enemy dies when main health is 0 **or** a fatal part is destroyed. That is what a weak point is: a fatal part with low health or low armor (Hunter head 40, Stalker head 175, Charger head 1,200).
- Some parts have a second pool ("bleed"/constitution): a headless Warrior or a Charger with its butt blown off keeps moving for a few seconds, then dies.
- Breakable armor plates (Charger legs, Bile Titan) have their own health and pass nothing through. Break the plate first, then shoot the flesh.

**Durable damage**
- Each attack has two damage numbers: standard, and "vs durable".
- Each part has a durability of 0-100%. Damage dealt = `standard x (1 - durable%) + durable x durable%`, rounded down.
- Rifles have low durable damage (Liberator 90 / 22; Sickle 60 / 6). Explosions and anti-tank are 100% durable (EAT 2,000 / 2,000).
- So big fleshy parts with AV0 but 80-100% durability (Charger butt, Spewer sac, Bile Titan sacs) soak rifle fire but pop to explosives. Example: Liberator on a Charger butt = 90 x 0.2 + 22 x 0.8 = 35 per bullet.

**Explosions**
- Three zones: inner radius (full damage, full AP), outer radius (falls to 0, AP -1), shockwave (stagger only).
- Limbs often have explosive resistance so one blast is not counted many times.
- Prone = 90% less explosion damage in the outer radius (for players).

**Overpenetration**
- A shot can pass through a part and hit the next if its AP beats the armor plus a durability cost. Needs AP2+ on a soft 0%-durable target, up to AP4-6 on tougher ones.

**Stagger**
- Every attack has a Stagger Force; every enemy has a threshold. Meet it and the enemy flinches, is pushed back, and its current action (attack, **breach call**) is interrupted. It does not build up over hits.
- Thresholds: Scavenger 1, Hunter 15, Warrior / Hive Guard 20, Commander 25, Spewer / Stalker 30, Charger 38, Impaler / Bile Titan 50.
- Stagger forces: Liberator 15, Liberator Penetrator / Defender / Sickle 10, Machine Gun 20, Slugger 30, **Punisher 35 per pellet**, Arc Thrower / Railgun 35, Autocannon 30 (+40 blast), EAT / Recoilless / Quasar 50.
- For players: any hit makes them flinch; stagger 10+ interrupts actions; **25+ ragdolls them**.

**Demolition Force** - a separate number for breaking structures. Bug hole: 20 (explosive, inside) or 40 (outside).

Sources:
- https://helldivers.wiki.gg/wiki/Damage
- https://helldivers.wiki.gg/wiki/Status_Effects
- https://helldivers.wiki.gg/wiki/Demolition
- https://invadersfromplanet.space/helldivers-2/ (the datamine site the wiki cites; not opened by me)

---

## 5. Player kit

**Health and stims** [wiki]
- Main health **125**. Parts: head 85 (fatal), torso 60, arms 35, legs 45.
- Broken torso = bleeding 10/s until stimmed. Broken arm = more sway. Broken leg = slow, stamina set to 0 and no regen.
- Takes 50% explosion damage, 50% fire damage, 130% gas damage.
- **Stim:** heals 125 HP every 0.25 s for 4 s (a full heal, and near-unkillable for those seconds), gives unlimited stamina for the duration, clears broken limbs, bleeding and burning.
- Carry **2 at drop, 4 max**. A supply box gives 2. Stim crates on the map refill all. Can be used at full health for the stamina.
- Med-Kit armor: +2 stims carried, 6 s duration.

**Stamina** - used for sprinting, regenerates when not sprinting. **No numbers on the wiki** (no Stamina page). Armor sets the regen rate (below).

**Armor types** [wiki]

| Type | Armor rating | Damage taken | Speed | Stamina regen |
|---|---|---|---|---|
| Light | 50 | **x1.25** | 550 (110%) | 125 |
| Medium | 100 | x1.00 | 500 (100%) | 100 |
| Heavy | 150 | **x0.75** | 450 (90%) | 50 |

- Formulas: damage taken = attack x (1.5 - rating/200) up to rating 150. Speed = 600 - rating. Stamina regen = 200 - rating (rating 100+) or 150 - rating/2 (under 100).
- In-between sets exist (64, 70, 79, 129).
- Helmets and capes have no gameplay effect.

**Armor passives** - one per body armor; the wiki counts 30. Confirmed today from other pages: Med-Kit (+2 stims, +2 s), Engineering Kit (+2 grenades), Fortified (explosion resistance 50% to 75%), Servo-Assisted (+50% limb health), Extra Padding (higher armor rating without the speed loss). Others [memory]: Scout (map pings show enemies, shorter detection range), Democracy Protects (50% chance to survive a lethal hit), Electrical Conduit (95% arc resistance), Inflammable (75% fire resistance), Peak Physique (melee damage, handling), Siege-Ready (more ammo, faster reload).

**Primary weapons** [wiki data, version 1.007.203]. Damage = standard / vs durable. Shotgun damage shown per pellet x pellets.

| Name | Type | Damage | Durable | Pen | Fire rate (rpm) | Magazine | Spare mags max (at drop) | Reload |
|---|---|---|---|---|---|---|---|---|
| AR-23 Liberator | Assault rifle (starter) | 90 | 22 | Light (AP2) | 640 | 45 | 8 (6) | 3.0 s |
| AR-23P Liberator Penetrator | Assault rifle | 65 | 15 | Medium (AP3) | 640 | 45 | 8 (6) | 3.0 s |
| SG-225 Breaker | Auto shotgun | 36 x 11 = 396 | 8 x 11 = 88 | Light | 300 | 16 | 7 (5) | 2.5 s |
| SG-8 Punisher | Pump shotgun | 54 x 9 = 486 | 15 x 9 = 135 | Light | 80 | 16 shells | 60 loose shells (32) | per shell: 0.4 s first + 0.33 s each; full 6.45 s |
| SG-8S Slugger | Pump shotgun, slug | 330 | 90 | Medium | 80 | 16 shells | 60 loose shells (32) | same as Punisher |
| SMG-37 Defender | SMG, one-handed | 110 | 22 | Light | 520 | 45 | 7 (5) | 2.8 s |
| R-63 Diligence | Marksman rifle | 165 | 45 | Light | 350 | 25 | 8 (5) | 2.83 s empty / 2.35 s with a round left |
| PLAS-1 Scorcher | Plasma | 100 + 100 blast (1 m inner / 2 m outer) | 50 + 100 | Light bolt, Medium blast | 350 | 20 | 5 (3) | 2.5 s |
| LAS-16 Sickle | Laser, heat-based | 60 | 6 | Light | 750 (0.33 s spin-up) | ~106 shots / 8.4 s of fire before overheating; cools 6-12 per s by planet temperature; no ammo if never overheated | 3 heat sinks (2) | 2.25 s |

**Sidearms** [wiki data]

| Name | Damage | Durable | Pen | Fire rate | Magazine | Spare (at drop) | Reload |
|---|---|---|---|---|---|---|---|
| P-2 Peacemaker (starter) | 100 | 20 | Light | 900 (semi) | 15 | 8 (5) | 1.8 s / 1.45 s |
| P-19 Redeemer | 70 | 12 | Light | 1,100 | 31 | 6 (4) | 2.15 s / 1.4 s |
| P-4 Senator | 225 | 75 | Heavy (AP4) | 200 | 6 | 40 loose rounds (32) | 2.3 s full, or 1.45 s + 0.65 s per round |
| GP-31 Grenade Pistol | 250 + 400 blast | 250 + 400 | Medium | single shot | 1 | 6 (4) | 1.72 s |

**Grenades** [wiki data]

| Name | Damage | Pen | Radius inner / outer | Fuse | Carry max (at drop) | From supply box | Closes bug holes |
|---|---|---|---|---|---|---|---|
| G-12 High Explosive (starter) | 800 | Heavy inner, Medium outer | 2.5 m / 7 m | 3.5 s | 5 (4) | 3 | yes |
| G-6 Frag | 500 + 35 fragments of 110 | Medium | 4 m / 10 m | 2.4 s | 6 (4) | 4 | yes |
| G-16 Impact | 400 | Heavy | 2.5 m / 7 m | on impact | 5 (4) | 3 | yes |
| G-123 Thermite | sticks; burns 150/s, then 2,000 blast | Anti-Tank III (AP7) | 1.5 m / 2.5 m | 2.9 s | 3 (2) | 2 | - |

**Support weapons** (called in by stratagem: 5-6 inputs, 7.75 s call-in, 480 s cooldown, except EAT) [wiki data]

| Name | Unlock | Damage | Durable | Pen | Fire rate | Magazine | Spare (at drop) | Reload |
|---|---|---|---|---|---|---|---|---|
| MG-43 Machine Gun | Lvl 1, free | 90 | 23 | Medium | 630 / 760 / 900 | 175 | 3 (2) | 4.55 s, must stand still |
| M-105 Stalwart | Lvl 1, 3,500 Req | 90 | 22 | Light | 700 / 850 / 1,150 | 250 | 3 (2) | 5.9 s, can move |
| GL-21 Grenade Launcher | Lvl 5, 6,000 | 400 blast (3.5 m / 7.5 m) | 400 | Medium | 160 | 10 | 3 (2) | 3.55 s |
| FLAM-40 Flamethrower | Lvl 10, 6,000 | ~150 per s (wiki infobox) + burning 100/s for 3 s | same | Heavy | stream | 150 units | 5 (3) | 4.0 s |
| AC-8 Autocannon | Lvl 10, 7,000 | 325 + 150 blast | 260 + 150 | Heavy shell, Medium blast | 190 | 10 (two 5-round clips) | backpack: 50 rounds | 2.6 s first clip + 1.25 s second; teammate-loaded 0.66 s per clip |
| GR-8 Recoilless Rifle | Lvl 5, 6,000 | 3,200 + 150 blast (HEAT). HE mode 750 + 800 | 3,200 | Anti-Tank II (AP6) | single | 1 | backpack: 5 shells (5); supply box +3 | 6.1 s solo, must stand still; **1.7 s with a teammate loading** |
| EAT-17 Expendable Anti-Tank | Lvl 3, 3,000 | 2,000 + 150 blast | 2,000 | Anti-Tank II | single use | 1 | none - thrown away | no reload; **70 s cooldown**; 2 launchers per pod [memory] |
| RS-422 Railgun | Lvl 20, 10,000 | 600 safe, up to 1,500 at full 3 s overcharge (explodes in your hands past that) | 225 to 562 | Anti-Tank I (AP5) | ~34-60 | 1 | 20 rounds (10) | 1.2 s |
| LAS-99 Quasar Cannon | Lvl 18, 7,500 | 2,000 + 150 blast | 2,000 | Anti-Tank II | 3.03 s charge, then a cool-down (see section 11) | unlimited | - | - |
| ARC-3 Arc Thrower | Lvl 15, 7,000 | 250, jumps to a second target, short stun | 100 | Anti-Tank III (AP7) | ~1 per s (1 s charge) | unlimited | - | - ; range 55 m |

Sources: each weapon's page ("Detailed Weapon Statistics" block), e.g.
- https://helldivers.wiki.gg/wiki/AR-23_Liberator , /AR-23P_Liberator_Penetrator , /SG-225_Breaker , /SG-8_Punisher , /SG-8S_Slugger , /SMG-37_Defender , /R-63_Diligence , /PLAS-1_Scorcher , /LAS-16_Sickle
- https://helldivers.wiki.gg/wiki/P-2_Peacemaker , /P-19_Redeemer , /P-4_Senator , /GP-31_Grenade_Pistol
- https://helldivers.wiki.gg/wiki/G-12_High_Explosive , /G-6_Frag , /G-16_Impact , /G-123_Thermite
- https://helldivers.wiki.gg/wiki/MG-43_Machine_Gun , /M-105_Stalwart , /GL-21_Grenade_Launcher , /FLAM-40_Flamethrower , /AC-8_Autocannon , /GR-8_Recoilless_Rifle , /EAT-17_Expendable_Anti-Tank , /RS-422_Railgun , /LAS-99_Quasar_Cannon , /ARC-3_Arc_Thrower
- https://helldivers.wiki.gg/wiki/Helldiver , /Stim , /Armor , /Armor_Passives

---

## 6. Stratagems

**How a call-in works** [wiki + memory for the beam detail]
1. Hold the stratagem key (Ctrl on PC) - the menu opens and the player can still walk but not shoot.
2. Type the **direction code** (3-8 arrow inputs). A wrong input resets that code.
3. For most, a **beacon ball** appears in hand. Throw it. It sticks where it lands (it can stick to enemies).
4. A light beam marks the spot (red for strikes, blue for supply drops [memory]). After the **call-in time** the strike or pod arrives. Drop pods kill whatever they land on.
5. The stratagem goes on **cooldown**. Most have unlimited uses per mission; Eagles have a set number of uses before a long rearm; the Orbital Laser has 3 uses per mission.
- **Slots: 4 chosen stratagems per player**, plus mission ones everyone gets (Reinforce, Resupply, Hellbomb when needed, SEAF Artillery if captured).
- Stratagems stop working near a Stratagem Jammer (bots) and during Ion Storms.

**Main stratagems** [wiki]. "Up." = with the relevant ship modules.

| Stratagem | Inputs | Call-in time | Cooldown | Uses | Unlock |
|---|---|---|---|---|---|
| Reinforce | 5 | not listed | 0 | squad ticket pool | given |
| Resupply | 4 | 8 s | 180 s (up. 162), **shared by the squad** | unlimited | given |
| NUX-223 Hellbomb (objective) | 8 | 10 s | 30 s | unlimited | given by mission |
| SEAF Artillery | 4 | not listed | 14 s | 5 shells | side objective |
| Eagle Strafing Run | 3 | 2.4 s | 15 s between uses (up. 8) | 4 (up. 5), then rearm | Lvl 1 |
| Eagle Airstrike | 4 | 4.1 s | 15 s (up. 7-8) | 2 (up. 3) | Lvl 1 |
| Eagle Cluster Bomb | 5 | 4.1 s | 15 s (up. 8) | 4 (up. 5) | Lvl 3 |
| Eagle Napalm Airstrike | 4 | 4.1 s | 15 s (up. 8) | 2 (up. 3) | Lvl 5 |
| Eagle 110mm Rocket Pods | 4 | 3.4 s | 15 s (up. 8) | 3 (up. 4) | Lvl 10 |
| Eagle 500kg Bomb | 5 | 3.45 s | 15 s | 1 (up. 2) | Lvl 15 |
| Eagle Rearm | 5 | 0 | **150 s rearm (up. 120)** - all Eagles share it | - | given |
| Orbital Precision Strike | 3 | 4.45 s (up. 3.45) | 80 s (up. 72) | unlimited | Lvl 1 |
| Orbital Gatling Barrage | 5 | 3.05 s (up. 2.05) | 70 s (up. 63) | unlimited | Lvl 1 |
| Orbital Gas Strike | 4 | 4.45 s (up. 3.45) | 75 s (up. 67.5) | unlimited | Lvl 1 |
| Orbital Airburst Strike | 3 | 4.45 s (up. 3.45) | 90 s (up. ~77) | unlimited | Lvl 5 |
| Orbital 120mm HE Barrage | 6 | 7.45 s (up. 6.45) | 180 s (up. 162) | unlimited | Lvl 5 |
| Orbital 380mm HE Barrage | 7 | 8.45 s (up. 7.45) | 240 s (up. 216) | unlimited | Lvl 8 |
| Orbital Napalm Barrage | 6 | 7.45 s (up. 6.45) | 240 s (up. 216) | unlimited | Lvl 18 |
| Orbital Laser | 5 | 2 s (up. 1) | 300 s (up. 270) | **3 per mission** | Lvl 15 |
| Orbital Railcannon Strike | 5 | listed as 0 s (auto-targets the biggest enemy) | 180 s (up. ~154) | unlimited | Lvl 20 |
| Machine Gun Sentry | 5 | 7.75 s (up. 4.75) | 90 s | unlimited | Lvl 1 |
| Gatling Sentry | 4 | 7.75 s (up. 4.75) | 150 s | unlimited | Lvl 5 |
| Mortar Sentry | 5 | 7.75 s (up. 4.75) | 180 s (up. 162) | unlimited | Lvl 8 |
| Autocannon Sentry | 6 | 7.75 s (up. 4.75) | 150 s | unlimited | Lvl 13 |
| Rocket Sentry | 5 | 7.75 s (up. 4.75) | 150 s | unlimited | Lvl 15 |
| Tesla Tower | - | 7.75 s (up. 4.75) | 120 s | unlimited | Lvl 15 |
| Anti-Personnel Minefield | 4 | 7.75 s (up. 4.75) | 120 s (up. 108) | unlimited | Lvl 1 |
| Support weapon drops (MG, Stalwart, GL, Flamer, Autocannon, Recoilless, Railgun, Quasar, Arc) | 5-6 | 7.75 s (up. 4.75) | 480 s (up. 432) | unlimited | see section 5 |
| Expendable Anti-Tank | 5 | 6.75 s (up. 3.75) | 70 s (up. 63) | unlimited | Lvl 3 |
| Supply Pack / Jump Pack / Shield Generator Pack | 6 / 5 / 6 | 9.75 s | 480 s (up. 432) | unlimited | Lvl 1 / 8 / 20 |
| Portable Hellbomb (backpack) | 5 | 9.75 s | 300 s (up. 270) | unlimited | warbond, 110 medals |
| Patriot / Emancipator Exosuit | 7 | not captured | 420 s | 3 per mission (raised from 2) | Lvl 25, 20,000 Req |
| Fast Recon Vehicle | not captured | not captured | not captured | - | - |

Sentries [wiki]: health 400 (600 upgraded). Machine Gun Sentry 175 rounds, Gatling 500 rounds at 1,600 rpm, Autocannon 24 shells, Mortar 36, Rocket 32. A sentry runs until its ammo is gone. They shoot through players.

**Ship modules that change stratagems** [wiki] - 30 modules, 6 ship sections x 5 tiers, bought with samples (+ Requisition from tier 4). Each affects only the player who bought it.

| Section | Effects, tier 1 to 5 |
|---|---|
| Patriotic Administration Center | support weapons arrive with full ammo; support weapon cooldown -10%; backpack cooldown -10%; Resupply boxes fully refill support weapons; support weapon reload -10% |
| Orbital Cannons | less blast falloff; barrages +1 salvo; orbital cooldown -10%; HE barrage spread -15%; orbital blast radius +10% |
| Hangar | **Eagle cooldown -50%**; Eagle rearm -20%; **+1 Eagle use per rearm**; +1 bomb on multi-bomb Eagles; rearm a further -10% if called early |
| Bridge | **orbital call-in -1 s**; minimap enemy ping radius +50%; better drop pod steering; stratagem fire damage +25%; **all cooldowns -5%** |
| Engineering Bay | sentry / emplacement / Resupply cooldown -10%; sentry health +50%; emplacements launch at once; arcs jump to one more enemy; **support weapons launch at once (call-in -3 s)** |
| Robotics Workshop | **sentries launch at once (call-in -3 s)**; sentry ammo +50%; sentries turn faster; sentries take 50% less blast damage; mortars aim at marked targets |

Total cost of all 30: 3,830 common, 2,920 rare, 305 super samples, 335,000 Requisition.

**Boosters** - a 5th loadout slot, one per player, effect applies to the whole squad (e.g. full ammo/stims/grenades at drop, +1 reinforcement each, faster extraction).

Sources:
- https://helldivers.wiki.gg/wiki/Stratagems
- https://helldivers.wiki.gg/wiki/Ship_Modules
- Individual pages: /Eagle_Airstrike , /Eagle_500kg_Bomb , /Eagle_Cluster_Bomb , /Eagle_Strafing_Run , /Eagle_Napalm_Airstrike , /Eagle_110mm_Rocket_Pods , /Eagle_Rearm , /Orbital_Precision_Strike , /Orbital_Gatling_Barrage , /Orbital_Gas_Strike , /Orbital_Airburst_Strike , /Orbital_120mm_HE_Barrage , /Orbital_380mm_HE_Barrage , /Orbital_Napalm_Barrage , /Orbital_Laser , /Orbital_Railcannon_Strike , /A/MG-43_Machine_Gun_Sentry , /A/G-16_Gatling_Sentry , /A/M-12_Mortar_Sentry , /A/AC-8_Autocannon_Sentry , /A/MLS-4X_Rocket_Sentry , /A/ARC-3_Tesla_Tower , /MD-6_Anti-Personnel_Minefield , /NUX-223_Hellbomb , /SEAF_Artillery , /B-1_Supply_Pack , /B-100_Portable_Hellbomb , /EXO-45_Patriot_Exosuit , /Reinforce , /Resupply (all under https://helldivers.wiki.gg/wiki/)

---

## 7. Ammo economy

**Where ammo comes from** [wiki]
1. **Resupply stratagem:** one pod with **4 supply boxes**, 8 s call-in, **180 s cooldown shared by the whole squad** (162 s upgraded). One box per player if shared fairly.
   - One box gives: primary and sidearm mags (Liberator +8 = full; Breaker +7; Defender +7; Scorcher +5; Punisher/Slugger +60 shells; Senator +40 rounds), support weapon ammo (Machine Gun / Stalwart +2 belts, Grenade Launcher +3 mags, Autocannon +5 clips, Recoilless +3 shells, Railgun +10), **2 stims**, 2-4 grenades.
2. **Supply Pack** (backpack stratagem, 480 s): carries 4 of the same boxes, usable on yourself or handed to teammates. Refilled only from Resupply pod boxes.
3. **Ammo boxes on the map** at small points of interest: about half a supply box of ammo (Liberator +4 mags), no stims or grenades. Separate stim crates (refill all stims) and grenade cases (refill all grenades) sit beside them.
4. Dead players' dropped support weapons and backpacks can be picked up again.

**Starting load** [wiki]
- Players drop with about two thirds of their ammo and half their stims and grenades: Liberator 6 of 8 spare mags, 2 of 4 stims, 4 of 5 grenades. One booster (Hellpod Space Optimization) makes everyone drop full.

**Reload behaviour**
- **Magazine weapons throw away the rest of the magazine on reload.** Ammo is counted in magazines, not bullets [wiki data + Rock Paper Shotgun review].
- Round-fed weapons (Punisher, Slugger, Senator) load one round at a time and waste nothing; they can be topped up between shots.
- Reloading with a round still chambered is faster on some guns (Diligence 2.35 s vs 2.83 s; Redeemer 1.4 s vs 2.15 s).
- Belt machine guns, Autocannon and Recoilless have long reloads; MG-43, Autocannon and Recoilless need the player to stand still. A teammate wearing the backpack can load for you (Recoilless 6.1 s to 1.7 s).
- Heat weapons (Sickle, Quasar) use no ammo if kept under the overheat line.
- The player character calls out "Reloading!", "Last reload!", "Out of ammo!" - the ammo state is voiced.

**How often a player runs dry** - no measured figure found. What the numbers allow [computed]:
- Liberator at drop: 7 magazines x 45 = **315 bullets = about 30 seconds of held trigger** in total.
- That is at most ~60 Warriors (5 bullets each) or ~150 Hunters (2 each) with perfect aim and no wasted partial magazines. Players in the forum thread below report under 25% accuracy.
- One supply box every 180 s refills it. So a rifle-only player in constant combat empties faster than Resupply returns; the gap is covered by stratagems, the support weapon, grenades, map ammo boxes and the sidearm.

Sources:
- https://helldivers.wiki.gg/wiki/Resupply
- https://helldivers.wiki.gg/wiki/Supplies
- https://helldivers.wiki.gg/wiki/B-1_Supply_Pack
- weapon pages in section 5 ("Mags from Supply", "Mags from Ammo Box", "Starting Magazines")
- https://www.rockpapershotgun.com/helldivers-2-review

---

## 8. Time-to-kill feel

**Small arms** [computed from wiki numbers; difficulty 4+ health; point-blank, no falloff]

| Target | Liberator (90 / 22, AP2) | Notes |
|---|---|---|
| Scavenger, Pouncer, Spitter (60 HP) | **1 bullet** | 0.09 s between bullets at 640 rpm: a burst sweeps a pack |
| Shrieker (80 HP) | 1 bullet | |
| Hunter (160 HP; head 40) | **2 body, 1 head** | |
| Warrior (325 HP, 20% durable; head 150) | **5 body** (76 per bullet), or 2 to the head then ~3 s of headless flailing | ~0.4 s of fire |
| Stalker (800 HP, 50% durable; head 175) | 15 body (56 per bullet) or **2 head** | ~1.3 s of body fire, while it knocks you down |
| Hive Guard (500 HP, AV2) | ~12 into the unplated body (65% damage); front plates and head (AV3) **bounce** | Liberator Penetrator: ~10 body |
| Brood Commander (800 HP, AV2, 60% durable) | ~25 body (≈32 per bullet); legs (AV1) 3 bullets each | more than half a magazine |
| Spewer (head 300 AV2; sac 750, 100% durable) | 6 to the head; **35 into the sac** (22 per bullet) | explosives are the answer |
| Charger | cannot hurt the shell. **~28 into the butt** (35 per bullet), then it bleeds out over ~7.5 s | |
| Bile Titan, Impaler shell | no damage | Impaler's exposed face (1,250 HP, AV1): ~14-16 bullets |

Other primaries on a Warrior [computed]: Breaker 1 full blast (396) at close range; Punisher 1 blast (486) and it staggers; Slugger 1-2; Diligence 2-3 body; Defender 4.

**Heavies** [computed unless marked]

| Weapon | Charger (head 1,200 HP, AV4, 75% durable) | Charger Behemoth (head 1,600, 100% durable) | Bile Titan (head 1,500, AV4, 95% durable; body 6,500) |
|---|---|---|---|
| Recoilless Rifle (3,200, AP6) | **1 head shot** | 1 head shot | **1 head shot**; ~2-3 to the body |
| EAT / Quasar (2,000, AP6) | 1 head shot | 1 head shot | 1 head shot on paper (2,000 vs 1,500); misses on the forehead plates are common [memory] |
| Railgun (AP5) | 2 head shots at full overcharge (~796 each); 4 in safe mode (~319 each) | 3 at full overcharge | 3 head shots at full overcharge |
| Autocannon (AP4 = AV4, 65%) | ~7 head shots (~179 each) - poor | worse | not practical from the front; belly/sacs only |
| Thermite grenade (2,000, AP7) | 1 stuck grenade usually kills [memory] | 1-2 [memory] | 2+ [memory] |
| Eagle 500kg Bomb | kills in the inner radius [memory] | kills | kills on a direct hit [memory] |
| Orbital Railcannon Strike | kills [memory] | kills [memory] | kills or nearly kills [memory] |
| Drop pod (reinforce / supply) landing on it | kills (AP10) | kills | kills on a head/back hit [memory] |

The pattern: fodder dies in 1-2 bullets, the middle tier in a third to a half of a magazine, and heavies ignore rifles completely until someone brings one of 5-6 specific answers, each on a long reload or cooldown.

**Enemy counts on screen** - no measured data found. Qualitative: PC Gamer's review calls the numbers "huge"; GamesRadar says "hundreds, perhaps thousands" per mission. From memory: a mid-difficulty (4-6) patrol is roughly 8-15 bugs and a breach brings 20-40 over its duration; at difficulty 9-10 fights of 40-80 bugs with 2-5 Chargers and 1-3 Bile Titans alive at once are normal. Treat as unverified.

**Kill counts per mission** [forum, Steam thread "How many kills do you get?", 19 May 2024, before difficulty 10 existed]
- Per player, bugs, difficulty 7: 250-500; 200-500; 180-350 (one 499).
- Two players, difficulty 9: 417 each.
- One player: 300-800 in general; one objective-focused Helldive player: 100-300.
- So a full squad on a 40-minute bug mission at difficulty 7+ lands at very roughly **800-2,000 kills** [my inference from those anecdotes]. That is about 20-50 kills per minute for the squad, heavily bunched into breaches and extraction.

Sources:
- sections 3-5 for the inputs; formula from https://helldivers.wiki.gg/wiki/Damage
- https://steamcommunity.com/app/553850/discussions/0/6369856944155233234
- https://www.pcgamer.com/helldivers-2-review/
- https://www.gamesradar.com/helldivers-2-review/

---

## 9. Progression

[wiki unless marked]
- **XP and level:** XP comes from objectives (100 main, 50 optional), nests (5-40), 20 per player extracted, plus leftover mission time, all multiplied by difficulty (+0% to +300%). Level gates which stratagems can be bought (level 1 to 25 for the full original list).
- **Requisition Slips** (cap 50,000): earned per objective and from pickups; spent to **buy stratagems** (1,500 to 20,000 each) and the top two tiers of ship modules.
- **Samples** (common cap 500, rare 250, super 100): picked up on the map and kept only if the carrier extracts. Rare from difficulty 4, super from difficulty 6. Spent on **ship modules** (section 6).
- **Medals** (cap 250): 1-15 per mission by difficulty (operation totals 1 at difficulty 1, 18 at 5, 36 at 10), 1-3 from map pickups, 15 per daily personal order, 35-100 per community major order. Spent in **Warbonds**.
- **Warbonds:** battle-pass-style pages that never expire. Each page unlocks after spending a set number of medals on earlier pages. They hold almost all **primary weapons, sidearms, grenades, armor and boosters**, plus some stratagems. One standard warbond is free; the others cost Super Credits [1,000 each - memory], which are bought or found in small amounts on the map.
- **Difficulty unlock:** completing an operation at a difficulty unlocks the next one [memory].
- **Superstore:** rotating armor sets for Super Credits.
- Nothing levels up the character's stats. Progress is a wider toolbox, not bigger numbers; a level 1 Liberator is the same gun at level 100 (weapon attachments were added later through per-weapon levels - the wiki has an "Attachments" table per gun; details not checked).

Sources:
- https://helldivers.wiki.gg/wiki/Levels
- https://helldivers.wiki.gg/wiki/Requisition_Slips
- https://helldivers.wiki.gg/wiki/Sample
- https://helldivers.wiki.gg/wiki/Medal
- https://helldivers.wiki.gg/wiki/Warbonds
- https://helldivers.wiki.gg/wiki/Ship_Modules

---

## 10. What people say makes the fight loop feel good, and the complaints

**What works** (paraphrased; each from a review I opened today)
- **Friendly fire and accidents are the fun, not a flaw.** Eurogamer's reviewer died more to squadmates than to enemies and calls the ease of accidents one of the game's best features. https://www.eurogamer.net/helldivers-2-review (Emma Kent, 14 Feb 2024)
- **Typing the stratagem code under fire.** Eurogamer compares it to entering the Konami code while being shot at; Rock Paper Shotgun compares it to a fighting-game input. It turns a menu pick into a skill with a risk. https://www.rockpapershotgun.com/helldivers-2-review (Ed Thorn, 13 Feb 2024)
- **Small costs inside ordinary actions.** RPS points at reloading early wasting the bullets left in the magazine: the basics load the "management section of your brain" as the horde closes in. Same link.
- **Stratagems are spectacle with a purpose, and they are better combined.** RPS and GamesRadar both praise watching strikes land and stress that each tool has a right moment and that squads cover each other's gaps. https://www.gamesradar.com/helldivers-2-review/
- **Enemy types force different reactions.** PC Gamer: huge numbers, and each kind makes you run, hold, dive or switch weapon; no single element carries it, they "all conspire together". Sound (gunfire, reload clacks, bug noise, soldier shouts) is singled out. https://www.pcgamer.com/helldivers-2-review/
- **Weight and movement.** Eurogamer notes the heft of recoil, explosions and pod impacts; Game Informer calls the combat "all meat, no gristle" with fluid movement and the dive-to-prone. https://www.gameinformer.com/review/helldivers-2/bullet-heaven (Sarah Thwaites, 19 Feb 2024)

**Common complaints**
- **Grind and a gear wall:** PC Gamer felt a grind after ~20 hours - you need better gear for higher difficulties, and higher difficulties to earn it. (Same PC Gamer link.)
- **Technical problems:** bugs, crashes and launch server queues are in most reviews' negatives (search snippets from PC Gamer, Windows Central, Prima Games; not read in full).
- **Balance swings / nerfs to favourite weapons** (Railgun in March 2024, flamethrower in August 2024) and the developer's "60 day" plan to buff everything back. The wiki's own text names patch 1.001.104 as the end of the "60 Days Commitment" [wiki for the name; the rest is memory].
- **Heavy-enemy spam at high difficulty** - too many Chargers and Bile Titans for the anti-tank available, before the September 2024 rebalance [memory].
- **Loss of control:** ragdolling, slows from acid and Hunter tongues, stims being interrupted (the wiki's change log shows "stimming is no longer interrupted by stagger" was patched in 1.006.300) [wiki for the patch, memory for the complaint].
- **Patrols spawning on top of players** early on; the spawn study says patch 1.000.103 added the safety bubble for all players [wiki archive].
- **Repetition:** a small set of objectives; Rock Paper Shotgun and Game Informer both note similar biomes and objectives.

---

## 11. Not verified, and what I tried

1. **Enemy movement speeds** - no numbers anywhere I could reach. The wiki enemy infoboxes have no speed field; a web search for speed data returned only descriptions. The speed column in section 3 is my memory in words.
2. **Bug Breach numbers** - the delay from the call to the first bugs, the cooldown per difficulty, and exactly what and how many arrive. The wiki's Bug Breach page gives only who can call, the tell and "cooldown gets shorter with difficulty". Forum claims (about 3 min early on, ~2.5 min at difficulty 9, 150-250 s) are in section 2 and marked. Breach contents are from memory.
3. **Patrol sizes and compositions** - not on the wiki. The spawn study says "random templates" with no counts.
4. **The whole patrol timing model** - from the wiki's archived Spawn Mechanics page (patch 1.001.104), which the wiki itself marks outdated and unverifiable. I did not open the Reddit posts it cites. Terminid baselines for difficulty 1, 2 and 10 and the 4-player multiplier were never measured.
5. **helldivers.fandom.com** - blocked by a Cloudflare bot check for curl; I did not try to get around it. Nothing in this sheet comes from Fandom.
6. **Official patch notes** - not opened directly. Patch facts come from change logs quoted on wiki pages.
7. **Stamina numbers** (sprint duration, drain rate) - the wiki has no Stamina page; only the armor regen stat was found.
8. **Typical enemy counts on screen** - no measured source. Review quotes plus my memory only.
9. **Kills per mission** - only one 2024 Steam thread of player anecdotes (15 of 40 posts visible), before difficulty 10. The squad total is my inference.
10. **How often players run out of ammo** - no data found; section 7 gives a computed envelope only.
11. **All time-to-kill numbers in section 8** are computed from wiki health/armor/damage with the wiki formula, not tested in game. Not modelled: damage falloff with range, rounding order when the 65% rule and durability combine, which part a shot actually lands on, and whether an oversized hit on a non-fatal armor plate passes its excess to main health. The Thermite, 500kg, Railcannon and drop-pod rows are memory.
12. **Quasar Cannon fire cycle** - wiki infobox (dated 1.001.201) says "~3.34 rpm"; the 1.007.203 data block says 3.03 s charge and cooling values of 8 / 6.7 / 5.7 that I could not read with certainty (per-second cooling or seconds, by planet temperature). The Sickle's "6-12 per s" cooling has the same ambiguity.
13. **Flamethrower damage** - infobox says 150 per second; the data block lists 2 fire per hit plus a 100/s burn status. Hit rate not given, so the direct figure is the infobox's.
14. **Difficulty at which some bugs first appear** - the wiki disagrees with itself: Hunter 2 (its page) vs 3 (Difficulty table); Bile Titan regular spawns 5 (table) vs 6 (its page); Bile Titan holes 6 vs 8; Caustic Charger 6 vs 7.
15. **Difficulty names 7-9** (Suicide Mission, Impossible, Helldive) - from memory; the pages I read confirmed names for 1-6 and 10.
16. **Exosuit call-in time, Fast Recon Vehicle stats, Tesla Tower code, EAT "2 launchers per pod"** - not captured from the wiki; marked in the table.
17. **Armor passives list** - the wiki builds it from a template I did not expand; only five passives were confirmed from other pages, the rest are memory.
18. **Warbond price (1,000 Super Credits), difficulty-unlock rule, beacon beam colours** - memory.
19. **Reviews** - PC Gamer, GamesRadar, Eurogamer, Rock Paper Shotgun and Game Informer pages were fetched and the relevant paragraphs read; IGN could not be fetched. Scores were not captured from the pages (a search snippet gives PC Gamer 86). The nerf-backlash and heavy-spam complaints are from memory, not from a source opened today.
20. **Weapon numbers may differ from launch-era numbers** many guides quote: the sheet uses the wiki's current data (1.007.203), after several large balance patches (for example the Liberator is 90 damage here, 55-60 at launch [memory]).
