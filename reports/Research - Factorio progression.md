# Research: how Factorio's 24–40 hours work

Date: 2026-11-30. Base game (no Space Age). Hours per phase are **my estimates for a first-time player**, not official data. The total matches the community figures:
- typical first rocket: 24–48 h
- HowLongToBeat average: about 42 h
- skilled players: about 8 h (a goal, not normal play)
- speedruns: about 3 h

## The short answer
Factorio's length doesn't come from the tech count. It comes from **five things stacked together**:
1. **New products that need a new sub-factory.** Each science colour is a new product chain, so you build a new block, not just click research.
2. **A new kind of resource in the middle (oil).** Fluids, pipes and refineries are a new mechanic, not just a new ore. This is the big wall for new players.
3. **Logistics leaps that change how you build:** belts, then trains, then robots. Each one makes the old base feel slow, so players rebuild.
4. **Rising costs.** Early techs cost tens of packs; late ones cost hundreds to thousands, in several colours at once. Throughput, not unlocking, becomes the goal.
5. **Threat that grows with you.** Biters evolve with time, pollution (factory size) and nest kills. Defence tech arrives just ahead of each new enemy size.

The rocket is the final exam of all five: one silo needs **100 rocket parts** (50 with Space Age), each made of **10 processing units, 10 low density structures and 10 rocket fuel**. It's a volume goal that takes the whole factory working at once.

## The phases (first-time player)

| Phase | Hours (est.) | Science | New materials | What changes |
|---|---|---|---|---|
| 1. Burner, by hand | 0–1 | none | iron, copper, stone, coal, wood | hand mining, burner drills, stone furnaces |
| 2. Automation | 1–3 | **red** (copper + gear) | gears, circuits | assemblers, belts, inserters, labs, electricity, gun turrets |
| 3. Logistics | 3–8 | **green** (inserter + belt) | steel | main bus, faster belts, rails and trains, cars, walls; **military** (black) is optional |
| 4. Oil, the wall | 8–15 | — | crude oil (fluid), petroleum gas, plastic, sulfur | pumpjacks, refineries, chemical plants, pipes; solar |
| 5. Advanced | 15–22 | **blue** (engine + advanced circuit + sulfur) | advanced circuits, engines, batteries, lubricant | **robots**, modules, advanced oil processing, power armour, nuclear |
| 6. Endgame science | 22–35 | **purple** (production), **yellow** (utility) | processing units, electric engines, flying robot frames, low density structures | rebuild bigger with trains and bots; electric furnaces |
| 7. The rocket | 35–45 | — | rocket fuel, rocket parts | silo research, then **100 parts** of sustained throughput |

## The material chain
- **Raw:** iron, copper, stone, coal, (wood), then **crude oil** (fluid), then **uranium** (optional).
- **Tier 1:** plates, gears, copper cable, electronic circuits.
- **Tier 2:** steel, pipes, engines, plastic (from gas and coal), sulfur, sulfuric acid.
- **Tier 3:** advanced circuits, batteries, lubricant, electric engines.
- **Tier 4:** processing units, low density structures, flying robot frames, rocket fuel.
- **Each tier needs the one below it,** so a late item touches nearly every line in the base. That's why the rocket feels like the whole factory.

## The threat curve
- **Evolution factor (0 to 1)** rises with time, pollution and spawner kills.
- **New enemy sizes appear as it climbs:** small, then medium (about 0.2), big (about 0.5), behemoth (about 0.9). These are approximate.
- **Attacks come from pollution** reaching nests, so a bigger factory draws more. Nests also spread.
- **Defences answer each step:** gun turrets and walls, then better ammo, flamethrowers (from oil), laser turrets (blue) and artillery (late).
- **The lesson:** threat follows your factory's size, not just the clock, and each defence tech lands just before you need it.

## The tuning knobs Factorio gives players
- Map settings: tech price multiplier, evolution and pollution factors, resource richness. Speedrunners and "marathon" players use the same game with different knobs. That's the workflow we want too (see the design doc).

## What we should take
- Tiers built on **new products**, each needing a new block, not just a click.
- **One new mechanic mid-game** (Factorio's oil) to break the routine.
- **Logistics leaps** that make the player rebuild by choice.
- **A final volume goal** that needs everything at once.
- **Threat tied to your size,** with defence arriving just in time.
- **Knobs in data,** not code.

## What we should skip
- Hours lost to learning a huge recipe list. Ours stays smaller.
- Pollution clouds and spreading nests (already ruled out in our design).
- Two optional science colours. One per tier is enough.

## Sources
- [Steam: typical first launch](https://steamcommunity.com/app/427520/discussions/0/3473981814933977822)
- [Factorio forums: HowLongToBeat average and first launches](https://forums.factorio.com/viewtopic.php?p=380812)
- [Factorio forums: first Factorio finish](https://forums.factorio.com/viewtopic.php?p=488012)
- [Factorio forums: launching in 6 hours](https://forums.factorio.com/viewtopic.php?p=583444)
- [Factorio wiki: Rocket part](https://wiki.factorio.com/Rocket_part) and [talk page](https://wiki.factorio.com/Talk:Rocket_part)
