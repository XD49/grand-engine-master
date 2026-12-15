# 2026-12-15 Coder 2 - ITEMS-1 hand-over (for a fresh chat)

The old chat is past 75% context, so step 3 starts in a fresh chat. Read this first, then `2026-12-15 Coder 2 - ITEMS-1 steps 1-2.md`.

## Where things are
- Work only in **D:/Game Dev/GE-coder2-t2**, branch `survival/items` (tip 33c4dbf5 + this file).
- The director's editor runs on D:/Game Dev/GE-coder2. Don't touch it, and don't touch D:/Game Dev/GrandEngine either.
- Stay on base 3679cfce (survival/oneworld) until the Lead names the commit with Coder 4's point call.
- Push only `survival/items`; the Lead merges. No mp4 in commits.
- Before committing, revert `GrandEngine/ProjectSettings/TimeManager.asset` and `DynamicsManager.asset` with `git checkout --`.
- Commits end with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
- Do not touch: Assets/_Survival/Terrain/*, GroundData.cs, GroundWindow.cs, GroundChunks.cs, FireScene/Editor/Biome1Stills.cs, Felt.cs, SnowRig.cs.
- Report to the Lead with SendMessage to `bridge:session_01YRMHygvrLZU8q2f59GCjEZ`, cons first. send-mail.ps1 is blocked; don't try to bypass that.
- Batch, no Play:
  `"C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Unity.exe" -batchmode -quit -projectPath GrandEngine -logFile <log> -executeMethod GE.Survival.Items.EditorTools.ItemsTools.Proof`
  (also `...ItemsDiag.Run`).
- Batch Play check: drop `-quit`; the method enters Play itself and calls EditorApplication.Exit. See `Snow/Editor/SnowSceneTools.cs` Check for the pattern.
- Suite: `unity test --mode EditMode -o <xml> .` in GrandEngine. It gives 512/502/1 failed/9 skipped. The 1 failure is ForestStandTests.CostOfABurningStand (timing); the Lead routes it.

## Code (Assets/_Survival/Items/)
- `ItemRules.cs`:
  - enums Place, TreeKind, GreyShape, Carry;
  - `ItemRule` row;
  - `ItemTable` ScriptableObject (beatM 25, cellM 64, rows; `Default()` = the sheet v02).
  - The asset is `Items/Settings/ItemTable.asset`. MakeTable keeps an existing asset, so delete it to pick up new defaults.
- `LandFacts.cs`:
  - `ILandFacts`: Sub, Height, SlopeDeg, WindShare, Water, NearRunning, TreesIn, NearestTree, Spawn.
  - `ValleyLandFacts(TerrainGen)` holds the stand-ins:
    - the river line is bucketed at 32 m;
    - the water edge is a 16-direction march (1 m steps, then halved 4 times);
    - the bend is the line's turn over ±max(20, 3 half widths) with a 20 deg minimum;
    - trees copy TerrainTrees' 40 m cell rule (DefTree* constants).
- `ItemPlacer.cs`:
  - candidates per (cell, row) are pure and cached;
  - kept = no higher-ranked candidate of the same row within spacingM, or of any beat row within beatM;
  - `Members` expands patches;
  - Key `cx:cz:id:K.member`;
  - its own SplitMix Rng.
- `Editor/ItemsTools.cs`: MakeTable, Proof (1 km pictures + proof.html into reports/playtest/2026-12-15_items1/). `Editor/ItemsDiag.cs`: water and open-ground stats near the river.
- `Tests/ItemsTests.cs`: 7 tests on a FakeLand (river along z=0, Bend by the sign of x).

## The Lead's step 3 rulings (12-15)
1. River bank: no sub-biome filter (done). Keep the subs field.
2. Tree things must sit at trees that really stand in the scene. If the stand-in and TerrainTrees disagree in the scene, report the number.
   - TerrainTrees spawns only within radiusM 300 of the player, places at most 24 cells a frame, and uses GroundY (the snow surface).
   - Compare its "dead tree" children (via T.WorldPos) with `ValleyLandFacts.TreesIn`.
3. Hand-built valley bank things near zero: at most 30 minutes on why. Net first.
4. **Cost.** At most one cell per frame, off the main thread if the land read allows it, otherwise sliced. Prove it: the worst frame while walking with items on vs off. Coder 4's walk gate has worst frames of 33-49 ms against 50.
   - Idea: run Cands per (cell,row) as a coroutine/budget with a per-frame time cap (for example 2 ms), cells queued nearest first.
   - Check whether ValleyMap reads are thread-safe before threading. SubSmooth uses Noise; ValleyMap may have shared buffers (`wbuf` in TerrainGen.SampleAt is shared!). So likely not thread-safe; slice on the main thread.
5. Placeholder amounts, marked as Lead placeholders in the table: at least 3 boulders and at least 1 machine in each 1 km square round the spawn, on all five maps. Grass stays.
   - Today it's boulder 2/1/0/0/0 and machine 0/1/0/0/1.
   - Ways to loosen: raise perHa, cut minM (tree distance), let boulders take Burned as well as Open, drop the machine's 30 m spruce/side ring to 15 m.
6. Bank density per metre of bank instead of per hectare: add a row field `perBankM` (tries per metre of bank). Sample along the river line inside the cell, not random points: walk the bucketed segments in the cell, step = 1/perBankM, offset sideways to the band.
   - This also fixes the cost: no random tries far from water.
7. **Before step 3:** in net_seed1, cobble sits almost only on narrow side arms; the wide main bends round the spawn have nearly none. Find out why, and report cobble and edge rock per river width class (RiverHalfWidthAt at the nearest point).
   - Suspects: the edge march's reach (WaterLine uses reach 3, GravelBar maxM+2 = 5) is shorter than a wide river's half width, so a land point's nearest-water search works but `NearestRiver(w,16,...) && dr <= RiverHalfWidthAt(k)` may fail on wide water, so it isn't classed Running.
   - Also the bend window, 3 half widths, may be too long or short on wide bends.
   - Diag: within 20 m of the river, Running 334 / Still 69 / None 43; inside 68 / outside 72. The 69 "still" near the river are suspicious.
8. **Step 3 itself:** grey shapes in the world on the net (first) and the hand-built valley, from the same placer, made per page as the ground loads. Boulders are real world objects with size and **mass** (a later mob may lift them): Rigidbody (kinematic until disturbed?) + collider, mass from volume × rock density (about 2600 kg/m3).
   - Others are grey shapes by GreyShape.
   - Find the scene/root that runs the net land: TerrainOne in Survival_One / Survival_Terrain1b (TerrainOne.Trees, T.Gen, T.WorldPos, T.LocalPos; GroundWindow pages). Hook item cells to the player's position like TerrainTrees.Update does.
9. **Step 3 proof:** stills from the game camera at eye height, one per thing on the net, plus one wide still at the spawn. No Play or keys while the director plays; batch compile first (0 error CS).

## Proof numbers so far (1 km round the spawn; net1/2/3/4/valley1)
cobble 25/12/4/29/0, edge rock 24/14/16/32/1, log jam 2/1/1/2/0, reeds 0/9/12/5/69, twigs 116/69/128/80/110, boughs 45/25/49/32/47, dead trees 80/63/87/55/82, charred bark 55/37/56/34/56, grass 0/0/23/0/14, machine 0/1/0/0/1, boulder 2/1/0/0/0.
