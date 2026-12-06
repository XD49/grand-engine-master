# Frostpunk — heat and generator mechanics sheet

Researched 2026-12-06. Scope: Frostpunk (2018), main scenario "A New Home" unless noted; short Frostpunk 2 section at the end.
Purpose: how a central machine can matter to the whole game **without producing anything the player collects**.

How to read the confidence marks:
- **[wiki]** = taken from the Frostpunk Fandom wiki text (fetched directly; community-maintained, numbers match each other when cross-checked).
- **[guide]** / **[review]** / **[forum]** = single guide, press review, or player forum post.
- **[not verified]** = I could not find a solid source; see section 7.

The one-line summary for a designer: **the Generator produces no goods. It sells one thing — "heat levels" — in a radius, at a coal price the player sets with two dials (power and range). The outside temperature is a scripted, forecast enemy that subtracts heat levels. Everything else (sickness, deaths, hope, which buildings may run) hangs off that one sum.**

---

## 1. The Generator

### What it is
- The city's starting building, in the centre of a crater. All streets radiate from it; buildings are placed in **rings** around it. [wiki] [review — IGN]
- It makes **heat** (in a circular zone around itself) and **power** (buildings need a road connection back to it to function; roads carry the steam pipes). [wiki]
- It consumes **coal only**. Nothing comes out of it as an item.
- If it is destroyed, the game is lost. [wiki]

### Two dials: power level and range level
Both are unlocked by research and then are free switches the player can turn up or down at any time.

**Power (steam) level 1-4** — each level adds +1 heat level to every heat zone in the city (generator zone AND all steam hubs), and multiplies coal use. [wiki]

| Steam level | Heat bonus in all heat zones | Coal/hour at range 1 | Coal/day at range 1 |
|---|---|---|---|
| Off | +0 | 0 | 0 |
| 1 | +1 | 6 | 144 |
| 2 | +2 | 12 | 288 |
| 3 | +3 | 18 | 432 |
| 4 | +4 | 24 | 576 |

**Range level 1-4** — each level widens the heat circle by about 2 grid units (roughly one more ring of houses), and also multiplies coal use. Range 1 fits about one ring of housing; range 4 fits about four. [wiki — range tech pages]

Coal per hour = 6 × power level × range level (before efficiency research): [wiki]

| Range \ Power | 1 | 2 | 3 | 4 |
|---|---|---|---|---|
| 1 | 6 | 12 | 18 | 24 |
| 2 | 12 | 24 | 36 | 48 |
| 3 | 18 | 36 | 54 | 72 |
| 4 | 24 | 48 | 72 | 96 |

So the maximum setting burns 96 coal/hour = 2,304 coal/day — 16 times the starting cost.
(The wiki's daily table lists 1,440 for power 3 × range 3; 54 × 24 = 1,296, so that cell looks like a wiki typo.)

- **Efficiency research:** Generator Efficiency Upgrade = −10% coal (two such techs, −10% each per the community tips page). [wiki]
- **Warm-up delay:** raising the power level takes **45 minutes of game time per level** to take effect. Overdrive heat is **instant**. [wiki]
- **Research costs are small** (e.g. Power Upgrade I: 20 wood, 10 steel, 8 h; Range Upgrade I: 20 wood, 10 steel, 10 h). The real price of a higher setting is the coal bill forever after. [wiki]

### Heat zones (the rings)
- The generator has **one flat circular zone**; everything inside gets the same bonus (= the power level). There is no falloff by distance inside the zone — you are either in or out. [wiki]
- A building only needs to be partly inside a zone to be heated. [wiki — how-to-play guide]
- Zones **do not stack**: overlapping a steam hub with the generator zone or another hub is wasted coal. [wiki]
- The heat overlay colours every building by its resulting temperature band (see section 2).

### Overdrive
- A toggle on the generator. While on: **+1 heat level in all heat zones**, or **+2** after the "Overdrive Couplings" research (30 wood, 20 steel). [wiki]
- It costs **no extra coal**. Its only cost is the **stress meter**. [wiki]
- **Stress rises 4% per hour** while overdrive is on; **falls 2% per hour** when overdrive is off (also when the generator is shut down). [wiki]
  - From 0%: about **24-25 hours** of continuous overdrive before 100%.
  - Cooling back from 99% to 0%: about **48.5 hours**.
  - So the natural rhythm is roughly 1 hour on : 2 hours off, or "overdrive every night, recover every day".
- **"Generator Safety Bypass"** research (120 wood, 80 steel, late tier): stress rises 25% slower and falls 25% faster → about **33 hours** of overdrive, about **39.5 hours** to cool down. [wiki]
- **Warnings:** an event fires when stress becomes "dangerous", and a "Turn off the Overdrive! Now!" event at **95%**. [wiki]
- **At 100% (first time):** the game does not end immediately. The player must choose: let it explode (game over), **send a child into the machine** (child probably dies; discontent up greatly, hope down greatly), or **spend 1 Steam Core** (discontent up). Either fix drops stress to roughly 65-75% (wiki pages disagree on the exact figure). [wiki]
- **At 100% (second time):** it explodes with no rescue and no 95% warning. Game over. [wiki]
- Community reading of it: overdrive is "a free renewable resource" — while it is off, the meter is recharging, so not using it is waste; but you must keep enough of the meter in reserve for the next cold snap. [wiki — Advanced Tips]

### Turning it on / off
- It starts **off**. First quest: stockpile 200 coal, then switch it on. [wiki]
- The player can switch it off at any time to save coal (expert players leave it off until the first big drop to −40°C, or drop the power level by day and raise it at night). [wiki — strategy pages]
- If it is off at night, an event fires ("The heating is off — people are afraid they'll freeze in their sleep"); homeless people can freeze to death; "The Generator is not working" adds discontent and lowers hope. [wiki]
- If coal runs out, it stops by itself — same effects, plus everything that needs heat to operate stops.

Sources:
- https://frostpunk.fandom.com/wiki/Generator
- https://frostpunk.fandom.com/wiki/The_Generator_(Arc)
- https://frostpunk.fandom.com/wiki/Overdrive_Couplings_(Technology)
- https://frostpunk.fandom.com/wiki/Generator_Safety_Bypass_(Technology)
- https://frostpunk.fandom.com/wiki/Generator_Range_Upgrade_I_(Technology) (also II, III)
- https://frostpunk.fandom.com/wiki/Generator_Power_Upgrade_I_(Technology)
- https://frostpunk.fandom.com/wiki/Generator_Efficiency_Upgrade_(Technology)
- https://frostpunk.fandom.com/wiki/Advanced_Tips
- https://www.ign.com/articles/2018/04/23/frostpunk-review (rings around the generator)

---

## 2. Temperature system

### The core sum
Every building has a **heat level** that is a simple sum: [wiki]

`building heat level = weather + insulation + heat zone (generator or steam hub) + heater + overdrive`

- **Weather:** the scenario starts at −20°C = 0. **Every further 10°C drop is −1 heat level.**
- **Insulation:** fixed by building type and research (below).
- **Heat zone:** + generator power level (1-4) if inside the generator zone or a steam hub zone.
- **Heater:** +1 to +3 per workplace (below).
- **Overdrive:** +1 or +2 for everything in a heat zone.

Wiki example: a tent (+1) at −40°C (−2) inside a level-1 heat zone (+1) = 0 = "Chilly".

### The six bands and what they do to people

| Band | Sum | Shown as | Effect on health | Chance of falling ill (normal difficulty, per wiki) |
|---|---|---|---|---|
| Comfortable | +2 or more | 0°C and above | Cannot become ill | 0% |
| Livable | +1 | −1 to −10°C | Very low risk | ~3% |
| Chilly | 0 | −11 to −20°C | Low risk | ~15% |
| Cold | −1 | −21 to −30°C | Moderate risk | unknown |
| Very Cold | −2 | −31 to −40°C | High risk of illness, low risk of grave illness | unknown / ~25% |
| Freezing | −3 or less | −41°C and lower | Very high risk of illness, risk of frostbite → amputation | unknown |

[wiki — Heat page; the percentages are community-measured and partly blank on the wiki]

- People carry their own body temperature. It drifts toward the band of the place they are in (home at night, workplace by day). One band of difference takes about 12 hours to close; bigger gaps close faster (6 h, 4 h, 3 h, 2 h). So **a cold workplace and a warm home average out** — sickness comes from the total of the day. [wiki] [guide — Gamepressure]
- **Sick** people leave work and need a medical bed; untreated they become **gravely ill**, then die. Time per stage: 4 days easy / 3 normal / 2 hard / 1 extreme. Sick workers are not replaced automatically, so the workplace loses efficiency. [wiki — Sickness]
- Cold also adds **discontent**: "Cold at home", "Cold at work", "Freezing at home" are standing discontent sources. [wiki — Discontent]
- **Homeless** people (no shelter) take the weather with no insulation and can freeze to death at night. [wiki]

### What cold does to workplaces
- **Most production workplaces keep running at any temperature.** Cold does not lower their output directly — it makes the workers sick, and the absent workers lower the output. [guide — Gamepressure: temperature "isn't important for most of the buildings"]
- **Some buildings have a hard heat requirement and stop when too cold.** The community rule is that food and medical facilities (cookhouse, medical post / infirmary, hothouse) need at least **Chilly** to operate; hunters are the exception. [wiki — Advanced Tips] A walkthrough confirms cookhouses and medical posts stop after a temperature drop unless a steam hub or heater covers them. [guide — ludo.guide] The exact threshold per building is **[not verified]**.
- **Automatons** ignore temperature completely.
- So heat acts on the factory in two ways: a **soft tax** (sick workers) everywhere, and a **hard gate** on the few buildings that keep people alive.

### Insulation
Built into each building type; raised by research. [wiki — building pages]

| Building | Base insulation | Upgrades |
|---|---|---|
| Tent (10 people) | +1 | replace with Bunkhouse / House |
| Bunkhouse | +2 | |
| House | +3 | House Insulation research: +1 |
| Medical Post | +1 | Healthcare Insulation I, II: +1 each |
| Cookhouse | +1 | Cookhouse Insulation: +1 |
| Gathering Post | +1 | Insulation I, II: +1 each |
| Coal Mine | +1 | |
| Hothouse | +1 | Insulation I, II: +1 each |
| Workshop | +2 | |

Insulation is a one-time material cost with **no running coal cost** — the long-term answer to cold. Heat zones and heaters are the running-cost answer.

### Heaters (per-workplace)
- Research "Heaters", then most non-residential buildings get a toggle. [wiki]
- **+1 heat level for 1 coal/hour** (24/day) per building. Two more upgrade tiers: +2 for 2 coal/h, +3 for 3 coal/h.
- **Stacks** with heat zones (unlike zones with each other).
- Must be switched on and off by hand, building by building.

### Steam hubs ("extra heat away from the generator")
- Research "Steam Hub", then build on any street tile. **Cost: 20 steel. Size 1×1. No Steam Core needed.** [wiki]
- Creates its own small circular heat zone. It delivers the **same bonus as the generator's current power level** (+1 to +4), and gets the overdrive bonus too. It only works while the generator is running.
- **Coal: half of the generator's rate** — 3 / 6 / 9 / 12 coal per hour at generator power 1 / 2 / 3 / 4.
- **Timer:** each hub can be set to run 8:00-18:00 (work hours), 6:00-20:00 (extended), or 24 h. A hub over a work district set to work hours costs 30 coal/day at power 1 instead of 72.
- **Range upgrade:** +50% radius (= 225% of the area) for double the coal. **Efficiency upgrade:** −33% coal.
- Also a refuelling dock for automatons.
- Community verdict: steam hubs beat generator range — cheaper per heated building, placeable exactly where needed, can be timed, and scale without limit; many expert guides skip generator range research entirely. [wiki — A New Home tips, Advanced Tips]
- Design note: because hubs copy the generator's power level, **turning the central generator up raises the coal bill of every hub in the city at once.** The centre sets the price for the whole network.

Sources:
- https://frostpunk.fandom.com/wiki/Heat
- https://frostpunk.fandom.com/wiki/Sickness
- https://frostpunk.fandom.com/wiki/Discontent
- https://frostpunk.fandom.com/wiki/Heaters
- https://frostpunk.fandom.com/wiki/Steam_Hub
- https://frostpunk.fandom.com/wiki/Steam_Hub_Range_Upgrade_II_(Technology)
- https://frostpunk.fandom.com/wiki/Tent , /Bunkhouse , /House , /Medical_Post , /Cookhouse , /Hothouse , /Workshop , /Gathering_Post
- https://frostpunk.fandom.com/wiki/Advanced_Tips
- https://frostpunk.fandom.com/wiki/A_New_Home
- https://www.gamepressure.com/frostpunk/heat/z8a12d
- https://www.gamepressure.com/frostpunk/how-much-does-the-temperature-impact-the-citizens/z7a1ad
- https://www.ludo.guide/guide/frostpunk/walkthrough/a-new-home

---

## 3. Temperature drops and the storm

### How the cold moves over a scenario
- The outside temperature follows a **scripted schedule per scenario** — steps of 10°C (= 1 heat level) down and sometimes back up. It is not random weather. [wiki — Endless mode patterns] [forum — GOG]
- **It is announced ahead.** A forecast strip at the top of the screen shows the coming days; each coming change is shown as a countdown with its size (a player quotes "a three-level drop in about a day and six hours, then a two-level rise a couple of days later"). A fan wiki says the strip covers the next five days. [forum — GOG] [wiki — RU tutorial, via search result]
- A New Home starts at **−20°C**. The first serious drop is to **−40°C** in the first week; strategy guides treat "be ready for −40" (steam hubs researched, coal banked) as the first test. [wiki — Survivor Strategies] The exact day-by-day schedule for A New Home is **[not verified]**.
- Example schedules that ARE documented (Endless mode, first two weeks): "−20°C; day 4: −40; day 6: −30; day 8: −40; day 10: −50; day 12: −40". So the pattern is **saw-tooth with a falling floor**: drop, partial relief, deeper drop. [wiki — Endless mode]
- The event text when a drop makes the heat zone too cold tells the player to use overdrive: this is how overdrive is taught. [wiki — The Generator arc]

### The Great Storm (finale of A New Home)
**How it is announced — in layers, over many days:** [wiki — A New Home, Refugees arc, Fear of the Storm arc, Great Storm]
1. Scouts find a weather station with notes saying the cold "is going to get much worse".
2. After the mid-game crisis, **three waves of refugees** arrive (e.g. 70 people, 30 of them ill), each saying a huge storm is coming from the south. The player decides how many to take in — more mouths right before the test.
3. A quest ("What looms ahead") asks for a research on the Beacon; after that **the storm front is visible on the world map as a grey wall moving toward the city**, swallowing scouting sites one by one (each turns into a snowflake icon). The hope meter takes a "Storm is coming" penalty.
4. The game then gives **four explicit preparation quests**:
   - **Food:** stockpile a week of food per citizen.
   - **Cold:** research Overdrive Couplings and Generator Power Upgrade III.
   - **Outposts:** recall all scouts and outpost teams (anything outside when the storm reaches it dies instantly).
   - **Survivors:** rescue three groups still out in the frostland.
5. Then "Final days — wait for the storm", with panic events each day (food theft, drunks, workers praying instead of working, a mob demanding wood).
- Timing: the storm timer starts when the player discovers Winterhome (day 15 at the latest). The latest the storm can hit is **day 43**; rushing the story brings it earlier. [wiki]

**What it does when it hits:** [wiki]
- **Lasts 7 days.**
- Temperature falls step by step, lower every day or so, with a final extreme plunge in the last ~2 days (an in-game event warns of this: "the temperature just before the end will drop drastically"). Lowest point: **−150°C** per the wiki trivia and forum posts (another guide says −120°C). A player reports −100°C around day 45 and still falling. [wiki] [forum — Steam] [guide — Gameranx]
- In heat levels: −150°C is **13 levels below the start**. Maximum player answer for a house: +4 insulation, +4 generator, +2 overdrive = +10. So at the very end **even a perfect city is deep in "Freezing"** — the last days are designed to be survived, not solved.
- **Stops working:** hunters and hothouses (no new raw food at all), the Beacon and all scouting, outposts (so no outside coal/wood/steel/cores). Cookhouses still convert stored raw food. [wiki]
- **Coal mines are attacked by events:** "the mines are freezing" — send 10 volunteers per mine (some/all die) or lose **80% of coal mine output**; a follow-up asks for 5 more per mine. Coal thumpers keep working. [wiki — Coal Mine Crisis]
- **People stop working:** events let workplaces go idle for a day ("let them stay home" vs "force them", needs guards/faith keepers); near the end, "Work ceases — only the medical facilities are still functioning". [wiki — Fear of the Storm]
- City goes dark, the music changes to the track "The City Must Survive". [wiki]
- Win condition: the generator still runs and someone is alive when it ends. Then the temperature rises and the scenario ends.

**What the player must stockpile and do:** [wiki] [guide — Gameranx]
- **Food:** about a week of rations per citizen (guide figure: ~3,000 rations for a typical end city). Half is enough to avoid starvation but gives no hope bonus. Storing raw food is more space-efficient.
- **Coal:** enough to run the generator at maximum for a week with reduced or no income — at power 4 that is 576 coal/day at range 1, up to 2,304/day at range 4, plus hubs and heaters. Needs resource depots built in advance.
- **Research:** all generator power levels, Overdrive Couplings, all house insulation, ideally Safety Bypass.
- **Medical capacity:** guides suggest ~5 infirmaries; about half the population gets sick. An upgraded, heated infirmary is the warmest building in the game.
- **Pull everyone home**; dismantle dead hothouses and reuse their Steam Cores.

**How overdrive is used in the storm:** [wiki — A New Home tips, Survivor Strategies]
- The stress meter becomes the scarce resource. 24-33 hours of overdrive cannot cover 7 days, so the player **rations it**: off in the first days, on for the nights, and **saved for the final 48 hours**, when it is switched on and left on.
- Deliberate trick: keep one Steam Core in reserve, run the meter to 100%, spend the core to drop it back to ~65-75%, and keep going — the "second life" is part of the plan.
- Overdrive being free in coal matters here: coal is already at its maximum burn.

### Other cold snaps
- **Endless mode:** storms repeat. "Endurance": first storm at day 14, each next one 2 days sooner until one every 8 days; each lasts 2 days; first is −70°C, second −80°C, getting colder each time down to −120°C. Scouting sites are wiped and re-rolled after each storm. "The Builders": a blizzard every 12 days, and the generator itself is a ruin that must be rebuilt in stages (progress on a stage resets if a blizzard arrives first). [wiki — Endless mode] [forum — Steam]
- **Temporary hazards (Endless):** 6-day modifiers such as "Generator Congestion" (generator burns 2× coal), "Clogged Pipes" (all heat zones 20% smaller), "Treacherous Cold" (+50% sickness). [wiki — Temporary Hazard]

Sources:
- https://frostpunk.fandom.com/wiki/A_New_Home
- https://frostpunk.fandom.com/wiki/The_Great_Storm
- https://frostpunk.fandom.com/wiki/The_Storm_(Arc)
- https://frostpunk.fandom.com/wiki/Fear_of_the_Storm_(Arc)
- https://frostpunk.fandom.com/wiki/Refugees_from_Frostland_(Arc)
- https://frostpunk.fandom.com/wiki/Coal_Mine_Crisis_(Arc)
- https://frostpunk.fandom.com/wiki/Weather_Station
- https://frostpunk.fandom.com/wiki/A_New_Home_-_Survivor_Strategies
- https://frostpunk.fandom.com/wiki/Endless_mode
- https://frostpunk.fandom.com/wiki/Temporary_Hazard
- https://gameranx.com/features/id/148914/article/frostpunk-how-to-survive-the-final-storm-end-game-guide/
- https://steamcommunity.com/app/323190/discussions/0/3828661844171671613 (storm lasts a week; −100 on day 45)
- https://steamcommunity.com/app/323190/discussions/0/1646544348832189434 (−150 in A New Home, −120 in Endless)
- https://gog.com/forum/frostpunk/temp_drop_schedule_changed_in_saved_game_after_upgrade_to_101 (forecast countdown)

---

## 4. The player's core loop and tensions

### Loop
1. Assign a small workforce (start: 50 workers, 15 engineers, 15 children) to gather coal, wood, steel, food.
2. Spend wood/steel on shelter, medical, food, and a workshop; research (one tech at a time per workshop team).
3. Read the forecast; before each drop, buy heat levels (generator power, hubs, heaters, insulation, better houses).
4. Keep Hope up and Discontent down with laws and buildings.
5. Scout outside for people, resources, Steam Cores and story.
6. Repeat with a colder floor each time, until the storm.

### Tensions
- **Coal vs heat.** Every heat level is a permanent rise in the coal bill (6 → 96 coal/h on the generator alone). Coal income needs workers or Steam Cores; workers get sick when it is cold. Under-heating saves coal today and costs workers tomorrow. Players micro-manage: lower power by day, raise at night; hubs on timers; heaters toggled by hand. [wiki]
- **Coal sources:** surface piles (500 coal each, run out) → gathering posts → coal thumper + gathering posts (unlimited, labour-heavy) / coal mine (needs a Steam Core, sits on deposits at the crater edge, far from the generator) / charcoal kilns (burn wood) / coal outpost (800 coal/day delivered from outside). [wiki — Coal, Outpost Depot]
- **Expanding outward vs staying in the warm rings.** The inner rings are scarce and warm. Resources (coal deposits, steel, forests) sit at the crater wall, far out. Each expansion needs a paid answer: more generator range (multiplies the whole coal bill), a steam hub (20 steel + 3-12 coal/h), heaters (1-3 coal/h per building), insulation research, or automatons (no heat needed). Housing goes inside, industry outside — layout is a heat puzzle. [wiki] [review — IGN]
- **Limited hands.** There are never enough workers for everything; every sick person is a missing worker; taking in refugees adds hands and mouths at once. [review — PC Gamer, Game Informer]
- **Day/night.** Normal shifts are 8:00-18:00. Nights are when people are at home and when sickness is decided; they are also when the player turns the heat up. Extended (14 h) and emergency (24 h) shifts exist but raise discontent and can kill.

### Scouting and expeditions
- Build a **Beacon** (20 wood, 35 steel; only one). A **scout team costs 40 wood + 5 workers** — those workers leave the workforce. Research raises the limit to 3 teams and speeds the sleds (+50%, +100%). [wiki]
- Scouting is a separate map screen: click a discovered site, the team walks there in real game time (hours to days), an event text gives a result and often a choice. Scouts move twice as fast to already-known sites.
- **What comes back:** lumps of wood/coal/steel/food, **Steam Cores** (scouting is the main and often only source), survivors (new workers — and new mouths), a free automaton (the Steel Bridge), story progress, and locations for outposts. Some sites can kill the team. Loot is escorted home or sent ahead. [wiki]
- **Outposts:** build an Outpost Depot (25 wood, 45 steel), form an outpost team (40 wood, 20 steel, 10 workers), send it to a site; it then delivers a fixed amount **every day** with no further labour: 800 coal, or 150 wood, or 100 steel, or 100 raw food, or 1 Steam Core per day. Max 2 outposts in A New Home. [wiki]
- The storm kills anything left outside, and the storm front on the scouting map is the visible countdown. [wiki]

### Automatons
- Built at a Factory: **100 wood, 100 steel, 50 coal, 1 Steam Core**. [wiki]
- One automaton staffs a whole workplace alone, **24 hours a day, ignoring temperature**. Starts at **60% efficiency**, research raises it to 100%. 60% × 24 h already beats a human crew's 100% × 10 h.
- Walks to the generator or nearest steam hub to refuel about twice a day (production continues, except research). [wiki]
- They are the way to run industry **outside the heat zones** — they break the "expand vs stay warm" tension, and Steam Cores (only from scouting) are the cap. [wiki] Risks: rare accidents crush a citizen; if the coal mine's automaton leaves to refuel when coal is at zero, heat and mining both stop. [review — PC Gamer guide]

### Hope and Discontent (one paragraph)
Two bars at the bottom of the screen. **Discontent** is how angry people are about conditions: it rises from cold homes and workplaces, hunger, lack of medical care, long shifts, harsh laws, broken promises, a stopped generator; it falls with good food, pubs, fighting arenas, guards or faith buildings, and slowly on its own when nothing is wrong. **Hope** is belief in survival: it falls with deaths, bad news (the dead city of Winterhome, "storm is coming"), a broken generator, broken promises; it rises with fulfilled promises, humane laws, prayer houses or watchtowers/propaganda. If Discontent stays at maximum or Hope at zero, the player gets an ultimatum with a few days to fix it, then is overthrown — game over. Laws (one every ~18 hours) are the main tool, and most trade one bar for the other or for labour (child labour, emergency shifts, sawdust in the food). Late "New Order / New Faith" laws lock Hope at maximum and remove it as a mechanic, at a moral price the ending comments on. Heat feeds both bars directly: cold raises Discontent, and deaths from cold drain Hope. [wiki — Hope, Discontent, A New Home] [review — PC Gamer]

Sources:
- https://frostpunk.fandom.com/wiki/Coal
- https://frostpunk.fandom.com/wiki/Scouting , /Scouts , /Beacon , /Outpost_Depot
- https://frostpunk.fandom.com/wiki/Automatons
- https://frostpunk.fandom.com/wiki/Hope , /Discontent
- https://frostpunk.fandom.com/wiki/A_New_Home
- https://www.pcgamer.com/frostpunk-review/
- https://www.pcgamer.com/frostpunk-guide
- https://www.ign.com/articles/2018/04/23/frostpunk-review
- https://www.gameinformer.com/games/frostpunk/b/pc/archive/2018/04/23/frostpunk-review-a-frigid-unrelenting-survival-success.aspx

---

## 5. What players and critics say

### What makes the generator and the storm feel good / stressful
- **The generator gives the city its shape.** IGN: most buildings and streets sit in rings around the central heat source, and that structure keeps city-building focused instead of sprawling. PC Gamer describes the city as huddling around the furnace, with streets as spokes. — https://www.ign.com/articles/2018/04/23/frostpunk-review , https://www.pcgamer.com/frostpunk-review/
- **A known, forecast threat forces planning two or three moves ahead.** Game Informer: when a deep freeze is on the horizon you shift priorities beforehand to give the generator enough reach and coal, at the expense of other needs; the reviewer says planning for the giant storm (no food gathering, an overworked generator) "literally kept me up one night". — https://www.gameinformer.com/games/frostpunk/b/pc/archive/2018/04/23/frostpunk-review-a-frigid-unrelenting-survival-success.aspx
- **The crisis never ends, and the pressure is the appeal.** PC Gamer calls it a crisis-management game where the crisis lasts until the game does; early on, a night without a death feels like a victory; players feel guilty extending shifts for a few more lumps of coal to keep the furnace running all night. — https://www.pcgamer.com/frostpunk-review/
- **Failures feel like the player's own fault.** Game Informer: often overwhelmed, but second-guessing their own earlier decisions rather than blaming the game. (This follows from the forecast: the cold was announced.) — same Game Informer link
- **Overdrive is liked as a tool with a visible, self-inflicted risk.** The community treats the stress meter as a second fuel tank to be budgeted ("a free renewable resource… keep track of the meter, you might need your overdrive for real in a few days"), and the storm's last 48 hours as the moment it was saved for. — https://frostpunk.fandom.com/wiki/Advanced_Tips , https://frostpunk.fandom.com/wiki/A_New_Home_-_Survivor_Strategies

### Common complaints
- **It ends.** The campaign is ~45 days (~12 hours); the reviewer wanted to keep playing the city after the storm. — https://www.pcgamer.com/frostpunk-review/ (Endless mode was added later.)
- **Low replay variety.** Events and discoveries are the same every run; one playthrough unlocks nearly the whole tech tree. — PC Gamer and Game Informer links above
- **Solved once you know it.** Expert guides describe a fully automated city that can be fast-forwarded through the endgame "with no real risks after midgame", and overdrive as strictly free value — the tension depends on not knowing the script. — https://frostpunk.fandom.com/wiki/A_New_Home_-_Survivor_Strategies
- **Heat is busywork at the top end.** Heaters, hub timers and generator levels are toggled by hand, building by building, day and night. — https://www.pcgamer.com/frostpunk-guide , https://frostpunk.fandom.com/wiki/Advanced_Tips
- **Generator range is a trap option.** Players find steam hubs better in nearly every case, so a whole research line on the central machine goes unused. — https://frostpunk.fandom.com/wiki/A_New_Home , https://frostpunk.fandom.com/wiki/Advanced_Tips
- **Onboarding gaps cause unrecoverable early failures** (e.g. not being told coal thumpers need gathering posts). — Game Informer link above

---

## 6. Frostpunk 2 — what changed in heat and fuel

Frostpunk 2 (2024) is zoomed out: districts instead of buildings, weeks instead of hours, a city of thousands. **Heat zones and rings are gone.** Heat is a single city-wide number: every district (housing and food above all), plus some buildings and hubs, adds to **Heat Demand** as upkeep; the generator **automatically raises its output to match demand** and burns fuel to do so. The player no longer sets power or range; the question is only whether fuel income covers demand. If it does not, districts go cold → cold, disease, falling trust. Demand is lowered by layout instead of range: districts **adjacent to the generator** get a heat bonus (one guide: +20 heat for a housing district with three tiles touching it), districts in sheltered terrain or packed against each other need less, and insulation research and laws cut demand further; **Heat Dispatcher / heating hub** buildings add local heat (~+20 to a district). **Fuel is no longer only coal:** coal deposits near the city run out, pushing the player to oil (and steam/geothermal) in colonies outside, shipped home. The first generator upgrade is a permanent ideological fork: **Oil Pumps** (oil only, more efficient, higher heat ceiling, adds squalor) or **Adaptive Pumps** (coal, oil or steam). Later upgrades let it burn surplus fuel to boost district output (one guide: up to +15%) and raise its heat capacity. **Overdrive still exists** as an emergency toggle for **whiteouts** (the sequel's storms: forecast periods of extreme cold when demand spikes and outside supply is cut, so fuel and food must be stockpiled in hubs); sources say prolonged use wears and damages the generator, and Generator Upgrade III makes overdrive safer and stronger. Exact wear numbers were not found. The generator is also political in 2: factions form around it (one wants it shut off).

Sources:
- https://www.gamepressure.com/frostpunk-2/how-does-the-generator-work/zd113e3
- https://www.pcgamesn.com/frostpunk-2/heat
- https://www.gfinityesports.com/article/how-to-get-heat-and-fuel-in-frostpunk-2
- https://game8.co/games/Frostpunk-2/archives/473722
- https://frostpunk.fandom.com/wiki/Generator_Upgrade_I , /Generator_Upgrade_II , /Generator_Capacity
- https://www.pcgamer.com/games/city-builder/frostpunk-2-review

---

## 7. What I could not verify

- **Day-by-day temperature schedule of A New Home.** No source found with the full list. Known: starts −20°C; −40°C in the first week; saw-tooth with a falling floor; storm at day 43 at the latest. Endless-mode schedules are documented and quoted above as the pattern.
- **Storm temperature per day.** Only end points: "−100 around day 45" (one forum post), lowest −150°C (wiki trivia + forum) vs −120°C (Gameranx guide; −120 is also the Endless-mode floor, so the guide may be mixing them up).
- **Storm length vs scenario length.** The wiki says the storm lasts 7 days, hits by day 43 at the latest, and the scenario is "48 days"; PC Gamer says "about 45 days". 43 + 7 = 50, so one of these figures is loose. Treat "about a week, ending the scenario in the mid-to-high 40s" as the safe statement.
- **How many days of warning before the storm.** The layers of announcement are documented; the number of days between "storm visible on the map" and "storm hits" is not.
- **How far ahead the forecast strip shows.** "Next five days" comes from a search-result summary of the Russian fan wiki, which I did not read directly.
- **Exact rule for workplaces shutting down from cold.** The "food and medical buildings need Chilly to operate, hunters excepted" rule is from a community tips page and one walkthrough, not a data table. Whether ordinary production buildings ever hard-stop at Freezing was not confirmed (sources say they keep running and workers get sick).
- **Sickness percentages** for Cold / Very Cold / Freezing are blank on the wiki; the 3% and 15% figures are community measurements at normal difficulty.
- **Stress after the first 100% rescue:** wiki says "around 75%" on one page and "65%" on another.
- **Generator range in tiles.** Only "about +2 units per level, one ring of houses per level" (wiki tech pages) and "up to eight blocks away at range 4" (tips page). No exact radius table. Steam hub radius in tiles not found.
- **Second Generator Efficiency tech** (−10% and −10%) is from the tips page; only one tech page was found.
- **Food eaten per person per day** (to size the storm stockpile) — not confirmed; the ~3,000 rations figure is one guide's estimate.
- **Frostpunk 2 numbers** (heat demand per district, overdrive wear rate, whiteout temperatures and length) — not found; the +20 and +15% figures each come from a single guide.
- **Not reached:** frostpunk.wiki.gg (blocked automated access, HTTP 403), Rock Paper Shotgun, GameSpot, Prima Games, TV Tropes and the Fandom editorial article (all refused the fetch). No official 11 bit studios page with numbers was found.
