# Systems: the P2 bar shelf and the stairs moved in (LOCKED)

Systems Designer, 2026-12-02. A follow-up to `sys-plates-out`, where the director picked **P2** (one 9×2 shelf, LOCKED).

**The director:** "Also.. can the stair move in 1 block so it wont be on top of the bar plate ( since we droping barplate in right )"

**Frame:** tiles are centred on whole metres; zone ranges are tile edges; o = metres out from the face (row r = o r..r+1).

## Today (what clashes)
- **The shelf:** x −4.5..+4.5, rows 0–1 (o 0..2).
- **The flights:** o 0.45..1.65, from the foot at ±8.5 up to ±3.75 (LD grey box); landing ±2..3.75. Over x 3.75..4.5 they sit on top of the shelf; over ±5 and ±6 they sit on the side picks and their drops.
- **The Pulpit deck:** x ±2, o −0.6..1.65. It sits right over the shelf's centre.

## The reading: "in" means into the face, by one row
**Out doesn't work:**
- Moving the flights 1 row out (o 1.45..2.65) still covers the shelf's front row and puts them over the front picks.
- Sideways is blocked by the fuel Lips at ±9..10.

**So "in" means toward the engine.** The stairs go into a slot cut in the face, one row deep. Nothing of the stair or the deck stands over the shelf any more.

| Part | Today | Moved in |
|---|---|---|
| Flights (1.2 m wide, 20 risers, unchanged) | o 0.45..1.65; foot ±8.5 → top ±3.75 | **o −1.55..−0.35, two rows in, in a slot in the face** (LD: one row in still overhangs row 0 by 0.65 m; the 0.35 m strip keeps the gutter clear); foot **±7.5** → top **±2.75** (shifted 1 m inward, so the foot has a ground landing inside the slot) |
| Foot landing | on the ground in front of the face | **x ±7.5..8.5, o −1.55..0**, ground level inside the slot, entered from tile ±8, row 0 |
| Landings | x ±3.75..2.0 | x ±2.75..2.0 (0.75 m) |
| Pulpit deck (top 3.9) | x ±2, o −0.6..1.65 | **D-in (LOCKED, director 2026-12-02):** x ±2, **o −2.0..0** (2.0 m deep, LD v06: −2.25 cut 0.25 m into the Casting Wheel reserve), top 3.9; nothing over the shelf. Its centre strip x ±1.2 is the GM's cast-bronze **Inspection Port** grate (see-through, solid collider) |
| Lever (B7 ring 1.5 m) | (0, o 0.9) | **lever boss (+0.74, o −1.55, 4.06)**: the lever box sits at the deck's back, face out (UI clash fix, LD v06b); the B7 ring (r 1.5) is centred on it, and the player stands at about o −0.4 |
| Face slot (Art) | — | **x ±4.6..8.5, o −1.55..0, ground to 2.2 (step 0 top), open to the sky**. Above 2.2 (x < 4.6) the treads stand on step 0's roof. **COL_Engine (solid to 3.0) is cut** under the whole flight, the landing and the deck (x ±2..8.5, o −2.0..0, up to 3.0) (LD, outline v09) like the Casting Wheel slot, so there's 2.0 m head room over every tread |

## The checks the Lead asked for
- **Shelf picks:**
  - The shelf has 13 pick tiles: front row 2, tiles −4..+4 (9), and the sides, column ±5 rows 0–1 (4, dropping onto ±6). That's **14.3/s against the 12 needed ✓**.
  - Nothing hangs over them now, so every pick and drop tile takes any part up to 1.0 m. The P1 "belts only" limit is gone.
- **Sorting by marked zones:**
  - The zones are iron (tiles −4..−2), any (−1..+1) and copper (+2..+4), split by low brass ribs (no taller than the lip). With the upgrade, the gutter's 3 spouts (at x −3, 0, +3) drop each type into its zone. Before the upgrade, every bar goes to "any" and spills into the end zones when it's full.
  - Picks per zone:
    - iron 3 front + 2 side = **5.5/s**;
    - any 3 = **3.3/s**;
    - copper 5.5/s.
  - An inserter only picks from the shelf tile it faces.
- **No-build:**
  - **Stair foot:** tile ±8, **rows 0–4** (edges ±7.5..8.5), a walk-in lane from the row-5 walk lane to the foot landing, so a player can't wall off their own stair (LD). That's smaller than today's ±5.5..8.5, rows 0–2, and column ±9 stays free for the fuel Lip's inner pick.
  - **Low bay:** edges **±6.5, rows 0–4** (the shelf, its side drops on ±6, and the front drops on row 3; belts, inserters, splitters and chests up to 1 m). It keeps the Casting Wheel in view.
- **Bot spots** (LD v06: the bar spot moves to **(±5, o 3.5)**, off every pick and drop tile (front picks drop only on −4..+4 of row 3; side picks drop on ±6, rows 0–1), 1.6 m from the shelf corner, 0 clashes):
  - The bot's output line uses one front pick per zone (tiles −3, 0, +3, lanes out from row 3). The bar spot moves to **(±5, o 3.5)**: it's off those lanes and every drop tile; the shelf corner is 1.6 m away.
  - The fuel (±9, o 2.5) and ore (±16, o 2.5) spots don't change.
- **Pulpit reach:**
  - F works only on the deck (B6 = B7). The lever ring moves with the deck.
  - From the deck, the eye (about 5.5 m up at o −1.15) sits 1.65 m closer to the flywheel, so the hub shows better over step 1. The shelf is in plain view in front and below.
  - Hand feeding stays at the Lips, so the deck doesn't need to reach anything new.
- **Iso view (one cost):**
  - The shelf is now completely open.
  - The deck now sits above the Casting Wheel's gate, so from iso it hides the wheel's lower front (o −2, y 1.6..3.6); the top half and the back still show.
  - **Fix:** make the deck's centre strip x ±1.2 an **iron grate** (see-through texture, solid collider). The Master looks down through it at the wheel's gate.
- **Walk lane (B4):** stays at **row 5**, as the LD set for P1 (row 2 is all front picks).
- **Stairs:** tread 0.25 (unchanged), foot ±7.5 → top ±2.75, landing ±2..2.75 (0.75 × 1.2 m, LD ✓).
- **3rd-person camera on the flight:** bias it out front, o −1.55..+0.45, over the open low bay. Centred, it clips step 0 on the low treads (LD).

## For the Coder (after the lock, through the Lead)
- **The shelf:**
  - one `trays.csv` row, kind `out`: x −4..+4, rows 0–1, plus a zone column (iron / any / copper);
  - `OutputOpen` per shelf tile;
  - pick tiles = tiles edge-adjacent outside the shelf, with an inserter facing away;
  - the bars' landing zone follows the sorting upgrade (none = any, then spill outward).
- **Layout:**
  - stairs and deck move: `pulpit_o` −1.0 (the deck's centre, deck o −2.0..0), `stair_o` −0.95 (the flights' centre), foot ±7.5;
  - the lever boss is at (+0.74, o −1.55, 4.06), with the B7 ring r 1.5 centred on it (LD v06b);
  - `centre_bay_low` covers edges ±6.5, rows 0–4;
  - the stair no-build is tile ±8, rows 0–4; the camera bias on the stairs is o −1.55..+0.45.
- **The bot:** the bar spot is (±5, o 3.5), and `OutputLine` uses front picks −3, 0, +3.

## Reads
- LD (crossed the draft): **2 rows in**, o −1.55..−0.35 (taken). The LD would keep the deck as a balcony over the shelf: the iso camera sees under it, the lever doesn't move, and the Casting Wheel view stays. That's the open D-in / D-balcony question.
- **GM ✓ stairs in the face:**
  - **Name:** on screen "bar shelf"; the Ancient name is **the Offering Table**.
  - **Look:** a brass top at 0.5 m with a lip, on 4 low round cast-iron pillars. The 1-3-4-2 dots on the front edge; three inlaid plus marks show the future zones, where brass dividers drop in.
  - **Gutter:** one brass channel with 3 spouts over the back edge. A rocking gate picks the spout.
  - **Stairs:** the Ancient stair carved into step 1, with 2.0 m head room and a 35° pitch.
  - **Lore:** "The god takes at the Lips and lays its gift on the Table."
  - **The GM on the deck: D-in works too** ("the Master stands inside the god's face").
    - The grate becomes **the Inspection Port**: cast bronze, its bars cut as the four-stroke glyph in 4 panels inside a tick ring.
    - The slot walls carry the tick-ring line, and the treads are worn stone.
    - The rib ends have a plus profile; inlaid dots mark iron (1) and copper (2), and the big plus marks "any".
    - "Offering Plates" is retired.

**Picture:** `ArtSource/Board/Engine/stairs_in_deck.png` (D-balcony vs D-in, made by `make_stairs_in.py`).
**LOCKED: D-in with the bronze Inspection Port** (director 2026-12-02). (LD changed to it, GM ✓, Systems agrees). It's the only way nothing stands over the shelf, which is what the director asked for, and the grate gives the Master a look down at the Casting Wheel. D-balcony is the cheaper fallback.
