# Create mod: Mechanical Crafting and Sequenced Assembly

Fact sheet for design reference. Researched 2026-12-07.

**Version checked:** Create 6.0.8 source, branch `mc1.20.1/dev` (Minecraft 1.20.1). The same 3 sequenced and 4 mechanical recipe files exist on `mc1.21.1/dev`. Older recipes (Flywheel, Furnace Engine) are from branch `mc1.16/dev` (Create 0.3.x).

How to read the confidence marks:
- **[code]** = read directly from the mod's source or recipe JSON on GitHub.
- **[wiki]** = from the Create fandom wiki, not checked against code.
- Section 6 lists what is not verified.

---

## 1. Mechanical Crafting

### What it is
- A **Mechanical Crafter** is a one-block machine that holds **one item** in its front slot. Many of them placed side by side on a wall form one big crafting grid. [code][wiki]
- It is made from Electron Tube + Brass Casing + Crafting Table, and one craft gives **3 crafters**. [code]
- It can do any normal crafting-table recipe (config `allowRegularCraftingInCrafter`, default on) plus the special "mechanical crafting" recipes that only it can do. [code]

### Building the grid
- **Max recipe size: 9 x 9.** The mod raises the game's shaped-recipe limit with `ShapedRecipe.setCraftingSize(9, 9)`. [code] The largest recipe in the base mod is 5 x 5 (Crushing Wheel).
- Every crafter has an **arrow** on its face. A wrench turns the arrow. The arrow says which neighbour it passes its item to. [wiki]
- All arrows must join into **one single exit**. The last crafter points out of the grid, into a chest, a belt, or the open air (the item then drops on the ground). [code][wiki]
- If the paths form a loop, nothing starts. [code]

### How items get in
- **By hand:** right-click the front. [wiki]
- **Funnels, hoppers, chutes:** on the back, sides, and (since 0.3.1) the front. [wiki]
- **Mechanical Arms:** the crafter is a registered arm target (`crafter` interaction point). [code]
- **Belts** feed through a funnel; the crafter can also push its *output* straight onto a belt. [code]
- **Shared input:** a wrench on the back or side joins neighbour crafters into one shared inventory. Items put in at one point then fill the joined slots top to bottom, left to right. This is how a ring of 16 identical items is fed from one hopper. [wiki]

### Trigger and power
- Needs rotation. **Stress cost: 2 SU per RPM, per crafter.** No minimum speed. [code]
- Only one crafter needs a cogwheel; crafters pass rotation to each other. [wiki]
- **Auto start:** the moment every crafter in the grid holds an item or a slot cover. [code]
- **Forced start:** a redstone pulse starts the craft with empty slots, as long as at least one crafter holds an item. [code]

### The assembly animation
- Each crafter pushes its item along its arrow into the next crafter. Items pile up and travel together down the chain until everything sits in the last crafter. There is a click sound per hand-over; the pitch rises as the pile grows. [code]
- The last crafter then shakes with particles for a moment, and the pile turns into the product. [code]
- **Timing** [code for the constants, wiki for the formula]:
  - speed `s` = RPM, clamped to 4..250 (so going above 250 RPM gives nothing)
  - each hand-over costs about `1000 / s` ticks; the final craft costs `2000 / s` ticks
  - wiki formula: `ticks = floor(2000/s) + floor(500/s) + 2 + (floor(max(100, s+1)/s) + floor(1000/s) + 2) x (longest chain - 1)`
  - examples from the wiki table, longest chain of 3 crafters: **87 s at 4 RPM, 11 s at 32 RPM, 3 s at 128 RPM, 2 s at 256 RPM**

### Covering / skipping slots
- A **Crafter Slot Cover** (3 brass nuggets) is placed on a crafter to mark it as "empty on purpose". The grid then auto-starts without that slot, so no redstone is needed. [code][wiki]
- Covered crafters still pass items along the chain and can still link shared inventories. The cover does not move. [wiki]
- A crafter cannot be covered while it holds an item. [wiki]

### Wrong pattern
- The grid **still runs the whole animation**. When the pile reaches the last crafter and no recipe matches, **all items are thrown out into the world** unchanged. Nothing is lost; the player picks them up and tries again. [code: `ejectWholeGrid()`]
- Some recipes set `acceptMirrored: false` (Crushing Wheel, Extendo Grip), so a left-right flipped layout fails. [code]

### Real recipes

| Item | Grid | Ingredients | Output | Mirror OK | Version |
|---|---|---|---|---|---|
| **Crushing Wheel** | 5 x 5 with the 4 corners empty = 21 slots | 16 Andesite Alloy, 4 Planks, 1 Stone | 2 | no | current |
| **Extendo Grip** | 3 wide x 5 tall, 9 slots | 1 Brass Ingot, 1 Precision Mechanism, 6 Sticks, 1 Brass Hand | 1 | no | current |
| **Potato Cannon** | 5 wide x 2 tall, 7 slots | 1 Andesite Alloy, 1 Precision Mechanism, 3 Fluid Pipes, 2 Copper Ingots | 1 | yes | current |
| **Wand of Symmetry** | 3 wide x 5 tall, 7 slots | 3 Glass, 1 Ender Pearl, 1 Precision Mechanism, 1 Brass Ingot, 1 Obsidian | 1 | yes | current |
| Flywheel | 3 x 3, 9 slots | 8 Brass Ingots, 1 Brass Casing | 1 | yes | 0.3.x only |
| Furnace Engine | 3 x 3, 9 slots | 5 Brass Sheets, 2 Brass Ingots, 1 Brass Casing, 1 Piston | 1 | yes | 0.3.x only |

Patterns (current version) [code]:
```
Crushing Wheel      Extendo Grip    Potato Cannon    Wand of Symmetry
 . A A A .             L            L R S S S           G
 A A P A A             R            C C               G E G
 A P S P A           S S S                              P
 A A P A A           S S S                              B
 . A A A .             H                                O
```

**Not mechanical crafting** (plain crafting table) [code]: Rotation Speed Controller (1 Precision Mechanism over 1 Brass Casing), Mechanical Arm, Train Controls, Factory Gauge.

**Hand-fed or automated in practice:**
- All four current recipes are one-off or few-off items (a player needs 2 Crushing Wheels per crusher, one Extendo Grip, one Potato Cannon, one Wand). Players normally build the grid once, **fill it by hand**, and often tear it down after. The wiki's own Crushing Wheel guide is a hand/hopper-fed setup.
- Crushing Wheel is the one most often semi-automated, because 16 of its 21 slots are the same item and can be fed from one hopper through a shared input.
- Full automation of crafter grids is mostly seen for *normal* recipes in bulk, or in modpacks that add many big mechanical-crafting recipes. (This sentence is general community knowledge, not from a cited source.)

Sources:
- https://github.com/Creators-of-Create/Create/tree/mc1.20.1/dev/src/generated/resources/data/create/recipes/mechanical_crafting
- https://github.com/Creators-of-Create/Create/tree/mc1.16/dev/src/generated/resources/data/create/recipes/mechanical_crafting
- https://github.com/Creators-of-Create/Create/blob/mc1.20.1/dev/src/main/java/com/simibubi/create/content/kinetics/crafter/MechanicalCrafterBlockEntity.java
- https://github.com/Creators-of-Create/Create/blob/mc1.20.1/dev/src/main/java/com/simibubi/create/content/kinetics/crafter/RecipeGridHandler.java
- https://github.com/Creators-of-Create/Create/blob/mc1.20.1/dev/src/main/java/com/simibubi/create/AllRecipeTypes.java (9 x 9 limit)
- https://github.com/Creators-of-Create/Create/blob/mc1.20.1/dev/src/main/java/com/simibubi/create/AllBlocks.java (stress values)
- https://create.fandom.com/wiki/Mechanical_Crafter
- https://create.fandom.com/wiki/Crafter_Slot_Cover
- https://create.fandom.com/wiki/Crushing_Wheel

---

## 2. Sequenced Assembly

### How it works
- A recipe has: a **starting item**, a **transitional item** (the "incomplete" version), a fixed **list of steps**, a **loop count**, and a **weighted result table**. [code]
- Step types in the mod: **deploying** (a Deployer presses an item onto it), **pressing** (Mechanical Press), **cutting** (Mechanical Saw), **filling** (a Spout pours fluid on it). The base recipes only use deploying, pressing and filling. [code]
- The item sits on a belt or depot under the station. The first step turns the starting item into the incomplete item. Each correct step moves it forward by one. [code][wiki]
- Total steps = steps in the list x loops. After the last one, the item rolls on the result table and becomes the result. [code]

### How progress is stored and shown
- Stored **on the item itself** as data: the recipe id, a step counter (`Step`), and a 0..1 `Progress` value = step / total. [code]
- So a half-built item can be picked up, stored in a chest, carried around and finished later, even on another machine line.
- The tooltip shows "Recipe Sequence", "Progress: 7/15", "Next: Deploy Large Cogwheel", then the steps that follow. [code]
- The recipe viewer shows the steps with "Repeat Sequence 5 Times" and a "Random salvage" slot with the odds. [code: language file]
- The icon of an incomplete item shows a progress bar (not checked in code, see section 6).

### Wrong step
- **Nothing happens.** A station only acts on an incomplete item if its type matches the item's *next* step (and, for a Deployer, if it holds the right item). Otherwise the item just passes by, with its progress untouched. There is no penalty and no reset. [code: recipe lookup in `SequencedAssemblyRecipe.getRecipe`]
- The practical failure is a **jam**: an item that missed a step circles or stops and blocks the line.

### The random result
- Roll = random number x total weight, walk down the list. A result with no chance written has weight 1. [code]

### Exact recipes (all three in the base mod) [code]

**Precision Mechanism** - start: 1 Golden Sheet - **5 loops** of 3 steps = **15 steps**
1. Deploy Cogwheel
2. Deploy Large Cogwheel
3. Deploy Iron Nugget

Cost per attempt: 1 Golden Sheet + 5 Cogwheels + 5 Large Cogwheels + 5 Iron Nuggets.

| Result | Weight | Chance |
|---|---|---|
| **Precision Mechanism** | 120 | **80.00%** |
| Golden Sheet | 8 | 5.33% |
| Andesite Alloy | 8 | 5.33% |
| Cogwheel | 5 | 3.33% |
| Gold Nugget | 3 | 2.00% |
| Shaft | 2 | 1.33% |
| Crushed Raw Gold | 2 | 1.33% |
| Iron Ingot | 1 | 0.67% |
| Clock | 1 | 0.67% |
| Total | 150 | 100% |

- **Success = 120 / 150 = 80%. Failure = 20%**, and the junk is worth far less than what went in.
- Average real cost per mechanism = 1.25 attempts: 1.25 Golden Sheets, 6.25 Cogwheels, 6.25 Large Cogwheels, 6.25 Iron Nuggets.
- Chance of 2 fails in a row = 4%. Chance of 16 straight successes = 2.8% (the mod's own test relied on this).
- Note: the wiki's Sequenced Assembly page lists Gold Nugget at 1.3%; the recipe file says weight 3 = 2.0%. The Precision Mechanism wiki page has it right.

**Sturdy Sheet** - start: 1 Powdered Obsidian - **1 loop**, 3 steps - **100%**
1. Spout 500 mB Lava (half a bucket)
2. Press
3. Press

**Train Track** - start: 1 "sleeper" slab (stone, smooth stone or andesite slab per the wiki) - **1 loop**, 3 steps - **100%**
1. Deploy Iron Nugget or Zinc Nugget
2. Deploy Iron Nugget or Zinc Nugget
3. Press

So only the Precision Mechanism has random failure and only it uses loops. No base recipe uses the saw (cutting) step.

Stress cost of the stations [code]: Deployer 4 SU per RPM, Mechanical Press 8, Mechanical Saw 4, Mechanical Arm 2. The Spout needs no rotation.

Sources:
- https://github.com/Creators-of-Create/Create/blob/mc1.20.1/dev/src/generated/resources/data/create/recipes/sequenced_assembly/precision_mechanism.json
- https://github.com/Creators-of-Create/Create/blob/mc1.20.1/dev/src/generated/resources/data/create/recipes/sequenced_assembly/sturdy_sheet.json
- https://github.com/Creators-of-Create/Create/blob/mc1.20.1/dev/src/generated/resources/data/create/recipes/sequenced_assembly/track.json
- https://github.com/Creators-of-Create/Create/blob/mc1.20.1/dev/src/main/java/com/simibubi/create/content/processing/sequenced/SequencedAssemblyRecipe.java
- https://github.com/Creators-of-Create/Create/pull/10164 (the 2.8% note)
- https://create.fandom.com/wiki/Sequenced_Assembly
- https://create.fandom.com/wiki/Precision_Mechanism

---

## 3. How players automate each

**Sequenced assembly: two usual layouts**
- **Belt loop (compact):** one set of stations, for the Precision Mechanism 3 Deployers in a row over a belt. The belt end feeds back to the belt start, so the item goes round 5 times. A filter at the exit lets only finished items (and junk) leave; incomplete items go round again. Cheap in machines, slower, and it jams if too many sheets are put in at once (one community build warns not to load more than 20 gold sheets).
- **Straight line (fast):** every step gets its own station: 15 Deployers in a row for the Precision Mechanism. No loop logic, one item behind another, much higher output, much more stress and brass.
- **Smallest version:** one depot with Deployers around it, or the player holding the items and doing it by hand. Common for the very first mechanism.
- Each Deployer is kept stocked with its one item by a funnel or hopper behind it. Deployers that should only hold one item type use a filter.
- A sorter at the end sends junk to a separate chest. Some builds feed the Golden Sheet junk back in.
- Sturdy Sheet and Track are short straight lines: Spout, Press, Press / Deployer, Deployer, Press.

**Mechanical crafting**
- Build the wall of crafters, set arrows to one exit, power one of them with a cogwheel.
- Join same-item slots into shared inputs with the wrench, one hopper or funnel per item type.
- Put slot covers on the gaps so it auto-starts when full; point the exit into a chest or onto a belt.

Sources:
- https://create.fandom.com/wiki/Sequenced_Assembly
- https://create.fandom.com/wiki/Mechanical_Crafter
- https://createmod.com/schematics/precision-mechanism-farm-l and https://createmod.com/schematics/precision-mechanism-assembler-mk2 (community schematic pages; read only through search summaries, the site blocked direct reading)
- https://www.mc-mod.net/how-to-set-up-create-s-sequenced-assembly-system/

---

## 4. What they gate in the progression

**Precision Mechanism (sequenced assembly, 80%)** is the gate into the late brass tier. Needed for [code]:
- **Mechanical Arm** (1 per arm) - the main late-game item mover
- **Rotation Speed Controller** (1 each) - exact speed control
- **Train Controls** (1 each) - needed to drive a train
- **Factory Gauge** (1 mechanism + 1 Stock Link gives 2) - the 6.0 logistics/auto-request system
- **Extendo Grip, Potato Cannon, Wand of Symmetry** - player tools, and each of these *also* needs the mechanical crafter

**Sturdy Sheet (sequenced, 100%)** gates trains [wiki + code]:
- Train Casing (Sturdy Sheet applied to a Brass Casing), which goes into Train Controls and other train parts
- Train Schedule (Sturdy Sheet + Paper gives 4)

**Train Track (sequenced, 100%)** is a bulk item: players need hundreds, so it is the one sequenced recipe that is nearly always automated.

**Mechanical Crafting** gates:
- **Crushing Wheels** - the big one. They open ore doubling at scale and most bulk processing.
- The three player tools above.
- In 0.3.x also the Flywheel and Furnace Engine (the old power source), since removed.

Shape of the gating: the mechanical crafter itself needs brass and an Electron Tube, so both systems sit at the start of the brass tier. Sequenced assembly is "the thing you must do many times" (arms, tracks). Mechanical crafting is "the big one-time build" (crushing wheels, tools).

Sources: recipe files under https://github.com/Creators-of-Create/Create/tree/mc1.20.1/dev/src/generated/resources/data/create/recipes (crafting/kinetics/mechanical_arm.json, rotation_speed_controller.json, controls.json, crafting/logistics/factory_gauge.json, item_application/railway_casing.json), https://create.fandom.com/wiki/Precision_Mechanism, https://create.fandom.com/wiki/Sturdy_Sheet

---

## 5. What players say

**Sequenced assembly / the 20% failure**
- **Frustrating: it feels out of place.** A GitHub request to make the chance configurable says it is the only process in the mod with a flat random fail, with no way to get the lost inputs back, and that this is "considerably annoying". A commenter adds that 20% is high once you think about fails in a row. The request was closed without a config option; the answer given was "use a datapack". https://github.com/Creators-of-Create/Create/issues/4916
- **Frustrating enough that people mod it out.** A datapack "No Precision Mechanism Junk" exists only to remove the junk results (about 1,300 downloads); its author's reason is getting a cogwheel instead of the mechanism needed for a speed controller. https://modrinth.com/datapack/no-precision-mechanism-junk
- **The pain is worst when hand-making the first one.** By hand, a fail costs 15 manual steps. On an automated line the 20% is just a lower yield plus a junk chest. Community builds advertise junk sorting and auto-retry as features. https://createmod.com/schematics/precision-mechanism-factory-fully-automated (via search summary)
- **Feels good: watching the line.** Guides describe the belt moving under a row of deployers as the "magic" of the system; the precision-mechanism line is one of the most shared builds on the schematic site (many pages for it alone). https://www.mc-mod.net/how-to-set-up-create-s-sequenced-assembly-system/ and https://createmod.com/schematics/precision-mechanism

**Mechanical crafting**
- **Feels good:** a wrong layout costs nothing (items are thrown back), and the items sliding together with rising clicks is a clear, readable payoff. (From the code and wiki behaviour; I found no quotable player source.)
- **Frustrating:** arrow directions are fiddly. The wiki's Crushing Wheel guide warns that the arrow directions are critical "or it may not work", and it is slow at low speed (over a minute per craft at 4 RPM). https://create.fandom.com/wiki/Crushing_Wheel and https://create.fandom.com/wiki/Mechanical_Crafter

---

## 6. Not verified

- **Reddit could not be read** (blocked for the tools used). Player opinion in section 5 rests on one GitHub issue with 6 comments, one datapack page, one guide and schematic-site summaries. It is thin. The mechanical-crafting "feels good" bullet has no player source.
- **createmod.com schematic pages** returned 403; what is said about them (20-sheet jam warning, loop vs double line, junk chest, 80% note) comes from search-result summaries only.
- **wiki.createmod.net** (the official new wiki) was not reached: the page URL tried returned 404. Wiki facts come from create.fandom.com.
- **Physical grid limit:** 9 x 9 is the recipe size limit in code. Whether a larger wall of crafters is refused or simply never matches was not tested.
- **Wrong step = nothing happens** is read from the recipe lookup code, not tested in game. A modpack could add a normal recipe that accepts an incomplete item, which would change this.
- **Progress bar on the incomplete item's icon:** commonly known, not checked in code. The tooltip text is checked.
- **Deployer behaviour details** (how it holds stock, filters) and the "depot with deployers around it" layout come from general knowledge of the mod, not a cited source.
- **Sleeper slab list** for Train Track (stone, smooth stone, andesite) is from the wiki; the `create:sleepers` tag was not opened.
- **"Hand-fed vs automated in practice"** is a judgement from recipe counts and the wiki guides, not from player data.
- **Extendo Grip / Wand pattern centring:** short rows ("L", "R", "H") are shown centred as on the wiki; the code that centres uneven rows was not read.
- The crafter timing formula is the wiki's; only its constants (1000, 2000, clamp 4..250) were confirmed in code.
- Fabric port and Create 0.5.x numbers were not compared; the precision mechanism weights are the same on `mc1.18/dev` per the linked GitHub issue comment, which also quotes 80/20.
