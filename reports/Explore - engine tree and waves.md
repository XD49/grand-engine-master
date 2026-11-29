# Explore: the Engine tree (D + E) and enemy waves

Date: 2026-11-30. The director wants an Engine skill tree that makes the engine more and more powerful, and is curious about enemy waves the engine fights back against. These are ideas to choose from, not decisions.

## 1. The Engine tree

The idea is to merge D (prestige) and E (engine level) into one thing: **the engine levels up from the bars it smelts, and each level gives a point for the Engine tree.** Today's research tree stays the *factory* tree, paid in parts. The Engine tree is the engine's own tree, paid in levels, so the two never compete for the same bars (that competition caused the v7.2 research drought).

**Engine XP.** Every smelted bar gives XP equal to its value. A level bar under the ENGINE panel is always filling: the incremental "number always going up", sitting on our main character. Each level gives a big pop and a point.

### Three possible shapes

| Shape | How it plays | Good | Risk |
|---|---|---|---|
| **1. Run tree** (resets each run) | Levels in this run buy nodes; a new run starts at level 1 | Pure roguelite: every run builds a different engine | Nothing carries over, so no "next run is faster" |
| **2. Permanent tree** (prestige) | At run end, lifetime bars become **Engine Cores**; Cores buy permanent nodes | The classic incremental prestige climb | Early runs feel weak; can grind the skill out of the game |
| **3. Both (recommended)** | Run levels buy run nodes (big, build-defining). Run end gives a few Cores for a small permanent "Relic" layer: start with +1 point, unlock new branches, start warm | Each run differs *and* the next one climbs faster | Two currencies to explain; keep the permanent layer small |

### Branches (draft)

- **Forge** (more bars): +1 queue, smelting +25%, hot bonus cap +30% → +60%, bars from the same ore, a 4th fire tier "White heat" at 8 perfect.
- **Furnace** (the burn, "master of the engine"): wider perfect window, the streak survives one short shift, perfect in the red pays ember ×2, a vent keeps the streak.
- **Heart** (engine safety): integrity, meltdown blast smaller, the limit hides further past the grace.
- **Ward** (defence, only if we do waves, below).

**Pillar check:** the Furnace branch must stay the best branch for a skilled player. Nodes should amplify good shifts ("perfect gives more"), never replace them ("auto-perfect").

## 2. Enemy waves: the engine fights back

Lore fit: the engine is the relic of a dead civilisation. Every burn sends heat across the land, and heat wakes things in the old craters: **ash crawlers / slag-born**. They come for the heat source and chew through belts and drills on the way. That gives the game the **urgency** it lacks (`Brainstorm - urgency and end goal.md`, section 7): you can't just stand and overdrive forever.

### How the engine attacks back (each tied to the burn)

| Idea | How it works | Pillar fit |
|---|---|---|
| **Shockwave on ship** | Shipping sends a ring out from the engine. Damage = multiplier; fire tier = bigger ring | Strong: a good burn *is* the defence |
| **Shift bolts** | Each perfect shift fires a bolt at the nearest enemy; on fire = 2 bolts | Strong: skill moment = attack moment |
| **Vent blast** | V (vent) pushes enemies back and burns them | Good: vents get a second use |
| **Power-field turrets** | Flame turrets work only inside the engine's power field (already in the game) and fire harder at higher power | OK: factory defence that still points at the engine |
| **Meltdown nuke** | A meltdown wipes every enemy in the blast, plus your buildings | Spicy: the risk becomes a desperate last move |
| **Hand defence** | Early on the engineer swings a wrench (hand first, automation later) | Good: matches the pillar |

### How waves are timed (honest tells)

- A visible **heat meter**: bigger burns and the red zone fill it faster. When it's full, a wave comes from a marked crater, and you see it coming 30 s ahead.
- Waves target the nearest buildings, then the engine. Wrecked buildings leave ghosts to repair (already planned in the blast design).

### Scope and risk

This is the **biggest change since v6**: enemies, health, pathing, combat feel, waves, rebuild. It can pull the game into tower defence and away from the burn. Recommended path:

1. v7.4: A + B + C (in progress).
2. v7.5: **Engine XP + level bar + Engine tree, shape 3** (Forge, Furnace, Heart). No enemies yet.
3. v8 graybox: **one wave type** (slow crawlers) + **Shockwave on ship** + **Shift bolts** only. Bot and playtest it. Then decide whether waves stay.
