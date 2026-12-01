# Level Designer: the Gasket twice as far from the engine (options for the card)

Level Designer, 2026-12-02. **The director's note from the play test:** the Gasket wall is too close; it should be about twice as far from the engine. The port stays 25 m (locked). Systems checks the mechanic side.

- **Picture:** `reports/board/img/Level Designer - Gasket twice as far.png` (today, reading 1 and reading 2 at the same scale, with the numbers table).
- **Script:** `tools/level/ld_gasket_far.py`.

## v2: the ore moves out with the wall (director's answer)
**The director's answer (Lead, 2026-12-02):** "We can expand the ore too. So some still stay in and some stay out."
So in both readings some rings sit inside the court, at least 5 m clear of the wall, and some sit outside. The map grows to fit.

**Ring 0 stays where it is in both readings** (14.5–16.5 m out). This is Systems' pick S1 (`Systems - First 10 minutes with the far wall.md`): the first 10 minutes need no retune (iron line by about 6 min, first attack by 12 min).
- If ring 0 moved out too (Systems' S2, all rings ×2), it would need `field_base_m` 60 and `start_belts` 70, plus a starter pair. That's more walking in minute 1, so I don't recommend it.

| Ore rings (metres out from the 1.5x face) | Today | **Reading 1 (pick)** | Reading 2 |
|---|---|---|---|
| Ring 0 (4 pairs, ±30°) | 14.5–16.5, **in** | 14.5–16.5, **in** | 14.5–16.5, **in** |
| Ring 1 (6 patches, ±80°) | 32–38, out | 32–38, **in** (7 m clear) | **45–55, in** (14 m clear) |
| Ring 2 (8 blocks, all round) | 45–55, out | **56–66, out** | **80–90, out** |
| Inside / outside | 1 ring in, 2 out | 2 in, 1 out | 2 in, 1 out |
| Map | 224 × 224 | **240 × 240** | **280 × 280** (Systems: about 270) |
| Power reaches ring 1 / the wall | – / stage 1 | stage 2 / stage 4 | stage 3 / stage 7 |
| First 10 min (Systems) | iron line ~6 min, attack by 12 | unchanged | unchanged |

**Notes:**
- **Ring 2 in reading 1:** Systems wrote 55–65. With the 1 m `patch_pad_m`, 55 leaves only 4 m to the wall's outer face (50 m out), so I use **56–66** to keep `ore_gasket_clear_m` 5. One metre, Systems' call.
- **Reading 2** keeps the three-ring ladder by spreading it: ring 1 moves to L2's old ring 2 band (still inside), and ring 2 goes to 80–90 m out. The front sits 35 m past the wall at 132.5 m from the centre, so the map is ±140.
- The numbers in the tables below are for the wall and the times. Where they differ from this table (reading 2's map and rings), this table wins.

**Frame:**
- Metres are measured from the engine centre unless they say "out" (out = from the 1.5x engine face at 23.5 m).
- Tiles are centred on whole metres.
- The ore rings keep counting from the fixed 1.5x square (`ring_ref_half_m` 23.5).
- **Speeds used:**
  - the Driver walks at 4.5 m/s and runs at 6.75 m/s (`GameState.MoveSpeed`, `Fight.RunMult`);
  - Siphons move at 5 m/s.

## The two readings

| | Today (v05, locked) | **Reading 1: double the gap from the face (pick)** | Reading 2: double from the centre |
|---|---|---|---|
| Wall tile row | 49 (48.5..49.5) | **73 (72.5..73.5)** | 97 (96.5..97.5) |
| Inner face, out from the engine face | 25 m | **49 m** (just under 2×) | 73 m (about 3×) |
| Court (outside) | 99 m | **147 m** | 195 m |
| Port | tiles −12..+12 (25 m) | same | same |
| Corners (open) | tiles ±46..49 | tiles ±70..73 | tiles ±94..97 |
| Wall pieces | 8 × 33 tiles (±13..±45) = 264 m | **8 × 57 tiles (±13..±69) = 456 m** (×1.7) | 8 × 81 tiles (±13..±93) = 648 m (×2.5) |
| Piers | tiles ±13..14 | same | same |
| Ore inside the court | ring 0 | **ring 0 and ring 1** | ring 0, and ring 1 moved to 45–55 m out (v2) |
| Ore outside | rings 1, 2 | **ring 2, moved out to 56–66 m out** | ring 2, moved out to 80–90 m out (v2) |
| Map (`map_half_m`) | 224 × 224 (±112) | **240 × 240 (±120)**, ×1.15 the area | 280 × 280 (±140), ×1.56 |
| Raid front (from the centre) | 84.5 m | **108.5 m** | 132.5 m |
| Engine face to wall: walk / run | 5.6 / 3.7 s | **10.9 / 7.3 s** | 16.2 / 10.8 s |
| Raid: front to wall / wall to engine | 7 s / 5 s | **7 s / 10 s** | 7 s / 15 s |
| Start build quarter (46 m) reaches the wall (Systems' count) | stage 1 | **stage 4** | stage 7 |

**Why "twice" lands at 49 m and not 48 or 50:**
- The wall must sit on a whole tile row so the port stays symmetric (tiles −12..+12).
- Row 73 puts the inner face at 49 m out, against 2 × 24.5 = 49 for the old v04 face. Row 72 would be 48 m and row 74 50 m; either works if Systems wants it.
- Reading 2 is exact: row 97 is 2 × 48.5, rounded up to a whole row.

## What happens to each part

### Ore rings (L2 stays L2; the bands move only where the wall forces them)

**Reading 1:**
- **Ring 0** (14.5–16.5 m out): unchanged, inside.
- **Ring 1** (32–38 m out): now **inside the court**. Its furthest blob edge (about 42 m out) is 7 m from the wall's inner face, so `ore_gasket_clear_m` 5 holds. No change.
- **Ring 2** (45–55 m out today) would sit on the wall, so it **moves out**: near edge at 50 (wall outer face) + 5 clear + 1 pad = **56 m**, so 56–66 m out.
  - Knobs: `ore_ring2_min_m` 56, `ore_ring2_max_m` 66. Count and spacing unchanged (8 blocks, gap 12 m).
  - At a bigger radius the 8 blocks spread further apart, which leaves more room between outposts.
- **The sealed-side pockets** (16–30 m out) stay inside the court under the frost crust. No change.
- **The factory it makes:** ring 0 and ring 1 are the walled home factory. Ring 2 is the first outpost outside the wall, which raids reach first.
  - This is the Factorio ladder (hand-carry, belts, then guarded outposts) plus the Helldivers half (going out past the wall to fight for it).

**Reading 2:**
- All three of L2's rings fall inside the court; ring 2's outer edge is about 14 m from the wall.
- With L2's bands unchanged, nothing would be left outside the wall to go out for. In v2, ring 1 moves to 45–55 m (inside) and ring 2 to 80–90 m (outside).
- The court is about 38,000 m² against 9,800 today (×3.9). In phase 1 most of it is empty ground.

### Map size (still L2: three rings, the danger band past the last ring)
The front must stay out past the last ore and give the same 7 s from the front to the wall. So:
- **Reading 1:** map ±120 (240 × 240). The front sits 35 m past the wall's outer face, at 108.5 m from the centre. It's about 15 m past ring 2 (ring 2's outer blob edge is about 93.5 m from the centre).
- **Reading 2:** map ±140 (280 × 280). This takes ring 2 at 80–90 m plus the band past it.

**Code change (Coder, small):**
- Today the front sits at `ring2_max + 6`, capped at the map edge (`Fight.EdgeFar`).
- New knob **`front_wall_gap_m` 35:** the front sits at least that far past the wall's outer face, or past the last ring + 6, whichever is further.
- Without it, reading 1's front would land 22 m from the wall (4.4 s). Reading 2's front would land **inside** the court, because 84.5 m is less than 96.5 m.

### The build ring quarters (ld-buildline A, locked)
- The shape doesn't change: a square ring out from the engine, lit by quarter, `field_base_m` 46, +8 m per stage.
- **What changes:** today the start quarter reaches almost to the wall (2.5 m short). With reading 1 there's a **26.5 m band of court outside the start power**, and the quarter reaches the wall at stage 4 (Systems' count).
- **My pick: keep `field_base_m` 46.** The court is the room the engine grows into.
  - Ring 1 inside the court gets power at stage 2, a clear first goal.
  - The bare band by the wall is where the player builds walls (walls don't need power).
  - Powering the whole court at the start (`field_base_m` 70) would put ring 1 in reach at minute 1 and flatten the early ladder.
- **Reading 2** keeps the court unpowered until about stage 7.

### Raid routes (R3 smoke fronts, locked)
- **Unchanged:** fronts, gap-seek to the port and holes, Knockers walking straight in, the off-line group.
- **Reading 1:**
  - front to wall: 7 s, as today;
  - **wall to engine: 10 s instead of 5 s** (49 m of court).
  - Once a group is through, the player has about twice as long to catch it before it reaches the mouths. Fights happen in the court, where the player has room to move. That's the Helldivers half and it suits the arcade aim.
  - The port funnel works as before (walls on tiles 3..9 each side leave a 5 m gap).
  - Ring 2 outposts are now the first thing a front meets, so a new early tension is "do I guard the outpost or the wall?"
- **Reading 2:** 15 s inside the wall, and a 648 m wall to watch. With 8 pieces 81 m long, holes appear out of view. It also adds the chores the design frame asks us to cut ("fewer chores, more arcade").

### The start area (S2: the court symmetric on every face)
- Still symmetric. The 4 faces each get the same court; only the south quarter is lit at the start.
- **Reading 1:**
  - From the trays at the face to the port is 49 m: an 11 s walk or 7 s run. The first ore (ring 0) is still 3–4.5 s from the mouths.
  - The first hour's walking barely changes. The wall is simply further out, so the start reads as "a big yard inside an old wall", not "a wall at the end of my belt".
  - Resealing the Gasket (lesson 15, walls half price on the foundation) is a bigger job: 456 m of footing against 264 m. Systems may want the half price to stay, or the foundation to come back in sections.
- **Reading 2:** 16 s of walking from the engine to the wall. The start yard looks empty for a long time.

## My recommendation: Reading 1 (wall on row 73, 49 m out, court 147 m)
1. **It's what the director saw.** The gap from the engine face to the wall is what you look at from the trays. Reading 1 doubles exactly that (25 m to 49 m).
2. **It keeps L2.** Rings 0 and 1 become the walled home and ring 2 the first outpost. Only ring 2 moves, and the map grows 7% each way (224 to 240 m).
3. **The wall stays defendable.** It's 1.7× the length, not 2.5×. The 7 s raid tell is unchanged, and the player gets 10 s inside the wall to react, up from 5 s.
4. **Reading 2 pushes the outside ring to 80–90 m**, so it needs a map 1.56× the area. It's 16 s of walking to the wall and a 648 m wall. That's more chores, against the design frame (the factory about 4× shorter than Factorio, more arcade).

**If the director wants it bigger still:** row 85 (61 m out, court 171 m) sits between the two. Ring 2 still fits outside at 68–78 m out, on a ±132 map.

## For Systems to check (the mechanic side)
**Done (2026-12-02):** `Systems - Gasket distance options (mechanics).md` and `Systems - First 10 minutes with the far wall.md`. Systems picks D1 (= reading 1) with ring 0 unchanged. The open point is ring 2 at 55 or 56 m. The list below is what I asked.

**Systems' answers for reading 1 (2026-12-02; full text at the end of `Systems - First 10 minutes with the far wall.md`):** it passes.
- **Ring 1 richness:** stays 0.9–1.3. The open port lets raiders straight in, so the ring isn't really safe. Power reaches it at stage 2.
- **Ring 2:** strays start with the first drill there, after the first attack.
  - New: power reaches ring 2 (56–66 m out) only when the field is at least 80 m from the centre. That's **stage 5, not stage 3**.
  - Systems accepts this for M1. A local power post can come later.
- **Front:** `front_wall_gap_m` 35 is OK. The front sits at max(wall + 35, ring 2 outer edge + 6). With reading 1 the wall + 35 is further (ring 2 + 6 is only 72 m out), so the front is unchanged.
- **Wall cost:** `foundation_wall_cost_mult` **0.35**, so a full seal costs about 160 wall items (today 132).
- **Times:** 10 s from the wall to the engine is fine. The first attack goes for ring 0 drills, about 6.6 s inside the wall.
- **Grey box:** at row 73 it is already built that way.

1. Ring 1 inside the wall: is it right that ring 1 is safe ground in phase 1 (raids reach it only through the wall)? Its richness ×0.9–1.3 may want a step down.
2. Ring 2 at 56–66 m out: drill outposts outside the wall. Should the stray rule (strays go for buffers) apply to ring 2 drills from the start?
3. The new knob `front_wall_gap_m` 35 (7 s front to wall).
4. Walls half price on the foundation, now 456 m: still right?
5. Wall to engine is now 10 s for Siphons and Knockers. Does the first attack at 8–12 min still feel right?

## If the director picks reading 1: what changes
- **Art:** Gasket v06 on row 73, 8 × 57 tiles, piers unchanged.
- **Coder (knobs):**
  - ring 0 and ring 1 unchanged; `ore_ring2_min_m` 56, `ore_ring2_max_m` 66;
  - `map_half_m` 120;
  - `front_wall_gap_m` 35 (new, in `Fight.EdgeFar`);
  - the ore check band becomes [72.5, 73.5].
- **My build sheet:** the frame for the full working grey box becomes row 73. The trays don't change.
