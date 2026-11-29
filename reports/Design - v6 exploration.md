# Design exploration: research, ore traits, engines (before v6)

Status: exploration for the creative director, written 2026-11-29 after your board answers. Nothing here is built yet, and v6 waits until you have played v5.

## Your answers, and what they mean for the design

| Card | Your answer | What I take from it |
|---|---|---|
| v5 rules | Keep. Better engines also eat more fuel | Engine upgrades are a trade: more power, hungrier. See section 3. |
| Tech tree | Mixed tier 1–2, but give research a twist, not a Factorio copy | Section 1 proposes the twist. |
| Modules at risk | **Destroyed** on meltdown | The modules become a real stake. Section 4 covers how this stays fair. |
| Blast recovery | Keep the blast. Repair with a button press, full cost, no delay, show what and how much | Section 5 gives the repair UX spec. |
| Ore luck | Rich-ore bursts, plus rare tiers on ore, drills and modules that raise the chance; late game | Section 2 turns this into "ore traits". |

---

## 1. Research with a twist

Factorio's research is a fixed tree fed by science packs. Every run is the same, and research is calm. Our game is about luck and nerve, so research should feel like that too.

### Ideas

**A. Data from the edge.** You earn research from the burn itself, not only from a Lab.
- Shipping at high heat pays research points. A close call (shipping above 70% heat) pays the most.
- A meltdown pays a "black box" of research. That fits the lore: the old civilisation learned only by blowing up.
- What it does: every overdrive is also a choice between money and knowledge. A meltdown hurts, but it still moves you forward, which softens the "Destroyed" modules rule.

**B. Drafted tree.** When a research completes, you pick 1 of 3 nodes drawn from the tiered pool, Balatro-style.
- Each run builds a different tree, which suits a roguelite.
- Blueprints from earlier runs add nodes to the pool or let you reroll.
- What it does: no two factories end up the same, and there's a decision at every unlock.

**C. Reverse engineering.** You learn from salvage.
- Wrecked buildings and destroyed modules leave salvage. Feeding salvage to the Lab gives bonus research, or reveals a node.
- What it does: losses turn into progress, and it ties into the blast.

**D. Relic excavation.** The tech lives in ruins on the map.
- To open a node you build out to a ruin and feed it goods until it opens.
- What it does: expansion and research become the same thing. It's bigger to build and belongs with the map and expansion work later.

**E. The Lab demands samples** (one of each tier). This is Factorio's science packs. I left it out on purpose.

### Recommendation: A + B, with C added later

- **Two research sources:**
  - The Lab gives steady points from processed goods (the factory).
  - The engine gives burst points from close calls and meltdowns (the nerve).
- **Unlocks are drafted:** pick 1 of 3 nodes from the current tier.
- **Example:** you ship at 82% heat for 1,200 credits plus 40 research. That fills the bar, and you choose between Fast belt, Coolant jacket and Feed injector.
- **Why both sources:** a player who never takes risks still progresses, slowly, through the Lab. A brave player progresses faster. Neither is required.

---

## 2. Ore traits (late game; your ore-luck idea)

Instead of a plain quality tier (Factorio 2.0 has one), rare ore carries a **trait** that changes the burn. That keeps the luck in our core mechanic.

| Trait | How often | Effect in the engine |
|---|---|---|
| Rich | common rare (~5%) | worth ×2 |
| Lucky | rare (~1.5%) | the next push adds less heat |
| Volatile | rare (~1.5%) | worth ×3, but adds heat when it's eaten |
| Ancient | very rare (~0.3%) | +1 permanent push on the ladder for this burn |

- **Traits survive processing.** A rich iron bar makes a rich gear, and the output takes the best trait among its ingredients. So routing trait items into high-tier recipes is an optimisation puzzle, and splitter filters get a real use.
- **Rich-ore bursts** (your choice): a drill sometimes hits a pocket. For about 20 s its trait chance jumps ×10, and the drill glows so you notice.
- **Raising the chance:**
  - Drill upgrades (prospector drill).
  - A luck module in the engine.
  - Vein quality on the map.
- **No paid randomness:** all of it is earned in the run.
- **When:** after v6. It needs the tree and modules first, so it lands in v7 or later.

---

## 3. Engine progression: stronger engines are hungrier

Your note: "better engine also eat more fuel."

| Engine | Chamber | Ladder | Burn eats | How you get it |
|---|---|---|---|---|
| Mk I (start) | 12 | up to ×15 | 1 item / 1.5 s | start |
| Mk II | 20 | up to ×25 | 1 item / 1.0 s | research node + craft (gears, circuits) |
| Mk III | 32 | up to ×40 | 2 items / 1.0 s | research node + craft (lenses) |

- A higher tier only pays off once your factory can feed it. If you upgrade too early, you flame out on every burn. That's the trap and the lesson.
- **Option:** you can switch the engine back down to an earlier tier at any time, for omens or quotas where a smaller burn is safer.

---

## 4. Modules destroyed on meltdown: keeping it fair

You chose "Destroyed", so a meltdown wipes the modules. Ways to keep that a stake rather than a rage-quit:

- **Salvage:** a destroyed module drops about half its ingredients as salvage. That half can be fed to the Lab (idea C) or used to rebuild the module faster.
- **Visible stake:** the HUD shows "Modules at risk: 2 (worth 380)" during the burn, next to the blast ring. You always know what a push could cost.
- **Pull before pushing (optional):** while the engine is idle, you can unslot modules and keep them safe, but then you burn without their help. That's a real choice.
- Modules are crafted, not bought, so rebuilding them is factory work, not a grind for credits.

---

## 5. Repair: your spec

- **E repairs the nearest wreck**, one per press, with no cooldown, so you can spam it.
- **Full build cost** (no longer 15%).
- **Each wreck shows a label** with its name and cost, for example "Belt 10" or "Assembler 400".
- **The HUD shows the total bill:** "Wrecks: 14, repair all 2,340". If you can't afford everything, you choose what to fix first.
- The walk-past auto-repair from v4 is removed.

---

## Proposed roadmap (pending your playtest of v5)

| Build | Contents |
|---|---|
| **v5.1 (small)** | Repair spec (section 5). Anything your v5 playtest turns up. |
| **v6** | Lab plus data from the edge, the drafted tree (tier 1–2), the first 3 modules (destroyed on meltdown, with salvage), and the "modules at risk" readout |
| v7 | Engine Mk II and Mk III, tier 3, ore traits with rich-ore bursts, bottleneck report |
| v8 | Blueprints carried between runs, relic excavation (map expansion), luck modules |

## Open choices (cards on the board)

1. How research works: twist A+B (recommended), A only, B only, or the plain Lab.
2. Ore traits: traits that change the burn (recommended), plain value tiers, or traits plus value tiers.
3. Can modules be pulled out before a burn to keep them safe?
4. Does the engine tier ladder (Mk I–III, hungrier) look right?

---

## Director's ideas, round 2 (2026-11-29)

Progression map (whiteboard with notes on each stage): https://claude.ai/artifact/RkPF8E8zyAvyNUnrupTFeB

### Research
1. The Lab can work like Factorio's (goods go in).
2. **The Lab also overdrives.** You load it and push it like the engine. Its multiplier at ship gives **Insight**, and Insight is the only currency that buys tech-tree nodes. The goods that go in are fuel, not the score.
3. **Black box:** when a meltdown destroys modules, it ejects black boxes. They are a second, late-game research currency.

### The engine network (mid to late game)
1. The world has many engines (the regional relics) in many sizes.
2. Every successful ship throws out a byproduct, working name **Ember**. The mix of materials in the chamber decides which kind of Ember, and the multiplier decides how much. Finding the best mixes is its own optimisation (it suits the plan's Combo Codex).
3. Higher-tier engines elsewhere on the map need Ember, so the loop continues. At the top, the Grand Engine needs the most complex Ember, fed by many smaller engines.
4. **Auto-overdrive:** a governor you set per engine (push to ×N, ship at X% heat). This is the automation game's answer to the overdrive.
5. **Planned meltdowns:** automating small engines to blow up, for black boxes in bulk.

### Check against the objective (game plan, pillars and guardrails)

| Idea | Fits | Risk, and the fix I suggest |
|---|---|---|
| Lab overdrive gives Insight | Yes. Knowledge as progress is the meta reward the research report recommended, and the core mechanic is reused | Two bets that are too alike can blur. Give the Lab a different tell (sound and light) and smaller stakes |
| Ember from ships | Yes. It rewards shipping well and drives optimisation. It fits "relight the regional relics" | None big. Keep the mix rules discoverable, never random |
| Engine network → Grand Engine | Yes. It is the locked end goal (relight the relics, then the Grand Ignition) given a supply chain | Scope. It needs map expansion, so it's v8+ |
| Auto-overdrive | Yes, for an automation game | It can remove the bet, which is the hook. Fix: automate small engines only, and the Grand Engine is always pushed by hand |
| Planned meltdowns | Partly | If meltdown farming beats shipping, the ship-or-push tension dies. Fix: black boxes pay less per minute than Ember |
| Modules destroyed (earlier answer) | Partly | It conflicts with pillar 3, "the machine is safe, the fuel is at risk". Fix: slotting a module is your opt-in stake, and it drops salvage |
| Starting fully unlocked (current graybox) | **No** | The plan says hand first, automation later, with each unlock a felt jump. The map's Run 1 lane fixes it |

---

## Names: avoiding Factorio's (2026-11-29)

Renamed in the Design Studio's tech tree and rules page (draft V2). The graybox code still uses the old display names; they change when the unlock ladder is built.

| Factorio name | Our name | Why |
|---|---|---|
| Lab | **Archive** | You decode the old civilisation's archive by overdriving it. Fits the lore |
| Research (tech) | **Decoding** | Same reason |
| Logistics / Logistics 2 | **Haulage I / II** | Factorio's exact tech names |
| Assembling machine / Automation | **Fabricator**, **Fabrication I** | Avoids "assembler" |
| Iron gear wheel | **Cog** | |
| Electronic circuit | **Relay** | |
| Modules + module slots | **Fittings** + fitting slots | Factorio's modules are a core system |
| Inserter | **Fitting arm** | Factorio's iconic word |
| Splitter | **Diverter** | Exact Factorio item |
| Underground belt | **Tunnel belt** | Exact Factorio item |
| Fast / Express / Turbo transport belt | **Belt Mk II** | All three tiers are Factorio's |

Kept on purpose:
- **Belt, drill, smelter:** genre words used by every factory game.
- **Engine:** our core identity. Factorio has an "Engine" tech, but ours is the Grand Engine.
- **Lens:** not a Factorio item.
