# GM: Rare ore rings and the train ride v01

**Grand Mechanist, 2026-12-03.** This answers two director questions in chat.
- Rare ore should be far out, not near, so the player has to go out and find it. It can sit in different rings: some nearby, some further.
- How far does a train ride into the Deep need to be for us to feel it? Can Unity do it? Talk with the Home Lead.

**PROPOSED.** Distances are first guesses for Systems, LD and the Home Lead to check.

## 1. Rare ore in rings (uses the DECIDED regions)
The regions are already decided (12-03): **Home, the Outskirts, the Wilds, the Deep**, then the Cold Smoke. The rare ore follows them: **the further out, the richer.**

| Ring | Rough distance from the engine | Rare ore | Getting there | Danger |
|---|---|---|---|---|
| **Home** (the warm ring) | 0 to ~0.1 km | **None.** Iron, copper, coal only | On foot | Base raids |
| **The Outskirts** | ~0.2 to 0.6 km | **Thin seams** (small, run out fast). Enough to start a tech, not to run it | On foot with bricks, or the Tractor | Pressure 1–2 |
| **The Wilds** | ~0.6 to 1.5 km | **Good seams.** Where outposts with a warm halt go | The Tractor, then the first trains (T8) | Pressure 3–4, nests |
| **The Deep** | ~1.5 to 3 km | **Rich seams**, the only ones that can feed a face's load | **Train only** (heavy and armoured trains, T10–T11) | Pressure 5, the Deadblock, the Faults |

- **Each face's richest ore lies out along its own direction** (Systems v02: each face is richest in one of Nickel, Graphite, Mica). The map reads as four wedges times four rings.
- **This replaces Systems' "next seam 15–25 m further out"**, which is too near to feel like a trip. Seams step out ring by ring instead.
- **Lore:** the Ancients mined near home first, so the near seams were emptied long ago. What is left lies out where their pilgrims' roads ran, and the Siphons guard it.

## 2. The train ride into the Deep: how far to feel it
**The feeling comes from time and change, not distance alone.**
- **Ride time:** a trip into the Deep should take **about 60 to 120 s**: long enough to feel you are leaving, short enough not to bore. Factorio players feel a ride at about that length.
- **Distance from that:** a steam train at about 15 to 20 m/s (55 to 70 km/h) covers **1 to 2.5 km** in that time. So the Deep sits at about **1.5 to 3 km** out.
- **What makes it feel deep (more than metres):**
  - **The land changes in bands:** warm ground, then frost, ruins and pilgrim halts, then the Cold Smoke wall thickening until the light goes grey-blue.
  - **The warmth on the HUD drops**, even though the train keeps you warm.
  - **Sound:** the chuff and the rail clack, the warm ring's hum fading behind you.
  - **Siphon lanterns** pacing the train out in the smoke at night.
  - **A ride camera:** the iso camera pulls back and lowers a little while the train runs.
  - **Halts pass by:** small lit stops in the dark, each one a place you built.

## 3. Can Unity do it? (for the Home Lead and the Coder to confirm)
GM's read: **yes, it can, but it is a real engineering job.** The usual tools:
- **Streaming the world in chunks** (additive scenes or Addressables), so only what is near the player is loaded.
- **The Cold Smoke is a gift:** thick fog hides the draw distance. PS2-era games used fog exactly this way, and it fits our look.
- **Far outposts simulated as rates, not things:** an outpost out of view runs as numbers (ore per minute) and turns back into real buildings when you arrive.
- **A floating origin** is only needed far beyond 3 km (float precision starts to drift at about 5 to 10 km), so this size is safe.
- **Low-poly PS2 assets** are cheap to draw at distance.

## 4. Gaps (not fixed)
- **The map is 240 m (Locked)** (ch4 GAP 4). A 3 km Deep is **far bigger**. This needs a director decision to grow the map (or one world plus far "regions" reached by train), and the Home Lead's yes on cost.
- **The factory sim at that scale** (entity count, save size, far outposts) is the real risk, not the drawing. The Home Lead and the Coder must say.
- **Seam numbers** (sizes, spacing by ring) are Systems'.

## 5. Systems' ring numbers (12-03, Factory and raid numbers v01 §4, 508e537)
| Ring | Seam size | Count | Spacing | Reach |
|---|---|---|---|---|
| Outskirts (0.2–0.6 km) | 150–250 | 4–6 at a time | ~120 m | On foot |
| Wilds (0.6–1.5 km) | 1,000–2,000 | 3 per face direction | ~250 m | Tractor or warm halt (1 km on foot eats most of the warmth) |
| Deep (1.5–3 km) | 12,000–20,000 | 2 per face direction | ~500 m | Train only |
- About 60% of a face's good and rich seams are its own ore.
- **Load check:** ~120 rare ore/min per face over ~4.5 h is ~32,000. So each face uses 2 Deep seams and moves its line once in the endgame: the "redo outposts" beat the director wants.
- **Map shape (Systems' suggestion):** Home stays 240 m (Locked unchanged), and the rings are **a separate far map** reached by raid, tractor or train. GM: this keeps the Locked map and fits the lore: the warm court is one place, the frost lands another. A director pick and the Home Lead's cost check are still needed.

## 6. World size DECIDED (director, 12-03, Studio - Locked.md row "world-size", home 6995cda)
- A **Valheim-style world from a seed**, the engine at the centre, **rings by distance plus noise**, 64 m zones, tested at 3–5 km first.
- **Outposts run Factorio-style:** they keep producing while you are away, with trains and a live world map.
- The rings in §1/§5 fit this model. **Systems' "separate far map" suggestion is superseded** (one world).
- **Nothing is built yet;** the 240 m map stays until a plan is approved.
- GM lore fit: the regions (Home, Outskirts, Wilds, Deep) become the ring bands; the noise means a ring's edge wanders, like frost on glass.
