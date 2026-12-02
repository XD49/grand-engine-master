# GM: lore-accurate engine details (for Art's texture sheets)
Grand Mechanist, 2026-12-01. Art asked before painting more engine detail sheets; the director doubts the current details are lore-accurate (`Art - PS2 big-object texture test.png`). **Draft to agree with Art.** The shape is not set yet (it waits for the mouth play test); this list is about **surfaces**, so it holds for any layout.
Sources: Lore whole picture v0 (culture A + C locked), Style Guide §4, Grand Engine design v1 §1.

## The rules (why things look the way they do)
1. **Every mark is engine knowledge.** The Ancients wrote in **timing marks** (culture C): dots, notches, tick rings, the 1-3-4-2 dot row, and the four-stroke glyph. **No letters, no generic fantasy runes, no faces or figures.** A priest was a mechanic, so their holy art is a service manual.
2. **Three core symbols only:** the **plus** (four arms = the Grand Engine and its god), the **1-3-4-2 dot row** (the prayer), and the **four-stroke glyph** (four panels: intake, squeeze, fire, breathe).
3. **Two makers, two looks.** **Ancient** = carved stone, cast bronze-brass, circles and plus signs, precise and symmetric. **Player-made** = bolted steel plates, rough welds, boxes. Never mix them on one part, so a player can tell what is old and what they added.
4. **Marks tell you about the machine.** Whatever is carved next to a working part says what that part does (a tick ring around a flywheel = its timing marks). The details teach the engine.
5. **The four steps are the four strokes**, so each step has its own band motif (below). Climbing the pyramid reads the cycle from bottom to top.

## By part
| Part | Detail | Made how | Why (lore) | State: ruin → restored |
|---|---|---|---|---|
| **Step 1 (intake)** wall | A frieze of **open-valve marks** (a dot over an open notch), repeated; **feed mouths** framed by a carved ring | carved | The intake stroke: the god breathes in. The mouths are where the offering goes in | Cracked, frost in the grooves → clean, the ring around a live mouth faintly lit |
| **Step 2 (compression)** | **Closed-valve marks** (dot over a closed bar); stone courses get tighter and smaller | carved | Squeeze: the stone itself "compresses" | Cracked → clean |
| **Step 3 (power)** | The **1-3-4-2 dot row**, big, along the whole face; **iron clamps** across the joints | carved + cast iron clamps | The power stroke: the prayer is spoken here; the clamps hold the stone against the god's force | Dots dark → **dots light in firing order** when that side runs (light from the top) |
| **Step 4 (exhaust)** | **Vent slots** in a row (real openings, painted dark) with soot streaks going up | carved openings + soot in the texture | Heat leaves the top (the steps are how it cools) | Frost-choked → open, soot fresh, heat shimmer |
| **Step edges / stairs** | A **tick ring line** along each edge, like the edge of a dial | carved | The steps are a dial you climb | Chipped → clean |
| **Corner towers** | Round like a bore (culture A); **iron bands** = cylinder liner rings; one **louvre vent** high up; the tower's **order mark** (the plus with one arm filled in for its side) | stone + cast iron bands | The guardian orders' watch towers, each also its side's great exhaust | Broken stub → whole, top lit |
| **Apex crown** | See below: **the Governor** | cast brass and iron | The top element the director wants detailed | Fallen in pieces at the north foot → back on and spinning |
| **Flywheel** | A **tick ring of 16 marks** on the rim (16 fires) with **one big TDC notch**; brass spokes | cast | Timing marks: how a mechanic reads the engine | Rusted, frosted → bright rim edge where it rubs |
| **Flywheel bay walls** | **Rub marks** and a scraped arc; bronze guard rails | carved + wear | The wheel's path | — |
| **Cylinder blocks / arms** | **Cylinder numbers as dots** (1 to 4 dots per block); bolted head plates; drip stains under the heads | cast iron + dots | Each arm is a "verse" of four | Frosted → oily and warm |
| **Casting Wheel (Offering Wheel)** | Each mould stamped with **the plus**; a **pour lip** with spill stains; a tick ring on the hub | cast bronze | Each bar is an offering, so it carries the god's sign | — (restored with its side) |
| **Tray(s)** | Plain brass tray, plus-stamped corners | cast | The offering plate | — |
| **Lever box** | **Rev dial with tick rings** (the HUD dial copies it); the four-stroke glyph on the shift gate; **worn bright** brass where hands go | cast brass, player wear | The priest's station: the HUD is the Ancients' script | — |
| **Player-added parts** (belts, inserters, chutes, the Bar chute tech) | Bolted steel plates, rough welds, stencilled hazard stripes, **no script** | bolted | New and crude: the Master's own work, not the Ancients' | — |

## The crown: the Governor (proposal for Art)
- **What:** a **flyball governor**, the real engine part that holds speed steady: two (here four, one per side) heavy brass balls on arms around a spindle, spinning faster as the engine revs.
- **Why it's the crown:** the Ancients made the part that *keeps the god in balance* the holiest. The Great Burnout happened because they overrode the governor (they pushed past the redline), so the cap thrown down was the governor itself. **Putting it back on is putting the balance back.**
- **In play:** it spins at the engine's speed, the balls fly outward at high rev, and **the beam fires up through its spindle** when a ship goes. You can read the engine's speed from anywhere in the base.
- **Detail sheet:** the most detailed sheet (as Art planned): tick rings on the collar, the 1-3-4-2 dots on the spindle base, the four balls each stamped with its side's order mark.

## Do not use
Letters or alphabets; fantasy runes; skulls, faces, statues of people; gothic arches and pointed windows (it reads as a cathedral, which the director rejected); Egyptian or Mayan copies; chains as decoration; gold (use brass and bronze); a glow from below (rejected).

## Questions for Art
1. Are the four step motifs (open valve, closed valve, dot row, vents) readable at 128 px/m from the factory camera, or should only step 3's dot row carry the script?
2. Can the dot row light dot by dot in firing order with the glow atlas (one emissive strip per side)?
3. Does the Governor crown work as the apex in the far side view and keep the pyramid silhouette?

## Art's 7 questions (art-ps2-try round 8), GM answers
| # | Art's draft | GM | Answer |
|---|---|---|---|
| 1 | Firing-order script only, replacing the v13 runes; a frieze band or only the dial and doors? | **Keep** | Both: each step gets its band under the cornice (step motifs above), step 3's big 1-3-4-2 dot row is the main one, plus the dial and doors. If it's too busy at 128 px/m, keep only step 3, the doors and the dial. |
| 2 | Ashlar in 0.5 m courses, a heavier plinth course; do courses count strokes? | **Keep + change** | Courses get **shorter going up** (compression: the stone squeezes). One small dot every 4th block on the plinth course only (the stroke count); nothing on the other courses. |
| 3 | Iron clamps with 2 rivets, riveted tower bands; iron, steel, or brass/bronze? | **Change** | **Cast iron** for structure (clamps, tower bands = liner rings), mid grey, not near-black. **Brass/bronze** for the holy and working parts (dial, lever box, Casting Wheel moulds, tray, the Governor crown). **Bolted steel** = the player's own parts only. |
| 4 | Round seal-door with a toothed ring frame instead of a square iron door? | **Keep** | Yes: culture B for doors. Its lock is the 1-3-4-2 dots on the ring, with a plus at the centre. |
| 5 | Louvres under tower caps; drain slots at the plinth? | **Keep + change** | Louvres yes. Drains become **coolant drains**: the temple was cooled with the God Engines' coolant (the world's water), so pale-green stains and white salt crust run from each drain (matches the environment doc). |
| 6 | One guardian plate per side; which mark? | **Change** | The **plus with that side's arm filled in**, plus that side's number in dots. **South 1, east 3, north 4, west 2**, so waking the sides in play order follows the firing order 1-3-4-2 (the lore easter egg). |
| 7 | Frost, soot, rain streaks; anything lore-specific? | **Keep + add** | Add **over-rev burn scars**: heat-blued, cracked stone in rays around the tower tops and the apex (the Burnout blew out of the top); **impact marks** where the cap pieces fell on the north foot; frost thicker on the north (shade). Restored quarters: fresh soot, no frost, oil drips under the heads. Nothing burns from below. |

## Agreed with Art (2026-12-02)
- Art agrees with the list as written; it's in `Art - PS2 texture test round 2.png` (SE corner).
- Readability: from the iso camera only step 3's 1-3-4-2 row and step 4's vents read; the step 1–2 valve marks are a fine secondary band. All four stay, with step 3 as the main one.
- Glow: one emissive strip per side with a per-dot index; the shader lights index ≤ firing phase (Coder, later; no extra draw calls).
- Governor crown: tested in the shape step (after the play test). Keep the arms short and the spindle tall so the tip stays a point (GM agrees).
- Still to show: north frost, impact marks at the north foot, fresh soot and oil on restored quarters (needs a north view).

## The four-stroke glyph reads clockwise (GM, 2026-12-02, for the lever box glyphs v03)
- 2×2 panels, **clockwise from top left**: intake (down chevron) TL → squeeze (two bars) TR → **power (filled) BR** → breathe (up chevron) BL, then back to intake. It's a cycle, so it turns like the crank; breathe sits next to intake, where the next cycle starts.
- This applies everywhere the glyph appears (lever box, the Inspection Port grate, the board symbol).
