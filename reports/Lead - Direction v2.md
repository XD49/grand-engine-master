# Direction v2 (Lead, for the director to judge)
Sun 6 Dec 2026. **PROPOSAL. Nothing here is approved, and no department works on it yet.**
It follows the director's talk of tonight after he replayed Factorio (his play notes: 16 steps, in his Google Sheet).

Source note: sections 2 to 5 are written from what I know of Factorio's base game (no Space Age). I have not yet checked the costs and the order against factorio-tech-tree.com line by line. That check is the first job of the next page (section 11).

## 1. The game in five lines
1. You build a factory the Factorio way: every machine you build removes something that annoyed you a minute ago, and "too slow" is always answered by "build more".
2. The bigger and smokier the factory, the harder the world hits it. That pressure is Factorio's and we keep it.
3. The fighting is ours: third person, hordes, Helldivers-style expeditions to clear the nests that block the next ore field.
4. The factory feeds the fight: ammunition, weapons, armour, vehicles and call-in capsules all come off your own lines.
5. Revving is the call-in: in the field, under attack, you rev to bring a capsule down.

## 2. Why Factorio feels the way it does
I see five rules working together. Break one and the feeling goes.

| Rule | What it means | Where we break it today |
|---|---|---|
| **A. Annoyance, then the fix** | You do a job by hand until it hurts, then you get the machine that does it. Drill = no hand mining. Inserter = no hand feeding. Belt = no walking. Assembler = no hand crafting | The Engine does the smelting for you from minute one, so you never feel the need |
| **B. Scale by count** | Any machine can be built again. One is slow, so you build twenty. Then twenty need more ore, so you build more drills. The need travels down the chain | One Engine, one smelter. Speed comes only from upgrades |
| **C. Each fix makes the next need** | Twenty smelters need a belt. A belt line needs inserters. Inserters need gears. Gears by hand hurt, so you want the assembler. The assembler needs power. Power needs water, pipes, coal | Our chain is short and mostly ends at the Engine |
| **D. Research is paid in things you must mass-produce** | Each science pack is made of parts that force a new skill: red = plates and gears; green = inserters and belts (automate the logistics parts themselves); grey = ammunition and walls; blue = oil, plastic, engines. The tree paces itself | Our stages ask for bars, not for a new skill each time |
| **E. Growth draws the enemy** | Smoke from the factory spreads; nests that breathe it send attacks at what smokes. More factory = more attacks, so defence must also scale by count | Our raids run on a clock |

About how they made it: I cannot confirm the "play two weeks, list what annoys, code two weeks" story from memory. But the tree reads as if it was made that way, and it is a good method for us whatever its origin (section 10).

## 3. Your three questions
### 3.1 Underground belt
It must come in, and early. Without it a belt can never cross another belt, so every layout dies at the first crossing. In Factorio it arrives with the splitter in the first logistics research, paid with the first science pack only. **Lean: belt, underground belt and splitter are one set; build all three before anything new.**

### 3.2 Does the belt need two sides?
What two lanes give in Factorio:
- **Two items on one belt.** Coal on one side and ore on the other feeds a whole row of smelters. That is exactly your step 15 ("bring iron and coal together"). Later, iron and copper share a belt into the assemblers.
- **Half the belts.** Layouts stay narrow enough to fit between machines.
- **Small puzzles.** Which side an inserter drops on, feeding a belt from the side, keeping both sides even.

With one lane:
- Every mixed feed needs two belts, or items in a mixed row that can jam.
- The smelter row gets a belt on each side plus an output belt, so every build is wider.
- We lose the side tricks. We gain a belt that is easier to read in third person and easier to code.

**Lean: copy two lanes.** It is part of how the first real build looks and works, and you asked to understand Factorio before we twist it. Cost: a real change in the belt code; not sized yet.

### 3.3 Power: heat instead of electricity
What electricity does in Factorio, and what heat must also do:

| Factorio | What it gives | Our heat version |
|---|---|---|
| Boiler + steam engine, burning coal | Power is something you produce, and it eats fuel | Heat sources burning coal |
| Every machine draws power | More factory = more power needed = more fuel = more drills | Every building draws heat |
| Too little power = everything slows together | A visible, fair punishment that you fix by building more | Too little heat = the yard runs cold and slow (we already have the cold look and the half-speed rule) |
| Power poles you place yourself | Distribution is a small building job everywhere | Ground Shafts carry warmth |
| Later: solar, batteries, nuclear | Power has its own upgrade path | Better fuels (already locked: pressed coal, pitch blend, crater fuel) |

One warning: if the Engine is the only heat source, we break rule B again. **Lean: the Engine is the first heat source, enough for about the first 20 minutes. After that you build more heat plants yourself, as many as you need.** "Anywhere warm enough, the building runs" stays true and becomes a system instead of one circle.

## 4. Factorio's base progression, as a pattern
This is the pattern we follow step by step, with our own machines and names. (I will not copy their items, names or recipes one to one: that would be their game. The order, the kind of problem at each step and the cost ramp are what carry the feeling.)

| Tier | You are annoyed by | You get | New need it creates |
|---|---|---|---|
| **0. By hand** (minutes 0-10) | Mining and feeding by hand | Stone smelter, burner drill, burner inserter, chest | Lots of plates; coal for everything |
| **1. First power** (10-30) | Refuelling burners; crafting gears by hand | Water + boiler + engine, poles, electric drill and inserter, lab, first science pack by hand | A steady stream of plates and gears |
| **2. First automation** (30-90) | Hand crafting; carrying things | Assembler, long inserter, belts + underground + splitter, turret and wall, second science pack | Many different parts at once; a real layout |
| **3. Steel and war** (1.5-4 h) | Slow everything; bites on the walls | Steel, faster inserter and belt, better assembler, grey science (ammunition, grenades, walls), car, trains, better guns and armour | Far ore fields; nests in the way |
| **4. Oil** (4-10 h) | Hand building big areas; weak weapons | Oil, plastic, advanced circuits, blue science, flamethrower, tank, robots that build for you, modules | Huge volumes; a main supply line |
| **5. End game** (10 h+) | Volume | Purple and yellow science, speed towers, nuclear, artillery, rocket | The rocket: one giant order that needs the whole factory |

Our frame says the factory is about 4 times shorter than Factorio. That means fewer steps inside each tier, not skipping a tier.

## 5. What we can change, and what we cannot
**Cannot change, or the feeling goes:**
- Every production machine can be built again and again (rule B). This includes the smelter and the heat source.
- You do each job by hand first, then get the machine (rule A).
- Belt + underground belt + splitter + inserter as one working set.
- Recipes with in-between parts and ratios (gears, wire, circuits), so one line feeds another.
- Research paid with packs that each force a new production skill (rule D).
- Power as a demand that grows with the factory, with a visible slow-down.
- The factory's growth is what brings the attacks (rule E), and defence scales by count.
- The machine window always shows what can go in; the product icon shows on the machine (your notes).

**Can change freely:**
- All names, art, story and the world.
- The whole fighting side: third person, hordes, expeditions, call-ins.
- Electricity becomes heat.
- Oil becomes something of ours and simpler.
- Length: fewer steps per tier.
- What the end goal is (not a rocket).
- Trains, robots and circuit networks can come late or never.

**Unsure, needs a test:** one belt lane or two (lean two); how much hand crafting stays.

## 6. The fight layer
- **At home:** attacks follow the factory's smoke and noise, Factorio-style, not a clock. Every enemy attacks buildings (locked today). Turrets, walls and ammunition lines scale by count.
- **Expeditions:** the next ore field has a nest on it. You go out in third person and clear it. This replaces Factorio's own nest clearing, where their fighting is weakest.
- **The factory arms you:** each tier's war research gives a weapon, armour or vehicle you then mass-produce.
- **Call-ins:** capsules you built at home (ammunition, a turret, a vehicle, a heavy strike) come down where you rev for them.
- The Siphon work, the pack behaviour and the enemy rule book all carry over.

## 7. The Engine
Why revving has not felt good, in my view: its reward is a number going up. Nothing arrives.
- **Proposal:** the Engine is the launcher. The factory fills it with capsules. In the field you rev a small unit to call one down; a clean rev brings it faster or bigger, a bad rev delays it while the horde closes in.
- At home it is also the first heat source (3.3).
- **It stops being the smelter**, and it is no longer in the production chain.
- **The test:** one expedition with a call-in. If revving for a capsule is not fun there, we drop the Engine and keep everything else. Nothing in sections 1 to 6 depends on it.

## 8. What happens to what we have
| Keeps | Changes | On hold or dropped |
|---|---|---|
| The rebuilt simulation, drills, belts, inserters, chests, forge, assembler, lab, walls | Belts (two lanes, underground, splitter); the tech tree; the tutorial; raids (from a clock to smoke) | The Engine as smelter and its tray layout; the three Engine face trays; the stage goals as they are |
| Third person, fight code, Siphons, pack behaviour, enemy rule book | The cold and warm-ring rules become the heat power system | The final push and the ending as written (they hang on the Engine; revisit after the test) |
| HUD work, sounds, art method | Story v07: the world and tone can stay; the Engine's part needs a new pass | |

Not sized: I do not know yet how many days this is.

## 9. The new Milestone 1: "the first 30 minutes feel like Factorio"
One fun check, taken from your own notes:
1. Hand mine coal, ore and stone. Build a stone smelter by hand.
2. One smelter is too slow: build more. Place a burner drill facing a smelter and see the first automation.
3. Two drills facing each other feed themselves. Inserters take over the feeding.
4. Belts bring coal and ore together into a smelter row, with an underground belt at the first crossing.
5. The first research finishes and pulls you into the tree. Heat power arrives; you stop refuelling by hand.
6. The smoke brings the first small attack on the buildings.

Passed when you play it and want to keep playing. No Engine needed for this check; the Engine call-in is the check after it.

## 10. How we work from here
Adopt the loop you described: build the base, play it, list what annoys, fix that, repeat. You and Playtester PC1 play; the annoyance list decides the next jobs, and the things that annoy most become the next unlocks. I hold the tech tree as one page, and I say for every change whether it is safe or breaks one of the five rules.

## 11. What I need from you
1. **Direction:** is this the game (sections 1, 6)? Yes / change.
2. **Belts:** two lanes, yes or no (3.2).
3. **Power:** heat with buildable heat plants, the Engine only the first one (3.3)?
4. **Engine:** launcher and call-in, with the drop rule if the test fails (7)?
5. **Next page:** on your yes I write the tech tree page: Factorio's base tree checked against the site, each step mapped to our own machine, tiers 0 to 2 in full detail, tiers 3 to 5 as an outline.
