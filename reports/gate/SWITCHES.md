
# Switches: how to turn things on and off on the laptop

1. **Open the file.** In your play folder, open PowerShell and type `notepad GrandEngine\my-switches.csv`, then press Enter. If Notepad says the file does not exist and asks whether to create it, click **Yes**.
2. **Write the row.** Type the switch's row on a line of its own, for example `fire.cold_wood_sleeps,0`. Each switch below gives its row. Then save the file (Ctrl+S).
3. **Start the game.** Press Play as usual. The file is read every time the crash world starts. To change a switch, save the file again and press Play again; nothing needs to be restarted.

**To turn a switch back to its default:** delete its row, or put `#` at the start of the line. With no file at all, every switch is at its default.

**Good to know:**
- **Your fetch leaves the file alone.** Git does not track this file. Fetch the game with this pair, which leaves it as it is (tested on 29 Dec, see the end of this page):
  ```
  git fetch origin survival/sleeper-1
  git reset -q origin/survival/sleeper-1
  git checkout -f
  ```
- **Warning:** never use `git checkout -f --detach origin/survival/sleeper-1` in a folder that is still on the OLD history: it deletes the 9,419 files outside GrandEngine from the disk.
- **Only in a play folder on no branch.** On a named branch, `reset` moves that branch, and its own commits drop out of it. It is safe when `git status` says "HEAD detached" (or "Not currently on any branch").
- **Notepad quirks are handled.** If Notepad saves the file as `my-switches.csv.txt`, the game reads that one too. A file saved "with BOM" is also fine.
- **A wrong row never stops the game.** A row with a name that is not on this list, or with a value other than 1 or 0, is skipped, and the game writes one line about it in the Console (`MY-SWITCHES refused: ...`). The game starts as usual. In a row, 1 also reads as on, yes or true, and 0 as off, no or false.
- **Most switches work in the crash world only.** A switch marked "every playground" below is read as Play starts and works in every playground.

## The switches

(Each merge that adds a switch adds it here in the same change. The gate goes red when this list and the game's own list of switches differ.)

### Tight camera

- **Its name in the file:** `cam.tight`
- **What it does:** his camera in tight places (the hull, a hut, under any roof). It stays inside the room instead of going out through a gap in the wall. A low roof presses it down. It keeps the top of his head in the picture. It does not feel his own body's keep-out shape as a wall. It always stays over his right shoulder, at one distance to the side: when something is in the way it only moves nearer and back out. When he touches a wall and there is no room there, it slides in toward his head and never goes into the wall; very near his head he fades out. Out in the open, looking down no longer moves it further to the side.
- **Default: OFF.** Off is his camera exactly as it was before this change, everywhere. Every playground.
- **To turn it on:** write `cam.tight,1`
- **To turn it off again:** delete the row, or write `cam.tight,0`

### Soot on the snow

- **Its name in the file:** `snow.soot`
- **What it does:** soot is a mark in the snow itself, not a sheet or a heap laid on it. Fires, torches and the crash can blacken the snow. New snow covers it slowly, for now at the same pace in calm weather and in a blizzard (rows `snow.soot_fade_calm_day` and `snow.soot_fade_blizzard_day`, where 0 = never fades). Digging the snow away takes the soot with it. On bare ground soot shows as charred earth, about half as strong as on snow (row `snow.soot_on_bare_ground`, where 0 = none there). The crash's torn earth is left as it is.
- **Default: OFF.** Off is the snow exactly as before. Every playground, but it only fades where the day clock runs.
- **To turn it on:** write `snow.soot,1`
- **To turn it off again:** delete the row, or write `snow.soot,0`

### A darker day

- **Its name in the file:** `look.day_dim`
- **What it does:** the calm white day gets a little darker, so loot beams, enemy lights and fire stand out more. The sun, the sky's light, the fog, the snow and the falling flakes darken together. How bright it stays is the row `look.day_dim_x` (1 = as before). Night, a clear sky and a blizzard stay as they are, and it comes and goes with the daylight at dawn and dusk.
- **Default: OFF.** Off is the day exactly as before. Every playground that has the day clock.
- **To turn it on:** write `look.day_dim,1`
- **To turn it off again:** delete the row, or write `look.day_dim,0`

### The two brightest fires cast shadows

- **Its name in the file:** `fire.shadow_brightest`
- **What it does:** near him, the two brightest real fires cast shadows, all the time. A burning stick on the ground never does. When another fire becomes clearly brighter, one shadow fades out and the other fades in.
- **Default: OFF.** Off is as before: the two fire lights nearest him cast, burning sticks too. Every playground.
- **To turn it on:** write `fire.shadow_brightest,1`
- **To turn it off again:** delete the row, or write `fire.shadow_brightest,0`

### Fat sticks burn longer

- **Its name in the file:** `fire.fat_sticks`
- **What it does:** the fire counts sticks and kindling as thick as they are drawn by `drops.stick` and `drops.kindling` (1.6: a stick 3.2 cm, a kindling 1.6 cm, 2.56 times the wood), so they burn longer. A match lights wood thinner than `fire.match_cm` (2 cm): one kindling, not one stick. Branches, split logs and trunks stay as they are. How big they look, how they lie and how close they must be to catch do not change. With the drops rows at 1, nothing changes.
- **Default: OFF.** Off is the fire as before: a stick 2 cm, a kindling 1 cm, a match up to 1.5 cm. Every playground.
- **To turn it on:** write `fire.fat_sticks,1`. Wood lying cold takes the new fuel at once; wood already burning keeps what it has.
- **To turn it off again:** delete the row, or write `fire.fat_sticks,0`

### Roofs keep the snow off

- **Its name in the file:** `fire.roof`
- **What it does:** no snow falls under a roof: on a fire, on stored wood, or on the ground. Wind still blows snow in, and cold and the snow already lying stay as they are.
- **Default: OFF.** Off means snow falls under roofs as it does today.
- **To turn it on:** write `fire.roof,1`. Works in every playground (read as Play starts).
- **To turn it off again:** delete the row, or write `fire.roof,0`

### Fire words

- **Its name in the file:** `fire.words`
- **What it does:** the words a fire says when you look at it (whether it lasts the night). They stand on a small plate beside the fire, with no key to press.
- **Default: OFF.** With this off, no fire says anything, with or without F12.
- **To turn it on:** write `fire.words,1` (the words show by themselves; F12 is not needed). Works in every playground (read as Play starts).
- **To turn it off again:** delete the row, or write `fire.words,0`

### Crafting slice

- **Its name in the file:** `craft.slice`
- **What it does:** the first crafting slice: a bench for 4 sticks (the price is its row in `Tables/pieces.csv`; with `grid.frame,1` it is a piece of the hammer, set where he aims; else built by hand at the wake hull), with its own list (warm clothes, ammo), scrap and loose cloth and powder lying round the wreck, and the axe breaking big scrap.
- **Default: OFF.** Off is the old bench as today: its ghost by the cloth, F on it.
- **Not finished:** in some worlds there is no place for the bench at the wreck, so it can't be built there.
- **To turn it on:** write `craft.slice,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `craft.slice,0`

### The crash's trees are real wood

- **Its name in the file:** `crash.real_logs`
- **What it does:** the trunks the crash felled and the burnt trunks near the wreck become real logs when he is within 18 m: he cuts, drags and burns them. Past 26 m an untouched one is a picture again. The burnt trees that still stand can be felled. The broken stumps stay pictures.
- **Default: OFF.** Off, all of them are pictures with a hard shape.
- **To turn it on:** write `crash.real_logs,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `crash.real_logs,0`

### The crash lies on the forest's side

- **Its name in the file:** `crash.forest_side`
- **What it does:** on the 12 km land, the search for the crash place begins on the side of the start where the dead forest lies. On rough or wet land the crash can still end on another side. On today's land it does nothing.
- **Default: ON since 30 December** (the director, 28 December: the wreck crashes INTO the forest). Off, the crash lies on any side, and on a few seeds outside the forest.
- **Start a new world after changing it.** The crash moves, and a saved world would not fit it.
- **To turn it off:** write `crash.forest_side,0` (read as Play starts)
- **To turn it on again:** delete the row, or write `crash.forest_side,1`

### The wreck's fires stand at the wreck

- **Its name in the file:** `crash.fires_at_wreck`
- **What it does:** each fire burns 3 to 5 m from a piece of the wreck, and the fires are spread over the whole wreck. As many fires as today, with today's hours. The two by the hull where he wakes stay.
- **Steep ground:** no fire lies where the ground round it is steeper than `crash.fire_lie_deg` (25 degrees), or its wood would slide away. It moves up to 12 m to the nearest even place.
- **Level beds:** a burning wreck fire on ground steeper than `crash.fire_bed_deg` (10 degrees) gets a level bed 2 m across in the ground, so its wood does not roll away. You see a small step in the slope round it.
- **Default: OFF.** Off, the fires run up the slide from where he wakes, even where the wreck lies the other way.
- **The night walk changes with it:** the fires lie closer together, and the far one is nearer. How the walk feels is the director's to judge.
- **Start a new world after changing it.** The fires move, and a saved world would not fit them.
- **To turn it on:** write `crash.fires_at_wreck,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `crash.fires_at_wreck,0`

### The forest stands where the land says (12 km land)

- **Its name in the file:** `land.biomes_by_land`
- **What it does:** he plays on the 12 km land with the dead tree forest. The land is divided into biomes by its own height, steepness, water, wind shelter and hollows (the rows of `biome_rules.csv`). The dead tree forest fills every place its row fits, and he starts deep inside the largest forest patch near the land's middle, with the crash beside him.
- **Default: OFF.** Off, he plays on today's land, as before.
- **This one row is enough.** It turns on the 12 km land and the forest for the run; nothing in the land's settings has to be changed.
- **Start a new world after changing it.** The start moves, and a saved world would not fit it.
- **To turn it on:** write `land.biomes_by_land,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `land.biomes_by_land,0`

### He starts low, not on a shelf in the cliffs

- **Its name in the file:** `land.start_low`
- **What it does:** he starts in the forest at most 15 m over the low ground (the land's home point by the lake or river), at least 81 m inside the forest's border, and the whole land has one wind, from the north-west (315 degrees). The numbers are the row `land12k_low` of `StreamingAssets/Tables/land_facts.csv` (`start_up_hi_m`, `start_deep_m`, `wind_from_deg`); an empty `start_up_hi_m` means no limit.
- **The wreck with it:** the crash asks for full forest where he wakes and where the nose lies: a share of `crash.forest_share_first` (0.99), and only when no place has it `crash.forest_share_next` (0.8), then `crash.forest_share_last` (0.5). With the switch off these three numbers do nothing.
- **Default: OFF.** Off, today's start, by the row `land12k`.
- **It needs:** the forest (`land.biomes_by_land,1`). Without it, it does nothing.
- **What moves with it:** the start, the wreck and everything placed from them, the wind, and where the forest stands. The ground's own height does not change.
- **Start a new world after changing it.** A saved world would not fit it.
- **To turn it on:** write `land.start_low,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `land.start_low,0`

### The forest's map is kept on the disk

- **Its name in the file:** `land.biomes_kept`
- **What it does:** nothing he can see; the second start of a seed is faster. The finished biome map, its start and the land's tiers are kept on this PC's disk beside the river net (the newest 4 files, about 13 MB each). A start that finds this very map there takes it instead of working it out again. The file's key is everything the map is made from (the net, the wind, every cell of the three rule tables, the build of the code): change any of them and the old file is never read. Only the game's own start uses it; the gates always make the real map.
- **Default: OFF.** Off, the biome map is worked out at every start, as before.
- **It needs:** the forest (`land.biomes_by_land,1`) and the river net kept on the disk (the land's setting `keepNetOnDisk`, on by default). Without them it does nothing.
- **To turn it on:** write `land.biomes_kept,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `land.biomes_kept,0`

### The wreck's open end faces clear ground

- **Its name in the file:** `crash.clear_ground`
- **What it does:** on the 12 km land, the ground straight out of the hull he wakes in rises at most 5 m in the first 20 m (`crash.open_rise_m`, `crash.open_rise_far_m` in numbers.csv). A world whose crash already lies so keeps it exactly; else the crash moves or turns to the best place that does.
- **Default: OFF.** Off, on some worlds (seed 4) he wakes looking at a high bank and must turn aside to walk out.
- **Start a new world after changing it.** The crash moves, and a saved world would not fit it.
- **To turn it on:** write `crash.clear_ground,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `crash.clear_ground,0`

### The patrol sees him from less far in the forest

- **Its name in the file:** `patrol.forest_sight`
- **What it does:** while he stands in the dead forest, a patrol machine sees him from 20 m by day and 10 m at night or in thick fog. Outside it stays 35 and 18 m. It counts where he stands, not where the machine stands. The rows are `patrol.sight_forest_day_m` and `patrol.sight_forest_night_m`.
- **It works in both patrol rules**, with `crash.patrol_search` on or off. With that one on, the lamp a machine carries is drawn as far as it sees: 10 m while he is in the forest. A machine that already attacks him in the dark sees him from 1.5 times the night number, as outside: 15 m.
- **What stays:** by a burning fire he is seen from as far as outside with `crash.patrol_search` on (30 m in the dark), and 10 m farther than the row with it off. His own light shows him as far as before. The swarm is not touched.
- **Known:** the lane the crash felled counts as forest too.
- **Default: OFF.** Off, a machine sees as far in the forest as outside.
- **To turn it on:** write `patrol.forest_sight,1`
- **To turn it off again:** delete the row, or write `patrol.forest_sight,0`

### The rifle lies where he sees it on waking

- **Its name in the file:** `crash.rifle_in_sight`
- **What it does:** as the start's black lifts, the rifle goes to the nearest free place that his wake picture shows and that he can walk to: outside in a fire's light first, then outside, then on the hull's floor. If there is none, it stays where it lay.
- **Default: OFF.** Off, it lies on the way in from the old wake spot, where the hull hides its beam as he wakes.
- **To turn it on:** write `crash.rifle_in_sight,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `crash.rifle_in_sight,0`

### What lies at the wreck, by rule

- **Its name in the file:** `crash.finds_by_rule`
- **What it does:** the coat, scrap, cloth, ammo cases, bags, lockers and dead crew lie round the wreck's parts by the rows of one table (crash_finds.csv), wherever those parts lie in this world. He is given no axe. Hand rocks lie in sight of where he wakes, and with a stick one of them makes the axe. At least three of the eight lie within 7 m of a fire that burns on the first night (columns lit_n and lit_m of the table).
- **Default: OFF.** Off, the old typed list lies in its old places, and the axe is given. Those places do not follow the wreck's parts.
- **It needs the crafting slice:** without `craft.slice,1` the loose scrap, cloth, powder and plates are missing.
- **Start a new world after changing it.** The finds move, and a saved world would not fit them.
- **To turn it on:** write `crash.finds_by_rule,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `crash.finds_by_rule,0`

### Out of the hull's wall

- **Its name in the file:** `crash.wall_out`
- **What it does:** if he hangs inside the wreck's double wall, where his body cannot be, and has not moved for about a second, he is set back on the last place he stood free.
- **Default: OFF.** Off, he can hang between the two skins of the hull with no way out, and freeze there (seen once, seed 1, the mid hull).
- **To turn it on:** write `crash.wall_out,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `crash.wall_out,0`

### The machines can come in through the hull

- **Its name in the file:** `crash.hull_open`
- **What it does:** the machines can walk in through the open side of the wreck and reach him inside: at the bench, at the place where he wakes and by the hull fire. The walls stay closed to them, and steel between him and a machine still stops its bite.
- **Default: OFF.** Off, the hull's own floor counts as steel for them, so they stop some 3 m from the bench and cannot bite him there. Not in every run: now and then the floor is known in time, and then they bite him with the switch off too.
- **To turn it on:** write `crash.hull_open,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `crash.hull_open,0`

### The wreck's trunks stop the machines

- **Its name in the file:** `crash.trunks_block`
- **What it does:** the machines walk round every trunk of the wreck he has not touched, also near him, where the trunks are real logs. A thick one also stops a bite. Once he cuts or moves a trunk, they can walk there again.
- **Default: OFF.** Off, a machine can walk through a wreck trunk near him. It does nothing without `crash.real_logs`.
- **To turn it on:** write `crash.trunks_block,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `crash.trunks_block,0`

### The machines' map stays at the sleeper he is at

- **Its name in the file:** `enemy.sleeper_map_stays`
- **What it does:** at his second or third sleeper the machines keep their map there when the Watcher loses him. And the map is not read again when it is round that sleeper already, which was a stop of about a third of a second.
- **Default: OFF.** Off, a sleeper whose core he has taken, or a half thawed one whose fire is out, draws the map back to itself whenever no raid runs.
- **To turn it on:** write `enemy.sleeper_map_stays,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `enemy.sleeper_map_stays,0`

### The machines' map at the wreck stays good while he is away

- **Its name in the file:** `enemy.patrol_map_stays`
- **What it does:** when he walks more than about 300 m from the wreck, the machines there keep their map. When he is back, the map is read again a little each frame, so there is no stop. A burnt tree of the wreck he fells opens only its own spot on the map.
- **Default: OFF.** Off, the whole map is read in one frame when he leaves and again when he comes home (a stop of about a tenth and a quarter of a second), and at that moment part of the ground is not there yet.
- **To turn it on:** write `enemy.patrol_map_stays,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `enemy.patrol_map_stays,0`

### The hull's walls are solid

- **Its name in the file:** `crash.wall_solid`
- **What it does:** the hulls' walls are two skins with an empty gap of 12 to 26 cm between them. This fills the gap with solid pieces, so he cannot slip into it. Nothing looks different.
- **Default: OFF.** Off, he can end inside the wall and hang there.
- **To turn it on:** write `crash.wall_solid,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `crash.wall_solid,0`

### The patrol searches with lights

- **Its name in the file:** `crash.patrol_search`
- **What it does:** a fire, a shot or the crash draws the patrol. They circle it, stop, and sweep it with lights. In the dark they see only what is in their light, or what a fire or his own light shows. He has a moment to get out of the light before they are sure. Once sure, they always attack. With nothing found for 2 minutes they leave.
- **Default: OFF.** Off, the patrol walks its short route by the clock and carries no light.
- **Its numbers:** the rows that begin with `search.` in the numbers table. All are first guesses.
- **To turn it on:** write `crash.patrol_search,1`
- **To turn it off again:** delete the row, or write `crash.patrol_search,0`

### The patrol comes for the players, not for the wreck

- **Its name in the file:** `patrol.by_player`
- **What it does:** everything that gives off heat, light or noise draws a patrol, wherever it is: a fire, a light, a shot, and a player himself as the weakest. The patrol is made out of sight, 77 to 126 m from the player nearest to that thing, and walks to it. It is heard from where a machine is, once, when one first comes within 30 m of a player. After a search that found nothing they search the building nearest to a player, then walk off. A sleeper no longer holds a patrol back; a raid still does.
- **It works only with** `crash.patrol_search,1`.
- **A fire left burning is a decoy:** it is stronger than a player, so they go to the fire. It draws only with a player within 150 m of it.
- **Its numbers:** `patrol.player_strength`, `patrol.draw_reach_m`, `patrol.building_reach_m`, `patrol.cue_at_m`. All are first guesses.
- **Default: OFF.** Off, a fire, a light or a shot counts only near the wreck, the patrol goes to the wreck, and it is held while a player is at a sleeper.
- **To turn it on:** write `patrol.by_player,1`
- **To turn it off again:** delete the row, or write `patrol.by_player,0`

### Logs keep their side

- **Its name in the file:** `fire.log_turn`
- **What it does:** when a log's body is made anew (after a load, or when wood comes back into play) it lies on the side it lay on before. It no longer stands on an edge and tips over.
- **Default: OFF.** Off is how logs are laid today. The side is still saved; that changes nothing while the switch is off, and old saves still load.
- **To turn it on:** write `fire.log_turn,1`. Works in every playground (read as Play starts).
- **To turn it off again:** delete the row, or write `fire.log_turn,0`

### Cold wood sleeps

- **Its name in the file:** `fire.cold_wood_sleeps`
- **What it does:** wood lying cold and far from any heat stops being worked out every step, so the game runs smoother near large wood piles. It wakes the moment heat, a hand, a hit, a falling support or the snow reaches it. Nothing looks different.
- **Default: ON**, by the home Lead's ruling of 29 Dec.
- **To turn it off** (the way back to how wood worked before): write `fire.cold_wood_sleeps,0`
- **To turn it on again:** delete the row, or write `fire.cold_wood_sleeps,1`
- **Where it works:** only in the crash world. In a plain Play of a playground (Loop, Playground, AnimMix, Fire2) the row is not read and the wood sleeps as by default (found by SHEET-READER-1, 29 Dec).

### Cobbles round a campfire

- **Its name in the file:** `fire.rocks`
- **What it does:** cobbles set round a fire (F takes one, Q sets it down, as today) make it burn longer, a little more for each cobble close to it, up to eight. A cobble is solid to wood: a log that rolls or creeps into it stops there. Cobbles on the windward side also keep some wind off the fire, so it burns a little steadier in a wind (none from the side or downwind; behind a wall they add nothing). A few loose cobbles lie near the start (a stand-in: real cobbles lie only on river gravel and at camp).
- **Default: OFF.** Off means no cobble is laid or counted and the fire burns exactly as today.
- **To turn it on:** write `fire.rocks,1`. Works in every playground (read as Play starts).
- **To turn it off again:** delete the row, or write `fire.rocks,0`

### Hot stones

- **Its name in the file:** `fire.hot_stones`
- **What it does:** cobbles round a fire take its heat, keep it, and give it back: one in the flames gets hot in about a quarter of an hour, and out of the fire it stays warm for about an hour. Standing near warm cobbles warms you a little, on top of the fire. Walk away from a burning fire and its cobbles go on heating until the fire dies, then cool; they are still warm when you come back. It needs `fire.rocks,1` too (that one finds the cobbles).
- **Default: OFF.** Off means no cobble takes or gives heat; the warmth you feel is the fire's alone, as today.
- **To turn it on:** write `fire.hot_stones,1` (and `fire.rocks,1`).
- **To turn it off again:** delete the row, or write `fire.hot_stones,0`

### A fire's light reaches as far as its warmth

- **Its name in the file:** `fire.light_follows_warmth`
- **What it does:** a fire's light on the snow ends where its warmth ends, for a small fire and a big one alike. The warmth is not changed; only the light is moved (a bigger fire lights a wider ring of snow than today). Close to the fire the light is never brighter than today, and a little softer, so the snow, stones, logs and flames there are no longer washed out to flat yellow. The rows starting `fire.light_` tune it.
- **Default: OFF.** Off means the fire's light is exactly as today.
- **To turn it on:** write `fire.light_follows_warmth,1`. Works in every playground (read as Play starts).
- **To turn it off again:** delete the row, or write `fire.light_follows_warmth,0`

### Head light

- **Its name in the file:** `gear.head_lamp`
- **What it does:** he wears a small lamp on a strap round his head. U turns it on and off. The battery runs down only while it is on, for three nights of light when full. In the last tenth it flickers, then it goes dark and stays on his head. U on the empty lamp puts in a new power cell, if he has one. Nothing on it wears or breaks. He has none at the start: the bench makes it from 1 lens, 2 wire and 2 cloth. The recipe shows once he has held a lens. The bench list is there only with `craft.slice,1` too. The new lamp is worn at once and is empty: U takes a power cell from the pack.
- **Default: OFF.** Off means no head light and no recipe. Every playground (a playground without the bench: `lamp.debug_cells,2` in numbers.csv puts one on him with two cells).
- **To turn it on:** write `gear.head_lamp,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `gear.head_lamp,0`

### Snowshoes

- **Its name in the file:** `gear.snowshoes`
- **What it does:** the bench makes a pair of snowshoes from 4 sticks and 2 cloth. He wears them at once. Wide feet spread his weight, so he sinks less in loose snow, walks faster in it, and packs a shallower trail. On a packed trail or bare ground they change nothing. They never wear out.
- **Default: OFF.** Off means no recipe, and he sinks as before. It needs the bench: `craft.slice,1`. In deep fresh snow the shoes show on top of the snow and he half squats; with `anim.knee_reach,1` his legs are straighter and the snow hides the shoes.
- **To turn it on:** write `gear.snowshoes,1`
- **To turn it off again:** delete the row, or write `gear.snowshoes,0`

### Shovel

- **Its name in the file:** `gear.shovel`
- **What it does:** the bench makes a metal plate from 3 wreck metal, and a shovel from 2 sticks and 1 plate. The shovel goes on the bar. With it in hand: press the left mouse to scoop snow, hold to load the blade, let go to throw it where you look, up to 3 m away. Snow thrown on a fire puts it out. It never wears out.
- **Default: OFF.** Off means no recipe and no shovel. It needs the bench: `craft.slice,1`. For charcoal from the dead fire: `fire.charcoal,1`.
- **To turn it on:** write `gear.shovel,1`
- **To turn it off again:** delete the row, or write `gear.shovel,0`

### Storage box

- **Its name in the file:** `gear.storage_box`
- **What it does:** a wooden box that stands in the world and holds 12 places of things. The bench counts and takes what is in a box within 5 m of it. Look at the box: F with a thing of the bar in hand puts all of that place in; F with empty hands takes the last thing out.
- **Default: OFF.** Off means no box. For now `Ctrl` + `Page Down` sets one down in front of him, for tests and free: the hammer and its price in planks come with the building system.
- **To turn it on:** write `gear.storage_box,1`
- **To turn it off again:** delete the row, or write `gear.storage_box,0`

### Heater

- **Its name in the file:** `gear.heater`
- **What it does:** the bench makes a heater from a metal plate, 8 wire, 6 moving parts and a chip. He wears it at once, at his left hip. It has one place for a hot thing: choose a tin of embers in the bar and press `J`. In the heater all its heat reaches him, from the pack only half. `J` with no hot thing chosen takes it out again. When it has gone cold the empty tin goes back to the pack. The heater itself never wears out.
- **It needs:** something hot to put in, so `item.embers_tin,1` and what that needs.
- **Default: OFF.** Off means no heater anywhere.
- **To turn it on:** write `gear.heater,1`
- **To turn it off again:** delete the row, or write `gear.heater,0`

### Outline on what he will act on

- **Its name in the file:** `look.aim_outline`
- **What it does:** a thin faint line round the one thing his next press acts on: F, or the left button while the axe is in his hand. Not through walls. One part (`Core/FPick.cs`) picks the one thing F is for: the thing the crosshair is on, else the nearest to its line. The outline and the press both go by it. On it now: the pack (wood, stones, a dropped bundle, the bench, the sledge) and the storage box. The finds, the rifle and ammo cases, places to search, frozen soldiers, buried boxes, berry bushes, warm stones and the embers for the tin have the outline too, but still read the key themselves: two of those side by side can both act on one press. No outline yet: a sleeper's core, mending with the hammer, the fire for a stick in his hand. While the rope is in his hand there is no line, by the Lead's word. More: `reports/look-at-1/README.md`.
- **Default: OFF.** Off means no line, nothing is picked, and F works as before.
- **To turn it on:** write `look.aim_outline,1`
- **To turn it off again:** delete the row, or write `look.aim_outline,0`
- **Its look:** `look.aim_look` in `numbers.csv` picks a line of `Tables/aim_looks.csv`: 1 pale warm, 2 pale cold, 3 yellow (colour, width, strength; stand-ins)

### Battery bar

- **Its name in the file:** `hud.battery_bar`
- **What it does:** a thin bar low in the place of anything with a battery, like a durability bar: pale when full, orange, then red when low, dark red when empty. Loose power cells and a spare head light show it in the pack and the hotbar. The head light on his head shows it in one small place to the right of the open pack. That place is only for looking: a click there does nothing. No number and no new gauge.
- **Default: OFF.** Off means no bar and no place beside the pack. The head light itself needs `gear.head_lamp,1`.
- **To turn it on:** write `hud.battery_bar,1`
- **To turn it off again:** delete the row, or write `hud.battery_bar,0`

### His legs reach the ground under loose snow

- **Its name in the file:** `anim.knee_reach`
- **What it does:** his feet stand on the firm ground his body stands on, not on top of the loose snow. He stands and walks with straighter legs in fresh snow, instead of half squatting. Best seen standing still in untrodden snow, from the side. With it on, his hips also follow the ground more slowly, so they do not bob: the row `anim.knee_hips_s` in numbers.csv. Nobody has judged it in play yet.
- **Default: OFF.** Off means his feet stand on top of the loose snow, as before.
- **To turn it on:** write `anim.knee_reach,1` (read as Play starts). Works in every world with this body.
- **To turn it off again:** delete the row, or write `anim.knee_reach,0`

### The plain walk with no rifle in his hands

- **Its name in the file:** `anim.plain_walk`
- **What it does:** with no rifle in his hands he stands, walks, jogs, backs off and turns facing the way he goes, and his arms swing free. With the axe he also walks square; that arm hangs as before. With the rifle in his hands nothing changes. His speeds do not change.
- **Default: OFF.** Off means his body stays turned about 40 degrees to the right when he walks without the rifle, as before.
- **To turn it on:** write `anim.plain_walk,1`. With it, `anim.hunch_deg` leans him forward by that many degrees (14, the director's pick of 1 January; 0 = upright).
- **To turn it off again:** delete the row, or write `anim.plain_walk,0`

### Machines drop parts

- **Its name in the file:** `loot.parts`
- **What it does:** a killed machine leaves parts instead of machine scrap: wire, moving parts, power cells, and now and then a chip or a lens. The charger always leaves a chip or a lens. Each lies on the snow with a small light in its rarity's colour; walk over it to take it. What drops, how much and how often: `StreamingAssets/Tables/drop_lists.csv` and `drops.csv`. The lights: the rows starting `loot.`. Drops lying on the ground are not kept by a save.
- **Default: OFF.** Off is how it is today: 1 kill in 5 leaves machine scrap, and the charger leaves nothing.
- **To turn it on:** write `loot.parts,1`
- **To turn it off again:** delete the row, or write `loot.parts,0`

### Machines: slopes slow them all the way up

- **Its name in the file:** `enemy.slope_every_frame`
- **What it does:** a machine walking uphill stays slow for the whole climb, by your own slope rule. Today it slows for a moment at each metre and speeds up again.
- **Default: OFF.** Off is how the machines walk today. On means they reach you later over hills.
- **To turn it on:** write `enemy.slope_every_frame,1`
- **To turn it off again:** delete the row, or write `enemy.slope_every_frame,0`

### Machines: slopes as you feel them

- **Its name in the file:** `enemy.slope_stretch`
- **What it does:** the machines read how steep a slope is the same way your own body does. They are a little faster on slopes of about 35 to 42 degrees.
- **Default: OFF.** Off is how the machines walk today.
- **To turn it on:** write `enemy.slope_stretch,1`
- **To turn it off again:** delete the row, or write `enemy.slope_stretch,0`

### Machines: they find your trail

- **Its name in the file:** `enemy.trail_reread`
- **What it does:** every 3 seconds the machines look again at the snow within 12 m of you, so their way can follow a trail you have just packed. Their map also counts the snow in finer steps, so each pass makes your trail a little cheaper for them.
- **Default: OFF.** Off is how the machines walk today.
- **To turn it on:** write `enemy.trail_reread,1`
- **To turn it off again:** delete the row, or write `enemy.trail_reread,0`

### Machines: some climb high walls

- **Its name in the file:** `enemy.climb_high`
- **What it does:** about half of the machines climb a wall of any height: up, over the top and down the other side. The other half gnaws at it. A part of the wall that stands out half a metre or more stops the climbers there. How many climb, how fast, and how wide such a lip must be: the rows starting `enemy.climb_`.
- **Default: OFF.** Off is how it is today: they go over a wall up to 1.5 m high, and go round or gnaw at a higher one.
- **To turn it on:** write `enemy.climb_high,1`. In the swarm playground: Alt+T, the panel on the left.
- **To turn it off again:** delete the row, or write `enemy.climb_high,0`

### Machines: they do not turn back at a ledge

- **Its name in the file:** `enemy.steady_way`
- **What it does:** machines spread out and push each other as they walk. Today that can shove one off a low ledge it cannot step back up, so it walks back round and falls off again. With this on it is not pushed off there. Their map is also made again when the snow on your trail changed while it was being made.
- **Default: OFF.** Off is how the machines walk today.
- **To turn it on:** write `enemy.steady_way,1`
- **To turn it off again:** delete the row, or write `enemy.steady_way,0`

### Machines: a patrol starts where it has a way

- **Its name in the file:** `enemy.start_has_way`
- **What it does:** a patrol is made only at a place from which the machines can walk to what draws them. Today it can be made at the foot of a cliff it cannot climb, and it stands there. With this on, such a place is passed over and the next one is asked. If no place has a way, the visit waits and asks again every 2 seconds; the log says so, with the number of places asked. Coming down a cliff is allowed.
- **It asks the land and deep water only,** not walls or the wreck's steel.
- **Works with and without** `patrol.by_player`.
- **Default: OFF.** Off is how patrols start today.
- **To turn it on:** write `enemy.start_has_way,1`
- **To turn it off again:** delete the row, or write `enemy.start_has_way,0`

### Machines: deep water is closed

- **Its name in the file:** `enemy.water_closes`
- **What it does:** machines go round open water that is deeper than their belly. Today they walk along the bottom. The charger keeps out of it too: it goes round if it finds a dry way within 24 m, else it stops at the edge, faces you and waits, and its charge stops at the edge. It does not wind up at you across deep water. How deep it may wade is the row `enemy.charger_wade_m`.
- **Default: OFF.** Off is how the machines walk today.
- **To turn it on:** write `enemy.water_closes,1`
- **To turn it off again:** delete the row, or write `enemy.water_closes,0`

### Work mode and weapon mode

- **Its name in the file:** `play.two_modes`
- **What it does:** Tab changes between two modes; the pack opens and closes on E instead (I before the director's 31 Dec play fix). While the pack or a list is open Tab does nothing. Work mode is the bar as it is; the rifle stays on his back, also with empty hands. In weapon mode the bar hides and the rifle is in his hands; 1 is the rifle, 5 (or U) the head lamp; 2, 3 and 4 only give a dull "no" for now. The change takes `mode.draw_s`. What he carries is laid at his feet. With `fire.torch` on, a burning stick laid down this way stays lit; without it a loose stick can go out in the wind. A burning stick in his hand is laid flat before him and a little to his right, the flame outward so he sees it, and it warms him there at once. It keeps that place while it burns: it sinks with the snow but does not slide downhill; no room on the right, then the left, then straight ahead. Known, not mended: with a built floor under him or at all three places, a step of more than 0.6 m there, or a wall in front of each, the stick is dropped as by Q and warms him as a fire only once it lies still, up to 8 s later.
- **Default: OFF.** Off is today: empty hands bring the rifle out, Tab is the pack.
- **To turn it on:** write `play.two_modes,1`. Works in the play world (read as Play starts). It needs the crash site's part of MODES-1 (Coder 3).
- **To turn it off again:** delete the row, or write `play.two_modes,0`

### The mouse wheel steps the bar

- **Its name in the file:** `play.wheel_bar`
- **What it does:** the director's 1 Jan word: "Remove all tools function that use scroll. Only keep scroll in the shortcut tool bar". One notch of the mouse wheel steps the bar one place (down: the next place, up: the one before), round at both ends, whatever is in the hand (the hammer and the shovel too) and with wood in the arms (the wood stays in the arms). In weapon mode it steps the four weapons as the keys 1 to 4 do. With the pack, a list or the build menu open it does nothing. No tool reads the wheel any more: carried sticks and logs no longer turn (they are laid as they are held, the ghost shows where, the squaring to a neighbour stays); the hammer picks its pieces from the build menu only (the last piece stays chosen); a tool with a size (the level and raise brush, the stake's height) takes **Z** (less) and **X** (more) instead. Lists that scroll inside an open window keep scrolling.
- **Default: OFF.** Off is today: the wheel turns the carried wood.
- **To turn it on:** write `play.wheel_bar,1`
- **To turn it off again:** delete the row, or write `play.wheel_bar,0`

### A burning stick is a torch

- **Its name in the file:** `fire.torch`
- **What it does:** a burning stick in the hand burns from its far end toward the hand, about 4 minutes for a whole found stick. Over the last 20 cm before the hand the flame sinks, its pool of light draws in and gutters, and it crackles more often. Near the hand it warns once, then hurts a little each second until he lets go. The small flame sign beside the thermometer is on while the torch burns well, in any wind, and goes out as the flame sinks. A split stick stands the same wind as a found one, about 11 m/s in the hand (stand-in). Dropped it is ordinary burning wood with the weight it has left. Thrown at a fire it lies down across the pile. With it on, "the fire catches", "the fire is down to embers" and "the fire is dead" are only said for a fire within 3 m of him, or one within 8 m that he sees, never for a torch he put down.
- **Default: OFF.** Off means a held burning stick burns as today.
- **To turn it on:** write `fire.torch,1`. Works in every playground (read as Play starts).
- **To turn it off again:** delete the row, or write `fire.torch,0`

### A thrown torch rests on two logs

- **Its name in the file:** `fire.torch_two_logs`
- **What it does:** only with `fire.torch` on. A burning stick thrown on a fire is laid where a log holds it on each side of its weight.
- **Default: OFF.** Off lays it over the top log at the middle of the hot wood. In the test of 30 Dec that kept more sticks on the fire than this rule did.
- **To turn it on:** write `fire.torch_two_logs,1`. Works in every playground (read as Play starts).
- **To turn it off again:** delete the row, or write `fire.torch_two_logs,0`

### Hand light from the start

- **Its name in the file:** `light.hand_from_start`
- **What it does:** the weak hand light he owned from the first minute, on U, as it was before 29 Dec.
- **Default: OFF**, by the director's word of 29 Dec. Off means he has no light of his own from the start. A burning stick in the hand works as before.
- **To turn it on:** write `light.hand_from_start,1`. Works in every playground (read as Play starts).
- **To turn it off again:** delete the row, or write `light.hand_from_start,0`

### Lamp in the buried box

- **Its name in the file:** `light.box_lamp`
- **What it does:** opening the buried box puts a lamp in his hands that lights about 9 m round him, on and off with U, as it was before 29 Dec.
- **Default: OFF**, by the director's word of 29 Dec ("clean slate. We have no light on us"). Off means the box still hums, steams, is dug out and opens with F, but nothing is in it. With this and the hand light both off, U does nothing.
- **To turn it on:** write `light.box_lamp,1`. Works in every playground (read as Play starts).
- **To turn it off again:** delete the row, or write `light.box_lamp,0`

### Things in the buried box

- **Its name in the file:** `box.loot`
- **What it does:** the buried box gives things. When it is opened they fall on the ground round it, and he picks them up like any other thing. No box is put down by hand: every box, the nearest one too, comes from its biome's row and the seed, and looks and steams like every other. How many lie in each biome, how far from the crash and from each other, and which pool they give from is in `StreamingAssets/Tables/box_biomes.csv`; what a pool gives in `box_pools.csv` and `box_items.csv` (the start biome's pool gives the head lamp's lens, wire and power cell often); how far their steam and body reach, and how far they keep from a tree or a lying trunk, in `box_kinds.csv`.
- **Default: OFF.** Off means one box, where it did lie, and it opens empty. With it on that box is not there, so `light.box_lamp` gives nothing.
- **To turn it on:** write `box.loot,1`. Read as Play starts.
- **To turn it off again:** delete the row, or write `box.loot,0`

### Boxes by the land's rule alone

- **Its name in the file:** `box.world_rules`
- **What it does:** the buried boxes are laid by the seed and the land alone. A box no longer keeps a distance from the crash (the sheet's `crash_m` is not read); it only keeps off the ground the wreck itself lies on, with `box.wreck_off_m` (15 m) round its pieces, its fires and its finds, and off ground that another placing rule holds. So boxes can lie nearer to where he wakes. How many lie in a square km is the sheet's, as before. An older save keeps every box he has been near or opened, where it was and as he left it. Needs `box.loot` on.
- **Default: OFF.** Off means the boxes of today: each keeps its row's distance from the crash.
- **To turn it on:** write `box.world_rules,1` (and `box.loot,1`). Read as Play starts.
- **To turn it off again:** delete the row, or write `box.world_rules,0`

### Machines: ice blue glow

- **Its name in the file:** `enemy.ice_blue_glow`
- **What it does:** every glow on a machine turns from orange to one ice blue, as bright as before: the small machines' eyes, bite wind-up and hit flash, the charger's vent and lights, and a sleeper's core and its pulse ring. The bright middle stays white; a blue ring and a blue glow lie round it (rows `enemy.glow_ring_share`, `enemy.glow_size`, `enemy.glow_strength`, `enemy.glow_ring_bright`). Up close the ring is soft and the glow narrower, so you still see the machine (rows `enemy.glow_near_m`, `enemy.glow_near_size`, `enemy.glow_near_bright`; `enemy.glow_near_m,0` keeps the plain ring). The core on your back stays warm and becomes a small glow on the back itself (rows `sleeper.carried_glow_m`, `sleeper.carried_glow_strength`) in place of today's big ball and lamp; the row `sleeper.carried_core_warm` set to 0 turns it blue too. Fires stay as they are.
- **Default: OFF.** Off is the orange glow of today. Works in every playground (read as Play starts).
- **To turn it on:** write `enemy.ice_blue_glow,1`
- **To turn it off again:** delete the row, or write `enemy.ice_blue_glow,0`

### Machines: the charger packs the snow

- **Its name in the file:** `enemy.packs_snow`
- **What it does:** the charger presses the snow down where it walks and charges, and leaves a lane you can see and walk. The small machines leave no lane. How hard it presses is the row `enemy.charger_pack_share`.
- **Default: OFF.** Off is how it is today: it leaves the snow as it was.
- **To turn it on:** write `enemy.packs_snow,1`
- **To turn it off again:** delete the row, or write `enemy.packs_snow,0`

### Frozen things to thaw

- **Its name in the file:** `thaw.sites`
- **What it does:** frozen soldiers, crates and small machines stand in blocks of ice in the world. A fire close by thaws them, a bigger fire faster. Once thawed, he searches them like any other find. An emptied one comes back some days later at another place. The times and sizes are rows in thaw_sites.csv; how many there are and where is the rows `soldier`, `crate` and `machine` of places.csv. When a row has no spare place, the emptied one stays empty until there is one. With `place.fill` on too, how many there are and where comes from places_fill.csv instead: they lie all over the land, and how steep the ground may be is that sheet's number alone.
- **Default: OFF.** Off, there are none.
- **Start a new world after changing it.**
- **To turn it on:** write `thaw.sites,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `thaw.sites,0`

### A bigger fire thaws the sleeper faster

- **Its name in the file:** `thaw.sleeper_big_fire`
- **What it does:** the sleeper thaws by the same rule as the other frozen things: the hotter the fire at the ice, the faster, up to 4 times as fast. Its row is `sleeper` in thaw_sites.csv.
- **Default: OFF.** Off, the sleeper thaws as he played it.
- **To turn it on:** write `thaw.sleeper_big_fire,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `thaw.sleeper_big_fire,0`

### One weight: things weigh what they are

- **Its name in the file:** `haul.one_weight`
- **What it does:** a thing weighs its drawn size times what its material weighs (wood 500 kg a cubic metre, rock 2600; the list is `Tables/materials.csv`). In the pack: a stick 1.1 kg (was 2), a kindling 0.2 kg (was 0.5), a flake 0.2 kg (was 1). In the arms, on the sledge and dragged, wood weighs as thick as it is drawn: a branch 2.5 kg, a split log 8.4 kg, a trunk 155 kg (was 39), so a trunk drags much slower. The hand rock is drawn smaller, 14 x 9 x 12 cm, and still weighs 2 kg. Things with nothing to measure weigh what the real thing does (column `real_kg` in `Tables/things.csv`: a rifle 4, an axe 1.5, a tin 0.4). A piece is carried alone in the arms from 3 kg (row `haul.alone_kg_real`), so a branch still goes five at a time. How long wood burns follows the same drawn weight (size times material), as the fire does everywhere. The pack's limit and how many fit in one place do not change.
- **Default: OFF.** Off means every weight and the hand rock's size are exactly as today.
- **To turn it on:** write `haul.one_weight,1`. Works in every playground (read as Play starts).
- **To turn it off again:** delete the row, or write `haul.one_weight,0`

### The Watcher: a storm and trees hide him

- **Its name in the file:** `watch.poor_sight`
- **What it does:** in a storm, or with three trees standing within 6 m of him (a stump under 1.5 m does not count), the Watcher sees him only poorly. It cannot lock on, and wanted falls. A storm is a blizzard whose own wind is 10 m/s or more; an ordinary night (6 m/s) does not hide him. Fog alone never hides him. The numbers are the rows `watch.hide_storm_wind_ms`, `watch.hide_trees_m`, `watch.hide_trees_n` and `watch.hide_tree_min_m` (lower ones are stumps and do not count).
- **Default: OFF.** Off is how it is today: weather and trees make no difference to the Watcher. It does something only where the Watcher's gaze itself is on (`WatchGazeSettings`, off today).
- **To turn it on:** write `watch.poor_sight,1`
- **To turn it off again:** delete the row, or write `watch.poor_sight,0`

### The searcher: a flying machine in place of the eye on the summit (a test)

- **Its name in the file:** `watch.searcher`
- **What it does:** one big flying machine searches the dead forest with a light. The eye on the summit stops looking, and its beam and glow are not drawn. In its light and in its line of sight he is found: it comes lower, holds the light on him, and the raid comes as it does for the Watcher. He can hide from it before it finds him, but on foot he cannot outrun it. Once it has found him only a flash shakes it, or 4 magazines shoot it down; then it drops one component and a new one comes after 5 minutes. Its numbers are the rows `searcher.*`. Its body, its sounds and all its numbers are stand-ins.
- **Default: OFF.** Off is the Watcher on the summit exactly as before.
- **To turn it on:** write three rows: `watch.searcher,1`, `land.biomes_by_land,1` and `land.start_low,1`. The last two give seed 1 its dead forest. Crash world only.
- **To try the flash:** the Delete key flashes it without using up a flashbang.
- **To turn it off again:** delete the row, or write `watch.searcher,0`

### Heavy shooting calls the searcher

- **Its name in the file:** `watch.searcher_hears`
- **What it does:** about 40 rifle shots close together call the flying searcher to the place of the sound. It does not know where he is: it flies to that place, searches round it for 90 s within 80 m. If it finds nobody, its rounds stay away from the players for 3 minutes, unless new shooting calls it. If he has run he got away; if its light finds him, all goes on as before. More shooting while it is on its way or searching moves it to the newer place. Blasts count as 10 shots. A shot now and then, the axe, a falling tree and running never call it. He can tell it is coming by its sound growing from that side. Its numbers are the rows `searcher.hear_*`, all stand-ins. `searcher.hear_calls_at_shots` is how many shots it takes: one full magazine held down is enough at 40. `searcher.hear_far_m` is how far it hears.
- **Default: OFF.** Off is the searcher as it was: it hears nothing.
- **To turn it on:** write `watch.searcher_hears,1` beside the three rows of the searcher above. Without `watch.searcher` it does nothing.
- **To turn it off again:** delete the row, or write `watch.searcher_hears,0`

### He sees and hears that he is burning

- **Its name in the file:** `fire.burn_signs`
- **What it does:** while a fire burns him, the screen's rim goes red, fading inward into a soft dark shade, and beats, fire flares up once at the start, and he grunts. On embers it is weaker. It goes as soon as he steps out. Nothing warns him before it hurts, and the damage is not changed.
- **Default: OFF.** Off is how it is today: only the small burning sign on the HUD.
- **To turn it on:** write `fire.burn_signs,1`
- **To turn it off again:** delete the row, or write `fire.burn_signs,0`

### The wind eats a fire he has left

- **Its name in the file:** `fire.away_wind`
- **What it does:** a fire far from him (out of the world near him) burns down faster in a wind, as a fire near him does. Each piece of wood keeps the wind it had when he left, after its shelter (a wall, a snow bank, cobbles), so a sheltered fire lasts longer than one in the open.
- **Default: OFF.** Off is how it is today: a fire he has left burns as if there were no wind eating it.
- **To turn it on:** write `fire.away_wind,1`
- **To turn it off again:** delete the row, or write `fire.away_wind,0`

### A small fire melts a small hollow

- **Its name in the file:** `fire.small_hollow`
- **What it does:** a burning stick or a few (under about 2.5 kW), dropped or thrown on snow, melts a small, soft, round hollow and sinks into it over a minute, instead of a hole 1 m wide at once. As the fire grows hotter the hollow widens slowly into the fire pit of today. The hollow of a dead fire stays. The numbers are the rows `fire.hollow_...` in the balance sheet.
- **Default: OFF.** Off is how it is today: every fire on snow, one stick too, clears a hole 1 m wide at once.
- **To turn it on:** write `fire.small_hollow,1`
- **To turn it off again:** delete the row, or write `fire.small_hollow,0`

### Signals: one list of what can be seen and heard

- **Its name in the file:** `signals.list`
- **What it does:** fires and shots are written to one list, and whoever wants to notice them reads it there. Nothing in play should change. How often fires are written is the row `signals.fire_every_s`; how long a shot stays is `signals.shot_keep_s`.
- **Who reads it:** a raid (shots) and the patrol (fires and shots). Off, both find them their own way, as before.
- **Default: OFF.** Off is how it is today.
- **To turn it on:** write `signals.list,1`
- **To turn it off again:** delete the row, or write `signals.list,0`

### The fire's words hold until something real changes

- **Its name in the file:** `fire.words_hold`
- **What it does:** the words that tell how long the fire will last are counted again only when something real changes (wood put on or taken off, a wall, the wind, the fire burning well below the count's own curve). A change drops a count that is under way; a finished count holds. In a quiet camp that is 0 or 1 count a minute instead of one every few seconds. The words and the minutes they say stay the same.
- **Default: OFF.** Off is today: the words are counted as before.
- **To turn it on:** write `fire.words_hold,1`
- **To turn it off again:** delete the row, or write `fire.words_hold,0`

### The fire's count takes coarser steps far from anything that decides

- **Its name in the file:** `fire.words_coarse`
- **What it does:** far into the count, away from anything that decides the words, the count of how long the fire lasts takes longer steps (`coarseStepS`, from `coarseAfterS`, 600 game s, on the fire's tuning); it never steps past a whole minute. The check shows it is never longer, says the same word, and keeps the kW within 5 % at each whole minute. Best with `fire.words_hold`.
- **Default: OFF.** Off is today: the count steps as before.
- **To turn it on:** write `fire.words_coarse,1`
- **To turn it off again:** delete the row, or write `fire.words_coarse,0`

## Checked on 29 December

- **The fetch leaves the file alone.** On 29 Dec a `GrandEngine/my-switches.csv` was written, then `git checkout -f --detach origin/survival/sleeper-1` was run (the fetch this page gave then). Afterwards the file was there, unchanged. The safe pair above replaces that command now.
- **The pair leaves it alone too.** Also on 29 Dec, in a throwaway folder on the new history and on no branch, with `GrandEngine/my-switches.csv` written: the folder was put back 5 commits, then the pair was run (`git fetch origin survival/sleeper-1`, `git reset -q origin/survival/sleeper-1`, `git checkout -f`). It moved from fb0a600a5 to ba269c6f0 (28 files changed), `git status` said "Not currently on any branch" and nothing to commit, and the file was there, byte for byte the same.
- **A row turns a switch.** The crash world was started on seed 1 with the row `fire.cold_wood_sleeps,0`. The Console said `MY-SWITCHES fire.cold_wood_sleeps: on -> off` and `1 taken, 0 refused`, and the start check passed.
- **Wrong rows are refused and the game still starts.** The test file was saved with a BOM and had a header line, `fire.no_such_switch,1`, `fire.cold_wood_sleeps,maybe` and `just words`. Each wrong row got its own refused line. The good row was taken (`already on`), and the start check passed.
- **Changing numbers.csv by hand is a trap.** That file is tracked by git, so the fetch (its `checkout -f`) throws a hand edit away without a word. A `git pull` would instead stop with "your local changes would be overwritten" whenever the fetched commit also changes that file. So use this file, not numbers.csv, for your own settings.

### Charcoal

- **Its name in the file:** `fire.charcoal`
- **What it does:** a minute after a fire's last glow, the charred wood left in it turns into black lumps of charcoal, a quarter of its weight. A fire that burnt everything leaves none. Pick the lumps up with F like any wood. A match does not light one, a burning fire does, and each kilo gives 1.8 times the heat of wood. A single charred stick is too little and stays a stick.
- **Default: OFF.** Off is the fire of today: charred wood stays where it is.
- **To turn it on:** write `fire.charcoal,1`
- **To turn it off again:** delete the row, or write `fire.charcoal,0`

### Sticks and kindling come back in the forest

- **Its name in the file:** `forest.litter_back`
- **What it does:** a stick or a kindling he took from under a dead tree lies there again after `forest.litter_back_days` game days (numbers.csv, 20), at its own place. It is laid the next time he comes there from more than 34 m off, never while he stands by it. A piece that only rolled a little and still lies there is not laid twice.
- **It needs:** the forest (`land.biomes_by_land,1`). The big logs, the standing trees and the wood outside the forest are as before.
- **Saved:** what he took stays taken after a load, and its days go on (played time). Turn it on with a new game: a save made without it could show some sticks double once (not tested).
- **Default: OFF.** Off is today: what he took does not come back until the game starts anew, and nothing of it is saved.
- **To turn it on:** write `forest.litter_back,1`
- **To turn it off again:** delete the row, or write `forest.litter_back,0`

### One health for each tree

- **Its name in the file:** `tree.harm`
- **What it does:** a tree has one health. The axe and the fists both take from it. It falls to the same number of strokes and blows as today. What he may notice: a tree he first punched falls sooner to the axe, and the other way round. It cracks once when it is about to fall (stand-in sound). A harmed forest tree keeps its harm in a save. Bullets and blasts harm it too: a rifle round very little, a blast much (row `wood_standing`, columns `bullet` and `blast` in Tables/materials.csv, stand-ins). Only trees within about 18 m of him have a body to hit; one farther off is only drawn, as today.
- **Its number:** `tree.stroke_harm` in numbers.csv (30, a stand-in): what one stroke takes from wood. It changes no stroke count by itself. `tree.near_fall` (0.8): from this share gone it cracks. Three more are the stump's: `tree.stump_high_m`, `tree.stump_share`, `tree.stump_digs`.
- **Default: OFF.** Off is today.
- **To turn it on:** write `tree.harm,1`
- **To turn it off again:** delete the row, or write `tree.harm,0`

### A felled tree leaves a stump

- **Its name in the file:** `tree.stump`
- **What it does:** a felled tree leaves a stump 30 cm high. It takes half the tree's strokes to take out, with the axe; a shovel takes it out in 8 digs. Bare fists do not. It gives a few short pieces of firewood. The burnt stumps at the wreck become real too. A stump, its harm and that it is out are kept in a save.
- **It needs** `tree.harm` on.
- **Default: OFF.** Off is today: a felled tree leaves nothing. Turn it on before the game starts: the wreck's burnt stumps are laid at the start.
- **To turn it on:** write `tree.stump,1`

### A health bar on a harmed tree

- **Its name in the file:** `look.health_bar`
- **What it does:** a tree that has taken harm shows a thin bar when he looks at it: health left of full health. A whole tree shows none. It takes the place of the fists' "3 / 12".
- **It needs** `tree.harm` on: without it no tree has a health to show.
- **Default: OFF.**
- **To turn it on:** write `look.health_bar,1`

### The wood of the wreck's trees lies spread out

- **Its name in the file:** `forest.wreck_spread`
- **What it does:** the dead trees the game plants round the wreck keep at most 3 sticks and 3 twigs under one trunk. The others lie 2.5 to 7 m out from it, as the forest's do, and do not bring another trunk over its 3 while there is room elsewhere. No piece is laid in a trunk, in something solid (the hull, a bank, a rock), in water, on ice or near a burning fire. A tree still gets one piece back per 600 s, up to its stock. A tree the crash takes away (within 90 m of his wake place or a crash fire) lays no wood; with the switch off its 22 pieces lie there with no tree over them.
- **Its numbers (numbers.csv):** `forest.wreck_stock` (22 pieces a tree), `forest.wreck_sticks_under` (3), `forest.wreck_twigs_under` (3; 0 = no limit), `forest.wreck_spread_near_m` (2.5), `forest.wreck_spread_far_m` (7). They count only with the switch on.
- **An old save:** nothing that lies there is moved or taken away.
- **Default: OFF.** Off is today: all of a tree's wood lies within 2 m (snag) or 3.5 m (standing tree) of it.
- **To turn it on:** write `forest.wreck_spread,1`
- **To turn it off again:** delete the row, or write `forest.wreck_spread,0`

### Hand rocks come back

- **Its name in the file:** `forest.rocks_back`
- **What it does:** a hand rock he picked up from the ground lies there again after `forest.rocks_back_days` game days (numbers.csv, 20), at its own place. It is laid when he comes back after being so far off that the game dropped that piece of ground (260 to 450 m, by the direction he went), or after a load, never while he stands by it. Every hand rock the land lays counts, in the forest and outside it. Rocks he put down himself are as before.
- **Saved:** when he took it, and its days go on after a load (played time). In a save made without the switch, the days of a rock already taken start when the save is first loaded with it.
- **Default: OFF.** Off is today: a rock he picked up never comes back.
- **To turn it on:** write `forest.rocks_back,1`
- **To turn it off again:** delete the row, or write `forest.rocks_back,0`

### Places from the table, written down only

- **Its name in the file:** `place.shadow`
- **What it does:** when the crash world stands, the game works out the places of the rows in `Tables/places.csv` (today one row, the first sleepers) and writes them in the Console beside the places the sleepers really have (`PLACE-1 shadow ...`). It places nothing and changes nothing in the world.
- **Default: OFF.** Off, nothing is worked out. The table itself is read at the start, as every table is.
- **To turn it on:** write `place.shadow,1`
- **To turn it off again:** delete the row, or write `place.shadow,0`

### Places by the land and the seed

- **Its name in the file:** `place.fill`
- **What it does:** when the world is made, the places of `Tables/places_fill.csv` (soldiers, crates, dead machines, berry bushes, old hulls) are worked out for the ground round him, and later ahead of him on a worker. The dead forest leaves out the trees in their footprints. The save holds what he changed, by the place's number. With `thaw.sites` on as well, the frozen soldiers, crates and small machines lie at these places, and what he has thawed or emptied goes into the save. It lays no berry bush and no old hull yet: there you see a clearing in the forest and nothing in it.
- **Default: OFF.** Off is the land exactly as today: the forest is not asked anything new, no object is made and not a byte goes into the save.
- **To turn it on:** write `place.fill,1`, and start the game again. It needs `land.biomes_by_land,1`.
- **To turn it off again:** delete the row, or write `place.fill,0`, and start again.
- **The number beside it:** `place.tuned_reaches_old_save` in the number sheet, 1 = tuned numbers of `places_fill.csv` also count in an old save, 0 = a world keeps the numbers it was made with.

### Harm by material

- **Its name in the file:** `harm.materials`
- **What it does:** a hit names its kind (a bullet or a blast), and the target takes its material's share of it. The shares are the columns `bullet` and `blast` in `Tables/materials.csv`; the machines and the charger are metal. Every share is 1 today, so with the switch on every hit is still exactly as today. The axe names no kind yet and always does its whole hit.
- **Default: OFF.** Off means every hit is exactly as today.
- **To turn it on:** write `harm.materials,1`. Works in every playground (read as Play starts).
- **To turn it off again:** delete the row, or write `harm.materials,0`
### The frame: the new way of building

- **Its name in the file:** `grid.frame`
- **What it does:** it is the switch for the new build system; each step of the build plan comes alive behind it. So far, step 1: a build begun while it is on has ONE level. The stone slab fixes it at the highest ground under its own square, and every wall, stair and floor stands on that level or a whole metre over it, instead of each square on its own ground. On flat ground you see almost no difference. Uphill a wall piece stands sunk in the ground and says how far its top is over the ground; where the ground lies more than 25 cm under the build's level a piece is refused, until columns come (step 4). Cost and health of wall, stair and floor come from the sheet `Tables/pieces.csv` (today's values). A build begun while the switch was off keeps today's rules. Step 2: with the switch on the builds are in the save. In the seeded world the game's own save (F5 and F9 with the debug keys) holds every build, and a load brings back exactly what stood then: what was built since goes, what was broken since stands again. A save made with the switch off holds no builds and loads as today. A save made with the switch on, loaded with it off: the builds simply stay as they stand at that moment; nothing is lost, and with the switch on again the same save brings them back. Also with the switch on: you can build in the seeded world too (B picks a piece there, as on the grid pad), and in the Playground and on the grid pad F5 and F9 save and load the builds in a file beside the save.
- **Default: OFF.** Off is the building of today.
- **To turn it on:** write `grid.frame,1`
- **To turn it off again:** delete the row, or write `grid.frame,0`
- **Step 3, the hammer (with it on):** B no longer walks the pieces. B makes a hammer (1 stick, 1 hand rock; a stand-in key until the make window gives things). The hammer in the hand, from its place on the bar, is build mode: the wheel walks the pieces, left mouse sets, right mouse takes down, hold F mends. A damaged piece gives back only what it still holds; mending takes the missing sticks. The hammer's weight and its missing picture are stand-ins. **Second part:** hold Q (or, since the director's 31 Dec play fix, tap the right mouse button with the hammer in the hand) shows the pieces in four columns (frame, walls, floors, camp); let go over a piece or click it. What the pack lacks for a piece is taken from sticks and stones lying within 5 m (`grid.near_m`), with a disc under each one it would take. Aimed at a piece, a line gives its health and what it still holds. While he aims at a piece to mend, F is the hammer's and the pack takes nothing; with something in the hands the wheel turns the held piece and walks no build piece. Columns (step 4): the hammer has a 1 m and a 2 m column, paid in logs lying near; the foot goes down to the earth, the top holds a floor. Hook part: with it on the hammer also offers every piece in `BuildExtras.All` (other files' bench, box, hearth), after its own, on the wheel and in the menu; with it off the list is never read.

### The foundation: stone blocks, and walls that reach down

- **Its name in the file:** `grid.foundation`
- **What it does:** step one of the foundation. The hammer's STONE SLAB becomes a STONE BLOCK of one square. The first block begins a build: it sets the grid's place, its turn and its level, and carries a mark (a dark plate with a notch). Every further block goes on a square of that build and fills it from the ground up to a whole level. There is NO range any more: squares are drawn two round every standing piece, however far from the first block, and all of them are drawn. Walls reach down: a wall or stair on the ground no longer asks for flat ground or a column, it stands on the build's level and its body goes down to the ground under the snow, 2 m at most; deeper it is refused with words. A block costs 2 stones and gives them back when taken up (right mouse); the first block goes last. The big slab is refused with words. Two builds never join: a first block is refused right beside another build. With it on, a slab of an older save loads as a first block. The numbers are in `numbers.csv`: `grid.block_stones`, `grid.block_margin`, `grid.reach_down_m`.
- **It needs:** `grid.frame,1`, and the hammer in the hand.
- **Saved:** yes, with the builds (ALT+F5, ALT+F9). A build of blocks keeps its rules if the switch is turned off later; a game older than this step reads it as a frame build without its blocks.
- **Default: OFF.** Off is the slab and the building of today.
- **To turn it on:** write `grid.foundation,1`
- **To turn it off again:** delete the row, or write `grid.foundation,0`
- **Not in this step:** whole-metre steps by choice, the pressed land with a blended edge, a fire lifted onto a block. Wood and machines do not stand on a block's top yet. The block is one stretched grey block.

### One pack and make window

- **Its name in the file:** `play.one_window`
- **What it does:** the one window he approved on 30 Dec, in place of the pack and the bench list. **E** opens it, **Esc** closes it (I before 31 Dec). EQUIPMENT on the left: the slots from `Tables/gear_slots.csv` round a plain figure (gear he wears today shows in its slot; right click wears a thing or takes it off, the old piece back to the pack). The PACK in the middle, 6 x 5 with a weight line: drag, right click splits, shift click to the bar and back, ctrl click or a drag out drops at his feet; every move goes through one rule that never loses or doubles a thing. MAKE on the right: HAND is always lit, BENCH only near a built bench; tabs, the recipe tiles from `Tables/recipes.csv` (lit: can make; dim: short; dashed: the bench is not near), have / need per part (counting what lies by the bench, then the pack), and a MAKING queue that waits while he is away from the bench and gives everything back on cancel. It brings **work and fight mode** (`play.two_modes`) with it: **Tab** switches; work = the bar of 10 as today, fight = 1 rifle, 2 second weapon, 3 pistol from its slot, 4 throw; a WORK / FIGHT sign by the bar. To see everything turn on `craft.slice` too (the crash bench, its loose metal, cloth and powder, and the make side's bench recipes) and `gear.head_lamp` (the head light row and its slot). Not there yet: the hammer and any building from the window; recipes whose game side is not built (they stay off the list); a storage box's things (REACH-BOX-1, not in the trunk); its own drawn look (it uses the game's pack style).
- **Default: OFF.** Off means the pack ten to a row and the bench list, exactly as today.
- **To turn it on:** write `play.one_window,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `play.one_window,0`

### The forest draft's recipes

- **Its name in the file:** `forest.rows`
- **What it does:** the recipe rows of the forest draft take the place of today's (FOREST-ROWS-1). A row of `Tables/recipes.csv` whose `when` cell is `forest.rows` is used only with it on, one with `!forest.rows` only with it off. Today that is one pair: the warm clothes from the coat and four cloth with no metal, in place of three cloth and two metal. Seen in the one window (`play.one_window`).
- **Default: OFF.** Off means every recipe as today.
- **To turn it on:** write `forest.rows,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `forest.rows,0`

### The processes (sawing place and plate)

- **Its name in the file:** `make.processes`
- **What it does:** the rows of `Tables/processes.csv` work (JOB 3b). At a sawing place he aims at it and holds F: hauled logs lying near it are sawn into planks beside it, by weight. At a burning fire with the hammer in hand he holds F: wreck metal from the pack becomes a plate in the pack. The time fills while F is held and waits when he lets go. A sawing place is set by the build mode (its row and placing are the builder's).
- **Default: OFF.** Off means no process anywhere: the object does not exist.
- **To turn it on:** write `make.processes,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `make.processes,0`

### One store for kept changes (shadow)

- **Its name in the file:** `kept.store`
- **What it does:** nothing he can see yet. The things he picks up are also written into the new store of kept changes, each under its own lasting id, and at every save the store is compared with today's list. A difference is said in the Console (`KEPT items: the store and today's list differ`). The game still goes by today's list alone. The save gets one more part at its end, the store's things; a save made with the switch off still loads.
- **Default: OFF.** Off is today: no store, no id is made, and the save is today's save byte for byte.
- **To turn it on:** write `kept.store,1`
- **To turn it off again:** delete the row, or write `kept.store,0`

### Eating

- **Its name in the file:** `item.eat`
- **What it does:** he can eat. Take a food from the bar into the hand, stand still and click the left mouse; three seconds later it is eaten. For a while stamina and health come back, but no warmth: these are cold meals. A bite or a fall breaks it off and the food is not lost. An eaten tin leaves an empty tin. The foods and what they give are `StreamingAssets/Tables/foods.csv`.
- **It needs:** in a world with a gun, `play.two_modes,1` as well: without it no bar place can be taken into the hand there.
- **Default: OFF.** Off is today: a tin can be carried and not eaten.
- **To turn it on:** write `item.eat,1`
- **To turn it off again:** delete the row, or write `item.eat,0`

### Item in the hand

- **Its name in the file:** `item.in_hand`
- **What it does:** the food, the empty tin and the tin of embers taken from the bar are seen in his left hand. When he eats, the hand goes to his mouth for as long as the eating takes. When he fills the tin, he bends and holds it toward the fire. It shows only: no time, food or warmth changes. What is seen is `StreamingAssets/Tables/hand_looks.csv`; the shapes are stand-ins.
- **It needs:** `item.eat,1` for eating and `item.embers_tin,1` for filling.
- **Default: OFF.** Off is today: an empty hand and no movement.
- **To turn it on:** write `item.in_hand,1`
- **To turn it off again:** delete the row, or write `item.in_hand,0`

### Tin of embers

- **Its name in the file:** `item.embers_tin`
- **What it does:** an empty food tin takes embers. The empty tin in the hand, aim at a fire that burns or glows, hold F. In the pack it warms him, less and less, until the embers are out; then it is an empty tin again. What can be carried hot is `StreamingAssets/Tables/hot_carry.csv`.
- **It needs:** the row `embers` in `Tables/materials.csv` (without it the tin can not be filled and the Console says so), an empty tin (`item.eat,1`), and in a world with a gun `play.two_modes,1`.
- **Set it before Play, not during it,** when the wind shelter switch is on too.
- **Default: OFF.** Off is today: nothing hot can be carried.
- **To turn it on:** write `item.embers_tin,1`
- **To turn it off again:** delete the row, or write `item.embers_tin,0`

### Berry bush

- **Its name in the file:** `item.berry_bush`
- **What it does:** a low bush whose tips stand out of the snow. F with the bush aimed takes all its berries; the bush stays, bare, until the berries are back. What a bush gives is `StreamingAssets/Tables/bushes.csv`. The look is a grey stand-in.
- **It needs:** the forest (`land.biomes_by_land,1`). Where bushes stand, how many and after how many game days the berries are back are the row `berry_bush` of `StreamingAssets/Tables/places.csv`; on a land without forest there is no bush. Eating the berries is `item.eat,1`.
- **Saved:** a picked bush is still bare after a load, and its days go on from when it was picked (played time).
- **Default: OFF.** Off is today: no bush anywhere.
- **To turn it on:** write `item.berry_bush,1`
- **To turn it off again:** delete the row, or write `item.berry_bush,0`

### Pickups go to the pack

- **Its name in the file:** `pack.pickups_to_pack`
- **What it does:** a thing that comes in by itself (picked up, looted, made, taken from a storage box) no longer lands on an empty bar place. It joins a stack of its kind wherever that stack lies, the bar too; else it takes a pack place. The bar changes only by his hand. With the pack full the thing is refused and stays where it was, though the bar has room. What he wakes with (the matches) still lies on the bar. A thing that takes the place of the one in his hand stays in his hand: a hot stone gone cold as he lays it, a filled embers tin, the stick he held when he empties his hand.
- **It needs:** nothing. A made hammer or axe now lands in the pack: he drags it to the bar before he can use it. The hammer's words then say it lies in the pack.
- **Saved:** nothing of its own.
- **Default: OFF.** Off is today: the bar fills first.
- **To turn it on:** write `pack.pickups_to_pack,1`
- **To turn it off again:** delete the row, or write `pack.pickups_to_pack,0`

### One way to put a thing down

- **Its name in the file:** `haul.one_putdown`
- **What it does:** one put-down path for every thing marked `hauled` = 1 in `StreamingAssets/Tables/things.csv`. Today that is the stone; wood moves onto it after 2 January, and planks and ore follow by a row. With such a thing in the hand, a pale blue ghost of its own shape (the colour of the wood's set-down ghost) shows where it will lie, within the same reach. Q lays it exactly there, turned the way he faces, never at a random turn, and it then sits into its snow dent. Against another thing it rests against it. Out of reach there is no ghost, and Q says "too far".
- **It needs:** nothing.
- **Saved:** nothing of its own. The laid stone is kept as before.
- **Default: OFF.** Off is today: Q lays a stone at the crosshair with a random turn and no ghost.
- **To turn it on:** write `haul.one_putdown,1`
- **To turn it off again:** delete the row, or write `haul.one_putdown,0`

### Hot stone in the pack

- **Its name in the file:** `item.hot_stone`
- **What it does:** a hand rock that lies hot at a fire (over 100 C) is taken hot with F. It warms him from the pack, weaker than the tin of embers but longer, and is an ordinary hand rock again once it is cold. The hottest it is carried at is `start_c` of its row in `StreamingAssets/Tables/hot_carry.csv` (400 C, stand-in). Only the best hot thing in the pack warms him; more of them add nothing. Q sets it down as hot as it is, and F takes it up again.
- **It needs:** `fire.rocks,1` and `fire.hot_stones,1`.
- **Not saved yet:** how hot it is.
- **Set it before Play, not during it,** when the wind shelter switch is on too.
- **Default: OFF.** Off is today: a warm rock is taken as a cold one.
- **To turn it on:** write `item.hot_stone,1`
- **To turn it off again:** delete the row, or write `item.hot_stone,0`

### Stone hearth

- **Its name in the file:** `item.hearth`
- **What it does:** a ring of heavy stones built round a fire. Its cost is the row `hearth` in `StreamingAssets/Tables/pieces.csv`: 40 kg of rock, from the pack first, then from what lies near and on the sledge. It takes the fire's heat and gives it back longer than a ring of cobbles. The loose ring is as before.
- **It needs:** `fire.rocks,1` and `fire.hot_stones,1`, and `grid.frame,1` with the hammer in the hand (the hammer offers it after its own pieces).
- **Default: OFF.** Off is today.
- **To turn it on:** write `item.hearth,1`
- **To turn it off again:** delete the row, or write `item.hearth,0`

### Heater: three places, more degrees, minutes not hours

- **Its name in the file:** `gear.heater_2`
- **What it does:** the heater holds three hot things, of any kind. He feels the best one; the others make it last longer, never past double. The warmth stays full until the last one is out, then ends at once; he is told a minute before it and as it ends. The clock shows the time left: full is three tins of embers. The degrees and the minutes are columns of `StreamingAssets/Tables/hot_carry.csv`: `heater_c` and `pack_c` (whole degrees), `heater_min` and `pack_min`, `full_c` (full hot, about 4 minutes in the flames for a stone) and `spent_c`. With this switch on, `heater.share` and `item.hot_pack_share` are not read.
- **The last minute:** the lights on the heater and the strip under its sign on the HUD both turn red.
- **The timer:** with the crosshair on a rock by a fire he reads how long until it has full heat, in minutes and seconds; or that it is too far off, that the fire dies first, that it is cooling, or what a full one gives.
- **Taking a stone from a fire:** with the crosshair on it `F` takes the stone, also when burning wood lies nearer; so does it when the wood cannot be taken anyway.
- **The key:** choose a hot thing in the bar and press `J`: it goes in, and he is told how many are in and how long they last. Full: it changes places with the one that has the least time left, if it has more itself; else he is told the heater is full. With none chosen, the one with the least left comes out. The HUD keeps one sign, for the time left of all of them. The heater sits on the small of his back, with a ring of 12 lights that shows the same time: it runs down to dark and is red in the last minute.
- **It needs:** `gear.heater,1`, and something hot: `item.embers_tin,1` or `item.hot_stone,1`. The pack part works without the heater.
- **Numbers to tune:** `heater.slots` (3), `item.hot_more_gain` (0.5), `item.hot_hold_share` (1 = no fade; 0.5 = full for the first half, then a degree less at a time), `item.hot_warn_s` (60), `item.hot_too_far_s` (600: a place where a cold stone needs longer than this is "too far from the fire"), `item.hot_worth_share` (0.25: a stone with less of its time than this is said to be not worth taking).
- **Set it before Play, not during it.**
- **Default: OFF.** Off is one place in the heater and the degrees and minutes of before.
- **To turn it on:** write `gear.heater_2,1`
- **To turn it off again:** delete the row, or write `gear.heater_2,0`

### Made and laid things in the store (shadow)

- **Its name in the file:** `kept.made`
- **What it does:** nothing he can see yet. It works only with `kept.store` on. Each piece of wood, and each thing the game lays by hand, also gets its own lasting id and a line in the store of kept changes, with who made it. A piece that burns away or is split ends its line, and the halves get new ids. A piece that chars or is carried keeps its id. At every save the wood that lies is compared with its lines; a lost line is said in the Console (`KEPT wood: a piece's row was lost`). The game still goes by today's wood alone.
- **Default: OFF.** Off is today: no id for a made thing, nothing hangs on the fire, and the save is as with `kept.store` alone.
- **To turn it on:** write `kept.store,1` and `kept.made,1`
- **To turn it off again:** delete the row, or write `kept.made,0`

### What he carries is saved

- **Its name in the file:** `save.carried`
- **What it does:** ALT+F5 also saves what he carries and wears, and ALT+F9 brings it back, also after the game was closed: the pack, the bar with its places, what is worn and held. Without it a save holds the world and where he stands, and the pack is empty after the game was closed. A death is still a fresh start: nothing is carried over it. The save gets one more part at its end, in two halves: the world's own (storage boxes with their content, stone hearths, thaw sites, the frozen dead he searched) and the player's own. Wood in his arms is laid at his feet by a load. With a save on this PC the game also asks at its start: "continue the last save" (C or Enter) or "new world" (N), on a plain stand-in screen; time stands and the mouse is free until he answers; with no save it does not ask.
- **Default: OFF.** Off is today: the save file is today's file byte for byte.
- **To turn it on:** write `save.carried,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `save.carried,0`

### The Shepherd's fight (a test room)

- **Its name in the file:** `shepherd.room`
- **What it does:** opens the test room with one Crane Shepherd and its rollers. It works only in the room's own scene or its own game (`Survival_ShepherdRoom`), never in the crash world. The body, keys, rifle, pack and snow are the game's own. No crash site, no Watcher, no raid, always noon, no cold. The key ` left of 1 opens the sliders; Alt+R starts the fight again. Inside 7 m the Shepherd stops hammering and swings its staff three times (roll with Left Ctrl and a direction); shot hard from out of sight it comes to look; two rollers come up at each blow.
- **Default: OFF.**
- **To turn it on:** write `shepherd.room,1` (read as Play starts). The room's own game folder has it on already
- **To turn it off again:** delete the row, or write `shepherd.room,0`

### The Shepherd's patrol (rules only so far)

- **Its name in the file:** `patrol.make`
- **What it does:** nothing yet, on or off. The rules are in (`_Survival/Shepherd`): enemy health and parts, the Shepherd that wanders slowly, fights only when one of its eyes sees a player (walls block it) plants its staff with one heavy swing and then hammers, and at each blow two rollers come up out of plain snow near it (the snow swells first), the pile whose height comes from the number, and the guard wall. The patrol and the swarm do not read them yet; that comes after joint-17.
- **Default: OFF.**
- **To turn it on:** write `patrol.make,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `patrol.make,0`

### The roller in the real world (step 1)

- **Its name in the file:** `roller.on`
- **What it does:** the machines of a night visit and of a raid are rollers: home's roller (`_Survival/Shepherd`) in place of the small machines. A night visit brings four (`patrol.rollers`; the small ones keep `patrol.machines`). A raid brings half as many rollers as it would small machines, wave by wave, and at most half as many alive at once (`raid.roller_part` 0.5, rounded up). They search, see, hear and leave as the small ones do, and go the same ways round wrecks, water and walls, in by the openings too. Near him one winds up, leaps at the place he stood in and lies a moment. A leap needs a clear line: steel, stone and wood protect. His roll (Left Ctrl and a direction) has its safe window against the leap and against a charger. A raider goes for walls and for him, never for the fire; at most two (`roller.gnaw_most`) eat one piece, each 6 health a second (`roller.gnaw_s`). Health, harm, speed and leap are the `roller.` rows.
- **Not in yet:** climbing steel, piles, coming up out of the snow, the guard wall, the rule for a walled fire. The body has 112 health and the core 56 of its own (`enemies.csv`): two pools, a hit counts in one only; either at zero kills it. What a roller with an unbroken core drops is not decided; the place for it is there. Nothing of a visit is saved, as today.
- **Default: OFF.** Off is today: the small machines, three in a visit.
- **To turn it on:** write `roller.on,1` (read as Play starts)
- **To turn it off again:** delete the row, or write `roller.on,0`

### Nothing is worn by itself

- **Its name in the file:** `gear.worn_by_hand`
- **What it does:** coat, warm clothes, head light, snowshoes, heater and rifle go into the pack when he finds or makes them. He wears each one by a right click or a shift click on it in the pack window (`play.one_window`), or by dragging it onto its place; the same click takes it off. The bench takes a coat out of the pack, never off his back. What he wears falls with the rest when he dies. Worn things weigh nothing (`gear.worn_weighs`, 1 = they weigh as in the pack).
- **Not in yet:** what lies on the ground is not kept by a save (as today); a rifle dropped there lies at the hull again after a load.
- **Default: OFF.** Off is today: each thing is worn as it was before.
- **To turn it on:** write `gear.worn_by_hand,1`, with `play.one_window` on. Its check passed in Unity on 1 Jan, on and off.
- **To turn it off again:** delete the row, or write `gear.worn_by_hand,0`

## The look switches of joint-17 (survival/joint17-look-1, Coder 7)

Written by the office from `reports/lead/joint17/LOOK-HAND-IN.md` and, for the 18 rows that page does not name, home's own texts (Coder 7, 1 Jan) (the Lead, 1 Jan; Coder 7 could not push). Every one is OFF by default: off, nothing of the `Look` folder is loaded and the game draws as today (proven pixel for pixel, see the hand-in). While one is on, the ground and bark are drawn with the look's own copies of their shaders (about +0.3 ms, fixed). The air rows (`look.forest_air*`) need the depth texture: keep them off on the mobile render asset. Only the rows marked accepted were accepted by the director; every other row stays OFF.

### look.forest_airmist

- **Its name in the file:** `look.forest_airmist`
- **What it does:** ground mist by depth and height over everything, drifting in patches.
- **Accepted:** no; stays OFF (a bench proposal).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.forest_airmist,1`
- **To turn it off again:** delete the row, or write `look.forest_airmist,0`

### look.forest_airglow

- **Its name in the file:** `look.forest_airglow`
- **What it does:** a fire lights the fog around it.
- **Accepted:** accepted (night set).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.forest_airglow,1`
- **To turn it off again:** delete the row, or write `look.forest_airglow,0`

### look.forest_airshafts

- **Its name in the file:** `look.forest_airshafts`
- **What it does:** trunks cut dark rays out of the fire's glow (turns the glow on).
- **Accepted:** accepted (night set); it turns `look.forest_airglow` on with it.
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.forest_airshafts,1`
- **To turn it off again:** delete the row, or write `look.forest_airshafts,0`

### look.forest_airsnow

- **Its name in the file:** `look.forest_airsnow`
- **What it does:** falling snow at three depths that takes the fire's light.
- **Accepted:** no; stays OFF (a bench proposal).
- **Mind:** left out of the night set: not proven in motion.
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.forest_airsnow,1`
- **To turn it off again:** delete the row, or write `look.forest_airsnow,0`

### look.forest_airsky

- **Its name in the file:** `look.forest_airsky`
- **What it does:** overcast sky: light low haze, a tone greyer overhead.
- **Accepted:** no; stays OFF (a bench proposal).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.forest_airsky,1`
- **To turn it off again:** delete the row, or write `look.forest_airsky,0`

### look.forest_snowcap

- **Its name in the file:** `look.forest_snowcap`
- **What it does:** snow on branch tops, on the windward side of trunks, up the foot.
- **Accepted:** no; stays OFF (a bench proposal).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.forest_snowcap,1`
- **To turn it off again:** delete the row, or write `look.forest_snowcap,0`

### look.forest_hoar

- **Its name in the file:** `look.forest_hoar`
- **What it does:** hoar frost on thin parts and outlines.
- **Accepted:** no; stays OFF (a bench proposal).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.forest_hoar,1`
- **To turn it off again:** delete the row, or write `look.forest_hoar,0`

### look.forest_wood

- **Its name in the file:** `look.forest_wood`
- **What it does:** wet near-black to dry silver-grey wood, never pure black.
- **Accepted:** no; stays OFF (a bench proposal).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.forest_wood,1`
- **To turn it off again:** delete the row, or write `look.forest_wood,0`

### look.forest_sway

- **Its name in the file:** `look.forest_sway`
- **What it does:** poles swing a little in the wind, thin parts tremble.
- **Accepted:** no; stays OFF (a bench proposal).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.forest_sway,1`
- **To turn it off again:** delete the row, or write `look.forest_sway,0`

### look.forest_lowfog

- **Its name in the file:** `look.forest_lowfog`
- **What it does:** the fog thins with height (forest bark and ground only).
- **Accepted:** no; stays OFF (a bench proposal).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.forest_lowfog,1`
- **To turn it off again:** delete the row, or write `look.forest_lowfog,0`

### look.forest_tonesteps

- **Its name in the file:** `look.forest_tonesteps`
- **What it does:** the poles step back in four grey tones.
- **Accepted:** no; stays OFF (a bench proposal).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.forest_tonesteps,1`
- **To turn it off again:** delete the row, or write `look.forest_tonesteps,0`

### look.forest_veil

- **Its name in the file:** `look.forest_veil`
- **What it does:** a knee-high veil of blown snow drifting with the wind.
- **Accepted:** no; stays OFF (a bench proposal).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.forest_veil,1`
- **To turn it off again:** delete the row, or write `look.forest_veil,0`

### look.forest_sparkle

- **Its name in the file:** `look.forest_sparkle`
- **What it does:** crystal glints on near snow.
- **Accepted:** no; stays OFF (a bench proposal).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.forest_sparkle,1`
- **To turn it off again:** delete the row, or write `look.forest_sparkle,0`

### look.forest_shade

- **Its name in the file:** `look.forest_shade`
- **What it does:** blue-grey shade on snow.
- **Accepted:** no; stays OFF (a bench proposal).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.forest_shade,1`
- **To turn it off again:** delete the row, or write `look.forest_shade,0`

### look.forest_ridges

- **Its name in the file:** `look.forest_ridges`
- **What it does:** wind ridges on open snow.
- **Accepted:** no; stays OFF (a bench proposal).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.forest_ridges,1`
- **To turn it off again:** delete the row, or write `look.forest_ridges,0`

### look.forest_fireshadow

- **Its name in the file:** `look.forest_fireshadow`
- **What it does:** the fire's shadows lie on the snow.
- **Accepted:** accepted (night set).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.forest_fireshadow,1`
- **To turn it off again:** delete the row, or write `look.forest_fireshadow,0`

### look.forest_skylight

- **Its name in the file:** `look.forest_skylight`
- **What it does:** overcast light from above: tops lighter, undersides darker.
- **Accepted:** no; stays OFF (a bench proposal).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.forest_skylight,1`
- **To turn it off again:** delete the row, or write `look.forest_skylight,0`

### look.forest_grade

- **Its name in the file:** `look.forest_grade`
- **What it does:** cool shadows, a touch of warmth in the lights, lifted blacks.
- **Accepted:** no; stays OFF (a bench proposal).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.forest_grade,1`
- **To turn it off again:** delete the row, or write `look.forest_grade,0`

### look.sun_path

- **Its name in the file:** `look.sun_path`
- **What it does:** one sun path true to a far-north winter, every day and weather (noon sun 12 degrees up, rises south-east, sets south-west).
- **Accepted:** no; stays OFF (a bench proposal).
- **Default: OFF.** Off is today's sun.
- **To turn it on:** write `look.sun_path,1`
- **To turn it off again:** delete the row, or write `look.sun_path,0`

### look.twilight

- **Its name in the file:** `look.twilight`
- **What it does:** a blue hour at each end of the day, look only (the clock is not touched).
- **Accepted:** no; stays OFF (a bench proposal).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.twilight,1`
- **To turn it off again:** delete the row, or write `look.twilight,0`

### look.moon_path

- **Its name in the file:** `look.moon_path`
- **What it does:** the night's light comes from a moon on its own path.
- **Accepted:** no; stays OFF (a bench proposal).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.moon_path,1`
- **To turn it off again:** delete the row, or write `look.moon_path,0`

### look.day_overcast

- **Its name in the file:** `look.day_overcast`
- **What it does:** bright overcast: a pale patch where the sun stands, soft long shadows.
- **Accepted:** no; stays OFF (a bench proposal).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.day_overcast,1`
- **To turn it off again:** delete the row, or write `look.day_overcast,0`

### look.day_haze

- **Its name in the file:** `look.day_haze`
- **What it does:** the hazy sun: the foggy day with a low sun seen in the fog, shafts from the trunks, soft blue shadows.
- **Accepted:** accepted (hazy sun day; rays on, soft edge halved).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.day_haze,1`
- **To turn it off again:** delete the row, or write `look.day_haze,0`

### look.day_colour

- **Its name in the file:** `look.day_colour`
- **What it does:** the wash toned down: air and shade a touch blue, sunlight a touch warm, more saturation.
- **Accepted:** accepted (colour step 2).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.day_colour,1`
- **To turn it off again:** delete the row, or write `look.day_colour,0`

### look.snow_form

- **Its name in the file:** `look.snow_form`
- **What it does:** flat light: hollows a tone darker, crests a touch lighter.
- **Accepted:** accepted (snow look pass 3d).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.snow_form,1`
- **To turn it off again:** delete the row, or write `look.snow_form,0`

### look.snow_blue

- **Its name in the file:** `look.snow_blue`
- **What it does:** every shade on snow is blue-grey, never neutral grey.
- **Accepted:** accepted (snow look pass 3d).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.snow_blue,1`
- **To turn it off again:** delete the row, or write `look.snow_blue,0`

### look.snow_kinds

- **Its name in the file:** `look.snow_kinds`
- **What it does:** powder, wind crust with ridges and sheen, packed trail.
- **Accepted:** accepted (snow look pass 3d).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.snow_kinds,1`
- **To turn it off again:** delete the row, or write `look.snow_kinds,0`

### look.snow_contact

- **Its name in the file:** `look.snow_contact`
- **What it does:** a soft dark line where things meet the snow.
- **Accepted:** accepted (snow look pass 3d).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.snow_contact,1`
- **To turn it off again:** delete the row, or write `look.snow_contact,0`

### look.snow_tracks

- **Its name in the file:** `look.snow_tracks`
- **What it does:** a dent is blue inside by its depth, crumbs at its lip.
- **Accepted:** accepted (snow look pass 3d).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.snow_tracks,1`
- **To turn it off again:** delete the row, or write `look.snow_tracks,0`

### look.snow_sparkle

- **Its name in the file:** `look.snow_sparkle`
- **What it does:** crystal glints by fire and lamp, almost none by day.
- **Accepted:** accepted (snow look pass 3d).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.snow_sparkle,1`
- **To turn it off again:** delete the row, or write `look.snow_sparkle,0`

### look.snow_blown

- **Its name in the file:** `look.snow_blown`
- **What it does:** a thin layer of snow streaming over the surface in wind.
- **Accepted:** no; stays OFF (a bench proposal).
- **Mind:** NOT for the game in joint-17: it brings the whole wind system (ground wind, streamers, far plumes, blockers), which is not game-ready (agreed with the Lead, 1 Jan). Keep it OFF.
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.snow_blown,1`
- **To turn it off again:** delete the row, or write `look.snow_blown,0`

### look.snow_fire

- **Its name in the file:** `look.snow_fire`
- **What it does:** the fire's light wraps into the snow; a glazed ring by the fire.
- **Accepted:** accepted (snow look pass 3d).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.snow_fire,1`
- **To turn it off again:** delete the row, or write `look.snow_fire,0`

### look.snow_relief

- **Its name in the file:** `look.snow_relief`
- **What it does:** wind-carved lumps and ridges 0.3 to 2 m, fine bump on top, scoured and soft patches.
- **Accepted:** accepted (snow look pass 3d).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.snow_relief,1`
- **To turn it off again:** delete the row, or write `look.snow_relief,0`

### look.snow_drifts

- **Its name in the file:** `look.snow_drifts`
- **What it does:** long low swells the wind lays across its path (drawn only).
- **Accepted:** accepted (snow look pass 3d).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.snow_drifts,1`
- **To turn it off again:** delete the row, or write `look.snow_drifts,0`

### look.snow_wells

- **Its name in the file:** `look.snow_wells`
- **What it does:** a hollow round each trunk foot and a tail of snow behind it (drawn only).
- **Accepted:** accepted (snow look pass 3d).
- **Default: OFF.** Off is today.
- **To turn it on:** write `look.snow_wells,1`
- **To turn it off again:** delete the row, or write `look.snow_wells,0`
