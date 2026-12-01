# Level Designer: handover (2026-12-02, round 2)

**State:** PAUSED. Card ld-court-r3 is up (board v62), and the files were committed by the Lead (346ccc2). The Lead holds the R3 asks until the director answers. Landmarks (job 6) waits until the Lead says go.

## Locked by the director (2026-12-02, `Studio - Locked.md`)
- **ld-map-rings: L2.** The ore stays put when the engine toggles 2×.
- **ld-start-area: S2, try it first.** The court must be symmetric on all faces.
- **ld-raid-routes: R3 Smoke fronts** ("the hardest, I like it"). The old roads (R2) are dropped.

## Done, waiting for the card
| Doc | Picture (reports/board/img/) |
|---|---|
| `reports/Level Designer - Start area v2.md` (one square court, 97 × 97 m, 8 gaps, the same on every face; sealed faces get frozen ore in the same 4 slots) | `Level Designer - start area v2 symmetric court.png` |
| `reports/Level Designer - Raid routes v2 (R3 smoke fronts).md` (40 m fronts that move each surge; gap-seek 20 m; one hole per front within 12 m; open gate = kill funnel; nest pulls the front; concrete asks to Systems, Coder, Art and Sound) | `Level Designer - R3 fronts and the court wall.png` |

**Decisions on that card:**
1. Is the symmetric court right?
2. Ore on the sealed faces: 4 frozen slots (my pick) or L2's 2 pockets?
3. Is R3 + the court "hardest" enough, or harder?
4. (added 2026-12-02) **The intake ports vs Systems' Y2 tray lanes:**
   - A, a triple port ★: 10 m gate + 4 m ore slit + 4 m fuel slit;
   - B, one 24 m port;
   - C, one gate (fails).
   - Picture: `Level Designer - Gasket ports vs tray lanes.png`. Script: `tools/level/ld_ports.py`.

## Older docs (still valid where not replaced)
- `Level Designer - Ore rings and map size.md`: L2, locked.
- `Level Designer - Start area v1.md`: the lesson table still holds for the south face.
- `Level Designer - Raid routes v1.md`: superseded.

## Asks sent directly (2026-12-02)
- **GM:** the court wall's name and lore, and a name for the smoke fronts.
- **Art:** the stage-0 foundation (8 pieces of ~41.5 m, 0.6 m high, 1 m thick, 1 m tiles), later the frost crust and the front fog.
- **GM answered:** the wall is the Gasket (centre gates = intake ports, corners = exhaust ports; build action "reseal the Gasket"), and fronts are the Blow-by. Folded into both docs. Art hasn't replied yet.

**Held by the Lead until the card:** the Systems, Coder, Art (front) and Sound asks in the R3 doc.

## Replies while paused (2026-12-02)
- **Systems:** R3 numbers proposed in `reports/Systems - R3 smoke fronts numbers.md`:
  - front width scales with raid points;
  - `front_holes_max` 2/3/4 by tier;
  - off-line group 1 in 4, then 1 in 3;
  - `gap_cap` 6;
  - nest shift 0–30°.
  - Systems agrees with ports A. Open sub-question: are the slits real gaps (`gap_cap` 6 each, harder, Systems' pick) or grates (belts only)?
- **Art:** the Gasket stage-0 grey box, `reports/board/img/Art - Forecourt wall v0.png` (made by `tools/blender/make_forecourt_s0.py`). It still has 8 m gates; it waits for the ports answer. The Lead corrected the order: Art does the Blow-by look first (locked), and the frost crust waits for the card like the ports. The slit question and Systems' "harder still" option are on ld-court-r3.
- **Art's Blow-by looks:** `reports/board/img/Art - Smoke front looks v0.png`, with A a bank, B a ground crawl with end stacks, C a stack curtain. Art and I both pick B. My wishes: the stacks keep standing until the raid ends, and on big raids each front gets its own pair. The Lead is putting it on the board.
- **Art's frost crust looks:** `reports/board/img/Art - Frost crust looks v0.png`, with A an ice sheet, B hoarfrost, C a smoke cap. Art and I both pick B. My limit: the rime creeps no more than 1 m past the slot, off the mouth and tray lanes. On the board via the Lead.

## Settled with Systems
- flush ore;
- 2 iron : 1 coal;
- no ore on mouth lines or stair aprons;
- the bot reads the knobs;
- edge spawn, about 14 s walk-in, no extra tell;
- `start_belts` 24, and lesson 6 says 17 m;
- foundation walls at half price (`foundation_wall_cost_mult` 0.5).

## Next
- Answer GM and Art when they reply.
- After the card: update the docs, the status line, and report to the Lead.
- Then landmarks (job 6), when the Lead says go.

## Files and tools
- **The scripts** are in `tools/level/`:
  - `ld_maps.py` (ring maps), `ld_start.py` (start area v1), `ld_raids.py` (R1–R3 v1);
  - `ld_court.py` (the symmetric court + R3 vs the wall).
  - Run `python <script> "D:/Game Dev/Dopamine Factory/reports/board/img"`.
- **Code facts:**
  - `Layout.cs`: the ore presets and `PlaceVeins`;
  - `Power.Covers`: the field is a rectangle per open side, `HalfWidth` = edge + 6;
  - `Fight.EdgeFar`: where raiders spawn.
