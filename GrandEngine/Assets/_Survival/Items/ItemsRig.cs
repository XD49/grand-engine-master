using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.Items
{
    // one placed thing in the scene: its stable key (step 5 keys "picked up" on it) and, for real objects, its mass
    public sealed class ItemThing : MonoBehaviour
    {
        public string Key, Id; public int Row; public float MassKg;
        public int Cx, Cz, K, Member; public Vector2 At; // step 5: what a taken thing is kept by (its key's parts, where it was placed)
        // a later mob (or a hit) wakes a rock: kinematic until then
        public void Disturb() { var rb = GetComponent<Rigidbody>(); if (rb) rb.isKinematic = false; }
    }

    // ITEMS-1 step 3: the things in the world, from the same placer as the proof, on any TerrainOne land (the net or the hand-built
    // valley). It hangs itself under the scene's TerrainOne (Terrain/* is not ours to change); -noItems on the command line, or
    // ItemsRig.Off, keeps it out (the walk gate's items-off run).
    //   Cost (Lead 12-15): the placement runs on ONE worker thread of its own (the land's reads are pure over data made once: the
    //   ground window's two page threads already call Height and WaterLevel beside the main thread; the placer's and the stand-in's
    //   caches are touched by this worker only). The cells round the player are asked nearest first; the main thread only makes the
    //   grey shapes, one cell at a time, within budgetMs a frame (a big cell goes on next frame).
    public sealed partial class ItemsRig : MonoBehaviour
    {
        public static bool Off;
        [Tooltip("Things are made in the 64 m cells within this of the player, m (dropped past it plus a cell)")] public float radiusM = 192f;
        [Tooltip("Main-thread time for making shapes, ms a frame")] public float budgetMs = 2f;

        public TerrainOne T { get; private set; }
        public ItemTable Table { get; private set; }
        public int Cells => made.Count;
        [Tooltip("Step 4: pick up within this, m (FireRig's reach for its pieces is 2 m too)")] public float reachM = 2f;
        // step 4: what was picked up (into the pack), and the keys of the things taken (step 5 keeps them over page loads)
        public readonly ItemsPack Pack = new ItemsPack();
        public readonly HashSet<string> Taken = new HashSet<string>();
        public int TakenCount; ItemThing looked;
        public int Things { get; private set; }
        public int Asked => asked.Count;
        public bool Idle { get { lock (gate) return pending.Count == 0 && !working; } }
        public bool Settled => Idle && done.IsEmpty && building == null;
        public float WorkerMsMax { get; private set; }   // the slowest cell on the worker
        public float WorkerMsLast { get; private set; }
        public float BuildMsMax { get; private set; }    // the most main-thread time in one frame
        public float BuildMsLast { get; private set; }
        public int CellsBuilt { get; private set; }
        public int BusyFrames { get; private set; }      // frames the rig spent over 0.05 ms in
        public int FramesOver1Ms { get; private set; }

        // OPEN-SPEED (Lead 12-17): ids kept out of the world (their rows are skipped when a cell is made, so they cost nothing).
        // Set by the host scene (the camp: the cobbles it lays by hand); a change remakes the cells round the player
        public IReadOnlyCollection<string> Hidden => hidden;
        public void Hide(params string[] ids)
        {
            var h = new HashSet<string>(ids ?? new string[0]); if (h.SetEquals(hidden)) return;
            hidden = h; if (gen != null) gen = null; // Update remakes on the next frame with the new list (a fresh placer)
        }
        HashSet<string> hidden = new HashSet<string>(), workHidden;
        TerrainGen gen; int epoch;
        readonly Dictionary<Vector2Int, Transform> made = new Dictionary<Vector2Int, Transform>();
        readonly HashSet<Vector2Int> asked = new HashSet<Vector2Int>();
        // the worker's side
        readonly object gate = new object(); readonly List<Vector2Int> pending = new List<Vector2Int>(); Vector2 focus; bool working, stop; TerrainGen workGen; int workEpoch; int seed;
        Thread worker;
        struct Result { public int Epoch; public Vector2Int Cell; public List<PlacedItem> Items; }
        readonly ConcurrentQueue<Result> done = new ConcurrentQueue<Result>();
        Result? building; int buildAt; Transform buildHolder;

        // ---- install ----
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            SceneManager.sceneLoaded -= Loaded; SceneManager.sceneLoaded += Loaded; // a named handler: Unity keeps it into the next Play (AUDIT-STATICS-1)
            Attach();
        }
        static void Loaded(Scene s, LoadSceneMode m) => Attach();
        public static bool SwitchedOff => Off || System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-noItems") >= 0;
        static void Attach()
        {
            if (SwitchedOff) return;
            foreach (var t in Object.FindObjectsByType<TerrainOne>(FindObjectsSortMode.None))
            {
                if (t.GetComponentInChildren<ItemsRig>(true)) continue;
                var go = new GameObject("Items (ITEMS-1)"); go.transform.SetParent(t.transform, false); go.AddComponent<ItemsRig>().T = t;
            }
        }

        public string MaxFrameNote = "-";
        readonly List<ItemShapes.Step> steps = new List<ItemShapes.Step>(64); int stepAt; string stepId;
        public float StepMsMax; public string StepMaxNote = "-"; public int StepsWithGc; public float StepGcMsMax; // the slowest single step (a root, a part or a body)
        public int CallsMax, CallsAll; // point calls (gen.Info) per cell on the worker
        void Awake()
        {
            Table = Resources.Load<ItemTable>("ItemTable");
            Table = Table ? Instantiate(Table) : ItemTable.CreateDefault();
            foreach (var row in Loot()) if (Table.Row(row.id) == null) Table.rows.Add(row);
        }
        // HAUL-WEIGHT-1: things that never lie on the land by themselves (no density: the placer lays none) but are put down by the game
        // and picked up like any loot: what the bench makes (CRAFT-WEIGHT-1). Grey boxes, a stand-in look
        static IEnumerable<ItemRule> Loot()
        {
            yield return new ItemRule { id = "clothes", thing = "Clothes", place = Place.OpenFlat, shape = GreyShape.Box, size = new Vector3(0.45f, 0.14f, 0.32f), grey = 0.34f, carry = Carry.Pack };
            yield return new ItemRule { id = "ammo_box", thing = "Ammo box", place = Place.OpenFlat, shape = GreyShape.Box, size = new Vector3(0.28f, 0.18f, 0.16f), grey = 0.24f, carry = Carry.Pack };
            // CRAFT-WEIGHT-1 (Coder 5): what the playground's craft yard lays to be brought to the bench, and what its level 2 recipe gives. Grey boxes, a stand-in look
            yield return new ItemRule { id = "cloth", thing = "Cloth", place = Place.OpenFlat, shape = GreyShape.Box, size = new Vector3(0.3f, 0.06f, 0.24f), grey = 0.42f, carry = Carry.Pack };
            yield return new ItemRule { id = "coat", thing = "The dead man's coat", place = Place.OpenFlat, shape = GreyShape.Box, size = new Vector3(0.6f, 0.12f, 0.4f), grey = 0.2f, carry = Carry.Pack };
            yield return new ItemRule { id = "powder", thing = "Powder tin", place = Place.OpenFlat, shape = GreyShape.Box, size = new Vector3(0.14f, 0.2f, 0.14f), grey = 0.3f, carry = Carry.Pack };
            yield return new ItemRule { id = "glass", thing = "Glass", place = Place.OpenFlat, shape = GreyShape.Box, size = new Vector3(0.16f, 0.05f, 0.16f), grey = 0.55f, carry = Carry.Pack };
            yield return new ItemRule { id = "machine_part", thing = "Machine part", place = Place.OpenFlat, shape = GreyShape.Box, size = new Vector3(0.3f, 0.2f, 0.24f), grey = 0.18f, carry = Carry.Pack };
            yield return new ItemRule { id = "tin_can", thing = "Tin can", place = Place.OpenFlat, shape = GreyShape.Box, size = new Vector3(0.1f, 0.13f, 0.1f), grey = 0.45f, carry = Carry.Pack };
            yield return new ItemRule { id = "pickaxe", thing = "Pickaxe", place = Place.OpenFlat, shape = GreyShape.Box, size = new Vector3(0.7f, 0.08f, 0.3f), grey = 0.28f, carry = Carry.Pack };
            yield return new ItemRule { id = "flashbang", thing = "Flashbang", place = Place.OpenFlat, shape = GreyShape.Box, size = new Vector3(0.1f, 0.14f, 0.1f), grey = 0.5f, carry = Carry.Pack };
            yield return new ItemRule { id = "binoculars", thing = "Binoculars", place = Place.OpenFlat, shape = GreyShape.Box, size = new Vector3(0.2f, 0.1f, 0.16f), grey = 0.12f, carry = Carry.Pack };
        }
        void OnDestroy()
        {
            Unhook(this); UnhookKeep();
            if (CellsBuilt > 0) Debug.Log($"ITEMS rig: {CellsBuilt} cells made, worker slowest cell {WorkerMsMax:0.0} ms, point calls {CallsAll} ({(float)CallsAll / CellsBuilt:0.0} a cell made, most in one cell {CallsMax}), main thread most in a frame {MaxFrameNote}, busy frames {BusyFrames} (over 1 ms {FramesOver1Ms}), slowest single step {StepMaxNote}, steps a GC ran in {StepsWithGc} (slowest {StepGcMsMax:0.00} ms)");
            lock (gate) { stop = true; Monitor.PulseAll(gate); }
            ClearAll();
        }

        void ClearAll()
        {
            foreach (var h in made.Values) if (h) Destroy(h.gameObject);
            made.Clear(); asked.Clear(); rocksBy.Clear(); Things = ByHand.Count; // the things set by hand stay building = null; steps.Clear(); stepAt = 0; if (buildHolder) Destroy(buildHolder.gameObject); buildHolder = null;
            while (done.TryDequeue(out _)) { }
            lock (gate) pending.Clear();
        }

        // ---- the worker ----
        void Work()
        {
            ItemPlacer placer = null; ValleyLandFacts land = null; int placerEpoch = -1;
            while (true)
            {
                Vector2Int cell; int ep; TerrainGen g; int sd; HashSet<string> hid;
                lock (gate)
                {
                    while (!stop && pending.Count == 0) Monitor.Wait(gate);
                    if (stop) return;
                    int best = 0; float bd = float.MaxValue;
                    for (int i = 0; i < pending.Count; i++) { var c = pending[i]; float d = (new Vector2((c.x + 0.5f) * Table.cellM, (c.y + 0.5f) * Table.cellM) - focus).sqrMagnitude; if (d < bd) { bd = d; best = i; } }
                    cell = pending[best]; pending.RemoveAt(best); ep = workEpoch; g = workGen; sd = seed; hid = workHidden; working = true;
                }
                try
                {
                    var sw = System.Diagnostics.Stopwatch.StartNew();
                    if (placer == null || placerEpoch != ep) { land = new ValleyLandFacts(g); placer = new ItemPlacer(Table, land, sd) { Hidden = hid }; placerEpoch = ep; }
                    int c0 = land.InfoCalls; var items = placer.Cell(cell.x, cell.y); int calls = land.InfoCalls - c0;
                    CallsAll += calls; if (calls > CallsMax) CallsMax = calls;
                    float ms = (float)sw.Elapsed.TotalMilliseconds; WorkerMsLast = ms; if (ms > WorkerMsMax) WorkerMsMax = ms;
                    done.Enqueue(new Result { Epoch = ep, Cell = cell, Items = items });
                }
                catch (System.Exception e) { Debug.LogException(e); }
                finally { lock (gate) working = false; }
            }
        }

        void Update()
        {
            if (T == null || !T.Ready || T.Gen == null) return;
            if (T.Gen != gen)
            {
                ClearAll(); gen = T.Gen; epoch++;
                if (gen.Valley == null) return;
                ItemShapes.Warm(Table); BuildMsMax = 0f; // the land is (re)made: not a walking frame
                lock (gate) { workGen = gen; workEpoch = epoch; seed = T.Seed; workHidden = hidden; }
                if (worker == null) { worker = new Thread(Work) { IsBackground = true, Priority = System.Threading.ThreadPriority.BelowNormal, Name = "ITEMS-1 placer" }; worker.Start(); }
            }
            if (gen.Valley == null) return;
            HookKeep(); if (dropTaken) DropTaken();
            float t0 = Time.realtimeSinceStartup; int gcFrame0 = System.GC.CollectionCount(0); float stepsMs = 0f, holderMs = 0f;
            var p = T.WorldPos(T.Player.transform.position); var p2 = new Vector2(p.x, p.z); float cm = Table.cellM;
            int r = Mathf.CeilToInt(radiusM / cm), cx = Mathf.FloorToInt(p.x / cm), cz = Mathf.FloorToInt(p.z / cm);
            // drop the cells left behind
            List<Vector2Int> drop = null;
            foreach (var c in asked) if (Mathf.Abs(c.x - cx) > r + 1 || Mathf.Abs(c.y - cz) > r + 1) (drop ??= new List<Vector2Int>()).Add(c);
            if (drop != null)
            {
                lock (gate) foreach (var c in drop) pending.Remove(c);
                foreach (var c in drop) { asked.Remove(c); if (made.TryGetValue(c, out var h)) { if (h) { Things -= h.childCount; Destroy(h.gameObject); } made.Remove(c); } rocksBy.Remove(c); }
            }
            // ask for the cells within reach
            bool more = false;
            for (int dz = -r; dz <= r; dz++) for (int dx = -r; dx <= r; dx++)
            {
                var c = new Vector2Int(cx + dx, cz + dz); if (asked.Contains(c)) continue;
                var centre = new Vector2((c.x + 0.5f) * cm, (c.y + 0.5f) * cm); if ((centre - p2).magnitude > radiusM + cm * 0.71f) continue;
                asked.Add(c); lock (gate) pending.Add(c); more = true;
            }
            lock (gate) { focus = p2; if (more) Monitor.PulseAll(gate); }
            // make shapes: one cell at a time, within the budget
            float budget = budgetMs / 1000f; int madeNow = 0; float slowMs = 0f; string slowId = null; float tAsk = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t0 < budget)
            {
                if (building == null)
                {
                    if (!done.TryDequeue(out var res)) break;
                    if (res.Epoch != epoch || !asked.Contains(res.Cell) || made.ContainsKey(res.Cell)) continue;
                    building = res; buildAt = 0; float th0 = Time.realtimeSinceStartup;
                    buildHolder = new GameObject($"items {res.Cell.x},{res.Cell.y}").transform; buildHolder.SetParent(transform, false);
                    holderMs += (Time.realtimeSinceStartup - th0) * 1000f;
                }
                var b = building.Value;
                // one step at a time (a thing's root, then each of its parts and its body), the budget checked between steps
                while (Time.realtimeSinceStartup - t0 < budget)
                {
                    float tm = Time.realtimeSinceStartup; string id; int gc0 = System.GC.CollectionCount(0);
                    if (stepAt < steps.Count) { id = stepId; ItemShapes.Run(steps[stepAt++]); if (stepAt >= steps.Count) { steps.Clear(); stepAt = 0; } }
                    else if (buildAt < b.Items.Count) { id = stepId = b.Items[buildAt].Id; if (Make(b.Items[buildAt], buildHolder)) { Things++; madeNow++; } buildAt++; }
                    else break;
                    float dm = (Time.realtimeSinceStartup - tm) * 1000f; stepsMs += dm; if (dm > slowMs) { slowMs = dm; slowId = id; }
                    bool gc = System.GC.CollectionCount(0) != gc0; if (gc) { StepsWithGc++; if (dm > StepGcMsMax) StepGcMsMax = dm; }
                    if (dm > StepMsMax) { StepMsMax = dm; StepMaxNote = $"{dm:0.00} ms ({id}{(gc ? ", a GC ran in it" : "")})"; }
                }
                if (buildAt >= b.Items.Count && stepAt >= steps.Count) { made[b.Cell] = buildHolder; buildHolder = null; building = null; CellsBuilt++; break; } // one cell a frame at most
            }
            BuildMsLast = (Time.realtimeSinceStartup - t0) * 1000f;
            if (BuildMsLast > BuildMsMax) { BuildMsMax = BuildMsLast; MaxFrameNote = $"{BuildMsLast:0.00} ms at frame {Time.frameCount}: asking {(tAsk - t0) * 1000f:0.00} ms (dropped {drop?.Count ?? 0}), made {madeNow} things in {stepsMs:0.00} ms, slowest step {slowMs:0.00} ms ({slowId ?? "-"}), new cell holder {holderMs:0.00} ms, GC in the frame {(System.GC.CollectionCount(0) != gcFrame0 ? "yes" : "no")}"; }
            if (BuildMsLast > 0.05f) { BusyFrames++; if (BuildMsLast > 1f) FramesOver1Ms++; }
        }

        // the walked surface under a thing (the snow's top, or the ice's)
        float SurfaceY(float x, float z)
        {
            var l = T.LocalPos(new Vector3(x, 0f, z));
            return T.Ground != null && T.Ground.Contains(l.x, l.z) ? T.Ground.SurfaceHeight(l.x, l.z) : T.Gen.Height(x, z);
        }

        // SIZE-C: the scaled rocks made so far, by cell; a thing whose spot is inside one is not drawn (either made first: a rock
        // hides the things already made inside it). Placement and keys are untouched. On by default (SizeLook.Rock 1 = off)
        public static bool HideInRocks = true;
        public int HiddenInRock { get; private set; }
        readonly Dictionary<Vector2Int, List<PlacedItem>> rocksBy = new Dictionary<Vector2Int, List<PlacedItem>>();
        bool InRock(PlacedItem it, float k)
        {
            foreach (var kv in rocksBy) foreach (var r in kv.Value)
                if (ItemShapes.InsideRock(Table.rows[r.Row], r.At, r.Yaw, k, it.At)) return true;
            return false;
        }
        void HideUnder(PlacedItem rock, float k, Transform h)
        {
            if (!h) return; var row = Table.rows[rock.Row];
            for (int i = 0; i < h.childCount; i++)
            {
                var c = h.GetChild(i); if (!c.gameObject.activeSelf) continue; var th = c.GetComponent<ItemThing>();
                if (!th || ItemShapes.IsRock(th.Id) || !ItemShapes.InsideRock(row, rock.At, rock.Yaw, k, new Vector3(th.At.x, 0f, th.At.y))) continue;
                c.gameObject.SetActive(false); HiddenInRock++;
            }
        }

        bool Make(PlacedItem it, Transform holder)
        {
            var row = Table.rows[it.Row];
            if (Taken.Contains(it.Key)) return false; // picked up already
            if (row.place == Place.TreeItself) return false; // the tree standing there is the thing (TerrainTrees draws it)
            float rk = GE.Survival.Core.SizeLook.Rock;
            if (HideInRocks && rk != 1f)
            {
                if (ItemShapes.IsRock(row.id))
                {
                    var cell = building.HasValue ? building.Value.Cell : Vector2Int.zero;
                    if (!rocksBy.TryGetValue(cell, out var l)) rocksBy[cell] = l = new List<PlacedItem>(); l.Add(it);
                    HideUnder(it, rk, holder); foreach (var h in made.Values) HideUnder(it, rk, h);
                }
                else if (InRock(it, rk)) { HiddenInRock++; return false; }
            }
            float y = SurfaceY(it.At.x, it.At.z);
            var go = ItemShapes.Make(row, it, y, T.LocalPos(new Vector3(it.At.x, y, it.At.z)), steps);
            go.transform.SetParent(holder, true);
            return true;
        }
    
        // ---------------- step 4: pick-up (the F tap, through FireRig's hook: the thing looked at wins) ----------------
        void OnEnable() => Hook(this);
        void OnDisable() { Unhook(this); UnhookKeep(); }
        // Lead 12-16: FireRig's static hooks never call a dead rig. OnDisable (also run on destroy and on a scene unload) takes them
        // off; and a rig destroyed without it answers "nothing" (AimedCost MaxValue, TakeAimed false).
        public static void Hook(ItemsRig r) { FireScene.FireRig.ItemsCost = r.AimedCost; FireScene.FireRig.ItemsTake = r.TakeAimed; }
        public static void Unhook(ItemsRig r)
        {
            if (FireScene.FireRig.ItemsCost != null && ReferenceEquals(FireScene.FireRig.ItemsCost.Target, r)) FireScene.FireRig.ItemsCost = null;
            if (FireScene.FireRig.ItemsTake != null && ReferenceEquals(FireScene.FireRig.ItemsTake.Target, r)) FireScene.FireRig.ItemsTake = null;
        }
        // the aim cost (FireRig's rule: degrees off the flat aim from the eye + metres from the body) of the best thing to pick up
        // within reach; MaxValue: none. All in Unity world xz.
        public float AimedCost(Vector2 aim, Vector2 eye, Vector2 body) { if (!this) return float.MaxValue; looked = Pickable(aim, eye, body, out float c); return c; }
        public bool TakeAimed() { if (!this) return false; var t = looked; looked = null; return t && Take(t); }

        // LOOP-E (Lead 12-17): things set by hand at a world position (a scene with no TerrainOne land: the loop's test scene). Searched
        // with the cells by Pickable / InReach / Aimed, taken by Take, all in Unity world xz.
        public readonly List<ItemThing> ByHand = new List<ItemThing>(); Transform byHandRoot;
        public ItemThing SetByHand(string id, Vector3 world, float yawDeg, int member)
        {
            int row = Table.rows.FindIndex(r => r.id == id); if (row < 0) { Debug.LogError($"ITEMS: no row {id}"); return null; }
            if (!byHandRoot) { ItemShapes.Warm(Table); byHandRoot = new GameObject("items set by hand").transform; byHandRoot.SetParent(transform, false); }
            var it = new PlacedItem { Row = row, Id = id, At = world, Yaw = yawDeg, Cx = -999999, Cz = -999999, K = 0, Member = member };
            var go = ItemShapes.Make(Table.rows[row], it, world.y, world); go.transform.SetParent(byHandRoot, true);
            var th = go.GetComponent<ItemThing>(); ByHand.Add(th); Things++; return th;
        }
        public void ClearByHand() { foreach (var t in ByHand) if (t) { Taken.Remove(t.Key); Destroy(t.gameObject); } Things -= ByHand.Count; ByHand.Clear(); }
        IEnumerable<ItemThing> Near(Vector2 body)
        {
            foreach (var t in ByHand) if (t) yield return t;
            if (T == null || gen == null || Table == null) yield break;
            var p = T.WorldPos(new Vector3(body.x, 0f, body.y)); float cm = Table.cellM;
            int cx = Mathf.FloorToInt(p.x / cm), cz = Mathf.FloorToInt(p.z / cm);
            for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++)
            {
                if (!made.TryGetValue(new Vector2Int(cx + dx, cz + dz), out var h) || !h) continue;
                foreach (Transform c in h) { var th = c.GetComponent<ItemThing>(); if (th) yield return th; }
            }
        }
        // the aimed placed thing of row `id` (a fixed one too: the edge rock) within reach; null: none
        public ItemThing Aimed(string id, Vector2 aim, Vector2 eye, Vector2 body, float reach, out float cost)
        {
            cost = float.MaxValue; ItemThing best = null; if (Table == null) return null;
            foreach (var th in Near(body))
            {
                if (th.Row < 0 || th.Row >= Table.rows.Count || Table.rows[th.Row].id != id) continue;
                var at = new Vector2(th.transform.position.x, th.transform.position.z); if (Vector2.Distance(body, at) > reach) continue;
                float k = FireScene.FireRig.AimCostOf(aim, eye, body, at); if (k < cost) { cost = k; best = th; }
            }
            return best;
        }

        public ItemThing Pickable(Vector2 aim, Vector2 eye, Vector2 body, out float cost)
        {
            cost = float.MaxValue; ItemThing best = null; if (Table == null) return null;
            foreach (var th in ByHand)
            {
                if (!th || th.Row < 0 || th.Row >= Table.rows.Count || ItemsPack.Into(Table.rows[th.Row]) == null) continue;
                var at = new Vector2(th.transform.position.x, th.transform.position.z); if (Vector2.Distance(body, at) > reachM) continue;
                float k = FireScene.FireRig.AimCostOf(aim, eye, body, at); if (k < cost) { cost = k; best = th; }
            }
            if (T == null || gen == null) return best;
            var p = T.WorldPos(new Vector3(body.x, 0f, body.y)); float cm = Table.cellM;
            int cx = Mathf.FloorToInt(p.x / cm), cz = Mathf.FloorToInt(p.z / cm);
            for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++)
            {
                if (!made.TryGetValue(new Vector2Int(cx + dx, cz + dz), out var h) || !h) continue;
                foreach (Transform c in h)
                {
                    var th = c.GetComponent<ItemThing>(); if (!th || th.Row < 0 || th.Row >= Table.rows.Count) continue;
                    if (ItemsPack.Into(Table.rows[th.Row]) == null) continue;
                    var at = new Vector2(c.position.x, c.position.z); if (Vector2.Distance(body, at) > reachM) continue;
                    float k = FireScene.FireRig.AimCostOf(aim, eye, body, at); if (k < cost) { cost = k; best = th; }
                }
            }
            return best;
        }

        // LOOP-D (hold F, ITEMS-1 step 6's hook): every placed thing going into the pack line `id` within reachM of body, nearest first
        public List<ItemThing> InReach(Vector2 body, string id, float reach)
        {
            var list = new List<ItemThing>(); if (Table == null) return list;
            foreach (var th in Near(body))
            {
                if (th.Row < 0 || th.Row >= Table.rows.Count) continue;
                var row = Table.rows[th.Row]; if (ItemsPack.Into(row) != id && row.id != id) continue;
                if (Vector2.Distance(body, new Vector2(th.transform.position.x, th.transform.position.z)) <= reach) list.Add(th);
            }
            list.Sort((a, b) => Vector2.Distance(body, new Vector2(a.transform.position.x, a.transform.position.z)).CompareTo(Vector2.Distance(body, new Vector2(b.transform.position.x, b.transform.position.z))));
            return list;
        }

        // HAUL-WEIGHT-1, for crafting (HaulStock): how many of the pack line `id` lie within reach of a place, without a list made
        public int CountNear(Vector2 at, string id, float reach)
        {
            if (Table == null) return 0;
            int n = 0;
            foreach (var t in ByHand) n += Counts(t, at, id, reach);
            if (T == null || gen == null) return n;
            var p = T.WorldPos(new Vector3(at.x, 0f, at.y));
            int cx = Mathf.FloorToInt(p.x / Table.cellM);
            int cz = Mathf.FloorToInt(p.z / Table.cellM);
            for (int dz = -1; dz <= 1; dz++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (!made.TryGetValue(new Vector2Int(cx + dx, cz + dz), out var h) || !h) continue;
                    for (int i = 0; i < h.childCount; i++) if (h.GetChild(i).TryGetComponent(out ItemThing t)) n += Counts(t, at, id, reach);
                }
            return n;
        }
        int Counts(ItemThing t, Vector2 at, string id, float reach)
        {
            if (!t || t.Row < 0 || t.Row >= Table.rows.Count) return 0;
            var row = Table.rows[t.Row];
            if (ItemsPack.Into(row) != id && row.id != id) return 0;
            var p = t.transform.position;
            return Vector2.Distance(at, new Vector2(p.x, p.z)) <= reach ? Mathf.Max(1, row.count) : 0;
        }
        // that many of them used up where they lie, the nearest first (a thing that counts for several goes whole)
        public int TakeNear(Vector2 at, string id, float reach, int n)
        {
            int got = 0;
            foreach (var t in InReach(at, id, reach))
            {
                if (got >= n) break;
                var row = Table.rows[t.Row];
                if (!Take(t)) continue;
                int c = Mathf.Max(1, row.count);
                Pack.Use(ItemsPack.Into(row), c);
                got += c;
            }
            return got;
        }

        // into the pack; gone from the world, and kept gone (Taken)
        public bool Take(ItemThing t)
        {
            if (!t || t.Row < 0 || t.Row >= Table.rows.Count) return false;
            var row = Table.rows[t.Row]; if (!Pack.Add(row)) return false;
            Remember(t); TakenCount++; Things--; ByHand.Remove(t); Destroy(t.gameObject);
            Debug.Log($"ITEMS took {row.thing} -> {ItemsPack.Into(row)} (pack: {Pack})");
            return true;
        }
    }
}
