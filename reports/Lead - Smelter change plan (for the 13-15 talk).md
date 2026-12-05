# Smelter change: plan + questions (for the director, Sat 13:15 talk)
Lead, 2026-12-05. PROPOSED. Nothing is coded until the director says yes.

## The idea (director, night of 5 Dec)
Today the engine runs in rounds: ignite -> burn one batch -> ship -> report screen -> idle. It waits for the player twice per round.
New: **while the engine is on, it keeps smelting whatever is in the trays**, like a Factorio furnace. Revving no longer starts a round. It makes the engine hotter: faster smelting + extra ore for ~2-3 min, then the heat fades. Leave it alone and it slows down.

## Why now
- **Now:** ~2-3 Coder 1 days, ~3-5% weekly. One rewrite of the engine's state machine; the bot, tests and golden check re-baselined once.
- **Later** (after recode part 2, hotbar/inventory and the D3 tray insert are built on the old rounds): ~5-8 days, ~8-12% weekly.
- Bonus: no modal report screen means one less co-op pause problem.
- Estimates are the Lead's from reading the code; Coder 1 confirms in ~30 min before we lock.

## What it touches
EngineCore (the core, 912 lines), Shift, CmdEngine, Power, Director (raid timing keyed to ships), tray input (BarDrop, HopperDrop), HudBurn/HudV1, EngineView/EngineVoice, Tutorial, BotPlayer (39 engine calls), tests (Replay/Rule/Sim) + a new golden baseline.

## Questions (Lead's pick first)
1. **Output full:** the engine pauses and keeps its fuel, with a warning lamp. / It keeps burning and wastes fuel.
2. **Fuel:** burns only while smelting; heat cools slowly, so tending = revving to keep it hot. / Burns all the time it's on.
3. **Ore in:** hand + belts + inserters into the trays, as today. / Hand only at first.
4. **Raids:** hard revving and high heat make the noise that draws raids ("the roar calls them"). / Just being on draws them.
5. **What a rev does:** heat -> faster smelting + ore multiplier for ~2-3 min, then it fades; past the red risks cracks, as today.
6. **Report screen:** removed, with a small pop-up instead. / Kept, opened on demand.
7. **Upgrades:** 1 ore at a time -> 2 -> more, by research. Smelting times start from Factorio's (~3.2 s per plate), then get tuned in the Lab.
8. **Recipes:** copy Factorio's early recipes and timings (gear = 2 iron; belt = iron + gear; inserter adds copper), paced by engine upgrades. Fold B2 (research currency) into the same spec? Lead: yes.
9. **Drills:** bigger output boxes, so drills work well as idle machines. Lead: yes, size from Factorio.
10. **The first ore:** the first drill can go on any ore; start with iron + coal only. Lead: yes.

## Plan after the yes
1. Systems writes a 1-page spec from the answers (~1 h).
2. Lab test of the heat curve (the Lab -> Gym -> game workflow).
3. Coder 1 builds it as the **first engine job**, together with the omen/gift cut (same code), then recode part 2's engine parts, then A1 is re-checked against the new flow.
4. A new bot baseline + the director plays 15 min.

**Held until the talk:** A1 rev/cool, B2 research currency, the omen/gift cut, recode part 2's tutorial + sim-sound parts, D3 tray insert.
