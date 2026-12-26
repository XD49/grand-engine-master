# SHEET-INDEX-1: the rows as tables

Made by `build.py` from `index.py`. Do not edit by hand.

## World

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `world.day_min` | on | Length of the day | 20 | minutes | SYS-SHEET-1.md | STAND-IN, Lead's | DECISIONS: 'Game day = 30 minutes, 20 + 10 (the Lead's ruling)' | yes |
| `world.night_min` | on | Length of the night | 10 | minutes | SYS-SHEET-1.md | DECIDED | '10 minutes night is okay', memory/story-v5-rebel-crash | yes |
| `world.turn_min` | on | Light turns at dusk and dawn over | 2 | minutes | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `world.start_hour` | on | The sleeper play starts at | 20 | clock hour | SYS-SHEET-1.md | DECIDED | Wakes at 20:00, memory/story-v5-rebel-crash | yes |
| `world.day_air_c` | on | Air by day, before the cold shift | 0.5 | °C | SYS-SHEET-1.md | STAND-IN, the game's code | Only the sum with the shift is decided: a flat day feels -6, memory/loop-play-verdict-12-19 | yes |
| `world.dusk_air_c` | on | Air at dusk, before the cold shift | -4 | °C | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `world.dawn_air_c` | on | Air at the coldest hour, before the cold shift | -14 | °C | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `world.cold_shift_c` | on | The whole world is colder by | -6.5 | °C | SYS-SHEET-1.md | STAND-IN, the game's code | Only the sum with the day air is decided: a flat day feels -6, memory/loop-play-verdict-12-19 | yes |
| `world.wind_day_ms` | on | Wind by day | 1.2 | m/s | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `world.wind_dusk_ms` | on | Wind at dusk | 0.5 | m/s | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `world.wind_night_ms` | on | Wind at night | 6 | m/s | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `world.dusk_calm_min` | on | The evening stays calm for | 3 | minutes | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `night.arc_pow` | on | Shape of the night's cold: 1 is a straight line, 3 is cold soon | 3 |  | SYS-SHEET-1.md | STAND-IN, the game's code | Read by the check only, so the sheet's formulas hold | yes |
| `night.wind_rise_s` | on | The night wind rises over | 32 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | Read by the check only, so the sheet's formulas hold | yes |
| `height.c_per_m` | new | Colder for each metre up | 0.06 | °C | SYS-CLIMB-1.md | STAND-IN, the game's code | In the game today, read by the page. The code says he agreed to this scale, but I found no note of it | yes |
| `height.wind_from_m` | new | Wind grows from this high over the valley floor | 20 | m | SYS-COLD-GATE-1.md | DECIDED | His answer to card sys-cold-gate-1, DECISIONS (24 Dec). The game still has another rule | no |
| `height.wind_per_m` | new | ... by, each metre | 0.05 | m/s | SYS-COLD-GATE-1.md | DECIDED | His answer to card sys-cold-gate-1, DECISIONS (24 Dec). The game still has another rule | no |
| `height.wind_to_m` | new | ... up to | 50 | m | SYS-COLD-GATE-1.md | DECIDED | His answer to card sys-cold-gate-1, DECISIONS (24 Dec). The game still has another rule | no |
| `height.wind_now_share` | new | Today's rule: the wind grows, each 10 m up, by | 0.033 | share | SYS-CLIMB-1.md | STAND-IN, the game's code | The decided curve takes its place. Until then this is what he feels | yes |
| `height.wind_most_x` | new | Today's rule: the wind grows to at most | 2 | times | code only | STAND-IN, the game's code | Goes away with today's rule | yes |

## Cold

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `cold.rate` | on | Warmth lost each second for each degree under 0 | 0.104 | points | SYS-SHEET-1.md | STAND-IN, Lead's | The Lead's order COLD-ZERO-1, memory/cold-zero-rule. The rule is the director's, this number is not | yes |
| `cold.health_drain_x` | on | At warmth 0, health falls this many times as fast | 1.5 | times | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `cold.health_back` | on | Health that comes back each second | 0.67 | points | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `cold.health_back_from` | on | ... only when warmth is at least | 50 | points | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `cold.coat_c` | on | A dead man's coat | 3 | °C | SYS-SHEET-1.md | DECIDED | A dead man's coat gives +3, memory/wreck-finds-decisions | yes |
| `cold.clothes_c` | on | The clothes he makes | 6 | °C | SYS-SHEET-1.md | DECIDED | Made clothes give +6, memory/loop-play-verdict-12-19 | yes |
| `cold.wall_stops` | on | Full walls stop this share of the wind | 0.85 | share | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `cold.wake_warmth` | on | After death he wakes with warmth | 30 | points | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `cold.wake_health` | on | After death he wakes with health | 50 | points | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |

## Fire

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `fire.burn_speed` | on | Wood burns this many times real speed | 3 | times | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `fire.wood_lasts_x` | on | ... and then lasts this many times longer | 3 | times | SYS-SHEET-1.md | STAND-IN, the game's code | The director's yes is for the 7-minute log (fire.log_min). This number follows from it and is not changed yet | yes |
| `fire.life_s` | on | A piece 1 cm thick, in real life | 120 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `fire.life_pow` | on | Thicker wood lasts longer by thickness to the power | 1.6 |  | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `fire.ember_share` | on | The flame ends when this share of the wood is left | 0.15 | share | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `fire.ember_life_share` | on | Embers last this share of the piece's life | 0.3 | share | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `fire.wind_eats` | on | Each m/s of wind burns wood faster by | 0.25 | share | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `fire.wind_heat_ms` | on | Wind at which a fire's felt heat is down to 37% | 6.2 | m/s | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `fire.warm_edge_m` | on | Warm circle of the smallest fire | 2.4 | m | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `fire.warm_edge_per_kw` | on | ... and wider with the root of its strength (kW), times | 0.74 | m | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `wood.wind_feed` | on | Wind makes a well-fed fire burn faster by up to this share, full at 8 m/s | 0.6 | share | SYS-SHEET-1.md | STAND-IN, the game's code | Read by the check only, so the sheet's formulas hold | yes |
| `wood.kindling_cm` | on | Kindling, thickness | 1 | cm | SYS-SHEET-1.md | STAND-IN, the game's code | Read by the check only, so the sheet's formulas hold | yes |
| `wood.stick_cm` | on | Stick, thickness | 2 | cm | SYS-SHEET-1.md | STAND-IN, the game's code | Read by the check only, so the sheet's formulas hold | yes |
| `wood.log_cm` | on | Split log, thickness | 11 | cm | SYS-SHEET-1.md | STAND-IN, the game's code | Read by the check only, so the sheet's formulas hold | yes |
| `wood.round_cm` | on | Round, thickness | 25 | cm | SYS-SHEET-1.md | STAND-IN, the game's code | Read by the check only, so the sheet's formulas hold | yes |
| `fire.log_min` | new | A log burns, in still air | 7 | minutes | SYS-COAL-2.md | DECIDED | 'yes', memory/fire-easy-juggling-hard (24 Dec). Not in the game | no |
| `coal.nights` | new | A crate of coal lasts | 3 | nights | SYS-COAL-2.md | DECIDED | 'yes yes yes to both', DECISIONS (24 Dec, card sys-coal-2) | no |
| `coal.lumps` | new | Lumps in a crate | 20 | lumps | SYS-COAL-2.md | STAND-IN, Systems' | Hotter and longer than wood is decided, not how much, memory/fire-easy-juggling-hard | no |
| `coal.crate_min` | new | A crate burns, in still air | 100 | minutes | SYS-COAL-2.md | STAND-IN, Systems' | Hotter and longer than wood is decided, not how much, memory/fire-easy-juggling-hard | no |
| `coal.heat_x` | new | Coal's heat, times wood's | 1.2 | times | SYS-COAL-2.md | STAND-IN, Systems' | Hotter and longer than wood is decided, not how much, memory/fire-easy-juggling-hard | no |

## Food

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `injector.health` | new | Injector gives | 50 | health | SYS-FOOD-2.md | DECIDED | His yes to the card, memory/food-and-healing-system | playground |
| `injector.over_s` | new | ... over | 2.5 | seconds | SYS-FOOD-2.md | DECIDED | His yes to the card, memory/food-and-healing-system | playground |
| `injector.wait_s` | new | Before the next one | 15 | seconds | SYS-FOOD-2.md | DECIDED | His yes to the card, memory/food-and-healing-system | playground |
| `injector.use_s` | new | Using it takes | 1 | seconds | SYS-FOOD-2.md | STAND-IN, Systems' | From the page | playground |
| `heal.hurt_wait_s` | new | After a hurt, fire and food heal nothing for | 5 | seconds | SYS-FOOD-2.md | DECIDED | His yes to the card, memory/food-and-healing-system | playground |
| `heal.per_degree` | new | Warmth heals, for each degree above 0 | 0.04 | health a second | SYS-FOOD-2.md | STAND-IN, Systems' | Only the rule is decided: none at 0 or colder | playground |
| `heal.most` | new | ... at most | 1 | health a second | SYS-FOOD-2.md | STAND-IN, Systems' | From the page | playground |
| `food.heal` | new | Fed, he heals | 0.4 | health a second | SYS-FOOD-2.md | STAND-IN, Systems' | From the page | playground |
| `food.eat_s` | new | Eating takes | 3 | seconds | SYS-FOOD-2.md | STAND-IN, Systems' | From the page | playground |
| `food.heat_s` | new | Heating a tin at a fire takes | 20 | seconds | SYS-FOOD-2.md | STAND-IN, Systems' | From the page | playground |
| `food.tin_hot_c` | new | Tin: hot, warmer by | 4 | °C | SYS-FOOD-2.md | STAND-IN, Systems' | From the page | playground |
| `food.tin_hot_stamina` | new | Tin: hot, stamina | 2 | a second | SYS-FOOD-2.md | STAND-IN, Systems' | From the page | playground |
| `food.tin_hot_s` | new | Tin: hot, lasts | 90 | seconds | SYS-FOOD-2.md | STAND-IN, Systems' | From the page | playground |
| `food.tin_cold_stamina` | new | Tin: cold, stamina | 1 | a second | SYS-FOOD-2.md | STAND-IN, Systems' | From the page | playground |
| `food.tin_cold_s` | new | Tin: cold, lasts | 45 | seconds | SYS-FOOD-2.md | STAND-IN, the game's code | The page says 90 | playground |
| `food.bar_hot_c` | new | Ration bar: hot, warmer by | 2 | °C | SYS-FOOD-2.md | STAND-IN, Systems' | From the page | playground |
| `food.bar_hot_stamina` | new | Ration bar: hot, stamina | 1.5 | a second | SYS-FOOD-2.md | STAND-IN, the game's code | The page says 2 | playground |
| `food.bar_hot_s` | new | Ration bar: hot, lasts | 90 | seconds | SYS-FOOD-2.md | STAND-IN, Systems' | From the page | playground |
| `food.bar_cold_stamina` | new | Ration bar: cold, stamina | 1.5 | a second | SYS-FOOD-2.md | STAND-IN, the game's code | The page says 1 | playground |
| `food.bar_cold_s` | new | Ration bar: cold, lasts | 75 | seconds | SYS-FOOD-2.md | STAND-IN, the game's code | The page says 90 | playground |
| `food.officer_hot_c` | new | Officer's ration: hot, warmer by | 4 | °C | SYS-FOOD-2.md | STAND-IN, Systems' | From the page | playground |
| `food.officer_hot_stamina` | new | Officer's ration: hot, stamina | 2 | a second | SYS-FOOD-2.md | STAND-IN, Systems' | From the page | playground |
| `food.officer_hot_s` | new | Officer's ration: hot, lasts | 240 | seconds | SYS-FOOD-2.md | STAND-IN, Systems' | From the page | playground |
| `food.officer_cold_stamina` | new | Officer's ration: cold, stamina | 1 | a second | SYS-FOOD-2.md | STAND-IN, Systems' | From the page | playground |
| `food.officer_cold_s` | new | Officer's ration: cold, lasts | 120 | seconds | SYS-FOOD-2.md | STAND-IN, the game's code | The page says 240 | playground |

## States

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `burn.hp_s` | new | Standing in a big fire takes | 10 | health a second | SYS-STATE-1.md | STAND-IN, the game's code | In the game today, read by the page | yes |
| `burn.from_kw` | new | ... from a fire of | 3 | kW | SYS-STATE-1.md | STAND-IN, the game's code | In the game today, read by the page | yes |
| `burn.full_kw` | new | ... and in full at | 8 | kW | SYS-STATE-1.md | STAND-IN, the game's code | In the game today, read by the page | yes |
| `burn.ember_hp_s` | new | Standing on embers takes | 1 | health a second | SYS-STATE-1.md | STAND-IN, the game's code | In the game today, read by the page | yes |
| `oil.burn_hp_s` | new | Oiled and burning takes | 8 | health a second | SYS-STATE-1.md | STAND-IN, Systems' | From the page | no |
| `oil.burn_s` | new | ... for | 5 | seconds | SYS-STATE-1.md | STAND-IN, Systems' | From the page | no |
| `oil.wears_off_s` | new | Oil wears off after | 90 | seconds | SYS-STATE-1.md | DECIDED | 'oil 90 s, water never washes it', memory/game-concept-12-23 | no |
| `frost.drain_x` | new | Frostbite: cold takes health faster, times | 1.5 | times | SYS-STATE-1.md | STAND-IN, Systems' | From the page | no |
| `wet.chill_c` | new | Soaked: feels colder by | 15 | °C | SYS-STATE-1.md | STAND-IN, the game's code | In the ice playground | playground |
| `move.dive_stamina` | new | A dive costs | 18 | stamina | SYS-STATE-1.md | STAND-IN, the game's code | In the game today, read by the page | yes |
| `stone.big_health` | new | A big falling stone takes | 60 | health | SYS-ENV-1.md | DECIDED | 60 of 100, memory/realistic-world-free-player | no |
| `oil.can_l` | new | The oil can holds | 10 | litres | SYS-ENV-1.md | DECIDED | memory/realistic-world-free-player | no |

## Player

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `fall.at_2m` | new | A fall of 2 m takes | 10 | health | memory note only | DECIDED | memory/floor-and-structure-decisions-12-20 | yes |
| `fall.per_m` | new | Each metre more takes | 10 | health | memory note only | STAND-IN, Lead's | DECISIONS names it the Lead's number | yes |
| `jump.high_m` | new | Jump: height | 0.51 | m | memory note only | DECIDED | 'try add just more air time first', memory/climb-play-verdict-12-22 | yes |
| `climb.bare_deg` | new | Bare hands climb up to | 60 | ° | SYS-CLIMB-1.md | DECIDED | memory/free-climb-by-gear | yes |

## Pack

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `pack.places` | new | Places in the pack, besides the bar | 30 | places | SYS-CARRY-1.md | DECIDED | 'Yes to 40', memory/inventory-direction-12-16 | yes |
| `pack.bar` | new | Places on the bar | 10 | places | SYS-CARRY-1.md | DECIDED | 'Yes to 40', memory/inventory-direction-12-16 | yes |
| `pack.slow_from` | new | Slow over this weight | 500 | weight | SYS-CARRY-1.md | DECIDED | Over 500 he is slow, top 600, climbing double, memory/inventory-direction-12-16 | playground |
| `pack.top` | new | Nothing more goes in over | 600 | weight | SYS-CARRY-1.md | DECIDED | Over 500 he is slow, top 600, climbing double, memory/inventory-direction-12-16 | playground |
| `pack.climb_x` | new | Over the limit, climbing costs | 2 | times | SYS-CARRY-1.md | DECIDED | Over 500 he is slow, top 600, climbing double, memory/inventory-direction-12-16 | playground |
| `pack.slow_x` | new | Over the limit, walks at | 0.6 | times | SYS-CARRY-1.md | STAND-IN, Systems' | That he is slow is decided, not how slow | playground |
| `pack.stick_weight` | new | Stick: weight | 2 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.stick_stack` | new | Stick: in one place | 50 | in a place | SYS-CARRY-1.md | DECIDED | The Lead's first number, his yes, memory/wood-and-building-rules-12-18 | yes |
| `pack.kindling_weight` | new | Kindling: weight | 0.5 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.kindling_stack` | new | Kindling: in one place | 50 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.burnt_weight` | new | Light burnt piece: weight | 5 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.burnt_stack` | new | Light burnt piece: in one place | 10 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.cobble_weight` | new | Loose stone: weight | 2 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.cobble_stack` | new | Loose stone: in one place | 50 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.reeds_weight` | new | Reeds: weight | 0.5 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.reeds_stack` | new | Reeds: in one place | 50 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.matches_weight` | new | Matches: weight | 0 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.matches_stack` | new | Matches: in one place | 50 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.scrap_weight` | new | Cloth (called scrap): weight | 1 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.scrap_stack` | new | Cloth (called scrap): in one place | 50 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.core_weight` | new | Core: weight | 10 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.core_stack` | new | Core: in one place | 1 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.axe_weight` | new | Stone axe: weight | 5 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.axe_stack` | new | Stone axe: in one place | 1 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.tin_weight` | new | Tin of food: weight | 1 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.tin_stack` | new | Tin of food: in one place | 10 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.bar_weight` | new | Ration bar: weight | 0.5 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.bar_stack` | new | Ration bar: in one place | 20 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.officer_weight` | new | Officer's ration: weight | 1 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.officer_stack` | new | Officer's ration: in one place | 10 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.injector_weight` | new | Injector: weight | 1 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.injector_stack` | new | Injector: in one place | 2 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.rifle_mag_weight` | new | Rifle magazine: weight | 1 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.mag_weight` | new | Light gun magazine: weight | 0.5 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.mag_stack` | new | Light gun magazine: in one place | 16 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.shell_weight` | new | Launcher shell: weight | 2 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.shell_stack` | new | Launcher shell: in one place | 10 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.rifle_weight` | new | Rifle: weight | 10 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.rifle_stack` | new | Rifle: in one place | 1 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.launcher_weight` | new | Launcher: weight | 20 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.launcher_stack` | new | Launcher: in one place | 1 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.stone_weight` | new | Stone block: weight | 20 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | Decided only: metal and stone are heavy on purpose. Not this number | yes |
| `pack.stone_stack` | new | Stone block: in one place | 20 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.metal_weight` | new | Metal: weight | 20 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | Decided only: metal and stone are heavy on purpose. Not this number | yes |
| `pack.metal_stack` | new | Metal: in one place | 20 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.component_weight` | new | Machine part: weight | 1 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.component_stack` | new | Machine part: in one place | 50 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.powder_weight` | new | Powder: weight | 0.5 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.powder_stack` | new | Powder: in one place | 50 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.flare_weight` | new | Flare: weight | 1 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.flare_stack` | new | Flare: in one place | 10 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.flashbang_weight` | new | Flashbang: weight | 1 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.flashbang_stack` | new | Flashbang: in one place | 10 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.blanket_weight` | new | Blanket: weight | 3 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.blanket_stack` | new | Blanket: in one place | 1 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.pistol_weight` | new | Pistol: weight | 4 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.pistol_stack` | new | Pistol: in one place | 1 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.shotgun_weight` | new | Shotgun: weight | 10 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.shotgun_stack` | new | Shotgun: in one place | 1 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.sniper_weight` | new | Sniper: weight | 15 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.sniper_stack` | new | Sniper: in one place | 1 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.mg_weight` | new | Machine gun: weight | 25 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.mg_stack` | new | Machine gun: in one place | 1 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.pistol_mag_weight` | new | Pistol mag: weight | 0.5 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.pistol_mag_stack` | new | Pistol mag: in one place | 10 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.shotgun_shells_weight` | new | Shotgun shells: weight | 1 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.shotgun_shells_stack` | new | Shotgun shells: in one place | 10 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.sniper_clip_weight` | new | Sniper clip: weight | 0.5 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.sniper_clip_stack` | new | Sniper clip: in one place | 10 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.mg_belt_weight` | new | Machine gun belt: weight | 5 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.mg_belt_stack` | new | Machine gun belt: in one place | 4 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.mod_weight` | new | Mod: weight | 1 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.mod_stack` | new | Mod: in one place | 1 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.coat_weight` | new | Coat: weight | 5 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.coat_stack` | new | Coat: in one place | 1 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.clothes_weight` | new | Clothes: weight | 10 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.clothes_stack` | new | Clothes: in one place | 1 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.pickaxe_weight` | new | Pickaxe: weight | 8 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.pickaxe_stack` | new | Pickaxe: in one place | 1 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.mount_weight` | new | Gun mount: weight | 30 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.mount_stack` | new | Gun mount: in one place | 1 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |
| `pack.coal_weight` | new | Coal: weight | 10 | weight | SYS-CARRY-1.md | STAND-IN, Systems' | His scale, about 500, is decided. Each weight is Systems' | yes |
| `pack.coal_stack` | new | Coal: in one place | 5 | in a place | SYS-CARRY-1.md | STAND-IN, Systems' | Systems' stand-in from the page | yes |

## Guns

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `rifle.damage` | on | Damage of one round | 10 | health | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `rifle.rounds_per_s` | on | Rounds a second | 10 | rounds | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `rifle.magazine` | on | Rounds in a magazine | 45 | rounds | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `rifle.reload_s` | on | Reload | 2 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `rifle.start_spare` | on | Spare magazines that come with the rifle | 1 | magazines | SYS-SHEET-1.md | DECIDED | 'about two magazines' with the one in the gun, memory/story-v5-rebel-crash | yes |
| `rifle.most_spare` | on | The most spare magazines he carries | no cap | magazines | SYS-SHEET-1.md | DECIDED | No cap: 'as many as the stack can take', memory/magazines-in-the-pack. This row goes away as a limit. The code's 6 is now the row crash.case_fills_to | yes |
| `axe.damage` | on | Axe, one hit | 30 | health | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `pack.magazines_per_slot` | tab | Magazines in one pack slot | 6 | magazines | SYS-SHEET-1.md | DECIDED | 'Agree to all.', memory/magazines-in-the-pack | yes |

## Finds

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `crash.ammo_cases` | on | Ammo cases at the crash | 5 | cases | SYS-SHEET-1.md | DECIDED | The five cases stay, DECISIONS (24 Dec, ammo box row) | yes |
| `crash.case_magazines` | on | Magazines in one case | 1 | magazines | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `sleeper.box_magazines` | on | Magazines in the box at a sleeper | 10 | magazines | SYS-SHEET-1.md | STAND-IN, the game's code | The box is decided, 'Yes, ammo box at the sleeper', memory/first-raid-verdict-12-20. The 10 is not | yes |
| `crash.injectors` | on | Health injectors in the wreck | 1 | injectors | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `pack.most_injectors` | on | The most injectors he carries | 2 | injectors | SYS-SHEET-1.md | DECIDED | Carry 2, memory/food-and-healing-system | yes |
| `soldier.injector_share` | on | Frozen soldiers with an injector | 0.125 | share | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `soldier.food_share` | on | Frozen soldiers with a food bar | 0.25 | share | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `soldier.cloth_least` | on | Cloth on one soldier, at least | 1 | cloth | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `soldier.cloth_most` | on | Cloth on one soldier, at most | 2 | cloth | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `clothes.cloth` | on | Cloth for the clothes he makes, with the dead man's coat on | 3 | cloth | SYS-SHEET-1.md | DECIDED | The coat and 3 cloth, as built, memory/radar-and-charger-answers-12-25 | yes |
| `clothes.cloth_no_coat` | on | Cloth for the clothes he makes, without the coat | 6 | cloth | SYS-SHEET-1.md | DECIDED | Without the coat 6 cloth, DECISIONS (25 Dec) | yes |
| `crash.case_fills_to` | tab | A case fills him up to | 6 | magazines | SYS-SHEET-1.md | DECIDED | 'Agree to all.' Holding F takes more, memory/magazines-in-the-pack | yes |
| `wreck1.wood` | new | The small wreck: pieces of wood | 10 | pieces | SYS-FINDS-1.md | DECIDED | The small wreck with ten pieces of wood is approved, DECISIONS (24 Dec) | no |
| `wreck1.metal` | new | The small wreck: metal | 40 | metal | SYS-FINDS-1.md | STAND-IN, Systems' | From the page | no |
| `wreck1.matches` | new | The small wreck: matches | 2 | matches | SYS-FINDS-1.md | STAND-IN, Systems' | From the page | no |
| `wreck1.powder` | new | The small wreck: powder | 2 | powder | SYS-FINDS-1.md | STAND-IN, Systems' | From the page | no |
| `wreck1.injector` | new | The small wreck: injectors | 1 | injectors | SYS-FINDS-1.md | STAND-IN, Systems' | From the page | no |
| `wreck1.ration` | new | The small wreck: officer's rations | 1 | rations | SYS-FINDS-1.md | STAND-IN, Systems' | From the page | no |
| `chute.powder` | new | Chute crate: powder | 1 | powder | SYS-SMALL-FINDS-1.md | STAND-IN, Systems' | From the later page of two | no |
| `chute.tin` | new | Chute crate: tins | 1 | tins | SYS-SMALL-FINDS-1.md | STAND-IN, Systems' | From the later page of two | no |
| `chute.cloth` | new | Chute crate: cloth | 3 | cloth | SYS-SMALL-FINDS-1.md | STAND-IN, Systems' | From the later page of two | no |
| `camp.powder` | new | Dead soldier's camp: powder | 1 | powder | SYS-SMALL-FINDS-1.md | STAND-IN, Systems' | From the later page of two | no |
| `camp.matches` | new | Dead soldier's camp: matches | 2 | matches | SYS-SMALL-FINDS-1.md | STAND-IN, Systems' | From the later page of two | no |
| `camp.cloth` | new | Dead soldier's camp: cloth | 1 | cloth | SYS-SMALL-FINDS-1.md | STAND-IN, Systems' | From the later page of two | no |
| `tree.burnt_stick` | new | A burnt tree: sticks | 12 | sticks | SYS-SMALL-FINDS-1.md | STAND-IN, Systems' | From the later page of two | no |
| `pond.reeds` | new | A pond: reeds | 6 | reeds | SYS-SMALL-FINDS-1.md | STAND-IN, Systems' | From the later page of two | no |
| `rock.stones` | new | A rock: loose stones | 3 | stones | SYS-SMALL-FINDS-1.md | STAND-IN, Systems' | From the later page of two | no |

## Building

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `build.wall_stick` | new | Wood wall piece | 3 | sticks | SYS-COST-1.md | DECIDED | His answer to the card, DECISIONS (24 Dec, card sys-cost-1) | yes |
| `build.floor_stick` | new | Floor or roof piece | 2 | sticks | SYS-COST-1.md | DECIDED | His answer to the card, DECISIONS (24 Dec, card sys-cost-1) | yes |
| `build.leanto_stick` | new | Lean-to | 24 | sticks | SYS-COST-1.md | DECIDED | His answer to the card, DECISIONS (24 Dec, card sys-cost-1) | no |
| `build.stairs_stick` | new | Stairs | 3 | sticks | SYS-COST-1.md | STAND-IN, the game's code | The code's price, never asked | yes |
| `build.stone_wall_block` | new | Stone wall piece | 3 | stone blocks | SYS-COST-1.md | STAND-IN, Systems' | Not built | no |
| `build.bench_stick` | new | Bench: sticks, where the stick rules are on | 12 | sticks | SYS-COST-1.md | STAND-IN, the game's code | The price of the bench is an open question to him | playground |
| `build.bench_wood` | new | Bench: thin dead wood, in the crash world | 4 | pieces | CRAFT-1.md | STAND-IN, the game's code | The price of the bench is an open question to him | yes |
| `build.campfire_stone` | new | Campfire: loose stones | 3 | stones | SYS-COST-1.md | STAND-IN, Systems' | From the page. The Lead wanted the campfire priced | no |
| `build.campfire_stick` | new | Campfire: sticks | 2 | sticks | SYS-COST-1.md | STAND-IN, Systems' | From the page. The Lead wanted the campfire priced | no |
| `build.campfire_kindling` | new | Campfire: kindling | 3 | kindling | SYS-COST-1.md | STAND-IN, Systems' | From the page. The Lead wanted the campfire priced | no |
| `build.reach_m` | new | A floor may hang out | 3 | m | memory note only | DECIDED | 3 m cantilever, memory/floor-and-structure-decisions-12-20 | yes |
| `wood.stick_per_m` | new | Sticks from 1 m of log | 8 | sticks | SYS-COST-1.md | DECIDED | His yes to the Lead's first numbers, memory/wood-and-building-rules-12-18 | yes |
| `wood.kindling_per_stick` | new | Kindling from one stick | 3 | kindling | SYS-COST-1.md | DECIDED | His yes to the Lead's first numbers, memory/wood-and-building-rules-12-18 | yes |
| `axe.strikes` | new | A stone axe lasts | 120 | strikes | SYS-COST-1.md | STAND-IN, the game's code | In the game today, read by the page | yes |
| `wood.big_tree_strikes` | new | A big tree falls after | 50 | strikes | SYS-COST-1.md | STAND-IN, the game's code | In the game today, read by the page | yes |
| `axe.cost_stick` | new | A stone axe: sticks | 1 | sticks | SYS-COST-1.md | STAND-IN, the game's code | In the game today | yes |
| `axe.cost_stone` | new | A stone axe: stones | 1 | stones | SYS-COST-1.md | STAND-IN, the game's code | In the game today | yes |

## Crafting

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `craft.mag_powder` | tab | Magazine, 45 rounds: powder | 1 | powder | CRAFT-1.md | STAND-IN, Systems' | The recipe is agreed, memory/wreck-finds-decisions. The Lead proposed 1 and 1 | no |
| `craft.mag_metal` | tab | Magazine, 45 rounds: metal | 1 | metal | CRAFT-1.md | STAND-IN, Systems' | The recipe is agreed, memory/wreck-finds-decisions. The Lead proposed 1 and 1 | no |
| `craft.pick_metal` | tab | Pickaxe: metal | 4 | metal | CRAFT-1.md | STAND-IN, Systems' | Systems' price from SYS-PRICE-1 | no |
| `craft.pick_stick` | tab | Pickaxe: stick | 2 | stick | CRAFT-1.md | STAND-IN, Systems' | Systems' price from SYS-PRICE-1 | no |
| `craft.pick_part` | tab | Pickaxe: part_small | 1 | part_small | CRAFT-1.md | STAND-IN, Systems' | That it needs one is decided, memory/game-concept-12-23. How many is Systems' | no |
| `craft.sledge_log` | tab | Sledge: log | 4 | log | CRAFT-1.md | STAND-IN, the game's code | In the game today | yes |
| `craft.sledge_reeds` | tab | Sledge: reeds | 6 | reeds | CRAFT-1.md | STAND-IN, the game's code | In the game today | yes |
| `craft.seconds` | tab | Any recipe takes | 3 | seconds | CRAFT-1.md | STAND-IN, Systems' | The game makes it at once today | no |
| `craft.reach_m` | new | The bench takes materials from the ground within | 5 | m | CRAFT-1.md | STAND-IN, Systems' | The code has 4.5 m, for logs only | no |
| `craft.small_one_in` | tab | Small machines: one part in every ... bodies | 20 | bodies | CRAFT-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `craft.small_count` | tab | Small machine: parts in that body | 1 | parts | CRAFT-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `craft.charger_one_in` | tab | Chargers: one part in every ... bodies | 1 | bodies | CRAFT-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `craft.charger_count` | tab | Charger: parts in that body | 1 | parts | CRAFT-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `craft.crash_metal` | tab | Metal in the crashed plane | 8 | metal | CRAFT-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |

## Gear

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `gear.suit_cloth` | tab | Flight suit, mended: cloth | 3 | cloth | SYS-GEAR-1.md | STAND-IN, Systems' | Only if the suit is found torn, which he has not decided | no |
| `gear.lining_cloth` | tab | Core lining, one piece (3 at most): cloth | 1 | cloth | SYS-GEAR-1.md | STAND-IN, Systems' | Systems' price. No price of gear is decided | no |
| `gear.lining_small_part` | tab | Core lining, one piece (3 at most): small part | 1 | small part | SYS-GEAR-1.md | STAND-IN, Systems' | Systems' price. No price of gear is decided | no |
| `gear.lining_core` | tab | Core lining, one piece (3 at most): core | 1 | core | SYS-GEAR-1.md | STAND-IN, Systems' | Systems' price. No price of gear is decided | no |
| `gear.slot1_metal` | tab | First slot on the rifle: metal | 8 | metal | SYS-GEAR-1.md | STAND-IN, Systems' | Systems' price. No price of gear is decided | no |
| `gear.slot1_gun_part` | tab | First slot on the rifle: gun part | 1 | gun part | SYS-GEAR-1.md | STAND-IN, Systems' | Systems' price. No price of gear is decided | no |
| `gear.slot1_core` | tab | First slot on the rifle: core | 1 | core | SYS-GEAR-1.md | STAND-IN, Systems' | Systems' price. No price of gear is decided | no |
| `gear.slot2_metal` | tab | Second slot on the rifle: metal | 12 | metal | SYS-GEAR-1.md | STAND-IN, Systems' | Systems' price. No price of gear is decided | no |
| `gear.slot2_gun_part` | tab | Second slot on the rifle: gun part | 2 | gun part | SYS-GEAR-1.md | STAND-IN, Systems' | Systems' price. No price of gear is decided | no |
| `gear.slot2_core` | tab | Second slot on the rifle: core | 2 | core | SYS-GEAR-1.md | STAND-IN, Systems' | Systems' price. No price of gear is decided | no |
| `gear.mod1_metal` | tab | The small machine's part, fitted: metal | 2 | metal | SYS-GEAR-1.md | STAND-IN, Systems' | Systems' price. No price of gear is decided | no |
| `gear.mod1_small_part` | tab | The small machine's part, fitted: small part | 4 | small part | SYS-GEAR-1.md | STAND-IN, Systems' | Systems' price. No price of gear is decided | no |
| `gear.mod2_metal` | tab | The charger's part, fitted: metal | 2 | metal | SYS-GEAR-1.md | STAND-IN, Systems' | Systems' price. No price of gear is decided | no |
| `gear.mod2_charger_part` | tab | The charger's part, fitted: charger part | 1 | charger part | SYS-GEAR-1.md | STAND-IN, Systems' | Systems' price. No price of gear is decided | no |
| `gear.gun2_metal` | tab | Second gun, plain: metal | 16 | metal | SYS-GEAR-1.md | STAND-IN, Systems' | Systems' price. No price of gear is decided | no |
| `gear.gun2_gun_part` | tab | Second gun, plain: gun part | 1 | gun part | SYS-GEAR-1.md | STAND-IN, Systems' | Systems' price. No price of gear is decided | no |
| `gear.flash_core` | tab | Flashbangs, four: core | 1 | core | SYS-GEAR-1.md | DECIDED | One core makes about four, memory/flashbang-escape-idea | no |
| `gear.flash_makes` | tab | Flashbangs from one core | 4 | flashbangs | SYS-GEAR-1.md | DECIDED | '1 core = about 4 flashbangs', a number to tune, memory/flashbang-escape-idea | no |
| `gear.flash_carried` | new | Flashbangs he carries, at most | 2 | flashbangs | SYS-GEAR-1.md | DECIDED | 'max 2 flashbangs carried', memory/the-watcher-idea | no |
| `gear.suit_c` | tab | Flight suit: warmer by | 9 | °C | SYS-GEAR-1.md | STAND-IN, Systems' | From SYS-FINDS-1. Not decided | no |
| `gear.lining_c` | tab | One lining piece: warmer by | 1 | °C | SYS-GEAR-1.md | STAND-IN, Systems' | Systems' stand-in | no |
| `gear.clothes_wind_ms` | tab | Made clothes keep out wind up to | 2 | m/s | SYS-GEAR-1.md | DECIDED | 'Yes to both.', DECISIONS (24 Dec, card sys-wreck-3) | no |
| `gear.suit_wind_ms` | tab | The flight suit keeps out wind up to | 4 | m/s | SYS-GEAR-1.md | DECIDED | 'Yes to both.', DECISIONS (24 Dec, card sys-wreck-3) | no |
| `trip.fail` | tab | Of ten sieges, this many bring no core home | 0 | sieges | SYS-GEAR-1.md | STAND-IN, Systems' | Not known. The director won his one raid. The test bot's tries had no ammo box, so they do not answer it. | no |
| `trip.shot` | tab | Magazines he shoots in one siege | 10 | magazines | SYS-GEAR-1.md | STAND-IN, Systems' | My own count of one raid, 8 to 10. Not measured in a play. | no |
| `trip.me` | tab | Metal he brings home from one wreck trip | 17 | metal | SYS-GEAR-1.md | STAND-IN, Systems' | SYS-FINDS-1: a wreck holds 40, and he can carry about 17 of them. | no |
| `trip.po` | tab | Powder in one wreck | 2 | powder | SYS-GEAR-1.md | STAND-IN, Systems' | SYS-FINDS-1. | no |
| `trip.gu` | tab | Aircraft gun parts in one high wreck | 2 | parts | SYS-GEAR-1.md | STAND-IN, Systems' | Mine. The part itself is new. | no |
| `trip.cl0` | tab | Cloth at the crash | 4 | cloth | SYS-GEAR-1.md | STAND-IN, Systems' | As planned today. The Level Designer has asked for 1. | no |
| `gear.binoculars` | new | Binoculars: price |  |  | SYS-GEAR-1.md | MISSING | He asked for them after the sleeper play, memory/sleeper-play-1-12-24 | no |
| `gear.boss_reward` | new | What each boss gives |  |  | SYS-GEAR-1.md | MISSING | The kind is decided, no number exists | no |
| `gear.grade_share` | new | How often each grade drops: normal, rare, special, unique |  |  | SYS-GEAR-1.md | MISSING | The kind is decided, no number exists | no |
| `gear.modifier_size` | new | How big a modifier on a found thing is, by grade |  |  | SYS-GEAR-1.md | MISSING | The kind is decided, no number exists | no |
| `gear.modifier_count` | new | How many modifiers each grade carries |  |  | SYS-GEAR-1.md | MISSING | The kind is decided, no number exists | no |
| `gear.part_effect` | new | What each machine's part does in a gun, in numbers |  |  | SYS-GEAR-1.md | MISSING | The kind is decided, no number exists | no |

## Enemies

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `swarm.health` | on | Small machine: health | 20 | health | SYS-SHEET-1.md | STAND-IN, the game's code | Decided is only that patrol and raid share one number, memory/board-answers-12-25-night. Not the 20 | yes |
| `swarm.bite` | on | Small machine: bite | 14 | health | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `swarm.bite_every_s` | on | Small machine: seconds between bites, at least | 1.1 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | Decided is only that patrol and raid share one number, memory/board-answers-12-25-night. Not the 1.1 | yes |
| `swarm.bite_wind_s` | on | Small machine: warning before a bite | 0.4 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `swarm.speed_low` | on | Small machine: slowest, as a share of his walk | 0.92 | share | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `swarm.speed_high` | on | Small machine: fastest, as a share of his walk | 1.08 | share | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `player.walk` | on | His walk, before the next line | 1.5 | m/s | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `player.walk_x` | on | His walk and run, times | 1.45 | times | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `player.run` | on | His run, before the line above | 2.4 | m/s | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `swarm.hunters` | on | Small machines that hunt him at the same time | 12 | machines | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `swarm.biters` | on | ... and bite him at the same time | 3 | machines | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `charger.health` | on | Charger: health | 100 | health | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `charger.shell_share` | on | Charger: share of a shot that goes through the shell | 0.08 | share | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `charger.hit` | on | Charger: its hit | 45 | health | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `charger.wind_s` | on | Charger: warning, the weak spot is open | 2.4 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `charger.speed` | on | Charger: speed in the charge | 12 | m/s | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `big.health_x` | tab | Big one: small machines it is worth | 3 | times | SYS-BRUTE-1.md | STAND-IN, Systems' | First numbers on the page he approved on the board, 24 Dec. No word of his about this number | no |
| `big.eye_x` | tab | Big one: an eye hit counts | 3 | times | SYS-BRUTE-1.md | STAND-IN, Systems' | First numbers on the page he approved on the board, 24 Dec. No word of his about this number | no |
| `big.speed_ms` | tab | Big one: speed | 2.6 | m/s | SYS-BRUTE-1.md | STAND-IN, Systems' | First numbers on the page he approved on the board, 24 Dec. No word of his about this number | no |
| `big.bite` | tab | Big one: bite | 28 | health | SYS-BRUTE-1.md | STAND-IN, Systems' | First numbers on the page he approved on the board, 24 Dec. No word of his about this number | no |
| `big.rear_s` | tab | Big one: rears up before a bite | 0.8 | seconds | SYS-BRUTE-1.md | STAND-IN, Systems' | First numbers on the page he approved on the board, 24 Dec. No word of his about this number | no |
| `big.gear_every` | tab | Big one: one in every ... carries gear | 4 | big ones | SYS-BRUTE-1.md | STAND-IN, Systems' | First numbers on the page he approved on the board, 24 Dec. No word of his about this number | no |
| `big.every` | tab | Big one: one machine in every | 6 | machines | SYS-BRUTE-1.md | DECIDED | 'One off that come in every 5 small swarm', memory/raid-fog-brute-drops. So every 6th | no |
| `swarm.climb_m` | new | Machines climb over a wall up to | 1.5 | m | code only | DECIDED | 'Left loose for now', DECISIONS and memory/enemy-must-be-aggressive | yes |

## Tiers

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `tier.health_x` | tab | Machine health, each tier | 1.3 | times | SYS-SHEET-1.md | DECIDED | 'Yes, let's try this number first', memory/balance-tiers-coop-decisions. Agreed for six tiers | no |
| `tier.bite_x` | tab | Machine bite, each tier | 1.2 | times | SYS-SHEET-1.md | STAND-IN, Lead's | In the draft he answered, but not in his six answers, memory/balance-tiers-coop-decisions. The sheet calls it agreed | no |
| `tier.gun_x` | tab | Damage, each gun step | 1.7 | times | SYS-SHEET-1.md | DECIDED | Gun steps in tiers 2, 4 and 6, 'Yes', memory/balance-tiers-coop-decisions | no |

## Patrol

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `patrol.bite` | on | On patrol, one bite takes | 8 | health | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `patrol.machines` | on | Machines in the patrol | 3 | machines | SYS-SHEET-1.md | STAND-IN, the game's code | He gave a range, 3 to 5 on the first night, memory/story-v5-rebel-crash. The 3 is the code's | yes |
| `patrol.after_wake_s` | on | It comes this long after he wakes | 75 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `patrol.after_axe_s` | on | ... or this long after he takes the axe | 45 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `patrol.night_x` | tab | Patrols at night, times day | 2 | times | SYS-SHEET-1.md | STAND-IN, Systems' | Only that there are more is decided, memory/night-siege-rule | no |

## Sleeper

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `sleeper.count` | on | Sleepers in the world | 3 | sleepers | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `sleeper.thaw_s` | on | Thaw at full heat | 120 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `sleeper.heat_none_c` | on | No thaw under a heat of | 10 | °C | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `sleeper.heat_full_c` | on | Full thaw from a heat of | 40 | °C | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `sleeper.take_s` | on | Taking the core, hold F | 1.2 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `sleeper.most_alive` | on | If the thaw sends the waves: most machines alive | 40 | machines | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `sleeper.charger_from` | on | If the thaw sends the waves: the charger comes from this share of the thaw | 0.75 | share | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `sleeper.chargers` | on | Chargers alive at once, at most | 1 | chargers | SYS-SHEET-1.md | DECIDED | The first sieges send one, not two, memory/balance-tiers-coop-decisions | yes |
| `core.blast_stun_s` | new | The core's last pulse stuns for | 2 | seconds | SYS-WATCH-1.md | DECIDED | The same flash, memory/flashbang-escape-idea | yes |
| `core.quiet_s` | new | No wave after it for | 10 | seconds | SYS-WATCH-1.md | STAND-IN, Systems' | On the Watcher page he approved, in the code. No word of his about this number | yes |
| `sleeper.apart_m` | new | Sleepers lie apart from each other | 150 | m | code only | STAND-IN, Lead's | The Lead's rule for seeds | yes |
| `sleeper.first_m` | new | The first sleeper lies this far from the crash | 400 | m | SYS-RAID-DAY-3.md | DECIDED | About 400 m, DECISIONS (24 Dec, LD-CRASH-4) | yes |
| `sleeper.back_days` | new | A raided sleeper comes back, elsewhere, after |  | days | SYS-GEAR-1.md | MISSING | That they come back is decided, memory/sleepers-many-and-respawn | no |

## Raid

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `raid.most_alive` | on | Most small machines alive at once | 40 | machines | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `raid.charger_wave` | on | The charger comes with wave (0 = never) | 8 | wave | SYS-SHEET-1.md | STAND-IN, the game's code | One charger in the first sieges is agreed, memory/balance-tiers-coop-decisions. Which wave is not | yes |
| `raid.group` | on | Machines in one group, at most | 6 | machines | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `raid.sides` | on | They come from at most this many sides | 4 | sides | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `raid.spawn_near_m` | on | They appear this far out, at least | 40 | m | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `raid.spawn_far_m` | on | ... at most | 55 | m | SYS-SHEET-1.md | STAND-IN, the game's code | In the game today. No page and no decision fixes it | yes |
| `raid.wave1_at_s` | on | Wave 1 comes at | 0 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | The table of 20 December, before the levels. The Raid curve takes its place | yes |
| `raid.wave1_machines` | on | Wave 1: machines | 2 | machines | SYS-SHEET-1.md | STAND-IN, the game's code | As above | yes |
| `raid.wave2_at_s` | on | Wave 2 comes at | 22 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | The table of 20 December, before the levels. The Raid curve takes its place | yes |
| `raid.wave2_machines` | on | Wave 2: machines | 3 | machines | SYS-SHEET-1.md | STAND-IN, the game's code | As above | yes |
| `raid.wave3_at_s` | on | Wave 3 comes at | 42 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | The table of 20 December, before the levels. The Raid curve takes its place | yes |
| `raid.wave3_machines` | on | Wave 3: machines | 5 | machines | SYS-SHEET-1.md | STAND-IN, the game's code | As above | yes |
| `raid.wave4_at_s` | on | Wave 4 comes at | 60 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | The table of 20 December, before the levels. The Raid curve takes its place | yes |
| `raid.wave4_machines` | on | Wave 4: machines | 8 | machines | SYS-SHEET-1.md | STAND-IN, the game's code | As above | yes |
| `raid.wave5_at_s` | on | Wave 5 comes at | 75 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | The table of 20 December, before the levels. The Raid curve takes its place | yes |
| `raid.wave5_machines` | on | Wave 5: machines | 10 | machines | SYS-SHEET-1.md | STAND-IN, the game's code | As above | yes |
| `raid.wave6_at_s` | on | Wave 6 comes at | 86 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | The table of 20 December, before the levels. The Raid curve takes its place | yes |
| `raid.wave6_machines` | on | Wave 6: machines | 12 | machines | SYS-SHEET-1.md | STAND-IN, the game's code | As above | yes |
| `raid.wave7_at_s` | on | Wave 7 comes at | 96 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | The table of 20 December, before the levels. The Raid curve takes its place | yes |
| `raid.wave7_machines` | on | Wave 7: machines | 13 | machines | SYS-SHEET-1.md | STAND-IN, the game's code | As above | yes |
| `raid.wave8_at_s` | on | Wave 8 comes at | 103 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | The table of 20 December, before the levels. The Raid curve takes its place | yes |
| `raid.wave8_machines` | on | Wave 8: machines | 15 | machines | SYS-SHEET-1.md | STAND-IN, the game's code | As above | yes |
| `raid.wave9_at_s` | on | Wave 9 comes at | 108 | seconds | SYS-SHEET-1.md | STAND-IN, the game's code | The table of 20 December, before the levels. The Raid curve takes its place | yes |
| `raid.wave9_machines` | on | Wave 9: machines | 16 | machines | SYS-SHEET-1.md | STAND-IN, the game's code | As above | yes |

## Raid curve

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `raid.level1_from` | tab | Level 1: from this much attention | 20 | of 100 | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level1_wave` | tab | Level 1: machines in one wave | 3 | machines | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level1_gap_s` | tab | Level 1: seconds between waves | 20 | seconds | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level1_alive` | tab | Level 1: most alive at once | 10 | machines | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level2_from` | tab | Level 2: from this much attention | 40 | of 100 | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level2_wave` | tab | Level 2: machines in one wave | 5 | machines | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level2_gap_s` | tab | Level 2: seconds between waves | 17 | seconds | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level2_alive` | tab | Level 2: most alive at once | 18 | machines | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level3_from` | tab | Level 3: from this much attention | 60 | of 100 | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level3_wave` | tab | Level 3: machines in one wave | 9 | machines | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level3_gap_s` | tab | Level 3: seconds between waves | 13 | seconds | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level3_alive` | tab | Level 3: most alive at once | 26 | machines | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level4_from` | tab | Level 4: from this much attention | 75 | of 100 | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level4_wave` | tab | Level 4: machines in one wave | 12 | machines | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level4_gap_s` | tab | Level 4: seconds between waves | 10 | seconds | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level4_alive` | tab | Level 4: most alive at once | 34 | machines | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level5_from` | tab | Level 5: from this much attention | 90 | of 100 | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level5_wave` | tab | Level 5: machines in one wave | 15 | machines | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level5_gap_s` | tab | Level 5: seconds between waves | 8 | seconds | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.level5_alive` | tab | Level 5: most alive at once | 40 | machines | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.ring1_from_m` | tab | Ring 1: starts this far from the start | 0 | m | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.ring1_small` | tab | Ring 1: the small machine comes (1 yes) | 1 |  | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.ring1_big_after` | tab | Ring 1: small machines for each big one | 5 | machines | RAID-CURVE-2.md | DECIDED | 'One off that come in every 5 small swarm', memory/raid-fog-brute-drops | no |
| `raid.ring1_charger_every` | tab | Ring 1: the charger comes with every ... wave | 8 | wave | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.ring2_from_m` | tab | Ring 2: starts this far from the start | 1500 | m | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.ring2_small` | tab | Ring 2: the small machine comes (1 yes) | 1 |  | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raid.ring2_big_after` | tab | Ring 2: small machines for each big one | 5 | machines | RAID-CURVE-2.md | DECIDED | 'One off that come in every 5 small swarm', memory/raid-fog-brute-drops | no |
| `raid.ring2_charger_every` | tab | Ring 2: the charger comes with every ... wave | 4 | wave | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raise.siege1_start` | tab | Sleeper siege, tier 1: starts at level | 1 | level | RAID-CURVE-2.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `raise.siege2_start` | tab | Sleeper siege, tier 2: starts at level | 3 | level | RAID-CURVE-2.md | STAND-IN, Systems' | His example was that a later siege can start at 3. Which tier is Systems' | no |
| `raise.daughter_start` | tab | Entering a running daughter foundry: starts at level | 4 | level | SYS-DAUGHTER-1.md | STAND-IN, Systems' | A big raid at once is decided, memory/story-holy-foundry. That it is level 4 is Systems' | no |
| `raise.explore_start` | tab | Exploring: starts at level | 1 | level | RAID-CURVE-2.md | DECIDED | It starts at 1 and climbs the normal curve, 25 Dec, memory/raid-never-ends-escape-gym | no |
| `raise.siege3_start` | tab | Sleeper siege, tier 3: starts at level |  | level | RAID-CURVE-2.md | MISSING | Empty on the sheet | no |
| `raise.factory_start` | tab | A running factory at home: starts at level |  | level | RAID-CURVE-2.md | MISSING | Empty on the sheet | no |
| `raise.shoot_start` | tab | Shooting a lot: starts at level |  | level | RAID-CURVE-2.md | MISSING | Empty on the sheet | no |
| `raid.siege3_pace` | new | Tier 3 and up: how fast the waves speed up while the core thaws |  |  | RAID-CURVE-2.md | MISSING | Nobody has put a number on it | no |
| `raid.ring3_from_m` | new | Ring 3 and farther: where each starts, and what comes there |  |  | RAID-CURVE-2.md | MISSING | Nobody has put a number on it | no |

## Watcher

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `watch.turn_deg_s` | new | Its light turns | 15 | ° a second | SYS-WATCH-1.md | STAND-IN, Systems' | On the Watcher page he approved, in the code. No word of his about this number | yes |
| `watch.settle_s` | new | It holds a place before the raid starts | 5 | seconds | SYS-WATCH-1.md | STAND-IN, Systems' | On the Watcher page he approved, in the code. No word of his about this number | yes |
| `watch.found_s` | new | It must see him this long to find him | 10 | seconds | SYS-WATCH-1.md | STAND-IN, Systems' | On the Watcher page he approved, in the code. No word of his about this number | yes |
| `watch.search_wide_m` | new | Searching: light this wide | 160 | m | SYS-WATCH-1.md | STAND-IN, Systems' | On the Watcher page he approved, in the code. No word of his about this number | yes |
| `watch.follow_ms` | new | The light follows him at | 2.3 | m/s | SYS-WATCH-1.md | DECIDED | He keeps it: running uphill does not outrun it, memory/first-gun-rifle-and-restart | yes |
| `watch.lost_stay_s` | new | It stays where it lost him | 5 | seconds | SYS-WATCH-1.md | STAND-IN, Systems' | On the Watcher page he approved, in the code. No word of his about this number | yes |
| `watch.search_reach_m` | new | It looks this far round that place | 80 | m | SYS-WATCH-1.md | STAND-IN, Systems' | On the Watcher page he approved, in the code. No word of his about this number | yes |
| `watch.search_ms` | new | ... at | 10 | m/s | SYS-WATCH-1.md | STAND-IN, Systems' | On the Watcher page he approved, in the code. No word of his about this number | yes |
| `watch.relock_s` | new | In the light again: caught after | 3 | seconds | SYS-WATCH-1.md | STAND-IN, Systems' | On the Watcher page he approved, in the code. No word of his about this number | yes |
| `watch.found_at` | new | Attention when it has found him | 60 | of 100 | SYS-WATCH-1.md | STAND-IN, Systems' | On the Watcher page he approved, in the code. No word of his about this number | yes |
| `watch.blind_s` | new | A flashbang blinds it | 10 | seconds | SYS-WATCH-1.md | STAND-IN, Systems' | Decided only: longer than 2 s, memory/flashbang-escape-idea | yes |
| `watch.blind_rest_s` | new | It cannot be blinded again for | 20 | seconds | SYS-WATCH-1.md | STAND-IN, Systems' | On the Watcher page he approved, in the code. No word of his about this number | yes |
| `watch.lock_wide_m` | new | Locked on him: light this wide | 12 | m | SYS-WATCH-1.md | DECIDED | A 6 m radius pool, memory/the-watcher-idea | yes |
| `scout.health` | new | Scout: health | 40 | health | SYS-WATCH-1.md | STAND-IN, Systems' | First numbers on the page he approved. A scout may bring a raid, never on night 1: decided, DECISIONS | no |
| `scout.call_s` | new | Scout: its call takes | 8 | seconds | SYS-WATCH-1.md | STAND-IN, Systems' | First numbers on the page he approved. A scout may bring a raid, never on night 1: decided, DECISIONS | no |
| `scout.hears_shot_m` | new | Scout: hears a shot from | 200 | m | SYS-WATCH-1.md | STAND-IN, Systems' | First numbers on the page he approved. A scout may bring a raid, never on night 1: decided, DECISIONS | no |
| `scout.sees_fire_m` | new | Scout: sees an open fire from | 150 | m | SYS-WATCH-1.md | STAND-IN, Systems' | First numbers on the page he approved. A scout may bring a raid, never on night 1: decided, DECISIONS | no |
| `scout.sees_him_m` | new | Scout: sees him from | 40 | m | SYS-WATCH-1.md | STAND-IN, Systems' | First numbers on the page he approved. A scout may bring a raid, never on night 1: decided, DECISIONS | no |
| `scout.again_s` | new | Scout: calls again after | 20 | seconds | SYS-WATCH-1.md | STAND-IN, Systems' | First numbers on the page he approved. A scout may bring a raid, never on night 1: decided, DECISIONS | no |
| `scout.raid_machines` | new | Raid a scout calls on his home: machines | 14 | machines | SYS-WATCH-1.md | STAND-IN, Systems' | First numbers on the page he approved. A scout may bring a raid, never on night 1: decided, DECISIONS | no |
| `watch.shot_holds_s` | new | A shot stops attention falling for | 5 | seconds | SYS-WATCH-1.md | STAND-IN, Systems' | First numbers on the page he approved. A scout may bring a raid, never on night 1: decided, DECISIONS | no |
| `raid.leave_s` | new | Machines with nobody in reach leave after | 90 | seconds | SYS-WATCH-1.md | STAND-IN, Systems' | On the Watcher page he approved, in the code. No word of his about this number | yes |
| `flash.stun_s` | new | A flashbang stuns machines for | 2 | seconds | SYS-WATCH-1.md | DECIDED | 'The flash stuns everyone 2 s', memory/flashbang-escape-idea | no |
| `watch.sight_m` | new | While he is watched, he sees about | 60 | m | memory note only | DECIDED | A try behind a switch, his to tune, memory/raid-fog-brute-drops. Built on the branch survival/raidlight-1, not joined | no |

## Attention

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `att.explore` | tab | Walking in the open, away from home | 2 | each minute | ATTENTION-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `att.shoot` | tab | A shot, while no raid runs | 0.5 | each shot | ATTENTION-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `att.push` | tab | Going into a farther ring for the first time | 10 | once for a ring | ATTENTION-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `att.siege1` | tab | Sleeper siege, tier 1: while the core thaws | 20 | each minute | ATTENTION-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `att.siege2` | tab | Sleeper siege, tier 2: while the core thaws | 10 | each minute | ATTENTION-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `att.seen` | tab | Standing in the Watcher's light | 24 | each minute | ATTENTION-1.md | STAND-IN, the game's code | On the Watcher page he approved, in the code | yes |
| `att.lock` | tab | The light finds him again after he got out of it | 10 | each time | ATTENTION-1.md | STAND-IN, the game's code | On the Watcher page he approved, in the code | yes |
| `att.rock` | tab | Behind rock, a wall or a roof | 2 | each second | ATTENTION-1.md | DECIDED | Wanted falls 30 s behind hard cover from 60, so 2 a second, memory/game-concept-12-23 | yes |
| `att.trees` | tab | In trees or a blizzard | 1 | each second | ATTENTION-1.md | DECIDED | 60 s in trees or a blizzard from 60, so 1 a second, memory/game-concept-12-23 | yes |
| `att.home` | tab | At home, while no raid runs | 5 | each minute | ATTENTION-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `att.floor` | tab | This near a thawing core it never falls under the number the siege began at | 100 | m | ATTENTION-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `att.look` | tab | At this much attention the light comes looking | 20 | of 100 | ATTENTION-1.md | STAND-IN, Systems' | The same number as level 1. A formula on the sheet, not a second number | no |
| `att.factory` | tab | A running factory at home raises it by |  | each minute | ATTENTION-1.md | MISSING | Progress, but also home. A question for the director | no |

## The dead

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `dead.most` | tab | Bodies the game can show in one picture, at most | 800 | bodies | THE-DEAD-1.md | STAND-IN, Systems' | CORPSE-COUNT-1, about, on a noisy PC. About 400 with heavy models. The code today draws 384 | no |
| `dead.hauler_after` | tab | It comes this long after dark | 2 | minutes | THE-DEAD-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `dead.hauler_least` | tab | It goes only to a place with at least this many bodies | 20 | bodies | THE-DEAD-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `dead.hauler_rate` | tab | Bodies it takes | 20 | each minute | THE-DEAD-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `dead.hauler_places` | tab | Places it visits in one night, the biggest first | 1 | places | THE-DEAD-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `dead.scav_after` | tab | They come this long after a fight ends | 3 | minutes | THE-DEAD-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `dead.scav_n` | tab | How many come | 2 | robots | THE-DEAD-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `dead.scav_s` | tab | One of them strips a body in | 30 | seconds | THE-DEAD-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `dead.scav_hp` | tab | Health of one, in small machines | 2 | times | THE-DEAD-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `dead.scav_roam` | tab | Pairs of them that roam by day, near him | 1 | pairs | THE-DEAD-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `dead.d_radius` | tab | Her patrols walk this far around her | 800 | m | THE-DEAD-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `dead.d_patrols` | tab | Once she is taken, her own patrols fall to | 0 | times | THE-DEAD-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `dead.d_night` | tab | ... and the night attacks she sends fall to | 0 | times | THE-DEAD-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `dead.d_sends_1500m` | new | A daughter within 1,500 m of home: night attacks in eight nights | 4 | attacks | SYS-DAUGHTER-1.md | STAND-IN, Systems' | The director asked for an open threat, no number | no |
| `dead.d_sends_2500m` | new | A daughter within 2,500 m of home: night attacks in eight nights | 2 | attacks | SYS-DAUGHTER-1.md | STAND-IN, Systems' | The director asked for an open threat, no number | no |
| `dead.d_sends_4000m` | new | A daughter within 4,000 m of home: night attacks in eight nights | 1 | attacks | SYS-DAUGHTER-1.md | STAND-IN, Systems' | The director asked for an open threat, no number | no |
| `dead.d_attack` | new | One night attack: machines | 3 | machines | SYS-DAUGHTER-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `dead.d_metal` | new | A daughter's stock of metal, once | 40 | metal | SYS-DAUGHTER-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `dead.scav_metal` | new | A roaming pair carries | 2 | metal | SYS-DAUGHTER-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `dead.safe_min` | new | Loot is safe after a fight for at least | 5 | minutes | SYS-DAUGHTER-1.md | STAND-IN, Systems' | Systems' stand-in from the page | no |
| `dead.d_makes` | new | What each of the eight daughters makes, and how much |  |  | SYS-DAUGHTER-1.md | MISSING | Asked in SYS-DAUGHTER-1 | no |

## Ice

| Key | Name | What | Value | Unit | Page | Mark | Words or note | In game |
|---|---|---|---|---|---|---|---|---|
| `ice.edge_cm` | new | Pond ice at the shore | 6 | cm | SYS-ENV-1.md | STAND-IN, Systems' | From the page | playground |
| `ice.middle_cm` | new | Pond ice in the middle | 30 | cm | SYS-ENV-1.md | STAND-IN, Systems' | From the page | playground |
| `ice.river_cm` | new | River ice | 15 | cm | SYS-ENV-1.md | STAND-IN, Systems' | From the page | playground |
| `ice.man_empty` | new | He weighs on the ice, pack empty | 80 | kg | SYS-ENV-1.md | STAND-IN, Systems' | From the page | playground |
| `ice.man_full` | new | ... and more with a full pack | 100 | kg | SYS-ENV-1.md | STAND-IN, Systems' | From the page | playground |
| `ice.small_machine` | new | A small machine weighs | 60 | kg | SYS-ENV-1.md | STAND-IN, Systems' | From the page | playground |
| `ice.charger` | new | The charger weighs | 2000 | kg | SYS-ENV-1.md | STAND-IN, Systems' | From the page | playground |
| `ice.patch_m` | new | Weight adds up over | 8 | m | SYS-ENV-1.md | DECIDED | Replaces 2 m, DECISIONS (24 Dec, card sys-env-1-ice) | playground |
