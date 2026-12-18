# Path of Exile loops, chains and popular builds: study for the weapon-mod system

Written 2026-12-19. Follow-up to `poe-support-gems-study.md`.

## 0. How to read this

- **[V]** = I read it in a source today. The source is named or listed in section 12.
- **[M]** = from general knowledge of the game. Not checked today.
- **[unverified]** = I looked and could not confirm it.
- PoE1 = Path of Exile 1 (wiki shows patch 3.30). PoE2 = Path of Exile 2 (wiki shows 1.0.0).
- Wiki text was read through the wikis' public data API. The normal wiki pages refused automated reading.
- poe.ninja refused automated reading (HTTP 403). So no first-hand popularity percentages. See section 11.

## 1. Short answer

1. **"Burst never triggers burst" is not a PoE1 rule.** The earlier study was wrong to present it as one.
2. PoE1 lets an explosion kill an enemy, and that enemy explode, and so on through a whole pack. The wiki says so directly. [V]
3. PoE1 also lets a triggered skill trigger another skill. The wiki says so directly. [V]
4. What PoE1 limits is different: one trigger per skill, a cooldown on every trigger, on-kill instead of on-hit, damage from the enemy's life, and "cannot shock" style lines on single items.
5. **PoE2 did add a rule close to the earlier claim.** Patch 0.2.0: herald kills can no longer set off heralds. Patch 0.1.0e: an explosion that triggered itself was called a bug and removed. [V]
6. So the director's memory is right, and GGG later closed that exact loop in PoE2. Both facts are true.
7. The game's current chain (burst on every bounce landing) is not a self-trigger at all. It is the allowed kind. Details in section 9.

---

# Part A. What the rules really are

## 2. The real rule set

### 2.1 Trigger rules (PoE1 wiki, "Trigger" page) [V]

| Rule | Exact wording or meaning | Mark |
|---|---|---|
| Triggers can chain | "Triggered skills may trigger other skills, as long as each skill only has a single trigger." | [V] |
| One trigger per skill | "A skill can never have two triggers." A second trigger disables the skill. Source: patch 1.2.2. | [V] |
| Triggers usually have a cooldown | Triggered skills "typically have a cooldown (or comparable limitation)". | [V] |
| Cost is paid | A triggered skill pays its mana cost. Since 3.15.0. | [V] |
| Not a "use" | A triggered skill is not "cast" or "used". So "when you cast" effects do not fire from it. | [V] |
| No Vaal, no reservation skills | These can never be triggered. | [V] |
| Proxies do not chain | Totems, traps and mines cannot trigger other skills. One named exception. | [V] |
| Independent cooldowns | Each triggered skill has its own cooldown. Two copies of the same skill share one. | [V] |

The wiki's own example of a trigger chain: a trigger fires Frenzy, Frenzy crits, the crit triggers Tornado. [V]

### 2.2 Cooldowns and the server tick [V]

- The server runs in frames of **33 ms**.
- A cooldown can only finish at the start of a frame. So cooldowns round up to a multiple of 33 ms.
- Cast On Critical Strike has a 150 ms cooldown. In practice that is 165 ms, about 6 triggers a second.
- More cooldown recovery helps only at breakpoints: 14% gives 132 ms, 52% gives 99 ms, 128% gives 66 ms.
- Cast when Damage Taken: 250 ms. Cast when Stunned: 100 ms. Mjölner: 250 ms (was 150 ms before 3.15.0).
- The hard floor is one trigger of the same skill per 33 ms frame. [M]

### 2.3 Explosions (PoE1 wiki, "Explode" and "Secondary damage" pages) [V]

- Explosions deal "secondary damage". That is a hit that is neither attack nor spell.
- Damage is usually a share of the dead enemy's maximum life.
- An explosion is a real hit. It **can** crit, be converted to another element, apply ailments and apply on-hit effects.
- Item and passive explosions have a base crit chance of 0%. Flat crit chance can raise it.
- An item explosion does not get stats from the skill that made the kill.
- The key sentence: "Explosions may cause further explosions if the conditions are met, such as a Herald of Ice explosion that freezes and kills another enemy." [V]
- Two sources of the **same** explosion add their chance. They do not give two explosions.
- Two **different** explosions roll apart and can both blow up the same enemy.
- An exploded enemy leaves no corpse. An exploded corpse is used up.
- Explosion damage cannot be reflected to the player.

So the earlier line "explosions are secondary damage that cannot crit or apply effects" is wrong. They can do both.

### 2.4 The explosion sources, one by one

| Source | What it does | Its own limit | Mark |
|---|---|---|---|
| Herald of Ice | Enemy you shatter explodes for cold damage. Shatter = killed by a hit while frozen. | Needs a frozen enemy. Flat damage, not life-based. Only the player's kills count, not totems or minions. Bosses cannot shatter. | [V] |
| Herald of Thunder | Kill a shocked enemy. A storm then hits nearby enemies 4 times a second for a duration. | "The storm cannot shock." | [V] |
| Herald of Ash | Overkill damage burns nearby enemies. | A burn, not a hit. Burn kills cannot shatter. | [V] |
| Inpulsa's Broken Heart (chest) | Shocked enemies you kill explode for 5% of their life as lightning. | "which cannot Shock". Was 5-10% until patch 3.5.0. Radius 2.2 m. | [V] |
| Crusader chest mod ("explody chest") | Enemies you kill explode for a small share of life as physical damage. | Chance-based. Exact current numbers not read today. | [M] |
| Profane Bloom (Occultist) | Cursed enemies you kill may explode for a quarter of their life as chaos. | Chance. Needs a curse on the enemy before the kill. Radius 2.2 m. | [V] |
| Obliteration (wand) | 20% chance for the same quarter-life chaos explosion. | Adds to Profane Bloom's chance. No second explosion. | [V] |
| Gratuitous Violence (Gladiator) | Bleeding enemies you kill explode for 20% of life as physical. | Needs bleed first. | [V] |
| Asenath's Gentle Touch (gloves) | Enemies killed near your cursed corpses explode for 3% of life. | Low damage. Needs a curse. | [V] |
| Infernal Blow | Hit enemies get a debuff and explode on death. | "Explosions ... will not apply further debuffs to untouched enemies, preventing chaining explosions." | [V] |
| Abberath's Hooves | Kill an ignited enemy and the burn spreads within 2 m. | A spread of burn, not a hit. Blocked by most explosions. | [V] |
| Detonate Dead | Blows up one corpse. Part spell, part life-based explosion. | One corpse per cast. The corpse is used up. | [V] |
| Detonate Dead of Chain Reaction | One cast walks through up to 8 nearby corpses. | Hard cap 8. Less damage and slower cast than the base gem. Nerfed 3.26.0. | [V] |
| Volatile Dead | Corpses become seeking fire orbs. | Max 60 orbs. Explosion 3-4% of corpse life. | [V] |
| Explosive Arrow | Arrows stick, then explode together as one hit. | Arrows that pierce, fork or chain cannot stick. Cap on arrows per enemy. | [V] |
| Oro's Sacrifice | Sword. Gives a frenzy charge on ignite. No explosion of its own. | Used with Infernal Blow or Flicker Strike. | [V] |
| Pyroclast Mine | Mine that launches fire projectiles. Not a chain mechanic. | Not read in detail. | [M] |

Notice Infernal Blow. GGG wrote one line so that this one skill does not chain. They did it per skill, not as a law of the game.

### 2.5 The three kinds of "it keeps going"

This is the distinction that matters.

| Kind | What it is | Fuel | PoE1 | PoE2 |
|---|---|---|---|---|
| **(a) Pack chain** | An explosion kills a new enemy. That enemy explodes. | Living enemies. Each one explodes once. | Allowed. Celebrated. [V] | Allowed, but heralds cannot feed heralds since 0.2.0. [V] |
| **(b) Self loop** | The character triggers its own skills forever with no enemy needed. | Self-damage, flask charges, mana, cooldowns. | Allowed. Tuned down every few patches. [V] | Mostly blocked. Triggered skills cannot make energy. [V] |
| **(c) Same-target repeat** | One hit causes many explosions on one enemy. | Nothing. It is free damage. | Not possible with on-kill effects. On-hit triggers have cooldowns. [V] | A self-triggering explosion was fixed as a bug in 0.1.0e. [V] |

- Kind (a) ends by itself. It runs out of enemies.
- Kind (b) ends when the fuel fails. One wrong item and the loop stops, or the character dies.
- Kind (c) is the only one GGG treats as a mistake every time.

## 3. The build the director most likely remembers

### 3.1 Best match: the Herald of Ice + Herald of Thunder chain in PoE2 early access (0.1, Dec 2024 to Apr 2025)

How it worked:

1. You freeze a pack and kill one enemy with an attack. It shatters. [V: gem text]
2. Herald of Ice makes it explode for cold damage. [V]
3. That explosion kills nearby shocked enemies. [M]
4. Herald of Thunder fires on each kill of a shocked enemy. It sends lightning bolts at nearby enemies. [V: wiki description]
5. The bolts kill frozen enemies. They shatter. Herald of Ice fires again. [M]
6. Repeat until the screen is empty.

What closed the loop:

- The Polcirkeln ring. Chilled enemies can shatter as if frozen. So Herald of Ice fires far more often. [V: guide and wiki mention]
- Call of the Brotherhood ring. It converts lightning damage to cold. So the lightning bolts chill and freeze. [V: the item has a lightning-to-cold mod. Its role in this exact loop is M]
- This fits the director's memory closely: ice explosion, a conversion step between cold and lightning, and a second piece that turns it back into a trigger.
- A build guide of that time said the chain could "continue indefinitely" in good conditions. [V: search summary of the guide]

What GGG did:

- Patch **0.2.0** (April 2025): "The on-kill effects of Herald skills can no longer trigger from kills caused by Herald skills." [V]
- The Herald of Ice gem now reads: shattering an enemy "with a non-Herald Attack Hit". [V]
- The same patch cut Herald of Ice radius from 1.8 m to 1.6 m and Herald of Thunder from 1.6 m to 1.4 m. [V]
- Players rebuilt the chain with a non-herald hit as a bridge. A 2026 guide uses a stun shockwave between the two heralds. [V]
- So GGG removed the free two-part loop. It did not remove the chain. It made the chain need a third part.
- Why GGG did it: I found no developer statement. [unverified]

### 3.2 Second match: the PoE1 "InpulsaBomber" (2018, patch 3.1 to 3.4)

A PoE1 forum guide from patch 3.2 describes this loop: [V]

1. Kill a shocked enemy.
2. Inpulsa's chest makes it explode for lightning damage.
3. The Three Dragons helmet makes lightning damage freeze instead of shock.
4. The frozen neighbours die from the same blast and shatter.
5. Herald of Ice makes each shattered enemy explode for cold damage.
6. With Three Dragons, cold damage shocks. Added lightning damage on the herald helps too.
7. The newly shocked enemies die and explode from Inpulsa. Back to step 2.

- This also matches the director's words: shatter, ice explosion, an element swap, and an item that turns the result back into a trigger.
- Inpulsa's explosion "cannot shock" by itself. That line is GGG's brake. Players went around it with the element swap. [V]
- GGG's answer in 3.5.0: Inpulsa's explosion fixed at 5% of life, down from up to 10%. The loop itself stayed legal. [V]
- A 2026 guide (patch 3.28) still lists a Herald of Thunder + Inpulsa + Storm's Gift autobomber. [V: search result title]
- Storm's Gift gloves: "Enemies you kill are Shocked" and shocks spread 1.5 m. That is the same idea made simple. [V]

### 3.3 Other candidates, how each works

| Build | Kind | How the loop closes | What limits it | GGG's response | Mark |
|---|---|---|---|---|---|
| Herald "autobomber" (PoE1, several versions) | (a) | Walk into a pack. One small hit starts shatter and shock explosions. | Needs packs. Almost no boss damage. | Allowed for eight years. | [V] forum guides exist, details [M] |
| Ward loop (CWDT + Heartbound Loop + Olroth's Resolve) | (b) | Skeletons are set to die in about 0.2 s. Each death deals 350-420 damage to you through the ring. Ward soaks it. The damage triggers Cast when Damage Taken. That re-summons skeletons and fires the damage spell. About 5 casts a second. | CWDT cooldown 250 ms, rounded to server frames. Flask must stay up. Exact cooldown recovery needed. Stop the loop by taking off the belt. | Still legal. 3.25.0: flask ward penalty 70% to 85%. Guide calls 3.26 a "double nerf". | [V] guide, [V] patch line |
| "Poor man's" CWDT loop (Forbidden Rite) | (b) | Forbidden Rite hurts you for 40% of life when it fires, even when triggered. That damage triggers CWDT again. | 250 ms cooldown. You must out-heal your own spell. | Legal. | [V] wiki + forum titles |
| Cast On Crit (Cospri's Malice Ice Nova, CoC Cyclone) | not a loop | Fast attack crits. Each crit casts a spell. | 150 ms cooldown, one spell per crit, mana cost, less damage. | Nerfed many times. See the first study, section 5. | [V] |
| Mjölner Discharge | half loop | Hit triggers Discharge. Discharge spends charges. Gear refills charges on hit. | 250 ms cooldown. Discharge has a cooldown too. | 3.15.0: cooldown 150 to 250 ms. | [V] cooldown, loop detail [M] |
| Poet's Pen Volatile Dead | not a loop | Each attack casts a socketed spell. Unearth makes corpses, Volatile Dead eats them. | Cooldown on the wand trigger. Max 60 orbs. | Cooldown raised in a 2018 patch. | [M], orb cap [V] |
| Cast when Stunned loop | (b) | Self-stun through self-damage, triggers spells. | 100 ms cooldown, 50-69% chance. | Legal, rare. | cooldown [V], builds [M] |
| Righteous Fire | not a loop | A burning aura that also burns you. | Your own regeneration. | Always legal. Very popular. | [V] |
| Storm Brand | not a loop | Brand sticks, zaps, jumps to a new enemy when the host dies. | Brand count and duration. | Tuned by numbers. | [M] |
| Explosive Arrow ballista | not a loop | Totems stack arrows. One big delayed blast. | Arrow cap. Fuse time. | Tuned by numbers, 3.15 to 3.19. | [V] |
| Detonate Dead / corpse chains | (a) | Corpses are the fuel. | One corpse, one blast. Chain Reaction version caps at 8. | Legal. Numbers cut in 3.26.0. | [V] |

### 3.4 A PoE2 footnote worth knowing

- PoE2 0.1.0e: "Fixed a bug where the Explosion from the Armour Explosion Support could trigger itself recursively." [V]
- PoE2 0.1.1: the Choir of the Storm lightning bolt can no longer trigger another bolt off its own crit. [V]
- PoE2 0.1.1: skills inside a trigger gem can no longer generate energy for it. [V]
- PoE2 0.2.0: "some Triggered Skills were able to generate Energy" was fixed. [V]
- PoE2 0.5.0: several Lightning Arrow beams can no longer chain onto the same target. [V]
- PoE2 1.0.0: Spark projectiles fired together can hit one target once per 1 s (was 0.66 s). [V]

Read together: PoE2's designers close **self-feeding** and **same-target** cases quickly. They leave pack chains alone.

## 4. So: is "burst never triggers burst" a PoE rule?

**No, not as a general rule. Not in PoE1 at all. In PoE2 only in narrow, named cases.**

What PoE actually **forbids**:
- Two triggers on one skill. (PoE1, hard rule.) [V]
- A trigger firing faster than its cooldown and the 33 ms frame. (PoE1.) [V]
- One explosion re-triggering **itself** on the same event. (PoE2 called it a bug.) [V]
- Herald kills feeding heralds. (PoE2, since 0.2.0.) [V]
- Triggered skills charging their own trigger. (PoE2.) [V]
- Chaining for single named effects: Infernal Blow's debuff does not spread, Inpulsa cannot shock, Herald of Thunder cannot shock. (PoE1, per item.) [V]

What PoE **allows**:
- An explosion killing an enemy that then explodes. Through the whole pack. [V]
- Two different explosion sources feeding each other across new enemies (PoE1). [V]
- A triggered skill triggering another skill. [V]
- A character built to hit itself and cast forever. [V]

What PoE uses **instead of** a blanket ban:
1. **On-kill, not on-hit.** One enemy, one explosion. The chain can never be longer than the pack.
2. **A needed state.** The victim must be frozen, shocked, cursed or bleeding first.
3. **Damage from the enemy's life.** Strong against a swarm of equals. Weak against a boss.
4. **Small radius.** 1.6 to 2.2 m. The pack must be dense.
5. **Cooldown per trigger.** 100 to 250 ms, rounded to 33 ms frames.
6. **A cost.** Mana, life, ward, flask charges.
7. **A "cannot" line on the single item** when one effect would feed itself.

The first study's rule 4 should be read as a **suggestion from PoE2's direction**, not a PoE fact. Its example "splash does not splash" is still true. [V in the first study]

---

# Part B. The popular builds

## 5. Caveat on the data

- poe.ninja could not be read. Rankings below are from guide sites, news pieces and general knowledge.
- Gem links change every league. The links below are the usual shape of the build. Treat every link list as [M].
- Patch facts in the "nerf" column are [V] from wiki version history unless marked.

Verified popularity facts I could find:
- PoE1 3.25: Righteous Fire Chieftain was played by over 5% of high-level characters in week one. [V: news summary]
- PoE1 3.26: Volcanic Fissure Berserker was called the most popular build. Righteous Fire tied for second. Lightning Arrow Deadeye stayed a top mapper. [V: news summary]
- PoE2 0.3: Deadeye was about 32-34% of top-ladder characters. 70-80% of them used Lightning Arrow. Over 70% of Infernalists used Skeletal Storm Mages. [V: Maxroll meta report]

## 6. PoE1: eighteen builds

Links are written as "skill + supports". All link lists [M].

| # | Build | Usual links and what each adds | Key item or passive | Second-to-second feel | Why players love it | Weak spot |
|---|---|---|---|---|---|---|
| 1 | **Lightning Arrow Deadeye** | Lightning Arrow + Mirage Archer (a ghost keeps firing) + Elemental Damage with Attacks (damage) + Trinity (damage for mixed elements) + Inspiration (cost, damage) + Increased Crit Damage. Second 6-link: Artillery Ballista for bosses. | Deadeye: extra projectiles, chain, tailwind speed. | Run, fire once ahead, the screen dies, keep running. | Fastest clear from day one. Cheap start. | Fragile. Boss damage needs a second skill. |
| 2 | **Tornado Shot (before 3.24)** | Tornado Shot + Greater Multiple Projectiles + Elemental Damage + Trinity or Added Cold + Inspiration + Crit Damage. | Helmet enchant +2 secondary projectiles. Returning projectiles. | One shot bursts into a ring of shots. Returns shotgun the boss. | Best "all content" bow build for years. | Very expensive. Nerfed: 3.24.0 attack speed set to 80%. [V] |
| 3 | **Kinetic Blast wander** | Kinetic Blast + Greater Multiple Projectiles or Chain + Pierce + Elemental Damage + Crit Damage + Power Charge on Crit. | Stat-stacking wand gear. | Each projectile makes several small blasts on impact. Packs pop like firecrackers. | The purest "screen of explosions". | Weak single target (blasts overlap badly on one enemy). 3.29.0: area damage 35% to 40% less. [V] |
| 4 | **Righteous Fire Juggernaut / Chieftain** | Righteous Fire + Burning Damage + Elemental Focus + Efficacy + Swift Affliction. Fire Trap on the side for bosses. | Huge life and regeneration. Rise of the Phoenix shield. | Walk. Everything near you burns. No aiming. | Relaxed, very hard to kill, cheap. | Slow boss kills. Low ceiling. |
| 5 | **Explosive Arrow Ballista** | Explosive Arrow + Ballista Totem (totems fire for you) + Ignite Proliferation (burn spreads) + Elemental Damage + Burning Damage + Lifetap. | Many totems. Attack speed to reach the arrow cap fast. | Drop a row of turrets. Wait one second. Huge blast and burn. | Safe. Bosses melt while you dodge. Cheap. | Delay before damage. Stop-and-place rhythm. |
| 6 | **Boneshatter Juggernaut** | Boneshatter + Melee Physical Damage + Brutality + Rage + Pulverise (area) + Fist of War or Ruthless. | Trauma stacks: each hit hurts you a bit and adds damage. | Stand and hammer. Shockwaves pulse out on stunned enemies. Risk grows with stacks. | Tanky and loud. Power you can feel ramping. | You damage yourself. Slow movement. |
| 7 | **Cyclone (Slayer and others)** | Cyclone + Melee Physical Damage + Brutality + Impale + Infused Channelling + Fortify or Pulverise. | Long weapon range raises area. [V: 15% area per 0.1 m] | Hold one button. Spin through packs while moving. | One button. Move and attack at once. | Middling damage for the cost. Rises and falls by patch. |
| 8 | **Detonate Dead (ignite or Chain Reaction)** | Detonate Dead + Spell Cascade or Desecrate link + Ignite Proliferation + Burning Damage + Elemental Focus + Cruelty. | Strong corpses made by Desecrate. | Make corpses, blow them up. One blast spreads burn to the room. | Damage comes from corpse life, so gear matters little. | Two steps per attack. Needs corpses on bosses. |
| 9 | **Summon Raging Spirit / minion army** | Raging Spirit + Minion Damage + Melee Physical + Multistrike + Unleash (bank casts) + Elemental Damage. | Necromancer or Guardian. Minion helmet. | Cast a burst of flaming skulls. They hunt. You stay back. | Safe. Works on any gear. Feels like a commander. | Recast upkeep. Minion AI wanders. 3.24.0 damage cut. [V] |
| 10 | **Toxic Rain Pathfinder** | Toxic Rain + Mirage Archer + Vicious Projectiles + Void Manipulation + Efficacy + Withering Touch. | Attack speed bow. | Rain pods on an area. Pods slow and rot enemies. Keep moving. | Damage keeps ticking while you run. Cheap. | Delay to full damage. Poor visuals for hits. 3.17.0 cut. [V] |
| 11 | **Poisonous Concoction** | Concoction + Greater Multiple Projectiles or Volley + Unbound Ailments + Void Manipulation + Deadly Ailments + Vile Toxins. | Life flask is the weapon. No weapon needed. | Lob flasks in a fan. Poison stacks, with Plague Bearer for clear. | Best cheap league start. No weapon cost. | Flask charges are ammo. 3.27.0 base damage cut. [V] |
| 12 | **Cast On Crit Ice Nova (Cospri's)** | Cyclone + Cast On Crit + Ice Nova + Frostbolt + damage supports. | Cospri's Malice sword, cooldown breakpoints (section 2.2). | Spin. Novas burst from you and from each Frostbolt, 6 to 10 times a second. | The machine-gun spell feeling. | Needs exact attack speed. 3.23.0 removed the Frostbolt part. [V] |
| 13 | **Spark Inquisitor** | Spark + Pierce + Faster or Slower Projectiles + Added Lightning + Inspiration + Crit Damage. | Projectile duration and speed. | Fill the room with sparks that bounce off walls. | The room clears itself around corners. | Poor in open spaces. Chaotic to read. |
| 14 | **Arc (self-cast or mines)** | Arc + Lightning Penetration + Added Lightning + Spell Echo + Inspiration + Crit Damage. | Extra chains. | One cast jumps through 8 or more enemies. | Reliable auto-aim. Classic. | 15% more damage per remaining chain, so a lone boss gets the big hit and the last pack member gets the weak one. [V] |
| 15 | **Seismic / Exsanguinate traps (Saboteur)** | Seismic Trap + Trap and Mine Damage + Advanced Traps + Increased Crit Damage + Lifetap + damage support. | Trap cooldown recovery. | Throw traps, step back, the ground pulses for seconds. | Best boss killer of its time. Safe. | Indirect. 3.19.0: base damage cut about 30%. [V] |
| 16 | **Hexblast mines** | Hexblast + High-Impact Mine + Trap and Mine Damage + Charged Mines + Inspiration + Crit Damage. | Profane Bloom explosions. Mine detonation sequence. | Throw mines in a line, detonate, a wave of blasts plus chaos explosions. | Huge single hits and pack chain together. | Two-step attack. 3.26.0: Hexblast got a cooldown. [V] |
| 17 | **Penance Brand of Dissipation** | Brand + Swiftbrand or Brand Recall + Increased Crit Damage + Added damage + Inspiration + Power Charge on Crit. | Energy stacks on the branded enemy. | Stick a brand. It pulses faster and bigger. Recall it to the next target. | Topped the charts when new in 3.23. | 3.24.0: pulse 0.6 s to 0.75 s, damage cut. [V] |
| 18 | **Lightning Strike (Slayer, Warden, Champion)** | Lightning Strike + Multistrike or Ancestral Call + Elemental Damage + Trinity + Inspiration + Crit Damage. | Extra projectiles. | Melee swing throws a fan of bolts. Hit a boss up close and all bolts land. | Melee and ranged at once. Ruled 3.25. | 3.26.0: projectiles deal 50% less. [V] |

Also famous, shorter notes:

| Build | Core idea | Why loved | Weak spot | Mark |
|---|---|---|---|---|
| **Flicker Strike** | Teleport-attack a random enemy. Each hit refunds a frenzy charge so it never stops. | Pure speed. The game plays itself. | You cannot steer. Some players get motion sick. | [M], gem facts [V] |
| **Molten Strike** | Melee hit sprays lava balls that all land on one enemy. | Best melee single-target for years. | Poor clear. 3.26.0: balls deal 60% less. [V] | [V] nerf |
| **Splitting Steel** | A thrown blade splits to nearby enemies. | Cheap, fast start. | 3.26.0: projectiles can no longer return. [V] | [V] nerf |
| **Herald autobombers** | Section 3.2 and 3.3. | Walk and watch. | No boss damage. | [V] |
| **Ward loop** | Section 3.3. | A machine that plays itself. | Extremely exact gear. | [V] |
| **Headhunter mappers** | Belt: kill a rare enemy, take its modifiers for 60 s. [V] Used on any fast clear build. | Snowball. The more you kill, the faster and bigger you get. | Zero help on bosses. Needs dense maps. | [V] item text |
| **Mageblood builds** | Belt: flasks are always on. [M] | Permanent top speed and defence. No flask pressing. | The most expensive item in the game. | [M] |

## 7. PoE2: five builds (shorter)

| Build | Core idea | Feel | Why loved | What GGG did | Mark |
|---|---|---|---|---|---|
| **Lightning Arrow Deadeye** | Arrow hits, then beams jump to nearby enemies. Combo with Lightning Rod arrows. | Fire into a pack, lightning webs across it. | Fastest clear in every patch so far. | 0.4.0: rod burst limited to once per 0.1 s. 0.5.0: beams cannot stack on one target. | [V] |
| **Spark Stormweaver** | Sparks bounce around the room. Archmage made mana into damage. | Fill the screen, walk. | Ruled 0.1. | 0.2.0 heavy nerfs [M]. 1.0.0: same-cast sparks hit a target once per 1 s. [V] | mixed |
| **Herald of Ice / Thunder Invoker (monk)** | Section 3.1. | One hit, the screen chain-explodes. | The best "pop" in the game. | 0.2.0: heralds cannot feed heralds. Radii cut. | [V] |
| **Lightning Spear Amazon** | Thrown spear bursts into bolts. | One throw clears the screen. | Most popular Huntress skill in 0.2. [V: news summary] | Nerfed in later patches. [M] | mixed |
| **Minion Infernalist (Skeletal Storm Mages / Arsonists)** | Army of ranged minions. | Walk behind a firing line. | Safe, popular in hardcore. Over 70% of Infernalists in 0.3. [V] | Trigger energy from minion deaths cut in 0.2.0. [V] | [V] |

## 8. The patterns

### 8.1 What players gravitate to

| Pattern | Examples | What the pull is |
|---|---|---|
| **Screen-clearing chains** | Lightning Arrow, Kinetic Blast, heralds, Arc, Spark | One input, a spreading result. The result is bigger than the input. |
| **One button** | Righteous Fire, Cyclone, Flicker | No rotation to remember. Attention stays on the world. |
| **Move while it kills** | Toxic Rain, Mirage Archer, brands, minions | Damage keeps going after you let go. You can dodge and loot. |
| **Stand-still turrets** | Explosive Arrow ballista, traps, mines, totems | Place, step back, watch. Safe boss kills. |
| **Automation** | Cast On Crit, CWDT, ward loop, autobombers | Building the machine is the game. Watching it run is the reward. |
| **Snowball** | Headhunter, trauma stacks, frenzy charges | Speed and power that grow while you keep killing. |
| **Two guns** | Lightning Arrow + Ballista, RF + Fire Trap | One setup for packs, one for the boss. Players accept this. |
| **Cheap to start, deep to finish** | Concoction, RF, EA ballista | Works on day one. Still improves at 100 hours. |

Two plain observations:
- The most-played builds are almost never the highest damage. They are the fastest and smoothest at clearing packs.
- Almost every top clear build has a named weak spot against one big enemy. Players accept that trade.

### 8.2 What got nerfed, and why

| What | Patch | The reason, as far as the notes show |
|---|---|---|
| Tornado Shot | 3.24.0 | One skill was best at both packs and bosses. [V patch, reason M] |
| Lightning Strike, Molten Strike projectiles | 3.26.0 | Many projectiles all landing on one target. [V patch, reason M] |
| Splitting Steel return | 3.26.0 | Return gave a second full hit on the same enemies. [V patch, reason M] |
| Spark (PoE2), Lightning Arrow beams (PoE2) | 1.0.0, 0.5.0 | Same-target stacking. [V] |
| Cast On Crit, Mjölner | many, 3.15.0 | Trigger rate. Cooldowns were raised. [V] |
| Ice Nova on Frostbolt | 3.23.0 | Two skills multiplying each other's casts. [V patch, reason M] |
| Seismic Trap, Penance Brand of Dissipation | 3.19.0, 3.24.0 | Too much of the ladder on one skill. Plain number cuts. [V patch, reason M] |
| Olroth's Resolve, ward | 3.25.0 | The self loop. Tuned, not removed. [V] |
| Herald chain (PoE2) | 0.2.0 | A two-buff loop that cleared screens with no skill used. [V patch, reason M] |
| Self-triggering explosion (PoE2) | 0.1.0e | Called a bug. [V] |
| Ancestor totems | 3.25.0 | Removed. GGG wrote that melee should not be "set & forget gameplay". [V] |

The pattern in the nerfs:
1. **Same-target multiplication gets cut first.** Shotgunning, returns, overlapping beams.
2. **Free automation gets a cost or a cooldown.** It is rarely deleted.
3. **Pack chains are almost never cut.** Their radius or damage gets trimmed.
4. **A build that is best at everything gets cut.** A build with a clear weak spot survives.
5. **PoE2 is stricter than PoE1** about loops that need no input.

---

# Part C. What this means for the swarm shooter

Everything in this part is my recommendation, not a finding.

## 9. First, name the three cases in our game

| Case | Example in our game | PoE equivalent | Verdict |
|---|---|---|---|
| **Burst on each landing** | Shot hits A and bursts. Bounces to B and bursts. Bounces to C and bursts. | Kinetic Blast with chain. Lightning Arrow. | **Keep.** This is what the director loves. It is not a self-trigger. |
| **Kill chain** | Burst kills D. D explodes. That kills E. E explodes. | Herald of Ice, explody chest. | **Add it, as its own mod.** Bounded by the pack. |
| **Blast feeds blast on hit** | Burst damages F and G. Each of those hits spawns a new burst. Those hit F and G again. | PoE2's self-triggering explosion bug. | **Forbid.** It doubles every step and never runs out. |

Why the first case is safe:
- The number of bursts is fixed before the shot leaves the barrel.
- Bounce 2 + burst = 3 bursts.
- Spread 3 + bounce 2 + burst = 9 bursts.
- Spread 5 + pierce 2 + bounce 2 + burst = at most 25 bursts.
- It grows by multiplying mod counts. It does not grow by itself.

Why the third case is not:
- Each burst hits about N enemies. Each hit makes a burst. That is N, then N², then N³.
- With 5 enemies in a blast it is 3,125 bursts by the fifth step.
- It also lands on the same enemies again. That is kind (c). GGG removes that every time.

So the corrected rule 4 for the first study:
> **A burst's blast damage does not count as an impact. Impacts make bursts. Blasts do not make impacts. Kills may make kill-blasts.**

## 10. Recommendations

### 10.1 Which PoE chain types translate well

| Chain type | Fit for a third-person swarm shooter | Note |
|---|---|---|
| Projectile chain with an effect on each landing | Excellent. Already in the game. | Readable. The player sees the path. |
| On-kill pack chain | Excellent. | Swarms are the perfect fuel. It rewards herding enemies together. |
| State + payoff (freeze then shatter) | Very good. | Gives a two-step skill: prime the pack, then pop it. |
| Linger and move (pods, brands, mirage) | Good. | Lets the player run and dodge in third person. |
| Turrets | Good as a weapon type, not as a mod. | Stand-still play fights against a swarm game. |
| Self loop that needs no enemy | Poor. | Removes aiming. PoE2 backed away from it. |
| Trigger automation on crit | Medium. | Works only with a cooldown. |

### 10.2 The limits that keep chains fun but bounded

Use several light limits. Do not use one hard ban.

| Limit | PoE source | Suggested use here |
|---|---|---|
| **New target only** | Chain cannot hit the same enemy twice. [V in first study] | Bounce never returns to an enemy it already hit in this shot. Already suggested. Keep. |
| **On-kill, not on-hit, for anything that can re-fire** | Every PoE explosion in section 2.4. | Any effect that can cause itself must need a kill. |
| **One explosion per corpse** | "Enemies that explode on kill do not leave corpses." [V] | Trivial to code. It is the real cap on kill chains. |
| **Damage from the victim's life** | 3% to 25% of maximum life. [V] | Kill-blast = 10-20% of the dead enemy's life. Small enemies make small blasts. Bosses are safe. |
| **Falloff per jump** | PoE1 Chain: less damage on all hits. Arc: 15% more per remaining chain. [V] | Each bounce landing's burst deals 20-25% less than the one before. Or the reverse: see combo 3. |
| **Radius** | 1.6 to 2.2 m. [V] | Burst radius 1.5 m. Kill-blast 2 m. Bigger Area raises both, and that is its whole value. |
| **A needed state** | Shatter needs freeze. Inpulsa needs shock. [V] | The strongest kill chain needs the enemy primed first (burning, frozen, marked). |
| **A short delay per generation** | PoE has none. Server frames act like one. | 0.08-0.12 s between chain generations. The chain becomes a visible ripple. It also spreads the CPU load. |
| **Per-shot burst budget** | PoE has caps: 60 orbs, 8 corpses. [V] | Hard cap, for example 24 bursts per trigger pull. A safety net, not a design tool. |
| **Cooldown on automatic effects** | 100 to 250 ms. [V] | Any "fires by itself" mod: 0.25 s. |
| **A "cannot" line** | "which cannot Shock". [V] | Kill-blasts cannot prime enemies with the state that the kill-blast needs. Unless another mod bridges it. That bridge is then a build the player found. |

The last line is the PoE1 lesson in one sentence. GGG put a brake on each item. Players found a second item to release the brake. That discovery is the fun. Design the brake and the release on purpose.

### 10.3 Ten combo ideas, each modelled on a build

Mods today: spread, pierce, bounce, burst, bigger area. Attack types: projectile, blast, melee slash. New mods are marked (new).

| # | Combo | Modelled on | How it plays | Built-in limit |
|---|---|---|---|---|
| 1 | **Firecracker**: bounce + burst + bigger area (projectile) | Kinetic Blast | One shot, a string of pops across the pack. The current favourite. | Each landing's burst 20% weaker. New target only. |
| 2 | **Buckshot string**: spread + bounce + burst | Lightning Arrow Deadeye | A fan of shots, each bouncing and popping. Clears a wide front. | 9 to 25 bursts, fixed. Per-pellet damage cut from the first study. Weak on one big enemy. |
| 3 | **Last jump**: bounce + burst, burst only on the final landing but 2.5 times stronger | Explosive Arrow's single combined blast | Thread the shot so the last bounce lands in the pack's middle. | One burst per shot. A skill shot. Good variant mod: "Payload". |
| 4 | **Pop chain** (new: Kill Blast): any attack + kill blast + bigger area | Herald of Ice, explody chest | Kill one in a tight pack and the pack ripples outward. | On kill. 15% of victim's life. One per corpse. 2 m. Nothing on a lone boss. |
| 5 | **Prime and pop** (new: Frost rounds + Shatter): frost slows and freezes, a frozen kill shatters in a bigger blast | Freeze + Herald of Ice | Two-step play. Spray to freeze the pack, then one heavy shot. | Needs the frozen state. Shatter blasts cannot freeze. |
| 6 | **The loop the player finds** (new: Conductor): shatter blasts apply shock, and shocked kills arc lightning that can freeze | The InpulsaBomber, PoE2 herald chain | The famous two-element chain. Needs two extra mod slots to close. | Each half "cannot" apply its own state. Costs 3-4 of the 6 slots. Still only kind (a): needs living enemies. |
| 7 | **Spin** (melee slash): bigger area + kill blast + a move-while-attacking mod (new) | Cyclone with explosions | Hold attack and wade through the swarm. Bodies pop behind you. | Melee range. Kill blast only. |
| 8 | **Rain** (blast): bigger area + linger (new: the blast leaves a 3 s damaging patch) | Toxic Rain, Righteous Fire | Paint the ground, keep moving, enemies die behind you. | Damage over time does not trigger on-hit mods. PoE uses the same rule. |
| 9 | **Echo shot** (new: Mirage): a ghost copy repeats your last shot from where you stood, 1 s later, at 40% damage | Mirage Archer | Fire, roll away, the ghost fires again with all your mods. | Fixed 40%. One ghost. Its kills count for kill blast, its hits do not spawn more ghosts. |
| 10 | **Snowball** (new: Frenzy): each kill adds 3% fire rate for 4 s, up to 10 stacks | Headhunter, Flicker's frenzy charges | Slow start, then a roar while the kills keep coming. Drops off between waves. | Stack cap. Timer. Nothing against one boss. |

Suggested order to try: 4, then 5, then 3. Number 4 is the cheapest to build and tells the most about how chains feel in the game.

### 10.4 What to avoid

1. **Blast-on-hit feeding blast-on-hit.** Section 9. The one true runaway.
2. **Many pellets all bursting on one target.** PoE nerfs this more often than anything else (section 8.2). Decide the shotgun rule first.
3. **A chain that can hit the same enemy twice in one shot.** Bounce back and forth between two enemies with a burst each time is a boss-melter nobody planned.
4. **A weapon that is best at swarms and at one big enemy.** Tornado Shot's story. Let chain builds be weak on single targets, on purpose.
5. **Chains with no enemy needed.** A self loop turns a shooter into a screensaver.
6. **Effects that play themselves with no cost.** GGG's line about "set & forget gameplay" applies even more to a third-person game.
7. **A blanket "X never triggers Y" law.** It kills the discoveries. Put the brake on the single mod, and leave a release for the player to find.
8. **Kill-blast damage based on weapon damage.** Then it scales with everything twice. Base it on the victim's life.
9. **Unlimited simultaneous effects.** Keep the hard cap per shot and the ripple delay. They are for frame rate, not for balance.

### 10.5 A test that settles most of this

- Scene: 40 small enemies in a tight ring, then one big enemy alone.
- Run combo 1, combo 2 and combo 4 on both.
- Count bursts per trigger pull, and time to clear.
- Healthy result: the ring dies in 1 to 3 pulls with a visible ripple. The big enemy takes about as long as with a bare weapon.
- Unhealthy result: the big enemy dies faster with the chain build than with a single-target build.

---

## 11. What could not be verified

- **poe.ninja statistics.** The site returned 403. No first-hand percentages for any league. Popularity is from guide sites, news summaries and general knowledge.
- **Gem link lists for all builds in sections 6 and 7.** From general knowledge. Maxroll guide pages I tried returned 404.
- **The exact step list of the PoE2 0.1 herald loop**, and the exact role of Call of the Brotherhood in it. The existence of the loop, the Polcirkeln ring's role and the 0.2.0 patch line are verified. The step-by-step is from general knowledge.
- **GGG's stated reason** for the 0.2.0 herald change. No developer quote found.
- **The reasons behind most PoE1 nerfs** in section 8.2. The patch lines are verified. The "why" is my reading.
- **Crusader "explody chest" current numbers**, Pyroclast Mine details, Poet's Pen cooldown history, Mageblood text, Spark's 0.2.0 nerfs in PoE2.
- **The 33 ms hard floor** on the same skill triggering twice. The frame length and rounding are verified. The floor is inference.
- **The ward loop guide** was read through an automatic summary of a long forum post. Some item names in that summary looked wrong. The mechanism (skeleton deaths, ring self-damage, ward, CWDT, about 5 casts a second) agrees with the wiki pages for each part.
- Several news facts were read as search-result summaries, not the full articles. They are marked "news summary".

## 12. Sources

PoE1 wiki (poewiki.net, read through its public API on 2026-12-19):
- https://www.poewiki.net/wiki/Trigger
- https://www.poewiki.net/wiki/Cooldown
- https://www.poewiki.net/wiki/Explode
- https://www.poewiki.net/wiki/Secondary_damage
- https://www.poewiki.net/wiki/Self-damage
- https://www.poewiki.net/wiki/Shatter
- https://www.poewiki.net/wiki/Herald_of_Ice
- https://www.poewiki.net/wiki/Herald_of_Thunder
- https://www.poewiki.net/wiki/Herald_of_Ash
- https://www.poewiki.net/wiki/Inpulsa%27s_Broken_Heart
- https://www.poewiki.net/wiki/Storm%27s_Gift
- https://www.poewiki.net/wiki/Profane_Bloom
- https://www.poewiki.net/wiki/Obliteration
- https://www.poewiki.net/wiki/Gratuitous_Violence
- https://www.poewiki.net/wiki/Asenath%27s_Gentle_Touch
- https://www.poewiki.net/wiki/Abberath%27s_Hooves
- https://www.poewiki.net/wiki/Oro%27s_Sacrifice
- https://www.poewiki.net/wiki/Infernal_Blow
- https://www.poewiki.net/wiki/Detonate_Dead
- https://www.poewiki.net/wiki/Detonate_Dead_of_Chain_Reaction
- https://www.poewiki.net/wiki/Volatile_Dead
- https://www.poewiki.net/wiki/Explosive_Arrow
- https://www.poewiki.net/wiki/Cast_On_Critical_Strike_Support
- https://www.poewiki.net/wiki/Cast_when_Damage_Taken_Support
- https://www.poewiki.net/wiki/Cast_when_Stunned_Support
- https://www.poewiki.net/wiki/Mj%C3%B6lner
- https://www.poewiki.net/wiki/Heartbound_Loop
- https://www.poewiki.net/wiki/Olroth%27s_Resolve
- https://www.poewiki.net/wiki/Ward
- https://www.poewiki.net/wiki/Forbidden_Rite
- https://www.poewiki.net/wiki/Headhunter
- https://www.poewiki.net/wiki/Version_3.25.0
- Skill pages for version history: Tornado Shot, Kinetic Blast, Lightning Strike, Molten Strike, Splitting Steel, Seismic Trap, Penance Brand of Dissipation, Hexblast, Ice Nova, Arc, Cyclone, Toxic Rain, Poisonous Concoction, Summon Raging Spirit, Righteous Fire, Boneshatter, Flicker Strike, Discharge.

PoE2 wiki (poe2wiki.net, same method):
- https://www.poe2wiki.net/wiki/Herald_of_Ice
- https://www.poe2wiki.net/wiki/Herald_of_Thunder
- https://www.poe2wiki.net/wiki/Armour_Explosion
- https://www.poe2wiki.net/wiki/Choir_of_the_Storm
- https://www.poe2wiki.net/wiki/Trigger
- https://www.poe2wiki.net/wiki/Lightning_Arrow
- https://www.poe2wiki.net/wiki/Spark
- https://www.poe2wiki.net/wiki/Version_0.1.0e
- https://www.poe2wiki.net/wiki/Version_0.1.1
- https://www.poe2wiki.net/wiki/Version_0.2.0

Other:
- poedb, Herald of Ice: https://poedb.tw/us/Herald_of_Ice
- Official forum, "[3.2] Elementalist InpulsaBomber": https://www.pathofexile.com/forum/view-thread/2113934
- Official forum, "[3.4] Elementalist Cold Conversion InpulsaBomber": https://www.pathofexile.com/forum/view-thread/2244959
- Official forum, "CWDT Ward Loop Scion": https://www.pathofexile.com/forum/view-thread/3261066
- Official forum, "Poor Man's Ward Loop" (title only): https://www.pathofexile.com/forum/view-thread/3480922
- PoE Vault, Herald of Ice and Thunder monk guide (patch 0.5.5): https://www.poe-vault.com/poe2/guides/werewolf-herald-of-ice-and-thunder
- Sportskeeda, PoE2 Herald of Thunder and Ice combo (search summary only): https://sportskeeda.com/mmo/path-exile-2-herald-thunder-ice-combo-explained
- Maxroll, PoE2 build meta report (0.3): https://maxroll.gg/poe2/meta/the-build-meta
- Sportskeeda, PoE 3.26 day-one meta (search summary only): https://www.sportskeeda.com/mmo/path-exile-3-26-day-one-meta-wrap-up-most-popular-builds-this-league-so-far
- MMOGah, PoE 3.25 week 1 meta (search summary only): https://www.mmogah.com/news/poe/poe-builds-325-top-3-meta-builds-week-1
- Mobalytics, Inpulsa thunderbomb 3.28 (title only): https://mobalytics.gg/poe/profile/fastaf/builds/the-godly-inpulsa-thunderbomb-3-28
