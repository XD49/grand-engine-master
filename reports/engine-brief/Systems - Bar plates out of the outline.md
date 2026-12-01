# Systems: should the bar plates come out of the outline too?

Systems Designer, 2026-12-02. A follow-up to `sys-trays-out`, where the director picked **A** (the intakes are locked).

**The director:** "I like it for coal and ore now. But the bar plate out take woudnt need to come out too ??"

**Pictures** (`ArtSource/Board/Engine/`, made by `make_plates_out.py`):
- `plates_options.png`: the 3 ways;
- `plates_detail.png`: P1 in full;
- `plates_rate.png`: the output rule.

**Keep:**
- the Pulpit (deck x ±2, o −0.6..1.65, top 3.9) and the stairs (o 0.45..1.65, foot ±8.5 → ±3.18);
- the locked rule: **output is never the bottleneck**. It grows to at least 2× the bars a side makes.

## The output numbers (why the director is right)
- **Bars leave a plate only by inserter.** A belt can't take them (`EngineCore.OutputOpen`).
- One inserter picks **1.1 bars/s** (`InserterTime` 0.9 s).
- A side makes about **3–6 bars/s late**, so the plates must give **12/s**.
- **Today, plates in the recess picked from the front only: 7 pick tiles = 7.7/s.** That passes 2× only while a side makes under 3.9 bars/s. **Late in the game it fails the rule.** Out of the outline, the sides add pick tiles.

## The three ways
| | **P1: three plates out (pick)** | P2: one long bar shelf | P3: stay in (today) |
|---|---|---|---|
| Shape | 2×2, 3×2, 2×2 brass dishes at x −5..−4, −1..+1, +4..+5; rows 0–1 (o 0..2) | one 9×2 shelf, x −4..+4, rows 0–1 | 3 plates in the recess, o −2..0 |
| Pick tiles | **15**: front row 2 (7); the centre plate's sides on columns ±2 (4, they drop onto ±3); the outer sides on columns ±6 (4, they drop onto ±7) | **13**: front 9 + the sides ±5 (4) | 7, front only |
| Bars out | **16.5/s ✓** (needs 12) | **14.3/s ✓** | 7.7/s ✗ late |
| Sorting upgrade (iron · any · copper) | ✓ kept, one plate per type | needs marked zones on one shelf | ✓ |
| Read | matches the Lips: two plates reach out under each flight, the big one under the Pulpit | one brass shelf under the Master | today |

**Note on P1's gaps:** an inserter between two plates would pick from one and drop onto the other. So the side plates' inner sides (columns ±3) aren't pick tiles; they're the **drop lane** for the centre plate's side picks on ±2.

## Systems' read: P1
- It **passes the output rule with room** (16.5 against 12).
- It **keeps the sorting upgrade**.
- It mirrors the intakes, so the whole face reads one way: everything the player works with is in front of the face.
- P2 is fine on rate but loses the clean per-plate sorting.
- P3 needs a faster bar inserter just to pass the rule.

## Heights and fit
- **Plates:** brass dishes, pick height **0.5 m** (5–10 cm dish lip, the locked plate fix). Inserters pick from the front and the sides.
- **The gutter** still runs along the face at the back (o −0.2..0); it feeds each plate's back edge, from about 1.2 m at the centre down to about 0.6 m.
- **Under the Pulpit deck (3.9 m) and the flights:**
  - the flight is 2.6–3.6 m above the side plates (x ±4..5), and 1.8 m at the ±6 picks;
  - at the ±7 drops the stair colliders come down to 0.78 m at the outer edge (x 7.5) and 1.37 m at 6.5 (LD). So column ±7 takes **belts and splitters only (≤ 0.75 m)**, no chests or inserters. That's all a drop lane needs. No player walks there; it's under the stair.
  - Over the ±6 picks the lowest collider is 1.56 m, so inserters fit (≤ 1.0 m).
- **From the iso camera,** plates 2 m out read better than in the recess, where the deck and the face shade them.

## Zones and the bot
*Units (with the LD): zone x ranges here are tile edges. Low bay ±7.5 = tiles 0..±7; stair no-build ±7.5..8.5 = tile ±8 only (today's ±5.5..8.5 edges = tiles ±6..8).*
- **Low bay** becomes x **±7.5, rows 0–4**: belts, inserters, splitters, chests only. It was ±5, rows 0–3.
- **The stair-foot no-build** shrinks to the last tread, x ±7.5..8.5, rows 0–2. Column ±9 stays buildable for the fuel tray's inner pick.
- **Bot bar spots** move to **(±2, o 3.5)**. They're off every front lane (lanes run out from row 3 on columns ±5, ±4, ±1, 0) and off the ±3 drop lanes (rows 0–1), and 2.2 m from the centre plate. Fuel and ore spots are unchanged.

## Art's outline and the code
- **Outline:** the centre plate bay recess (x ±5, o −2..0) is **filled**. The face is solid, with the gutter on it. Only the Casting Wheel slot (x ±1.2) and the flywheel bay stay cut. **No recesses left on the face.**
- **Code (Coder, after the pick):**
  - the plates become footprint trays like the intakes (`trays.csv` kind `out`);
  - pick tiles = any tile edge-adjacent outside a plate, with an inserter facing away from it (`OutputOpen` per plate tile);
  - the bot's `OutputLine` uses the front picks;
  - `centre_bay_low` covers ±7.5, rows 0–4.

## Reads
- **LD ✓ P1** (2026-12-02):
  - **Height on ±7:** that column is belt or splitter only, ≤ 0.75 m (fixed above).
  - **Bot spots (±2, o 3.5):** clear of the front lanes and the ±3 drop lanes. The gap to column ±3 is 0.15 m, which passes.
  - **Iso:** agrees with the GM's check.
  - **Walk lane:** the front picks on row 2 and the tray front feeds leave no walkable row-2 lane along the face. The player's walk lane (B4) moves to **row 5**, and the stair feet are reached up column ±8. Nothing else changes.
  - The LD puts P1 in grey box v06 after the pick.
- **GM ✓ P1.**
  - **Look:** brass dishes on short round plinths (top 0.5 m, lip 5–10 cm, plus-stamped), never stone, in contrast to the Lips. The gutter on the solid face becomes a brass channel with a short spout over each plate's back edge, so you see bars drop in.
  - **Lore:** "Every bar passes under the Master's feet." The god leans out at the Lips to take and gives out at the centre, beneath the Pulpit. The Ancient name stays "the Offering Plates".
  - **The GM's check, can the iso camera see the bars under the deck?** ✓ (Systems, worked out at pitch 35°, yaw 45°):
    - From a bar on a plate (o 0..2, 0.6 m up), the line to the camera rises about 1 m per 1 m it goes out. At the deck's front edge (o 1.65) it's at about 1.7 m, well under the deck (about 3.6 m) and under the flights (2.1–3.3 m at the side plates).
    - What the deck hides is behind the face (o < −1.4).
    - So the plates out front are fully seen, better than in today's recess. Nothing needs to move.
