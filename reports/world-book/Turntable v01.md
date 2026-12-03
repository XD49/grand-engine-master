# The Turntable v01: the Master's hands (the building that replaces the inserter)

**Grand Mechanist, 2026-12-04.**
- **The director has DECIDED** that the Turntable **replaces the inserter completely**: *"we remove the inserter away at all, so we don't have to have the same image as factorial."*
  - Options A–D in `explore/GM - Inserter options v01.md` (Jib, Ram, Wheel, Nodder) are **dropped**. They stay as history.
- The name **"Turntable"** is GM's, PROPOSED; Systems agreed.
- The numbers are Systems' (12-04). The collision rules are Systems' to solve (open, below).

## 1. What it is
- **The building:** a squat steel post carrying a **closed ring with 6 sockets** that turns flat and never stops.
- **How it moves items:** tongs hang from the sockets. A tong grips an item on one side, rides round, and lets go on the far side (180°) or on a neighbouring side (90°).
- **Its footprint:** **1×1**. The ring overhangs onto the neighbouring tiles, the way a crane's swing would.
- **The upgrade steps:** they add tongs to empty sockets: **2 → 3 → 6**, always evenly spaced.
  - 2 tongs sit in opposite sockets; 3 sit in every other socket.
  - **It never shows 4 or 8 tongs:** four arms round a hub is the Turn, and the Turn stays Ancient.

| Step | Tongs | Seconds per item | Note |
|---|---|---|---|
| Base | 2 | 0.9 | Same as today's inserter |
| Upgrade 1 | 3 | 0.6 | |
| Upgrade 2 | 6 | 0.3 | Capped at the belt lane rate |

- **Systems knobs:**

| Knob | Value |
|---|---|
| `turntable_turn_s` | 1.8 |
| `turntable_tongs` | 2 / 3 / 6 |
| `turntable_sockets` | 6 |
| `turntable_rate_cap` | the belt lane rate |
| `turntable_drop_angle` | 90 / 180 |

## 2. Lore: the Master copied the Governor
- **The Governor** is the engine's crown: the balance that the crown keepers tended. It lies in pieces at the north foot, thrown down in the Burnout.
  - Among those pieces is its **ring of fly-weights on a flat collar**, built to turn level forever and keep the god steady.
- **What the Master learned from it:** he studied the fallen ring and learned the god's oldest trick. *A thing that turns steadily, without stopping, never needs to be told when to move.*
  - His Turntable is that ring made small and given hands. **The god's crown kept the balance; the Master's turntables keep the flow.**
- **The player meets the grandfather late.** At the 4th face the crown is lifted back and spins up (Rebuild sequence v02 §C). For the first time the player sees the thing every Turntable in the factory copied, turning at full size on the god's head.
- **The crowd:** the Ancients needed about fifty people per shift (Lore note: how the Ancients worked the engine). The Master has belts as his feeding lines and Turntables as his takers. *The factory is the Master's crowd.*
- **The name:** "Turntable" is a railway engine word, the place where an engine is turned. It shares its first syllable with the Turn on purpose: the Master's work echoes the god's. **It never shares the Turn's shape:** the ring is always closed, with 6 sockets, and has no open arcs.

## 3. Look (the Master's language)
- **Material and fixings:** forged grey steel, bolted; the stripe only at the pinch point where a tong meets the belt.
- **Never Ancient:** no bronze, no carved marks, no tick rings.
- **The post:** squat, with a bolted gear box on top. The ring hub sits at ~1.2 m, so the carried ore clears the 0.92 m hopper rim (Art 3D, 12-04). The highest point, tongs included, stays **≤ 1.6 m** (below the Master's eye).
- **The ring:** **6 open spokes** to a closed rim, never a solid disc, so the belt and items show from the build-view camera. Empty sockets show as bare bolted lugs.
- **The tongs:** they hang on short drop rods, close at the in-side, ride round, and open at the out-side.
- **Motion:** a steady, slow, level turn. In a yard full of them, they all turn together, like a works floor.

## 4. Words
- **On screen:** "Turntable", "tongs" and "sockets".
- **Never in player text:** "wheel" or "spin". They read as casino words (Systems flag 12-04).
- **Kept:** "arm" stays lore-only for the engine's four arms (DECIDED of-gm-names-3).

## 5. What this replaces (updated 12-04)
- **The Jib as inserter is gone.** The **Ancient swing crane** stays in the towers (Rebuild sequence v02). It is now purely Ancient, with no Master copy, so its design is free of any "rhyme with the Jib" rule.
- **The upgrade for moving stacks of items:**
  - "Grab head: jibs hand over stacks" now reads "Grab head: Turntables hand over stacks".
  - The DRAFT "Quick jib" tier is replaced by the tong steps.
- **Pages updated today:**
  - Look brief v03 (the "copy an Ancient idea" example);
  - Rebuild sequence v02 (why a crane; the crane's look);
  - Lore note: how the Ancients worked the engine v01 §4;
  - Logistics concepts v01 (a superseded banner, plus the inserter and Running gear rows);
  - Factory and raid v01;
  - Progression board v01;
  - Structure notes v01;
  - Inserter options v01 (a DECIDED banner).
  - Older versions (Look brief v01/v02, Rebuild sequence v01) stay as history.

## 6. Open (flagged, not fixed)
1. **Collisions from the overhanging ring** (GM's look preference: gear-sync, with neighbours phase-locked, turning opposite ways and their tongs offset so they never meet; no height stagger, which would break the 1.6 m line and clutter the yard) (two Turntables side by side, a Turntable next to a wall or a machine): Systems is solving this.
2. **Grab head numbers** for moving stacks of items with tongs: Systems.
3. **The Lexicon / 06 - Names.md:** add "Turntable" when the director signs the name. Until then it is PROPOSED.
