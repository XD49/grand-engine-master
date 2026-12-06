# Factorio base game tech tree - data sheet

Researched 2026-12-06. Scope: Factorio 2.0 BASE GAME ONLY (no Space Age). All numbers are for normal quality and default map settings unless stated.

Version note: the technology table is from game data dump 2.0.77 (base mod only). The official data repo's newest tag is 2.1.26; where I saw 2.0.77 and 2.1.26 differ (enemy expansion settings) both are given. The Factorio wiki is written for 2.0 and mixes in Space Age facts; Space Age-only items were left out.

Legend for costs: R = automation (red), G = logistic (green), M = military (grey), B = chemical (blue), P = production (purple), Y = utility (yellow), W = space (white) science pack. "200 x R+G, 15s each" = 200 research units, each unit eats 1 red + 1 green and takes 15 s in one lab at research speed 1. "Depth" = number of prerequisite steps from a root technology (0 = root; the deepest is 19).

Research time formula (https://wiki.factorio.com/Research): total time = units x time per unit / (number of labs x lab speed); lab speed = 1 x (1 + research speed bonus) x (1 + module effects). Only one technology is researched at a time; a queue exists.

## 1. Every base-game technology (196 total)

Source: https://factorio-tech-tree.com/ ("Base game" dataset embedded in the page, game version 2.0.77, built from the game's own data-raw dump; 196 technologies, none hidden or disabled). Recipe names cross-checked against https://github.com/wube/factorio-data (tag 2.0.77, base/prototypes/recipe.lua).

Each numbered level of a levelled technology (for example Braking force 1-7) is its own technology and has its own row. Infinite technologies appear once, with the cost formula. Grouping is by the highest pack needed, in the order red < green < grey < blue < purple < yellow < white (so a technology costing R+G+M+B is in the blue group).

Summary per group (finite technologies only; "lab-hours" = sum of units x seconds / 3600, i.e. time for ONE lab at speed 1):

| Group | Technologies | Total research units | Lab-hours (1 lab, speed 1) |
|---|---|---|---|
| Trigger technologies (no science packs) | 7 | - | - |
| Red - automation science pack is the highest pack | 15 | 525 | 2.7 |
| Green - logistic science pack is the highest pack | 46 | 5685 | 44.5 |
| Grey - military science pack is the highest pack | 14 | 2720 | 33.2 |
| Blue - chemical science pack is the highest pack | 54 | 10525 | 117.3 |
| Purple - production science pack is the highest pack | 17 | 5975 | 60.4 |
| Yellow - utility science pack is the highest pack | 34 | 24650 | 319.2 |
| White - space science pack is the highest pack (all infinite) | 9 | - | - |

### 1.1 Trigger technologies (no science packs) (7 technologies)

| Technology | Depth | Prerequisites | Cost or trigger | Unlocks |
|---|---|---|---|---|
| Electronics | 0 | (none - root) | TRIGGER: Craft 10 x Copper plate. | Copper cable; Electronic circuit; Lab; Inserter; Small electric pole |
| Steam power | 0 | (none - root) | TRIGGER: Craft 50 x Iron plate. | Pipe; Pipe to ground; Offshore pump; Boiler; Steam engine |
| Automation science pack | 1 | Steam power, Electronics | TRIGGER: Craft 1 x Lab. | Automation science pack |
| Steel axe | 3 | Steel processing | TRIGGER: Craft 50 x Steel plate. | Character mining speed: +100% |
| Oil processing | 6 | Oil gathering | TRIGGER: Mine 1 x Crude oil. | Oil refinery; Chemical plant; Basic oil processing; Solid fuel from petroleum gas |
| Uranium processing | 11 | Uranium mining | TRIGGER: Mine 1 x Uranium ore. | Centrifuge; Uranium processing |
| Space science pack | 16 | Rocket silo | TRIGGER: Send 1 x Satellite to orbit. | (no recipe: each satellite launched returns 1000 space science packs) - gates all infinite technologies |

### 1.2 Red - automation science pack is the highest pack (15 technologies)

| Technology | Depth | Prerequisites | Cost or trigger | Unlocks |
|---|---|---|---|---|
| Automation | 2 | Automation science pack | 10 x R, 10s each | Assembling machine 1; Long-handed inserter |
| Electric mining drill | 2 | Automation science pack | 25 x R, 10s each | Electric mining drill |
| Fast inserter | 2 | Automation science pack | 30 x R, 15s each | Fast inserter |
| Gun turret | 2 | Automation science pack | 10 x R, 10s each | Gun turret |
| Lamp | 2 | Automation science pack | 10 x R, 15s each | Lamp |
| Logistic science pack | 2 | Automation science pack | 75 x R, 5s each | Logistic science pack |
| Logistics | 2 | Automation science pack | 20 x R, 15s each | Underground belt; Splitter |
| Military | 2 | Automation science pack | 10 x R, 15s each | Submachine gun; Shotgun; Shotgun shells |
| Radar | 2 | Automation science pack | 20 x R, 10s each | Radar |
| Repair pack | 2 | Automation science pack | 25 x R, 10s each | Repair pack |
| Steel processing | 2 | Automation science pack | 50 x R, 5s each | Steel plate; Steel chest |
| Stone wall | 2 | Automation science pack | 10 x R, 10s each | Wall |
| Heavy armor | 3 | Military, Steel processing | 30 x R, 30s each | Heavy armor |
| Physical projectile damage 1 | 3 | Military | 100 x R, 30s each | Bullet damage: +10%; Gun turret damage: +10%; Shotgun shell damage: +10% |
| Weapon shooting speed 1 | 3 | Military | 100 x R, 30s each | Bullet shooting speed: +10%; Shotgun shell shooting speed: +10% |

### 1.3 Green - logistic science pack is the highest pack (46 technologies)

| Technology | Depth | Prerequisites | Cost or trigger | Unlocks |
|---|---|---|---|---|
| Advanced material processing | 3 | Steel processing, Logistic science pack | 75 x R+G, 30s each | Steel furnace |
| Automation 2 | 3 | Automation, Steel processing, Logistic science pack | 40 x R+G, 15s each | Assembling machine 2 |
| Circuit network | 3 | Logistic science pack | 100 x R+G, 15s each | Enable: Use the circuit network; Arithmetic combinator; Decider combinator; Constant combinator; Power switch; Programmable speaker; Display panel; Iron stick |
| Electric energy distribution 1 | 3 | Steel processing, Logistic science pack | 120 x R+G, 30s each | Medium electric pole; Big electric pole; Iron stick |
| Engine | 3 | Steel processing, Logistic science pack | 100 x R+G, 15s each | Engine unit |
| Landfill | 3 | Logistic science pack | 50 x R+G, 30s each | Landfill |
| Logistics 2 | 3 | Logistics, Logistic science pack | 200 x R+G, 30s each | Fast transport belt; Fast underground belt; Fast splitter |
| Military 2 | 3 | Military, Steel processing, Logistic science pack | 20 x R+G, 15s each | Piercing rounds magazine; Grenade |
| Solar energy | 3 | Steel processing, Logistic science pack | 250 x R+G, 30s each | Solar panel |
| Toolbelt | 3 | Logistic science pack | 100 x R+G, 30s each | Character inventory slots: +10 |
| Automobilism | 4 | Logistics 2, Engine | 100 x R+G, 30s each | Car |
| Concrete | 4 | Advanced material processing, Automation 2 | 250 x R+G, 30s each | Concrete; Hazard concrete; Refined concrete; Refined hazard concrete; Iron stick |
| Fluid handling | 4 | Automation 2, Engine | 50 x R+G, 15s each | Storage tank; Pump; Barrel; fill/empty barrel recipes for 7 fluids (water, sulfuric acid, crude oil, heavy oil, light oil, petroleum gas, lubricant) |
| Gate | 4 | Stone wall, Military 2 | 100 x R+G, 30s each | Gate |
| Lab research speed 1 | 4 | Automation 2 | 100 x R+G, 30s each | Lab research speed: +20% |
| Military science pack | 4 | Military 2, Stone wall | 30 x R+G, 15s each | Military science pack |
| Physical projectile damage 2 | 4 | Physical projectile damage 1, Logistic science pack | 200 x R+G, 30s each | Bullet damage: +10%; Gun turret damage: +10%; Shotgun shell damage: +10% |
| Railway | 4 | Logistics 2, Engine | 75 x R+G, 30s each | Rail; Locomotive; Cargo wagon; Iron stick |
| Stronger explosives 1 | 4 | Military 2 | 100 x R+G, 30s each | Grenade damage: +25% |
| Weapon shooting speed 2 | 4 | Weapon shooting speed 1, Logistic science pack | 200 x R+G, 30s each | Bullet shooting speed: +20%; Shotgun shell shooting speed: +20% |
| Automated rail transportation | 5 | Railway | 200 x R+G, 30s each | Train stop; Rail signal; Rail chain signal |
| Fluid wagon | 5 | Railway, Fluid handling | 200 x R+G, 30s each | Fluid wagon |
| Lab research speed 2 | 5 | Lab research speed 1 | 200 x R+G, 30s each | Lab research speed: +30% |
| Oil gathering | 5 | Fluid handling | 100 x R+G, 30s each | Pumpjack |
| Flammables | 7 | Oil processing | 50 x R+G, 30s each | (no direct unlock - gate technology) |
| Plastics | 7 | Oil processing | 200 x R+G, 30s each | Plastic bar |
| Sulfur processing | 7 | Oil processing | 150 x R+G, 30s each | Sulfuric acid; Sulfur |
| Advanced circuit | 8 | Plastics | 200 x R+G, 15s each | Advanced circuit |
| Battery | 8 | Sulfur processing | 150 x R+G, 30s each | Battery |
| Explosives | 8 | Sulfur processing | 100 x R+G, 15s each | Explosives |
| Bulk inserter | 9 | Fast inserter, Logistics 2, Advanced circuit | 150 x R+G, 30s each | Bulk inserter; Bulk inserter capacity: +1 |
| Chemical science pack | 9 | Advanced circuit, Sulfur processing | 75 x R+G, 10s each | Chemical science pack |
| Cliff explosives | 9 | Explosives, Military 2 | 200 x R+G, 15s each | Cliff explosives; Enable: Deconstruct cliffs |
| Electric energy accumulators | 9 | Electric energy distribution 1, Battery | 150 x R+G, 30s each | Accumulator |
| Mining productivity 1 | 9 | Advanced circuit | 250 x R+G, 60s each | Mining productivity: +10% |
| Modular armor | 9 | Heavy armor, Advanced circuit | 100 x R+G, 30s each | Modular armor |
| Modules | 9 | Advanced circuit | 100 x R+G, 30s each | (no direct unlock - gate technology) |
| Efficiency module | 10 | Modules | 50 x R+G, 30s each | Efficiency module |
| Inserter capacity bonus 1 | 10 | Bulk inserter | 200 x R+G, 30s each | Bulk inserter capacity: +1 |
| Portable solar panel | 10 | Modular armor, Solar energy | 100 x R+G, 15s each | Portable solar panel |
| Productivity module | 10 | Modules | 50 x R+G, 30s each | Productivity module |
| Speed module | 10 | Modules | 50 x R+G, 30s each | Speed module |
| Belt immunity equipment | 11 | Portable solar panel | 50 x R+G, 15s each | Belt immunity equipment |
| Inserter capacity bonus 2 | 11 | Inserter capacity bonus 1 | 250 x R+G, 30s each | Non-bulk inserter capacity: +1; Bulk inserter capacity: +1 |
| Nightvision equipment | 11 | Portable solar panel | 50 x R+G, 15s each | Nightvision |
| Personal battery | 11 | Battery, Portable solar panel | 50 x R+G, 15s each | Personal battery |

### 1.4 Grey - military science pack is the highest pack (14 technologies)

| Technology | Depth | Prerequisites | Cost or trigger | Unlocks |
|---|---|---|---|---|
| Defender | 5 | Military science pack | 100 x R+G+M, 30s each | Defender capsule; Maximum following robots: +4 |
| Physical projectile damage 3 | 5 | Physical projectile damage 2, Military science pack | 300 x R+G+M, 60s each | Bullet damage: +20%; Gun turret damage: +20%; Shotgun shell damage: +20% |
| Stronger explosives 2 | 5 | Stronger explosives 1, Military science pack | 200 x R+G+M, 30s each | Grenade damage: +20%; Land mine damage: +20% |
| Weapon shooting speed 3 | 5 | Weapon shooting speed 2, Military science pack | 300 x R+G+M, 60s each | Bullet shooting speed: +20%; Shotgun shell shooting speed: +20%; Rocket shooting speed: +50% |
| Follower robot count 1 | 6 | Defender | 100 x R+G+M, 30s each | Maximum following robots: +5 |
| Physical projectile damage 4 | 6 | Physical projectile damage 3 | 400 x R+G+M, 60s each | Bullet damage: +20%; Gun turret damage: +20%; Shotgun shell damage: +20% |
| Weapon shooting speed 4 | 6 | Weapon shooting speed 3 | 400 x R+G+M, 60s each | Bullet shooting speed: +30%; Shotgun shell shooting speed: +30%; Rocket shooting speed: +70% |
| Follower robot count 2 | 7 | Follower robot count 1 | 200 x R+G+M, 30s each | Maximum following robots: +10 |
| Flamethrower | 8 | Flammables, Military science pack | 50 x R+G+M, 30s each | Flamethrower; Flamethrower ammo; Flamethrower turret |
| Land mines | 9 | Explosives, Military science pack | 100 x R+G+M, 30s each | Land mine |
| Refined flammables 1 | 9 | Flamethrower | 100 x R+G+M, 30s each | Flamethrower damage: +20%; Flamethrower turret damage: +20% |
| Rocketry | 9 | Explosives, Flammables, Military science pack | 120 x R+G+M, 15s each | Rocket launcher; Rocket |
| Refined flammables 2 | 10 | Refined flammables 1 | 200 x R+G+M, 30s each | Flamethrower damage: +20%; Flamethrower turret damage: +20% |
| Energy shield equipment | 11 | Portable solar panel, Military science pack | 150 x R+G+M, 15s each | Energy shield |

### 1.5 Blue - chemical science pack is the highest pack (54 technologies)

| Technology | Depth | Prerequisites | Cost or trigger | Unlocks |
|---|---|---|---|---|
| Advanced combinators | 10 | Circuit network, Chemical science pack | 50 x R+G+B, 30s each | Selector combinator |
| Advanced material processing 2 | 10 | Advanced material processing, Chemical science pack | 250 x R+G+B, 30s each | Electric furnace |
| Advanced oil processing | 10 | Chemical science pack | 75 x R+G+B, 30s each | Advanced oil processing; Heavy oil cracking to light oil; Light oil cracking to petroleum gas; Solid fuel from heavy oil; Solid fuel from light oil |
| Braking force 1 | 10 | Railway, Chemical science pack | 100 x R+G+B, 30s each | Train braking force: +10% |
| Electric energy distribution 2 | 10 | Electric energy distribution 1, Chemical science pack | 100 x R+G+B, 45s each | Substation |
| Follower robot count 3 | 10 | Follower robot count 2, Chemical science pack | 300 x R+G+M+B, 30s each | Maximum following robots: +10 |
| Lab research speed 3 | 10 | Lab research speed 2, Chemical science pack | 250 x R+G+B, 30s each | Lab research speed: +40% |
| Laser | 10 | Battery, Chemical science pack | 100 x R+G+B, 30s each | (no direct unlock - gate technology) |
| Low density structure | 10 | Advanced material processing, Chemical science pack | 300 x R+G+B, 45s each | Low density structure |
| Military 3 | 10 | Chemical science pack, Military science pack | 100 x R+G+M+B, 30s each | Poison capsule; Slowdown capsule; Combat shotgun |
| Mining productivity 2 | 10 | Mining productivity 1, Chemical science pack | 500 x R+G+B, 60s each | Mining productivity: +10% |
| Physical projectile damage 5 | 10 | Physical projectile damage 4, Chemical science pack | 500 x R+G+M+B, 60s each | Bullet damage: +20%; Gun turret damage: +20%; Shotgun shell damage: +20%; Cannon shell damage: +90% |
| Processing unit | 10 | Chemical science pack | 300 x R+G+B, 30s each | Processing unit |
| Stronger explosives 3 | 10 | Stronger explosives 2, Chemical science pack | 300 x R+G+M+B, 60s each | Rocket damage: +30%; Grenade damage: +20%; Land mine damage: +20% |
| Uranium mining | 10 | Chemical science pack, Concrete | 100 x R+G+B, 30s each | Enable: Mine resources that require fluids |
| Weapon shooting speed 5 | 10 | Weapon shooting speed 4, Chemical science pack | 500 x R+G+M+B, 60s each | Bullet shooting speed: +30%; Shotgun shell shooting speed: +40%; Cannon shell shooting speed: +80%; Rocket shooting speed: +90% |
| Braking force 2 | 11 | Braking force 1 | 200 x R+G+B, 30s each | Train braking force: +15% |
| Distractor | 11 | Defender, Military 3, Laser | 200 x R+G+M+B, 30s each | Distractor capsule |
| Efficiency module 2 | 11 | Efficiency module, Processing unit | 75 x R+G+B, 30s each | Efficiency module 2 |
| Energy weapons damage 1 | 11 | Laser, Military science pack | 100 x R+G+M+B, 30s each | Laser damage: +20% |
| Explosive rocketry | 11 | Rocketry, Military 3 | 100 x R+G+M+B, 30s each | Explosive rocket |
| Lab research speed 4 | 11 | Lab research speed 3 | 500 x R+G+B, 30s each | Lab research speed: +50% |
| Laser shooting speed 1 | 11 | Laser, Military science pack | 50 x R+G+M+B, 30s each | Laser shooting speed: +10% |
| Laser turret | 11 | Laser, Military science pack | 150 x R+G+M+B, 30s each | Laser turret |
| Lubricant | 11 | Advanced oil processing | 50 x R+G+B, 30s each | Lubricant |
| Production science pack | 11 | Productivity module, Advanced material processing 2, Railway | 100 x R+G+B, 30s each | Production science pack |
| Productivity module 2 | 11 | Productivity module, Processing unit | 75 x R+G+B, 30s each | Productivity module 2 |
| Refined flammables 3 | 11 | Refined flammables 2, Chemical science pack | 300 x R+G+M+B, 60s each | Flamethrower damage: +20%; Flamethrower turret damage: +20% |
| Rocket fuel | 11 | Flammables, Advanced oil processing | 300 x R+G+B, 45s each | Rocket fuel |
| Speed module 2 | 11 | Speed module, Processing unit | 75 x R+G+B, 30s each | Speed module 2 |
| Tank | 11 | Automobilism, Military 3, Explosives | 250 x R+G+M+B, 30s each | Tank; Cannon shell; Explosive cannon shell |
| Electric engine | 12 | Lubricant | 50 x R+G+B, 30s each | Electric engine unit |
| Energy weapons damage 2 | 12 | Energy weapons damage 1 | 200 x R+G+M+B, 30s each | Laser damage: +20% |
| Inserter capacity bonus 3 | 12 | Inserter capacity bonus 2, Chemical science pack | 250 x R+G+B, 30s each | Bulk inserter capacity: +1 |
| Laser shooting speed 2 | 12 | Laser shooting speed 1 | 100 x R+G+M+B, 30s each | Laser shooting speed: +20% |
| Nuclear power | 12 | Uranium processing | 800 x R+G+B, 30s each | Nuclear reactor; Heat exchanger; Heat pipe; Steam turbine; Uranium fuel cell |
| Energy weapons damage 3 | 13 | Energy weapons damage 2 | 300 x R+G+M+B, 60s each | Laser damage: +30% |
| Exoskeleton equipment | 13 | Processing unit, Electric engine, Portable solar panel | 50 x R+G+B, 30s each | Exoskeleton |
| Laser shooting speed 3 | 13 | Laser shooting speed 2 | 200 x R+G+M+B, 60s each | Laser shooting speed: +30% |
| Power armor | 13 | Modular armor, Electric engine, Processing unit | 200 x R+G+B, 30s each | Power armor |
| Robotics | 13 | Electric engine, Battery | 75 x R+G+B, 30s each | Flying robot frame |
| Construction robotics | 14 | Robotics | 100 x R+G+B, 30s each | Roboport; Passive provider chest; Storage chest; Construction robot; Enable: Create ghosts when entities are destroyed |
| Discharge defense | 14 | Laser turret, Military 3, Power armor, Portable solar panel | 100 x R+G+M+B, 30s each | Discharge defense |
| Energy shield MK2 equipment | 14 | Energy shield equipment, Military 3, Low density structure, Power armor | 200 x R+G+M+B, 30s each | Energy shield MK2 |
| Energy weapons damage 4 | 14 | Energy weapons damage 3 | 400 x R+G+M+B, 60s each | Laser damage: +40% |
| Laser shooting speed 4 | 14 | Laser shooting speed 3 | 200 x R+G+M+B, 60s each | Laser shooting speed: +30% |
| Logistic robotics | 14 | Robotics | 250 x R+G+B, 30s each | Roboport; Passive provider chest; Storage chest; Logistic robot; Enable: Use personal logistic requests; Character logistic trash slots: +30 |
| Personal battery MK2 | 14 | Personal battery, Low density structure, Power armor | 100 x R+G+B, 30s each | Personal battery MK2 |
| Personal laser defense | 14 | Laser turret, Military 3, Low density structure, Power armor, Portable solar panel | 100 x R+G+M+B, 30s each | Personal laser defense |
| Utility science pack | 14 | Robotics, Processing unit, Low density structure | 100 x R+G+B, 30s each | Utility science pack |
| Worker robot cargo size 1 | 14 | Robotics | 200 x R+G+B, 30s each | Worker robot capacity: +1 |
| Worker robot speed 1 | 14 | Robotics | 50 x R+G+B, 30s each | Worker robot speed: +35% |
| Personal roboport | 15 | Construction robotics, Portable solar panel | 50 x R+G+B, 30s each | Personal roboport |
| Worker robot speed 2 | 15 | Worker robot speed 1 | 100 x R+G+B, 30s each | Worker robot speed: +40% |

### 1.6 Purple - production science pack is the highest pack (17 technologies)

| Technology | Depth | Prerequisites | Cost or trigger | Unlocks |
|---|---|---|---|---|
| Braking force 3 | 12 | Braking force 2, Production science pack | 250 x R+G+B+P, 30s each | Train braking force: +15% |
| Coal liquefaction | 12 | Advanced oil processing, Production science pack | 200 x R+G+B+P, 30s each | Coal liquefaction |
| Effect transmission | 12 | Processing unit, Production science pack | 75 x R+G+B+P, 30s each | Beacon |
| Efficiency module 3 | 12 | Efficiency module 2, Production science pack | 300 x R+G+B+P, 60s each | Efficiency module 3 |
| Kovarex enrichment process | 12 | Production science pack, Uranium processing, Rocket fuel | 1500 x R+G+B+P, 30s each | Kovarex enrichment process; Nuclear fuel |
| Lab research speed 5 | 12 | Lab research speed 4, Production science pack | 500 x R+G+B+P, 30s each | Lab research speed: +50% |
| Logistics 3 | 12 | Production science pack, Lubricant | 300 x R+G+B+P, 15s each | Express transport belt; Express underground belt; Express splitter |
| Productivity module 3 | 12 | Productivity module 2, Production science pack | 300 x R+G+B+P, 60s each | Productivity module 3 |
| Speed module 3 | 12 | Speed module 2, Production science pack | 300 x R+G+B+P, 60s each | Speed module 3 |
| Automation 3 | 13 | Speed module, Production science pack, Electric engine | 150 x R+G+B+P, 60s each | Assembling machine 3 |
| Braking force 4 | 13 | Braking force 3 | 350 x R+G+B+P, 30s each | Train braking force: +15% |
| Inserter capacity bonus 4 | 13 | Inserter capacity bonus 3, Production science pack | 250 x R+G+B+P, 30s each | Bulk inserter capacity: +1 |
| Nuclear fuel reprocessing | 13 | Nuclear power, Production science pack | 50 x R+G+B+P, 30s each | Nuclear fuel reprocessing |
| Braking force 5 | 14 | Braking force 4 | 450 x R+G+B+P, 35s each | Train braking force: +15% |
| Inserter capacity bonus 5 | 14 | Inserter capacity bonus 4 | 300 x R+G+B+P, 30s each | Bulk inserter capacity: +2 |
| Inserter capacity bonus 6 | 15 | Inserter capacity bonus 5 | 400 x R+G+B+P, 30s each | Bulk inserter capacity: +2 |
| Worker robot cargo size 2 | 15 | Worker robot cargo size 1, Production science pack | 300 x R+G+B+P, 60s each | Worker robot capacity: +1 |

### 1.7 Yellow - utility science pack is the highest pack (34 technologies)

| Technology | Depth | Prerequisites | Cost or trigger | Unlocks |
|---|---|---|---|---|
| Braking force 6 | 15 | Braking force 5, Utility science pack | 550 x R+G+B+P+Y, 45s each | Train braking force: +15% |
| Energy weapons damage 5 | 15 | Energy weapons damage 4, Utility science pack | 500 x R+G+M+B+Y, 60s each | Laser damage: +50%; Beam damage: +40% |
| Lab research speed 6 | 15 | Lab research speed 5, Utility science pack | 500 x R+G+B+P+Y, 30s each | Lab research speed: +60% |
| Laser shooting speed 5 | 15 | Laser shooting speed 4, Utility science pack | 200 x R+G+M+B+Y, 60s each | Laser shooting speed: +40% |
| Logistic system | 15 | Utility science pack, Logistic robotics | 500 x R+G+B+Y, 30s each | Active provider chest; Requester chest; Buffer chest; Enable: Use vehicle logistics |
| Military 4 | 15 | Military 3, Utility science pack, Explosives | 150 x R+G+M+B+Y, 45s each | Piercing shotgun shells; Cluster grenade |
| Mining productivity 3 | 15 | Mining productivity 2, Production science pack, Utility science pack | 1000 x R+G+B+P+Y, 60s each | Mining productivity: +10% |
| Physical projectile damage 6 | 15 | Physical projectile damage 5, Utility science pack | 600 x R+G+M+B+Y, 60s each | Bullet damage: +40%; Gun turret damage: +40%; Shotgun shell damage: +40%; Cannon shell damage: +130% |
| Portable fission reactor | 15 | Utility science pack, Power armor, Military science pack, Nuclear power | 200 x R+G+M+B+Y, 30s each | Portable fission reactor |
| Refined flammables 4 | 15 | Refined flammables 3, Utility science pack | 400 x R+G+M+B+Y, 60s each | Flamethrower damage: +30%; Flamethrower turret damage: +30% |
| Rocket silo | 15 | Concrete, Rocket fuel, Electric energy accumulators, Solar energy, Utility science pack, Speed module 3, Productivity module 3, Radar | 1000 x R+G+B+P+Y, 60s each | Rocket silo; Rocket part; Cargo landing pad; Satellite |
| Stronger explosives 4 | 15 | Stronger explosives 3, Utility science pack | 400 x R+G+M+B+Y, 60s each | Rocket damage: +40%; Grenade damage: +20%; Land mine damage: +20% |
| Weapon shooting speed 6 | 15 | Weapon shooting speed 5, Utility science pack | 600 x R+G+M+B+Y, 60s each | Bullet shooting speed: +40%; Shotgun shell shooting speed: +40%; Cannon shell shooting speed: +150%; Rocket shooting speed: +130% |
| Artillery | 16 | Military 4, Tank, Concrete, Radar | 2000 x R+G+M+B+Y, 30s each | Artillery wagon; Artillery turret; Artillery shell |
| Atomic bomb | 16 | Military 4, Kovarex enrichment process, Rocketry | 5000 x R+G+M+B+P+Y, 45s each | Atomic bomb |
| Braking force 7 | 16 | Braking force 6 | 650 x R+G+B+P+Y, 60s each | Train braking force: +15% |
| Destroyer | 16 | Military 4, Distractor, Speed module | 300 x R+G+M+B+Y, 30s each | Destroyer capsule |
| Energy weapons damage 6 | 16 | Energy weapons damage 5 | 600 x R+G+M+B+Y, 60s each | Laser damage: +70%; Electric damage: +70%; Beam damage: +60% |
| Inserter capacity bonus 7 | 16 | Inserter capacity bonus 6, Utility science pack | 600 x R+G+B+P+Y, 30s each | Non-bulk inserter capacity: +1; Bulk inserter capacity: +2 |
| Laser shooting speed 6 | 16 | Laser shooting speed 5 | 350 x R+G+M+B+Y, 60s each | Laser shooting speed: +40% |
| Personal roboport MK2 | 16 | Personal roboport, Utility science pack | 250 x R+G+B+Y, 30s each | Personal roboport MK2 |
| Power armor MK2 | 16 | Power armor, Military 4, Speed module 2, Efficiency module 2 | 400 x R+G+M+B+Y, 30s each | Power armor MK2 |
| Refined flammables 5 | 16 | Refined flammables 4 | 500 x R+G+M+B+Y, 60s each | Flamethrower damage: +30%; Flamethrower turret damage: +30% |
| Spidertron | 16 | Military 4, Exoskeleton equipment, Portable fission reactor, Rocketry, Efficiency module 3, Radar | 2500 x R+G+M+B+P+Y, 30s each | Spidertron |
| Stronger explosives 5 | 16 | Stronger explosives 4 | 500 x R+G+M+B+Y, 60s each | Rocket damage: +50%; Grenade damage: +20%; Land mine damage: +20% |
| Uranium ammo | 16 | Uranium processing, Military 4, Tank | 1000 x R+G+M+B+Y, 45s each | Uranium rounds magazine; Uranium cannon shell; Explosive uranium cannon shell |
| Worker robot cargo size 3 | 16 | Worker robot cargo size 2, Utility science pack | 450 x R+G+B+P+Y, 60s each | Worker robot capacity: +1 |
| Worker robot speed 3 | 16 | Worker robot speed 2, Utility science pack | 150 x R+G+B+Y, 60s each | Worker robot speed: +45% |
| Follower robot count 4 | 17 | Follower robot count 3, Destroyer | 400 x R+G+M+B+Y, 30s each | Maximum following robots: +20 |
| Laser shooting speed 7 | 17 | Laser shooting speed 6 | 450 x R+G+M+B+Y, 60s each | Laser shooting speed: +50% |
| Refined flammables 6 | 17 | Refined flammables 5 | 600 x R+G+M+B+Y, 60s each | Flamethrower damage: +40%; Flamethrower turret damage: +40% |
| Stronger explosives 6 | 17 | Stronger explosives 5 | 600 x R+G+M+B+Y, 60s each | Rocket damage: +60%; Grenade damage: +20%; Land mine damage: +20% |
| Worker robot speed 4 | 17 | Worker robot speed 3 | 250 x R+G+B+Y, 60s each | Worker robot speed: +55% |
| Worker robot speed 5 | 18 | Worker robot speed 4, Production science pack | 500 x R+G+B+P+Y, 60s each | Worker robot speed: +65% |

### 1.8 White - space science pack is the highest pack (all infinite) (9 technologies)

| Technology | Depth | Prerequisites | Cost or trigger | Unlocks |
|---|---|---|---|---|
| Artillery shell range 1+ | 17 | Artillery, Space science pack | INFINITE: 2^L*1000 units (L = level) x R+G+M+B+Y+W, 60s each | Artillery shell range: +30% |
| Artillery shell shooting speed 1+ | 17 | Artillery, Space science pack | INFINITE: 1000+3^(L-1)*1000 units (L = level) x R+G+M+B+Y+W, 60s each | Artillery shell shooting speed: +100% |
| Energy weapons damage 7+ | 17 | Energy weapons damage 6, Space science pack | INFINITE: 2^(L-7)*1000 units (L = level) x R+G+M+B+Y+W, 60s each | Laser damage: +70%; Electric damage: +70%; Beam damage: +30% |
| Mining productivity 4+ | 17 | Mining productivity 3, Space science pack | INFINITE: 2500*(L - 3) units (L = level) x R+G+B+P+Y+W, 60s each | Mining productivity: +10% |
| Physical projectile damage 7+ | 17 | Physical projectile damage 6, Space science pack | INFINITE: 2^(L-7)*1000 units (L = level) x R+G+M+B+Y+W, 60s each | Bullet damage: +40%; Gun turret damage: +70%; Shotgun shell damage: +40%; Cannon shell damage: +100% |
| Follower robot count 5+ | 18 | Follower robot count 4, Space science pack | INFINITE: 1000*(L-4) units (L = level) x R+G+M+B+P+Y+W, 30s each | Maximum following robots: +25 |
| Refined flammables 7+ | 18 | Refined flammables 6, Space science pack | INFINITE: 2^(L-7)*1000 units (L = level) x R+G+M+B+Y+W, 60s each | Flamethrower damage: +20%; Flamethrower turret damage: +20% |
| Stronger explosives 7+ | 18 | Stronger explosives 6, Space science pack | INFINITE: 2^(L-7)*1000 units (L = level) x R+G+M+B+Y+W, 60s each | Rocket damage: +50%; Grenade damage: +20%; Land mine damage: +20% |
| Worker robot speed 6+ | 19 | Worker robot speed 5, Space science pack | INFINITE: 2^(L-6)*1000 units (L = level) x R+G+B+P+Y+W, 60s each | Worker robot speed: +65% |

### 1.9 Differences from Factorio 1.1 (from memory, NOT re-verified against a 1.1 source)

- Trigger technologies are new in 2.0. In 1.1 there was no Steam power or Electronics technology (those recipes were available from the start), Automation was the first research, Oil processing and Uranium processing cost science packs, and Steel axe cost 50 red packs.
- 1.1 had the rocket control unit (its own technology and a rocket part ingredient) - removed in 2.0. Rocket part in 2.0 = 10 processing unit + 10 low density structure + 10 rocket fuel.
- 1.1 space science pack was researched/obtained by launching a satellite too (1000 packs per launch), but there was no cargo landing pad.
- 1.1 offshore pump gave 1200 water per second at 1 : 20 : 40 (pump : boilers : engines); 2.0 fluid changes make the same pump serve 200 boilers (see section 4).
- "Stack inserter" (1.1) is named "Bulk inserter" in 2.0. "Effectivity module" is "Efficiency module".

## 2. The 7 science packs

Sources: https://wiki.factorio.com/Science_pack and the per-pack pages (https://wiki.factorio.com/Automation_science_pack, /Logistic_science_pack, /Military_science_pack, /Chemical_science_pack, /Production_science_pack, /Utility_science_pack, /Space_science_pack); recipes confirmed in https://github.com/wube/factorio-data tag 2.0.77 base/prototypes/recipe.lua and item.lua. The "forces the player to automate" column is my reading of the ingredient chains, not a quoted source.

| Pack | Recipe (craft time at speed 1) | Total raw | Unlocked by | New capability it forces |
|---|---|---|---|---|
| Automation (red) | 1 copper plate + 1 iron gear wheel -> 1 pack, 5 s | 5.5 s, 1 copper plate, 2 iron plate | Automation science pack (trigger: craft 1 lab) | Mining + smelting of two ores (iron and copper), first electricity (the lab is electric: steam power), first assembling of an intermediate (gear) |
| Logistic (green) | 1 inserter + 1 transport belt -> 1 pack, 6 s | 8.75 s, 1.5 copper plate, 5.5 iron plate | Logistic science pack (75 x R, 5 s) | Multi-step assembly lines: electronic circuits (copper cable -> circuit), gears, then two built products fed into one assembler; about 3x the iron of red |
| Military (grey) | 1 piercing rounds magazine + 1 grenade + 2 wall -> 2 packs, 10 s | 23 s, 10 coal, 1 copper plate, 9 iron plate, 0.5 steel plate, 10 stone brick (for 2 packs) | Military science pack (30 x R+G, 15 s); needs Military 2 + Stone wall | Steel smelting (5 iron plate -> 1 steel, 16 s), stone mining + brick smelting, coal as an ingredient (not only fuel). Optional branch: nothing in the rocket path needs it |
| Chemical (blue) | 2 engine unit + 3 advanced circuit + 1 sulfur -> 2 packs, 24 s | 52.5 s, 15 copper plate, 2 engine unit, 6 iron plate, 6 plastic bar, 1 sulfur (for 2 packs) | Chemical science pack (75 x R+G, 10 s); needs Advanced circuit + Sulfur processing | Oil: pumpjacks, refinery, chemical plants, fluid pipes (petroleum gas -> plastic and sulfur); steel at volume (engines); red circuits. Engine units cannot be hand-crafted (assembler only) |
| Production (purple) | 1 electric furnace + 1 productivity module + 30 rail -> 3 packs, 21 s | 153.5 s, 57.5 copper plate, 32.5 iron plate, 20 plastic bar, 25 steel plate, 15 stone, 10 stone brick (for 3 packs) | Production science pack (100 x R+G+B, 30 s); needs Productivity module, Advanced material processing 2, Railway | Mass production of finished buildings as ingredients: large steel + brick + stone supply, many advanced circuits (10 per 3 packs), in practice trains / more ore patches |
| Utility (yellow) | 3 low density structure + 2 processing unit + 1 flying robot frame -> 3 packs, 21 s | 89.75 s, 2 battery, 64.5 copper plate, 1 electric engine unit, 3 iron plate, 15 plastic bar, 2 processing unit, 7 steel plate (for 3 packs) | Utility science pack (100 x R+G+B, 30 s); needs Robotics, Processing unit, Low density structure | Advanced oil: sulfuric acid (processing units, batteries), lubricant from heavy oil (electric engines), very large copper supply (20 copper per LDS) |
| Space (white) | No recipe. Launch a rocket carrying 1 satellite -> 1000 packs delivered to a cargo landing pad | Rocket = 100 rocket parts (each 10 processing unit + 10 low density structure + 10 rocket fuel, 3 s in the silo). Satellite = 100 low density structure + 100 solar panel + 100 accumulator + 5 radar + 100 processing unit + 50 rocket fuel, 5 s. Per 1000 packs about 28,725 iron plate, 69,288 copper plate, 2,700 steel plate, 9,900 plastic bar (wiki) | Space science pack (trigger: send 1 satellite to orbit); Rocket silo costs 1000 x R+G+B+P+Y, 60 s | The rocket silo and a sustained rocket supply: rocket fuel (solid fuel + light oil), solar + accumulators, all previous chains at once. Only used by infinite technologies. First launch = game won |

Pack ingredient recipes (craft time at speed 1): iron gear wheel = 2 iron plate, 0.5 s. Copper cable x2 = 1 copper plate, 0.5 s. Electronic circuit = 3 copper cable + 1 iron plate, 0.5 s. Inserter = 1 circuit + 1 gear + 1 iron plate, 0.5 s. Transport belt x2 = 1 gear + 1 iron plate, 0.5 s. Piercing rounds x2 = 2 firearm magazine + 1 steel + 2 copper plate, 6 s. Grenade = 5 iron plate + 10 coal, 8 s. Wall = 5 stone brick, 0.5 s. Engine unit = 1 steel + 1 gear + 2 pipe, 10 s. Advanced circuit = 2 electronic circuit + 2 plastic bar + 4 copper cable, 6 s. Sulfur x2 = 30 petroleum gas + 30 water, 1 s. Productivity module = 5 advanced circuit + 5 electronic circuit, 15 s. Electric furnace = 5 advanced circuit + 10 steel + 10 stone brick, 5 s. Rail x2 = 1 stone + 1 iron stick + 1 steel, 0.5 s. Low density structure = 2 steel + 20 copper plate + 5 plastic bar, 15 s. Processing unit = 20 electronic circuit + 2 advanced circuit + 5 sulfuric acid, 10 s. Flying robot frame = 1 electric engine unit + 2 battery + 1 steel + 3 electronic circuit, 20 s. Lab = 10 electronic circuit + 10 gear + 4 transport belt, 2 s (60 kW, research speed 1, 2 module slots).

## 3. Starting state of a freeplay game

Sources: recipes enabled at start = every recipe in https://github.com/wube/factorio-data tag 2.0.77 base/prototypes/recipe.lua that is not marked `enabled = false`. Trigger conditions from the section 1 dataset. Inventory: see the caveat below.

Starting inventory (FROM MEMORY of the freeplay scenario script; I could not find a current written source - see section 6): 8 iron plate, 1 wood, 1 pistol, 10 firearm magazine, 1 burner mining drill, 1 stone furnace. The crashed ship next to the spawn holds 8 firearm magazines and the debris around it holds 8 iron plates. The wiki's Player page history confirms only "Player now starts with 1 burner mining drill and one stone furnace in the freeplay" (https://wiki.factorio.com/Player). Main inventory is 80 slots; character health 250.

Recipes available before any research (12):
- Hand-craftable: wooden chest, iron chest, stone furnace (5 stone, 0.5 s), iron gear wheel, transport belt, burner mining drill (3 gear + 3 iron plate + 1 stone furnace, 2 s), burner inserter (1 gear + 1 iron plate), firearm magazine, light armor.
- Furnace only (not hand-craftable): iron plate, copper plate, stone brick (each 3.2 s at speed 1).
- Hand mining gives wood, stone, coal, iron ore, copper ore. Nothing electric exists yet: no pipe, no lab, no inserter, no pole, no copper cable.

First unlock steps (all triggers, no science): craft 10 copper plate -> Electronics (copper cable, electronic circuit, lab, inserter, small electric pole); craft 50 iron plate -> Steam power (pipe, pipe to ground, offshore pump, boiler, steam engine); craft 1 lab -> Automation science pack recipe. Only then does the first pack-costing research start (Automation, 10 x R, 10 s each).

Starting area: the map generator guarantees at least one patch each of coal, iron ore, copper ore and stone plus a lake; no uranium or crude oil; no cliffs right at spawn (https://wiki.factorio.com/Map_generator).

## 4. Key numbers

### Furnaces (https://wiki.factorio.com/Stone_furnace, /Steel_furnace, /Electric_furnace, /Iron_plate, /Steel_plate)
Iron plate recipe = 1 iron ore, 3.2 s at crafting speed 1. Steel plate = 5 iron plate, 16 s at speed 1.

| Furnace | Crafting speed | Seconds per iron plate | Plates per second | Seconds per steel plate | Energy | Pollution/min | Module slots | Unlock |
|---|---|---|---|---|---|---|---|---|
| Stone furnace | 1 | 3.2 | 0.3125 | 16 | 90 kW burner | 2 | 0 | start |
| Steel furnace | 2 | 1.6 | 0.625 | 8 | 90 kW burner | 4 | 0 | Advanced material processing (75 x R+G) |
| Electric furnace | 2 | 1.6 | 0.625 | 8 | 180 kW electric + 6 kW drain | 1 | 2 | Advanced material processing 2 (250 x R+G+B) |

### Mining drills (https://wiki.factorio.com/Burner_mining_drill, /Electric_mining_drill)
| Drill | Rate (iron, copper, coal, stone) | Area | Energy | Pollution/min | Notes |
|---|---|---|---|---|---|
| Burner mining drill | 0.25 items/s | 2x2 | 150 kW burner | 12 | about 7 items mined per 1 coal burned; available at start |
| Electric mining drill | 0.5 items/s (uranium 0.25/s, needs sulfuric acid) | 5x5 mining area (3x3 body) | 90 kW electric | 10 | 3 module slots; research Electric mining drill (25 x R) |

Ratios that follow: 1 stone furnace (0.3125/s) is fed by 1.25 burner drills or 0.625 electric drills. One basic belt lane (7.5/s) = 15 electric drills = 24 stone furnaces.

### Inserters (https://wiki.factorio.com/Inserters, per-inserter pages; chest-to-chest figures are measured in 2.0.26)
| Inserter | Rotation speed | Arm cycles/s (ticks per cycle) | Items/s chest to chest, no capacity research | Energy | Unlock |
|---|---|---|---|---|---|
| Burner inserter | 281 deg/s | 0.79 (76) | 0.79 (hand size 1) | 144 kW burner | start |
| Inserter | 302 deg/s | 0.86 (70) | 0.86 (1) | 15.1 kW + 0.4 kW drain | Electronics (trigger) |
| Long-handed inserter | 432 deg/s | 1.25 (48) | 1.25 (1) | 21.4 kW + 0.4 kW drain | Automation |
| Fast inserter | 864 deg/s | 2.5 (24) | 2.5 (1) | 59.3 kW + 0.5 kW drain | Fast inserter (30 x R) |
| Bulk inserter | 864 deg/s | 2.5 (24) | 5.0 (2) | 169 kW + 1 kW drain | Bulk inserter (150 x R+G) |

With Inserter capacity bonus 2: non-bulk hand size 2 (so 1.58 / 1.71 / 2.5 / 5.0 items/s), bulk 4 (10/s). With bonus 7: non-bulk 3 (2.37 / 2.57 / 3.75 / 7.5), bulk 12 (30/s). Putting items onto a belt is slightly slower than chest to chest (for example inserter 0.85/s, and about 2.3-2.5/s at hand size 3).

### Transport belts (https://wiki.factorio.com/Transport_belts/Physics, /Transport_belt, /Fast_transport_belt, /Express_transport_belt)
Density is 4 items per tile per lane on every belt tier; two independent lanes per belt.

| Belt | Speed (tiles/s) | Items/s per lane | Items/s both lanes | Items/min both lanes | Unlock |
|---|---|---|---|---|---|
| Transport belt | 1.875 | 7.5 | 15 | 900 | start |
| Fast transport belt | 3.75 | 15 | 30 | 1800 | Logistics 2 (200 x R+G) |
| Express transport belt | 5.625 | 22.5 | 45 | 2700 | Logistics 3 (300 x R+G+B+P); recipe needs 20 lubricant |

### Assembling machines (https://wiki.factorio.com/Assembling_machine_1, /Assembling_machine_2, /Assembling_machine_3)
| Machine | Crafting speed | Energy | Drain | Pollution/min | Module slots | Notes |
|---|---|---|---|---|---|---|
| Hand crafting (character) | 1 | - | - | - | - | cannot do fluid, smelting or "advanced crafting" recipes (for example engine unit) |
| Assembling machine 1 | 0.5 | 75 kW | 2.5 kW | 4 | 0 | no fluid recipes; Automation (10 x R) |
| Assembling machine 2 | 0.75 | 150 kW | 5 kW | 3 | 2 | Automation 2 (40 x R+G) |
| Assembling machine 3 | 1.25 | 375 kW | 12.5 kW | 2 | 4 | Automation 3 (150 x R+G+B+P) |

### Steam power (https://wiki.factorio.com/Power_production, /Boiler, /Steam_engine, /Offshore_pump)
- Boiler: burns 1.8 MW of fuel, turns 6 water/s into 60 steam/s (165 C), 30 pollution/min.
- Steam engine: uses 30 steam/s, outputs up to 900 kW. So 1 boiler : 2 steam engines = 1.8 MW.
- Offshore pump: 1200 water/s, needs no power.
- RATIO CONFLICT: the 2.0 wiki says 1 offshore pump : 200 boilers : 400 steam engines (1200 / 6 = 200 boilers; 360 MW). The well-known 1 : 20 : 40 ratio (36 MW per pump) is the Factorio 1.1 figure, when a boiler used 60 water/s. The 2.0 figure is the newer one. The boiler : engine ratio 1 : 2 is the same in both.
- Steam engines and turbines throttle down to match demand, so no fuel is wasted when demand is low.

### When power is insufficient (https://wiki.factorio.com/Electric_system)
- The available electricity is spread evenly over all machines in the network in proportion to each machine's demand, and "all machines will slow down proportionally to the power available". At 50% satisfaction everything runs at about half speed. Nothing switches off by itself.
- The pole GUI shows "Satisfaction": full = fine, yellow above 50%, red below 50%.
- Death-spiral case worth knowing as a designer: electric mining drills and inserters that feed coal to the boilers also slow down, so a brownout can feed on itself (my note, not a quoted source).
- Generator priority: solar panels first, then steam engines/turbines share the rest equally, then accumulators discharge last.
- Drain: most machines use a small idle power even when not working (assembling machine 2 = 5 kW).

### Power poles (https://wiki.factorio.com/Small_electric_pole, /Medium_electric_pole, /Big_electric_pole, /Substation; confirmed in factorio-data 2.0.77 entities.lua)
| Pole | Supply area (tiles) | Wire reach (tiles) | Recipe | Unlock |
|---|---|---|---|---|
| Small electric pole | 5x5 | 7.5 | 2 copper cable + 1 wood -> 2 poles | Electronics (trigger) |
| Medium electric pole | 7x7 | 9 | 2 copper cable + 4 iron stick + 2 steel | Electric energy distribution 1 (120 x R+G) |
| Big electric pole | 4x4 | 32 | 4 copper cable + 8 iron stick + 5 steel | Electric energy distribution 1 |
| Substation | 18x18 | 18 | 5 advanced circuit + 6 copper cable + 10 steel | Electric energy distribution 2 (100 x R+G+B) |

A building is powered if at least one of its tiles is inside a supply area.

### Solar and accumulators (https://wiki.factorio.com/Solar_panel, /Accumulator, /Power_production)
- Solar panel: 60 kW in full daylight, 42 kW average over a day/night cycle (70% of peak), no pollution. Recipe: 5 copper plate + 15 electronic circuit + 5 steel, 10 s.
- Accumulator: stores 5 MJ, 300 kW in and out. Recipe: 5 battery + 2 iron plate, 10 s.
- Day cycle: day 12500 ticks, dusk 5000, night 2500, dawn 5000 (about 416.7 s total, roughly 7 minutes).
- Optimal ratio: 0.84 accumulators per solar panel = 21 accumulators : 25 solar panels, which carries about 1 MW around the clock (wiki: 23.8 panels + 20.2 accumulators per MW). "Close enough": 20 accumulators : 24 panels per MW.

## 5. Enemy system

Sources: https://wiki.factorio.com/Pollution, https://wiki.factorio.com/Enemies, https://wiki.factorio.com/Map_generator, and the game's own data in https://github.com/wube/factorio-data (base/prototypes/map-settings.lua and base/prototypes/entity/enemies.lua, tags 2.0.77 and 2.1.26).

### Pollution: produced, spread, absorbed
- Produced by working machines, per minute at full power: boiler 30, burner mining drill 12, electric mining drill 10, pumpjack 10, oil refinery 6, stone furnace 2, steel furnace 4, electric furnace 1, assembling machine 1/2/3 = 4/3/2, chemical plant 4, centrifuge 4. Solar panels, steam engines, labs, belts, inserters: none. Fires 0.3/min. Module "+x% pollution" multiplies with the energy multiplier.
- Stored per chunk (32x32 tiles), updated about once per second (wiki: every 64 ticks; the data file comment says the values are per 60 ticks).
- Spread: once a chunk holds at least 15 pollution, 2% of it flows to each of the 4 neighbouring chunks per update (diffusion_ratio 0.02, min_to_diffuse 15).
- Absorbed by: ground tiles (grass or dirt chunk about 1.1/min, desert/sand about 0.92/min, water about 1.5/min, concrete/stone path 0; values were raised roughly 2.5x in 2.0.7), trees (up to 0.001/s each = 0.06/min per healthy tree; above 60 pollution in a chunk trees get damaged, each damage event absorbs 10), and enemy spawners.

### Spawners turn pollution into attacks
- A spawner in a polluted chunk absorbs 20 + 1% of the chunk's pollution per update, until it holds more than 3x the price of the most expensive unit it can spawn at the current evolution.
- Each unit has a pollution price to join an attack: small biter 4, medium biter 20, big biter 80, behemoth biter 400; small spitter 4, medium spitter 12, big spitter 30, behemoth spitter 200. When the price is paid the spawner sends one of its units to a gathering point.
- Every 1 to 10 minutes (random; min_group_gathering_time 3600 ticks, max 36000 ticks) the gathered group attacks; it waits up to 2 more minutes for late members. Up to 30 groups can gather at once; max 200 units per group.
- Absorbed pollution does NOT make units; it only drafts them. Spawners keep making units for free regardless: up to 7 owned units each (won't spawn if 5+ friends are nearby), one every 6 s at 0 evolution down to 2.5 s at full evolution (spawning_cooldown 360 -> 150 ticks). These idle units defend the nest.
- So: no pollution reaching any nest = no attacks (only nest defence and expansion parties). More pollution reaching nests = bigger, more frequent attacks.

### What attackers target
- Attack groups head for the source of the pollution ("attempt to reach the source of pollution and destroy it", wiki Pollution page), i.e. polluting buildings.
- They path around obstacles if a route exists; if not, or if the detour is too long, they attack whatever blocks them (walls, pipes, belts).
- If they come near a military unit or structure (turret, player, etc.) they switch to attacking that first (wiki Enemies, Defense section).
- Idle nest units also attack anything that comes within range of the nest (vision distance 30 tiles; spawner calls for help within 50 tiles).

### Evolution factor (0 to 1, global, only goes up)
Default settings (identical in 2.0.77 and 2.1.26 data):

| Source | Raw increase | As a percentage | Scale |
|---|---|---|---|
| Time | 0.000004 per second | 0.0004% per second = 1.44% per hour (at evolution 0) | equal to 267 pollution per minute |
| Pollution PRODUCED (not what reaches nests; trees don't reduce it) | 0.0000009 per pollution unit | 0.09% per 1000 pollution | 10 boilers for 1 minute = 300 pollution = +0.027% |
| Each enemy spawner destroyed (worms don't count) | 0.002 | 0.2% | equal to 2222 pollution |

Each increase is multiplied by (1 - evolution)^2, so progress slows sharply: a nest kill gives +0.2% at evolution 0 but only +0.05% at evolution 0.5; the factor never truly reaches 1. Wiki equivalents: 10% evolution = 123k pollution or 7.7 h of pure time or 56 nests; 20% = 278k / 17.4 h / 125 nests; 50% = 1.11M / 69.4 h / 500 nests; 90% = 10M / 625 h / 4500 nests. In real games pollution is the main driver. The in-game /evolution command shows the split.

### Enemy types and when they appear
Unit stats (factorio-data 2.0.77 enemies.lua; damage from the wiki):

| Unit | Health | Attack | Pollution to join attack | First appears at evolution |
|---|---|---|---|---|
| Small biter | 15 | 7 physical, melee | 4 | 0 |
| Medium biter | 75 | 15 physical | 20 | above 0.2 |
| Big biter | 375 | 30 physical | 80 | above 0.5 |
| Behemoth biter | 3000 | 90 physical | 400 | above 0.9 |
| Small spitter | 10 | 12 acid on hit + acid puddle, ranged | 4 | above 0.25 |
| Medium spitter | 50 | 24 acid | 12 | above 0.4 |
| Big spitter | 200 | 36 acid | 30 | above 0.5 |
| Behemoth spitter | 1500 | 60 acid | 200 | above 0.9 |
| Small / medium / big / behemoth worm (static turret) | 200 / 500 / 1500 / 3000 | 36 / 48 / 72 / 96 acid on hit, long range | - | medium worms in new bases above 0.3, big above 0.5, behemoth above 0.9 |
| Biter spawner, spitter spawner | 350, scaling up to 3500 at max evolution | - | - | always |

Spawn weight curves (evolution, weight) - linear between points:
- Biter spawner: small biter (0, 0.3) -> (0.6, 0); medium biter (0.2, 0) -> (0.6, 0.3) -> (0.7, 0.1); big biter (0.5, 0) -> (1.0, 0.4); behemoth biter (0.9, 0) -> (1.0, 0.3).
- Spitter spawner: small biter (0, 0.3) -> (0.35, 0); small spitter (0.25, 0) -> (0.5, 0.3) -> (0.7, 0); medium spitter (0.4, 0) -> (0.7, 0.3) -> (0.9, 0.1); big spitter (0.5, 0) -> (1.0, 0.4); behemoth spitter (0.9, 0) -> (1.0, 0.3).

### Expansion parties
- Enabled by default. On a timer, a group of units from nearby spawners walks to a free chunk near existing nests; on arrival each unit dies and becomes a spawner or a worm. Not driven by pollution. Player buildings nearby lower a chunk's score (even one pipe counts as "populated").
- NUMBERS CONFLICT between game versions:
  - 2.0.77 data: cooldown between attempts 4 to 60 minutes (shorter as evolution rises), group size 5 to 20 scaled by evolution, target up to 7 chunks from existing bases.
  - 2.1.26 data (newer): cooldown 10 to 60 minutes, group size random 5 to 10 multiplied by 8^evolution (so 5-10 at start, 40-80 at full evolution), target 3 to 5 chunks from existing spawners.
  - The wiki text currently mixes the two ("every 10 to 60 minutes", "5 to 20 enemy units", "3-5 chunks").
- Cooldown formula (both versions): lerp(max, min, -e^2 + 2e), where e = evolution.
- Peaceful mode also disables expansion.

### Grace period at the start
- There is NO timed peace period by default. Peaceful mode is off by default (wiki Map generator: "peaceful mode is disabled").
- The early safety comes from three things: (1) the starting area, a roughly circular zone around spawn with no enemy bases (size is a map setting; Death World preset uses 75%); (2) evolution starts at 0, so only small biters exist; (3) attacks only start when the pollution cloud physically reaches a nest and that nest has absorbed enough.
- Options: "Peaceful mode" (enemies never attack first, no expansion) and "No enemies" (nests exist but spawn nothing). Death World preset for comparison: time factor 0.00002 (5x), pollution factor 12 (vs 9), absorption and attack cost halved, 200% base frequency and size.

## 6. Not verified / caveats

1. Freeplay starting inventory (8 iron plate, 1 wood, pistol, 10 firearm magazines, 1 burner mining drill, 1 stone furnace; ship 8 magazines; debris 8 iron plates). Written from memory. Tried: wiki Player, Game_modes_and_options, Tutorial:Quick_start_guide, a "Freeplay" page (404), "Crash_site" page, wiki search API (returned nothing), and the factorio-data repo at tags 2.0.77 / 2.0.7 / 1.1.110 / 1.0.0 (the freeplay scenario script is not published there). Only "starts with 1 burner mining drill and one stone furnace" is confirmed by the wiki.
2. The "1 offshore pump : 20 boilers : 40 engines" ratio asked for is the 1.1 value; I state that from memory. The 2.0 wiki gives 1 : 200 : 400 and that is what the 2.0 numbers (1200 water/s pump, 6 water/s boiler) produce.
3. The list of differences from 1.1 (section 1.9) is from memory; no 1.1 data source was fetched.
4. Pollution update interval: wiki says every 64 ticks, the data file comment says values are per 60 ticks. Not resolved.
5. Enemy expansion numbers differ between 2.0.77 and 2.1.26 data and the wiki mixes them; both are given. Whether the tech tree itself changed in 2.1 was not checked (the table is 2.0.77).
6. "Proportional slowdown" under low power is the wiki's wording; I did not find or test exact behaviour per machine type (for example that laser turrets and inserters behave slightly differently). The brownout "death spiral" remark is my own note.
7. Per-tier "which capability it forces" (section 2) and the lab-hours summary (section 1) are my derivations from the data, not sourced statements.
8. Worm and biter damage values and the evolution equivalence table (hours / nests / pollution per %) are from the wiki only; biter/spitter health, pollution prices and spawn curves were confirmed in the game data. Worm spawn thresholds (0.3 / 0.5 / 0.9) are wiki only.
9. Inserter items-per-second figures are community measurements on the wiki (2.0.26), not game-data constants.
10. factorio-tech-tree.com is a third-party site; its data claims to be a 2.0.77 game dump. I spot-checked recipes and science pack unlocks against official data but did not cross-check all 196 rows against the wiki's technology pages.
