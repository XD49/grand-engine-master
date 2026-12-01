# Systems: the Gasket wall about 2× farther, the mechanics of each reading

**LOCKED 2026-12-02: the director picked the LD's reading 1** (wall row 73, 49 m out; ring 2 56–66 m out; map ±120; ring 2 power at stage 5 accepted). Systems knobs with it: `front_wall_gap_m` 35, `foundation_wall_cost_mult` 0.35 (see `Systems - First 10 minutes with the far wall.md`).

Systems Designer, 2026-12-02. This is the mechanic side for the Level Designer's two drawings.

**Code numbers:**
- face line 23.5 m from the centre (1.5×);
- Gasket today `gasket_half_m` 48.5 (25 m from the face);
- L2 rings from the face: ring 0 14.5–16.5, ring 1 32–38, ring 2 45–55;
- `ore_gasket_clear_m` 5;
- `map_half_m` 112;
- `field_base_m` 24 + 8 per stage (from the face);
- Siphon 5 m/s;
- player sprint 6.75 m/s.

| | **Today** | **D1: double the gap from the face** | **D2: double from the centre** |
|---|---|---|---|
| Wall from the centre / from the face | 48.5 / 25 | **73.5 / 50** | **97 / 73.5** |
| Ring 0 (14.5–16.5) | inside | inside | inside |
| Ring 1 (32–38) | outside | **inside** | inside |
| Ring 2 (45–55) | outside | **straddles the wall: move it to 55–65** (keeps the 5 m clear) | inside |
| Belts crossing the port | ring 1 + 2 | ring 2 only | none (the port matters only for raiders) |
| Ring 0 iron line by about 6 min | ✓ unchanged (ring 0 doesn't move) | ✓ | ✓ |
| First attack by 12 min | ✓ (the edge → ring 0 walk is about 72 m / 14 s either way) | ✓ | ✓ |
| Map edge → wall (Siphon time) | 63.5 m / 13 s | **38.5 m / 8 s** | **15 m / 3 s**: the fog bank sits on the wall, so you can't watch a front form |
| Wall → ring 0 drill | 9 m / 2 s | 33.5 m / 7 s | 57 m / 11 s |
| Player sprint from the face to the wall | 3.7 s | 7.4 s | 10.9 s |
| Raiders at the wall after the near beat (10 s) | 23 s | 17.7 s: you get there first ✓ | 13 s: just in time from the face, late from the far side ✗ |
| Wall length (4 faces) | 388 m | 588 m | 776 m |
| Power field reaches the wall (24 + 8 per stage) | stage 1 | **stage 4** | stage 7 |
| Rows of the court the player must hold | 1 band | rings 0 + 1 inside: a real "home" | everything inside: the wall is the only line, and it's long |

## Systems' read
- **D1 (~72 m) is the pick.** It keeps the R3 numbers working:
  - fronts form in view, 38 m out;
  - you beat raiders to the wall after the near beat;
  - the wall shields rings 0–1, the whole tier 0–1 factory;
  - ring 2 stays the outpost you choose to wall.
- **D1 needs one change:** ring 2 moves to **55–65 m** from the face (`ore_ring2_min_m` 55, `ore_ring2_max_m` 65), so it sits cleanly outside with the 5 m clear.
- **D2 only works with a bigger map.** `map_half_m` would go from 112 to about 135 (L2 224 → 270 m) to bring back a 38 m approach. Even then, the 776 m wall and the 11 s sprint make it the hardest to hold, and holds rely on the far beat alone.
- **R3 knobs are unchanged for either reading.** `gap_seek_m` 20 and `front_gather_m` 12 work along any face length. With D1 a face is 147 m, so one 40 m front covers about a quarter of it.
- **Grey box:** the parts list keeps the wall at a variable **W** (`gasket_half_m`) until this is decided.
