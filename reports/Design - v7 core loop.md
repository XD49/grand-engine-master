# Design - v7 core loop (no money)

Agreed with the director on 2026-11-29. First built in graybox v7.0.

## The loop (Factorio's, with the engine at the heart)
1. **Gather**: mine by hand, then with drills.
2. **Smelt**: ore becomes bars, by hand (2 ore to 1 bar), in the engine (the forge) or later in smelters.
3. **Assemble**: bars become gears, then circuits, then lenses.
4. **Spend** each part on one of three things:
   - **Build**: buildings are crafted from parts.
   - **Research**: tech is paid in parts, like Factorio's science packs.
   - **Burn**: parts fed during a burn are fuel for the engine.
5. **Grow**: each engine stage asks for more. It opens a new side and widens the power field, which brings new ore in range, so steps 1 to 4 repeat at a bigger scale.

Any new content (a district, an ore, a tier) plugs into the same five steps.

## The engine: forge + power plant (options A + B)
- **Forge**: raw ore that goes into a burn comes out as bars when you ship.
  - Bars out = ore in × multiplier × 0.5. At x1 that equals hand smelting; pushing is what makes it worth it.
  - A meltdown loses the chamber.
- **Power**: machines run only inside the engine's power field and need no fuel of their own. Belts, splitters and racks need no power.
  - Idle: the field runs at x1.
  - During a burn: the multiplier is the power level, and the whole factory speeds up.
  - After a ship: the surge fades over 40 s.
  - Meltdown: the factory blacks out for 25 s and the engine's integrity cracks.
- **Sides**:
  - One side is open at stage 1 (south). One more opens per stage, in the order N, E, W.
  - An open side takes ore in and gives bars out, through inserters or by hand. The player decides each side's role.
- **Map**: the whole map is open and visible from the start. The power field is the soft limit:
  - Radius 13 m at stage 1, plus 8 m per stage.
  - It grows slightly during burns.
- **No money**:
  - Shipping gives bars, power, stage progress and Embers (from clean shifts in the red).
  - Embers pay for the deeper tech columns and the relic gifts.

## v7.1 changes (director, after the v7.0 playtest)
- **Coal is the engine's fuel.** The burn eats coal, and each shift costs coal. With no coal there is no ignition; when the coal runs out, the burn flames out.
- **Ore is what the engine smelts.** Raw ore loaded before or during a burn has no limit, and it all comes out as bars when you ship. The engine is the big shared smelter. How much it handles depends on the feed and output lines you build around it.
- **What an open side takes:** coal (up to the chamber capacity), raw ore (no limit) and parts (they mend the engine). Bars stay out.
- **Inserters** feed coal and ore in, and take bars out.
- **The engine is 31 tiles wide.** At stage 1 its south side is the whole playfield. The power field is a zone in front of each open side: 24 m out, plus 8 m per stage, running 6 m past the corners.
- **All veins are on the south side.** Coal, iron and copper starter veins sit close to the wall, the big veins sit at the back of the field, and a far row comes into range at stages 2 to 3.
- **No carry limit and no slowdown.**
- **Chest:** 4 iron bars to craft, unlocked from the start, holds 400 items.
  - Hold E to store everything you carry; click an item on the chest panel to take all of it.
  - Inserters put items in and take them out. Chests are where a bus starts.

## Hand stage
- No carry limit (v7.1).
- Clicking a recipe auto-crafts the missing intermediates from what you carry. Example: an inserter from raw ore queues 6 steps.
- Cancelling any step cancels its whole chain and refunds the parts.

## Open questions for playtests
- Forge yield (0.5) versus smelters: does the engine stay worth using once smelters exist?
- Power field radius per stage versus the positions of the big veins (32–42 m).
- The gear-shift window was tightened (half-width 0.085 to 0.065), since v6.6 testers hit perfect 30 times out of 52 shifts.

## v7.2 changes (director, after the v7.1 playtest)
- **One side only:** the south side, for now. Each stage only adds field depth (8 m) and brings new veins in range. Stage quotas grow x4 (was x3).
- **Ore hopper:** holds 24 ore per burn. Each engine-capacity node adds 12.
- **Bar tray:** holds 40 bars. While it is full, the engine takes no more ore, by hand or by inserter.
- **Forge yield:** 0.3 bars per ore at x1. Refining I, II and III raise it to 0.4, 0.5 and 0.6.
- **No smelter building.** Hand smelting stays. Automation (assembler + gears) moved to column 1 and needs only drills; electronics moved to column 2.
- **Research queue:** click nodes to start or queue them, chains included. Each starts when its parents are done and you carry its parts; parts are taken at the start.
- **Building windows:** click a chest, the engine, a drill or an inserter.
  - Chest: take and put items, an accept filter and a limit.
  - Engine: take bars, load coal and ore, per-ore intake toggles and a coal limit for inserters.
  - Drill: empty its buffer.
  - Inserter: a filter (filter inserter), for starting a bus from a mixed chest.
  - Taking and putting need you within 8 m.
- **Throw away:** right-click a carried item in the inventory throws away 10.
- **Burn cards:** at most 10 are shown; the rest are counted.
- **Shift window:** half-width 0.065 to 0.05 (56 of 92 shifts were perfect in v7.1).

## v7.3 changes (director, after the v7.2 bot run)

- **Fire comes from skill, not ore.** Perfect shifts in a row build the fire: 2 = Heating up, 4 = On fire, 6 = Blazing. A clean shift holds the streak; a short shift or an over-rev breaks it. The tier when you ship gives the batch +15% / +35% / +60% bars and smelts it 15% / 30% / 50% faster. The v6 ore combos (fuel line, combo arm, stoking rack, codex) are off (`Tune.Combos = false`), and combo scoring is off with them.
- **The engine smelts over time.** Shipping turns the hopper ore into a batch in a smelting queue. Bars come out one at a time (1 s per bar, divided by the batch speed). Batch bars = ore x overdrive x yield x fire x hot. Speed = (1 + 0.15 x (overdrive - 1)) x fire x research. Smelting waits while the bar tray is full.
- **Chain ignite.** You can ignite again while batches smelt; the queue holds 2 batches to start. Ignite while the queue is running, or within 10 s of it running dry, and the engine stays hot: each chained batch +6% bars (up to +30%). After 10 s with an empty queue the engine cools and the hot bonus resets. Nothing is ever lost.
- **The quota counts smelted bars.** Each bar adds its value (iron 3, copper 5, aurite 15) as it comes out. Coal is fuel only. Quota growth eases from x4 to x3 per stage.
- **Research.** "Stoking" is replaced by **Batch queue I** (queue 3) and **Fast smelting I** (smelting 30% faster). Capacity I-III still grow the hopper.

## v7.4 changes (director: incremental feel, A + B + C)

- **A. The next buy comes sooner.** Research columns 1-3 cost about half the parts, and research takes less time (15/25/45/90/150/240 s).
- **B. Milestones.** Smelt 50 / 200 / 500 / 1,500 / 4,000 bars of one type in a run and that type's score doubles at each step (×2 … ×32). A big pop and flash, and a "Milestones" line in the ENGINE panel.
- **C. Big, visible numbers.** A bar scores 10 × its value × its milestone multiplier. The first quota is 2,000 (×3 per stage). The score rolls up, "+N" floats off the stage bar, and every smelted bar flies out of the engine's south face.
- Next: the Engine tree and enemy waves are explored in `Explore - engine tree and waves.md`.
- **Crude start (director).** Belts, inserters and drills are available from minute one at half speed. The first three research nodes are now Better belts / inserters / drills (full speed). The hands-on opening is shorter; hand mining is still how every run starts.
- **v7.4 bot run (40 min):** research flowed steadily (12 nodes by 25 min, no drought). The bot fed its early ore to research and burned coal-only, so its stage 1 score stayed at 0 until minute 17 (a bot priority problem, but a human could fall into it too). Once the factory ran, the milestones snowballed: stage 1 cleared at 30.5, stage 2 took 3.7 min, stage 3 took 3.3 min, and it reached stage 4 by 37.5 min. Watch whether ×2 milestones make the mid game too fast.
