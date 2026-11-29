# Playtest: v7.2 bot run (Editor, 40 game minutes)

**What played:** `BotPlayer` (Editor only, `Assets/_Game/Scripts/BotPlayer.cs`). It walks with WASD, holds E to mine, holds F to ignite/ship, holds and releases SPACE with human-sized timing error (release lands `WinCenter ± 0.035`, normal), and clicks the world to place buildings. Menu clicks (craft, research queue, building windows, reward picks) call the same functions the buttons call. It never pushes into the red on purpose: it ships once the tell reaches 0.80-0.93 or after 3-6 pushes.

**Valid data:** minutes 0-35.4. After that the bot stood 2 cm outside the engine's reach (|z| 17.12 vs 17.1) and could not ignite. Bot bug, fixed (stands at z -16.2).

## Pace

| Milestone | Game minute |
|---|---|
| First burn shipped (coal only, x2) | 1.6 |
| Drills / inserters / belts researched | 1.8 / 3.5 / 5.2 |
| Coal line to the engine built | 9.6 |
| **Stage 1 cleared (300)** | **12.8** |
| Copper and iron drill chests | 14.2 / 15.8 |
| Automation researched | 17.8 |
| **Stage 2 cleared (1,200)** | **19.4** |
| Refining I / Logistics / Capacity II | 20.0 / 22.5 / 24.9 |
| Electronics / Deep drilling | 28.1 / 31.8 |
| Stage 3 (4,800) at the stall | 3,212 shipped at 35.4 (67%) |

Projected: stage 3 clears around minute 43. Stage 4 (19,200) is out of reach in a 60-minute session at this factory size.

**Totals at 35.4 min:** 39 burns (37 shipped, 2 flamed out, 0 meltdowns), 504 bars forged, research 11/23, 7 builds placed with 0 failures.

## Findings

1. **Stage 1 is cleared by coal alone.** Burns 1-14 forged 0-1 bars. Score came from burning 12 coal at about x2 (~34 per burn). The ore hopper and bars played no part in the first 15 minutes. The quota (score) loop and the factory (bars to build with) loop are disconnected early. Partly bot behaviour (it spent all its ore on crafting), but a human has the same reason to: crafting needs the ore now.
2. **12-minute research drought (5.2 to 17.8 min).** Every gear and bar went into drills, inserters and chests first. Research parts compete with buildings for the same bars, and bars come mostly from hand smelting.
3. **Raw ore piles up after minute 25.** By minute 34: 151 iron and 283 copper ore carried, 600-700 items in chests, while the hopper takes 24-48 per burn. The hopper is the bottleneck, as intended, but the surplus has nowhere to go.
4. **Shifts: 6% short, 45% clean, 38% perfect, 12% over-rev (156 shifts).** With a ±0.035 human error the 0.05 window still gives perfect 4 in 10. Fine for now. A sharper player will find it easy.
5. **No risk taken: 0 meltdowns.** The bot never chased the red. The red zone and integrity were not tested by this run.
6. **The bar tray can read 59/40.** Shipping forges past the cap (the cap only stops ore going in). Correct by the rules, but "59/40" looks like a bug to a player.
7. **Quota x4 outgrows the factory.** Stage 2 took 6.6 min; stage 3 needs about 24. Value/min went from 32 to about 120 while the quota went x16.

## Readability (Editor screenshots)

- Burn screen carried six leftover v6 readouts (fire streak, fuel line, combo arm, stoking rack, charges/blast, combo codex). **Fixed in v7.3:** `Tune.Combos = false` hides them and turns combo scoring off (so no hidden bonus pays out); charges show only while you hold or socket one; the heat label under the dial is no longer cut off.
- Engine window: copper bars and copper ore look nearly the same (orange square, "Cu"). Text is small and low contrast; the top-right engine panel overlaps the window.
- The tech tree and its queue numbers read well. "Hold E: take the forged bars (34 waiting)" is clear.
- Still in the tree: the "Stoking" node (rack + combo arm), now pointless with combos off.
