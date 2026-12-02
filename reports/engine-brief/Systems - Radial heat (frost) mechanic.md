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

## LOCKED 2026-12-02 (director: "Agree. Start small"; the Lead amended the lock to option B)
**What's locked:**
- The build area is the heat area.
- **Every building needs heat to be placed, except walls on the Gasket footing.**
- R = **50 + 15 per stage**: 50 / 65 / 80 / 95 / 110. The base was raised from 46 for the director's note "make sure it reach some ore in the begining too": at 46 the two outer ring-0 patches (iron at −30°, copper at +30°) poked 2–4 m past the heat.
- The heat passes the Gasket wall on the axis at **stage 2**, then keeps growing outside for ring 2.

**What that gives:**
- **Ring 0:** fully warm at stage 0. Placement also checks that every ring-0 tile is inside R0 − 1.
- **Ring 1:** the axis patches at stage 1 (65 ≥ 55.5); the ±45° flanks at stage 2 (80; they sit at 65.2, right on the edge at stage 1).
- **Ring 2:** the near edge on the axis just at stage 2 (80 ≥ 79.5); most of it at stage 3.
- **The court's corners (104):** stage 4 (110).
- **Knobs:** `heat_base_m` **50**, `heat_per_stage_m` **15**, `heat_warm_mps` 2, `heat_face_bonus_m` 0.

The earlier "+10" sections above are replaced by this. Director yes on the heat card, 2026-12-02. Art's v05 confirm sheet is on the board; the Coder hand-off waits for the director's yes.

## Update 2026-12-02: build area = heat, reaching a bit past the wall (director)
**The director:** "Maybe i think the build area also should be the same as heat area too. It should be abit bigger that the wall right ?"

**What changes:**
- "Build area = heat area" now means **every building needs heat to be placed**: belts, chests and walls too, not only powered machines.
- **One exception, so sealing is never gated:** a wall on the Gasket footing can always be built.
- **Walls need no power, so wall defences work anywhere.** Future turrets would count as machines: they need heat.

**One geometry fact for the pictures:**
- The Gasket is a **square** (outer line 73.5 m from the centre).
- A circle passes the middle of a wall side first (76 = 2.5 m outside) and reaches the court's corners only at **104** (× 1.41).
- "Just past the wall" on the axis therefore leaves the court's corners cold until the circle reaches 104.

| | **A: warm court from minute 1** | **B: grow to the wall by stage 2 (pick)** | C: the court is the bubble |
|---|---|---|---|
| R from the centre, stages 0 / 1 / 2 / 3 / 4 | 76 / 86 / 96 / 106 / 116 | **46 / 61 / 76 / 91 / 106** (+15 a stage) | 46 / 61 / 76 / 76 (cap) |
| Past the wall on the axis | from minute 1 | **stage 2** | stage 2, and never further |
| Court corners (104) | stage 3 | stage 4 | never (cap 76), or cap 105 and it's 31 m past the wall mid |
| Ring 0 (first drill) | ✓ | ✓ stage 0 | ✓ stage 0 |
| **Ring 1 gating** | **gone**: all of ring 1 (±45°) is warm at minute 1 | the axis patches at stage 1, the ±45° flanks at stage 2 (today all at stage 2) | as B |
| Ring 2 (outside the wall, near edge 79.5 on the axis) | stage 1 | **stage 3** (today stage 5) | **never by the engine**: it needs a new local heat building (a "heat post" that warms about 12 m and has to be fed). New content, so not M1 |
| What growth means | nothing inside the court; only outposts | the court fills in 2 stages, then outposts | the court fills, then nothing; outposts are a separate system |
| Cost | the first 10 minutes lose distance gating (ring 1's richer ore is open at once, so the tutorial must hold the player at ring 0) | +15 a stage reaches the map edge sooner (120 on the axis by stage 5) | new content; the heat bubble reads strongly as "home", but outposts sit unheated and unprotected |
| Wall | footing walls exempt, always buildable | same | same |

**Systems' pick: B.**
- It keeps the growth the director asked for ("radial expand… south side only first").
- It is "a bit bigger than the wall" from stage 2.
- Ring 1 still opens in steps.
- Ring 2 outposts come at stage 3, which suits the outposts.
- **Knob change:** `heat_per_stage_m` 10 → 15 (`heat_base_m` 46 unchanged).
- **The first 10 minutes:** unchanged; at stage 0 the heat is 22.5 m out of the face. With "everything needs heat", the first belts must also stay inside that, which they do (ring 0 is 14.5–16.5 m out).
- **Code:** `Building.CanPlace` gets a heat check (`Power.Covers`) for every kind except a wall on `Gasket.Says` footing tiles.

## Coder build check 2026-12-02 (seed 2, bot 20)
- ✓ 0 too-cold fails, first burn 0.8 min, 15 burns 0 meltdowns, raid held, stage 3 at 19 min; R 50 → 65/68 (swell) → 89.
- **Gap:** the ±45° ring-1 clamp is not in the data. `ore_ring1_spread_deg` is still 160, so 12/18 ring-1 veins are in sealed quarters on seed 2. **Set 70** (±35°; jitter 3.5° plus a patch about ±5° wide = end patches at about 44°). Csv edit only (Lead/Coder).
- Nothing buildable before the first ignite: as designed (the south front starts at first fire).
