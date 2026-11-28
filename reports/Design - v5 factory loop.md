# Design: v5 factory loop (rules, assembler, tech tree)

Status: a draft for the creative director to approve. Written 2026-11-29 after the talk about optimisation and AFK.

## The goal in one line

The factory is the bankroll and overdrive is the bet. A better factory lets you bet longer and on bigger stakes, so you keep tearing your layout down and building it better.

## Why v4 doesn't do this

- The engine holds 12 items. Once the belts fill it before you're ready to burn, extra throughput earns nothing. You wait at "full".
- Every good is worth almost the same. There's no reason to climb a production chain.
- AFK already earns zero, because burns need the player. The real problem is that nothing rewards a better factory.

## Rule 1: the burn eats fuel

- While the engine burns, it eats one item from the chamber every 1.5 s.
- **Each push also costs fuel.** Push *k* uses `1 + k/2` items (1, 1, 2, 2, 3, 3, 4 ...). The value of the items still counts towards the pay; they are burned, not lost.
- **If the chamber runs dry, the engine flames out.** It ships automatically at your current multiplier, with no redline bonus. That isn't a disaster, but it ends the bet early.
- Belts keep feeding during the burn, and anything fed during a burn adds to the pay.
- **What it does:** how far you can push is limited by heat (luck) *and* by throughput (skill). A factory that sustains an ×12 burn is the thing you design towards.
- Removed: the "fill bonus" (×0.4–1.2 for a full chamber at ignite). Rule 1 replaces it.

## Rule 2: better goods are worth more

| Good | Made from | Machine | Fuel value |
|---|---|---|---|
| Iron / Copper / Aurite ore | vein | drill | 1 / 2 / 6 |
| Iron bar / Copper bar / Cut aurite | 1 ore | smelter | 3 / 5 / 15 |
| **Gear** | 2 iron bars | **assembler** | 10 |
| **Circuit** | 1 gear + 2 copper bars | **assembler** | 30 |
| **Lens** | 1 cut aurite + 1 circuit | **assembler** | 80 |

- Gears, circuits and lenses go in the engine's processed (west) intake.
- **What it does:** the chamber's slots are scarce, so each slot should hold the most value you can make. Climbing the chain is how you optimise, as in Factorio.
- Intermediates are needed further up the chain (a gear goes into a circuit, a circuit into a lens). So you balance ratios: one circuit line needs about one gear assembler per two circuit assemblers, plus copper.

## The assembler (your request)

- A 1×1 building. Click it to choose a recipe (gear, circuit or lens).
- Ingredients come in from any side except the front, and the product goes out of the front, the same as the smelter.
- It only accepts its recipe's ingredients and buffers two crafts' worth. Wrong items stay on the belt and the line halts, so a jam tells you a ratio is off.
- Craft times: gear 2.5 s, circuit 3.5 s, lens 5 s.
- Later tiers: assembler 2 (faster), then modules crafted in the assembler (see below).

## Readouts: make the score visible

- **Factory value per minute:** fuel value delivered to the engine over the last 60 s, always on screen. This is the number you optimise, the Factorio-style score.
- **In the burn:** items in the chamber, what the next push costs, and seconds until starving.
- **Later:** an end-of-shift report with your best value per minute, plus a bottleneck note such as "assembler 3 idle 60%: waiting for copper bars".

## Tech tree (plan; not in the v5 prototype)

- A **Lab** building eats any processed good and turns its value into research points.
- Research lasts for the run. A few nodes give **blueprints** that carry over between runs, as the roguelite meta.

| Tier | Node | What it gives |
|---|---|---|
| 1 | Assembler 2 | crafts 50% faster |
| 1 | Fast belt | double belt speed |
| 1 | Coolant jacket (module) | the first 2 pushes add 30% less heat |
| 2 | Underground belt | cross lines, 4-tile hop |
| 2 | Lens recipe | unlocks the lens |
| 2 | Feed injector (module) | the burn eats 30% slower |
| 2 | Governor (module) | shows a rough band of the next push's risk |
| 3 | Big smelter | 2×2, smelts 4 at once |
| 3 | Second chamber (module) | +12 engine capacity |
| 3 | Redline lens (module) | redline pays ×1.6 instead of ×1.3 |

- **Engine modules are crafted, not bought.** For example, a coolant jacket takes 8 gears + 4 circuits, assembled and carried to the engine. The engine has 3 module slots.
- **Open question:** should a meltdown wreck modules? That would raise the stake, but it could feel as punishing as the old blast.

## Roadmap

| Build | Contents |
|---|---|
| **v5 (prototype tonight)** | Rule 1, Rule 2, the assembler with gear/circuit/lens, the value-per-minute readout |
| v6 | Lab, the tech tree (tier 1–2), the first 3 modules |
| v7 | Tier 3, end-of-shift bottleneck report, blueprints carried over between runs |
| Later | Map space limits and expansion, omens that change what the engine wants |

## Numbers to watch in the playtest

- Can a starter factory (2 drills, 2 smelters) sustain 4–5 pushes? It should.
- Does a circuit line make ×10+ reachable? It should feel earned.
- Is a flame-out readable (on screen and in sound) rather than confusing?
