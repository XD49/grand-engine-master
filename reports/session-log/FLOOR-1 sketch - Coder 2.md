# FLOOR-1 sketch: a floor on the walls that crumbles (Coder 2, 12-20)

The director's idea: a floor piece rests on top of the walls, so he can build high ground. When the swarm gnaws away a support, the floor gives way one unit at a time while he fights on it.

This is a sketch only. Nothing is built.

## Cons first

1. **Climbing up needs 10 cm more reach.**
   - Today the ledge climb reaches at most 1.0 m (MoveAct `climbMaxM`).
   - The floor's top sits 1.08 m above the 1-high step he climbs from.
   - Fix: set `climbMaxM` to 1.1 in my scene builders (SiegePlay, GridPlay). That changes no Move/ code. It does let him climb 10 cm higher everywhere in those scenes.
2. **A floor on 1-high walls gets climbed by the swarm today.**
   - Bodies climb any wall up to 1.5 m (`climbWallM`), and a 1-high piece is about 1.0 m.
   - They would climb straight onto his floor, which defeats "gnaw the supports".
   - So I propose the floor on **2-high walls only**: a 2.0 m top is over 1.5 m, so the swarm can't climb it, and **no swarm change is needed**.
   - A 1-high floor needs Coder 4 to add a few lines to SwarmRig.Walls() so that a capped cell is not climbable.
3. **It costs a lot of wood.**
   - A 2x2 tower 2 high is 8 wall pieces plus 4 floor units plus a step: about 13 pieces, so roughly 35-40 sticks at today's 3 sticks a piece.
   - The floor-unit cost needs a director call. I'd start at 2 sticks each.
4. **Bodies never stand on a floor.**
   - The swarm walks on the terrain height map, not on colliders.
   - Good: the floor is truly his. Bad: there's no fight on the floor itself; the threat is only from below.
5. **Two break rules would live side by side.**
   - Walls keep Coder 4's instant cascade: a piece resting on a broken one snaps at once.
   - Floors get the timed crumble below.
   - It reads as "walls snap, floors sag". I think that's right, but it is two rules (see section 2).
6. **A drop of 2 m into the pack with only 0.6 s of warning may feel unfair.**
   - The creak must be loud and clearly visible.
   - The delay is a slider.
7. **A floor does not count as shelter or as a wall for the wind, the flow map or bullets.**
   - Bullets do hit it: it has a collider.
   - Bodies under it are hard to shoot from the top, except at the edge.

## 1. The floor piece

- **Size:** one grid cell, 1 x 1 m, with a 0.08 m plank top. It snaps to the same cells as the walls.
- **Placing:** a new build piece, Floor, in the B menu next to Wall and Box. It is placed on a level, at a 2 m top.
- **Where it may go:** a floor unit is placed only where it is **supported** (rule in section 2). That means one of:
  - capping a standing wall top (2 high); or
  - within N floor units of a capped unit.

  A 2x2 tower takes a full 2x2 floor. A 2x2 pen around a 2x2 yard (a 4x4 ring) can be roofed completely, because every inner cell is 1 unit from a capped edge.
- **Refusal:** if it can't be placed, it says why, for example "nothing holds it here: a wall top within 2".
- **Getting up:**
  - Build a 1-high piece beside the tower as a step.
  - Climb the step (Space, as today), then climb from the step onto the floor (1.08 m, needs the 1.1 setting).
  - No ladders or stairs.
- **Who stands on it:**
  - The player can: it's a real collider.
  - The ammo box can: a box placed on a floor unit sits on it and refills him as on the ground.
  - Swarm bodies can't (con 4).

## 2. The support rule

The Lead's starting point was: each floor unit needs a path of at most N floor units to a standing wall top; N is a slider starting at 2; a unit that loses its path falls after a delay (slider, 0.6 s), spreading outward. **I keep it, with one change:** the delay grows with distance from the lost support, so the crumble is seen spreading instead of everything dropping at once.

- **Capped:**
  - A floor unit at cell k is capped when a **standing, held** wall piece is directly under it.
  - It is at distance 0.
- **Held:**
  - A floor unit is held when the number of floor-to-floor steps (4 directions) to a capped unit is N or fewer.
  - Diagonal steps don't count.
- **On every break:**
  - When a wall piece breaks (gnawed, or by the cascade), or a floor unit falls, I recompute which units are held. This is the `Held()` flood fill I already have in GridBuild (the "can't take it down: left hanging" rule), extended to floor units.
  - Each unit that is no longer held gets a fall time: delay x (1 + its steps from the nearest unit that just lost its cap).
  - The units nearest the gap creak and go first, and the loss spreads outward at 0.6 s a unit.
  - If a support is rebuilt before a unit's time comes, the unit is held again and doesn't fall (rebuild under fire).
- **How it sits with the rule we already have:**
  - Coder 4's `BreakAbove` (SwarmLife) breaks, at once, any wall piece resting on a broken one. It finds pieces through `IBreakCell` bounds.
  - Floor units are **not** IBreakCells, so `BreakAbove` and the swarm's flow map never see them.
  - They hear about wall breaks through GridBuild's existing stage-3 callback.
  - **No change to Coder 4's files** for the 2-high version.
- **Can one rule serve all?**
  - Yes, in principle: "every piece needs a path to the ground; stepping up or down is free; floors may step sideways at most N units".
  - That would move `BreakAbove`'s job into Grid (mine), and Coder 4 would retire it.
  - I don't propose that now: `BreakAbove` is gated and works (3-high pen: 0 pieces left in the air in 5 of 5 runs). Merging the rules is a later cleanup, if the director wants walls to sag too.

## 3. What a falling unit does

- **The unit:**
  - Its collider goes off the moment it falls.
  - It drops with gravity (about 0.6 s from 2 m), tipping 10-25 degrees toward the gap.
  - It hits the snow, splits into 3 planks of debris that block nothing, and the debris fades after 6 s.
- **The player on it:**
  - He falls with it: the collider is gone, and his CharacterController falls normally.
  - **No fall hurt.** No fall hurt exists in the game today. Landing 2 m down among the pack is the punishment.
  - Option for the director: 10 health from a 2 m drop. It would be new code in Move/, which is not mine.
- **Bodies under it:** not hurt and not knocked down; only debris. This keeps swarm numbers and the gates stable. A knock-down could come later from Coder 4.
- **The ammo box on it:**
  - It falls with the unit and lands upright on the snow, keeping its magazines.
  - It still refills him within 1.4 m, now down in the fight.
  - If it lands inside a wall cell, it is moved to the nearest free cell.

## 4. What the swarm does about a floor

- **They gnaw the supports only.** This is the Lead's pick and I agree.
- With 2-high supports it costs nothing:
  - The walls under the floor are over the 1.5 m climb.
  - Wall-role bodies already go for the walls nearest the target (him or the fire). When he stands on the floor, those walls are the supports.
- The 1-high step piece is climbable; they go over it and down, and can't reach the floor from it.
- **"Climb onto the floor"** (today's climb) would need bodies standing on colliders: a swarm change, and it removes his high ground. Not proposed.

## 5. Seen and heard (recorded clips already in Sfx only; no new art: grey-box planks)

| Event | Seen | Heard |
|---|---|---|
| Place | A grey plank tile drops 10 cm onto the wall tops; the HUD line "a floor is laid: held by the wall below" | `log_drop_snow` and `wood_crack` (quiet, high), as a wall piece |
| Creak (the delay before a fall) | The unit shakes about 2 cm, tilts 2-4 degrees toward the gap, and drops a puff of snow dust; the HUD line "the floor gives way" (once per crumble) | `wood_crack`, low pitch, loud, on every unit as its creak starts |
| Fall | It tips and drops; its neighbours stay | `wall_smash_wood`, short |
| Land | Planks split on the snow and a debris puff rises | `log_drop_snow` (heavy) and `wall_smash_wood` (quiet) |
| Box falls | The box rides the unit down and lands upright with its stack shown | `log_drop_snow` and the box's existing `reload_end` clink |

## 6. Files, hours, gate

**Mine:**
- `Loop/Grid/GridBuild.cs`:
  - `Piece.Floor`;
  - placement and refusal;
  - `Held()` extended with floors and N;
  - the crumble queue;
  - the box on a floor;
  - two settings (N, delay).
- New `Loop/Grid/GridFloor.cs`: the unit's visual, collider, shake and fall.
- `Loop/Editor/SiegePlayTools.cs` and `GridPlayTools.cs`: `climbMaxM` 1.1 in the scene builders.
- A new `Loop/Editor/FloorPlayTools.cs` for the gate.

**Coder 4's:**
- Nothing, for the 2-high floor.
- Optional, about 6 lines in `Swarm/SwarmPlay.cs`: the two sliders on Alt+T. Otherwise they stay in the inspector.
- A 1-high floor would add about 5 lines to `Swarm/SwarmRig.cs` (capped cells not climbable).

**Hours: about 10.**

| Part | Hours |
|---|---|
| Floor unit, placement and refusal | 3 |
| Support rule and timed crumble | 3 |
| Box on a floor | 1 |
| Sound and shake | 1 |
| Gate and stills | 2 |

**The gate (FloorGate, windowed, in Survival_SiegePlay on the 8 m slab):**
- **a. Placing:**
  - On a 2x2 tower 2 high: 4 floor units placed.
  - A unit 3 cells from any cap is refused, with the reason.
  - A unit on a 1-high wall is refused, if we keep 2-high only.
- **b. Getting up:** he climbs the step, then the floor, using the real Space climb; he stands 2 m up.
- **c. Box:** a box placed on the floor refills him there.
- **d. Swarm (climbing on, defaults):**
  - 0 bodies ever above 1.6 m inside a capped cell.
  - Gnaws land on the supports.
- **e. Crumble:**
  - After a support breaks, every falling unit creaks for at least 0.5 s before it falls.
  - Fall times rise with distance (outward order).
  - 0 unheld units are left in the air.
  - He ends on the ground; the box lands with its stock and still refills.
- **f. Rebuild:** a support rebuilt inside the delay saves the units behind it.
- **g. Cost:** frame mean and p95 at 80 alive, next to 15.9 / 21.3 ms.
- **Stills:** his eye on the floor, mid-crumble (two units gone, one creaking), and after.
- **Errors:** 0.
