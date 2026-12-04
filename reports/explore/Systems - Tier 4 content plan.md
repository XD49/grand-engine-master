# Tier 4 content plan: "The logistics leap" (Systems, explore)
office-Systems, 2026-12-03. **PROPOSED draft, v2: GM's lore folded in, pick changed to B.** It's in the same form as the tier 3 plan (`Systems - Tier 3 content plan.md`, CLINKER, DECIDED). It gives the side 4 pry bar (earned at tier 3 complete, ~170 min) a tier to open into.

**Aims:**
- Keep it small: no new resource, 3 new parts, 1 new building.
- Reuse the belt, splitter, crossing, rack and chest meshes, recoloured.
- Keep heat as the main dial.
- Engine words only.
- **No Frostpunk look** (director's ban).

**Names are GM's, PROPOSED.** Tier 4 row: **"Shafts and the west"** if B is picked ("Drive and the west" works for any pick).

---

## 0. The problem tier 4 solves
- At tier 4 all four sides are open (south, east, north, then **west**). Ore and parts come from every face, plus clinker from craters out in the field.
- Each side needs its own long belt to the engine, and today's belts run at 2.2 tiles/s (+30% with Fast belts).
- **The leap:** a faster, simpler way to move goods from all four sides.
- It has no new resource. Tier 4 spends steel, steel plate, tempered steel and clinker.

## 1. Three options (card of-sys-tier4-leap)
| | A. Ring Belt | **B. Line Shafts** ★ | C. Underrun |
|---|---|---|---|
| What | A loop belt around the engine that every side feeds; "Take-offs" pull goods off at each face | From each **open** face, a steel shaft runs straight out from the old socket in the face's stone. **Belts laid along a shaft are shaft-driven**, and machines within `shaft_reach` 2 tiles work faster. Each face gets one fast trunk line | A belt that dives under the ground and comes up 8–12 tiles away |
| Lore (GM) | The Master bolts a steel take-off onto a flywheel's rim; the ring runs at the god's speed | Each face's stone has old empty shaft sockets and bronze bearing blocks. The Ancients drove their works straight off the crank; the Master bolts steel shafts into them. **A find, not an invention** (restore, not build). It echoes the four arms and the flywheel spokes | The Master's diggers going under the old wall rubble. No god tie |
| Heat tie | Ring speed follows the A1 lift (hot fast, cold half) | Shaft-driven belts run at belt speed × (1 + `shaft_heat_gain` × the A1 lift), up to **×2 when hot**, ×0.5 when cold. The machine bonus is `shaft_bonus` × the lift | None |
| Moves goods from four sides | Yes, one loop | **Yes: four fast straight trunks**, one per open face. Each new pry bar opens a new socket | No, but lines stop crossing |
| Look risk | ⚠ **A ring around a central heart is the banned Frostpunk generator layout.** It would have to be crooked and broken at the gates, never a circle | None: straight radial shafts, like spokes | None |
| Art reuse | Belt recolour + take-off (splitter) | Shaft = thin box with collars; bearing block = small box; driven belt = belt recolour | Two crossing-style ends |

**Systems' pick: B (GM's pick too).** It moves goods from every face, keeps heat as the dial, ties each pry bar to a new trunk, and is lore-rich: the god's turning reaches out along the shaft. It has no look risk. A carries the Frostpunk risk and is kept only as an option with that guard. C is the plain fallback.

## 2. Parts and recipes (written for B)
| # | Part | Made in | Inputs | Time | Notes |
|---|---|---|---|---|---|
| 1 | **Drive chain** | assembler | 2 steel plate + 1 gear | 10 s | Links a belt to the shaft: 1 per shaft-driven belt tile, every 4 tiles |
| 2 | **Line shaft** | assembler | 2 steel bar + 1 tempered steel | 12 s | 1 per shaft tile. Starts only at an open face's socket and runs straight, up to `shaft_len_max` 30 tiles |
| 3 | **Shaft bearing** | assembler | 1 drive chain + 1 circuit + 1 tempered steel | 16 s | Every `bearing_every` 6 tiles along a shaft. Raiders target bearings: break one and the shaft stops past it |
| 4 | **Clinker boiler** (building) | build menu | 4 steel plate + 2 heat core | — | Burns clinker to keep the shafts at Running speed for `boiler_s` 60 s when H drops, so the trunks don't stall between ships |

**Option swaps:**
- A: take-off instead of bearing, ring tiles instead of shaft. Keep it crooked and broken at the gates.
- C: one recipe, a run-under pair (2 steel plate + 1 circuit), and no boiler.

New item types: DriveChain, LineShaft, ShaftBearing.

## 3. Research columns 9–11 (tier 4)
Tier 4 opens when side 4 opens. **Tier 4 complete = columns 9–11 researched** (`tier_cols` gets 11). There's no fifth side, so it gives no pry bar. It's the end of today's content (§5).

| Col | Time | Cost | Techs (working ids; GM names after the pick) |
|---|---|---|---|
| 9 | 300 s | SteelPlate 10 + TemperedSteel 6 + Circuit 20, 12 embers | **drivechain** (recipe), **lineshafts** (shaft, bearing, socket use), **refining5** (0.8 bars per ore) |
| 10 | 400 s | DriveChain 10 + HeatCore 2, 15 embers | **shaftspeed** (`shaft_heat_gain` 0.5 → 1.0), **clinkerboiler** (the boiler), **fasthands2** (inserters +30%) |
| 11 | 300 s | DriveChain 20 + HeatCore 4 + Lens 6, 20 embers | **longshafts** (`shaft_len_max` 30 → 45, and the machine bonus doubles), **tolerance5** (red zone up 12 more, which widens the steel window) |

That's 8 techs, ~2,700 s (~45 min) on one lab.

## 4. Timing, and the pacing question
- **Today's gate:** the side 4 bar waits until **330** (`tier_pry_min`). That leaves ~160 min with no new research.
- **Proposal:** once this content exists, set the third `tier_pry_min` value to **0**.

| Min | Beat |
|---|---|
| ~170 | Tier 3 complete, side 4 pry bar |
| ~175 | West breach, **tier 4**, column 9 |
| ~185–200 | The first shafts bolted into the face sockets; the trunks re-plan the base |
| ~200–220 | Columns 10–11: boiler, shaft speed, long shafts |
| ~220 | Tier 4 complete: **the end of today's content** |

**12-03 update:** pacing is DECIDED **Middle**, so tier 4 lands at ~215 (pacing spec). The director sent this card back (REVISE: "is line shafts our version of the train… do we have outpost?"). The answer card is `board/of-sys-tier4-trains.json`.

**The pacing question (for the director, not this card, now decided):** `tiers.csv` comes from an 8–12 h plan (tier 3 at 210, tier 4 at 330), and the build is ~1.7× faster. There are two ways:
- **Keep the fast pace:** targets 125 / 175, and more tiers come later.
- **Slow it to the plan:** research costs and times ~1.7× from column 3 on.

It's a separate card if the Lead wants one.

## 5. After tier 4, and the west's gap
- Today's tier list and sides both end at 4. What comes after belongs to the 8–12 h plan.
- **GAP (GM):** the west face has no lore or resource of its own yet. Tier 3 had Clinker (and the north); "Shafts and the west" leans on the west's sockets, but the west gives nothing special. GM offers to propose something; that needs a director yes. Systems' note: if wanted, the west's veins could be where the old bearing blocks lie (bronze salvage for shaft bearings). Not in this draft.

## 6. Knobs (all new)
`shaft_heat_gain` 0.5 · `shaft_cold_mult` 0.5 (A1 cold) · `shaft_reach` 2 · `shaft_bonus` 0.5 · `shaft_len_max` 30 · `bearing_every` 6 · `boiler_s` 60 · `boiler_clinker_per_min` 2 · `tunnel_len` 8–12 (C) · `tier_cols` adds 11 · `tier_pry_min` third value → 0

## 7. Needs (through the Office Lead)
- **GM:** done for the options. Still open: tech names after the pick, and the west's gap (needs a director yes).
- **Art** (after the pick):
  - for B: the shaft with collars, the bearing block, a driven-belt recolour, the face sockets (old bronze blocks in the stone), and the boiler (the chest mesh with a stack);
  - for A: a crooked, gate-broken loop only.
- **Coder** (after the pick): shafts from face sockets, driven belt speed from H, the machine bonus area, bearings as raid targets, the boiler, 3 items, 8 techs, `tier_cols` 11, and the end-of-content state at tier 4 complete.
- **Bot:** a P4 run (240 min): research gaps ≤ 8 min, belt tiles and items per minute per face before and after the shafts, bearing breaks per raid, tier 4 minute.
