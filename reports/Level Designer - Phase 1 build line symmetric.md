# Level Designer: phase 1 build line, ore distance, patch shape, the Gasket (LOCKED build sheet for the Coder)

Level Designer, 2026-12-02. **Locked: ld-buildline A** (`Studio - Locked.md`): the square build ring, lit by quarter. The director's notes:
- ld-buildline: "The only thing I don't like is how close the ore patch is to the wall." So the ore moves further from the wall (section 2).
- art-frost-crust-r3: the square ore patch "makes this feel very cheap". So the patch shape changes (section 3).

The trays are Z2 (locked). The Gasket is port B, 24 m (locked); its geometry is in section 4 (Art v04).

**Pictures** (`reports/board/img/`):
1. `Level Designer - phase 1 build line today vs symmetric.png`: today / **A (locked)** / B. Script: `tools/level/ld_field.py`.
2. `Level Designer - ore further from the wall.png`: ring 0 as it was vs the new band. Script: `tools/level/ld_patch.py`.
3. `Level Designer - ore patch shapes.png`: today's squares / **1 blob (pick)** / 2 cluster. Same script.
4. Art's `Art - Gasket port B v1.png` (v04 geometry).

Coordinates: metres from the engine centre. The fixed 1.5x square edge is at 23.5 (`ring_ref_half_m`). "Out" means metres out from that edge. Tiles are centred on whole metres (`Grid.ToWorld`).

---

## 1. The build line: square ring lit by quarter (LOCKED A)

**Where it comes from today:** `Power.cs`. `Make()` makes one line per side and `Tick()` draws it. It's a 3-sided box on each **open** side: out from the engine edge to edge + reach, and ±(edge + 6) = ±29.5 across. Sealed sides draw nothing. When two sides are open, the boxes make an L with a notch. Nothing else limits building (`Builder.Check` tests stock, reach, free tiles and the `Zone` rack/arm spots only).

**Build it as:**
1. **`Power.Covers(p)`**:
   - Let `m = max(|x|, |z|)` (square distance from the centre).
   - Covered if `Half − 0.5 ≤ m ≤ Half + Radius` **and** the face `p` is most in front of is open.
   - That face is the one with the larger outward value: `|z| ≥ |x|` → north or south by the sign of z; otherwise east or west by the sign of x. A tie on the diagonal goes to either open face.
   - `Radius` stays as today: (`BaseReach` + 8 × stage) × the burn factor, with `BaseReach` = `field_base_m` 46 − Half = 22.5 at the start.
2. **`Power.Tick`**: one line per face, drawn along that face's quarter: the outer edge (from (−F, −F) to (F, −F) for south, where F = Half + Radius) plus the two diagonal edges from the engine corners (±Half, −Half) out to (±F, −F). Rotate for each face.
   - **Open face:** solid, lit (today's blue), with a faint fill.
   - **Sealed face:** dashed and dim (grey-blue, thinner). It lights when that face opens.
   - Where two neighbouring faces are both open, drop the diagonal line between them, so open quarters merge into one clean outline.
3. **Knob `field_shape`** 1 (1 = ring quarters, 0 = today's boxes), so it can be compared in play.
4. **`Power.HalfWidth` stays ±29.5** for `Layout.PlaceRings` (the ring-0 fence), so ring 0 stays in front of the face and powered at the start.
5. **The bot** reads `Power.Covers`, so it follows by itself. Check one bot run.

Sizes at the start (south open): the quarter is 47 m wide at the engine and 92 m at the outer edge (out to 46 m, 2.5 m inside the Gasket line); about 1,560 m² powered (today 1,330 m²).

## 2. Ore further from the wall (director's note on ld-buildline)

**What was wrong:** L2 rolls ring 0 at 14–20 m out (the near edge). A pair is 2 m deep, so a patch could end at 22 m out. The Gasket's inner face is at 24.5 m out, so a patch could sit 1.5–2.5 m from the wall. The ld-buildline picture shows the copper pair 1.5 m from it.

**New rule: no ore patch (its blob outline included) within 5 m of the Gasket, on either side of it.**

| Knob | Was | New | Why |
|---|---|---|---|
| `ore_gasket_clear_m` | — | **5** | New. The least gap from any patch footprint grown by `patch_pad_m` to the Gasket band (48–49 m square). Checked in `PlaceOne` |
| `ore_ring0_min_m` | 14 | **14.5** | Equal to `reserve_m` 14.5 (already the floor in code) |
| `ore_ring0_max_m` | 20 | **16.5** | Near edge ≤ 16.5 → veins end ≤ 18.5 m out → blob ≤ 19.5 m → 5 m to the wall's inner face (24.5) |
| `ore_ring1_min_m` | 30 | **32** | The wall's outer face is at 25.5 m out; 25.5 + 5 + 1 pad = 31.5, so 32 |
| others | | unchanged | ring 1 max 38, ring 2 45–55, the spreads, gaps and counts are all as L2 had them |

- **Still L2 Three Rings:** both new bands sit inside L2's locked bands (14–20 and 30–38). Nothing else in the map moves.
- **Change the L2 preset row too** (`Layout.cs` `Presets[3]`: `14, 20, 30` → `14.5, 16.5, 32`), or add knob rows. Rows override the preset either way.
- **The check (for the Coder):** in `PlaceOne`, grow the foot by `patch_pad_m`. Take its square distance range: `mMin` = the least `max(|x|,|z|)` over the foot, `mMax` = the largest. Reject the try if the range `[mMin, mMax]` comes within `ore_gasket_clear_m` of the band `[48, 49]`. Using the square distance (not `RefDist`) matters at the corners: ring 1 and ring 2 patches on a diagonal bearing can otherwise land inside the court corner or on the exhaust port.
- **Ring 0 still fits:** 4 patches across ±30° at 14.5–16.5 m keep `patch_gap_r0` 8 (centres about 14 m apart). The fence stays ±29.5.
- **The first belt** (coal) is about 15–17 tiles, so `start_belts` 24 still covers it.
- **The ore is a little nearer the engine than the old average** (the old band was 14–20; the new one is its inner part). The reserve ring 14.5 m is untouched, so the yard for the trays, stairs and belts turning in is the same.

## 3. Ore patch shape: not square (director's note on art-frost-crust-r3)

**Gameplay doesn't change.** A vein is still a 2×2 or 3×3 square of tiles that a drill sits on (`Deposit`, `Grid.deposits`), and the L2 patch shapes stay (pair, line, block, L). Only the **look** changes: today each vein is a square `Base` box, so a patch reads as square tiles.

| `patch_look` | Look |
|---|---|
| 0 | today's square base boxes |
| **1 Blob (pick)** | one ragged outline round all the veins of a patch: dark ore-stained ground, flush. The veins' ore bits sit on it, and a few loose stones lie in the spill |
| 2 Cluster | each vein gets its own lumpy mound; loose rubble between them, no shared outline |

**My pick is 1, the blob.** It reads as one deposit on one belt lane (the L2 rule), it hides the grid best, and it's one decal per patch.

**The blob rule (setting for the Coder):**
- Centre and half-size (hx, hz) of the patch's vein box.
- 28 points round it. At angle t:
  `r(t) = ellipse(1.12·hx, 1.25·hz; t) × (1 + patch_noise × (0.5 sin(2t+φ1) + 0.3 sin(3t+φ2) + 0.2 sin(5t+φ3))) + 0.35·patch_pad_m`,
  then clamped: at least `box(t) + 0.25` (never cuts into a vein) and at most the ellipse through (hx + pad, hz + pad) (never more than the pad of spill). `box(t)` is the distance to the vein box's edge along t.
- φ1..φ3 are random per patch (the world seed).
- `patch_scatter_n` loose stones (0.3–0.6 m) in the spill ring.

| Knob | Value | Notes |
|---|---|---|
| `patch_look` | 1 | 0 squares, 1 blob, 2 cluster |
| `patch_pad_m` | 1.0 | the most spill past the veins; it keeps Art's 1 m frost creep limit (frozen slots), and it's the pad used by `ore_gasket_clear_m` |
| `patch_noise` | 0.15 | the lobes; 0 = a smooth ellipse |
| `patch_scatter_n` | 4 | loose stones per patch |

- The blob is look only: belts, drills and walls can go on the spill tiles (they're free ground).
- **Frozen slots:** the frost decal follows the same outline (Art).
- **Agreed with Art (2026-12-02):** Art paints a free, natural outline, but it frames the drill squares; it doesn't define which tiles are ore. The outline holds every vein square whole (≥ 0.25 m margin) and spills ≤ `patch_pad_m` past them. Decoration nuggets go up to 0.3 m outside the outline, still within the pad. Tile count unchanged (ring-0 pair = 8 tiles).
  - Art's card options: O1 rounded blob (= `patch_look` 1, my pick), O2 pebble pools (one pool per vein plus a bridge), O3 rock seam.
  - **O3 needs a drill rule change:** "a tile is ore if its centre is inside the outline", Factorio-style drills covering an area. That's a Systems/Coder question, asked separately on the card.
- **Art** makes the in-game look on the frost r3 slot, frozen and thawed. If Art needs a bigger pad to read as a blob, `patch_pad_m` and `ore_ring0_max_m` move together: max = 24.5 − 5 − 2 − pad.

## 4. The Gasket (port B, Art v04): geometry for the Coder

It was held until this answer; it's now locked with the build line. Source: `tools/blender/make_gasket_portb_s0.py` v04 and `make_forecourt_s0.py`.

| Part | Numbers |
|---|---|
| Line | a square at **48.5 m** from the centre on every face (25 m out from the 1.5x edge); **1 m thick** (48–49). The court is 97 × 97 m |
| Foundation | knee-high, **0.6 m**, the old footing all along the pieces |
| Pieces | **8 pieces of 33.5 m** (268 m in all): on each face from the port edge ±12 to ±45.5 |
| Intake port | **one per face, −12..+12 m (24 m), centred.** In the port, a worn flush sill of 1 m tiles (0.06 m); you walk over it |
| Exhaust ports | the 4 corners: each face's pieces stop 3 m short of the corner line (±45.5), so there's a **6 m** opening at each corner |
| Piers | two ruined piers per port on the pieces just outside it, at **±12..13.6** (1.6 m square, 2.4–3.4 m tall); the four stroke dots 1-3-4-2 in brass on the port face |
| Belts through the port | the Z2 basin lanes: **fuel at ±10, ore at ±11** (tiles; spanning ±9.5..11.5), straight out through the port |
| Walls in the port | the player can build walls on the sill tiles at half price (`foundation_wall_cost_mult` 0.5), **not on belt tiles**, to narrow the port into a funnel (Art's demo: wall tiles 3..9 each side → a 5 m gap) |
| Raids (R3) | `gap_cap_per_8m` 6, so a full 24 m port takes about 18 at once unless walled down. Numbers: `reports/Systems - R3 smoke fronts numbers.md` |

Rotate the south face for the other three. The north, east and west ports stay sealed until those faces open (their ore frozen).

## Order for the Coder
1. Section 2 knobs + the Gasket clearance check (it changes where ore lands; do it first).
2. Section 1 `Covers` + `Tick` + `field_shape`.
3. Section 4 the Gasket as built geometry (if it isn't in yet), using these numbers.
4. Section 3 `patch_look` once Art sends the look (until then, the blob outline as a flat dark decal is enough).
5. A bot run and a screenshot of the south quarter for the Lead.

## Still open
- Art's in-game look for the blob (and cluster). The director sees it on the next frost card.
- Nothing else in this sheet waits on the director.

## Replaces
- The draft parts of this file (the A/B/today choice): now locked A.
- `Level Designer - Phase 1 yard symmetric + port B.md` (superseded; it moved the ore, which the director didn't ask for).
