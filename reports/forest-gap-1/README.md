# FOREST-GAP-1: what the forest first draft still lacks

Coder 5, 31 Dec 2026. Read from code only. Nothing here was run or seen in play for this page.

Read: the trunk 221d21481 and the pushed branches of 31 Dec. "Trunk" below means that commit.

Words used: **on** = there with no switch. **Switch** = in the trunk, off until its row is in my-switches.csv. **Branch** = pushed, not in the trunk. **Nowhere** = no code found in the trunk or in the 45 newest branches.

## The short list

### Nowhere, and no owner I could find
1. **Binoculars.** No item, no recipe, no picture.
2. **Flashbang.** Only a row in things.csv. No recipe, nothing to throw. In weapon mode its key says "nothing to throw".
3. **Bench level 2.** The bench has one level.
4. **Hot food.** He eats cold food only (branch). Nothing cooks. The rule for a hot meal exists, but only the Playground uses it.
5. **The frozen berry bush.** The berries are an item with food values (branch). No bush, no picking, no coming back. FOREST-RULE-1 lays 13 places on seed 1, but the office's list of placing work does not name berries.
6. **A use for the flare and the blanket.** He finds both and carries both. Nothing uses them.
7. **A use for the injector in the crash world.** He finds them and the HUD counts them. In weapon mode its key says "the injector is not built in this world".
8. **The hot stone as a thing he carries.** Stones warm round a fire (switch). hot_carry.csv holds the embers tin only. This may be one row plus a way to take a hot stone: Coder 6's system.
9. **The big river rock as a thing he takes.** Edge rocks and boulders stand in the world. I found no way to carry one. The stone hearth is paid in hand rocks by weight.

### Nowhere, but with a likely owner (the office's mail of 30 Dec, 19:16)
10. **Hammer.** Only a recipe row that is not shown (pack-window-1). No code reads a hammer. The office's plan says "after the hammer" and names no one for it. **This blocks ladder step 5.**
11. **Sawing place and planks** (office, after its crafting job). **This blocks step 8 and the storage box's real recipe.**
12. **Hauler** (office, last of its three jobs). The old sledge is not a way round: see row 38.
13. **Old cold hulls and the ritual place** (office, Enemy Coder: placing).

### In a branch or the trunk, but only a test key or no way at all
14. **Storage box:** only Ctrl+Page Down. It waits for the hammer.
15. **Stone hearth and every building piece:** the builder (key B) is not in the crash world's scene. It stands only in the Playground and three test scenes. build-1 brings it there.
16. No other thing on the list is reachable only by a test key.

### Debug text on the play screen
With the one HUD on and F12 not pressed, **I found no debug line left in the crash world**. These are what a player can still meet:
17. **F12 is live for everyone.** One press shows the test lines and wakes the Alt test keys. Alt+R, Alt+F5 and Alt+F9 (start over, save, load) work without it, by the Lead's word of 25 Dec.
18. **"the injector is not built in this world"** (LoopModes, weapon mode, key 3; only with `play.two_modes`). It talks about the build, not the world.
19. **"BALANCE FILE NOT IN USE"**, a red band. It shows only when numbers.csv is broken.
20. **Plain Unity lettering**, not debug: "Starting...", the death line, "paused / P to go on".
21. **The craft list** is the slice's own panel in the plain built-in font. The office's pack window (branch) replaces it.

## Three things that stop the objective today, by my reading

1. **What he needs sits on five branches that I have not seen joined together:** box-loot-1, thaw-1, wreck-finds-1, forest-geo-1 and heater-1. None is in the trunk. box-loot-1 is in joint-11 and joint-12.
2. **The heater's chip has a thin source.** It comes from a rare box roll, or from a machine at 5 % shared with the lens (the charger always leaves one of the two). No thaw gift holds one. The director's words name rare loot in thaw sites as a source.
3. **The bench has one reserved spot at the wreck.** SWITCHES.md says some worlds have no such spot. Then steps 6 to 9 and the heater fall away on that seed.

## The nine ladder steps

| Step | Where it is | How he gets it today | What he sees | Owner |
|---|---|---|---|---|
| 1 Dead man's coat | Trunk, on. By rule: wreck-finds-1 682feca0d (`crash.finds_by_rule`) | Found, typed place. By rule on the branch, at the Nose | Real words, worn at once | Coder 3 |
| 2 Burning stick | Trunk, on. The better one: switch `fire.torch` | Taken out of a fire | Real words, flame sign | Coder 6 |
| 3 Axe by hand | Trunk, on | One lies by him (typed distance). Also made: 1 stick + 1 hand rock. On the branch none is given | Real words, own picture | Coder 3 gives it; recipe LoopCraft |
| 4 A fed fire | Trunk, on | Wood on the fire | Real words (`fire.words` for the night count) | Coder 6 |
| 5 Hammer | **Nowhere** | No way | Nothing | Office, not named |
| 6 Crafting bench | Trunk, on (old: ghost + sticks). Switch `craft.slice`: at the wreck | Made by hand from 6 wreck metal. **Decided is logs + metal by kg: not built** | Grey box bench, plain list | Coder 3 / office rows |
| 7 First clothes | Trunk, on (old: 3 cloth). Switch `craft.slice` | Bench: coat + cloth + 2 metal. **Decided is coat + 4 cloth** | Real words, a wrap on the body | Coder 3 |
| 8 Planks and plate | Plate: heater-1 6edd74405. Planks: **nowhere** | Plate at the bench from 3 wreck metal (stand-in) **[code only]** | Plate: a list row | Plate Coder 5, then office; planks office |
| 9 Head lamp | Switch `gear.head_lamp` + `craft.slice` | Bench: lens + 2 wire + 2 cloth. Its row shows only after he has held a lens. Lens: see row 17 | Real words, lamp on the head, battery sign | Coder 5 |

## The things

| # | Thing | Where it is | How he gets it today | What he sees | Owner |
|---|---|---|---|---|---|
| 1 | Stick, log, kindling | Trunk, on. Every tree a real log: play-forest-2 44efb1a2a (`crash.real_logs`) | Found, felled, cut | Real | Coder 6 / Coder 4 |
| 2 | Hand rock | Trunk, on, on river gravel. Near him: wreck-finds-1 (8). At dead trees: office/forest-rocks-1 0625a2034 | Found, by rule | Real | Coder 3 near, office far |
| 3 | Big river rock | Trunk, on, as scenery | No way to take it found | Real rock | None |
| 4 | Rifle | Trunk, on. In sight: switch `crash.rifle_in_sight` | Found | Real; the beam and name tag are stand-ins | Coder 3 |
| 5 | Ammo case | Trunk, on. By rule: wreck-finds-1 | Found, typed place | Real words | Coder 3 |
| 6 | Wreck metal | Switch `craft.slice` | Found; big plates broken with the axe | Real words | Coder 3 |
| 7 | Cloth | Trunk, on | Found on the dead and in finds | Real words | Coder 3 |
| 8 | Powder | Loose: switch `craft.slice` | Found | Real words | Coder 3 |
| 9 | Tin of food | Trunk, on. Eating: forest-items-b-1 33c68313d (`item.eat`) | Found, typed place | Real words; eats on the branch only | Coder 6 |
| 10 | Matches | Trunk, on | Found | Real, lights a fire | Coder 3 / 6 |
| 11 | Flare | Trunk, on | Found | A thing with no use | None for the use |
| 12 | Blanket | Trunk, on | Found | A thing with no use | None for the use |
| 13 | Glass | Dropped by the director, 31 Dec | - | - | - |
| 14 | Extra cloth | Trunk, on (extras near the wreck, by seed) | Found | Real words | Coder 3 |
| 15 | Buried box | Trunk, on, **opens empty**. With contents: box-loot-1 7cd313874 (`box.loot`) | Dug out with F, opened with F | Real words, a plain box | Coder 4 |
| 16 | Power cell | Switch `loot.parts` (6.7 % a machine). Box: box-loot-1 (2 in the first) | Dropped, or found in a box | Light in its rarity colour | Office drops, Coder 4 boxes |
| 17 | Lens | Switch `loot.parts` (5 % chip or lens). Box: box-loot-1 (1 in the first, a rare roll later). Crate: thaw-1 | Dropped, box, crate | As above | Same, Coder 3 crate |
| 18 | Thaw 1, frozen soldier | thaw-1 f842c7d34 (`thaw.sites`) | Fire beside it, by a stand-in rule | Real words, **grey stand-in body and ice** | Coder 3; places office |
| 19 | Thaw 2, frozen crate | Same | Same | Same | Same |
| 20 | Thaw 3, small dead machine | Same. Gives a core, wire, moving parts | Same, 2 nights' worth. Its call to the patrol has no listener yet | Grey boxes | Same |
| 21 | Head lamp | See step 9 | | | Coder 5 |
| 22 | Binoculars | **Nowhere** | No way | Nothing | None |
| 23 | Rock ring | Switch `fire.rocks` | Hand rocks set round a fire | Real | Coder 6 |
| 24 | Bench level 2 | **Nowhere** | No way | Nothing | None |
| 25 | Sawing place | **Nowhere** | No way | Nothing | Office |
| 26 | Shelter | Builder in the trunk, not in the crash world. build-1 1a87d8031 brings it (`grid.frame` for the new pieces) | No way today; the wreck shelters him | Grey pieces | Office |
| 27 | Rounds (firewood) | Trunk, on | Cut from a log with the axe | Real | Coder 6 |
| 28 | Planks | **Nowhere** as a thing he makes | No way | Nothing | Office |
| 29 | Metal plate | heater-1 | Bench, 3 wreck metal (stand-in) **[code only]** | List row | Coder 5, then office |
| 30 | Charcoal | Switch `fire.charcoal` | Left by a fire that dies with wood in it | Real | Coder 6 |
| 31 | Hot stone, carried | **Nowhere**; stones warm at a fire: switch `fire.hot_stones` | No way | Nothing | None (Coder 6's system) |
| 32 | Rifle ammo | Switch `craft.slice` | Bench: 1 powder + 1 metal | Real words | Coder 3 |
| 33 | Hot food | **Nowhere** in the crash world | No way | Nothing | None |
| 34 | Flashbang | A table row only | No way | Nothing | None |
| 35 | Snowshoes | snowshoes-1 7785d406a, in heater-1 (`gear.snowshoes`) | Bench: 4 sticks + 2 cloth (stand-in) **[code only]** | Real words | Coder 5 |
| 36 | Shovel | shovel-1 1e45636b3, in heater-1 (`gear.shovel`) | Bench: 2 sticks + 1 plate (stand-in) **[code only]** | Real words, in both hands | Coder 5 |
| 37 | Storage box | storage-box-1 e98310c41, in heater-1 | **Test key only**; no recipe anywhere | No window yet | Coder 5; hammer and window office |
| 38 | Hauler | **Nowhere** as decided. The old sledge is in the trunk | Old sledge: 4 logs + 6 reeds at the old bench **[code only]**. **With `craft.slice` on that bench is gone, so no way** | Grey sledge | Office |
| 39 | Embers tin | forest-items-b-2 34edf8f5e, in heater-1 (`item.embers_tin`) | Empty tin held at a fire. Needs `item.eat`; heat-1, which it stands on, comes with the branch | Real words | Coder 6 |
| 40 | Stone hearth | Same branch (`item.hearth`) | Through build mode, 40 kg of rock (stand-in) **[code only]**, so not in the crash world yet | Hand rock shape, larger | Coder 6 |
| 41 | Frozen berries | Item only: forest-items-b-1 | No way | Nothing in the world | Item Coder 6; bush none |
| 42 | Heater | heater-1 6edd74405 (`gear.heater`) | Bench: 1 plate + 8 wire + 6 moving parts + 1 chip (stand-in) **[code only]** | HUD sign with time left; its picture is the fire's, a stand-in | Coder 5 |
| 43 | The forest itself | forest-geo-1 5e6112150 (`land.biomes_by_land`) | - | - | Coder 4 |
| 44 | Old cold hulls, ritual place | **Nowhere**, rule on paper (FOREST-RULE-1) | - | - | Office, placing |

The row numbers are mine. They are not the director's count of 44.

## Recipes that live in code only

Rule from the Lead and the office, 31 Dec: no new recipe in code only. Cost, place and name go into the office's recipes.csv (pack-window-1, comes with joint-13). What it does stays in Core/BenchMakes.cs, joined by id. In the tables above these carry **[code only]**.

| Recipe | Where | Its cost numbers |
|---|---|---|
| Snowshoes | Rig/Snowshoes/Snowshoes.cs | numbers.csv, `shoes.cost_*` |
| Shovel | Loop/ShovelTool.cs | numbers.csv, `shovel.cost_*` |
| Metal plate | Loop/ShovelTool.cs | numbers.csv, `plate.cost_metal` |
| Heater | Loop/Heater.cs | numbers.csv, `heater.cost_*` |
| Stone hearth (a build piece) | Loop/LoopHearth.cs | numbers.csv, `item.hearth_kg` |
| Old sledge | Loop/LoopCraft.cs | the Loop's settings |

- The first four are in BenchMakes. The hearth and the sledge are not.
- **The storage box has no recipe anywhere.** It is a piece for the hammer, so it needs a cost row in the build pieces' table, not in recipes.csv.
- The embers tin is filled at a fire. It is no recipe; its row is in hot_carry.csv.
- In recipes.csv already: axe, head light, clothes, ammo, and (not shown) hammer and bench. In the trunk these too are in code until joint-13.

## What I am less sure of

- **Owners.** I took them from the office's mail of 30 Dec, OWNERS and the branch each thing sits on. "None" means I found no name, not that no one was told.
- **"Nowhere"** means a word search over the trunk and the 45 newest branches. A thing under another name would be missed.
- **Which switches the director's file has on** I took from the shared memory of 30 Dec: craft.slice, gear.head_lamp, fire.torch, fire.charcoal, loot.parts and others. I did not see the file.
- **The branches have not been run together.**
