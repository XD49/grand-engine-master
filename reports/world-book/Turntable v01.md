# The Turntable v01: the Master's hands (the building that replaces the inserter)

**Grand Mechanist, 2026-12-04.**
- **The director has DECIDED** that the Turntable **replaces the inserter completely**: *"we remove the inserter away at all, so we don't have to have the same image as factorial."*
  - Options A–D in `explore/GM - Inserter options v01.md` (Jib, Ram, Wheel, Nodder) are **dropped**. They stay as history.
- The name **"Turntable"** is **SIGNED 12-04** (director: *"I like the word turntable"*). **No Thai name**: English everywhere. The formal trademark check is OPEN, with the director's trademark call (alongside G4).
- The numbers are Systems' (12-04). The collision rules are Systems' to solve (open, below).

## 1. What it is
- **The building:** a squat steel post carrying a **closed ring with 6 sockets** that turns flat and never stops.
- **How it moves items:** tongs hang from the sockets. A tong grips an item on one side, rides round, and lets go on the far side (180°) or on a neighbouring side (90°).
- **Its footprint:** **1×1** (Systems rules v01, office/systems 5ba132ad). The closed rim stays **inside its own tile** (radius ~0.45 tile). At the grab and drop stations only, a tong reaches out on a **short hinged finger** to the neighbour tile's centre, then folds back. **That is the overhang:** the Master's hands reach; the ring never leaves its tile.
- **Neighbours mesh like gears:** one global turn, with alternate tiles turning the other way (checkerboard) and odd tiles' sockets offset 30°. A full row of Turntables reads as a gear train with tongs for teeth.
- **The upgrade steps:** they add tongs to empty sockets: **2 → 3 → 6**, always evenly spaced (fixed sockets 0,3 / 0,2,4 / all).
  - 2 tongs sit in opposite sockets; 3 sit in every other socket.
  - **It never shows 4 or 8 tongs:** four arms round a hub is the Turn, and the Turn stays Ancient.

| Step | Tongs | Seconds per item | Note |
|---|---|---|---|
| Crude (start, hand-made) | 2 | 1.8 (3.6 s turn) | Same as today's crude inserter |
| Basic: **Oiled bearings** | 2 | 0.9 | Same as today's inserter |
| **Third tong** (new node) | 3 | 0.6 | |
| **Full ring** | 6 | 0.3 | Capped at the belt lane rate; bot bench before the director signs (Systems flag) |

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
1. **Collisions: SOLVED by Systems** (rules v01): the rim stays in its own tile, hinged fingers reach out, and neighbours gear-sync. That matches GM's look preference. **Confirmed working in play** (office/systems 724b66c2): no jams, because direction comes from the tile colour. Hard limits for Art: **rim radius ≤ 0.5 m** (target 0.45), **tong head ≤ 0.25 m wide**.
2. **Grab head numbers** for moving stacks of items with tongs: Systems.
3. **The Lexicon / 06 - Names.md:** filed as SIGNED 12-04.

## 7. GM calls on Systems' Turntable rules v01 (12-04)
- **The rim stays in its tile, with hinged fingers: YES.** It reads better than a big ring: the tongs reaching out is the "hands" moment.
- **Research node names (PROPOSED, engine words):** **Oiled bearings** (basic), **Third tong** (new), **Full ring** (was Fast hands). The node names are kept; the combo arm keeps its own ×1.4.
- **Lexicon entry (to add when the director signs the name):**
  > *Turntable:* the Master's hands. A closed six-socket ring turning level on a squat post. Its tongs reach out to take from the tile behind and give to the tile ahead or beside. Copied from the fallen Governor's ring. On screen: Turntable, tongs, sockets. Never "wheel" or "spin".
- **A "low part" in the bar shelf bay:** YES on the look side. The peak, tongs included, stays ≤1.6 m (the same eye-line rule as the old inserter), and the rim stays inside its tile. **LD confirms** that the code's low-part height threshold is ≥ that.
- **Tutorial line:** YES, "Put a turntable beside the ore tray". The hint "PUT AN INSERTER BETWEEN" → **"PUT A TURNTABLE BETWEEN"**.

## 8. Director 12-04 (via OL): two open items
- **The turn direction is the director's pick:** Art 3D mocks up both meshing (opposite turns) and all-same-direction. GM reviews both; GM's reading is advice only.
- **Numbers are Factorio-referenced for now:** a fixed turn (OL sketch 2.5 s) with tiers from adding tongs. Systems is re-checking, and that may change the tier table in §1.
- **A 1-tong Crude tier is OK** with every rule (never 4 still holds). **GM look call:** Crude = 1 tong plus a plain bolted **counterweight block in the opposite socket**. It keeps the Governor's balance and reads hand-made; the next tier swaps the weight for a second tong. The tong steps would be 1 (+ weight) → 2 → 3 → 6.

## 9. Systems rules v02 (office/systems 94925bf5) + GM names, 12-04
- **Numbers (now Factorio-referenced):** a fixed 2.5 s turn. Tongs 1 (+ counterweight) / 2 / 3 / 6 = **0.4 / 0.8 / 1.2 / 2.4 items per second**. This replaces the §1 table.
- **Research names (GM, PROPOSED):**
  - **Second tong** (replaces "Oiled bearings", which no longer fits a fixed turn);
  - **Third tong**;
  - **Full ring**;
  - **Wide tongs** (T6: each tong carries 2; the jaws are visibly wider, with two cradles).
  - The tier ladder reads plainly in tongs: Crude, Second, Third, Full ring, Wide.
- **Same-direction version:** legal only with a smaller ring (rim ~0.35 m, tong tips ≤0.39 m, separate discs). Art 3D mocks up both versions; the director picks. GM reviews both.
