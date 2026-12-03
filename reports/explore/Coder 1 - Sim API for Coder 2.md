# Coder 1: Sim API for Coder 2 (the rebuild's API freeze, day 9)
Coder 1, 2026-12-03, rebuild day 9, branch `coder1/sim-split` (worktree `D:/Game Dev/GE-rebuild`). The plan is "Coder 1 - Sim-view split plan.md".

**From here the names and signatures below don't change** without a note to you through the Lead. Your fight work starts from this branch. I merge your commit into mine on day 12 (+5), then the golden check covers both.

## What it means for the fight files, in short
- **Almost nothing breaks.** The building classes kept their names, and `Building` is still a MonoBehaviour until day 10-11. So these all still work:
  - `b is Drill dr`, `Grid.At(tile)`, `Grid.all`, `Grid.Free`
  - `.wrecked`, `.Centre`, `.origin`, `.Damage()`
  - `Chest.All`, `chest.items`, `chest.TakeAt(i)`
  - `drill.buffer.Count`, `drill.buffer.Dequeue()`
- **Today the whole branch compiles with your files untouched.** There is one warning, in Gleaner.cs:280 (`eng.output.RemoveAt`, obsolete).
- **Four things to change on your branch**, each in its own section below:
  1. Raider damage goes through `Cmds.DamageBuilding`.
  2. Bars come off the engine through `EngineCore.Dock`.
  3. The Wall visuals move into a `WallView`.
  4. Unity null checks become `!= null`.

## 1. Ids: every building has a stable `int id`
| Signature | What it does |
|---|---|
| `Building.id` (int, not serialized) | Given once by `Grid.Register`, never reused. 0 = not registered. |
| `Grid.Get(int id) -> Building` | null if gone. |
| `Grid.byId` | The id map (read only). |
| `Views.Get(int id) -> View` | The building's view (its look). null if none. |

- Keep holding `Building` references where you do today (`chewers`, `WreckMarker`, `marks`). That is fine until day 10-11.
- New code and anything that might cross the network (later) should hold the **id** and look it up with `Grid.Get`.

## 2. Damage: `Cmds.DamageBuilding(id, amount, source)` (new, Cmd.cs)
```csharp
public enum DmgSource : byte { Unknown, Gleaner, Brute, Hunter, Siphon }
public static void Cmds.DamageBuilding(int id, float amount, DmgSource source);
// = Cmds.Send(new Cmd { kind = CmdKind.Damage, player = -1, id = id, f = amount, a = (int)source })
```
- **It applies at the start of the next sim step** (20 Hz, so up to 50 ms later), on the host. It calls the same `Building.Damage(amount)` as today: hp, wreck, `Ruin.Break`, `Fight.Broken++`, telemetry.
- **What gets dropped quietly:** a building that is gone or already wrecked, or an amount that isn't > 0. These are not counted as refusals (several bites on one tick are normal).
- **Calls to change (Gleaner.cs):**
  - `:213`: `bd.Damage(1f)` becomes `Cmds.DamageBuilding(bd.id, 1f, DmgSource.Gleaner)`.
  - `:339`: `ahead.Damage(brute ? 5f : 1f)` becomes `Cmds.DamageBuilding(ahead.id, brute ? 5f : 1f, brute ? DmgSource.Brute : DmgSource.Gleaner)`.
  - Any other direct `.Damage(` in the fight files changes the same way. `Fight.Chewed(ahead, this)` stays a direct call: it is fight-side bookkeeping, not world state.
- **Watch for this:** because the damage lands a step later, `b.wrecked` is still false right after you send. If code checks "did my bite wreck it" on the same frame, check on the next frame, or use `Ruin`/`OnWreck` (unchanged).
- **New field on `Cmd`:** `public float f` (a float payload). `Cmd.ToString()` prints it.

## 3. The engine dock: `EngineCore.Dock` (new, EngineDock.cs)
The bars the engine made and that wait on the shelf (or the old trays) are sim data with an id. Everything that takes bars goes through it, never by editing a list.
| Signature | What it does |
|---|---|
| `EngineCore.Dock -> EngineDock` | The dock. `EngineCore.output` is its old name, kept so callers compile. |
| `int Id` | The engine's building id (`Grid.Get(dock.Id)` is the engine). |
| `int Count`, `this[int]`, `Contains(t)`, `CountOf(t)`, `foreach` | Read the waiting bars (oldest first). |
| `IReadOnlyList<OreType> Bars`, `int Version` | For views (Version goes up on every change). |
| `int[] Zones()`, `int CountIn(zone)` | Shelf zones (0 iron, 1 any, 2 copper). `EngineCore.ShelfZones()` and `ShelfCount()` forward here. |
| `bool PickFor(Vector2Int from, Func<OreType,bool> ok, out OreType t)` | An inserter on `from` (open side, its shelf zone). |
| `bool TakeFromZone(int zone, out OreType t)` | The hand at the shelf. |
| `int TakeAll(OreType t, int max, List<OreType> into)` | The HUD's take button. |
| **`bool TakeLast(out OreType t)`** | **Raiders: the newest bar.** |
| `OreType TakeAt(int i)`, `void Clear()` | |
| `RemoveAt(int)` | **Obsolete**, only so Gleaner.cs compiles today. |

- **Call to change (Gleaner.cs:280):**
  ```csharp
  for (int k = 0; k < 2 && loot.Count < Cap && eng.Dock.TakeLast(out var bar); k++) loot.Add(bar);
  ```
- Only the engine's smelting adds bars (`Add` is internal).
- On day 10 the hand and HUD takes become commands. The raid take stays a direct host call: raiders are host-side AI, not a player.

## 4. Wall → WallView (Fight.cs `class Wall`, yours to do)
`Wall` has no sim state; today `Wall.Make` builds its look in place.
- **Split it like every other building:**
  - `Wall.Make(tile)` keeps only the sim part: `AddComponent<Wall>`, `kind/origin/dir`, `Grid.Register(w)`, then `Views.Spawn<WallView>(w)`.
  - A new `public class WallView : View` holds the look, moved as-is:
    - in `Build()`: the `Block` and `Cap` boxes, `WallFade.Apply(...)`, and setting the `Layers.Wall` camera layer on its transforms
    - `Draw(float dt)` can stay empty
  - Pattern to copy: `ChestView` in Views.cs, and `Chest.Make` in Machines2.cs:121. Put `WallView` in Fight.cs next to `Wall`, or in a new file of yours; either is fine.
- `CanRotate => false` and `OnWreck() => Fight.OnWallWrecked(this)` stay on `Wall`.
- **Gasket.cs:210** (`Wall.Make(t)`) needs no change.
- **The charred/wreck look:** `Building.Wreck()`/`Repair()` still swap materials on the building's renderers (Grid.cs:164-190). It works with the view's children because the view sits on the same GameObject until day 10-11.

## 5. Unity null checks
Today `bd && ...`, `!c ||`, and `if (b)` on buildings still work (Building is a MonoBehaviour). On day 10-11 the Building base becomes plain data, and those turn into compile errors. Please write `bd != null && ...` now in the lines you touch:
- Gleaner.cs:213, :266, :267
- Fight.cs:474, :507, :882

## 6. Other API changes in the rebuild (days 1-9) you might meet
- **Sim tick:** `Sim.Step()` runs at a fixed 20 Hz (`Sim.Hz`, `Sim.Dt`, `Sim.TickNo`, `Sim.Time` in sim seconds). `Sim.Alpha` is 0..1 between steps, for views.
  - Buildings tick there, not in `Update`.
  - Fight, Gleaner and the Director still run in `Update` (frame time). That is fine; nothing in the fight files needs to move onto the tick for step 1.
- **Commands:** `Cmds.Send(Cmd)`, `Cmds.OnResult` (event `(Cmd, CmdResult)`), `CmdResult { code, why, Ok }`.
  - Kinds: Place, Remove, Rotate, Rebuild, ClearRuin, Click, SetFilter, SetRecipe, Research, **Breach** (`a` = side, calls `Fight.StartBreach(side)`), **Damage**.
  - The bot and the player send them. The sim applies them at the start of each step.
- **Sleep and wake (day 8):**
  - `Building.asleep`, `Building.Touch()` (wakes it and its 4-neighbours).
  - Chest `TakeAt`, a drill's `buffer.Dequeue()` (now an `OreQueue`), and `Chest.Limit` (now a property) touch for you.
  - If you change a building's contents any other way, call `b.Touch()` after, or a sleeping inserter next to it won't notice.
- **Power (day 9):**
  - `Building.PowerNow` is this building's `Power.At(b)`, worked out once per sim step. The sim, `Lab.Powered` and the "no power" icon read it.
  - `Power.At(b)` itself is unchanged (`Dark` rules, `Needs`, `Covers`, `Level`).
- **Belts (days 4-7):**
  - Straight runs are one `BeltLine` (`Belts.Lines`, `line.id`).
  - `BeltTile` is a thin handle (`line`, `index`, `items`, `CanTake`/`Take`/`Drain`).
  - Belt items are no longer GameObjects (`ItemDraw` draws them instanced), so don't look for `"Item"` objects.
- **Unchanged:** `Ruin` (`Ruin.At`, `Ruin.Break`, `Ruin.ClearAll`), `Spill`, `Building.Wreck()/Repair()`, `MaxHp/HpFrac`, `Fight.Open[]`, `EngineCore.SideOpen`, `Layout.*`.

## Files of yours I did not touch
Fight, Fronts, Nest, Gleaner, Gasket, Director, HudFight and HudSurges are unchanged on my branch.
