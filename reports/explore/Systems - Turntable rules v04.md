# Turntable rules v04: per-tier wait and the land moment (Systems, explore)
office-Systems, 2026-12-04. **PROPOSED.** v01–v03 still hold except where this page changes them.
- **Source:** Art's Turntable v05, APPROVED (office/art 6f777175). Its corner-pair clash re-check found 0 clashing frames out of 225.

## 1. The calm-drop wait is set per tier (visual only)
| Tongs | Hold (ring ° past the station) | Jaws open | Ore touches down | Window |
|---|---|---|---|---|
| 1–2 | 60°: −30 → +30 (centred) | +35 | **≈ +64** | under 180 / 360 |
| 3 | 45°: −30 → +15 | +20 | **≈ +49** (Art's v05 log) | 75°, under 120 |
| 6 | 20°: −20 → 0 | +5 (Art v04) | **≈ +34** | 55°, under 60 |

**Caps:**
- **(a) Tong spacing:** the window must stay under 360° ÷ tongs.
- **(b) Finger reach:** the 0.65 m finger holds the tong over the station only while the hinge is within ±30° of it, so a wait can be **60° at most**. A longer wait needs a longer finger (0.75 m for ±45°) and a new clash check.

## 2. The sim's land moment moves to touchdown
- **Before:** the item entered the destination when its tong passed the station (0°). Now the jaws open 5–35° later, and the ore then falls ~0.2 m. So it could show on the belt before it left the tongs (a pop or a double).
- **New rule:** the item enters the destination at **touchdown = jaws open + ~29°** (a 0.2 m fall is 0.20 s, and the ring turns 144° per second), using the angles in the table above.
  - Knob `turntable_land_deg` per tier: **64 / 49 / 34**.
  - Not at jaw-open: that would still put the item on the belt while it is visibly falling.
- **The destination is reserved at jaw-open.** The "can it take one?" check happens at jaw-open. If it's full, the tong keeps the item, closes, and carries it round (as today). If it's free, the spot is held from jaw-open to touchdown, so nothing else can fill it in those 0.2 s.
- **Rates don't change** (0.4 / 0.8 / 1.2 / 2.4 / 4.8). Every drop shifts by the same fixed angle, so throughput is the same. Only the first item of a chain arrives 0.24–0.44 s later, which doesn't matter for play.
- **The same rule applies to machine hoppers and chests**: the item lands at touchdown.
- **The tests to update:** the timing tests that count an item at the station tick (BeltTests and SimTests, from the v01 swap list) shift by `turntable_land_deg` ÷ 144 seconds.

## Knobs (v03 → v04)
`turntable_drop_wait_deg` per tier **60 / 45 / 20** (cap 60) · `turntable_jaw_open_deg` **35 / 20 / 5** · **`turntable_land_deg` 64 / 49 / 34** (new, sim) · `turntable_reserve_at` = jaw-open
