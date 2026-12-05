# Belt levels v01: belts at different heights (Systems, explore)
office-Systems, 2026-12-04. **REPLACED (director, 2026-12-06):** the Belt Tunnel (underground belt) in "Systems Designer - Fuel tiers and freeze rule v04.md" replaces this bridge proposal. Kept for the record.

**Today (51149aa):** the grid is flat. There's one building per tile, and no bridges or underground belts (BKind has Belt and Splitter only). So a full second level is a big change, touching the grid, saves, building placement, walk paths, raiders and bots.

## Systems' proposal: a 2-level bridge, not a second floor
**The goal is the one real use:** a belt crossing over another belt or a row (what Factorio's underground belt does).

| Rule | Value | Why |
|---|---|---|
| **Levels** | **2: the ground, and one raised deck** | A third level adds nothing a second bridge can't do, and it hides the build view |
| **The bridge piece** | **A lift tile at each end** (a bucket lift up and down, 1 tile each), plus a deck span between them | The grid stays flat: **only the two end tiles are taken**, and the tiles under the span stay free to build on |
| **The span** | **1–5 tiles of gap** (`belt_bridge_span_max` 5) | Like Factorio's yellow underground (4 tiles). Long enough to cross a 3-wide row plus margins |
| **Deck height** | **2.2 m clear** | The player (1.8 m) and raiders walk under. It clears the Turntable (1.36 m peak) and walls |
| **No ramps** | A lift, not a slope | Climbing 2.2 m in 1 tile would be a 65° ramp, and a 3-tile ramp eats 3 tiles at each end. The lift is 1 tile and reads as engine-works |
| **Speed** | Same as the belt it's built from (crude / basic) | Nothing new to balance |
| **What it may pass over** | Belts, Turntables, walls, empty tiles | **Not over machines** (their heights vary, and the drill and smelter tops matter for the view). Easy to relax later |

## The Turntable and the deck
- **The Turntable grabs and drops on the ground only.** Its tongs work at hopper height (~0.9 m), not 2.2 m.
- **It may grab from a lift tile's ground side** (the "down" end delivers onto the ground, like a belt end). It never reaches the deck.
- This keeps the gear-sync and mesh rules unchanged.

## Build view and colliders
- **Build view:** the camera is 35° down, so a 2.2 m deck hides about 3.1 m (3 tiles) of ground behind it. **It uses the same occlusion fade as the engine body** (Engine v03): the deck goes see-through while the cursor or player is behind it. No new system.
- **Placing:** you place the up lift, then the down lift. A ghost line shows the span and turns red past 5 tiles, or over a machine.
- **Colliders:**
  - The lift tiles are solid (1 × 1, like a machine).
  - The deck has **no collider below 2.2 m**, so the player walks under. The player can't climb it (no jump; the deck is above the 0.35 m step).
  - Raiders treat the lift tiles as a wall-like obstacle they can bite. The deck is out of their reach.
- **Saves and network:** one new building kind (the lift), with a link to its partner tile. The place command carries both ends.

## Cost
- **Code: medium.**
  - one new building kind with paired ends;
  - an item handoff between the two lifts (a timed transit, like a long belt; it can be sim-only, with no deck tiles in the grid);
  - the ghost and placing tool;
  - bots learn to use it later, or never.
- **Art:** the lift tile, a deck span module (tiling), and fade-ready materials.
- **Tutorial:** none in hour 1. It unlocks as a later research step (Systems suggests T4, with the splitter).

## Knobs
`belt_bridge_span_max` 5 · `belt_bridge_deck_m` 2.2 · `belt_bridge_over` = belt, turntable, wall, empty · `belt_bridge_unlock` T4

**For the director:**
- 2 levels via a lift-and-span bridge (Systems' pick), rather than a free second floor? A free floor costs much more in code and in the build view.
