# PROCESS-PREP-1: how materials are processed

29 Dec 2026. Facts and structure only. No new design, no recommendation. Nothing was run.

## 1. What this page shows
- **The first half of the chain is decided:** wood, wreck metal, cloth and ammo. The molten metal shape is decided too (29 Dec).
- **The middle is thin.** A "smelter tier" is said, but nobody has named how it is built, its fuel, the mould, or what plank, plate and bar are for.
- **In code there is no processing place at all.** What exists is hand work: chop, split, shave, break a plate, craft at a bench.
- **Almost every step in code starts from a key, a mouse button or his hands.** Only burning, drying and snow run without him.
- **Two points look open in the notes but were settled on the board on 24 Dec:** what coal does at home, and that the pickaxe needs a machine part.

**How to read it**

- **HIS** = the director's words or yes. **LEAD** = proposal or stand-in. **SYS** = Systems' proposal page. **CODE** = only in code.
- Notes are in `origin/main:reports/shared-memory/`. "Log, add N" = from the log `park-12-12-early.md`, entry 365 add N.
- `DECISIONS.md` is in `reports/qa/`. `SYS-…` and `CRAFT-1.md` pages are in `reports/systems/`.
- **[S]** = `origin/survival/sleeper-1` (3ef998a2c). **[C]** = `origin/survival/craft-slice-1` (8ac2f858c, behind the switch `craft.on`). Paths are under `GrandEngine/Assets/_Survival/`.
- **[W]** = `survival/craft-weight-1`, a page of 29 Dec. Nothing in it is built yet.
- "Tier" = the ladder of 16 Dec, T0 to T6 (`crafting-mechanic-12-16.md`). "Not in ladder" = the ladder does not name it.

## 2. The chain so far
### Wood

| Material | Comes from | Becomes | Place | Tier | Who said it | In the game now |
|---|---|---|---|---|---|---|
| **Stick** | Ground; burnt thin trees by hand; a log split lengthwise | Axe, walls, floors, kindling, pickaxe | In the hands; bench | T0, T1 | HIS (design approved): "Stick = the gold standard of wood" (`wood-and-building-rules-12-18.md`, 18 Dec). Counted, no kg in recipes (`weight-units-and-kilos.md`, 29 Dec) | Yes. [S] `Loop/LoopWood.cs:100`, `Loop/LoopCraft.cs:126` |
| **Kindling** | Twigs, reeds, bark, grass; a shaved stick | Fire starter | In the hands | T0 | HIS: "agree, let's go with that first" (`item-sheet-decisions.md`, 16 Dec) | Yes. [S] `Loop/LoopWood.cs:140` |
| **Log** | A tree cut up; fallen wood | Sticks, planks, bench, sledge, fuel | Tree, bench, sawing place | T2 | HIS: "we call it log and how many kg each have" (`weight-units-and-kilos.md`, 29 Dec) | Yes, but recipes count logs, not kg. [S] `Loop/LoopCraft.cs:377` |
| **Round** | A log cut across | Fuel; split into 6 | On the ground, axe | T2 | HIS (design approved): "Cut across into rounds = fire fuel only." (`wood-and-building-rules-12-18.md`, 18 Dec) | Yes. [S] `FireScene/WoodAxe.cs:331` |
| **Trunk** | Big tree; fallen giant | Logs; or whole, for the biggest builds | Needs the sledge | T2 (sledge), T3 (builds) | HIS idea, Lead confirmed: "the trunk is gated by the sledge (too heavy for the arms)" (`crafting-mechanic-12-16.md`, 16 Dec) | Part. A felled tree is cut up. No trunk recipe found |
| **Plank** | Logs, by weight | **Not decided** | "sawing place" | Not in ladder | HIS on the step: "i like both your idea" (`molten-metal-and-stolen-machines.md`, 29 Dec). LEAD: 80 % of the weight (log, add 685) | No |
| **Charcoal** | Snow on burning wood | "to burn iron"; use not worked out | In a fire | T4 | HIS: "a smart way to access charcoal early for smart people" (`item-sheet-decisions.md`, 16 Dec). Not ordered | No. Snowed wood ends cold and wet, only marked `Charred`. [S] `Fire/WoodFire.cs:391`, `:25` |

### Stone, coal, ore
| Material | Comes from | Becomes | Place | Tier | Who said it | In the game now |
|---|---|---|---|---|---|---|
| **Rock, small** | River banks | Axe (1 stick + 1 rock), stone slab | In the hands | T1 | HIS: "Axe = stick + rock only" is the note's line for his answer (`item-sheet-decisions.md`, 16 Dec) | Yes. [S] `Items/ItemTable.cs:21`, `Loop/Grid/GridBuild.cs:159` |
| **Rock, mined** | Mining with a pickaxe | Stone wall; foundation block (SYS: 8 stones) | Not decided | Not in ladder | HIS: "Stone should also be able to mine and haul later." (`military-painted-metal.md`, 23 Dec) | No |
| **Coal** | Rock faces; first one 5 to 8 min from the crash (SYS and Level Designer) | Fuel: home fire, turret, engines | A burning wood fire; turret; engine | Not in ladder | HIS yes: "A crate of coal lasts three nights, and the pickaxe needs a machine part." (`DECISIONS.md`, 24 Dec; log, add 81) | No |
| **Ore (iron)** | "later with a pickaxe" (`main-loop-subnautica-first.md`, 15 Dec); where it lies: not decided | Molten metal | Smelter, not designed | T4 | HIS: "later we do it with rocks. iron ore.. and many stuffs.." (`hauling-one-system.md`, 28 Dec) | No |

### Metal
| Material | Comes from | Becomes | Place | Tier | Who said it | In the game now |
|---|---|---|---|---|---|---|
| **Wreck scrap = metal** | Wrecks; new ones uncovered by blizzards; world pieces taken apart (26 Dec) | Bench, ammo, pickaxe, plate, plain gun | Bench, by kg | Not in ladder | HIS: "Wreck scrap is METAL" (`scrap-and-raw-materials-talk.md`, 20 Dec) | [C] yes, counted in pieces: `CrashWatch/CraftSlice.cs:123`, `:243`. [S] no |
| **Plate** | Wreck scrap, heated, then hammered | **Not decided** | Fire, then bench | Not in ladder | HIS on the step: "i like both your idea" (`molten-metal-and-stolen-machines.md`, 29 Dec). LEAD: 10 kg gives 7 kg (log, add 685) | No |
| **Molten metal** | Ore + fuel | Bars or pieces | Crucible, then mould | T4 (smelting) | HIS: "yes i want molten metal in this shape.." (`molten-metal-and-stolen-machines.md`, 29 Dec) | No |
| **Bar** | Molten metal, cooled in a mould | Iron axe (T4). The rest **not decided** | Mould | T4 | HIS yes to the shape; LEAD's text (`molten-metal-and-stolen-machines.md`, 29 Dec): "it is poured into moulds and cools into bars or pieces that are hauled like any bulk piece" (29 Dec) | No |
| **Steel** | Not decided | Late wall tier | Not decided | Not in ladder | HIS decision, note's words: "steel (late)" (`military-painted-metal.md`, 23 Dec) | No |

### From bodies and machines
| Material | Comes from | Becomes | Place | Tier | Who said it | In the game now |
|---|---|---|---|---|---|---|
| **Cloth** | Frozen soldiers, wreck finds | Clothes: coat + 4 cloth, no metal | Bench | Not in ladder | HIS: "yes frozen soldiers as the source of the first cloths." (`frozen-soldiers-first-clothes.md`, 18 Dec). Price agreed in `crafting-round-1-12-29.md` (29 Dec) | Yes, item id `scrap`. [S] `Camp/FrozenDead.cs:143`, `:162`; [C] `CrashWatch/CraftSlice.cs:390` |
| **Components** | Killed machines, one named part per enemy type | Upgrades; 1 part in the pickaxe | Bench | Not in ladder | HIS: "Enemies drop pure COMPONENTS." (`scrap-and-raw-materials-talk.md`, 20 Dec). Names "leg spike" and "shell plate" are SYS (`CRAFT-1.md`, 26 Dec) | Stand-in `machine_scrap`: taken, never used. [S] `Swarm/SwarmLife.cs:523` |
| **Core** | A thawed sleeper | Heat gear, turret mount, 4 flashbangs, higher-tier gear | Not decided | T3 (heat core) | HIS: "each mount cost a core" (`game-concept-12-23.md`, 23 Dec); "1 core = 4 flashbangs" (`flashbang-escape-idea.md`, 20 Dec) | Taken only, no use. [S] `Swarm/SwarmSleeper.cs:370`, `CrashWatch/CrashWatchSleepers.cs:186` |
| **Hauled body** | Dead small machines (LEAD: small only) | "something special that no field loot gives" | Bench | Not in ladder | HIS yes (`hauling-one-system.md`, 28 Dec). What it gives: "not designed yet" | No |

### Fuel, ammo and the rest
| Material | Comes from | Becomes | Place | Tier | Who said it | In the game now |
|---|---|---|---|---|---|---|
| **Fuel** | Wood, then coal. After coal: open (SYS: oil) | Heat, turret, engine | Fire, turret, engine | T0 on | HIS: "its optimum should be coal or better" and "it should push player to use coal instead.." (`game-concept-12-23.md`, 23 Dec) | Wood only. [S] `Fire/WoodFire.cs` |
| **Ammo powder** | Finds: ammo cases; SYS adds small finds | 1 powder + 1 metal = 45 rounds | Bench | Not in ladder | HIS yes, note's words: "(1 powder + 1 metal = 45 rounds)" (`wreck-finds-decisions.md`, 23 Dec) | [C] yes `CrashWatch/CraftSlice.cs:398`. [S] found, does nothing `CrashWatch/CrashWatchSettings.cs:137` |
| **Reeds** | Still water | Kindling; 6 as the sledge's cord | Bench | T2 | CODE for the cord. No yes from him found | Yes. [S] `Items/ItemTable.cs:30`, `Loop/LoopCraft.cs:381` |
| **Boughs** | Live spruce | Bed, roof, wind wall (CODE, `Items/ItemTable.cs`) | Not decided | T0, T1 | On the agreed first list (`item-sheet-decisions.md`, 16 Dec) | Item only, no use; hidden in the camp scene. [S] `Items/ItemTable.cs:36` |
| **Oil** | Found in cans (SYS) | Fire weapon (HIS); fuel after coal (SYS) | - | Not in ladder | HIS: weapon and trap (`fire-realistic-oil-weapon.md`, 10 Dec) | As an item for crafting: not found |

**Rules above all rows (29 Dec, `molten-metal-and-stolen-machines.md`)**

- LEAD's wording of his order: "a processing place is one rule: kg in from a carrier, time, kg out to a carrier".
- HIS: "all process need to be design for later automation too.."
- HIS: better machines come from "stealing the machine from daugther..."

## 3. Holes
Searched: all 322 notes, the log, `DECISIONS.md` and 59 Systems pages. Words are given per row.

### Steps nobody has named
| # | Hole | Searched | What it stops |
|---|---|---|---|
| 1 | **What makes ammo powder.** It is only found. SYS says so on purpose: "Powder comes only from wrecks." (`SYS-TODO-1.md`) | powder, gunpowder, powder tin, sulphur, nitrate | Ammo can not be automated from raw materials |
| 2 | **What a mould is made of,** and where it stands | mould, mold, cast | The first pour |
| 3 | **What the crucible is made of,** and what lifts and tips it | crucible, ladle, pour | The first pour |
| 4 | **The smelter itself:** its parts, its place, its heat. Only "smelter tier" is said | smelt, furnace, kiln, forge | All of T4 |
| 5 | **What the smelter burns.** 16 Dec links charcoal to iron. 29 Dec says only "fuel". Coal is decided for fire, turret and engine, not for iron | charcoal, coal, fuel | Whether T4 waits for coal mining |
| 6 | **What charcoal is burnt in,** and how it compares with coal | charcoal | Charcoal has a source idea and no worked-out use |
| 7 | **How anything is mined.** Tool agreed (pickaxe). The act is not: "Mining and stone hauling are not designed yet." (`DECISIONS.md`) | mine, mining, vein, quarry, pickaxe | Stone, coal, ore |
| 8 | **Whether the first pickaxe opens iron ore.** SYS lists only "stone and coal" (`CRAFT-1.md`, 26 Dec). An old proposal has hard ore needing an iron pickaxe (`survival-progression-principles.md`, 10 Dec) | pickaxe, ore | The door from coal to iron |
| 9 | **What saws the log** (tool, or only the place), and what the place is built from | saw, sawmill, plank | The plank step as a thing in the world |
| 10 | **Whether wreck metal can be melted.** For him the note says ore + fuel only. A daughter does melt scrap (`SYS-DAUGHTER-2.md`, proposal) | scrap, melt, recast | What wreck metal is worth after T4 |
| 11 | **Where steel comes from** | steel | The late wall tier |
| 12 | **Which machines can be stolen, and what each teaches.** "Which machines exist and what each daughter holds is not designed." (`molten-metal-and-stolen-machines.md`) | steal, stolen, daughter, station | The automation of the bar system |
| 13 | **What powers a stolen machine at home.** In a daughter it is coal and a cable (SYS proposal) | power, cable, coal | Same |
| 14 | **What a hauled body gives** | body, haul, recast | The body as a material |

**Also open:** what comes after coal as fuel. SYS proposes oil: "It is only found, not made." (`SYS-DEMAND-1.md`, 24 Dec)

### Needed, but no source in the game
- **Coal:** needed by turret and engines. No item, no mining.
- **Machine part:** needed by the pickaxe. Machines drop only `machine_scrap`.
- **Metal on [S]:** needed by ammo, bench and pickaxe. It exists only on [C].
- **Reeds and small rocks in the crash world:** needed by sledge and axe. SYS wrote: "I found no reeds and no loose stones in the crash world." (`SYS-SMALL-FINDS-1.md`). Not checked again here.
- **More powder** than the finds hold.
- **Ore, charcoal, moulds:** needed by T4, nothing exists.

### A source, but no use
- **Plank and plate:** decided as steps. No recipe asks for them, in notes or code. Walls cost sticks (24 Dec), clothes cost no metal (29 Dec).
- **Bar:** only the iron axe is named.
- **Core:** has decided uses, none in code.
- **Machine scrap:** no use in code.
- **Boughs:** no use in code. The lean-to was changed to 24 sticks (24 Dec).
- **Edge rock:** its flake was agreed on 16 Dec. The axe does not need it.
- **Charger's part:** "The charger's part has no use in these four recipes." (`CRAFT-1.md`, 26 Dec)

## 4. Automation readiness
"As built" = could a machine do it with the code of today, without a hand-only action?

### Steps in code
| Step | Machine later? | Why | Tied to him at |
|---|---|---|---|
| **Pick up a thing** | No, as built | F key, thing under his crosshair | [S] `Loop/LoopInventory.cs:122`; [C] `CrashWatch/CraftSlice.cs:328` |
| **Make the axe** | No | Click in his pack screen. By decision it is hand work | [S] `Loop/LoopInventory.cs:601` |
| **Fell and cut a tree** | No, as built | Left mouse held, ray from his camera | [S] `Loop/LoopCraft.cs:191`, `FireScene/WoodAxe.cs:219`, `:273` |
| **Split a log into sticks** | Can't tell | The rule takes a piece and a point, not a key. Only his axe calls it | [S] `Loop/LoopWood.cs:76`; hook `:44` |
| **Split a round** | Can't tell | Same: strikes on a piece, only his axe gives them | [S] `FireScene/WoodAxe.cs:331` |
| **Shave a stick** | No, as built | V held, stick in his hand, kindling lands before his feet | [S] `Loop/LoopWood.cs:142`, `:139`, `:160` |
| **Break a big plate** | No, as built | His axe; he must stand within 3 m | [C] `CrashWatch/CraftSlice.cs:366`, `:362` |
| **Build the bench** | No | From his pack, he stands near. By decision it is hand work | [S] `Loop/LoopCraft.cs:308`, `:242`; [C] `CrashWatch/CraftSlice.cs:243` |
| **Craft the sledge** | No, as built | Click; reeds come from his pack, only logs from the ground | [S] `Loop/LoopInventory.cs:663`, `Loop/LoopCraft.cs:381` |
| **Craft clothes** | No, as built | [S] F at the bench, cloth from his pack. [C] click. The result goes on his body | [S] `Camp/FrozenDead.cs:88` (hook), `:162`; [C] `CrashWatch/CraftSlice.cs:318`, `:421` |
| **Craft ammo** | No, as built | Click. Input may lie by the bench. Output goes into his magazines | [C] `CrashWatch/CraftSlice.cs:318`, `:425` |
| **Load the sledge** | No, as built | Log from his hands, his camera on the sledge. The load itself is plain data | [S] `Loop/LoopHaul.cs:256`, `:240`, `:264` |
| **Pull the sledge** | No, as built | It follows his position | [S] `Loop/LoopHaul.cs:210` |
| **Light a fire** | No, as built | C key and a match from the pack. But fire also jumps to wood beside it | [S] `Loop/LoopInventory.cs:131`, `FireScene/WoodFireRig.cs:354` |
| **Feed a fire** | No, as built | Q held, wood from his hands | [S] `FireScene/WoodFireHold.cs:54`, `:66` |
| **Burn, dry, go out in snow** | **Yes** | Runs on the pieces and the weather. No key, no camera | None. [S] `Fire/WoodFire.cs:383` |
| **Search a body** | No, as built | F held, his camera on it | [S] `Camp/FrozenDead.cs:123`; `CrashWatch/CrashWatchSearch.cs:238` |
| **Take a core** | No, as built | F held, near and looking at it | [S] `Swarm/SwarmSleeper.cs:364`, `:359` |
| **Take machine scrap** | No, as built | He walks over it, it goes into his pack | [S] `Swarm/SwarmLife.cs:530` |
| **Build a wall or floor** | No, as built | Left mouse, sticks from his pack | [S] `Loop/Grid/GridBuild.cs:146`, `:168` |

| **Eat at a fire** (playground only) | No, and it is his own body | Z key | [S] `Playground/Food/PlaygroundFood.cs:196` |

### Steps only in a decided note
| Step | Machine later? | Why |
|---|---|---|
| **Logs to planks** | Yes, by the rule | [W] "A place takes kg of input and time, and gives kg of output with a loss share." |
| **Heat the scrap** | Yes, by the rule | [W] It only has to lie near a burning fire. Someone must still feed the fire |
| **Hammer the plate** | Can't tell | "a hammer at the bench" (`crafting-round-1-12-29.md`). Who strikes, and whether there is a strike at all, is not said |
| **Smelt, pour, cool** | Yes, by the rule | "No process may depend on a hand-only action." (`molten-metal-and-stolen-machines.md`). How a pour works is not designed |
| **Snow makes charcoal** | Can't tell | The fire rule needs snow on the wood, not his key. Which snow: his shovel or a snowfall, is not said |
| **Mine stone, coal, ore** | Can't tell | The act is not designed |
| **Haul bulk** | Yes, wanted | HIS: "all hauling is automatic later.." (`hauling-one-system.md`, 28 Dec) |
| **Load a turret with fuel** | Can't tell | HIS: it needs fuel (23 Dec). How the fuel gets in is not said |

**Two agreed exceptions to look at together:** by hand only the axe and the bench (29 Dec, point 3), and no process hand-only (29 Dec). The notes do not say if making an axe counts as a process.

**One count problem:** the rule works in kg. Sticks, cloth and components have no kg in recipes. Splitting a log gives counted sticks, sawing gives kg of planks.

## 5. How others do it
From my own knowledge, not looked up. **(?)** = not sure.

**Factorio**
- A furnace takes ore and gives plates. Early furnaces burn solid fuel, late ones use power. Steel is plates smelted again.
- No casting in the base game. The Space Age add-on melts ore into liquid metal in a foundry and casts plates and parts from it, without moulds.
- Counts pieces on belts; molten metal is a fluid amount. No weight on the ground. Space Age gives items a weight for rockets.

**Satisfactory**
- A smelter turns ore into ingots. A foundry mixes two inputs, such as iron ore and coal for steel. Both run on power only.
- "Cast" exists mostly as recipe names. No pouring that the player does.
- Counts pieces; fluids in cubic metres. No weight for items.

**Valheim**
- A smelter takes ore and coal and gives bars. A charcoal kiln makes the coal from wood. The blast furnace does the late metals.
- No casting. Bars go straight into recipes at the forge. The player loads by hand, then it runs alone.
- Counts pieces, and each piece has a weight for carrying. Ore and bars do not go through portals by default.

**Subnautica**
- No smelter and no fuel. The fabricator turns ore, or salvaged metal, into ingots and parts at once, using power.
- No casting and no pouring.
- Counts pieces by the space they take in a grid. No weight.

**Vintage Story**
- Small ore bits melt in a crucible over a firepit. He pours into fired clay moulds: tool shapes or ingots. They must cool first.
- Iron can not be cast at the start. A bloomery makes a bloom, and he hammers it on an anvil. Steel needs a long firing in a special furnace **(?)** on the exact steps.
- Counts metal in units: an ingot is 100 units, a nugget 5. Items stack by pieces, liquids in litres. No weight that I know of **(?)**.

## 6. Contradictions
| # | Older | Newer | State |
|---|---|---|---|
| 1 | Clothes: coat + 3 cloth (25 Dec, `radar-and-charger-answers-12-25.md`) | Coat + 4 cloth, no metal (29 Dec) | Newer wins. **[C] still asks 2 metal** (`numbers.csv`, `craft.clothes_metal`) |
| 2 | Bench: 4 thin wood or 12 sticks (code, `CRAFT-1.md` 26 Dec) | Logs + wreck metal by kg (29 Dec) | Newer wins. **[C] asks 6 metal and no logs** |
| 3 | "BENCH FIRST, WEAPON SECOND." (20 Dec) and "first craft = ammo at the bench" (23 Dec) | Axe, bench, clothes, ammo (29 Dec) | Settled by the newer |
| 4 | Charcoal "arrives when we want to burn iron" (16 Dec) | Liked as a trick that is found early (16 Dec, later) | Both stand. Early charcoal has no early use |
| 5 | Charcoal for iron (T4, 16 Dec) | Only "ore + fuel" (29 Dec); coal decided as the good fuel (23, 24 Dec) | Open. See hole 5 |
| 6 | Stick is the unit "for all crafting and building" (18 Dec) | Logs into planks (29 Dec) | Not said how planks and sticks share the work |
| 7 | Four wood pieces, "wood go to what we agree" (18 Dec, `wood-stack-and-cutting-proposal.md`) | Three kinds, log, stick, kindling (18 Dec, `wood-and-building-rules-12-18.md`) | Same day, no hour in the files. The code follows the three (`Loop/LoopWood.cs:12`) |
| 8 | Kills give scrap (18 Dec, `thaw-siege-design.md`) | Machines give components, wrecks give metal (20 Dec) | Newer wins. Code still drops `machine_scrap` |
| 9 | "metal" from wrecks is ready to use (20 Dec) | Scrap is worked into plate (29 Dec) | Not said which recipes take scrap and which take plate |
| 10 | Iron is a T4 step (16 Dec) | Metal is needed for the bench (29 Dec), which the ladder puts at T1 | The ladder was not redrawn. Wreck metal has no tier in it |
| 11 | A daughter's metal "runs in open runners" (`SYS-DAUGHTER-2.md`, 26 Dec, proposal) | "No free-flowing lava." (29 Dec, for his own base) | Two places, two looks. LEAD: channels are "decided only after he has played batches" (`molten-metal-and-stolen-machines.md`) |

**One word, three things:** "plate" is worked scrap (29 Dec), one of the daughters' eight products (26 Dec) and the charger's "shell plate" (SYS, 26 Dec).

## 7. Not read on this subject
- **Notes:** many of the 322 were only searched by word, not read in full. So were the log and `checker-session.md`.
- **Systems pages:** read only in parts: `SYS-VEHICLE-1`, `SYS-GEAR-1`, `SYS-CARRY-1`, `SYS-DAUGHTER-1`, `SYS-FORTRESS-1`.
- **Notes of the old factory game (early Dec):** left out as superseded.
- **Other branches,** the board cards themselves, the office mails, and all pictures.
- **`main_loop_v01` and `item_sheet_v02`:** named in the notes, not opened.

## 8. Weak points of this page
- **Code was read, not run.** "Can a machine do it" is my reading of the code, not a test.
- **"No use in code" comes from word search.** A use under another name would be missed.
- **HIS often means a yes to the Lead's text.** Where the words are the note's and not the director's own, the row says so.
- **Dates are those in the notes.** The log says its early 29 Dec entries run about 40 minutes ahead of the clock (add 689).
- **[S] and [C] were read at the commits of 28 Dec.** Later pushes are not in here.
- **Section 5 is from memory.** Check it before anyone builds on it.

## Checked by the Office Lead
- Opened at the source: ten of the code lines named here, the price rows of craft-slice-1, the coal and pickaxe decision (`DECISIONS.md`, line 206), and a word search of the code for smelter, crucible, charcoal, ingot, plank, coal and ore. As written: no processing place. "Coal" and "charcoal" in the code mean the embers of a wood fire, not a material.
- The other games (section 5) are from memory and not checked.
