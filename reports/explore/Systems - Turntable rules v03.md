# Turntable rules v03: A picked, the calm drop (Systems, explore)
office-Systems, 2026-12-04. **PROPOSED.** v01 and v02 still hold except where this page changes them.

**Director (12-04):**
- **A (meshing) is PICKED.** Rim 0.45, checkerboard direction, odd tiles +30°.
- The drop should be **calmer**: the tong waits until the ore is over the destination, then extends a little and drops.

## 1. The calm drop fits the fixed 2.5 s turn, and the rates don't change
- **Rate = tongs ÷ 2.5 s.** It depends only on how fast the ring turns and how many tongs it has, not on what a tong does at a station. The ring never stops, so a tong's own drop motion can't slow it.
- **0.4 / 0.8 / 1.2 / 2.4, and 4.8 with Wide tongs: all unchanged.**
- **The ring turns at 144° per second.** Each tong's finger can hold its tong over the station while its socket moves on. That's the hinged finger from v01, and Art 3D's v03 motion already does it.

**The calm drop, measured in degrees of the ring's turn (0° = the socket at the drop station):**

| Phase | Ring angle | Time | What the tong does |
|---|---|---|---|
| Arrive | −30° → −10° | 0.14 s | The finger is fully out, and the tong glides in over the destination |
| **Wait** | −10° → 0° | **0.07 s** | It holds still over the destination (the finger swings so the tong stays put) |
| **Extend and drop** | 0° → +10° | 0.07 s | The rod lowers ~0.1 m, and the jaws open |
| Lift and fold | +10° → +25° | 0.10 s | Up, then fold back along the rim |

- **Total ≤ 55° (0.38 s). That's inside the window Art 3D's v03 model already has**, so the neighbour clash check (A ≥ 0.27 m) still holds.
- **To make the wait read longer, it can grow to about 0.2 s.** Start arriving earlier (from −45°).
- **The hard limit: the whole drop window must stay under 60° of turn (0.42 s).** With 6 tongs, the next tong reaches the station 60° behind, and two tongs must never be at the station at once. So the wait can't go past ~0.25 s without dropping the Full ring to 3 tongs. **That's the only cost, and only if the director wants a longer wait.**
- **The grab mirrors it** (a short wait over the pick spot, then dip and close). That's optional, for Art.
- **The sim doesn't change.** The item lands in the destination when its tong passes 0° (as today), and the motion is view only.

## 2. Knobs (new, view only)
`turntable_drop_wait_deg` 10 (max ~35) · `turntable_drop_dip_m` 0.1 · `turntable_drop_window_deg` ≤ 55 (hard cap 60)
