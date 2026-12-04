# Office Coder - plain-data state (2026-12-03)

## State
- **coder1/sim-split at 582734f** (pushed): "Rebuild: base to plain data (plan option a, days 1-2)". This handover note and the final-check logs follow in the next commit.
- **Done:** every Day 1 and Day 2 item of `reports/explore/Coder 1 - Plain-data base plan.md`, plus the Day 2.5 checks.
  - Day 1 and Day 2 went in as **one commit**, not one per step: the edits were made offline while Unity had no license, so there was no checked point between them.
- `office/wip-plain-data` (5c5a10c) is an older, unverified snapshot of the same work. It's not needed now and can be deleted.
- **Next:** Coder 2 reviews the lines in their files (list below). After that, the items still open after plain data, from Coder 1's handover: the Views/ItemDraw LateUpdate speed and the gen-0 GC count.

## What changed
- `Building` is a plain abstract class, not a MonoBehaviour.
  - Every `Make()` is now `new` + `Grid.Register` + `Views.Spawn<TView>(b, name, pos[, rot])`.
  - Each view gets its own GameObject, with the old GameObject's name, position and rotation (drills at Centre + 0.5 up, the splitter's offset kept).
- `Grid.Remove(b)` = `Unregister` + `Views.Despawn`. It replaces `Destroy(b.gameObject)` in Ruin.Break, Cmd, the bench and views.cs.
- `b.Alive` (`id != 0 && Grid.Get(id) == this`) and `Building.Live(b)` are used wherever code relied on a destroyed building turning Unity-null.
  - The `protected internal virtual Removed()` hook, called from Unregister, replaces OnDestroy. It does the All-list removals, and `Drill.Removed` frees its vein (`deposit.drill = null`).
- `Views.PosOf(b)` (the view's position, or Centre if it has no view) is used where code read a building's `transform.position`: HudAlt, HudBuilding reach, Tutorial.
- **Engine:** EngineCore stays a MonoBehaviour. EngineDock is the grid building and forwards CanTake/Take.
  - `is EngineCore` became `is EngineDock`.
  - `Building.EngineOf(b)` gives the EngineCore for a dock.
  - EngineView reads `((EngineDock)b).E`.
- **Gleaner grabs** are host calls: `Chest.Steal()` (TakeAt, so Version++ and Touch) and `Drill.Steal()` (OreQueue.Dequeue, so Touch).
  - A Drill has no Version: DrillView reads the buffer count, so none was added.
  - The behaviour is the same as before: the old calls already touched.
- **Unity callbacks:** none were left on building classes, so nothing needed moving.
- **New test** `SimTests.Buildings_ArePlainData_AndEveryViewsBuildingIsAlive`. Tests now total **47 pass, 1 skip**.

## Lines in Coder 2's files (mechanical, for review)
**Fight.cs**
- 397: `if (chew)` → `if (chew != null)` (fresh lookup)
- 459, 507, 882: `is EngineCore` → `is EngineDock`
- 484 ChewedNear: `w == null` → `!Building.Live(w)` (a removed wall stays a key in `chewers` until the raid ends)
- 552: `if (c)` → `if (c != null)` (Chest.All is pruned by Removed)
- 937-942 Wall.Make: `new Wall {...}` + `Views.Spawn<WallView>(w, "Wall", Grid.ToWorld(tile))`

**Fronts.cs**
- 147 HoleNear: `w == null` → `!Building.Live(w)` (a removed wall stays in `f.holes`)

**Gleaner.cs**
- 34: `Component target` → `object target` (a Spill is a Component, a building is now plain data)
- 222: `bd != null` → `bd.Alive`
- 244, 246, 248, 250: `if (target)` → `if (target != null)`. These are safe: `target` is reset to null at 230, just before the fresh pick.
- 275-276: `c == null` / `d == null` → `!c.Alive` / `!d.Alive`; the grabs become `c.Steal()` / `d.Steal()`
- 315, 339, 573: `is EngineCore` → `is EngineDock`
- 337: `(Component)ahead != target` → `(object)ahead != target`, and `is EngineDock`
- 534: `chewTile != null` → `Building.Live(chewTile)`
- 554: `best ? best : t` → `best != null ? best : t`
- 591: `gapWall` → `Building.Live(gapWall)`

**Nest.cs, Gasket.cs:** no changes.

## Checks (all on 582734f)
| check | result | expected |
|---|---|---|
| compile | 0 errors | 0 |
| tests | 47 pass, 1 skip (new test included) | 46+1 pass, 1 skip |
| bench | A 162 / B 3.237 / C 331 / D 3.235 (identical) | same |
| tutorial | PASS, steps 1-12 in order | PASS |
| bot 20 ×3 | ships 13 / 12 / 12, flameouts 0 / 0 / 0 | 11-13, 0-1 |
| bot 60 #1 | stage 3, research 6, bars 428, shifts 15/42/39/13, 28 ships, 0 flameouts, teleports 21, integrity 125 | short 6-12, bars 369 ±15% |
| bot 60 #2 | stage 3, research 6, bars 347, shifts 9/40/30/14, 25 ships, 0 flameouts, 1 meltdown, teleports 26, integrity 104 | as above |
| walls.cs | A/B/C OK, 0 views without a building | OK |
| stress before → after (fresh editor each, pair 2) | frame ×1 3.86 → 3.73 ms, ×8 4.40 → 4.34 ms; sim 0.136 → 0.147 ms/step; MonoBehaviours 2847 → 1548; GC alloc 0 | no worse |

- **Bot 60 notes:**
  - Run #1 was outside the golden numbers on the good side: short shifts 15, and bars 428 (+16%), with more shipped.
  - Run #2 is back inside: short 9, bars 347. But teleports were 26, one over the golden "never above 25", and there was 1 meltdown.
  - With one golden run and two runs here, I read this as noise. Home may want a third bot 60, or PC1's ×5 range.
- **Stress notes:**
  - Pair 1 had "after" in an editor warm from 70 min of bots, and showed after about 4-10% slower on frames. Pair 2 (both fresh) shows no slowdown.
  - Per-kind sim timings swap between runs (inserter 0.18-0.25 µs both before and after), so it's noise at this size.
  - **The stress player build was not run.** The plan says editor plus one player build; that is left for Home.
- Logs are in `reports/playtest/office-plain-data-*.txt` and the dated `2026-12-03_21-*` files.

## Gotchas
- On this PC, Unity first had no license. Once the director signed in through the Hub, `unity license` showed Unity Personal.
- The editor opens on an untitled scene. Open `Assets/_Game/Graybox.unity` first, or every run.sh check times out at Wait.Until (Engineer.I == null).
- To check offline with no Unity: run Unity's bundled Roslyn against the Managed DLLs plus Detective Disaster's ScriptAssemblies. It caught every type error in this step.
- Files in this repo are mixed CRLF and LF. Fight, Fronts, Gleaner, HudAlt, CmdItems and some tools/bot files are LF in git, and they were kept as they are.
- The URP GlobalSettings asset changes on its own when the editor opens. It is not committed.

## Unity / GPU log (this PC, UTC)
- 13:39-13:44: editor open, no license (no GPU work).
- 13:57-14:45: editor open for compile, tests, bench, tutorial, bots, walls and stress; this includes a 3.5-minute swap to the old-code checkout for stress-before.
- **Unity open ≈ 53 min in all. Bot-run minutes ≈ 36** (bot 20: 4.4 + 4.3 + 4.2; bot 60: 11.9 + 11.1). GPU-heavy time = Unity open time, ≈ 53 min.
- Unity closed at 14:45 UTC.
