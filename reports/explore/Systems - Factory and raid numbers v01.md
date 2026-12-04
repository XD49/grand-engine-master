# The factory and the raid: Systems numbers (v01, the separate proposal)
office-Systems, 2026-12-03. **PROPOSED, to talk over with the director.** The shape, lore and names come from GM: `wt-gm/reports/explore/GM - Factory and raid v01.md`. These are the rules and rates.
> **Words (director, 12-03):** "sortie" is dropped. **raid** = the Master goes out; **base raid** = raiders come to you.
 The structure is in `Systems - Game structure v02.md`.

**The loop:** the factory sends the Master out (bricks, guns, the tractor, trains, call-down stock). The field brings back what the factory can't make (finds, rare ore, gear). **Neither half grows alone.**

## 1. Finds per raid [NUMBER]
| Pressure | Length | Salvage | Fittings | Relics |
|---|---|---|---|---|
| 1 | ~6 min | 6–10 | — | — |
| 2 | ~7 min | 8–12 | 0–1 | — |
| 3 | ~9 min | 10–14 | 1–3 | — |
| 4 | ~10 min | 12–16 | 2–4 | 0–1 (Seizer) |
| 5 | ~12 min | 14–20 | 3–5 | 1–2 |
- **Runs of 2–3 raids:** +50% on the last raid's haul. Losing one loses the bonus, never the base.
- **Downed on a raid:** you keep half the unbanked haul. A raid's haul only banks back at a warm spot.
- **Research from T6:** every tier-6+ research costs finds as well as parts: ~10 Salvage per column at T6, Fittings from T8, Relics from T11. Target: **~1 raid per ~2 research picks**, which with base raids gives the 50 : 50 time split. Bot check R1: raid time share is 40–60% from T6.

## 2. What finds buy (GM's gear and QoL list, costed)
| Grade | Buys | Example cost |
|---|---|---|
| Salvage | Basic gear (Hobnails, Tool roll, Lined coat, Helmet lamp) and small factory upgrades | 20–40 each |
| Fittings | Mid gear (Spring boots, Kit bag, Stoker's coat, Bench gloves, Long spanner) and **most QoL** (Patterns, Chalk marks, Grab head, Sorting gate, Rate gauges) | 5–10 each |
| Relics | Top gear, Builder's line, the call-down slot pouch III, side 4 restores | 1–3 each |
- **The QoL order matters:** Chalk marks (ghost building) should come at **T4–T5**, and Patterns (copy and paste) by **T6**. The load rebuild at T10+ is miserable without them. Bot check: Patterns owned before T8.
- **Speeds:** Hobnails +10% run, Spring boots +25%. Kit bag +4 hand slots. Long spanner +2 tiles reach. Bench gloves ×1.5 hand-craft speed.

## 3. Hot bricks and the frost timer [RULE + NUMBER]
- **Warm spots stop the timer:** the warm ring, nest craters (warm by lore), warm halts, the tractor and trains (a firebox bubble, R 6).
- **Between warm spots,** the Master has **warmth**: base `warmth_s` **90 s**. **Each hot brick +180 s.** Coats ×1.25 (Lined) and ×1.5 (Stoker's).
- **At 0:** run speed −40%. After **30 s** more, the Master is downed and carried home (keeping half the haul).
- **Bricks:** the forge makes 2 hot bricks from 1 clinker (T3+). You start a raid with what's in your pockets (2 slots at first; the Tool roll adds 1).
- **Fit to raid length:**
  - P1 (6 min): 90 + 2 × 180 = 450 s, so 2 bricks are enough with a little spare.
  - P5 (12 min): it needs 4 bricks plus the Lined coat (≈ 990 s), or the tractor parked at mid-route.
  - **So bricks gate Pressure, not every trip. Good.**
- **Before T3** there are no bricks. Hour 1's nests sit on warm craters, so nothing in hour 1 needs the timer (first-hour script v02 holds).

## 4. Rare ore seams [NUMBER]
- **Nickel, Graphite, Mica lie far out, in rings** (director 12-03; GM `GM - Rare ore rings and the train ride v01.md`). This replaces "15–25 m further out". **Home has none.**

| Ring | Distance | Seam size | Seams | Spacing | How you get there | What it's for |
|---|---|---|---|---|---|---|
| **Outskirts** | 0.2–0.6 km | thin, **150–250** | 4–6 at a time (respawn as they're spent, never two in a row in one spot) | ~120 m apart | On foot, a raid (run ~5 m/s: 40–120 s each way; inside 2 bricks) | Gear, Magneto II, early speed parts. Hand-mined or 1–2 drills |
| **Wilds** | 0.6–1.5 km | good, **1,000–2,000** | 3 per face direction (12) | ~250 m apart | **Tractor or a warm halt outpost** (on foot, 1 km ≈ 200 s each way eats most of your warmth) | T6–T9 parts, trains, bearings. An outpost of 4–6 drills, hauled home |
| **Deep** | 1.5–3 km | rich, **12,000–20,000** | 2 per face direction (8) | ~500 m apart | **Train only** (T10 heavy trains) | **The face load.** Only Deep seams can feed it |

- **Each face is richest out along its own direction** (GM): ~60% of that face's good and rich seams are its own ore.
- **Load check:** rare ore is ~20% of a face's `face_load_in`, so ~120/min per face. T10 to the Vigil is ~4.5 h, about **32,000 per face**. So a face uses 2 Deep seams, and **the first one runs out partway through: you move the line once.** That's the "redo the outposts" beat. Bot check S1: no face loses load for more than 5 min when a seam runs dry, if a second line is laid.
- **Map: DECIDED (Locked "world-size", 12-03):**
  - one seeded world with the engine at the centre;
  - rings by distance plus noise, in 64 m zones, tested at 3–5 km first;
  - outposts keep producing while you're away, with trains and a live world map.
  - The ring numbers above fit as they are. My "separate far map" idea is withdrawn.
  - The 240 m map stays in the build until a plan is approved.
- **Needs:**
  - Nickel: T6 speed parts, Spring boots, trains, the boiler cannon.
  - Graphite: bearings from T6 and the Casting Wheel's load.
  - Mica: the **Magneto II** upgrade, coils, top signals.
- **Mica and the Magneto:** keep the **base Magneto** on today's parts (it lands early tier 3, ~5:00 on the call-down sheet). Mica gates only its upgrade, so nothing built moves later.
- A seam needs heat to work (a warm halt outpost, or the Master's warmth). Outposts with a warm halt plus a train feed the load (structure v02 §2).

## 5. Factory makes for the raid [RULE]
| Thing | Cost (first pass) | Note |
|---|---|---|
| Rivets (ammo) | 1 steel bar → 10 | The starter gun stays as today (no ammo) until T4. Then the Rivet gun's hot rivets add damage |
| **Blowtorch** | fuel: **coal** (not lamp oil) | Lamp oil doesn't exist until T7, and the blowtorch should come at side 2. From T7 it may also burn lamp oil, which keeps the tension (GM) |
| Boiler cannon | needs Nickel | T6+ |
| Steam charge | 2 steel plate + 1 coal | Breaks walls and Knockers |
| **Bolt turret** | ⚠ **must run dry** (like the Magneto) | **SD-015 turned down permanent turrets anywhere.** A deployable that runs out of rivets after ~60 s keeps that rule |
| Tractor | side 2 | Carries 2 bricks' worth of warmth for others, the haul and the Master |
| Call-down stock | parts per charge | Loadout of 3–4 slots; the pouch adds 1 per grade |

## 6. Open
- Rates are first-pass. They need bot runs on PC1 (R1, L1, L2, Patterns before T8).
- UI checks "Patterns" and "Chalk marks" against UI words (GM's flag).
- **Redline bronze on gear:** GM says it's spent, never built into gear (lore truth 3), unless the director makes an exception. Systems is fine either way: it's a reward pool.
