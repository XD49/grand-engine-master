# 2026-12-10 Coder 4 - S0-SNOW-MERGE study (step 1 only, read-only)

Branch `survival/snowmerge-study` off trunk f5680018. No code changed. This reads the trunk code against the draft brief
(`reports/Lead - S0-SNOW-MERGE brief (DRAFT).md`).

## Cons first

- **Step 1 is more like 3-5 coder days than 2-3** (my estimate is at the end). The four snows do not only store different numbers. They mean different things by a footprint, they write at different times, and one of them (Snow) keeps a second private copy of the snow.
- **Two footprint models collide.**
  - Move: a step turns loose snow into **packed** snow, which stays as firm support and changes how deep you sink.
  - Snow: a step takes depth away into a **Pressed** debt, and new snow refills it. Nothing stays firm.
  - Only one can be kept. I propose Move's, plus "new snow falls as loose on top", which also refills the track. Snow's "track fills" test must then be re-written, not just re-run.
- **Snow keeps its own copy and writes it back late.**
  - `SnowField.Depth/Pressed` is a full second snow layer.
  - It reaches the ground (`GroundData` edits) only a few chunks a frame, and only once a cell changed by 1 cm.
  - So today the walker and the dig read snow that is behind the drift.
  - Merging means deleting that copy, so the drift writes the one layer directly. That is the biggest single change.
- **The snow is not conserved today.** The S0-SNOW report says a blizzard makes about 50% more snow than falls. That comes from mapping the 1 m drift onto the 0.5 m snow by smooth blending. One grid fixes the cause, but the drift amounts will change, and the director may notice drifts look smaller.
- **The world is 2 km, not 1 km.** `WorldSettings.worldSize` is 2048, streamed in 64 m pieces. "A 1 km valley" in the brief is the old number.
  - At 0.5 m a 2 km world is about 16.8 million points, four times the brief's count.
  - A whole-world dense snow array is still possible (see the cost check), but per-piece storage is safer.
- **Snowfall and drift touch every cell today.** In a game-sized world they must run only in a window, plus a lazy catch-up when a place is loaded. That is new design, not a merge. Step 1 cannot just "keep the three weather presets working" over the whole map; it needs the window from step 3 at least in a simple form, or snowfall made lazy.
- **My Dig op-log replay does not survive.** It rebuilds the ground by replaying the player's ops (used when the ground option is switched, and by the F5/F9 save). Once wind, snowfall and feet also change the snow, a replay no longer gives the same world. In the merged scene the option switch goes, and the debug save stores the layer instead.
- **Fine ground options B and C (`FineGround`, `FineMesh`) do not fit one 0.5 m grid.** The director picked A. I propose B and C stay in the Survival_Dig3 scene only and are not ported.
- **Saves get big.** World saves store one `CellEdit` per changed point. After a snowfall every point has changed, which means millions of dictionary entries. Snow must leave `CellEdit` and be saved as a packed block per piece. This is debug-save only in this job, but the format decision is made here.

## (1) What each scene stores today

| Scene | Snow data | Cell size | Who writes it |
|---|---|---|---|
| **Survival_Move** | `GroundData.snow[]` (generated depth, dense float). `CellEdit.Snow` and `CellEdit.Packed` in the sparse edit dictionary; loose = snow - packed. `SnowPrints`: a sparse fine press map (`Dictionary`) for the drawn prints and trench. | 0.5 m ground; prints 0.1 m (fineDiv 5), sparse | `MovePack` (packs under feet, plough pushes loose aside) through `IPointGround.SetPointEdit`; `SnowPrints.PressDisc/PressBox` for the view. Reads: `Walker` via `IFirmGround.FirmHeight/LooseDepth`. |
| **Survival_Dig3** (Dig2 code) | Option A: `CoarseField` writes straight into `GroundData` (`ChangeSnow`, `ChangeGround` → `CellEdit.Snow/Ground`). Options B/C: `FineGround`, a sparse fine dictionary (S, and G in C) plus a coarse summary written back to `GroundData`. The op log `List<DigOp>`. | 0.5 m (A); 0.25 m / 0.125 m fine (B/C) | `Dig2Rules` (scoop, throw, pick, raise, level, slump) through `IDigField`. It ignores `Packed`: scooping a trodden path can leave packed > snow. |
| **Survival_Snow** | `SnowField.Depth[]` and `Pressed[]` (dense float, its own copy) plus `wallFine[]`. `DriftSim` (dense, 1 m): Ground, Snow, Shelter, Carry, Flow, Blocked, ObstacleTop, GroundSlope. Written back into `GroundData` edits by `WriteSome`, 2 chunks a frame, 1 cm step. | 0.5 m live; drift 1 m (cellsPerDrift 2) | `SnowField.Step` (snowfall + drift, fine→coarse→fine), `Press` (tracks), shovel, fire melt, `SetWall`. Reads: `Felt` (shelter, feels-like), the walker (late, through `GroundData`). |
| **Survival_World** | Per 64 m piece, a generated `GroundData` (snow dense float), rebuilt from the seed when it loads. Player changes go in `WorldStreamer.edits`: `Dictionary<piece, Dictionary<point, CellEdit>>`, saved by `WorldSave` as a list of edits. | 0.5 m; 2048 m world; far land 16 m | `WorldGen` (makes snow depth), `MovePack` through `WorldStreamer` as `IPointGround`. No dig, no drift. |

## (2) The one layout I propose

**A. A new Core `SnowLayer`: two dense numbers per ground point, owned by the place, not an edit.**
- `loose` (m, float) and `packed` (m, float), on the same points and indexing as the ground: 0.5 m.
- Rules on it:
  - Snow on a point = packed + loose.
  - Removing snow takes loose first, then packed.
  - Packing turns loose into packed at the density.
  - New snow is always loose.
- It is one class used by every system. All writes go through it (`AddLoose`, `Pack`, `Take`, `Set`).
- Each write marks a dirty chunk. One budgeted queue rebuilds meshes and colliders.
- **Storage:**
  - Per 64 m piece: 129 x 129 points x 2 floats = 133 KB a piece.
  - Kept for every piece the player has visited; the rest is made from the seed when it loads.
  - A single-scene valley uses one piece-sized array for the whole valley.
- **Ground stays where it is:** `GroundData` keeps ground, ice, water and kind, and `CellEdit` keeps Ground and Ice. Snow and Packed leave `CellEdit`.

**B. The drift stays a rule set on a coarse grid, run on a window and writing the one layer.**
- `DriftSim` keeps its maths. It gets a `Region` (the window) and works on the layer's points directly, at 1 m (2x2 points).
- The change goes straight back with conservation (no smooth blend), so no snow is made.
- Shelter is cached and recomputed only when the wind turns or the ground changes in the window.

**C. Snowfall becomes lazy outside the window.**
- Each piece stores "snow last brought up to date at weather time T".
- When a piece loads, or the window passes over it, it catches up in one step with the snowfall since T (layer 3 / step 4 later makes this smarter).

**What happens to today's code:**

| Code | Fate |
|---|---|
| `Core/GroundData` | **Stays** for ground/ice/water/kind; its `snow[]` becomes the generated start for the layer. `CellEdit.Snow/Packed` are **removed** (small Core change, listed). |
| `Core/IFirmGround`, `IPointGround`, `Walker` | **Stay**; `FirmHeight`, `LooseDepth`, `PointLoose`, `PointPacked` read the layer. |
| `Core/SnowPrints` (fine prints, view) | **Stays** as view detail; reads the layer for the top. |
| `Core/GroundChunks` | **Stays**; the dirty queue moves to one shared budget. |
| `Move/MovePack`, `MoveRules`, `MoveBody` | Rules **stay**; `MovePack` writes the layer (`Pack`, `Take`), not `CellEdit`. |
| `Dig2/Dig2Rules` | **Stays** (pure on `IDigField`); `CoarseField.Snow/AddSnow` → the layer, taking loose before packed. |
| `Dig2/FineGround`, `FineMesh`, option switch, op-log replay | **Not ported**: stay in Survival_Dig3 only. |
| `Dig2/Dig3Stake`, `DigSave` | Stake **moves into the merged rig**; the save stores the layer per piece, not ops. |
| `Snow/SnowField` | **Replaced**: its Depth/Pressed copy and `WriteSome` go; a thin window adapter feeds `DriftSim`. Press/fill rules are replaced by Move's packing (see conflicts). |
| `Snow/DriftSim` | **Stays**, gains a region step and cached shelter. |
| `Snow/Felt`, `SnowHud`, fire melt | **Stay**; melt writes the layer. |
| `World/WorldStreamer`, `WorldGen` | **Stay**; the streamer owns the per-piece layers and answers `IPointGround` from them. |
| `World/WorldSave` | Ground edits **stay**; snow saved as one compressed block per visited piece (debug save). |
| `Dig/*` (S0-DIG v1: pieces, `PlacedPiece`) | Not part of the snow merge; a placed piece can feed the drift as an obstacle later. |

## (3) Conflicts I expect, and the order

**Conflicts:**
1. **Footprint model:** Move's packed vs Snow's Pressed debt. Decide once. My pick is Move's; new snow lands as loose on top and refills the track.
2. **Who owns a cell's depth:** today Dig and Move write `GroundData` at once, while Snow writes its copy and syncs late. With one layer everyone writes now, and the view catches up through the budgeted queue.
3. **Dig vs packed:** the shovel and level must take loose then packed. Is packed harder to scoop? I say no for step 1.
4. **Two slope limits:** Dig2's slump angle vs the drift's hold and repose angle. A heap thrown by the shovel would be slumped by Dig and then slid again by the drift. Use one repose angle in one settings asset.
5. **Ground change under the drift:** a dug hole or raised bank changes `DriftSim.Ground` and `GroundSlope`, which are precomputed today (`FinishGround`). A dirty-region refresh is needed, and the shelter cache must drop in that region.
6. **Walls:** `SnowField.SetWall` sets drift flags and zeroes the snow under a wall. In the merged world, obstacles must come from one source: raised ground reads as height on its own; placed things register as obstacles.
7. **Conservation:** removing the fine/coarse blend changes how big drifts get. The Snow tests (lee pile > front > open) should still pass, but the numbers move.
8. **Settings:** four copies of the valley settings and three rule settings (Move, Dig2, SnowTest) hold overlapping numbers (snow density, repose, track keep share). Merge them into one snow settings asset plus each system's own.
9. **Tests:**
   - Move's and Dig's tests build a `GroundData` and read `CellEdit.Snow/Packed`; Snow's tests read `SnowField.Depth`. All of these need porting to the layer.
   - The rule tests themselves can stay, but every set-up changes.
10. **World streaming:** pieces load on a thread (`Job`/`Prepared`). The snow layer of a piece must be made or restored on that thread too, and must not be written while a job holds it.

**Order (each step keeps the old suite green):**
1. Core `SnowLayer` + tests (loose/packed rules, take order, conservation, dirty chunks), alone.
2. `GroundData` reads snow from the layer; `CellEdit.Snow/Packed` removed; `IFirmGround`/`IPointGround` answered by the layer. Move's tests ported → Move scene still passes.
3. Dig2 option A on the layer (`CoarseField`) with take-loose-then-packed → Dig3 check still passes.
4. Snow: drop the `SnowField` copy, `DriftSim` on a region of the layer with Move's footprints → Snow tests ported, presets checked.
5. World: per-piece layers in `WorldStreamer`, lazy snowfall catch-up, debug save → World tests.
6. One scene: the world valley with the walker, the dig rig, snowfall and the windowed drift. One check walks, packs, digs, throws, levels and snows in the same place, and reports the ms.

## (4) Cost check, 1 km at 0.5 m (and the real 2 km)

| | 1 km | 2 km (the real world) |
|---|---|---|
| Points | 2001² ≈ 4.0 M | 4097² ≈ 16.8 M |
| Snow layer, 2 floats | 32 MB | 134 MB if all dense; per visited piece 133 KB each, e.g. 200 pieces = 27 MB |
| Snow layer, 2 x ushort mm (option) | 16 MB | 67 MB |
| Today's ground as dense arrays (4 floats + kind) | 68 MB | 285 MB (today it is not dense: only loaded pieces) |
| Today's way (snow in `CellEdit` dictionary, ~60 B an entry) after one snowfall | ~240 MB + GC | ~1 GB: **not possible** |
| Drift at 1 m, dense | 1 M cells, 8 arrays ≈ 32 MB | 4.2 M ≈ 134 MB: **only as a window** |
| Coarse layer 3 at 4 m (step 4) | 62.5 k cells, <1 MB an array | 262 k cells, 1 MB an array |

My advice is float, per piece:
- ushort millimetres round away slow snowfall: 1 cm an hour is 0.003 mm a frame.
- With ushort, the catch-up would need a remainder kept elsewhere.

**Must never run over every cell, every frame:**
- snowfall (lazy outside the window)
- drift and shelter (window only; shelter cached)
- fine↔coarse averaging (gone)
- `Total()`-style sums (tests and debug only)
- `SetWall`-style full-grid loops (region only)
- save or serialise
- mesh/collider rebuilds (dirty chunks, budgeted)
- `GroundChunks` hide/unhide scans

**Window cost:**
- Today's drift is about 0.8-1.2 µs a 1 m cell (37-57 ms on 195 x 245).
- A 60 m radius window is 120 x 120 = 14.4 k cells, so about 11-17 ms a step, even before any savings.
- To reach the brief's 2 ms: shelter every 4-8 steps (it is most of the cost), and the step spread over about 6 frames (one drift step every 0.1 s).
- That is step 3's job, but step 1 must at least not run the old whole-valley step on a big map.

## (5) Honest day estimate

| Part | Days |
|---|---|
| SnowLayer in Core + tests | 0.5 |
| GroundData/CellEdit change + Move on the layer + Move tests ported | 0.75 |
| Dig2 option A on the layer + take order + Dig3 check | 0.5 |
| Snow: drop SnowField copy, DriftSim on a region of the layer, footprint model, Snow tests ported | 1.0 |
| World: per-piece layers, threaded load, lazy snowfall, debug save | 0.75 |
| One merged scene + one check + the three presets + fixes | 0.75 |
| **Total** | **about 4.25 days** (3.5 if World streaming waits and step 1 runs on one fixed valley; 5 if the footprint model or the threaded load fights back) |

So the brief's "2-3 days" is low. If the director wants it in 2-3 days:
- do step 1 on one fixed 512 m valley (not the streamed world);
- keep the snowfall simple in a window;
- move the world/per-piece part into step 4.

That cuts about 1 day and moves no risk out of the job, only later.

## Cell layout for step 2 (Coder 3: target this)

Approved 10 Dec. Step 1 builds this. It is the same indexing `GroundData` uses today, so a function written against plain arrays works on a valley, a world piece or a test grid.

- **Points, not cells.** Point (i, j) sits at `Origin + (i, j) * Cell` in world x, z.
  - `Cell` = 0.5 m.
  - Arrays are row-major: `n = j * Nx + i`, with `0 <= i < Nx`, `0 <= j < Nz`.
  - A world piece is 64 m = 129 x 129 points; neighbouring pieces share their edge points.
- **Per point, the snow is two floats in metres:**
  - `Loose[n]`: soft snow on top.
  - `Packed[n]`: firm snow under it.
  - The snow depth is `Loose + Packed`, and the snow top is `ground + Loose + Packed`.
  - New snow is always loose. Removing snow takes loose first, then packed.
- **Ground:** `float Ground[n]` (world y) and `GroundKind Kind[n]`. Rock and ice hold snow like soil; lakes have `Water[n] > Ground[n]`.
- **Born-drifted (step 2) proposed signature, grid-independent, in Core:**
  `static void BornDrift(float[] ground, float[] loose, int nx, int nz, float cell, Vector2 windToward, BornDriftSettings s)`
  - It reshapes `loose` in place.
  - It keeps the total: the sum of `loose` stays the same within 1e-4 relative.
  - It is deterministic for the same inputs. A world piece calls it on its own arrays with a margin, so edges match their neighbours.
  - It never touches `Packed`; at generation nothing is packed.
- **Step 1 keeps the existing `GroundData` API** (`SnowAt`, `PackedAt`, `LooseAt`, `FirmAt`, `ChangeSnow`, `EditAt`). Only the storage behind it becomes the two dense arrays, so step 2 can also just call `GroundData.SetGenerated` with the drifted depth.
