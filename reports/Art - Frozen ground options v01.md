# Art: frozen ground around frozen veins, options v01

Art Director, 2026-12-02. This comes from the director's note on art-frost-s5. Art leads, with Systems and the LD. It's for a card.

**The director:** "If the vein is frozen, the ground is probably frozen too, right? Then how can we transition between the two? Are they procedurally generated, based on engine activity and days and nights?"

**Card:** `reports/board/img/Art - Frozen ground options v02.png` (v02 after the Systems + LD reads; v01 kept) (script `tools/comfy/make_frost_ground_options.py`).
- The top row shows the whole court from above, one map per option.
- The bottom row shows close-ups of one frozen pair, the melt when a face opens, and C's breathing ring.
- These are schematic plans made with the real v09 ore and frost decals, not renders.

## The three ways
| | A. Frost skirt | **B. Sleeping quarter (lean)** | C. B + breathing warm ring |
|---|---|---|---|
| What freezes | About 3 m of ground round each frozen patch, fading into the dust | The whole court quarter of a sealed face (between the corner diagonals, engine to Gasket), with a noisy edge | B, plus frost on open quarters outside a warm ring round the engine |
| When it changes | Thaws with the patch, when its face opens | The face opens: the quarter melts from the port inward over about 10 s, and the vein frost goes with it | As B. The ring also shrinks on a stall (frost creeps in within about a minute) and after dark, and grows when the engine relights and at dawn |
| Procedural? | No: part of each ore model | Yes: a mask in the ground shader (which faces are sealed, plus an edge noise from the world seed) | Yes: the same mask plus a ring radius |
| Engine / day-night | No | Faces only | Yes: engine heat + night |
| Reads as | "This rock is frozen" | "This side of the god is asleep" | The GM's warm ring: the land shows the engine's life |
| Code | None (prefab) | One frost value per face (0..1), faded on open | B + a heat value and the sky cycle |
| Lore | Fits | Fits (GM: "each side you open pushes the frost line further out") | Is the GM's rule (World environment v0, §3) |

## Answer for the director
- **Procedural:** yes, in B and C. The frozen ground is a mask in the ground shader, built from which faces are sealed, with a noise edge from the world seed. Nothing is painted per map.
- **Engine activity and day/night:** C does both, and it is the GM's warm ring. But the sky cycle is parked in the working plan, and C needs a heat number. So build B now, as the base for C:
  - B uses the same mask with one value per face;
  - C later adds a ring radius that breathes with stalls and night.

## Inside the locked rules
- Frozen veins only ever appear on sealed faces (ring-0 pair copies). The ground frost follows the same sealed faces.
- The vein's own frost crust (v08/v09) is unchanged and still stays inside the 1 m pad. The ground frost is a separate layer under it.
- **No new play rules in B:** frost is look only. Building on it and walking on it are unchanged (Systems to confirm).

## Asked
- **Systems:** should frost ever do anything (no building, slower belts)? Is there an engine heat value C could read later?
- **LD:** does B's quarter clash with the ring-0 positions or the build line? Which do you prefer?
- Their reads go here when they come in.

## Reads (2026-12-02) and v02
- **Systems:**
  - No new rules: frost is look only, and it should show the build line.
  - Don't read `EngineCore.Heat`, because it twitches. If C needs a number, add `EngineCore.Warmth`: 0..1, rising over 5 s while running and falling over `cool_grace_s` 20 s.
  - Make the mask the power field (`Power.Covers`, field_shape 1), so B comes for free and C is later the field × Warmth.
  - Order: A is the cheapest now.
- **LD:**
  - B is the pick. Its quarter is exactly the locked build-line quarter, so the frost edge is the sealed dashed line. Ring 0 is clean.
  - Clash 1: ring 1 fans out ±80°, so some ring-1 patches cross into a sealed quarter's frost. Clamp it to ≤ 90°, or call them a sealed-side reward (GM/Systems).
  - Clash 2: melt from the face outward, following the power radius, not from the port.
- **v02 = the merged B: "frost = the power field".**
  - Outside the lit field is frozen. Sealed quarters are fully frozen.
  - Opening a face lights its quarter from the face outward (about 10 s). Each stage (+8 m) pushes the frost back.
  - The vein frost goes when the light reaches the vein.
  - C = the field × Warmth (stall), with night later.
  - Team pick: B; A is the fallback if the ground mask has to wait.
- **Answer for the director:** "Procedural, yes. It follows the engine's reach now; heat and day/night later."
- **Ring 1 (settled, Lead 2026-12-02):** Systems clamps the ring-1 spread to ±45°, so no ring-1 patch sits in a sealed quarter. The card v02 says so (final).

## v03: Revise to radial heat (director, 2026-12-02)
**Director:** "I think it should be representation of heat which is radial . Which at first it from one side so the radial expand from the engine from south side only first".

**Card:** `reports/board/img/Art - Frozen ground heat v03.png` (script `tools/comfy/make_frost_heat_radial.py`; renders `ArtSource/Environment/FrostCrust/renders/frostheat_*_v03.png`). The v01 and v02 cards and their script are kept.

- **Frost means no heat.** Heat is a set of circles, one from the centre of each warm face, instead of the square quarter. Each face has one number, its heat radius.
- **South first.** The south face is warm from first light. Its circle grows as the engine runs and grows. The card shows 9 m, then 22 m (ring 0 thaws), then 44 m (ring 1 thaws and the circle wraps the corners).
- **More faces.** Opening a face starts its own circle (the card shows the east face at 18 m). Circles merge where they meet.
- **Procedural.** It is a ground-shader mask: the distance to each warm face, minus its radius, plus a seed noise wobble. A 3 m damp ring (darker dust) trails just inside the front. A stall can shrink the circles later (Warmth); night stays parked.
- **Frozen veins.** The crust is the frost under the vein, so the same front melts both. East veins thaw once the east circle reaches them. South veins have no crust, only frosty ground until the circle arrives.
- **Asked Systems + LD:**
  - Does the build area follow the heat circles (thawed = buildable), or stay the square quarter?
  - What grows the radius: stage, running time, Warmth?

## v04: reconciled with Systems + LD (2026-12-02), FINAL sheet
**Card:** `reports/board/img/Art - Frozen ground heat v04.png` (script `tools/comfy/make_frost_heat_radial_v04.py`; renders `frostheat_*_v04.png`). v03 is kept.

**Reads on v03:**
- **Systems** (doc `reports/engine-brief/Systems - Radial heat (frost) mechanic.md`): the circle comes from the engine centre, R = 46 + 10 per stage. Thawed means powered (the frost line is the power line). A stall doesn't shrink it; only a blackout brings frost back, for 25 s. A newly opened face rolls its front out at 2 m/s.
- **LD:** the face-centred circle wrapped the corners and thawed sealed veins, so it is not OK. Clip at the diagonals. The soft look stays inside R and frost starts at R. The trays and stair feet must be warm from minute 1, so 9 m was too small.

**v04:**
- **Shape:** one circle from the engine centre, lit only in the quarters of open faces (a fan at the start). The edge into a sealed quarter is the straight diagonal.
- **Moments:**
  1. First fire: the south front rolls out over about 5 s.
  2. Stage 0: R 46, which is 22.5 m out of the face.
  3. Stage 2: R 66.
  4. East face opened at stage 3: its front rolls out at 2 m/s.
- **Look:** the damp ring is R−3..R, and the noise only pushes inward, so nothing past R ever looks thawed.
- **Frozen veins** thaw as their own face's front passes.

**Answer in the director's words:** "Yes, radial: the heat is a circle from the engine, from the south side only first. It grows with each stage, and every face you open sends its own heat out. Where it's frozen, machines don't run."

## v05: heat = build area against the Gasket wall (director, 2026-12-02)
**Director:** "Maybe i think the build area also should be the same as heat area too. It should be abit bigger that the wall right ?"

**Cards:**
- `reports/board/img/Art - Heat and the wall v05.png`: Systems' options A/B/C. A: R 76 from minute 1. B: +15 a stage, past the wall at stage 2 (Systems' pick). C: capped at 76.
- `reports/board/img/Art - Heat and the wall v05_locked.png`: **SUPERSEDED** (the +10 lock 5d9a19e, retired). The lock is B, amended by the Lead in 7a8bbc4, with base 50 from 95bb659: R 50/65/80/95/110, past the wall at stage 2.
- **Build reference (use this):** `reports/board/img/Art - Heat build reference v05.png` (`tools/comfy/make_heat_build_ref_v05.py`): stages 0–4 at R 50..110, the eye views at stages 0 and 2, and v04's first fire and east front.

**Script:** `tools/comfy/make_frost_heat_wall_v05.py [options|locked]`. Shared helpers are in `tools/comfy/heat_frost_lib.py`, and the eye render is `tools/blender/render_heat_eye.py` (the real outline v11, Gasket v07 and trays). Renders are in `ArtSource/Environment/FrostCrust/renders/heat_wall_v05/`.

**What each card shows:** top views of the south fan per stage; an eye view looking south at the wall; the square-wall fact (the wall mid at R 76, the corners at R 104, cold/warm labels); the footing in green (walls always allowed); ring 0 and ring 1.
