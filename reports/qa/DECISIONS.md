# Decision list (QA)

Built from `reports/shared-memory/` at `a7b786257`, 23 Dec 2026. Newest first.
The source file wins over this list. File names are without `.md`.
Not covered: decisions from before 9 Dec about the old factory and Engine game, unless they still apply.
I read the newest files in full. For older files I read the description and the lines marked decided, so an older decision can be missing.

## 23 December

| Decision | Source |
|---|---|
| Only the environment is realistic: cold, fire, snow, wind, weather, terrain. It must stay dependable. The player, weapons, buildings and vehicles are judged by fun and readability. | realistic-world-free-player |
| Walls are 64 px per metre (128 px for 2 m), fitted to the 1 m grid: wood, stone and steel. | art-density-and-stages |
| Ice and water plan approved. Falling in does not kill him, he climbs out soaked. | realistic-world-free-player |
| Water kills small machines and only slows a breaker. | realistic-world-free-player |
| Fallen stones stay for good. A rock fall kills him only if he is already hurt; a big stone takes 60 of 100. | realistic-world-free-player |
| The oil can is 10 litres. | realistic-world-free-player |
| Environment build order: ice and water first, falling stone next, oil last. | realistic-world-free-player |
| Tools may have unreal logic, but they must look serious and cool. Never silly or comic. | realistic-world-free-player |
| Always create demand. An early material works but falls short on purpose. Wood in a turret is not enough; coal is the answer. | game-concept-12-23 |
| Carry limit about 500, on Valheim's weight scale (Valheim: 300). It need not be realistic. | inventory-direction-12-16 |
| HUD look: full cold tube (B) is superseded. A TRY, not decided: metal brackets on everything like the approved iced life bar, cold tube only as inset windows (rounds, injector), real item pictures in the item bar. | ui-ammo-and-stamina-picks |
| No minimap. The full map opens on M only, and it is the CRT radar. | ui-ammo-and-stamina-picks |
| Pack = places, stacks and a weight limit, like Valheim but generous. Everyday items never feel tight. Only bulk (logs, stone, metal, heavy base parts) hits the limit. | inventory-direction-12-16 |
| The first engine vehicle comes after the second base. | game-concept-12-23 |
| Engines can burn logs, but coal or better is the proper fuel. | game-concept-12-23 |
| Vehicle modules never add speed. | game-concept-12-23 |
| A broken vehicle stays where it stopped. It is never lost. | game-concept-12-23 |
| He can spend a night in the crawler. No crafting in it. | game-concept-12-23 |
| A turret fires at a quarter speed by itself, full when held. The number is tuned in play. | game-concept-12-23 |
| Guns fire by themselves only at home, never on a vehicle. | game-concept-12-23 |
| A wrecked mount leaves the gun unhurt. Each mount costs a core. | game-concept-12-23 |
| An automatic turret is loaded with fuel and stops when it runs out. Same fuels as the engines. Not a fire close by. | game-concept-12-23 |
| The layout of the whole screen is approved. | ui-ammo-and-stamina-picks |
| On the wall the camera follows the mouse only. It is never forced behind him. | climb-play-verdict-12-22 |
| Low things (0.4 to 0.6 m) are cleared by a normal jump. Sprint only on the ground. | climb-play-verdict-12-22 |
| One weapon system for hand gun, base turret and vehicle mount: same items, slots and mods. | game-concept-12-23 |
| Gun block at the far right edge. Injector square above it. Its countdown above the square. | ui-ammo-and-stamina-picks |
| Only the heater stays on his body. Gun, ammo and injectors go on the right of the screen. Replaces 2A and the glowing magazine line. | ui-ammo-and-stamina-picks |
| State row first, plain like Valheim: Fed, Heated, Sheltered. Countdown only, no names. Names and detail go in the inventory. | food-and-healing-system |
| A familiar UI first when it is practical. "On the body" is an idea, not a rule. | practical-ui-first |
| Every body-UI page must include the heat pack. | ui-ammo-and-stamina-picks |
| After any hurt, fire and food healing wait 5 s. The injector does not. | food-and-healing-system |
| Carry 2 injectors, 15 s apart, 50 health in 2.5 s. | food-and-healing-system |
| No natural healing at feels-like 0 or colder. | food-and-healing-system |
| Hot food: warmth, stamina, health. Cold food: stamina and health only, less effective. | food-and-healing-system, wreck-finds-decisions |
| The meal's time counts from when he eats. No hunger bar. No heat tracking on carried food. | food-and-healing-system |
| Food is found first. Fishing, picking and farming later. | food-and-healing-system |
| A dead man's coat can be worn at once (+3). The bench makes it full clothes (+6). | wreck-finds-decisions |
| A thrown flare pulls machines. Scarf, gloves and goggles are cut for now. | wreck-finds-decisions |
| Metal look = the Frontier v01 pictures. "Metal Slug" is withdrawn. | military-painted-metal |
| Material Maker for walls, not props. | military-painted-metal |
| Wall by day: not too much contrast. Check the scale. Columns get their own texture. | military-painted-metal |
| Player-built wall tiers: wood first, stone later (mined and hauled), steel late. Mining and stone hauling are not designed yet. | military-painted-metal |
| Grey-box crash props approved. The textured ones have no recorded answer. | story-v5-rebel-crash |
| Climb stamina = 1A, a thin line beside him. | ui-ammo-and-stamina-picks |
| Jump height stays 0.51 m, more air time first. Gap catch with bare hands. | climb-play-verdict-12-22 |
| Space at an edge jumps. Walking off climbs down. No push-off into another ledge for now. | climb-play-verdict-12-22 |
| Out of stamina = he falls and takes fall damage. | free-climb-by-gear |

## 22 December

| Decision | Source |
|---|---|
| Bare hands climb to 60 degrees. Gear is needed above that. The crawl is removed. | free-climb-by-gear |
| Dodge on Ctrl only. Jump on Space. | climb-play-verdict-12-22 |
| First night: wake at 20:00 with the rifle and about two magazines. A patrol of 3 to 5 comes. Nothing attacks after midnight. | story-v5-rebel-crash |
| Crash fires last long but not all night, and go out at different times. | story-v5-rebel-crash |
| No tree to fell near the crash. The axe may cut wreck pieces into sticks. | story-v5-rebel-crash |
| The hull and fire night needs about 5 to 6 wood trips. | first-night-fire-and-shelter |

## 18 to 20 December

| Decision | Source |
|---|---|
| Rebel mechanic, plane crash start, goal = open the Dome shield. No Engine. | story-v5-rebel-crash |
| The game starts at night, fully dark. | story-v5-rebel-crash |
| Hull alone freezes, fire alone freezes, hull and fed fire survives. | first-night-fire-and-shelter |
| The flash stuns everyone 2 s, the Watcher longer. 1 core = about 4 flashbangs. | flashbang-escape-idea |
| The Watcher has the one-eye face. | the-watcher-idea |
| Player animation comes from Mixamo. | animation-redo-mixamo |
| Floors on any wall height, 3 m cantilever, fall hurt 10 per 2 m. | floor-and-structure-decisions-12-20 |
| A placed ammo box refills his magazines when he stands near it. | first-raid-one-fun |
| Six gun types, eight levels, guns are found. Two guns and one melee tool carried. No wear. | weapon-loot-decisions-12-19 |
| The first sieges send one breaker. | balance-tiers-coop-decisions |
| Building is one grid-block system. Fences are the Minecraft wall shape, in wood. | build-grid-block-idea |
| Enemies drop components, wrecks give metal. Each enemy type drops exactly one named part (confirmed by the Lead, 23 Dec). | scrap-and-raw-materials-talk |
| No cold by day on low ground (once clothed). Cold by height, night and storm. | free-day-hard-night, frozen-soldiers-first-clothes |
| Weight and snow rejected as the siege fight. The fight is shooting, swarm and reload. | thaw-siege-design |
| First clothes come from frozen soldiers. | frozen-soldiers-first-clothes |
| Mods run in a fixed order first. Mods are limited by kind. One burst blast per enemy per trigger pull. | weapon-slots-direction |
| Every playground uses the game's own code and settings. No playground-only copies. | playground-standard |
| Every player action has a seen or heard answer. | every-action-answers |

## 9 to 17 December

| Decision | Source |
|---|---|
| 8 km world, rough circle, blizzard ring at the edge. | island-world-idea |
| Ice and wet rules approved (15 Dec): thick in the middle, thin near shore and moving water. It cracks and warns, then breaks under any load. Axe or shovel breaks it. A hole freezes over slowly. Wading or falling in = wet, and wet makes cold much stronger. | ice-and-wet-decisions-12-15 |
| Fire brief approved (10 Dec): wind feeds big fires and blows out small flames. Oil is a liquid fuel on the ground. | fire-realistic-oil-weapon |
| Full inventory: 10 on the bar, about 20 above it. Weight was added on 23 Dec. | inventory-direction-12-16 |
| Basket rule: ore, coal and charcoal travel in bulk only in a container that is itself hauled. A few loose lumps may sit in the pack. | inventory-direction-12-16 |
| Trees never come back. | gathering-rules-12-16 |
| No unexplained pale patches on metal. | texture-every-light-area-explains-itself |
| Life and warmth must be two separate reads. | exploration-and-cold-pillars |
| Bots prove no bugs. Balance is the director's. | bots-check-bugs-only |
| Dark is wanted. Add or tune lights, never ambient light. | dark-world-light-is-the-tool |
| Trains (late): raiders don't hunt trains, only the wagon that players ride. | train-system-approved |
| No dial faces with needles. | no-comic-gauges |

## Standing rules

| Rule | Source |
|---|---|
| Frank, cons first, no praise. | always-frank |
| One point per sentence. | one-point-per-sentence |
| No build before his yes to the plan. | plan-needs-approval |
| Pictures for every visual choice, one for each item he approves. | cards-need-visuals |
| No casino words in player text. | hide-casino-words |
| Low poly, 128 px textures. | ps2-art-style |
| No mp4 in commits. | no-videos-in-commits |

## How the checker uses "realistic world, free player"

- Not a finding: a tool, weapon, building or vehicle rule that is unrealistic.
- A finding: anything that makes cold, fire or weather less dependable.
- Source: the Lead's ruling, 23 Dec, from realistic-world-free-player.

## Open: do not treat as decided

- The HUD metal bracket look (UI-FRAME-1). He asked to try it.
- The blue flame: hotter, and hurts machines. His idea, 23 Dec. SYS-ENV-1 section 6a is a proposal.
- Whether 64 px per metre also holds for other buildings and props. The 1 Dec lock says 64 at stage 1 and 128 at stage 2.
- Wall trim pieces (ART-MM-4). Not approved or rejected.
- Heater ring = warmth, and orange = heat only (food-and-healing-system: "he did not answer those two").
- The font. B612 Bold is a stand-in (park-12-12-early, updates 354 and 355).
- Verdict on the textured crash props (park-12-12-early, update 354).
- Food details he was not asked about: eating time, heating time, injector crafting, berries.
- The top step: hanging monorail instead of the ground train approved on 5 Dec (game-concept-12-23: "idea").
- The vehicle and turret rules he was never asked about: 22 are listed in SYS-VEHICLE-1, section 9.
- Pack numbers apart from the limit: places, and what each item weighs (SYS-CARRY-1).
- Whether his body weight and heavy movement may be loosened. The Lead reads the liked feel as staying (realistic-world-free-player: "do not loosen them without asking").
- Gun mod sequence, gun building from parts, leagues, swarm boss.

## Records that clash

- Day length. `first-30-minutes-plan` and `fuel-day-clock-big-rounds` say 30 minutes. SYS-ENV-1, SYS-CARRY-1 and the turret sums in SYS-VEHICLE-1 use 20. No later decision found.
- `reports/Studio - Locked.md` stops at 8 December. The stale lines are in `reports/qa/locks-stale/LIST.md`.
- `food-and-healing-system` still puts the injector square bottom left. `ui-ammo-and-stamina-picks` is later and puts it on the right. The Lead confirmed the right side on 23 Dec.
- The description line of `ui-ammo-and-stamina-picks` still names 2A and the glowing line. Its own text replaces them.
- `gathering-rules-12-16` says trees never come back. `thaw-siege-design` says they grow back. Lead's ruling, 23 Dec: they never come back, and `thaw-siege-design` is a design note, not a decision.
