# Design: fight progression (the other 8–12 hours)

Status: **first draft for your review**, 2026-11-30. Nothing here gets built until you approve it.
- **Pairs with:** `Design - progression and tech tree.md` (the factory's 8–12 hours) and the pacing sheet, "Grand Engine - pacing and tech tree" in Google Drive.
- **Research:** Helldivers 2's structure, summarised below. We learn from how it paces things. We copy none of its names, art or content.
- **Words:** casino terms in this doc are for design only. In-game words follow the Words table in `Design - casino factory.md`.

## What we learned from Helldivers 2

| Helldivers 2 does | Why it works | What we take |
|---|---|---|
| **Difficulty opens new rewards,** not just harder enemies. Rare samples drop only from difficulty 4 and super samples from 6. | Players climb on purpose to reach the better loot. | Deeper zones drop rarer **shards**. |
| **Extraction is the peak.** Finishing the objective speeds up patrols, enemies spawn 5–6x faster at the pickup, and unextracted samples are lost. | The end of a mission is the most chaotic part, and there is something to lose. | Missions end with a **return** under rising pressure. The **Dark Tide** is the game's final extraction. |
| **Kills give no XP; objectives do.** | Players follow the mission instead of farming. | Kills drop small rolls (as now). The big payouts come from objectives: breaches, dens, missions. |
| **Stratagems:** 4 call-down slots per mission, each with a cooldown. Each new one adds a role (anti-tank, crowd clear, area denial). | Every unlock changes how you play, not just your numbers. | **Call-downs**, made by the factory and unlocked in the tech tree. |
| **Armour vs penetration:** shots that don't penetrate do nothing. | You need the right tool, so loadouts matter. | Armoured enemies need piercing rounds or turrets. |
| **Reinforcement budget:** 5 lives each per mission, then one every 2 minutes. | Dying costs something without ending the run. | A **drop pod budget** per mission. Home stays free (as now). |
| **Ship modules:** about 30 small upgrades bought with samples. | A long-term sink for what you bring home. | **Engine bay** upgrades bought with shards. |
| **Time per piece:** a mission is 15–40 minutes and an operation (2–3 missions) 45–90. Unlocks are spread over roughly 20 levels in the first 10–20 hours. | There is a new tool almost every session. | One new fight tool per tier, and missions of about 15–20 minutes. |

Main sources (all read by the research pass): helldivers.wiki.gg pages on Difficulty, Missions, Extraction, Stratagems, Ship Modules, Reinforce, Armor and Level. Some numbers have changed across patches, so we use them as shape, not as targets.

## Our fight loop

### The two currencies (design view)
- **Keys** (factory): pay for research. Made in the factory.
- **Shards** (fight): Dark shards, rolled from Gleaners, dens and mission rewards.
  - **Common** shards drop from Home to the Outskirts, **rare** from the Wilds, and **deep** from the Deep and the Dark.
  - **They count only when you bring them home.** If you go down on a mission, your carry spills, as it does now.
  - They pay for **Engine bay upgrades** and the **[EQ]/[VEH] crafting** you will design.

### The casino mechanics in the fight (design words)
- **Cash out or push on:** on a mission you can call your return at any time. Staying longer means more shards and rarer rolls, but the pressure keeps rising. Every mission ends on that choice.
- **Every kill and every den is a roll,** with odds shown. A den's chest is a bigger roll.
- **A pity counter on rare shards:** a guaranteed rare after N commons, shown on the HUD.
- **Attention is the house edge.** The more you win, the more Gleaners come for it. This is honest and shown, never hidden.

### Where the 8–12 hours come from

| Activity | How many | Each | Hours | Helldivers reference |
|---|---|---|---|---|
| Home raids (defending the base) | about 60 over a world | 1–2 min | 1.5–2 | patrols |
| Breaches (opening a side) | 3 | 15–25 min with prep | about 1 | main objectives |
| Den clears | 20–30 | 5–10 min | 2–3 | nests and outposts |
| Drop-in missions | 12–18 | 15–20 min | 3–5 | missions and operations |
| The Vigil and the Dark Tide | 1 | 30–45 min | about 0.7 | extraction |
| **Total** | | | **8–12** | |

### Mission types (drop-in, from slice 10)
- **Hold the outpost:** a far mining outpost is under a raid. Drop in, hold for the timer, then return.
- **Salvage:** a train or cart was ambushed. Get its cargo back to the rail.
- **Silence a beacon:** a beacon is calling the Dark closer. Destroy it before the next raid lands.
- **Den purge:** clear a den cluster in the Wilds or the Deep for shards and a lower Dark pressure.
- Every mission: an objective, optional side objectives (more shards), and a return under rising pressure.

### Call-downs (Helldivers-style stratagems)
- **Up to 4 slots on a mission,** each with a cooldown and a factory cost. The factory must make the ammo, pods and charges, so the factory feeds the fight.
- **The order they unlock** (from the Techs tab of the pacing sheet):

| Tier | Call-down | Role |
|---|---|---|
| 1 | Engine strike (reach I) | crowd clear, needs a good ship |
| 2 | Supply drop | ammo and health |
| 3 | Turret pod | area denial |
| 4 | Strike from the ground | the big hit, called by the Diver |
| 5 | Vigil wards | heavy defence for the finale |
| any | **[EQ]/[VEH]** | your designs |

### The difficulty ladder is the map
The zones going out from the engine are the difficulty levels.

| Zone | Like Helldivers difficulty | Enemies | Shards | Factory tier when you usually go there |
|---|---|---|---|---|
| Home | 1–2 | Gleaners | common | 0–1 |
| Outskirts | 3–4 | + Brutes, first dens | common | 1–2 |
| Wilds | 5–6 | + armoured Gleaners | rare | 3–4 |
| Deep | 7–8 | + flyers, Brute packs | deep | 4–5 |
| The Dark | 9–10 | + den champions | deep, the most | 5–6, and free play |

### Fight progression per tier

| Tier | New fight tool | New enemy | Fight focus |
|---|---|---|---|
| 0 Hands | gun, walls, field mending | Gleaner | defend the south |
| 1 Automation | strike reach, [EQ-1] | (raids grow) | first breach (east) |
| 2 Steel and the east | turret, supply drop, reinforced walls, [VEH-1] | Brute | 2 fronts, first dens |
| 3 The new resource | piercing rounds, turret pod, roll-crafted guns, den scanner, [EQ-2] | armoured Gleaner | west and north breaches, first missions |
| 4 The logistics leap | risk dial, strike from the ground, [VEH-2], [EQ-3] | flyer | missions in the Wilds and the Deep |
| 5 Throughput | Vigil wards | den champion | dens in the Deep, preparing the finale |
| 6 The Awakening | everything | the Dark Tide | the Vigil: all 4 fronts at once |

### The Awakening finale (your call: yes, as chaotic as possible)
- **Like Helldivers' extraction:** the Vigil is a hold timer, and pressure ramps the whole way.
  - Raids hit all 4 fronts at once, wave after wave, with every enemy type.
  - You switch between Build mode (reroute, repair) and Fight mode (hold the line) under pressure.
- **The burn at the end** is yours to ride ("master of the engine"). A great ship fires the biggest engine strike of the game and clears the field.
- **If it fails:** the Vigil breaks, the engine survives, and you can try again after you rebuild. A failed finale must not end the world.

### After the Awakening: free play (to plan later)
- **Your call:** encourage free play after the Awakening. Ideas to plan later:
  - repeating research (Deep refining is a placeholder in the sheet)
  - the Dark keeps rising: harder dens and missions for rarer shards
  - a widened world (the map can grow)
  - records: biggest ship, deepest den, fastest Vigil

## What EQ and VEH mean
- **[EQ-n] = equipment slots:** gear the Diver wears or carries, such as armour, a shield, a jetpack or a medkit. Made by rolls (roll-crafting) with the odds shown.
- **[VEH-n] = vehicle slots:** things you drive, such as a buggy, a walker, a mech or a cargo crawler. Also rolled.
- **Why placeholders:** you said you want to design these yourself. The tech tree keeps their slots and costs (EQ-1 at tier 1, EQ-2 at 3, EQ-3 at 4; VEH-1 at 2, VEH-2 at 4), so the pacing works before they exist.

## Still to decide (later, not blocking)
1. Shard names in-game: one material with three grades, or three different finds?
2. Should home raids cost a drop pod, or stay free? (My pick: free at home, budgeted on missions.)
3. Mission count: 12–18 hand-placed, or generated from dens and outposts?
