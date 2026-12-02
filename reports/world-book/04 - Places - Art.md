# World Book 4: Places, Art
**Lead:** Art (Office Art Director). Answers GM's brief in `04 - Places.md` §6. Draft, 2026-12-02.
Tags as in chapter 1: **Locked** / **PROPOSED** / **DRAFT** / **GAP**.

**Picture:** `reports/board/img/Art - Ch4 places v02.png` (2D, Pillow; no GPU). v01 kept beside it (it measured the rings from the engine centre, which is wrong). Script: `tools/art2d/draw_ch4_places_v02.py`.

## 1. Locked rules this page follows
- Map 240 m; court 147 m; the Gasket is a wall 49 m out from each face, with one 25 m port per face (ld-court-r3, ld-gasket-far).
- Rings are measured **from the face**: ring 0 at 14.5–16.5 m, ring 1 at 32–38 m (inside the Gasket), ring 2 at 56–66 m (outside). Court corners are about 104 m from the centre.
- Heat = build area = frost line: one circle from the centre, R 50 / 65 / 80 / 95 / 110 by stage, lit only in open faces' quarters, 3 m soft diagonal; ring 0 always warm.
- Frost look v04: radial, soft noisy edge, mid tone on the build line; frozen ore blobs (O1).
- The Blow-by is a dark rolling bank that thins at the frost line (Locked look).
- M1 is Home only (Systems). The other regions are later maps or horizon only.

## 2. Five regions strip (row 1)
Same camera height and framing in all five, so only the land changes.

| # | Region | Ground | Sky and weather | Styles | One thing to remember it by |
|---|---|---|---|---|---|
| 1 | Home | tan-grey dust (#9A8F80), **not red** | pale cold blue, still air | C on the engine, small A shrines | the last living patch, only on warm ground |
| 2 | Outskirts | frozen dirt, cart ruts | brown band low on the horizon; wind, morning frost | B + C | dead orchards in straight rows; a far flywheel plaza |
| 3 | Wilds | iron rock, red scree | hazier, band higher; drifting grey snow | A + C | salt pans: white crust with a coolant-green rim |
| 4 | Deep | black machined rock | smoke wall on the horizon; rime fog | A + B + C, grandest | open shafts ringed with rime |
| 5 | The Cold Smoke | grey soot-snow | brown-black ceiling, snow always falling | C only, half buried | Siphon lanterns, the only warm light |

- PROPOSED: going outward, the **brown band climbs one step per region**, so a horizon alone tells you where you are.
- PROPOSED: **warm light = engine fire and Siphon lanterns only.** No other warm light source anywhere in the world.
- Coolant green (#9FC2A0) is the world's water colour: salt pan rims, springs, old drains on the engine (ch 3).

## 3. The court from above (row 2)
Plan at the same scale, north up, stage 0 (south open, R 50) and stage 2 (south + east open as an example, R 80).
- **The Gasket** is drawn as four broken wall runs with a 25 m port gap in the middle of each.
- **The rings** are rounded squares that follow the faces, since they are measured from the face. Ore is drawn as frozen blobs; ring 2 keeps the port lanes clear.
- **Ring 0 is always warm** (orange line). At stage 0 the heat is only the south quarter fan, still inside the Gasket. At stage 2 it pushes past the Gasket (73.5 m from the centre) into ring 2 on the open faces.
- The yellow line is the heat edge: build area inside, frost outside.
- GAP for LD/Systems: the sheet places ring 2 ore by eye. The real blob spots come from LD's map.

## 4. The Gasket footing (row 3 left; PROPOSED P4-2)
- **Old below:** a low course of Ancient stone blocks (stone #8A8070), broken on top, each block cut with a C tick line.
- **New above:** the Master's wall, bolted steel plates (#6B6E78, bolt heads #8E9199), about 4 m, with a yellow/black hazard band (#F2B226 / #1E1E1E) where steel meets stone.
- Follows the ch 3 rule: **never two families on one part**; steel is bolted onto stone, never carved into it.
- Art supports **P4-1 "resealing the Gasket"**: the footing look makes the rule readable. The always-buildable spots are the stone course, so the player sees where walls may go even in frost.

## 5. The Blow-by at a port (row 3 middle; Locked look, DRAFT picture)
- The bank (smoke #3A3230 over the frost) rolls through the 25 m port and **thins at the frost line**; on the warm side the ground is clear.
- **Lanterns show first** (drawn amber #FFB04A; PROPOSED change from the locked tell orange #FF7040, see ch 5 Art §3), then raiders step out near the base.
- PROPOSED: the bank never crosses the frost line in full density. It ends in a soft 3–5 m feather, so it matches the frost edge's soft look.
- Sound's raid tell (wind hush, gust, lantern rattle, roar) lines up with: gust = dust and frost lift at the port, rattle = lanterns appear.

## 6. The barrier: 3 options (row 3 right; PROPOSED P4-3)
Each thumbnail is drawn with the R1 god shadow behind it.

| Option | How it reads | Risk |
|---|---|---|
| **A Chasm** | a dark gap line under the gods; reads at every light | none seen |
| B Frozen sea | a white band | may fight the frost look (white = cold everywhere) |
| C Cliff wall | a black wall; strongest "can't pass" | hides the gods' feet, so R1 reads smaller |

- **Art leans A.** It also fits ch 2 frame 5 (a dark line under R1) with no new colour.

## 7. Night frost (GM GAP 2)
**Art agrees: drop it.** The frost line must always tell the truth about where you can build. Night is shown with the sky, light and lanterns (palette v2 deep night), never by moving the frost. The only frost creep stays the meltdown blackout (look only, Systems).

## 8. GAPS for Art
1. **Regions past Home are not in M1.** The strip is for the codex and the horizon. If the horizon shows the Outskirts band from Home, it is one painted backdrop, not a map.
2. **Points of interest** (frozen caravan, shrine, coolant spring, nest): not drawn yet. They need one sheet together (later; the nest belongs with ch 5's Siphon kit).
3. **The court plan is 2D.** A 3D top view over LD's map waits for a GPU clearance.
4. Unfinished works at the Cold Smoke (ch 2 GAP): the frame 5 picture shows a half-buried giant part only. A real design waits for the barrier pick.
