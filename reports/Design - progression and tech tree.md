# Design: progression to the Awakening (8–12 hours)

Status: **draft for your review.** Nothing here gets built until you approve it, and slice 2 (the main loop) comes first.
- **Based on:** `reports/Research - Factorio progression.md`.
- **Part of:** `reports/Design - casino factory.md`.
- **Your call:** the factory side is about 1/4 of Factorio, so 8–12 hours. The third-person fighting is another 8–12 hours, interleaved, so a first world takes **about 16–24 hours** to wake the engine. The tier hours below are factory time only; fight time comes on top as raids, breaches and missions.
- **Words:** this doc uses casino terms ("chips", "jackpot") for design. In-game they become engine words; see the Words table in `Design - casino factory.md`.
- **Placeholders:** equipment and vehicle rolls are marked **[EQ-n]** and **[VEH-n]**. You design those later.

## The goal: the Awakening (our rocket)
- **The engine has 4 throats, one per side.** Each throat wants that side's top product.
- **To wake the engine:**
  1. Feed all 4 throats at their target rate at the same time.
  2. Hold that for the **Vigil** (several minutes). This is the volume goal, like Factorio's 100 rocket parts.
  3. Then you ride the **Awakening burn** yourself ("master of the engine").
- **The Dark answers:** during the Vigil and the burn, the Dark Tide hits all 4 fronts at once, like a Helldivers extraction. Your walls, turrets and gun all count.
- **Honest odds:** the HUD shows each throat's live rate against its target the whole time.

## Research currency: chips
Casino chips stand in for Factorio's science packs: **one colour per tier**, made in their own block.
- Late techs need **several colours at once**, so old lines stay useful to the end.
- Today's single research cost becomes chips.

## The tiers (target hours for a first-time player)

| Tier | Hours | Side | New materials | Chip | Main unlocks | Threat |
|---|---|---|---|---|---|---|
| **0. Hands** | 0:00–0:30 | south (open) | iron, copper, coal; bars from the engine | **white** (hand-made) | drills, belts, inserters, chests, walls | first raids from minute 6: Gleaners |
| **1. Automation** | 0:30–1:45 | south | gears, circuits | **red** | assemblers, labs, splitters, big drill; first breach charge; **[EQ-1]** | raids grow with Attention |
| **2. Steel and the east** | 1:45–3:30 | **east breach** | engine plate (iron bar + coal at the forge) | **green** | rails, build drones mk1, faster belts, first turret; **[VEH-1]** | Brutes; 2 fronts |
| **3. The new resource** | 3:30–5:30 | **west breach** | **Quickgold** (a fluid from deep wells) refined into **gilt** and **brimstone** | **blue** | pumps, pipes, refinery; gilt circuits; **[EQ-2]** | armoured Gleaners (placeholder); first dens |
| **4. The logistics leap** | 5:30–7:30 | **north breach** | engine cores, lenses | **black** | full trains, logistic drones, turret upgrades; **[VEH-2]**, **[EQ-3]** | raids at 3–4 fronts; Brute packs |
| **5. Throughput** | 7:30–9:30 | all 4 | charms (modules), top products | **purple + gold** | productivity and speed charms, top belts, the 4 throats | flyers (placeholder) |
| **6. The Awakening** | 9:30–11:30 | all 4 | — | all colours | the Vigil and the Awakening burn | the Dark Tide |

Hours are a first-time target. A skilled player should take about 3–4 hours, and a speedrun about 1.5.

## Why each tier is fun (taken from Factorio)
- **A new block every tier:** each chip colour is a new product chain, not just a click.
- **One new mechanic mid-game:** Quickgold (fluids) breaks the routine at tier 3, like oil does in Factorio. **Your call:** keep fluids, or make Quickgold a solid ore so we skip pipes.
- **Logistics leaps:** rails and drones at tier 2, full trains and logistic drones at tier 4. Each makes the old base feel slow, so you rebuild by choice.
- **Breaches set the pace:** each side opens when its tier needs that side's ore. Growth is still your decision.
- **The final exam needs everything:** each throat's product touches most lines on its side.

## Threat: Dark pressure (our evolution factor)
- **A 0–1 meter** that rises with **time, Attention (your winnings), open sides and den kills.**
- **Enemy types arrive at thresholds:**

| Pressure | New enemy |
|---|---|
| 0 | Gleaner |
| 0.2 | Brute |
| 0.4 | armoured Gleaner (placeholder) |
| 0.6 | flyer (placeholder) |
| 0.8 | den champion (placeholder) |

- **Defence lands first:** each threshold's answer (a wall, turret or equipment roll) unlocks one tier before that enemy shows up.
- **Like Factorio, threat follows your size:** a bigger, luckier factory draws more Gleaners.

## The tech tree size
- **Today:** 26 techs and one research cost.
- **Target:** about 60 techs, about 8–10 per tier. Factorio has well over 100. We stay smaller on purpose so the hours come from building, not reading.
- **Costs rise per tier,** in several chip colours late, as in Factorio.
- **[EQ] and [VEH] slots are fixed in the tree** with placeholder costs, so the pacing works before you design them.

## The workflow: change pacing without code
1. **The tree lives in one table,** not in C#. One row per tech: id, name, tier, chip costs, research time, prerequisites, unlocks, placeholder flag.
   - **Where:** a Google Sheet you can edit, exported to a CSV in the project. The game reads it at start-up.
2. **Two more tables:**
   - **Tiers:** target hour, side, new materials, throat targets.
   - **Threat:** the pressure curve and the enemy thresholds.
3. **Global knobs,** like Factorio's map settings: research cost x, quota x, threat x, ore richness x. One number speeds up or slows down the whole game.
4. **The bot measures pace:**
   - Every run ends with a **pace line:** "tier 2 at 1:20 (target 1:45)".
   - Change the sheet, run the bot, read the gaps.
5. **Your hands calibrate the bot:** your playtests give a "human vs bot" time factor, so bot runs predict real hours.

## What changes from today
- **Stages become tiers.** The quota per stage becomes "make the chips and open the side".
- **A breach charge comes from a tier,** not from every stage.
- **The big world** (slice 3) gives travel time and richer far veins, which is part of where the hours come from.
- **Slices 4–8** (drones, trains, call-downs, roll-crafting, turrets) slot into tiers 2–4 above.

## Decided (2026-11-30)
1. **Quickgold is a fluid.** Pipes, pumps and a refinery arrive at tier 3, like oil in Factorio.
2. **Chips are "keys" in-game** (iron, copper, steel, gilt, lens, charm, sun keys). See the Keys tab of the sheet.
3. **The Dark Tide hits during the Awakening,** as chaotic as Helldivers' extraction. See `Design - fight progression.md`.
4. **Free play after the Awakening** will be encouraged. Plan it later.

## The first-draft tree
- **Where:** the Google Sheet "Grand Engine - pacing and tech tree", Techs tab: 67 techs over tiers 0–6.
- **Its formulas check the hours:** with the lab counts assumed per tier, research takes 22–66% of each tier, and the whole tree takes about 5.4 lab-hours of a 11.5-hour factory run.
- **The game reads the Live tabs** (today's 26 techs, the tiers and the knobs). The draft tree goes live tier by tier, as each slice adds the code for its techs.

## Still open (for you, later)
1. Your **[EQ]** and **[VEH]** designs.

## Order of work
1. **Now:** finish slice 2 and test whether the main loop is fun.
2. **Next:** move the tech tree into the data table, with the knobs and the bot pace line. This is cheap and makes everything after it easy to tune.
3. **Then:** slice 3 (the big world) with tiers 0–2 on it.
