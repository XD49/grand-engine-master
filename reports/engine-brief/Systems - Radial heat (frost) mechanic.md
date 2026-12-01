# Systems: radial heat from the engine (the mechanic under the frost redo)

Systems Designer, 2026-12-02. For the Lead and Art (Art leads the look and the card).

**The director (frozen ground, Revise):** "I think it should be representation of heat which is radial . Which at first it from one side so the radial expand from the engine from south side only first"

**Picture:** `ArtSource/Board/Engine/heat_radial.png` (made by `make_heat_radial.py`). It shows stage 0, stage 2, and the east face opened.

## The rule: heat *is* the power field
- **One line, one meaning.** Where it's warm, machines run; where there's frost, they don't. The frost edge is the power edge, so the player reads the rule off the ground. No separate "build area".
- Building stays as it is today: belts, splitters, chests, racks and walls can go anywhere, frost or not; they need no power. Only powered machines (drills, smelters, inserters...) need heat (`Power.Needs`).
- **Q: does the build area stay the square quarter (build line A) or follow the radial heat?** It **follows the heat.**
  - Build line A's *gate* stays: only open faces give heat, and a sealed quarter stays frozen.
  - Its *shape* changes from the square ring to a circle.

## The shape: a circle from the engine's centre, per open face
- **Heat radius** R (m from the engine centre) = `heat_base_m` + `heat_per_stage_m` × stage, then × the burn swell that already exists (1 + 0.06 × (power level − 1)).
- A point is warm if it's within R of the centre **and** it lies in the quarter of an open face. The quarters are split by the diagonals, as today.
- **With the south face only** (the start), the heat is a fan out of the south face with a round front. That's the director's "radial … from south side only first".
- **Between two open quarters** there's no edge: the circle runs on smoothly.
- **Between an open and a sealed quarter**, the edge is the diagonal. The frost blends over about 3 m there (look only; the rule is exact).

## How it grows
| | Value | Why |
|---|---|---|
| `heat_base_m` | **46** (the same as today's `field_base_m`) | On the axis it's 22.5 m out from the face, as today. Ring 0's near edges (±30° fan) are ≤ 44 m from the centre, so they're warm at stage 0 ✓ (first drill, tutorial step 8) |
| `heat_per_stage_m` | **10** (today the square grows 8) | A circle is shorter than a square at the flanks. With 10, ring 1 within the locked ±45° clamp is warm at **stage 2** (its near edge is 55.5 m on the axis, 65.2 at 45°; R = 66), as today. With 8, the ±45° flank patches would wait until stage 3 |
| Burn swell | unchanged | The frost edge breathes out a little on every burn and settles back. You see the engine's heat |
| Ring 2 (near edge 79.5 on the axis) | warm at stage 4 straight out; the flanks follow later | Today it's stage 5 (the LD's reading 1), so 1 stage sooner straight out |
| Map edge | R 116 at stage 7 (`map_half_m` 120) | The fan never needs clamping before late game |

**Warmth (Art's C) stays look only:**
- `EngineCore.Warmth` 0..1 sets how *strong* the glow and thaw look inside the warm area: warmer while burning, cooler when cold.
- It never moves the edge, so the rule stays clean.
- **A blackout (meltdown) is the one exception, for drama.** Frost creeps back in from the edge over the 25 s blackout, then retreats when power returns. Machines are already off then, so the look tells the truth.

## Opening a second face = a second heat front
- **When a face opens** (the east breach about 2 h in, or any later face), its quarter doesn't jump to full heat.
- **A second front rolls out of that face:** its own radius starts at the face (23.5 from the centre) and grows at `heat_warm_mps` **2 m/s** until it reaches the shared R (about 25 s at stage 3).
- Machines in that quarter switch on as the front passes them. It's a short, visible payoff for the breach: the player watches the ice break away from the new face.
- After that it's one circle again; the shared R grows with stages for every open face.
- **Optional, off by default:** `heat_face_bonus_m` (0). Each extra open face adds a few metres to R, so opening faces also grows the whole fan. Keep it at 0 for M1; tune it later if opening faces needs more reward.

## Code (Coder, after Art's card is picked)
- `Power.cs`:
  - a new `field_shape` 2 = radial: `Covers(p)` uses `sqrt(x² + z²) ≤ R_face` instead of the square's max(|x|, |z|);
  - same quarter test (`FaceOf`, `SideOpen`, the diagonal tie);
  - `R_face` = min(R, Half + (now − openTime[face]) × `heat_warm_mps`).
- The field line renderer (`Quarter()`) draws an arc per open quarter instead of the square ring.
- New knobs: `heat_base_m` (reads `field_base_m` if it isn't set), `heat_per_stage_m` 10, `heat_warm_mps` 2, `heat_face_bonus_m` 0.
- **Art's frost shader:** the frost mask = not `Power.Covers`, i.e. a distance from the centre against R_face per quarter, with a 3 m blend at the edge and on sealed diagonals. Warmth tints the inside.
- **Bot check:** the first drill and ring 1 at stage 2 must still be in the field. Rerun the reading-1 bot after the change.

## Open for Art and the Lead
- **The diagonal edge into a sealed quarter is straight.** If the director wants it rounder, the source could sit on the face instead of the centre. But then heat wraps round the corners into sealed quarters, which breaks the gate. Systems' read: keep the centre source and soften the look.
