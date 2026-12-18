# Path of Exile support gems: study for a weapon-mod balance baseline

Date of study: 2026-12-19. Status: research only. Nothing here is a decision.

## 0. Scope, sources and how to read the numbers

- PoE1 numbers come from the community wiki's data tables (poewiki.net, Cargo API), fetched 2026-12-19. The wiki's version history lists 3.30.0 (13 Nov 2026) as the latest major release. The data includes gems released in 3.28, 3.29 and one removed in 3.30, so I treat it as **PoE1 patch 3.30**.
- PoE2 numbers come from poe2wiki.net data tables, fetched the same day. That wiki lists 1.0.0 (11 Dec 2026) as the latest version. Most gem rows carry release tags 0.1 to 0.5, two carry 1.0.0. Individual rows may lag the 1.0.0 patch.
- poedb.tw and the official site were not fetched. The wiki tables are a datamine export, so they should match, but this was not cross-checked.
- "L1→L20" means the value at gem level 1 and at gem level 20. Exceptional gems cap at level 3, so their range is L1→L3. Level 21+ and quality bonuses are left out.
- "more/less" is a multiplier. "increased/reduced" is additive with other increased/reduced. See section 4.
- "Cost ×" is the cost and reservation multiplier. 130% means the supported skill costs 1.3 times as much mana. This is PoE's universal drawback.
- Distances: the wiki now writes distances in metres. 10 old "units" = 1 metre.
- Where a number could not be checked it says **unverified**.

What the table does NOT hold: the damage numbers of skills that a support *triggers* (Shockwave, Prismatic Burst, Kinetic Flux, Fissure, Windburst and similar). Those live on separate skill pages and were not fetched. They are listed as "unverified" in section 8.

## 1. Table of every PoE1 support gem (226 rows)

Columns:
- **Col**: R = strength (red), G = dexterity (green), B = intelligence (blue), W = white.
- **Family**: my grouping for section 2. It is not a PoE term.
- **Tags**: the gem tags printed on the gem ("Support" left out).
- **Can support**: the gem's own description from the wiki. This is the real fit rule (see section 3).
- **Effect / upside** and **Drawback**: the gem's stat lines, split by me into good and bad lines. A dash means the gem has no stated downside other than its cost multiplier.
- The table has 226 rows: 221 regular live gems, plus Item Quantity (removed 1.1.0), Coursing Current (removed 3.30.0) and the three Awakened exceptional gems that still exist. The 35 legacy Awakened gems are in the note under the table.

| Gem | Col | Family | Tags | Can support (wiki text) | Effect / upside (L1→Lmax) | Drawback (L1→Lmax) | Cost × | Max lvl |
|---|---|---|---|---|---|---|---|---|
| Added Chaos Damage | B | Flat more damage / added / conversion | Chaos | Supports any skill that hits enemies. | Supported Skills have 18→154 to 26→231 added Chaos Damage | - | 120% | 20 |
| Added Cold Damage | G | Flat more damage / added / conversion | Cold | Supports any skill that hits enemies. | Supported Skills have 4→152 to 6→228 added Cold Damage | - | 120% | 20 |
| Added Fire Damage | R | Flat more damage / added / conversion | Fire, Physical | Supports any skill that hits enemies. | Supported Skills gain 25→39% of Physical Damage as Extra Fire Damage | - | 120% | 20 |
| Added Lightning Damage | B | Flat more damage / added / conversion | Lightning | Supports any skill that hits enemies. | Supported Skills have 1→19 to 8→358 added Lightning Damage | - | 120% | 20 |
| Additional Accuracy | G | Utility | Attack | Supports attack skills. | Supported Skills have +74→1034 to Accuracy Rating | - | 110% | 20 |
| Advanced Traps | G | Delivery (totem/trap/mine) | Trap | Supports skills which throw traps. | Supported Skills have 50→107% increased Cooldown Recovery Rate for throwing Traps; Supported Skills have 15→34% increased Trap Throwing Speed | - | 120% | 20 |
| Ancestral Call | R | Area / extra targets | Melee, Attack, Strike | Supports melee strike skills, causing them to also strike at extra targets simultaneously. The extra targets must be a minimum distance from the user. If supporting a ... | Supported Strike Skills target 2 additional nearby Enemies | Supported Skills deal 19→0% less Damage | 130% | 20 |
| Annihilation | R | On-hit / on-kill effect | Exceptional, AoE | Supports any skill that hits enemies. | Killing Blows with Supported Skills cause Enemies to have a 25→35% chance to Explode, dealing a tenth of their maximum Life as Damage of a Random Element | - | 120% | 3 |
| Arcane Surge | B | Ramp / conditional damage | Arcane, Spell, Duration | Each supported spell will track how much mana you spend on it, granting a buff when the total mana spent reaches a threshold. Cannot support skills used by totems, tra... | Gain Arcane Surge after Spending a total of 15→400 Mana on Upfront Costs and Effects of a Supported Skill; Arcane Surge grants 20% increased Cast Speed; Arcane Surge grants 30% increased Mana Regeneration rate; Arcane Surge lasts 4 seconds; Supported Skills deal 14→35% more Spell Damage while you have Arcane Surge | - | 130% | 20 |
| Archmage | B | Flat more damage / added / conversion | Lightning, Arcane, Spell | Supports spell skills that deal damage with hits and have no reservation. Cannot support arcane skills, Brand skills, Orb skills, Vaal skills, or skills used by totems... | Supported Skills gain Added Lightning Damage equal to 8→14% of Unreserved Maximum Mana | Supported Skills gain Base Mana Cost equal to 5% of Unreserved Maximum Mana | 100% | 20 |
| Arrogance | R | Aura / curse / warcry | Aura | Supports any non-blessing skill with a reservation. | Supported Skills have 10→19% increased Aura effect | Supported Skills Reserve Life instead of Mana | 220→201% | 20 |
| Arrow Nova | G | More projectiles | Bow, Attack, Projectile | Supports bow attack skills that fire arrows forwards as projectiles. These skills will instead fire a payload arrow into the air to land at a targeted location. The su... | Supported Skills fire a Payload Arrow into the air; Projectiles from the Supported Skill Fire from where the Payload Arrow lands; Supported Skills Fire Projectiles in a circle; Supported Skills fire 4 additional Projectiles | Supported Skills deal 30→16% less Projectile Damage; Supported Skills can only be used with Bows | 150% | 20 |
| Awakened Empower | R | Utility | Exceptional | Supports any skill gem. Once this gem reaches level 2 or above, will raise the level of supported gems. Cannot support skills that don't come from gems. | +0→3 to Level of Supported Skill Gems | - | 130% | 4 |
| Awakened Enhance | G | Utility | Exceptional | Supports any skill gem. Once this gem reaches level 2 or above, will raise the quality of supported gems. Cannot support skills that don't come from gems. | +0→24% to Quality of Supported Skill Gems | - | 120% | 4 |
| Awakened Enlighten | B | Utility | Exceptional | Supports any skill gem. Once this gem reaches level 2 or above, will apply a cost & reservation multiplier to supported gems. Cannot support skills that don't come fro... | Lowers the cost and reservation multiplier of supported gems (see Cost × column; L1 has no effect) | - | 100→92% | 4 |
| Ballista Totem | R | Delivery (totem/trap/mine) | Bow, Projectile, Totem | Supports any bow or wand attack skill, causing it to summon a ballista totem that uses the skill for you. | Supported Skills will summon a Ballista Totem which uses that Skill; Totem lasts 8 seconds; Supported Skills have +2 to maximum number of Summoned Ballista Totems | Supported Attack Skills cannot be used with Melee Weapons; Supported Skills deal 36→30% less Damage; Supported Skills have 50% less Attack Speed | 120% | 20 |
| Barrage | G | More projectiles | Bow, Attack, Projectile | Supports projectile attack skills that use bows or wands. Cannot support triggered skills, channelled skills, or skills that create Minions. | Supported Skills Fire Projectiles sequentially; Supported Skills fire 4 additional Projectiles | Supported Skills deal 50→44% less Damage; Supported Skills have 10% more Attack Time per Projectile; Supported Skills have 10% more Trap and Mine Throwing Time per Projectile; Supported Skills can only be used with Bows or Wands | 200% | 20 |
| Behead | R | Ramp / conditional damage | Melee, Attack, Strike | Supports strike skills. | Supported Skills have +0.2→0.3 metres to Melee Strike Range; Supported Skills deal 30→49% more Damage with Hits and Ailments against Enemies on Low Life; Killing Blows from Supported Strike Skills with Melee Weapons against Rare Monsters grant one of their Modifiers for 20 seconds; 20% chance to refresh Duration of granted Modifier by up to 5 seconds when you Hit a Rare or Unique Enemy with Supported Skills | - | 130% | 20 |
| Blasphemy | B | Aura / curse / warcry | Hex, Aura | Supports hex curse skills, turning them into auras that will apply their effect to all enemies in an area around you. | Supported Curse Skills apply their Curses as Auras; Supported Curse Skills also count as Aura Skills; Using Supported Skills is Instant; 0→76% increased Area of Effect of Supported Curse Skills | 25% less Effect of Supported Curses; cooldown 1.2 s; reserves 35% mana | 100% | 20 |
| Blastchain Mine | B | Delivery (totem/trap/mine) | Mine | Supports spells, or attacks that use bows or wands. Instead of using that skill, you will throw a mine that will use the skill for you when you detonate it. Mines cann... | Mine lasts 5 seconds; Supported Skills have a Base Mine Detonation Time of 0.25 seconds; Supported Skills deal 5% more Damage for each prior Mine in Detonation Sequence | Supported Attack Skills cannot be used with Melee Weapons; Supported Skills deal 60→55% less Damage; Supported Skills gain a Base Reservation equal to Base Mana and Life Cost | 65% | 20 |
| Blessed Call | R | Aura / curse / warcry | Warcry, Duration | Supports Warcries that are not triggered. Supported Warcries create Consecrated Ground, but have lowered area of effect and cooldown recovery. | Supported Warcries create Consecrated Ground lasting 4.1→6 seconds | Supported Warcries have 49→40% less Area of Effect; Supported Warcries have 20% reduced Cooldown Recovery Rate | 115% | 20 |
| Blind | G | Utility | - | Supports any skill that hits enemies. | Supported Skills have 10% chance to Blind enemies on hit; Supported Skills have 0→38% increased Blinding duration | - | 110% | 20 |
| Block Chance Reduction | G | Utility | Duration | Supports any skill that hits enemies. | Overpowered applies -5% chance to Block Attack and Spell Damage; Supported Skills inflict Overpowered for 4 seconds when Blocked; Enemies have -10→20% chance to Block Attack or Spell Damage from Supported Skills | - | 100% | 20 |
| Bloodlust | R | Ramp / conditional damage | Attack, Physical, Melee | Supports melee attack skills, causing them to deal more damage against bleeding enemies, but preventing those skills from inflicting bleeding on enemies in any way. | Supported Skills deal 25→39% more Melee Physical Damage against Bleeding enemies | Supported Attacks cannot cause Bleeding | 140% | 20 |
| Bloodsoaked Banner | R | DoT / ailment / duration | Exceptional, Physical, Duration | Supports banner skills. Cannot modify the skills of minions. | Supported Banners inflict Corrupted Blood every second to enemies within their area; Corrupted Blood inflicted by Supported Banners deals 20.9→26.7 base Physical Damage per second per Valour consumed; Corrupted Blood inflicted by Supported Banners has a Base Duration of 8 seconds | Supported Skills Cost Life instead of Mana | 1000% | 3 |
| Bloodthirst | R | Ramp / conditional damage | Attack, Physical | Supports attack skills. Cannot support triggered skills, skills which create minions, or skills used by totems, traps or mines. | Supported Attacks deal Added Physical Damage with Weapons equal to 2% of Maximum Life while on Low Life; Supported Attacks deal 0→9% more Damage | - | 140% | 20 |
| Bonechill | B | DoT / ailment / duration | Cold | Supports any skill that can chill enemies or create chilling areas. | 25→44% increased Effect of Chill inflicted with Supported Skills; Enemies Chilled by Supported Skills increase Cold Damage taken by Chill Effect; Enemies in Chilling Areas from Supported Skills increase Cold Damage taken by Chill Effect; Supported Skills deal 5→14% more Cold Damage | - | 130% | 20 |
| Bonespire | R | On-hit / on-kill effect | Exceptional, Warcry, Attack, AoE, Physical, Trigger, Melee | Supports warcry skills you use yourself. | Supported Warcries Trigger Seize the Flesh on use | - | 130% | 3 |
| Brutality | R | Flat more damage / added / conversion | Physical | Supports any skill that deals damage. | Supported Skills deal 25→39% more Physical Damage | Supported Skills deal no Chaos Damage; Supported Skills deal no Elemental Damage | 140% | 20 |
| Burning Damage | R | DoT / ailment / duration | Fire | Supports any skill that hits enemies, or can deal burning damage directly. | Supported Skills deal 20→34% more Burning Damage | - | 130% | 20 |
| Cast On Critical Strike | G | Trigger | Critical, Spell, Trigger | Must support both an attack skill and a spell skill to work. The attack skill will trigger a spell when it critically strikes an enemy. Cannot support totems, traps, o... | Supported Attacks will Trigger a Supported Spell when you Crit an Enemy | unverified: 3.17 patch note says 19→10% less Spell Damage, current data export shows no damage line; 150 ms cooldown per 3.5.0 note | 120% | 20 |
| Cast on Death | G | Trigger | Spell, Trigger | Each supported spell skill will be triggered when you die. Cannot support skills used by totems, traps, or mines. Vaal skills, channelling skills, and skills with a re... | 0→152% more Damage while Dead; 100% chance to Trigger Supported Non-Minion Spells on Death; Supported Skills Cost nothing | - | 0% | 20 |
| Cast on Melee Kill | R | Trigger | Melee, Attack, Spell, Trigger | Must support both a melee attack skill and a spell skill to work. The attack skill will trigger a spell when it kills an enemy. Cannot support totems, traps, or mines.... | Supported Melee Attacks will Trigger a Supported Spell on Kill | - | 120% | 20 |
| Cast on Ward Break | G | Trigger | Exceptional, Spell, Trigger | Each supported spell skill will be triggered when your Ward breaks. Cannot support skills used by totems, traps, or mines. Vaal skills, channelling skills, and skills ... | Supported Spells have 5% increased Cooldown Recovery Rate per 100 Ward, up to 400%; Trigger Supported Spells when your Ward Breaks | Supported Skills deal 30→22% less Spell Damage; cooldown 1 s | 200% | 3 |
| Cast when Damage Taken | R | Trigger | Spell, Trigger | Each supported spell skill will track damage you take, and be triggered when the total damage taken reaches a threshold. Cannot support skills used by totems, traps, o... | Trigger Supported Spells when you take 528→3272 total Damage from Hits | This Gem can only Support Skill Gems requiring Level 38→70 or lower; Supported Skills deal 65→27% less Damage; cooldown 0.25 s | 250% | 20 |
| Cast when Stunned | B | Trigger | Spell, Trigger | Each supported spell skill will have a chance to be triggered when you are stunned. Cannot support skills used by totems, traps, or mines. Vaal skills, channelling ski... | 50→69% chance to Trigger Supported Spells when you are Stunned, or Block a Stunning Hit | cooldown 0.1 s | 100% | 20 |
| Cast while Channelling | B | Trigger | Channelling, Spell, Trigger | Must support both a channelling skill and a non-channelling spell skill to work. The channelling skill will trigger a spell periodically while channelling. Cannot supp... | Trigger a Supported Spell every 0.40→0.32 seconds while Channelling Supported Skills | - | 120% | 20 |
| Chain | G | Chain | Chaining, Projectile | Supports projectile skills, and any other skills that chain. | Supported Skills Chain +2 times | Supported Skills deal 30→11% less Damage with Hits | 140% | 20 |
| Chance to Bleed | R | DoT / ailment / duration | Attack, Physical | Supports attack skills. | Supported Attacks have 25% chance to cause Bleeding; Supported Attacks deal 10→29% more Damage with Bleeding | - | 120% | 20 |
| Chance to Flee | G | Utility | - | Supports any skill that hits enemies. | Supported Skills have 25→44% chance to cause Monsters to Flee on Hit | - | 100% | 20 |
| Chance to Poison | G | DoT / ailment / duration | Chaos | Supports any skill that hits enemies. | Supported Skills have 40% chance to Poison on Hit; Supported Skills have 1→94 to 2→141 added Chaos Damage | - | 120% | 20 |
| Charged Mines | B | Delivery (totem/trap/mine) | Critical, Mine | Supports skills which throw mines. | Supported Skills have 8% increased Mine Throwing Speed per Frenzy Charge; Supported Skills have 20% increased Critical Strike Chance per Power Charge when used by Mines; 20→30% chance to gain a Frenzy Charge when a Mine from Supported Skills is Detonated targeting an Enemy; 20→30% chance to gain a Power Charge when a Mine from Supported Skills is Detonated targeting an Enemy | - | 140% | 20 |
| Charged Traps | G | Delivery (totem/trap/mine) | Critical, Trap | Supports skills which throw traps. | Supported Skills have 20→30% chance to gain a Frenzy Charge when your Trap is triggered by an Enemy; Supported Skills have 20→30% chance to gain a Power Charge when your Trap is triggered by an Enemy; Supported Skills have +15% to Critical Strike Multiplier per Power Charge when used by Traps; Supported Skills have 10% increased Trap Throwing Speed per Frenzy Charge | - | 120% | 20 |
| Close Combat | G | Range-conditional | Melee, Attack, Duration | Supports melee attack skills. Cannot support skills which create minions. | Supported Skills deal up to 25→39% more Melee Damage to Enemies, based on proximity; Supported Skills grant Combat Rush on Hit; Combat Rush lasts 2 seconds or until you use a Travel Skill; Combat Rush grants 20% more Attack Speed to Travel Skills not Supported by Close Combat | Supported Skills can only be used with Axes or Swords | 140% | 20 |
| Cluster Traps | G | Delivery (totem/trap/mine) | Trap | Supports traps skills, making them throw extra traps randomly around the targeted location. | Supported Skills throw up to 2 additional Traps; Supported Skills throw Traps randomly around targeted location; Supported Skills can have up to 5 additional Traps placed at a time | Supported Skills deal 61→55% less Damage | 140% | 20 |
| Cold Penetration | G | Flat more damage / added / conversion | Cold | Supports any skill that hits enemies, making those hits penetrate enemy cold resistance. | Supported Skills Penetrate 20→34% Cold Resistance | - | 130% | 20 |
| Cold to Fire | R | Flat more damage / added / conversion | Cold, Fire | Supports any skill that hits enemies. | Supported Skills gain 10→29% of Cold Damage as Extra Fire Damage; Supported Skills have 50% of Cold Damage Converted to Fire Damage | - | 120% | 20 |
| Combustion | B | DoT / ailment / duration | Fire | Supports any skill that hits enemies. | Supported Skills deal 10→19% more Fire Damage; Supported Skills have 25% chance to Ignite; Enemies Ignited by Supported Skills have -10% to Fire Resistance | - | 130% | 20 |
| Communion | B | Flat more damage / added / conversion | Exceptional, Spell, Minion, Physical | Supports spell skills that hit enemies. Cannot modify the skills of minions. | Supported Spells deal 17→20 to 25→30 added Physical Damage for each permanent Minion | - | 150% | 3 |
| Companionship | G | Minion | Exceptional, Minion | Supports skills that create minions which can be damaged. Cannot support triggered skills. | Minions from Supported Skills take 15% of Hit Damage from their Life before you if they are your only Minion; Minions from Supported Skills take 24→28% less Damage if they are your only Minion | - | 140% | 3 |
| Concentrated Effect | B | Area / extra targets | AoE | Supports any skill with an area of effect, regardless of whether that skill deals damage. | Supported Skills deal 25→39% more Area Damage | Supported Skills have 30% less Area of Effect | 140% | 20 |
| Congregation | B | Minion | Exceptional, Minion | Supports skills which create Minions. | 30→38% more maximum number of Minions from Supported Skills | - | 150% | 3 |
| Controlled Blaze | R | Ramp / conditional damage | Fire, Melee, Attack | Supports melee attack skills. | Supported Skills have 10→19% chance to Ignite; Each Supported Skill deals 10→14% more Damage with Ignite for each Ignite inflicted with it Recently, up to a maximum of 230→364% | Each Supported Skill deals 3% less Damage for each Ignite inflicted with it Recently, up to a maximum of 69→78% | 130% | 20 |
| Controlled Destruction | B | Flat more damage / added / conversion | Spell, Critical | Supports attack skills, or spell skills that deal damage. | Supported Skills deal 25→39% more Spell Damage | Supported Skills have 80% less Critical Strike Chance | 140% | 20 |
| Cooldown Recovery | B | Repeat | Exceptional | Supports skills that have a cooldown. Cannot modify the skills of minions. | Supported Skills have 30→40% increased Cooldown Recovery Rate | - | 150% | 3 |
| Corrupting Cry | R | DoT / ailment / duration | AoE, Physical, Warcry, Duration | Supports warcry skills. Cannot modify the skills of minions. | Corrupted Blood inflicted by Supported Warcries deals 52.7→691.8 base Physical Damage per second; Supported Warcries inflict Corrupted Blood on the first enemy Hit by each Attack they Exert; Corrupted Blood inflicted by Supported Warcries has a Base Duration of 2 seconds; Supported Warcries inflict 4 Corrupted Blood Debuffs | Supported Skills Cost Life instead of Mana; Supported Skills have 20% less Area of Effect | 1000% | 20 |
| Coursing Current (removed in 3.30.0) | B | DoT / ailment / duration | Exceptional, Cold, Lightning | Supports any skill that hits enemies. | 20→28% increased Effect of Chill inflicted with Supported Skills; 20→28% increased Effect of Shock inflicted with Supported Skills; Chill enemies when they are Shocked by Hits from Supported Skills, reducing Action Speed by Shock Effect; Shock enemies when they are Chilled by Hits from Supported Skills, increasing Damage taken by Chill Effect | - | 130% | 3 |
| Critical Strike Affliction | G | DoT / ailment / duration | Critical | Supports any skill that hits enemies. | Supported Skills have +70→98% Damage over Time Multiplier for Ailments from Critical Strikes | - | 130% | 20 |
| Cruelty | R | Ramp / conditional damage | Duration | Supports any skill that hits enemies. Minions cannot gain Cruelty. | Supported Skills deal 15→24% more Damage with Hits; Cruelty has a Base Duration of 4 seconds; Hits from Supported Skills grant Cruelty; 0→19% increased Effect of Cruelty granted by Supported Skills | - | 140% | 20 |
| Crystalfall | R | On-hit / on-kill effect | Exceptional, Attack, Slam, AoE, Melee | Supports Slam skills. Cannot support triggered skills or skills used by things other than you. | Supported Skills will Trigger Falling Crystal on Hit | - | 150% | 3 |
| Cull the Weak | G | Utility | Exceptional | Supports any skill that hits enemies. If normal or magic enemies are left below a percentage of maximum life after being hit by these skills, they will be killed. | Kill Normal and Magic Rarity Enemies that have 30→34% Life or lower when Hit by Supported Skills | - | 120% | 3 |
| Culling Strike | G | Utility | - | Supports any skill that hits enemies. If enemies are left below 10% of maximum life after being hit by these skills, they will be killed. | Kill Enemies that have 10% Life or lower when Hit by Supported Skills; Supported Skills deal 0→38% increased Damage | - | 110% | 20 |
| Cursed Ground | B | Aura / curse / warcry | AoE, Duration, Hex | Supports non-aura hex curse skills. | Supported Skills create Cursed Ground with a base Duration of 15→34 seconds; Hexes from Supported Skills have no Duration; Enemies on the Cursed Ground from a Supported Skill are Cursed with that Hex | Maximum 1 area of Cursed Ground | 140% | 20 |
| Damage on Full Life | R | Ramp / conditional damage | Attack | Supports attack skills, providing a bonus to all damage dealt by those skills while your life is full. | Supported Attack Skills deal 20→34% more Damage while on Full Life | - | 130% | 20 |
| Deadly Ailments | G | DoT / ailment / duration | - | Supports any skill that hits enemies. | Supported Skills deal 30→44% more Damage with Ailments | Supported Skills deal 80% less Damage with Hits | 140% | 20 |
| Decay | B | DoT / ailment / duration | Chaos | Supports any skill that hits enemies. | Supported Skills inflict Decay on Hit, dealing 162→1230 Chaos Damage per second for 8 seconds | - | 120% | 20 |
| Devour | B | On-hit / on-kill effect | - | Supports any skill that hits enemies. | Killing Blows with Supported Skills Consume corpses to Recover 24→366 Life and 10→40 Mana | - | 120% | 20 |
| Divine Sentinel | R | Minion | Exceptional, AoE, Minion | Supports skills that create sentinel minions, causing those minions to be created with a beneficial templar aura. | Minions from Supported Skills have 30→46% increased Area of Effect; Sentinels Summoned from Supported Skills have a Templar Aura | - | 200% | 3 |
| Eclipse | W | Utility | Exceptional | Supports any skill gem. Cannot support skills that don't come from gems. | +1 to Level of Supported Skill Gems; +4→12% to Quality of Supported Skill Gems | - | 98→94% | 3 |
| Efficacy | B | DoT / ailment / duration | Duration | Supports any skill that deals damage or has a duration. | Supported Skills deal 15→24% more Damage over Time; Supported Skills have 15→24% increased Skill Effect Duration | - | 130% | 20 |
| Eldritch Blasphemy | B | Aura / curse / warcry | Exceptional, Hex, Aura | Supports hex curse skills, turning them into auras that will apply their effect to all enemies in an area around you. | Supported Curse Skills apply their Curses as Auras; Supported Curse Skills also count as Aura Skills; Using Supported Skills is Instant; 80→90% increased Area of Effect of Supported Curse Skills; Enemies have Malignant Madness if they have been in Auras from Supported Skills for more than 5 seconds | 25% less Effect of Supported Curses; cooldown 1.2 s | 100% | 3 |
| Elemental Army | B | Minion | Minion | Supports skills which create Minions. | Minions from Supported Skills have +19→29% to all Elemental Resistances; Minions from Supported Skills have +0→2% to all maximum Elemental Resistances; Minions from Supported Skills inflict Exposure on Hit, applying -10% to the Elemental Resistance matching highest Damage type taken by Enemy; Minions from Supported Skills deal 10→19% more Elemental Damage | - | 120% | 20 |
| Elemental Damage with Attacks | R | Flat more damage / added / conversion | Attack | Supports attack skills. | Supported Attack Skills deal 20→34% more Elemental Damage | - | 130% | 20 |
| Elemental Focus | B | Flat more damage / added / conversion | - | Supports any skill that hits or burns enemies, or inflicts elemental ailments. | Supported Skills deal 20→34% more Elemental Damage | Supported Skills cannot inflict Elemental Ailments | 130% | 20 |
| Elemental Penetration | B | Flat more damage / added / conversion | - | Supports any skill that hits enemies, making those hits penetrate enemy elemental resistances. | Supported Skills Penetrate 14→28% Elemental Resistances | - | 130% | 20 |
| Elemental Proliferation | B | On-hit / on-kill effect | Cold, Fire, Lightning, AoE | Supports any skill that hits enemies, or could otherwise apply elemental ailments. | 0→19% increased Duration of Elemental Ailments on Enemies; Elemental Ailments inflicted by Supported Skills spread to other enemies within 1.2→1.5 metres; Supported Skills have 20% chance to Freeze, Shock and Ignite | - | 110% | 20 |
| Empower | R | Utility | Exceptional | Supports any skill gem. Once this gem reaches level 2 or above, will raise the level of supported gems. Cannot support skills that don't come from gems. | +0→2 to Level of Supported Skill Gems | - | 130% | 3 |
| Endurance Charge on Melee Stun | R | Ramp / conditional damage | Melee, Attack | Supports melee attack skills. | 4% more Damage per Endurance Charge; Supported Skills have 0→19% reduced Enemy Stun Threshold; Gain an Endurance Charge when you Stun an Enemy with a Melee Hit from Supported Skills | - | 120% | 20 |
| Energy Leech | B | Ramp / conditional damage | - | Supports any skill that hits enemies, causing those hits to leech energy shield based on damage dealt. | Supported Skills have 1.5→1.9% of Damage Leeched as Energy Shield; Supported Skills deal 15→24% more Damage while on Full Energy Shield | - | 130% | 20 |
| Enhance | G | Utility | Exceptional | Supports any skill gem. Once this gem reaches level 2 or above, will raise the quality of supported gems. Cannot support skills that don't come from gems. | +0→16% to Quality of Supported Skill Gems | - | 120% | 3 |
| Enlighten | B | Utility | Exceptional | Supports any skill gem. Once this gem reaches level 2 or above, will apply a cost & reservation multiplier to supported gems. Cannot support skills that don't come fro... | Lowers the cost and reservation multiplier of supported gems (see Cost × column; L1 has no effect) | - | 100→92% | 3 |
| Eternal Blessing | R | Aura / curse / warcry | Aura, Blessing | Supports aura skills that reserve life or mana to create auras around you. | Supported Skills have 0→19% increased Aura effect; Supported Skills have no Reservation; Supported Skills also count as Blessing Skills | You can only have one Aura on you from your Blessing Skills; Your Non-Blessing Skills which Reserve Mana are Disabled while you have an Aura from a Supported Skill on you | 100% | 20 |
| Excommunicate | R | DoT / ailment / duration | Lightning, Fire, Physical, Melee, Attack, Duration | Supports melee attacks. Does not modify skills used by minions. | Supported Skills gain 7→16% of Physical Damage as Extra Fire Damage; Supported Skills gain 8→17% of Physical Damage as Extra Lightning Damage; Supported Skills Excommunicate Enemies on Melee Hit for 3 seconds | - | 130% | 20 |
| Exemplar | B | Minion | Critical, Minion | Supports skills that create minions. | Minions from Supported Skills have 20→40% increased Critical Strike Chance for each time you've Critically Struck recently with an Attack, up to 200%; Minions from Supported Skills have +8→20% to Critical Strike Multiplier for each time you've Critically Struck recently with an Attack, up to +100% | - | 120% | 20 |
| Expert Retaliation | R | Utility | Retaliation | Supports retaliation skills. | Supported Retaliation Skills become Usable for 20→39% longer; Supported Skills have 40→78% more Cooldown Recovery Rate | - | 130% | 20 |
| Faster Attacks | G | Speed | Attack | Supports attack skills. | Supported Skills have 20→44% increased Attack Speed | - | 110% | 20 |
| Faster Casting | B | Speed | Spell | Supports non-instant spell skills. | Supported Skills have 20→39% increased Cast Speed | - | 110% | 20 |
| Faster Projectiles | G | Speed | Projectile | Supports projectile skills. | Supported Skills have 50→69% increased Projectile Speed; Supported Skills deal 20→29% increased Projectile Damage | - | 120% | 20 |
| Feeding Frenzy | B | Minion | Minion, Duration | Supports skills which create Minions. | Feeding Frenzy base Duration is 4→5.9 seconds; Minions from Supported Skills have 25→44% chance to grant Feeding Frenzy to you on Hit; Minions from Supported Skills are Aggressive | - | 120% | 20 |
| Fire Penetration | R | Flat more damage / added / conversion | Fire | Supports any skill that hits enemies, making those hits penetrate enemy fire resistance. | Supported Skills Penetrate 20→34% Fire Resistance | - | 130% | 20 |
| Fissure | R | On-hit / on-kill effect | Exceptional, Attack, AoE, Melee, Slam, Fire, Trigger | Supports slam skills you use yourself, causing them to create fissures when impacting the ground. | Supported Skills Trigger Fissure on Slam impact | Supported Skills can only be used with Axes, Maces, Sceptres or Staves | 140% | 3 |
| Fist of War | R | Area / extra targets | Slam, Attack, Melee, AoE | Supports slam skills, providing a powerful boost when they're used, with a delay before they can be boosted again. Cannot support Vaal skills or triggered skills. Cann... | Ancestral Boost does not apply to repeats of the Attack; Ancestrally Boosted Slams deal 70→98% more Damage with Hits and Ailments; Ancestrally Boosted Slams have 40→59% increased Area of Effect | Attacks with Supported Skill are Ancestrally Boosted, no more than once every 2.5→1.8 seconds | 140% | 20 |
| Flamewood | R | On-hit / on-kill effect | Totem, Spell, AoE, Fire, Projectile, Trigger | Supports skills which summon totems. Cannot modify the skills of minions. | Totems from Supported Skills gain the Avenging Flame; Skill and Trigger it when Hit by an Enemy | - | 140% | 20 |
| Focused Ballista | G | Delivery (totem/trap/mine) | Projectile, Totem | Supports skills that summon ballista totems. Cannot modify the skills of minions. | Supported Skills have 40→68% increased Totem Placement speed; Supported Skills have 25→35% more Attack Speed; Supported Skills deal 0→9% more Damage | Ballista Totems from Supported Skills only Attack when you fire an Attack Projectile | 140% | 20 |
| Focused Channelling | B | Ramp / conditional damage | Channelling, Spell | Supports channelling spells you cast yourself, significantly empowering their damage the longer they are channelled for, while also raising their cost. Cannot modify t... | Supported Skills deal 9→24% more Damage per second Channelled, up to a maximum of 60% | Supported Skills have 20% more Cost per second Channelled, up to a maximum of 100% | 100% | 20 |
| Fork | G | Fork | Projectile | Supports projectile skills, making their projectiles fork into two projectiles the first time they hit an enemy and don't pierce it. | Projectiles from Supported Skills Fork; Supported Skills deal 10% less → 9% more Projectile Damage | - | 130% | 20 |
| Fortify | R | Ramp / conditional damage | Attack, Melee | Supports melee attack skills that are not triggered. | Melee Hits from Supported Skills Fortify; Supported Skills deal 10→19% more Damage with Ailments caused by Melee Hits; Supported Skills deal 10→19% more Melee Damage | - | 130% | 20 |
| Foulgrasp | B | On-hit / on-kill effect | Exceptional, Brand, AoE, Spell, Lightning, Trigger | Supports brand skills that can be recalled. | Supported Skills can Cast 2 additional Brands; Supported Brands Trigger Foulgrasp when they are Recalled | - | 130% | 3 |
| Fresh Meat | B | Minion | Critical, Minion | Supports skills that create minions. | Minions created by Supported Skills gain Wakened Fury and Adrenaline for 10% of their Duration, up to a maximum of 10 seconds; Wakened Fury grants +2→3.9% to Critical Strike Chance; Wakened Fury grants +50→69% to Critical Strike Multiplier | - | 140% | 20 |
| Frigid Bond | B | DoT / ailment / duration | Cold, Link, Duration | Supports link skills. | Supported Skills Damage and Chill Enemies between you and Linked Targets; Supported Skills deal 414.7→4335.8 Base Cold Damage per second; Damage and Chill Linger for a Base Duration of 3 seconds; Modifiers to Spell Damage apply to Supported Skill's Damage Over Time effect | - | 140% | 20 |
| Frostmage | B | Flat more damage / added / conversion | Exceptional, Cold, Arcane, Spell | Supports spell skills that deal damage with hits and have no reservation. Cannot support arcane skills, Brand skills, Orb skills, Vaal skills, or skills used by totems... | Supported Skills gain Added Cold Damage equal to 22→26% of Reserved Maximum Mana | Supported Skills gain Base Mana Cost equal to 5% of Reserved Maximum Mana | 100% | 3 |
| Generosity | R | Aura / curse / warcry | Aura | Supports aura skills that affect you and allies, increasing the aura's effect on allies, but preventing it from affecting you at all. Cannot support curse auras, or ot... | Non-Curse Auras from Supported Skills have 20→39% increased Effect | Supported Auras do not affect you | 100% | 20 |
| Gluttony | B | More projectiles | Exceptional, Projectile, Spell, Duration | Supports Projectile Spells you cast yourself. Cannot support orb skills, triggered skills, brand skills, Vaal skills, channelling skills, skills with a reservation, or... | Gain 1 Gluttony on casting Supported Spells; On reaching 10 Gluttony, lose all Gluttony and gain Disgorge for 4 seconds; While you have Disgorge Supported Spells fire Projectiles in a circle; While you have Disgorge Supported Spells fire 5→7 additional Projectiles | - | 140% | 3 |
| Greater Ancestral Call | R | Area / extra targets | Exceptional, Melee, Attack, Strike | Supports melee strike skills, causing them to also strike at extra targets simultaneously. The extra targets must be a minimum distance from the user. If supporting a ... | Supported Strike Skills target 3 additional nearby Enemies; Extra Targets for Supported Skills can be found 20→40% further away | - | 140% | 3 |
| Greater Chain | G | Chain | Exceptional, Chaining, Projectile | Supports projectile skills, and any other skills that chain. | Supported Skills Chain +1 times; Supported Skills have 0→30% increased Chaining range; Supported Skills Chain 50% more times | - | 150% | 3 |
| Greater Devour | B | On-hit / on-kill effect | Exceptional | Supports any skill that hits enemies. | Killing Blows with Supported Skills Consume corpses to Recover 400→484 Life and 40→48 Mana; Consuming a Corpse with Supported Skills has 2→4% chance to grant a Soul per Power | - | 130% | 3 |
| Greater Fork | G | Fork | Exceptional, Projectile | Supports projectile skills, making their projectiles fork into two projectiles the first two times they hit an enemy and don't pierce it. | Projectiles from Supported Skills Fork; Projectiles from Supported Skills can Fork an additional Time; Projectiles from Supported Skills have 30→50% chance for an additional; Projectile when Forking | - | 140% | 3 |
| Greater Kinetic Instability | B | On-hit / on-kill effect | Exceptional, Critical, AoE, Trigger, Attack, Duration | Supports Wand Attacks, granting them a chance to trigger Kinetic Flux on critical strike. Cannot support triggered skills or skills used by things other than you. Cann... | Supported Skills Trigger Kinetic Flux on Critical Strike | - | 130% | 3 |
| Greater Multiple Projectiles | G | More projectiles | Projectile | Supports projectile skills. | Supported Skills fire 4 additional Projectiles | Supported Skills deal 35→26% less Projectile Damage | 150% | 20 |
| Greater Multistrike | R | Repeat | Exceptional, Attack, Melee | Supports melee attack skills, making them repeat three times when used, targeting a random enemy each time. Cannot support Vaal skills, channelling skills, travel skil... | Supported Skills Repeat 3 additional times; Supported Skills have 40→50% more Melee Attack Speed; First Repeat of Supported Skills deals 22% more Damage; Second Repeat of Supported Skills deals 44% more Damage; Third Repeat of Supported Skills deals 66% more Damage | Supported Skills deal 20% less Attack Damage | 160% | 3 |
| Greater Spell Cascade | B | Area / extra targets | AoE, Spell, Exceptional | Supports spell skills that apply an effect to an area around a targeted location. Cannot support Vaal skills or skills used by totems, traps, or mines. Cannot modify t... | Supported Area of Effect Skills also affect areas in front of, behind, and on each side of the targeted area | Supported Skills have 30→24% less Area of Effect; Supported Skills deal 30→24% less Damage | 140% | 3 |
| Greater Spell Echo | B | Repeat | Exceptional, Spell, AoE | Supports spell skills, making them repeat when cast. Cannot support Vaal skills, totem skills, brand skills, channelling skills, triggered skills, instant skills, reta... | Supported Skills Repeat an additional 2 times; Supported Skills have 56→62% more Cast Speed; Supported Skills have 20→24% increased Area of Effect per Repeat; Supported Skills deal 10→14% more Spell Damage per Repeat | - | 160% | 3 |
| Greater Unleash | B | Repeat | Exceptional, Spell | Supports spell skills, making their effect reoccur when cast. Cannot support skills with cooldowns, triggered skills, Brand skills, Vaal skills, channelling skills, sk... | Supported Spells gain a Seal every 0.70→0.66 seconds, to a maximum of 4 Seals; Supported Spells are Unsealed when cast, and their effects Reoccur for each Seal lost | Supported Skills deal 25→23% less Damage when Reoccurring | 150% | 3 |
| Greater Volley | G | More projectiles | Projectile | Supports skills that fire projectiles from the user. Does not affect projectiles fired from other locations as secondary effects. Does not support skills that fire pro... | Supported Skills fire 4 additional Projectiles; Supported Skills also fire Projectiles from up to 4 points on each side of you | Supported Skills deal 30→21% less Projectile Damage | 150% | 20 |
| Guardian's Blessing | R | Minion | Aura, Blessing, Minion | Must support both a skill that creates minions which can be damaged, and  an aura skill that creates permanent auras around you. Cannot support triggered skills, banne... | Supported Skills have 30% reduced → 27% increased Aura effect; Supported Aura Skills have no Reservation; Supported Skills also count as Blessing Skills | You can only have one Aura on you from your Blessing Skills; Supported Skills cannot apply Auras on you unless you have Minions from a Supported Skill | 200% | 20 |
| Hallow | R | DoT / ailment / duration | Physical, Fire, Melee, Attack | Supports melee attacks you use yourself. Does not modify skills used by minions. | 0→36% increased magnitude of Hallowing Flame inflicted by Supported Skills; Supported Skills inflict Hallowing Flame on Melee Hit | - | 110% | 20 |
| Hex Bloom | B | On-hit / on-kill effect | Hex | Supports hex curse skills. Hexes from auras or cursed ground cannot transfer. | Supported Skills have 0→28% increased Hex Transfer range; Hexes from Supported Skills Transfer to all Enemies within 3 metres when Hexed Enemy dies | - | 140% | 20 |
| Hexpass | B | Aura / curse / warcry | Exceptional, Hex | Supports hex curse skills. | Hexes applied by Supported Curse Skills affect Hexproof Enemies; Enemies affected by Hexes from Supported Curse Skills cannot deal Critical Strikes | 30→20% reduced Area of Effect of Supported Curse Skills | 150% | 3 |
| Hextoad | B | On-hit / on-kill effect | Exceptional, AoE, Duration, Hex, Spell, Chaos | Supports non-aura hex curse skills. | Supported Skills create Cursed Ground with a base Duration of 10→14 seconds; Hexes from Supported Skills have no Duration; Enemies on the Cursed Ground from a Supported Skill are Cursed with that Hex; Cursed Ground from Supported Skills Triggers Bursting Toad every 1→0.8 seconds | Maximum 1 area of Cursed Ground | 160% | 3 |
| Hextouch | B | Trigger | Hex, Trigger | Must support both a skill that hits enemies, and a hex curse skill to work. The hex will be applied when enemies are hit by the other skill. Cannot support totems, tra... | Supported Skills apply supported Curses on Hit | - | 130% | 20 |
| High-Impact Mine | B | Delivery (totem/trap/mine) | Mine, AoE, Aura | Supports spells, or attacks that use bows or wands. Instead of using that skill, you will throw a mine that will use the skill for you when you detonate it. Mines cann... | Mine lasts 5 seconds; Supported Skills have a Base Mine Detonation Time of 0.25 seconds; Each Mine from Supported Skills applies 2% chance to deal Double Damage to Hits against Enemies near it, up to a maximum of 100% | Supported Attack Skills cannot be used with Melee Weapons; Supported Skills gain a Base Reservation equal to Base Mana and Life Cost; Supported Skills deal 60→55% less Damage | 65% | 20 |
| Hiveborn | B | On-hit / on-kill effect | Exceptional, Minion, Cold, Spell, Trigger | Supports offering skills you use yourself. | Supported Offerings Trigger Summon Hiveborn when used | - | 130% | 3 |
| Hypothermia | G | DoT / ailment / duration | Cold | Supports any skill that deals damage. | Supported Skills have +20% chance to Freeze Enemies which are Chilled; Supported Skills deal 20→29% more Cold Damage Over Time; Supported Skills deal 20→29% more Damage with Hits and Ailments against Chilled Enemies | - | 130% | 20 |
| Ice Bite | G | DoT / ailment / duration | Cold | Supports any skill you use to hit enemies yourself. Cannot support skills used by totems, traps, or mines. | Supported Skills have 15% chance to Freeze; Supported Skills have 50→69% chance to gain a Frenzy Charge on Killing a Frozen Enemy; Supported Skills have 8→69 to 12→103 added Cold Damage; Supported Skills have 2→15 to 3→23 added Cold Damage per Frenzy Charge | - | 120% | 20 |
| Ignite Proliferation | B | On-hit / on-kill effect | Fire, AoE | Supports any skill that hits enemies. | Ignites caused by Supported Skills spread to other Enemies within 1.4→2 metres; Supported Skills deal 15→24% more Damage with Ignite | - | 130% | 20 |
| Immolate | B | DoT / ailment / duration | Fire | Supports any skill that hits enemies. | Supported Skills deal 42→205 to 63→308 added Fire Damage against Burning Enemies | - | 120% | 20 |
| Impale | G | DoT / ailment / duration | Attack, Physical | Supports attack skills. | Supported Attacks have 60% chance to Impale Enemies on Hit; Supported Attacks have 0→28% increased Impale Effect | - | 130% | 20 |
| Impending Doom | B | On-hit / on-kill effect | Hex, Spell, AoE, Chaos, Trigger | Supports hex curse skills, causing them to trigger Doom Blast when the hex ends. Cannot support curse skills which are triggered or applied as an aura. | Trigger Doom Blast when a Hex from Supported Curse Skills ends | - | 130% | 20 |
| Increased Area of Effect | B | Area / extra targets | AoE | Supports any skill with an area of effect. | Supported Skills have 30→49% increased Area of Effect | - | 130% | 20 |
| Increased Critical Damage | B | Crit | Critical | Supports any skill that hits enemies. | Supported Skills have +100→138% to Critical Strike Multiplier | - | 130% | 20 |
| Increased Critical Strikes | B | Crit | Critical | Supports any skill that hits enemies. | Supported Skills have 60→117% increased Critical Strike Chance; Supported Skills have +2% to Critical Strike Chance | - | 120% | 20 |
| Infernal Legion | B | Minion | Fire, AoE, Minion | Supports skills which create Minions. | Minions from Supported Skills deal 16.7→2468.6 Fire Damage per second to Enemies near them; Minions from Supported Skills have +0→0.5 metres to Radius of their Burning Effect | Minions from Supported Skills take 40% of their Maximum Life as Fire Damage per second | 120% | 20 |
| Infused Channelling | B | Ramp / conditional damage | Channelling | Supports any channelling skill, protecting you from damage while you channel it. Cannot modify the skills of minions. | Supported Skills deal 20→29% more Damage; While Channelling a Supported Skill, take 12% less Damage from Hits | - | 130% | 20 |
| Innervate | B | DoT / ailment / duration | Lightning, Duration | Supports any skill you use to hit enemies yourself. Cannot support skills used by totems, traps, or mines. | Gain Innervation on Killing a Shocked Enemy with Supported Skills; Innervation grants 1→8 to 17→145 Lightning Damage; Innervation lasts 8 seconds; Supported Skills have 20% chance to Shock; Supported Skills have 2→14 to 29→251 added Lightning Damage | - | 120% | 20 |
| Inspiration | R | Ramp / conditional damage | Critical | Supports any skill. Minions, Totems, Traps and Mines cannot gain Inspiration Charges. | Supported Skills have 25→34% less Mana Cost; Gain an Inspiration Charge when you Spend Mana on Upfront Costs or Effects of Supported Skills; Supported Skills have 6→8% increased Critical Strike Chance per Inspiration Charge; Supported Skills deal 3→5% more Elemental Damage per Inspiration Charge; Lose all Inspiration Charges after Spending a total of 122→800 Mana on Upfront Costs and Effects of Supported Skills | - | 120% | 20 |
| Intensify | B | Area / extra targets | AoE, Spell | Supports spell skills that you cast yourself. Cannot support triggered skills, Vaal skills, instant skills, channelling skills, skills with a reservation or which crea... | Supported Skills have 30→49% increased Area of Effect; Supported Spells gain Intensity when you Cast them, to a maximum of 3; Supported Skills deal 12→16% more Area Damage with Hits per Intensity | Supported Spells lose 1 Intensity every 0.5 seconds while moving, or immediately if you teleport; Supported Skills have 15% less Area of Effect per Intensity | 130% | 20 |
| Invention | G | Ramp / conditional damage | Exceptional, Trap, Mine | Supports skills which throw Traps or Mines. | Supported Skills deal 14→20% more Damage for each second they have been placed before triggering, up to 100%; Supported Skills have 14→20% increased Area of Effect for each second they have been placed before triggering, up to 100% | - | 130% | 3 |
| Invert the Rules | B | Flat more damage / added / conversion | Exceptional | Supports any skill that hits enemies. | Hits from Supported Skills have 35→41% chance to treat Enemy Monster Elemental Resistance values as inverted | - | 140% | 3 |
| Iron Grip | R | Flat more damage / added / conversion | Projectile, Physical | Supports attack skills that fire projectiles, making the increase to physical melee damage from strength also increase their physical projectile damage. | Strength's Damage bonus applies to Projectile Attack Damage as well for Supported Skills; Supported Skills deal 0→38% increased Projectile Damage | - | 110% | 20 |
| Iron Will | R | Flat more damage / added / conversion | Spell | Supports spell skills, making the increase to physical melee damage from strength also increase their spell damage. | Strength's Damage bonus applies to all Spell Damage as well for Supported Skills; Supported Skills deal 0→38% increased Spell Damage | - | 110% | 20 |
| Item Quantity (removed in 1.1.0) | R | Utility | - | Supports any skill that can kill enemies. | 17→36% increased Quantity of Items Dropped by Enemies Slain from Supported Skills | - | 100% | 20 |
| Item Rarity | B | Utility | - | Supports any skill that can kill enemies. | +40→59% to Rarity of Items Dropped by Enemies Slain from Supported Skills | - | 100% | 20 |
| Kinetic Instability | B | On-hit / on-kill effect | AoE, Trigger, Attack, Duration | Supports Wand Attacks, granting them a chance to trigger Kinetic Flux on kill. Cannot support triggered skills or skills used by things other than you. Cannot modify t... | Supported Skills trigger Kinetic Flux on Killing Blow | - | 120% | 20 |
| Knockback | R | Utility | - | Supports any skill that hits enemies. | Supported Skills have 25→44% chance to Knock Enemies Back on hit; Supported Skills have 50% increased Knockback Distance | - | 100% | 20 |
| Less Duration | R | DoT / ailment / duration | Duration | Supports any skill that has a duration. | Supported Skills deal 10→19% more Damage | Supported Skills have 40→49% less Skill Effect Duration | 130% | 20 |
| Lethal Dose | G | DoT / ailment / duration | Exceptional, Chaos | Supports any skill that hits enemies. | Poisoning non-Poisoned Enemies with Supported Skills inflicts 2 additional Poisons | Supported Skills deal 40→30% less Damage with Poison | 140% | 3 |
| Life Gain on Hit | R | Utility | Attack | Supports attack skills. | 6→44 Life gained per Enemy Hit with Supported Attacks | - | 130% | 20 |
| Life Leech | R | Utility | - | Supports any skill that hits enemies, causing those hits to leech life based on damage dealt. | Supported Skills have 2→3.9% of Damage Leeched as Life | - | 110% | 20 |
| Lifetap | R | Ramp / conditional damage | Duration | Supports any non-blessing skill. Minions cannot gain the Lifetap buff. | Gain Lifetap after Spending a total of 23→273 Life on Upfront Costs and Effects of a Supported Skill; Supported Skills deal 10→19% more Damage while you have Lifetap; Lifetap lasts 4 seconds | Supported Skills Cost Life instead of Mana | 300% | 20 |
| Lightning Penetration | B | Flat more damage / added / conversion | Lightning | Supports any skill that hits enemies, making those hits penetrate enemy lightning resistance. | Supported Skills Penetrate 20→34% Lightning Resistance | - | 130% | 20 |
| Living Lightning | B | On-hit / on-kill effect | Lightning, Spell, Minion, Duration, Trigger | Supports Skills which cause Damaging Hits, causing them to trigger Summon Living Lightning when dealing lightning damage. Cannot support skills used by totems, traps, ... | Trigger Summon Living Lightning when a Supported Skill deals Lightning Damage with a Hit | - | 120% | 20 |
| Locus Mine | G | Delivery (totem/trap/mine) | Bow, Attack, Projectile, Mine | Supports attack skills that use bows or wands and fire projectiles ahead. Instead of using that skill, you will throw mines that will use the skill for you when you de... | Supported Skills always fire at least 1 Projectile; Supported Skills throw up to 2 additional Mines; Mine lasts 5 seconds; Mines using Supported Skills always target your location; Supported Skills throw Mines in an Arc; Supported Skills have a Base Mine Detonation Time of 0.25 seconds | Supported Attack Skills cannot be used with Melee Weapons; Supported Skills fire 30% less Projectiles; Supported Skills gain a Base Reservation equal to Base Mana and Life Cost; Mines from Supported Skills can't be Detonated while within 3 metres of you; Supported Skills deal 30→11% less Damage | 50% | 20 |
| Machinations | G | Flat more damage / added / conversion | Exceptional, Physical, Chaos | Supports skills that hit enemies. Cannot modify the skills of minions. | Supported Skills gain 6→8% of Physical Damage as Extra Chaos Damage per Keystone | Supported Skills have 10% increased Cost per Keystone | 120% | 3 |
| Maim | R | DoT / ailment / duration | Attack, Physical | Supports attack skills, or other skills that can maim enemies. | Supported Skills deal 10→19% more Physical Damage; Supported Attacks have 30% chance to Maim on Hit; Enemies Maimed by Supported Skills take 10% increased Physical Damage | - | 130% | 20 |
| Mana Leech | G | Utility | - | Supports attack skills that hit enemies, causing those hits to leech mana based on damage dealt. | Supported Attacks have 2→3.9% of Damage Leeched as Mana | - | 100% | 20 |
| Manaforged Arrows | G | Trigger | Bow, Trigger | Supports bow attack skills, causing them to trigger when you've spent enough mana in total on other bow attacks. Cannot modify the skills of minions. Cannot support to... | Supported Skills deal 1% more Damage with Hits and Ailments per 1 Mana Cost; Supported Skills Trigger once total Mana Spent on other Bow Attacks exceeds 300% of their Mana Cost | Supported Skills deal 40→31% less Damage; cooldown 0.5 s | 200% | 20 |
| Mark On Hit | G | Trigger | Mark, Trigger | Supports mark curse skills. | Trigger Supported Skill when you Hit a Rare or Unique Enemy with an Attack | 30→21% reduced Effect of Marks from Supported Skills; cooldown 4 s | 200% | 20 |
| Meat Shield | B | Minion | Minion | Supports skills which create Minions. | Minions from Supported Skills have 20% chance to Taunt on Hit; Supported Skills have 10→29% increased Minion Movement Speed; Minions from Supported Skills deal 20→30% more Damage with Hits and Ailments to Enemies that are Near you; Minions from Supported Skills take 15→24% less Damage; Minions from Supported Skills are Defensive | - | 120% | 20 |
| Melee Physical Damage | R | Flat more damage / added / conversion | Melee, Physical, Attack | Supports melee attack skills. | Supported Skills deal 30→49% more Melee Physical Damage; Supported Skills deal 30→49% more Damage with Bleeding and Poison caused by Melee Hits | Supported Skills have 10% less Attack Speed | 130% | 20 |
| Melee Splash | R | Area / extra targets | Melee, Attack, Strike, AoE | Supports melee strike skills, causing their melee strike to deal splash damage around each target hit. | Supported Skills deal Splash Damage to surrounding targets; Supported Skills have 0→57% more Melee Splash Area of Effect | Supported Skills deal 40% less Splash Damage to surrounding targets | 130% | 20 |
| Minefield | B | Delivery (totem/trap/mine) | Mine | Supports skills which throw mines. | Supported Skills throw up to 4 additional Mines; Supported Skills can have up to 3 additional Remote Mines placed at a time | Supported Skills have 55→46% less Mine Throwing Speed | 140% | 20 |
| Minion Damage | B | Minion | Minion | Supports skills which create Minions. | Minions from Supported Skills deal 25→39% more Damage | Minions from Supported Skills have 25% less Maximum Life | 140% | 20 |
| Minion Life | B | Minion | Minion | Supports skills which create Minions. | Supported Skills have 30→49% more Minion maximum Life | - | 120% | 20 |
| Minion Speed | B | Minion | Movement, Minion | Supports skills which create Minions. | Supported Skills have 25→34% increased Minion Attack Speed; Supported Skills have 25→34% increased Minion Cast Speed; Supported Skills have 25→44% increased Minion Movement Speed | - | 120% | 20 |
| Mirage Archer | G | Repeat | Bow, Attack, Duration | Supports attack skills that can be used with bows. Supported skills can only be used with bows. Cannot support Vaal skills, minion skills, movement skills, or skills u... | When you Hit an Enemy with an Arrow from a Supported Skill, Summon a Mirage Archer which uses that Skill; Mirage Archer can use Triggered Attacks as though they were not Triggered; Mirage Archer lasts 4 seconds | Maximum 1 Summoned Mirage Archer; Mirage Archer uses Supported Skill with 60% less Attack Speed; Mirage Archer deals 40→31% less Damage with Supported Skills | 130% | 20 |
| Momentum | G | Speed | Attack, Duration | Supports attack skills that aren't triggered. | Gain 1 Momentum when you Use a Supported Skill; Gain 1 Momentum every 0.70→0.51 seconds while Channelling a Supported Skill; Supported Skills have 15→20% increased Attack Speed per Momentum; When you reach 3→5 Momentum, lose all Momentum and gain; Swiftness for 1.5 seconds; Swiftness grants 15% increased Movement Speed per Momentum lost | Lose all Momentum if you Move | 110% | 20 |
| More Duration | R | DoT / ailment / duration | Duration | Supports any skill with a duration. | Supported Skills have 30→39% more Skill Effect Duration | - | 130% | 20 |
| Multiple Projectiles | G | More projectiles | Projectile | Supports projectile skills. | Supported Skills fire 2 additional Projectiles | Supported Skills deal 15→6% less Projectile Damage | 130% | 20 |
| Multiple Totems | R | Delivery (totem/trap/mine) | Totem | Supports skills which summon totems. | Supported Skills have +2 to maximum number of Summoned Totems; Supported Skills Summon two Totems instead of one | Supported Skills deal 40→21% less Damage | 140% | 20 |
| Multiple Traps | G | Delivery (totem/trap/mine) | Trap | Supports traps skills, making them throw extra traps in a line. | Supported Skills throw up to 2 additional Traps; Supported Skills can have up to 3 additional Traps placed at a time | Supported Skills deal 58→52% less Damage | 140% | 20 |
| Multistrike | R | Repeat | Attack, Melee | Supports melee attack skills, making them repeat twice when used, targeting a random enemy each time. Cannot support Vaal skills, channelling skills, travel skills, re... | Supported Skills Repeat 2 additional times; Supported Skills have 35→44% more Melee Attack Speed; First Repeat of Supported Skills deals 22% more Damage; Second Repeat of Supported Skills deals 44% more Damage | Supported Skills deal 30→20% less Attack Damage | 150% | 20 |
| Nightblade | G | Ramp / conditional damage | Attack, Critical | Supports attack skills. Cannot support skills which create minions. | Supported Skills grant Elusive on Critical Strike; Supported Skills have +0.7→1% to Critical Strike Chance while Elusive; 0→38% increased Effect of Elusive from Supported Skills; Elusive from Supported Skills also grants +100→138% to Critical Strike Multiplier for Skills Supported by Nightblade | Supported Skills can only be used with Claws or Daggers | 140% | 20 |
| Overcharge | B | DoT / ailment / duration | Lightning | Supports any skill that hits enemies. | Supported Skills have 50% chance to Shock; Supported Skills Shock Enemies as though dealing 500→690% more Damage | Supported Skills deal 25% less Damage | 120% | 20 |
| Overexertion | R | Ramp / conditional damage | Warcry, Melee, Attack | Supports melee attack skills which can be exerted. Cannot modify the skills of minions. Vaal skills and channelling skills cannot be exerted. | Supported Attacks deal 7→10% more Damage for each Warcry Exerting them; Supported Attacks deal 10→14% more Damage if Exerted | - | 140% | 20 |
| Overheat | R | Ramp / conditional damage | Exceptional, Melee, Attack | Supports melee attack skills you use yourself. Cannot modify the skills of minions. | Supported Skills consume all Fortification on use, dealing 6→8% more Damage with Ailments per 3 Fortification consumed | - | 120% | 3 |
| Overloaded Intensity | B | Ramp / conditional damage | Exceptional, Spell, Critical | Supports spells skills that gain Intensity. | Gain a stack of Overloaded Intensity for 10 seconds after losing 6 Intensity with Supported Skills; Supported Skills have +1→1.4% to Critical Strike Chance per Overloaded Intensity; Supported Skills have +40→50% to Critical Strike Multiplier per Overloaded Intensity | - | 140% | 3 |
| Pacifism | G | Utility | Exceptional | Supports any skill that hits enemies. | Supported Skills have 10→20% chance to cause Monsters to Flee on Hit | Hits froms Supported Skills cannot kill Enemies | 100% | 3 |
| Physical to Lightning | B | Flat more damage / added / conversion | Lightning, Physical | Supports any skill that hits enemies. | Supported Skills gain 10→29% of Physical Damage as Extra Lightning Damage; Supported Skills have 50% of Physical Damage Converted to Lightning Damage | - | 120% | 20 |
| Pierce | G | Pierce | Projectile | Supports projectile skills. | Projectiles from Supported Skills Pierce 2→4 additional Targets; Supported Skills deal 0→19% more Projectile Damage | - | 120% | 20 |
| Pinpoint | B | More projectiles | Projectile, Spell | Supports projectile spells you cast yourself. Cannot support triggered skills, Vaal skills, instant skills, channelling skills, skills with a reservation or which crea... | Supported Spells gain Intensity when you Cast them, to a maximum of 3; Projectiles from Supported Skills deal 20% more Damage with Hits per Intensity; Supported Skills always fire at least 1 Projectile; Supported Skills fire 3 additional Projectiles | Supported Skills fire 1 fewer Projectile per Intensity; Supported Spells lose 1 Intensity every 0.5 seconds while moving, or immediately if you teleport; Supported Skills deal 19→10% less Projectile Damage | 130% | 20 |
| Point Blank | G | Range-conditional | Projectile, Attack | Supports projectile skills. | Projectile attack hits deal up to 30% more damage at the start of travel; 0→38% increased Projectile Damage | Deals less damage as the projectile travels farther (keystone curve: 0 change at 3.5 m, 30% less at 12 m) | 110% | 20 |
| Power Charge On Critical | B | Ramp / conditional damage | Critical | Supports any skill that hits enemies. | Supported Skills have 35→54% chance to gain a Power Charge on Critical Strike; Supported Skills deal 4% more Damage per Power Charge | - | 120% | 20 |
| Predator | B | Minion | Minion, Spell, Duration | Supports skills which create Minions. | Minions from Supported Skills deal 6→12% more Damage; Minions from Supported Skills deal 15→24% more Damage to the Prey with Hits and Ailments; Minions from Supported Skills always target the Prey if possible | - | 130% | 20 |
| Prismatic Burst | B | On-hit / on-kill effect | Spell, AoE, Fire, Cold, Lightning, Prismatic, Trigger | Supports attacks, causing them to trigger the Prismatic Burst spell. Cannot support triggered attacks or attacks used by things other than you. Cannot modify the skill... | Supported Skills will Trigger Prismatic Burst on Hit | - | 130% | 20 |
| Pulverise | R | Area / extra targets | AoE, Melee, Attack | Supports melee attack skills. | Supported Skills have 25→34% increased Area of Effect; Supported Skills deal 35→49% more Melee Area Damage | Supported Skills have 15% less Attack Speed | 130% | 20 |
| Pyre | R | On-hit / on-kill effect | Exceptional, Melee, Attack, Fire, AoE, Trigger | Supports melee attack skills. Cannot support triggered attacks, attacks used by things other than you, or skills which create minions. | Supported Skills have 50% chance to Trigger Call the Pyre on Melee Hit against Ignited Enemies | - | 130% | 3 |
| Rage | R | Speed | Melee, Attack | Supports melee attack skills. Minions cannot gain rage. | Gain 3 Rage on Attack Hit; Supported Skills have 10→19% increased Attack Speed while you have at least 10 Rage | - | 130% | 20 |
| Returning Projectiles | G | Return | Projectile | Supports projectile skills. | Projectiles from Supported Skills Return to you; Projectiles from Supported Skills Pierce all Targets while Returning | Projectiles from Supported Skills deal 70→66% less Damage with Hits and Ailments while Returning | 150% | 20 |
| Rupture | G | DoT / ailment / duration | Attack, Physical, Critical | Supports attack skills. | Critical Strikes with Supported Skills that inflict Bleeding also inflict Rupture; Targets take 20→29% more Damage from Bleeding per Rupture on them from Supported Skills | Bleeding expires 25% more quickly per Rupture from Supported Skills on targets | 140% | 20 |
| Ruthless | R | Ramp / conditional damage | Slam, Melee, Attack, Strike | Supports melee strike or slam skills. Every third time you use a supported attack, that use of the skill will be more powerful. | Every third Attack with Supported Melee Attacks deals a Ruthless Blow; Ruthless Blows with Supported Skills deal 70→98% more Melee Damage; Ruthless Blows with Supported Skills deal 70→98% more Damage with Ailments caused by Melee Hits; Ruthless Blows with Supported Skills have a base Stun Duration of 0.8 seconds | - | 120% | 20 |
| Sacred Wisps | B | On-hit / on-kill effect | Attack, Trigger, Duration, Spell | Supports attack skills that can be used with Wands. Cannot support Vaal skills, minion skills, movement skills, or skills used by totems, traps, or mines. | Supported Skills will Trigger Summon Sacred Wisps on Hit | Supported Skills deal 60→51% less Damage when used by Sacred Wisps; Supported Skills can only be used with Wands | 140% | 20 |
| Sacrifice | B | Flat more damage / added / conversion | Chaos, Spell | Supports spell skills that hit enemies and have no reservation. Cannot support brand skills, orb skills, channelling skills, arcane skills, Vaal skills or skills used ... | (no stat text in wiki data) | Supported Spells Sacrifice 20% of your current Life when Cast to gain added Chaos Damage equal to 35→54% of Sacrificed Life | 100% | 20 |
| Sadism | G | DoT / ailment / duration | - | Supports any skill that hits enemies. | Damaging Ailments inflicted with Supported Skills deal damage 60→98% Faster | 70% less Duration of Ailments inflicted with Supported Skills | 130% | 20 |
| Scornful Herald | B | Crit | Exceptional, Critical, Herald | Supports Herald skills causing them to have higher critical strike chance but no buff effect. | Supported Skills have +8→12% to Critical Strike Chance | Supported Herald Skills have no Buff Effect | 130% | 3 |
| Second Wind | G | Repeat | - | Supports skills with cooldowns. Cannot support triggered skills. | Supported Non-Instant Skills have +1 Cooldown Use | Supported Skills have 24→5% reduced Cooldown Recovery Rate | 200% | 20 |
| Shockwave | R | On-hit / on-kill effect | Melee, Attack, AoE | Supports melee attack skills. Cannot support triggered attacks, attacks used by things other than you, or skills which create minions. | Supported Skills will Trigger Shockwave on Melee Hit | Supported Skills can only be used with Maces, Sceptres or Staves | 140% | 20 |
| Slower Projectiles | G | Speed | Projectile | Supports projectile skills. | Supported Skills deal 10→19% more Projectile Damage | Supported Skills have 20→30% less Projectile Speed | 120% | 20 |
| Spell Cascade | B | Area / extra targets | AoE, Spell | Supports spell skills that apply an effect to an area around a targeted location. Cannot support Vaal skills or skills used by totems, traps, or mines. Cannot modify t... | Supported Area of Effect Skills also affect areas in front of and behind the targeted area | Supported Skills have 25→16% less Area of Effect; Supported Skills deal 40→31% less Damage | 130% | 20 |
| Spell Echo | B | Repeat | Spell | Supports spell skills, making them repeat when cast. Cannot support Vaal skills, totem skills, channelling skills, triggered skills, instant skills, retaliation skills... | Supported Skills Repeat an additional time; Supported Skills have 40→54% more Cast Speed | - | 140% | 20 |
| Spell Totem | R | Delivery (totem/trap/mine) | Spell, Totem | Supports spell skills that are not triggered. Instead of casting that spell, you will summon a totem that casts the spell for you. | Supported Skills will summon a Totem which uses that Skill; Totem lasts 8 seconds | Supported Skills deal 55→50% less Damage; Supported Skills have 40% less Cast Speed | 200% | 20 |
| Spellblade | B | Flat more damage / added / conversion | Spell | Supports spells that hit enemies. Cannot modify the skills of minions. | Supported Skills have Added Spell Damage equal to 40→135% of; Damage of Equipped One Handed Melee Weapons; If two Weapons are Equipped, each contributes 60% as much Added Damage | - | 130% | 20 |
| Stun | R | Utility | - | Supports any skill that hits enemies, making it easier to stun enemies with those skills. | Supported Skills have 30→49% reduced Enemy Stun Threshold | - | 100% | 20 |
| Summon Phantasm | B | On-hit / on-kill effect | Minion | Supports skills that can hit enemies, or create minions. When those skills or minions kill enemies, or hit rare or unique enemies they will have a chance to summon a P... | 50→69% chance to Summon a Phantasm when Supported Skills, or Non-Phantasm Minions from Supported Skills, deal a Killing Blow; Maximum 5→10 Summoned Phantasm; 20% chance to Summon a Phantasm when Supported Skills, or Non-Phantasm Minions from Supported Skills, Hit a Rare or Unique Enemy; Phantasms last 15 seconds | - | 120% | 20 |
| Swift Affliction | G | DoT / ailment / duration | Duration | Supports any skill that has a duration, or can hit enemies to inflict ailments on them. | Supported Skills deal 25→39% more Damage over Time | 25% less Duration of Supported Skills and Damaging Ailments they inflict | 140% | 20 |
| Swift Assembly | G | Delivery (totem/trap/mine) | Trap, Mine | Supports skills which throw Traps or Mines. | Supported Skills have 9→18% chance to throw up to 1 additional Trap or Mine; Supported Skills have 6→12% chance to throw up to 2 additional Traps or Mines; Supported Skills have 3→6% chance to throw up to 3 additional Traps or Mines; Supported Skills throw Traps randomly around targeted location | - | 110% | 20 |
| Swiftbrand | B | Speed | Brand | Supports skills which create brands. | Supported Skills have 30→44% more Activation frequency | Supported Skills have 65% less Attached Duration; Supported Skills have 65% less Detached Duration | 130% | 20 |
| Transfusion | R | Utility | Exceptional, Spell, Minion | Supports spells. Does not support instant or blessing spells. | A Minion within 6 metres gains a Power, Frenzy or Endurance Charge for every 400 Life you spend on Upfront Costs with Supported Spells | Supported Skills Cost Life instead of Mana | 150→190% | 3 |
| Trap | G | Delivery (totem/trap/mine) | Trap | Supports spells, or attacks that use bows or wands. Instead of using that skill, you will throw a trap that will use the skill for you when an enemy walks near it. Tra... | Trap lasts 4 seconds; Supported Skills have 0→19% increased Trap Throwing Speed | Supported Attack Skills cannot be used with Melee Weapons; Supported Skills deal 20→6% less Trap Damage | 120% | 20 |
| Trap and Mine Damage | G | Delivery (totem/trap/mine) | Trap, Mine | Supports skills which throw Traps or Mines. | Supported Skills deal 30→49% more Trap and Mine Damage | Supported Skills have 10% less Mine Throwing Speed; Supported Skills have 10% less Trap Throwing Speed | 130% | 20 |
| Trauma | R | Ramp / conditional damage | Physical, Melee, Attack, Strike, Duration | Supports melee strike skills that do not inherently apply Trauma. Cannot support triggered skills, Vaal skills, or skills used by things other than you. Cannot modify ... | Supported Skills have 2→10 to 3→17 Added Attack Physical Damage per Trauma; Supported Skills have 5% increased Stun Duration per Trauma; Gain 1 Trauma the first time a Supported Attack Hits an Enemy; Trauma lasts 5.0→6.9 seconds | Take 13→146 Physical Damage per Trauma when you gain Trauma from Supported Skills; Supported Skills can only be used with Axes, Maces, Sceptres or Staves | 140% | 20 |
| Trinity | B | Ramp / conditional damage | - | Supports skills that hit enemies, causing them to gain bonuses while you have resonance of all three elements, and to grant resonance of elements other than the highes... | Hits with Supported Skills for which the highest Damage Type is Elemental cause you to gain 25 Resonance of other Elements per second for 2 seconds; Lose 5 Resonance per second of each Element you are not gaining; Supported Skills deal 3% more Elemental Damage per 5 of lowest Resonance; Supported Skills penetrate 7→16% Elemental Resistances while each Resonance is at least 25 | - | 140% | 20 |
| Unbound Ailments | B | DoT / ailment / duration | - | Supports any skill that hits enemies or inflicts ailments | 35→54% increased Duration of Ailments inflicted with Supported Skills; Supported Skills have 35→54% increased Effect of non-Damaging Ailments on Enemies; Supported Skills deal 10→19% more Damage with Ailments | - | 120% | 20 |
| Unholy Trinity | G | Ramp / conditional damage | Exceptional, Physical, Chaos, Lightning | Supports skills that hit enemies, causing them to gain bonuses while you have unholy resonance of lightning, physical and chaos, and to grant unholy resonance of damag... | Hits with Supported Skills for which the highest Damage Type is Lightning, Physical or Chaos cause you to gain 25 Unholy Resonance of the other types per second for 2 seconds; Lose 5 Unholy Resonance per second of each type you are not gaining; Supported Skills deal 6→7% more Damage per 10 of lowest Unholy Resonance; Supported Skills have 50→90% chance to ignore Enemy Lightning and Chaos Resistance while each Unholy Resonance is at least 25; Supported Skills have 50→90% chance to ignore Enemy Physical Damage Reduction while each Unholy Resonance is at least 25 | - | 140% | 3 |
| Unleash | B | Repeat | Spell | Supports spell skills, making their effect reoccur when cast. Cannot support skills with cooldowns, triggered skills, Brand skills, Vaal skills, channelling skills, sk... | Supported Spells gain a Seal every 0.90→0.71 seconds, to a maximum of 3 Seals; Supported Spells are Unsealed when cast, and their effects Reoccur for each Seal lost | Supported Skills deal 45→26% less Damage when Reoccurring | 140% | 20 |
| Urgent Orders | R | Speed | Warcry | Supports warcry skills. | Supported Skills have 50→69% increased Warcry Speed | - | 200% | 20 |
| Vaal Sacrifice | B | Repeat | Exceptional, Spell, Vaal | Supports Vaal spell skills, making them repeat when cast at the cost of your life and energy shield. Cannot support totem skills, channelling skills, triggered skills,... | Supported Skills Repeat an additional time; Supported Skills have 40→60% more Cast Speed | Supported Skills Sacrifice all but 20% of your maximum Life and Energy Shield on Use | 100% | 3 |
| Vaal Temptation | R | Utility | Exceptional, Vaal | Supports Vaal skills. | Supported Vaal skills do not apply Soul Gain Prevention | Using Supported Vaal Skills inflicts Vaal Temptation on you dealing 1500→1300 Physical Damage per Second, instead of applying Soul Gain Prevention | 100% | 3 |
| Vicious Projectiles | G | DoT / ailment / duration | Projectile, Attack, Physical, Chaos | Supports projectile attack skills. | Supported Skills deal 30→49% more Chaos Damage over Time; Supported Skills deal 30→49% more Physical Damage over Time; Supported Skills deal 30→49% more Physical Projectile Attack Damage | Supported Skills have 10% less Projectile Attack Speed | 130% | 20 |
| Vile Toxins | G | DoT / ailment / duration | - | Supports any skill that hits enemies. | Supported Skills deal 5% more Damage with Hits for each Poison on the Enemy, up to 5→8; Supported Skills deal 10→19% more Damage with Poison | - | 130% | 20 |
| Void Manipulation | G | Flat more damage / added / conversion | Chaos | Supports any skill that deals damage. | Supported Skills deal 20→34% more Chaos Damage | Supported Skills deal no Elemental Damage | 130% | 20 |
| Void Shockwave | R | On-hit / on-kill effect | Exceptional, Melee, Attack, AoE | Supports melee attack skills. Cannot support triggered attacks, attacks used by things other than you, or skills which create minions. | Supported Skills will Trigger Shockwave on Melee Hit | Supported Skills can only be used with Axes, Maces, Sceptres or Staves | 150% | 3 |
| Voidstorm | G | On-hit / on-kill effect | Exceptional, Attack, AoE, Duration, Bow | Supports ranged attack skills that fire projectiles upwards. Cannot support triggered attacks, attacks used by things other than you, or skills which create minions. | Supported Skills Trigger Voidstorm when impacting the ground | Voidstorms cannot be Triggered within 3 metres of you | 140% | 3 |
| Volatility | R | Ramp / conditional damage | Attack | Supports attack skills. | Supported Skills deal 30→58% more Maximum Attack Damage | Supported Skills deal 50→69% less Minimum Attack Damage | 130% | 20 |
| Volley | G | More projectiles | Projectile | Supports skills that fire projectiles from the user. Does not affect projectiles fired from other locations as secondary effects. Does not support skills that fire pro... | Supported Skills fire 2 additional Projectiles; Supported Skills also fire Projectiles from up to 2 points on each side of you | Supported Skills deal 12→3% less Projectile Damage | 130% | 20 |
| Windburst | G | On-hit / on-kill effect | Attack, Projectile, Trigger, AoE, Duration, Bow | Supports Attack Skills, causing them to trigger Windburst on hit after you've travelled a certain distance. Cannot support triggered skills or skills used by things ot... | (no stat text in wiki data) | Supported Attacks Trigger Windburst on Hit, no more than once every 10 metres moved | 120% | 20 |
| Withering Touch | G | DoT / ailment / duration | Chaos, Physical, Attack, Duration | Supports attack skills. | Supported Skills have 25% chance to inflict Withered on Hit; Withered lasts 2 seconds; Supported Skills gain 10→29% of Physical Damage as Extra Chaos Damage | - | 130% | 20 |

### Note: Awakened versions (legacy)

Awakened support gems were the endgame versions from 3.9 to 3.27. They had 5 levels. Most were removed from drops in 3.28.0 and replaced by "Greater" and "Exceptional" gems. They still exist in permanent leagues. Only Awakened Empower, Enhance and Enlighten are still live (they are in the main table). Pattern: an Awakened gem is the base gem at roughly level 23 to 25 strength, plus one small extra line (for example +1 gem level, or one more chain).

| Awakened gem (legacy, removed 3.28.0) | Stats (L1→L5) |
|---|---|
| Awakened Added Chaos Damage | +0→1 to Level of Supported Skill Gems; Supported Skills have 167→189 to 251→284 added Chaos Damage |
| Awakened Added Cold Damage | +0→1 to Level of Supported Cold Skill Gems; Supported Skills have 165→188 to 248→282 added Cold Damage |
| Awakened Added Fire Damage | Supported Skills gain 40→44% of Physical Damage as Extra Fire Damage; +0→1 to Level of Supported Physical Skill Gems |
| Awakened Added Lightning Damage | +0→1 to Level of Supported Lightning Skill Gems; Supported Skills have 21→24 to 391→449 added Lightning Damage |
| Awakened Ancestral Call | Supported Strike Skills target 3 additional nearby Enemies; Supported Skills deal 1→5% more Damage |
| Awakened Arrow Nova | Supported Skills deal 15→11% less Projectile Damage; Supported Skills fire a Payload Arrow into the air; Projectiles from the Supported Skill Fire from where the Payload Arrow lands; Supported Skills Fire Projectiles in a circle; Supported Skills fire 5 additional Projectiles; Supported Skills can only be used with Bows |
| Awakened Blasphemy | Supported Curse Skills apply their Curses as Auras; Supported Curse Skills also count as Aura Skills; Using Supported Skills is Instant; 25% less Effect of Supported Curses; 80→88% increased Area of Effect of Supported Curse Skills; +0→1 to Level of Supported Curse Skill Gems |
| Awakened Brutality | Supported Skills deal 40→44% more Physical Damage; Supported Skills deal no Chaos Damage; Supported Skills have 0→10% chance to Crush Enemies for 4 seconds on Hit; Supported Skills deal no Elemental Damage |
| Awakened Burning Damage | +0→1 to Level of Supported Fire Skill Gems; Supported Skills deal 35→39% more Burning Damage |
| Awakened Cast On Critical Strike | Supported Attacks will Trigger a Supported Spell when you Crit an Enemy |
| Awakened Cast While Channelling | Trigger a Supported Spell every 0.34→0.30 seconds while Channelling Supported Skills; Ignore Stuns while Using Supported Skills |
| Awakened Chain | Supported Skills Chain +3 times; Supported Skills deal 10→6% less Damage with Hits |
| Awakened Cold Penetration | Supported Skills Penetrate 35→39% Cold Resistance; Supported Skills have 0→10% chance to inflict Cold Exposure on Hit |
| Awakened Controlled Destruction | Supported Skills have 80% less Critical Strike Chance; Supported Skills deal 40→44% more Spell Damage; Supported Skills have 0→10% chance to Unnerve Enemies for 4 seconds on Hit |
| Awakened Deadly Ailments | Supported Skills deal 45→54% more Damage with Ailments; Supported Skills deal 80% less Damage with Hits |
| Awakened Elemental Damage with Attacks | Supported Attack Skills deal 35→39% more Elemental Damage; Elemental Damage from Supported Skills cannot be Reflected |
| Awakened Elemental Focus | Supported Skills deal 35→39% more Elemental Damage; Supported Skills cannot inflict Elemental Ailments; +0→1 to Level of Supported Elemental Skill Gems |
| Awakened Fire Penetration | Supported Skills Penetrate 35→39% Fire Resistance; Supported Skills have 0→10% chance to inflict Fire Exposure on Hit |
| Awakened Fork | Projectiles from Supported Skills Fork; Projectiles from Supported Skills can Fork an additional Time; Supported Skills deal 10→14% more Projectile Damage |
| Awakened Generosity | +0→1 to Level of Supported Aura Skill Gems; Supported Auras do not affect you; Non-Curse Auras from Supported Skills have 40→44% increased Effect |
| Awakened Greater Multiple Projectiles | Supported Skills deal 25→21% less Projectile Damage; Supported Skills fire 5 additional Projectiles |
| Awakened Hextouch | Supported Skills apply supported Curses on Hit |
| Awakened Increased Area of Effect | Supported Skills have 50→54% increased Area of Effect; Supported Skills deal 10→14% more Area Damage |
| Awakened Lightning Penetration | Supported Skills Penetrate 35→39% Lightning Resistance; Supported Skills have 0→10% chance to inflict Lightning Exposure on Hit |
| Awakened Melee Physical Damage | Supported Skills deal 50→54% more Melee Physical Damage; Supported Skills deal 50→54% more Damage with Bleeding and Poison caused by Melee Hits; Supported Skills have 0→10% chance to Intimidate Enemies for 4 seconds on Hit; Supported Skills have 10% less Attack Speed |
| Awakened Melee Splash | Supported Skills deal Splash Damage to surrounding targets; Supported Skills deal 39→37% less Splash Damage to surrounding targets; Supported Skills have 60→72% more Melee Splash Area of Effect; +0→1 to Level of Supported Strike Skill Gems |
| Awakened Minion Damage | Minions from Supported Skills deal 40→44% more Damage; Minions from Supported Skills have 25% less Maximum Life; +0→1 to Level of Supported Minion Skill Gems |
| Awakened Multistrike | Supported Skills Repeat 3 additional times; Supported Skills have 45→47% more Melee Attack Speed; Supported Skills deal 20% less Attack Damage; First Repeat of Supported Skills deals 22% more Damage; Second Repeat of Supported Skills deals 44% more Damage; Third Repeat of Supported Skills deals 66% more Damage |
| Awakened Spell Cascade | Supported Skills have 30→26% less Area of Effect; Supported Skills deal 30→28% less Damage; Supported Area of Effect Skills also affect areas in front of, behind, and on each side of the targeted area |
| Awakened Spell Echo | Supported Skills Repeat an additional time; Supported Skills have 55→59% more Cast Speed; Final Repeat of Supported Skills has 20% chance to deal Double Damage |
| Awakened Swift Affliction | Supported Skills deal 40→49% more Damage over Time; 25% less Duration of Supported Skills and Damaging Ailments they inflict |
| Awakened Unbound Ailments | 55→69% increased Duration of Ailments inflicted with Supported Skills; Supported Skills have 55→69% increased Effect of non-Damaging Ailments on Enemies; Supported Skills deal 20→22% more Damage with Ailments |
| Awakened Unleash | Supported Spells gain a Seal every 0.70→0.66 seconds, to a maximum of 3→4 Seals; Supported Spells are Unsealed when cast, and their effects Reoccur for each Seal lost; Supported Skills deal 35→33% less Damage when Reoccurring |
| Awakened Vicious Projectiles | Supported Skills deal 50→59% more Chaos Damage over Time; Supported Skills deal 50→59% more Physical Damage over Time; Supported Skills deal 50→59% more Physical Projectile Attack Damage; Supported Skills have 10% less Projectile Attack Speed |
| Awakened Void Manipulation | Supported Skills deal 35→39% more Chaos Damage; Supported Skills deal no Elemental Damage; +0→1 to Level of Supported Chaos Skill Gems |

## 2. Behaviour families and their trade-off patterns

Sizes below are PoE1 3.30 numbers from the table. "Total output" is my arithmetic from those numbers.

### 2.1 More projectiles

| Gem | Extra projectiles | Less projectile damage L1→L20 | Cost × | Total output if every projectile hits a different enemy |
|---|---|---|---|---|
| Multiple Projectiles (old "Lesser", LMP) | +2 (3 total) | 15% → 6% | 130% | 2.55× → 2.82× |
| Greater Multiple Projectiles (GMP) | +4 (5 total) | 35% → 26% | 150% | 3.25× → 3.70× |
| Volley (parallel, fired from points beside you) | +2 | 12% → 3% | 130% | 2.64× → 2.91× |
| Greater Volley | +4 | 30% → 21% | 150% | 3.50× → 3.95× |
| Arrow Nova (payload lands, arrows fire in a circle) | +4 | 30% → 16% | 150% | bows only |
| Barrage (fires one after another at the same target) | +4 | 50% → 44% less (all damage) | 200% | 2.5× → 2.8× per sequence, but +10% attack time per projectile, so about 1.67× → 1.87× DPS |
| Pinpoint (spells) | +3, minus 1 per Intensity stack | 19% → 10% | 130% | +20% more hit damage per stack, max 3 stacks, stacks drop when you move |
| Gluttony (exceptional) | +5→7 in a circle for 4 s after every 10 casts | none | 140% | burst window only |

Pattern:
- The penalty is small per projectile. The gem is a big gain in clear speed and a loss against one target.
- This works because PoE **blocks shotgunning**: projectiles fired at the same moment cannot hit the same enemy more than once. So +4 projectiles gives area cover, not ×5 single-target damage.
- Sequential fire (Barrage) is the exception. All shots can hit one enemy. So it pays the largest penalty (about 50% less) and the largest cost (200%).
- Lesser and Greater versions cannot both apply to one skill (since 3.28.0). Before that, stacking them was a standard build.

### 2.2 Pierce

- Pierce Support: pierce 2 → 4 extra targets, **and** 0% → 19% more projectile damage. Cost 120%. No damage penalty.
- Pattern: pierce is the cheapest projectile behaviour. Its hidden cost is that a piercing projectile cannot fork or chain on that hit (order rules, section 4).

### 2.3 Chain

- Chain Support: +2 chains, 30% → 11% less damage with hits, cost 140%. Chain range is about 6 m.
- Greater Chain (exceptional): +1 chain, 50% more chains, 0 → 30% increased chain range, cost 150%, no damage penalty.
- Total if all chains land: 3 hits × 0.70 = 2.1× at L1, 3 × 0.89 = 2.67× at L20.
- History: chain launched with 3 chains at 40% less. One patch later it was cut to 2 chains at 50% less. It stayed at 50% → 31% less for years, then was eased to 30% → 11%.

### 2.4 Fork

- Fork Support: projectile forks into two on the first enemy hit that it does not pierce. 10% less → 9% more projectile damage. Cost 130%. The two forks leave at 60 degrees from the path.
- Greater Fork (exceptional): forks twice, 30 → 50% chance of one extra projectile per fork, cost 140%.
- Pattern: almost no penalty now. It used to be 30% → 11% less.

### 2.5 Split and return

- Split: on first hit, the projectile splits into N auto-aimed projectiles within about 6 m. No support gem grants split in PoE1. It comes from a mark skill and items. A projectile can split only once.
- Returning Projectiles Support: projectiles fly back to you, pierce everything on the way back, and deal **70% → 66% less** damage while returning. Cost 150%.
- Pattern: a second pass over the same enemies is worth about one third of a hit. Return is the one behaviour allowed to hit an enemy that was already hit.

### 2.6 Area up, area down for damage, extra melee targets

| Gem | Upside L1→L20 | Drawback | Cost × |
|---|---|---|---|
| Increased Area of Effect | 30% → 49% increased area | none | 130% |
| Concentrated Effect | 25% → 39% more area damage | 30% less area | 140% |
| Pulverise (melee) | 25% → 34% increased area, 35% → 49% more melee area damage | 15% less attack speed | 130% |
| Intensify (spells, ramps while standing) | 30% → 49% increased area, 12% → 16% more area damage per stack, max 3 | 15% less area per stack, stacks drop while moving | 130% |
| Spell Cascade | effect repeats in front of and behind the target point | 25% → 16% less area, 40% → 31% less damage | 130% |
| Greater Spell Cascade (exceptional) | also repeats on both sides | 30% → 24% less area, 30% → 24% less damage | 140% |
| Melee Splash (strikes) | each enemy hit splashes around it, 0 → 57% more splash area | splash deals 40% less; main hit is not reduced | 130% |
| Ancestral Call (strikes) | strike 2 extra nearby enemies | 19% → 0% less damage | 130% |
| Fist of War (slams) | one boosted slam every 2.5 → 1.8 s: 70% → 98% more damage, 40% → 59% increased area | boost is on a timer, not on repeats | 140% |

Notes:
- "Area" in PoE means ground covered, not radius. 30% increased area = about 14% more radius. 49% = about 22% more radius. 30% less area = about 16% less radius.
- Pattern: more area is free apart from cost. More damage in a smaller area is the paid trade. A 30% to 40% "more" multiplier costs a 30% area cut.
- Melee Splash base radius is 14 units = 1.4 m. Splash hits do not splash again.

### 2.7 Explode on hit, explode on kill, spread on death

| Gem | What happens | Limits |
|---|---|---|
| Annihilation (exceptional) | killing blows give 25% → 35% chance for the enemy to explode for one tenth of its maximum life | cost 120% |
| Shockwave / Void Shockwave | melee hit triggers a shockwave | weapon type limits, triggered skill has its own cooldown (**unverified** number) |
| Prismatic Burst | attack hit triggers an elemental burst | triggered skill cooldown **unverified** |
| Kinetic Instability | wand kill triggers Kinetic Flux | on kill only |
| Windburst | hit triggers a burst, no more than once per 10 m moved | movement gate |
| Ignite Proliferation | ignites spread to enemies within 1.4 → 2 m, 15% → 24% more ignite damage | cost 130% |
| Elemental Proliferation | elemental ailments spread within 1.2 → 1.5 m | cost 110% |
| Hex Bloom | curses jump to all enemies within 3 m when the cursed enemy dies | cost 140% |
| Devour | kills eat the corpse and restore 24 → 366 life and 10 → 40 mana | cost 120% |
| Summon Phantasm | 50% → 69% chance on kill to summon a helper, max 5 → 10, 15 s | cost 120% |

Pattern:
- On-kill explosions scale with the **enemy's** life, not the player's damage. This keeps chain reactions strong against swarms and weak against bosses.
- On-hit triggers always carry an internal cooldown or a gate (per 10 m moved, weapon type). They never fire once per pellet without limit.

### 2.8 Repeat, multistrike, echo, unleash

| Gem | Upside L1→L20 | Drawback | Cost × |
|---|---|---|---|
| Multistrike (melee) | repeats 2 more times, 35% → 44% more attack speed, repeats deal +22% and +44% | 30% → 20% less attack damage; you are locked into all three swings | 150% |
| Greater Multistrike (exceptional) | repeats 3 more times, 40% → 50% more speed | 20% less | 160% |
| Spell Echo | repeats once, 40% → 54% more cast speed | locked into both casts (damage penalty removed in 3.26) | 140% |
| Greater Spell Echo (exceptional) | repeats twice, 56% → 62% more speed, +20 → 24% area and +10 → 14% damage per repeat | lock-in | 160% |
| Unleash | stores a seal every 0.9 → 0.71 s, max 3; next cast fires once per seal | extra copies deal 45% → 26% less | 140% |
| Mirage Archer | a copy keeps firing the skill for 4 s | copy has 60% less attack speed and deals 40% → 31% less | 130% |
| Second Wind | +1 cooldown use | 24% → 5% reduced cooldown recovery | 200% |

My arithmetic: Multistrike at L20 is about 1.40× DPS (0.8 × average repeat bonus 1.22 × 1.44 speed). At L1 it is about 1.15×. Unleash fully charged at L20 is 1 + 3 × 0.74 = 3.2 casts in one, but takes 2.1 s to charge.

Pattern: repeats are sold as **speed with a commitment**. The real drawback is animation lock, which is a mobility cost, not a number.

### 2.9 Speed against damage

| Gem | Effect L1→L20 | Cost × |
|---|---|---|
| Faster Attacks | 20% → 44% increased attack speed | 110% |
| Faster Casting | 20% → 39% increased cast speed | 110% |
| Faster Projectiles | 50% → 69% increased projectile speed, 20% → 29% increased projectile damage | 120% |
| Slower Projectiles | 20% → 30% **less** projectile speed, 10% → 19% **more** projectile damage | 120% |
| Melee Physical Damage | 30% → 49% more melee physical damage, 10% less attack speed | 130% |
| Vicious Projectiles | 30% → 49% more physical projectile attack damage, 10% less projectile attack speed | 130% |
| Pulverise | see 2.6, 15% less attack speed | 130% |

Pattern: speed supports use "increased" (additive, so they get weaker as the player stacks speed elsewhere) and are cheap. Pure damage supports use "more" and often take 10% to 15% less speed.

### 2.10 Close range and far range

- Point Blank Support: up to 30% more projectile attack damage at the start of travel, less as it travels. Plus 0 → 38% increased projectile damage. Cost 110%.
- Point Blank curve (keystone page): 30% more up to 1 m, falls to no change at 3.5 m, falls to 30% less at 12 m and beyond.
- Far Shot (item and ascendancy modifier, no support gem in PoE1): 20% less up to 1 m, rising to 60% more at 7 m.
- Close Combat Support (melee, axes and swords): up to 25% → 39% more melee damage by proximity. Cost 140%.
- The curve uses total distance flown, so a returning or bouncing projectile counts as "far".

### 2.11 Ramping and conditional gems

| Gem | Ramp | Reset or condition |
|---|---|---|
| Momentum | 15% → 20% increased attack speed per stack; at 3 → 5 stacks you cash out for a move-speed burst | lose all stacks if you move |
| Intensify | see 2.6 | lose a stack every 0.5 s while moving |
| Pinpoint | see 2.1 | lose a stack every 0.5 s while moving |
| Rage | 3 rage per hit, 10% → 19% increased attack speed at 10+ rage | must keep hitting to hold 10 rage |
| Infused Channelling | 20% → 29% more damage, 12% less damage taken while channelling | channelled skills only |
| Focused Channelling | 9% → 24% more damage per second channelled, max 60% | 20% more cost per second, max 100% |
| Ruthless | every third attack: 70% → 98% more melee damage | fixed rhythm |
| Cruelty | 15% → 24% more hit damage, hits grant the Cruelty buff | 4 s buff |
| Controlled Blaze | 10% → 14% more ignite damage per recent ignite | 3% less hit damage per recent ignite, up to 69% → 78% |
| Trinity | 3% more elemental damage per 5 of lowest resonance (max 50) | must alternate elements |
| Damage on Full Life | 20% → 34% more attack damage | only on full life |
| Invention (exceptional, traps/mines) | 14% → 20% more damage and area per second placed, up to 100% | waiting time |

Pattern: a ramp gem pays more than a flat gem (up to roughly 50% to 100% more at full stacks, against 25% to 40% flat), and the condition is nearly always **stand still** or **keep a rhythm**.

### 2.12 Damage over time and ailments

- Typical size: 20% → 49% more damage of one kind (Burning Damage 20 → 34, Swift Affliction 25 → 39, Deadly Ailments 30 → 44, Vicious Projectiles 30 → 49).
- Typical drawbacks: Deadly Ailments deals **80% less hit damage**. Swift Affliction has 25% less duration. Sadism makes ailments deal damage 60% → 98% faster with 70% less duration. Less Duration gives 10% → 19% more damage for 40% → 49% less duration.
- "Chance to" gems set a fixed chance (bleed 25%, poison 40%, impale 60%, ignite 25% on Combustion) and add a small bonus.
- Pattern: the gem moves damage from the hit to the after-effect, or from long to short.

### 2.13 Elemental, added damage, conversion, penetration

- Added damage: flat numbers that grow with level (for example 4–6 → 152–228 added cold), cost 120%. No drawback.
- "Gain X% of physical as extra element": 25% → 39% (Added Fire), 10% → 29% plus 50% conversion (Physical to Lightning, Cold to Fire).
- Penetration: 20% → 34% of one resistance, or 14% → 28% of all three, cost 130%.
- "Pure type" gems: Brutality 25% → 39% more physical but **no elemental or chaos damage**. Elemental Focus 20% → 34% more elemental but **cannot inflict elemental ailments**. Void Manipulation 20% → 34% more chaos, no elemental. Controlled Destruction 25% → 39% more spell damage, **80% less crit chance**.
- Pattern: a 25% → 39% "more" multiplier is the standard price for giving up one whole mechanic.

### 2.14 Crit

- Increased Critical Strikes: 60% → 117% increased crit chance, +2% base crit, cost 120%.
- Increased Critical Damage: +100% → +138% crit multiplier, cost 130%.
- No drawback other than cost. They only pay off on a weapon already built for crit.

### 2.15 Trigger gems

| Gem | Trigger | Brakes |
|---|---|---|
| Cast On Critical Strike | attack crit casts a linked spell | cooldown (150 ms per 3.5.0 note), one spell per event, cost 120%; damage line **unverified** |
| Cast when Damage Taken | after taking 528 → 3272 damage | 65% → 27% less damage, 0.25 s cooldown, level cap on the linked gem, cost 250% |
| Cast on Death | when you die | 0 → 152% more damage while dead, cost 0% |
| Cast on Melee Kill | melee kill | cost 120% |
| Cast when Stunned | 50% → 69% chance when stunned | 0.1 s cooldown |
| Cast while Channelling | every 0.40 → 0.32 s while channelling | cost 120% |
| Hextouch | applies a linked curse on hit | cost 130% |
| Mark On Hit | applies a mark when you hit a rare or unique | 30% → 21% reduced mark effect, 4 s cooldown, cost 200% |
| Manaforged Arrows | fires when you have spent 300% of its cost on other bow attacks | 40% → 31% less damage, 0.5 s cooldown, cost 200% |
| Cast on Ward Break (exceptional) | when ward breaks | 30% → 22% less spell damage, 1 s cooldown, cost 200% |

Pattern: every trigger has a cooldown or a meter, and a skill can never have two triggers (a second trigger disables it).

### 2.16 Delivery: totems, traps, mines, minions

| Gem | Trade | Cost × |
|---|---|---|
| Spell Totem | a totem casts for you; 55% → 50% less damage, 40% less cast speed | 200% |
| Ballista Totem | +2 max totems; 36% → 30% less damage, 50% less attack speed | 120% |
| Multiple Totems | place two at once, +2 max; 40% → 21% less damage | 140% |
| Trap | 20% → 6% less trap damage | 120% |
| Multiple Traps / Cluster Traps | +2 traps per throw; 58% → 52% / 61% → 55% less damage | 140% |
| Blastchain Mine / High-Impact Mine | 60% → 55% less damage; cost is reserved while the mine is out | 65% |
| Minefield | +4 mines per throw; 55% → 46% less throwing speed | 140% |
| Minion Damage | 25% → 39% more minion damage; 25% less minion life | 140% |

Pattern: handing the attack to a proxy keeps the player safe and mobile, so it carries the **largest** flat penalties in the game (50% to 60% less).

### 2.17 Utility

- Knockback: 25% → 44% chance, +50% distance, cost 100%.
- Stun: 30% → 49% reduced enemy stun threshold, cost 100%.
- Blind: 10% chance, cost 110%.
- Culling Strike: kills enemies at 10% life or lower, plus 0 → 38% increased damage, cost 110%. Cull the Weak (exceptional): kills normal and magic enemies at 30% → 34% life.
- Life Leech: 2% → 3.9% of damage, cost 110%. Life Gain on Hit: 6 → 44 life per enemy hit, cost 130%. Mana Leech: 2% → 3.9%, cost 100%.
- Inspiration: 25% → 34% **less** mana cost plus a crit and elemental ramp, cost 120%.
- Lifetap: skill costs life instead of mana, 10% → 19% more damage for 4 s after spending enough life, cost 300%.
- Pattern: utility supports cost 100% to 110%. Their price is the slot.

### 2.18 Summary of typical sizes (PoE1 3.30)

| Family | Typical "more" at L1 → L20 | Typical "less" at L1 → L20 | Typical cost × |
|---|---|---|---|
| More projectiles | +2 or +4 projectiles | 15% → 6% (+2), 35% → 26% (+4) | 130% / 150% |
| Pierce | +2 → +4 targets, 0 → 19% more | none | 120% |
| Chain | +2 chains | 30% → 11% | 140% |
| Fork | 1 fork | 10% less → 9% more | 130% |
| Return | second pass | 70% → 66% less on the way back | 150% |
| Area up | 30% → 49% increased area | none | 130% |
| Area down for damage | 25% → 39% more | 30% less area | 140% |
| Repeat | 35% → 54% more speed | 30% → 20% less, or lock-in only | 140% to 150% |
| Flat damage | 20% → 39% more | lose one mechanic, or 10% less speed | 130% to 140% |
| Ramp | 50% to 100% at full stacks | reset on move or on a timer | 110% to 130% |
| Proxy (totem, trap, mine) | safety and extra copies | 50% → 60% less | 65% to 200% |
| Utility | an effect | none | 100% to 110% |

Count of cost multipliers across the 226 rows: 130% on 65 gems, 120% on 47, 140% on 43, 100% on 19, 110% on 13, 150% on 13, 200% on 9, 160% on 3.

## 3. How PoE decides what fits what

What the wiki states:
- Gem tags (Projectile, AoE, Melee, Attack, Spell, Chaining, Duration and so on) are **labels for grouping**. They drive effects such as "+1 to level of socketed Projectile gems".
- The wiki says outright that gem tags do **not** decide which supports can support a skill, and do not decide which modifiers apply. They usually overlap with the real rule, which is why players use them as a guide.
- The real rule is the support's own description ("Supports projectile skills", "Supports melee strike skills", "Cannot support triggered skills"). Each skill carries hidden skill types, and each support has a list of types it needs and types it refuses. Those lists are in the game data (visible on poedb). They were **not fetched** for this study.
- Tags belong to the gem item, not to each skill the gem grants. Example from the wiki: the Stormbind gem has the Arcane tag. It grants Stormbind (not arcane, Archmage can support it) and Rune Blast (arcane, Archmage cannot).
- A support that does not fit simply does nothing. It does not break the link.
- A support can also **add** a type. Example: Spell Totem makes the skill a totem skill, so totem supports now fit and Spell Echo ("cannot support totem skills") no longer does. (The "adds a type" mechanism is general PoE knowledge and was not fetched.)

Concrete cases where a support cannot support a skill (all from the gem descriptions in the table):

1. **Multistrike** on a channelled skill, a travel skill or a triggered attack. It only repeats melee attacks you use yourself and commit to. A channelled skill has no single "use" to repeat.
2. **Spell Echo** on a totem spell, an instant spell or a triggered spell. Repeating needs a cast animation by the player.
3. **Melee Splash** or **Ancestral Call** on a slam. They say "melee strike skills". A slam already hits an area, so it has the Slam type and not the Strike type.
4. **Volley** on projectiles that do not start at the player (secondary projectiles) or that fire in a spiral. The support moves the firing points beside the user, so it needs a user-origin, forward shot.
5. **Arrow Nova** on a skill that already fires arrows into the air, or on a channelled skill.
6. **Cast when Damage Taken** on a skill gem whose level requirement is higher than its own (38 → 70). This is a balance limit, not a type limit.
7. **Unleash** on a skill with a cooldown, a triggered skill or a channelled skill.
8. **Archmage** on an arcane skill, a brand, an orb, or anything used by a totem, trap or mine.
9. **Trap** and **Mine** supports on a channelled skill, or on an attack that needs a melee weapon.
10. Any second **trigger** support on a skill that already has a trigger. The skill is disabled.
11. **Added Fire Damage** on Clarity (the wiki's own example): the aura does not hit, so "supports any skill that hits enemies" fails.
12. **Greater Multiple Projectiles** on a pure melee strike: no projectile, so nothing to multiply. But it does work on a melee skill that also fires projectiles (Lightning Strike is named in the Multistrike patch notes).

Takeaway for a mod system: PoE does not use one tag per skill. It uses "what the skill does" flags (fires projectile, has area, is a strike, is channelled, is triggered) and each support lists flags it needs and flags it refuses.

## 4. How several supports stack

### 4.1 The maths (wiki "Stat" page)

- **Flat / added** values add together first.
- **Increased / reduced** values are summed into one number. 30% increased + 49% increased = 79% increased, a single ×1.79.
- **More / less** values each multiply on their own. 39% more and 26% less = ×1.39 × 0.74 = ×1.03.
- Order: local flat, local percent, global flat, global increased (summed), global more (multiplied).
- The wiki's tip: at equal values, "more" is far stronger than "increased".
- Almost every damage support is a "more" multiplier. That is why five supports at about 1.3 to 1.4 each give about 3.7× to 5.4×.
- Cost multipliers also multiply. Five supports at 130% = 1.3^5 = **3.7× mana cost**. With GMP (150%) and four 140% gems it is 5.8×. This cost wall is the main brake on a six-link.
- Two copies of the same support on one skill: only the higher level one applies.
- A "Greater" gem and its base gem on one skill: only the Greater applies (since 3.28.0). The same rule held for Awakened gems.
- Area: "increased area" is ground covered. Radius goes with the square root.

### 4.2 Order of projectile behaviours (documented)

From the wiki's Projectile page, citing a developer answer:

> Whenever a projectile collides, it tries each behaviour it still has, in this order: **Split, Pierce, Fork, Chain, Return**. Only one behaviour can happen per collision.

What that means:
- Pierce comes before fork and chain. A projectile with pierces left will pierce. It forks or chains only after its pierces are used up.
- Fork comes before chain. The two forked projectiles count as the same projectile going on, so each can then chain.
- Chain needs a valid target in range (about 6 m). With no target it does not happen and the next behaviour is tried.
- Return is last. Example from the wiki: a projectile with one chain and return will chain if a second enemy exists, but returns at once against a lone enemy.
- A projectile can split once and normally return once.
- Split and forked projectiles cannot hit an enemy the original already hit. Return is the exception: it allows one more hit on enemies already hit.
- Terrain cannot be pierced. So a projectile with pierce and "chain from terrain" pierces enemies and chains off walls.
- "Pierce all targets" skills never reach fork or chain unless an item turns the pierce off.
- Explosions: some projectiles explode on every collision, others only when the projectile is finally destroyed. The wiki says this differs per skill.

PoE2 uses the same order: Split, Pierce, Fork, Chain. It adds a separate "terrain chain" that can happen with no chains left.

### 4.3 The shotgun rule

- When several projectiles are created at the same moment, only one of them can collide with a given target. The rest pass through.
- Sequential projectiles (Barrage style) are not limited.
- The rule covers collisions only. Area damage from projectiles that explode can overlap.
- PoE2 states the same rule, with a few named exceptions.

## 5. Famous strong combinations and how they were reined in

All patch facts below are from the version history sections of the gem pages.

| Combination | Why it was strong | How it was reined in |
|---|---|---|
| Cast On Critical Strike + a fast multi-hit attack + several big spells | At launch (1.0.0) it had no cooldown. Every crit of every hit cast every linked spell for free. | 10 ms cooldown (1.0.5), chance cut by 20% (1.2.0), 50 ms (1.3.0), then 500 ms and **one spell per trigger event**, spells cast in socket order (2.4.0). Later 150 ms (3.5.0). Triggered skills started costing mana (3.15.0). "More spell damage" turned into "less" (3.17.0). |
| Cast when Damage Taken + defensive spells | Free automatic defence with no input. | 250 ms cooldown in a launch hotfix (1.0.0f), a level cap on the linked gem (1.0.1), one trigger gem per skill (1.2.2), 25% damage cut (1.3.1), 250% cost (3.15.0), 65% → 27% less damage (3.19.0). |
| LMP + GMP on one skill (also Volley + Greater Volley, Spell Echo + Greater Spell Echo) | Seven or more projectiles from two gems, each with its own modest penalty. | 3.28.0: the Greater gem overrides the base gem. Also GMP's cost went 200% → 165% → 160% → 150% over time as its damage penalty stayed. |
| Chain at launch | 3 chains at 40% less cleared whole screens. | Next patch: 2 chains at 50% less, cost 200%. Eased years later. |
| Multistrike | 75% → 94% **more** attack speed for 30% less damage. | 3.7.0: speed cut to 35% → 44%, bonus moved onto the later repeats. 3.15.0: damage penalty raised to 30% → 20%. |
| Spell Echo | 51% → 70% more cast speed. | 3.15.0: 40% → 54%, cost 140% → 160%. (Eased again in 3.26.0.) |
| Concentrated Effect | 40% → 59% more area damage. | 35% → 54% (2.6.0), then 25% → 39% (3.15.0). |
| Trap + Mine on the same skill | Both gave a "more damage" bonus, so a trapped mine double-dipped. | 1.2.0: each bonus made specific to its own delivery type. |
| Mines in general | Very low cost (30%) and a detonation chain bonus. | Cost 30% → 50% → 65%. Damage 35% → 25% less became 60% → 55% less over four patches. |
| Cast on Death + huge damage bonus | Suicide builds with a 300% bonus. | Minion skills barred (1.0.5b), bonuses only while dead (1.2.1b), bonus halved to 152% (3.19.0). |
| Barrage Support | Sequential fire dodges the shotgun rule, so all shots can land on one enemy. | It carried the largest penalty from day one: 68% → 62% less (3.9.0). Retuned in 3.29.0 to +4 projectiles, 50% → 44% less, 10% more attack time per projectile, and cost raised from 150% to 200%. |
| Patch 3.15.0 as a whole | Supports had crept up for years. | One patch cut the "more" value and raised the cost multiplier on most of the gem pages I checked (Concentrated Effect, Multistrike, Spell Echo, Cast On Critical Strike, mines, Chain, Fork, GMP). A hotfix (3.15.0d) then took 10 back off several costs. |

The designers' tools, in the order they reached for them:
1. **Cooldown** or one-per-event limit on anything automatic.
2. **Less damage** multiplier on the support, sized to the extra hits.
3. **Cost multiplier** raised.
4. **Mutual exclusion** (same family cannot stack; one trigger per skill).
5. **Eligibility limits** (level cap on linked gems, weapon type, "cannot support triggered skills").
6. **Making the bonus specific** (trap damage only helps traps) to stop double-dipping.

## 6. Path of Exile 2 supports (short)

Source: poe2wiki.net, fetched 2026-12-19.

### 6.1 What changed from PoE1

- Supports **cannot be levelled or corrupted**. A support has fixed numbers.
- Instead of levels there are **tiers 1 to 5**. Many supports come as I, II, III (for example Chain I, II, III). A higher tier has better numbers, or works a little differently. Uncut support gems drop at level 1 to 5 by area level. Tiers arrived in 0.3.0.
- Supports are socketed **into the skill gem itself**, not into gear. A skill starts with 2 support sockets and can reach 5.
- **Category rule**: you cannot socket two supports of the same category in one skill (example: Multishot's category is "Additional Projectiles").
- **One copy per character**: this was the rule at early access launch. It was **removed in 0.3.0**. Now you can use as many copies as you like. Two limits remain: lineage supports (one copy each) and supports that reserve spirit (one copy per rank).
- **Colour budget**: the number of supports of each colour is limited by attributes, 5 attribute points per support. 40 dexterity = 8 green supports in total.
- **Lineage supports** are the "unique item" tier of supports. Drop only, level 65, one copy.
- **Spirit**: a resource reserved by persistent skills. A few supports add a flat spirit reservation (example: Herbalism I reserves 15).
- **Cost multiplier**: still exists but most supports are 100%. In my sample, Multishot I, Chain II, Pierce I and Concentrated Area are 100%, Magnified Area I is 130%. Only six were sampled.
- Drawbacks moved from mana cost onto the gem itself: less damage, less skill speed, a cooldown, a condition.
- Projectile order is the same: Split, Pierce, Fork, Chain. The same one-hit-per-target rule applies to projectiles fired together.

### 6.2 PoE2 supports that change projectile, area and melee behaviour

Numbers are from the wiki data as fetched. T = tier.

| Support | T | Effect | Drawback |
|---|---|---|---|
| Multishot I | 1 | +2 projectiles | 35% less damage, 20% less skill speed |
| Multishot II | 2 | +2 projectiles | 25% less damage, 20% less skill speed |
| Burst Nova | 4 | +6 projectiles, fired in a circle | 50% less damage |
| Nova Projectiles I | 2 | projectiles fire in a circle | none listed |
| Wildshards I / II | 3 / 5 | 20% / 25% chance to fire 8 extra projectiles in a circle | chance only |
| Salvo | 3 | stores a seal each second, max 6; +1 projectile per seal | projectiles fly in random directions |
| Spectral Volley | 4 | attacks bank spectral projectiles that fire together after 3 s without banking; 20% more damage when fired that way | 60% less damage when fired normally |
| Pierce I | 1 | pierce 1 enemy | 20% less damage after piercing |
| Pierce II | 3 | pierce 1 enemy | none |
| Pierce III | 5 | pierce all targets | 20% less damage for each enemy pierced |
| Phasing | 4 | 40% chance to pierce, 40% more projectile speed | none listed |
| Chain I | 1 | +1 chain | 30% less hit damage |
| Chain II | 2 | +2 chains | 50% less hit damage |
| Chain III | 5 | +2 chains | 40% less hit damage |
| Ricochet I / II | 2 / 4 | 40% / 50% chance to chain once more off terrain | none listed |
| Ricochet III | 5 | pierce all; every "additional projectile" you would gain becomes one more terrain chain | no extra projectiles |
| Fork | 3 | projectiles fork | 30% less damage after forking |
| Gambleshot | 3 | each projectile forks, or chains once more, or pierces once more, at random | 15% less damage |
| Projectile Acceleration | 1 | 40% more projectile speed | none listed |
| Heavy Projectiles I / II | 1 / 3 | (bonus line not in the data) | 25% / 30% less projectile speed |
| Longshot I / II | 2 / 3 | 25% / 35% more attack damage beyond 7 m, scaling to nothing at 3.5 m | none listed |
| Close Combat I / II | 3 / 5 | 20% / 30% more attack damage within 1 m, scaling to nothing at 3.5 m | none listed |
| Retreat I / II / III | 1 / 3 / 5 | 20% / 25% / 30% more projectile damage after a recent melee hit (8 s, 8 s, 2 s) | deals no melee damage |
| Double Barrel I / II | 1 / 2 | crossbow loads one more bolt | 30% / 20% less reload speed |
| Streamlined Rounds | 3 | 50% more attack speed, 5 more bolts | 60% less damage, 50% less reload speed |
| Magnified Area I / II | 1 / 3 | 35% / 45% increased area | cost 130% (I) |
| Expanse | 1 | 50% increased area | adds an 8 s cooldown |
| Concentrated Area | 1 | 30% more area damage | 50% less area |
| Spell Cascade | 1 | effect also lands on either side | 20% less area, 30% less damage |
| Spell Echo | 2 | echoes once, echo has 40% increased area | 30% less cast speed |
| Unleash | 1 | max 2 seals, one repeat per seal | repeats deal 50% less |
| Astral Projection | 3 | "around you" skills happen at the aimed spot | 25% less area |
| Upheaval | 1 | one more fissure | 20% less damage, 20% less skill speed |
| Aftershock I / II | 2 / 4 | slams have 25% / 35% chance for an extra aftershock | chance only |
| Impact Shockwave | 1 | heavy-stunning strike causes an aftershock within 1.5 m | needs a heavy stun |
| Fist of War I / II / III | 1 / 3 / 5 | boosted slam once every 6 s / 4 s / 14 s (III has double effect) | timer |
| Ancestral Call I / II | 4 / 5 | boosted strike once every 5 s / 3 s | timer |
| Stomping Ground | 1 | each step during the skill triggers a 2 m shockwave at 50% attack damage | needs a moving skill |
| Rage I / II | 1 / 4 | 3 / 5 rage per melee hit | none |
| Rageforged I | 4 | spend 10 rage for 35% more damage | rage cost |
| Momentum | 2 | after moving 2 m during one use, the rest deals 40% more | movement condition |
| Deliberation | 3 | 20% more damage | 30% more movement penalty while using the skill |
| Hourglass | 1 | 30% more damage | adds a 10 s cooldown |
| Brutality I / II | 1 / 2 | 25% / 30% more physical | no elemental or chaos damage |
| Controlled Destruction | 1 | 25% more spell hit damage | cannot crit |
| Execute I / II | 1 / 4 | 40% / 50% more hit damage against low-life enemies | condition |
| Culling Strike I | 4 | culls rare and unique enemies | attacks only |
| Knockback | 3 | knocks back on hit, 40% more distance | none listed |
| Rapid Attacks I / II | 1 / 4 | 15% / 25% increased attack speed | none |
| Second Wind I / II | 2 / 4 | twice as many cooldown uses | 50% / 40% less cooldown recovery |

What PoE2 shows about the designers' current thinking:
- Penalties are **bigger and blunter** than PoE1 level-20 numbers: +2 projectiles costs 35% less damage and 20% less speed (total 3 × 0.65 × 0.8 = 1.56× if all hit separate enemies). PoE1 at level 20 charges 6%.
- Penalties are tied to the event: "20% less **after** piercing", "30% less **after** forking". The first hit keeps full damage.
- Strong flat bonuses are paid with a **cooldown** (Expanse 8 s, Hourglass 10 s) instead of mana.
- Higher tiers mostly remove or soften the drawback (Pierce I → II, Multishot I → II).

## 7. Baseline suggestions

Every number in a column marked **PoE** is from the tables above. Every number marked **Suggestion** is mine and is a starting point for testing, not a finding.

### 7.1 Ground rules I suggest taking from PoE

1. **One behaviour per collision, fixed order**: split, pierce, fork, bounce (chain), return. (PoE rule.) Burst is not in that list. Treat burst as an on-hit effect, see rule 4.
2. **Decide the shotgun rule first.** PoE lets only one projectile of a volley hit one enemy. Its spread penalties (6% to 35%) only make sense under that rule. If pellets may all hit one enemy, as in a normal shooter shotgun, spread needs a far bigger per-pellet penalty. Both versions are in 7.2.
3. **"More" for the mod's own effect, never stack the same family.** Two spread mods on one weapon: only the higher one applies. (PoE rule since 3.28.)
4. **Automatic effects get a limiter.** Burst on hit should fire at most once per shot per target, and burst damage should not trigger burst again. (PoE: splash does not splash; triggers have cooldowns.)
5. **Budget.** PoE gives five supports worth about 1.3× to 1.4× each in their best case, about 3.7× to 5.4× in total, and charges 3.7× or more in mana. For six mods I suggest a best-case target of about **3× to 4×** a bare weapon, and a real, felt cost on each mod.
6. **Pick one shared cost currency** that plays the part of the mana multiplier: ammo per shot, heat, or fire rate. I use "fire rate" below because it needs no new system.
7. **Scale kill-explosions on enemy life**, not on weapon damage. (PoE: one tenth of maximum life.)

### 7.2 The five existing mods

| Mod | PoE reference (PoE numbers) | Suggestion: starting numbers | Suggestion: drawback |
|---|---|---|---|
| **Spread** | PoE1: +2 at 15% → 6% less; +4 at 35% → 26% less; cost 130% / 150%. PoE2: +2 at 35% → 25% less damage and 20% less speed. Volley pellets cannot double-hit. | **If pellets cannot hit the same enemy twice:** 3 projectiles at 75% each. **If they can (true shotgun):** 3 projectiles at 55% each. Fan about 20 degrees. | The per-pellet damage cut is the drawback. In the shotgun version, point-blank total is 1.65× and long-range single-target is 0.55×. |
| Spread, upgraded | GMP: 5 total at 26% less | No double-hit: 5 at 65%. Shotgun: 5 at 40% (2.0× point blank, 0.4× at range). | Same, plus 10% slower fire rate. |
| **Pierce** | PoE1: +2 → +4 targets, 0 → 19% more damage, cost 120%, no penalty. PoE2: pierce 1 at 20% less after piercing; pierce all at 20% less per enemy. | Pierce 2 enemies. | 15% less damage per enemy already pierced (100%, 85%, 72%). Cannot bounce or fork until pierces are used up. |
| **Bounce (chain)** | PoE1: +2 chains, 30% → 11% less on all hits, cost 140%, range about 6 m. PoE2: +1 at 30% less, +2 at 50% / 40% less. | 2 bounces, search range 6 m, never the same enemy twice. | 25% less damage on every hit, including the first (2.25× total if all land). Needs a second enemy in range, so it is weak against a lone target. |
| **Burst (explode on hit)** | Melee Splash: splash deals 40% less, main hit full, base radius 1.4 m, splash does not re-splash, cost 130%. Annihilation: 25% → 35% chance on kill, one tenth of enemy maximum life. On-hit triggers have cooldowns. | Explosion radius 1.5 m. Others in the blast take 50% of the hit. The enemy that was hit takes the normal hit only. | 15% slower fire rate. With pierce or bounce: burst only on the final impact, or on every impact at 25% instead of 50%. |
| **Bigger area** | PoE1: 30% → 49% increased area (14% → 22% more radius), cost 130%, no damage loss. PoE2: 35% / 45% increased at cost 130%; or 50% with an 8 s cooldown. | +40% area, which is +18% radius. Say it as radius to the player. | 10% less damage. (PoE charges cost only; without a mana system a small damage cut is the simplest stand-in.) |

Notes on these five:
- Spread is the mod most likely to break. Sequential fire that all lands on one target is where PoE charges 50% less and a 200% cost.
- Pierce is nearly free in PoE1 and was given a penalty in PoE2. I follow PoE2.
- Burst plus spread plus pierce is the obvious runaway (every pellet explodes on every enemy). Rule 4 and the "final impact only" line are there for that.

### 7.3 Further mod ideas, ranked for a third-person shooter against swarms

Attack types: P = projectile, B = blast / area, M = melee slash. Upside and drawback numbers are **suggestions**. The PoE column gives the source gem and its numbers.

| # | Mod idea | Fits | Suggested upside | Suggested drawback | PoE source and numbers |
|---|---|---|---|---|---|
| 1 | **Focus** (smaller area, more damage) | B, M | 30% more damage | 30% less area (16% less radius) | Concentrated Effect: 25% → 39% more, 30% less area |
| 2 | **Fork** | P | on first enemy hit, splits into 2 at ±30 degrees | forked shots deal 25% less; happens after pierces are used | Fork: 10% less → 9% more. PoE2: 30% less after forking |
| 3 | **Kill blast** (explode on kill) | P, B, M | 30% chance: killed enemy explodes for 10% of its maximum life in 2 m | chance only; no effect on bosses | Annihilation: 25% → 35%, one tenth of max life |
| 4 | **Point blank** | P | 30% more within 1 m, falling to 0 at 3.5 m | falling to 30% less at 12 m | Point Blank curve, exactly these numbers |
| 5 | **Long shot** | P | up to 50% more at 7 m and beyond | 20% less within 1 m | Far Shot: 20% less near, 60% more at 7 m. PoE2 Longshot: 25% / 35% |
| 6 | **Heavy rounds** | P, B | 20% more damage | 30% less projectile speed (easier to dodge, harder to lead) | Slower Projectiles: 10% → 19% more, 20% → 30% less speed |
| 7 | **Rapid fire** | P, B, M | 30% faster fire rate | 15% less damage per hit, more ammo used | Faster Attacks: 20% → 44% increased, cost 110%. PoE2: 15% / 25% |
| 8 | **Triple swing / burst fire** (repeat) | M, P | attack repeats 2 more times at 40% more speed; second and third hit deal +20% and +40% | 25% less damage; locked into the full sequence, cannot cancel | Multistrike: 35% → 44% more speed, 30% → 20% less, +22% / +44% |
| 9 | **Echo** | B | blast repeats once, 0.4 s later, 20% bigger | repeat deals 40% less | Spell Echo; Greater Spell Echo +20% → 24% area per repeat; Unleash 45% → 26% less |
| 10 | **Boomerang** (return) | P | projectile flies back and pierces everything on the way | 65% less damage on the way back | Returning Projectiles: 70% → 66% less, cost 150% |
| 11 | **Cull** | P, B, M | enemies at 10% life or lower die when hit | none; costs the slot | Culling Strike: 10%. Cull the Weak: 30% → 34% on normal enemies |
| 12 | **Knockback** | B, M, P | 35% chance to push the enemy back 2 m | none; costs the slot (can push enemies out of your own blast) | Knockback: 25% → 44% chance, cost 100% |
| 13 | **Stand and deliver** (ramp while still) | P, B | each shot without moving adds a stack, max 3; 15% more damage per stack | lose a stack every 0.5 s while moving | Intensify: 12% → 16% per stack, max 3, same decay. Pinpoint: 20% per stack |
| 14 | **Third strike** | M, P | every third attack deals 80% more | none; rhythm only (average about +27%) | Ruthless: 70% → 98% more on every third |
| 15 | **Overcharge shot** | P, B | every 2.5 s the next attack deals 80% more and has 40% more area | timer; no benefit to spam | Fist of War: 70% → 98% more, 40% → 59% area, every 2.5 → 1.8 s |
| 16 | **Spreading burn** | P, B, M | 25% chance to ignite; burn jumps to enemies within 1.5 m | 20% less hit damage | Ignite Proliferation: 1.4 → 2 m. Combustion: 25% chance |
| 17 | **Volley lanes** (parallel shots) | P | 2 extra projectiles fired from points to your left and right, flying parallel | 15% less damage each; cannot converge on one target | Volley: +2 from side points, 12% → 3% less |
| 18 | **Nova** | P | fires 6 extra projectiles in a full circle | 50% less damage each | PoE2 Burst Nova: +6, 50% less. PoE1 Arrow Nova: +4, 30% → 16% less |
| 19 | **Barrage** (single-target stream) | P | fires 4 extra shots one after another along the aim line | 50% less damage each; each extra shot adds 10% to the firing time | Barrage: +4, 50% → 44% less, 10% more attack time each, cost 200% |
| 20 | **Wild swing** (damage variance) | M, P | maximum damage +45% | minimum damage −60% | Volatility: 30% → 58% more maximum, 50% → 69% less minimum |

Why this order: 1 to 5 are simple, readable trades that change how the player positions. 6 to 12 change rhythm and crowd handling. 13 to 16 add a skill test. 17 to 20 are more spread variants and should wait until the shotgun rule is settled.

### 7.4 Things to test first (suggestion)

- Spread + pierce + burst on one projectile weapon, against a tight swarm and against one big enemy. This is the likely runaway.
- Six mods at full stack against a bare weapon. Check the best case stays near 3× to 4×.
- Whether "fire rate" works as the shared cost, or whether an ammo or heat cost reads better.

## 8. What could not be verified

- **poedb.tw and the official site were not fetched.** All numbers are from the two wikis' data tables.
- **Hidden skill-type lists** (which types each support needs and refuses) were not fetched. Section 3 uses the gem descriptions and the wiki's statement that tags do not decide support.
- **Triggered skill numbers**: damage and cooldown of Shockwave, Prismatic Burst, Kinetic Flux, Fissure, Falling Crystal, Call the Pyre, Voidstorm, Windburst, Doom Blast, Seize the Flesh, Bursting Toad, Summon Hiveborn, Foulgrasp, Summon Living Lightning, Avenging Flame.
- **Cast On Critical Strike**: the 3.17.0 patch note says 19% → 10% less spell damage. The current data export shows no damage line. The cooldown (150 ms) is from the 3.5.0 patch note, not from the current data.
- **Transfusion, Arrogance, Eclipse, Enlighten** have cost multipliers that change per level. The table shows L1 → Lmax from the level rows.
- **Awakened gems**: numbers are from the legacy wiki rows and were not checked against a live game.
- **PoE2**: wiki rows may predate 1.0.0. Only six cost multipliers were sampled. The "Heavy Projectiles" bonus line is missing from the data. Only projectile, area and melee supports were listed (the full PoE2 list has 599 rows including tiers and disabled gems).
- **Shotgunning history** (when PoE removed it) was not checked. The current rule is verified.
- The upside / drawback split and the family labels are my own reading of each stat line.

## 9. Sources

PoE1 (poewiki.net):
- Support gem: https://www.poewiki.net/wiki/Support_gem
- List of support gems: https://www.poewiki.net/wiki/List_of_support_gems
- Gem tag: https://www.poewiki.net/wiki/Gem_tag
- Stat (increased / more rules): https://www.poewiki.net/wiki/Stat
- Projectile (behaviour order, shotgunning): https://www.poewiki.net/wiki/Projectile
- Pierce, Chain, Fork, Return: https://www.poewiki.net/wiki/Pierce , https://www.poewiki.net/wiki/Chain , https://www.poewiki.net/wiki/Fork , https://www.poewiki.net/wiki/Return
- Area of effect: https://www.poewiki.net/wiki/Area_of_effect
- Point Blank: https://www.poewiki.net/wiki/Point_Blank
- Far Shot: https://www.poewiki.net/wiki/Far_Shot
- Repeat: https://www.poewiki.net/wiki/Repeat
- Trigger: https://www.poewiki.net/wiki/Trigger
- Version history: https://www.poewiki.net/wiki/Version_history
- Gem pages used for patch history: Cast On Critical Strike Support, Cast when Damage Taken Support, Cast on Death Support, Greater Multiple Projectiles Support, Multiple Projectiles Support, Multistrike Support, Spell Echo Support, Chain Support, Fork Support, Pierce Support, Concentrated Effect Support, Barrage Support, Returning Projectiles Support, Mirage Archer Support, Blastchain Mine Support, Melee Splash Support, Point Blank Support (each at https://www.poewiki.net/wiki/ followed by the gem name)
- Data tables: https://www.poewiki.net/w/api.php (Cargo tables items, skill_gems, skill, skill_levels; filter class_id = "Support Skill Gem")

PoE2 (poe2wiki.net):
- Gem / support gem: https://www.poe2wiki.net/wiki/Support_gem
- Projectile: https://www.poe2wiki.net/wiki/Projectile
- Lineage support gem: https://www.poe2wiki.net/wiki/Lineage_support_gem
- Uncut Support Gem: https://www.poe2wiki.net/wiki/Uncut_Support_Gem
- Version history: https://www.poe2wiki.net/wiki/Version_history
- Data tables: https://www.poe2wiki.net/w/api.php (same Cargo tables)

Not used: poedb.tw, pathofexile.com (see section 8).
