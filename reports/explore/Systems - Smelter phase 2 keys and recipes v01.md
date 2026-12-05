# Smelter phase 2: keys, the Lab, and recipes v01 (LOCKED)
Systems, Sat 5 Dec. **LOCKED by the director (13:55):** the turret at Factorio's 50 bars, the Charge forge parked for tier 2, research needs a Lab with keys spent per unit. Other ★ picks stand as written unless the playtest says otherwise. These are the answers to Coder 1's phase 2 questions in `reports/Coder - Smelter v02 build.md` (Q4, the cuts, is already OK'd).
- **The basis:** smelter spec v02 rev 4 §9.
- **Mindset:** hard start; the playtest softens. **1 bar per ore everywhere.**
- **Marks:** ★ = my pick. "Plug", "Cam" and "key" are working names; the GM names them.
- **Timing:** Factorio's craft time = **hand time**. The Assembler runs at Factorio's assembler 1 speed 0.5, so its time is **×2**.

## Q1. Plug and Cam
- **They're two new items:** add `OreType.Plug` and `OreType.Cam`. They're made by hand (`Craft.Parts`) **and** in the Assembler (`Assembler.Recipes`), the same as Gear.
- **Plug (tier 0 key)** = **1 Gear + 1 IronBar → 1**: 5 s by hand, 10 s in the Assembler. Open from the start.
  - Factorio's red pack is 1 copper + 1 gear. Ours is iron-only because the start is iron + coal (copper is in ring 1).
- **Cam (tier 1 key)** = **2 Gear + 1 IronBar + 1 CopperBar → 1**: 6 s by hand, 12 s in the Assembler. Unlocked by **Logistics**.
  - **"Arm" in my spec meant the Inserter.** Factorio's green pack is 1 inserter + 1 belt.
  - Buildings aren't items here (they're `Stock` counts), so ★ **I flattened the Cam into their bars:**
    - inserter = 1 gear + 1 iron (+1 copper later);
    - half a belt craft = 0.5 gear + 0.5 iron;
    - total ≈ 5 iron + 1 copper.
  - That means no buildings-as-items plumbing.
  - The other option: a hand-only Cam that eats `Stock[Inserter]` 1 + `Stock[Belt]` 1, with no Assembler recipe.
- **Stack:** 50 per slot, like Gear.

## Q2. The Lab takes keys
- **`Lab.Packs` = { Plug, Cam }.** Gear, bars, Circuit, AuriteCut and Lens are no longer packs.
  - It's fed **by hand** (the held-item click, as today) **and by inserter** (as today, including lab-to-lab passing).
- ★ **`Lab.PerKind` 10 → 20**, so a hand-fed lab runs ~3 min, not ~1.5. That's hard, but not a chore.
- **Research needs a Lab (LOCKED)** (hard; Factorio):
  - keys come only from lab stock, never from your pockets;
  - delete the `Engineer.I.Take` fallback in `Tech.Start`.
  - The Lab is unlocked from the start (Labs tech cut, Q4).
- **How keys are spent:**
  - **Per unit (Factorio; LOCKED).** A tech costing "10 Plug" = 10 units. Each unit eats 1 Plug (+1 Cam if it's a 2-key tech) and takes the unit time. Units pull keys as they start, so a starved lab pauses the research.
  - **Unit time:** col 0 = 5 s, col 1-2 = 10 s, col 3+ = 15 s.
  - **Labs:** each working lab runs units in parallel (Factorio), which replaces `LabBoost` +50%. `lab_cap` 4 stays.
  - ~~Fallback: today's take-all-at-start~~ (not used: per unit is locked).
- **Ember shards** for cols 2+ stay as today. They're not touched here.

## Q3. Recipes (new prices)
**Items:**

| Item | In | Out | Hand | Asm | Unlock |
|---|---|---|---|---|---|
| Iron bar (hand smelt) | 2 iron ore | 1 | 2.5 s | — | start (kept: the pre-engine route; 2:1 is its price) |
| Copper bar (hand smelt) | 2 copper ore | 1 | 2.5 s | — | start |
| **Gear** | **2 IronBar** | 1 | 0.5 s | 1 s | start (was 2 iron + 1 copper, 3 s) |
| **Circuit** | 1 IronBar + 2 CopperBar | 1 | 0.5 s | 1 s | Electronics (was 1 gear + 2 Cu + 1 Fe) |
| **Clip** | 1 IronBar | 1 | 1 s | 2 s | start (LOCKED 1:1) |
| **Plug** | 1 Gear + 1 IronBar | 1 | 5 s | 10 s | start |
| **Cam** | 2 Gear + 1 IronBar + 1 CopperBar | 1 | 6 s | 12 s | Logistics |
| AuriteCut, Lens | as today | | | | tier 2, not re-priced now |

**Buildings (hand craft into `Stock`):**
- ★ **All from bars.** The raw-ore crude recipes go. Before first light, hand-smelt 2 ore → 1 bar.
- **Gear is the base.** Bar totals are in brackets.

| Building | In | Out | Hand | Unlock | Factorio |
|---|---|---|---|---|---|
| **Belt** | 1 Gear + 1 IronBar | **2** (was 10) | 0.5 s | start | transport belt |
| **Inserter** (crude, half speed until Better inserters) | 1 Gear + 1 IronBar [3 Fe] | 1 | 0.5 s | start | burner inserter |
| **Drill** | 3 Gear + 3 IronBar [9 Fe] | 1 | 2 s | start | burner drill (no stone furnace part) |
| **Chest** | 8 IronBar | 1 | 0.5 s | start | iron chest |
| **Wall** | **5 IronBar** | 1 | 0.5 s | start | wall = 5 bricks; no stone, so iron (hard: was 2) |
| **Lab** | 10 Gear + 10 IronBar [30 Fe] | 1 | 2 s | **start** | lab (circuits → iron, since the start has none) |
| **Assembler** | 5 Gear + 9 IronBar + 3 CopperBar [19 Fe 3 Cu] | 1 | 0.5 s | Automation | assembler 1 (3 circuits → 3 copper) |
| **Splitter** | 5 Circuit + 7 IronBar + 2 Gear [16 Fe 10 Cu] | 1 | 1 s | Logistics | splitter (4 belts flattened) |
| **Big drill** | 3 Circuit + 5 Gear + 10 IronBar [23 Fe 6 Cu] | 1 | 2 s | Deep drilling | electric drill |
| **Gun turret** | 10 Gear + 10 CopperBar + 20 IronBar [40 Fe 10 Cu] | 1 | 8 s | Gun turrets | gun turret (LOCKED) |
| Combo arm, Rack, Forge | as today | | | | ours; no Factorio twin |

- **The turret cost is LOCKED at Factorio's 50 bars** (10 Gear + 10 CopperBar + 20 IronBar, 8 s). Fight spec §9 is updated to match (it was 18 Fe + 5 Cu).
- **The `Credits` paths retire under `smelt_on` 1** (there are no ships, so no credits):
  - `BuildCost`, `BuyBuild` and `UpgCost` go.
  - `UnitValue` (repairs) = the recipe's bar count.

**Tech costs in keys (after the Q4 cuts; `techs.csv` `parts` column):**

| Col | Tech | Keys | Note |
|---|---|---|---|
| 0 | Better belts / inserters / drills | 10 Plug each | |
| 0 | **Slot 2** (was Batch queue I) | 25 Plug | |
| 1 | Automation | 10 Plug | Assembler + the Gear/Plug/Clip asm recipes |
| 1 | Gun turrets | 20 Plug (LOCKED) | requires inserters (Labs is cut) |
| 1 | Logistics | 75 Plug | splitter + **the Cam recipe** |
| 1 | **Long burn I** (was Refining I) | 50 Plug | Refining is dead (1 bar per ore), so its spots carry Long burn |
| 1 | **Slot 3** (was Fast smelting I) | 75 Plug + 50 Cam | requires slot 2 + Logistics |
| 2 | Electronics | 30 Plug | circuit recipe |
| 2 | Lab speed I | 50 Plug + 25 Cam | now +1 parallel unit per lab (or LabBoost 0.75 on the fallback) |
| 2 | Deep drilling | 50 Plug + 50 Cam | |
| 2 | Fast belts | 100 Plug + 100 Cam | |
| 2 | Engine tolerance I | 75 Plug + 50 Cam | stress ×0.85 |
| 3 | **Long burn II** (was Refining II) | 75 Plug + 50 Cam | |
| 3 | Fast hands | 100 Plug + 100 Cam | |
| 3 | Engine tolerance II | 100 Plug + 100 Cam | |
| 3 | **Slot 4** (was Engine capacity III's spot) | 150 Plug + 150 Cam | |
| 4 | **Long burn III** (was Refining III) | 100 Plug + 100 Cam | |
| 4-5 | Optics, Engine tolerance III | 150 Plug + 150 Cam + their parts + embers as today | a tier-2 key comes later |
| 5 | Charge forge | **Parked for tier 2 (LOCKED)**: hidden from the M1 tree; the row stays in techs.csv, switched off | |

**Pace check (1 slot, 15 bars/min at 100%):**
- A Plug = 3 iron bars, so Automation (10 Plug) = 30 bars ≈ 2-3 min of a hard-pushed engine. The Lab is another 30.
- **Slot 2 (25 Plug = 75 bars)** lands ~12-15 min if the player pushes. That's the spec's target.
- **The bot check:** Automation by ~20 min and slot 2 by ~15 min (in either order). Halve the key counts only if bot 20 misses those.

## World rules check
- **Co-op:** crafting, the Lab feed and research are `Cmd`s. Keys are plain items. The labs and the research queue are host state. Pass.
- **Rule 5:** n/a (no raider or heat change).
- **Rule 6:** n/a (the stage quota is unchanged: bars ÷ 3).
- **Player words:** "key", "Plug" and "Cam" are working names for the GM. No casino words. Pass.
- **Rules 1-4:** n/a.
