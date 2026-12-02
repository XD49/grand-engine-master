# UI Designer: hotbar icon set v1 and building state icons

UI Designer, 2026-12-02.

**Files:**
- Picture: `reports/board/img/UI Designer - Hotbar icon set v1.png`
- Script: `tools/ui-mockups/icons.py`. The SVG paths in it are the drafts.

**Folded in from the HUD research:**
- Proposal 1: a faded icon stays in the slot when you run out.
- Proposal 3: building state icons, as a list for Art. The Lead routes it.

## 1. The set: all 13 placeable kinds (`GameState.BKind`)

| Family (accent) | Icons |
|---|---|
| **move** (brass) | Belt, Splitter, Inserter, Combo arm |
| **store** (brass) | Chest, Rack |
| **mine** (steel) | Drill, Big drill |
| **heat** (ember) | Smelter, Forge |
| **make** (brass) | Assembler |
| **learn** (top-blue) | Lab |
| **guard** (steel) | Wall |

Rules:
- **Silhouette first.** Each icon reads as a shape at 32 px before its colour does. It is drawn at 64 px, shown at 44 px in the 68 px slot, and checked at 32 px for the laptop.
- **Line and colour:** bone line art (4 px at 64) on a steel_lo body, plus **one accent** in the family colour. No text in icons.
- **Shape language (Style Guide):** the player's builds are boxes. Circles appear only for the engine and the Lab's lens.
- **Red is never used in hotbar icons** (red = danger).
- **The drafts are mine; Art owns the final line and texture.**
  - Art can redraw them in the PS2 look.
  - Art should keep the silhouettes and the family colours so the hotbar stays readable.
  - Inserter and Combo arm are close: the Combo arm has two joints and a wider claw. Art may want a stronger difference.
- **Names:** the names are today's code names. The GM may rename some (e.g. "Combo arm", "Rack"). The icons don't depend on the names.

## 2. Slot states (adds to the HUD v1 build spec, section 1)

| State | Look |
|---|---|
| Normal | icon at 100%, count bottom right (18 px bold, bone) |
| Picked | 3 px brass border, lifted 6 px |
| **Ran out (proposal 1)** | **the slot keeps its item.** The icon shows at 35%, and the count "0" is in steel_hi. Pressing the slot's key shows **"TAB  Craft more"** in the prompt band for 2 s. The layout never shuffles |
| Locked | haze fill, key number only, no icon (no spoilers; the tutorial shows unlocked items only, as today) |
| New unlock | white-heat glow pulse (today's `Tutorial.Glow`) |

- **Today's code mostly does "ran out" already:** `Slot(..., dim)` dims when `GameState.Stock == 0`, and `Quick.Slot` keeps the kind.
- **The Coder adds:**
  - the 35% value
  - the steel "0"
  - the prompt on press. Today, pressing an unlocked slot with 0 in stock picks the item, but there is nothing to place and nothing says why.

## 3. Building state icons (proposal 3): the list for Art, via the Lead
These are shown over a building in the world, one icon per building. **The worst state wins.**

| # (priority) | State | When (code) | Colour | Draft shape |
|---|---|---|---|---|
| 1 | **Damaged** | hit by raiders (fight) | danger red | a warning triangle with a crack |
| 2 | **No power** | the building needs power and `Power.Level` is too low, or `Power.Blackout` | amber | a crossed-out spark |
| 3 | **No fuel** | the Smelter or Forge has no fuel | cold blue | a frost flake: cold means starving, the same as the frost ring |
| 4 | **No input** | an inserter has nothing to grab, or a machine has no ore or bars | amber | an empty hopper |
| 5 | **Output full** | the drill buffer is full, or a machine's output is blocked | white-heat | a stacked plate, the same idea as the FULL stamp |

**Placement and behaviour:**
- 1.2 m above the building, about 0.5 m across.
- Slow pulse (1 s period).
- Shown only while the problem lasts.
- Hidden in fight mode, except Damaged.

**Two rules come with it:**
1. **A grace delay.** A state must last 1.5 s before its icon shows. Otherwise every inserter flickers "no input" between items.
2. **The Alt hold (proposal 2) also shows these**, if the director approves it.

**For Art:** these are draft shapes only.
- Art may make them as bolted square plates, since they sit on the player's machines.
- Keep the five colours and the priority order.
- Size: 64 px icons, the same line weight as the hotbar set.

**For the Coder (after Art):**
- A world-space billboard per building.
- The states come from fields the buildings already have (buffer counts, power, fuel).
- The priority order and the 1.5 s grace live in one place.

## 4. M1 card (2026-12-02, late)
Picture: `reports/board/img/UI Designer - Hotbar icons M1 card.png` (script `tools/ui-mockups/icons2.py`).
- **The set for M1 has 11 icons.** The Rack and the Combo arm are out, since the burn card hand is gone and combos are parked.
- **Card question: how are the slots finished?**
  - **A (recommended): flat steel slots, as locked in HUD v1.** The Coder ships the drafts as 64 px PNGs now, and Art redraws them in the PS2 look later.
  - **B: bolted brass-rim plates.** These are closer to the forged world, but noisier at the screen edge, and the bolts crowd the key number and the count.
