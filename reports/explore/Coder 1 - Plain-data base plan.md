# Coder 1: plain-data base plan (rebuild, after the day 12 merge)
Coder 1, 2026-12-03. This is the plan only. The Lead OK'd it and option a (I make the mechanical lines in Coder 2's files). It's on HOLD until the Lead says "go" (token freeze decision).
Measured in GE-rebuild at 821d9be.

## What becomes plain data, what stays a MonoBehaviour
- **Plain C# data:**
  - `Building` (Grid.cs) and every subclass: Chest, Rack, ComboArm, Crossing, Inserter, BeltTile, Splitter, Drill, Smelter, Forge, Assembler, Lab and Wall.
  - `Grid.all`, `Grid.map` and `Grid.byId` hold these objects, as today.
  - `EngineDock` (already plain, day 9) becomes a `Building` and takes the engine's grid slot (trays, shelf, the inserter side).
- **Stays a MonoBehaviour:**
  - **The views.** Each view gets its own GameObject, which `Views.Spawn` creates at `Grid.ToWorld(origin)`. Views draw, play sounds and hold Unity objects.
  - **EngineCore.** It owns the rev game, the camera, the beam, sounds and Update timing (the plan's "engine stays a MonoBehaviour with a sim dock"). It no longer is a Building. It links both ways with its dock (`E.Dock`, `dock.E`), so the 78 `EngineCore.I` uses don't change.
  - Deposit, Gleaner, Ruin, Nest and the other fight actors stay as they are. They aren't grid buildings.
- **Why:** the sim (host) has to run without GameObjects, for zones far away, outposts, save/load and co-op. Anything that draws or needs frame timing stays on the view side.

## How lookups change
- **`Grid.Get(id)`, `Grid.At`, `Grid.all`, `Chest.All`, `Rack.All`, `ComboArm.All` and `Lab.All`:** unchanged. They already hold the objects.
- **`if (b)` / `!b`:** a plain class has no bool conversion, so the compiler finds every one. Each becomes `b != null`.
- **Unity-null after removal:** a removed plain building doesn't turn null. The spots that relied on it use a new `b.Alive` (`Grid.Get(b.id) == b`):
  - Gleaner targets
  - WreckMarker
  - cached neighbours (inserter, belt line)
  - BotPlayer's held references
  - walls.cs
  - the `b == null` checks in Gleaner 275-276
- **`.gameObject` / `.transform` / `AddComponent<Chest>` / `Destroy(b.gameObject)`:** about 30 lines in 20 files.
  - Make() becomes `new Chest { ... }` + Register + `Views.Spawn`.
  - `Destroy(b.gameObject)` (Ruin.Break, Cmd remove) becomes `Views.Despawn(b)`.
  - Anything that needs a building's position uses `b.Centre`, or `Views.Get(b.id).transform` for looks only.
- **The `is EngineCore` / `as EngineCore` checks (34 in 14 files):** they become `Building.EngineOf(b)`, which returns the EngineCore for its dock or null.
- **GetComponent on a Building:** none found. Nothing finds a building through physics, so there are no colliders on buildings to move.
- **Scene references:** buildings are made in code, not saved in scenes. Before the merge, a GUID search of the scenes for the building scripts confirms this. Their .cs files keep their names, so the GUIDs stay.
- **Unity callbacks on buildings** (a few Update/Start/coroutine bits in Deposit.cs, Machines2.cs and Lab.cs): they move into Tick (sim) or into the view (looks).

## Fight-side direct mutations still there after the merge
| where | what | becomes |
|---|---|---|
| Gleaner.cs:275 | `c.TakeAt(...)` off a chest | host call `Chest.Steal()` |
| Gleaner.cs:276 | `d.buffer.Dequeue()` off a drill | host call `Drill.Steal()` |
| Gleaner.cs:289 | `eng.Dock.TakeLast` | already a host call |

- Each is a **host call, not a command.** Raiders run on the host inside the sim's frame, the same as `DamageBuilding`.
- A command only exists for something a remote client asks for. A client never steals.
- Each host call also does the building's Version++ and `Touch()`, so the views and sleep stay right. Today the chest and drill grabs skip that.

## Save/load and co-op
- **Easier:**
  - A save becomes "write Grid.all + belt lines + engine dock". Load becomes `new` + Register + Spawn views. There's no GameObject graph to rebuild.
  - Join (co-op) = send the host's save, then the client spawns views only.
  - Far zones can run the sim without views. That's the outposts' "keeps producing while away".
- **Blocks nothing.** Still open for later: the views' own state (pops, beam timers) isn't saved, which is fine. Stable IDs are already in.

## Order of work (about 2.5 days)
1. **Day 1:**
   - `Building` becomes a plain class. Make() becomes `new` everywhere.
   - `Views.Spawn` gets its own GameObject, and `Views.Despawn` is added.
   - `b.Alive` and the `if (b)` fixes.
   - The mechanical lines in Coder 2's files.
   - Compile clean, then the tests.
2. **Day 2:**
   - EngineDock becomes the grid building, plus `EngineOf`.
   - The Unity callbacks move into Tick or the views.
   - The Gleaner host calls.
   - A new test: no Building is a UnityEngine.Object, and every view's building is alive.
3. **Day 2.5:**
   - The checks: bench, tests, tutorial, bot 20 ×3, bot 60 ×1, walls.cs, and stress before/after (editor plus one player build).
   - Report, with a list of every line in Coder 2's files.

**Risks:**
- A missed Unity-null check leaves a "ghost" building referenced after removal. `b.Alive` and the orphan test catch it, and so does walls.cs C.
- Engine inserters and the trays move to the dock, so feeding the engine could break. The tutorial and the bot runs catch that.
- Views own their GameObject now, so view children positioned relative to the building's GO need the same root position. ViewsTests and the 16-15 views screenshots compare them.
- One-time editor cost: none. No scene or prefab edits are expected.

## Files it touches
- **Mine:** Grid.cs, View.cs/Views.cs, Deposit.cs, Machines2.cs, Assembler.cs, Lab.cs, EngineCore.cs, EngineDock.cs, Cmd.cs, CmdItems.cs, Ruin.cs, Power.cs, Layout.cs, Engineer.cs, BotPlayer.cs, HudBuilding.cs, HudAlt.cs, Combo.cs, Surges.cs, StrikeCall.cs, Tutorial.cs, FCamCut.cs, BarDrop.cs, Bootstrap.cs, the editor tests and tools/bot/walls.cs.
- **Coder 2's files (mechanical lines only, listed for their review):**
  - Fight.cs: Wall.Make, about 3× `.gameObject`, the `is EngineCore` checks
  - Gleaner.cs: the 3 grabs, `is EngineCore`, `.transform`
  - Nest.cs, Fronts.cs, Gasket.cs: 1-3 lines each
- **Coder 2 in separate files:** nothing worth splitting off. The fight lines are mechanical, and they must land in the same compile as the base. Coder 2 can review the list and then re-run their fight checks on the result.
