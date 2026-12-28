# Stale lines in `reports/Studio - Locked.md`

For the Lead, 23 Dec 2026. Line numbers are at `a7b786257`. I changed nothing in that file.
Its last change was 8 December. So it has none of the decisions from 9 to 23 December.

## A. Stale because of 23 December

| Line | It says | Now | Source |
|---|---|---|---|
| 43 | Density: stage 1 = 64 px/m, stage 2 = 128 px/m | Walls are 64 px/m. **Open:** whether 64 also holds for other buildings and props. So replace the wall part only | art-density-and-stages |
| 76 | Wall functions tied to when each wall type unlocks: revise | Tiers: wood first, stone later, steel late | military-painted-metal |
| 87 | Start with one wall like Factorio's, 4 m tall | Same tiers. The 4 m went on 12-20: any wall height | military-painted-metal, floor-and-structure-decisions-12-20 |
| 127 | HUD v1 = A, four corners | The whole screen layout approved on 23 Dec. The bar stays at the bottom | ui-ammo-and-stamina-picks |
| 136 | Build HUD v1 as on the card | Same | ui-ammo-and-stamina-picks |
| 146 | Carry number hides itself on the HUD | Places, stacks and a weight limit of about 500. Not in the approved layout. Where the weight shows is not decided | inventory-direction-12-16 |
| 167 | Player 100 hp + regen | No natural healing at feels-like 0 or colder. After a hurt, fire and food healing wait 5 s. Only the regen part is stale because of 23 Dec | food-and-healing-system |
| 170 | Hotbar slots = flat steel, drawn 64 px icons | Metal brackets and real item pictures. **A try, not decided** | ui-ammo-and-stamina-picks |
| 177 | HUD hand: the Master's stencils | HUD look is the metal try | ui-ammo-and-stamina-picks |
| 186 | HUD look: "pixelate PS2 style graphic" | Same | ui-ammo-and-stamina-picks |
| 188 | The UI must copy the textures' pixel style | UI part only. Full resolution and small textures are not touched | ui-ammo-and-stamina-picks |
| 200 | UI direction still not working | Same | ui-ammo-and-stamina-picks |
| 211 | Metal order: stone and iron, dark bronze, then brass | Metal look = the Frontier v01 pictures, dark frosted steel. My reading: he did not name this line | military-painted-metal |
| 214 | HUD accent colour #F2B226, bronze gauge ring | HUD look is the metal try. The colour rule is open | ui-ammo-and-stamina-picks |
| 237 | A gun turret fed with crafted ammo | One weapon system. A turret by itself fires at a quarter speed, runs on loaded fuel, and guns fire by themselves only at home. Whether it also uses ammo is not recorded | game-concept-12-23 |
| 244 | Lean playing HUD: fight plate, engine ring, stage line | The approved layout: states over life, item bar, gun far right, injector above it | ui-ammo-and-stamina-picks |
| 246 | Scope style: ONE glow colour, no typed text | Gave way for the HUD on 23 Dec. The glass style itself lives on, as windows and as the map | ui-ammo-and-stamina-picks |

**Partly touched:**
- **Line 223** (world map with live trains): the full map is the CRT radar, on M only, with no minimap. Trains may become a monorail: idea, not decided.
- **Line 234, point 4** (first outposts, then a tractor): the first engine vehicle comes after the second base.

## B. Missing: 23 December decisions with no line

- **World:** only the environment is realistic, and it must stay dependable. Player, weapons, buildings and vehicles go by fun.
- **Order:** ice and water, then falling stone, then oil.
- **Ice and water plan:** approved with five answers. Falling in does not kill. Water kills small machines and slows a breaker. Fallen stones stay. A rock fall kills only if he is already hurt. The oil can is 10 litres.
- **Demand:** an early material works, but falls short on purpose.
- **Carry:** about 500, on Valheim's scale. Everyday items never feel tight.
- **HUD:** layout approved. No minimap. Climb stamina is a line beside him. Only the heater stays on his body. States have no names.
- **Food and healing:** no hunger bar. 2 injectors, 15 s apart, 50 health in 2.5 s. Hot food warms, cold food does not.
- **Vehicles:** modules never add speed. A broken one waits. No gun fires by itself on one. He can sleep in the crawler, with no crafting.
- **Mounts:** one weapon system. A wrecked mount leaves the gun unhurt. Each mount costs a core.
- **Coat:** a dead man's coat can be worn at once, +3.
- **Climbing:** a normal jump clears low things. The camera follows the mouse only.
- **Walls:** 64 px/m, Material Maker for walls and not props.

**Not to lock:** the metal bracket look (a try), the blue flame (an idea), the monorail (an idea), density of other buildings.

The full list with sources is in `reports/qa/DECISIONS.md`.

## C. Already stale before 23 December

This is the bigger problem.

- **Line 8 says "THIS SECTION WINS".** That section (lines 8 to 27) is from 6 and 7 December. Direction v4 of 12-10 started over. On 12-19 the story became the rebel crash, with no Engine.
- **Lines 11 to 23** still lock the Engine, taps, shafts, revving, the old story and Milestone 1.
- **Line 17 says "No cold storms".** The blizzard is approved (`weather-system-approved`). For cold, fire and weather this is the line most likely to mislead.
- **Line 27 "Still stands"** keeps the Siphon pack rules. Line 260 of the same file (8 Dec) says no Siphon-style enemy in raids.
- **Most rows from 33 to 261** are about the Engine, its trays, court, rev screen or raiders.
- **Line 223** says 3 to 5 km. Decided 12-16: 8 km.

Quickest safe fix: change line 8 so the section no longer wins, and point to the newest decisions.
