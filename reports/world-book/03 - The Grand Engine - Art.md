# World Book 3: The Grand Engine, Art
**Lead:** Art (Office Art Director). Answers GM's brief in `03 - The Grand Engine.md` §6. Draft, 2026-12-02.
Tags: **Locked** / **PROPOSED** / **DRAFT** / **GAP**.

**Picture:** `reports/board/img/Art - Ch3 the Grand Engine v02.png` (2D over LD's existing grey box renders `PRES_v07_engine_iso` and `PRES_v07_south_iso`; no new GPU work). v01 kept. Script: `tools/art2d/draw_ch3_engine_v02.py`.

## 1. Locked rules this page follows
- Stepped pyramid that starts as a ruin and is restored; scale 1.5×; every face the same (eng-throne-pyramid, sys-engine-trays-sym).
- Per face: hopper trays (v06), a 9×2 brass bar shelf under the Pulpit (iron · any · copper), **3 bar openings at x −3 / 0 / +3** with the centre one at the Casting Wheel notch (v08; sides 0.6 × 0.4, sill 1.1; centre x ±1.2, y 1.3–2.2), stairs cut into the face, the Pulpit deck (D-in), the Lectern (lever box v02), the bronze Inspection Port.
- No glow from below. PS2 look, tex v17 "between" grime.
- Heat = build area = frost line, south fan first.

## 2. Stage strip: ruin → whole (row 1)
Drawn on the v07 grey box seen from the south-west (south = front-right face, west = front-left). Side numbers S1, E3, N4, W2, so waking in play order follows 1-3-4-2.

| Stage | What changes on screen |
|---|---|
| 0 Ruin (start) | Whole engine frost-washed (frost mixed 40% over the stone), rubble and cracks; three towers are broken stubs, the south one cracked but standing; the crown lies in pieces at the north foot; all script dark |
| 1 First fire | The south quarter is restored clean and warm-lit; its tower whole with a lit vent and cap; its step-3 dot row glows |
| 2 Two sides | The east quarter joins (play order 1-3) |
| 3 Whole | All four quarters; the crown (Governor) goes back on and lights; every dot row lit |

- PROPOSED: a rebuild is **one short reward moment** (stones lift into place, tower lights, dot row runs in firing order), matching GM §4.
- PROPOSED: the rebuild follows the **pry-bar clock** (faces open); the warm ground radius follows the shipping stages (GM GAP 4). The strip shows faces only, not the ground.
- Light only from heat and from the top: tower vents and caps, the dot rows, the crown, the beam.

## 3. One face, labelled (row 2, left)
Labels on the south face of grey box v07: flywheel (16 ticks + TDC notch), Casting Wheel, Lectern, Pulpit deck + Inspection Port, two stair flights, bar shelf, the 3 bar openings, both hopper trays, and steps 1–4 (the four strokes; step 3 carries the big 1-3-4-2 dot row). The cylinders sit inside, 4 per face, seen only in the REV x-ray.
- UI cross-check applies: in game the labels are the plain words (tray, shelf, bars, lever). Lore names (Intake Basins, Offering Table) stay in the codex.

## 4. Material rules (row 2, right; PROPOSED)
| Family | Values | Used on |
|---|---|---|
| **Structure: stone + cast iron** | stone #8A8070, cast iron #5C5852, stone shade #6E6862 | steps, walls, towers, pillars; iron clamps and liner bands |
| **Holy + working: dark bronze / brass** | dark bronze #6E5236, shade #5A4230, worn #86673F (as ch7 §3; was #A57A3E / #7A5A30); brass #B08A48 and worn bright #D8A24A only where hands wear it (the Lectern's lever, quadrant and rails, the bar shelf top and the tray rims) | Casting Wheel, Inspection Port grate, flywheel spokes, crown, the Lectern body: dark bronze |
| **The Master's: bolted steel** | steel #6B6E78, steel hi #8E9199, yours #F2B226, stencil #1E1E1E | belts, inserters, every player build: plates, bolts, rough welds, hazard stripes, no script |

1. **Never two families on one part.** The join is the story: steel is **bolted onto** old stone, never carved into it.
2. **Bronze is darker than the brass on the Lectern's lever, quadrant and rails**, so the one thing you operate is the brightest metal on the face.
3. The bar shelf is brass (locked); its pillars are cast iron in one row (Offering Table v02).
4. Optional brass gutter behind the 3 openings (Office Lead: Art + GM's call). Art leans **no gutter** for now: the 3 openings already read as "one wheel gives through three", and a gutter adds a 4th brass line at the busiest spot. It stays an option for the sorting upgrade.

## 5. Burn and wear story (row 3; PROPOSED)
Plan view, north up:
- **Over-rev burn scars:** dark rays round each tower top and the crown seat.
- **Impact marks at the north foot,** where the crown fell; its pieces lie there at stage 0.
- **Coolant drains** east and west: pale-green stain runs (#9FC2A0) ending in white salt crust (#ECE8DC), the dead rivers of ch 2 in small.
- **Frost** thicker on the north half; the south thaws first.
- **Wear bright** only where hands and wheels touch: lever, rails, flywheel rim, wheel axle.
- **Soot** rises up the step-4 vent slots once a side runs; a **heat shimmer** over the south mouths only (Sound agreed: the visual twin of the engine's never-gone sound).

## 6. GAPS for Art
1. **Two "Governors"** (crown vs guardians): ch 6 must pick. The drawings say "crown".
2. **The crown in play** (spins with revs, beam up its spindle) needs a shape test in 3D. GPU gated: next clearance.
3. **Corner towers are not in the grey box.** The strip draws them at each quarter for the read. LD must place them (with the iso camera in mind, so they never hide the Pulpit).
4. **Flywheel keeps 16 ticks** (all 16 fires of the whole engine), per GM GAP 7.
5. The stage strip is 2D over a Workbench-era render. A 3D version (Eevee, real ruin meshes) waits for a GPU clearance and the outline v13 fix (paused).
