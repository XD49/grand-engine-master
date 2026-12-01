# Art: frozen ground around frozen veins, options v01

Art Director, 2026-12-02. This comes from the director's note on art-frost-s5. Art leads, with Systems and the LD. It's for a card.

**The director:** "If the vein is frozen, the ground is probably frozen too, right? Then how can we transition between the two? Are they procedurally generated, based on engine activity and days and nights?"

**Card:** `reports/board/img/Art - Frozen ground options v01.png` (script `tools/comfy/make_frost_ground_options.py`).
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
