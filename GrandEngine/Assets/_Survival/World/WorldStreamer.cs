using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using GE.Survival.Core;
using UnityEngine;
using MeshArrays = GE.Survival.Core.GroundChunks.MeshArrays;

namespace GE.Survival.World
{
    // Loads pieces around a point and drops them behind it. A piece is made on a worker thread (ground, snow, things, mesh
    // arrays), its meshes are made on the main thread, their colliders are baked on a worker, then the colliders and things go
    // in. It also holds the player's changes (cells changed, things removed) for the whole world, loaded or not, and answers
    // ground questions (IGroundQuery) from the loaded pieces.
    public sealed class WorldStreamer : MonoBehaviour, IPointGround
    {
        public WorldGen Gen { get; private set; }
        public WorldSettings Settings { get; private set; }
        public int ChunksPerSide { get; private set; }
        public int CellsPerChunk { get; private set; }

        // ---- the player's changes ----
        // per owner piece: global point key -> edit
        readonly Dictionary<long, Dictionary<long, CellEdit>> edits = new Dictionary<long, Dictionary<long, CellEdit>>();
        readonly HashSet<long> removed = new HashSet<long>();
        readonly HashSet<long> freezing = new HashSet<long>(); // points whose ice was broken (they freeze back)
        int editVersion;
        public IReadOnlyCollection<long> Removed => removed;
        public int EditCount { get { int n = 0; foreach (var b in edits.Values) n += b.Count; return n; } }

        // ---- loaded pieces ----
        sealed class Job
        {
            public int Px, Pz; public Task<Prepared> Make; public Task Bake; public PieceView View; public bool Cancelled;
        }
        sealed class Prepared { public PieceData Data; public MeshArrays[] Chunks; public MeshArrays Water; public int EditVersion; }
        readonly Dictionary<long, PieceView> live = new Dictionary<long, PieceView>();
        readonly Dictionary<long, Job> jobs = new Dictionary<long, Job>();
        readonly List<long> scratch = new List<long>();
        MeshRenderer[] far; Transform farRoot;
        Mesh treeMesh; Mesh[] rockMeshes;
        public Vector3 Focus;  // load around here (the player)

        // ---- what the checks and the report read ----
        public sealed class Stats
        {
            public int Made, Dropped, Integrated; public float MakeMsSum, MakeMsMax;
            public float FrameMsMax, FrameMsSum; public int Frames; public readonly List<float> FrameMs = new List<float>();
            public float EditRebuildMsMax; public int EditRebuilds;
            public void Reset() { Made = Dropped = Integrated = 0; MakeMsSum = MakeMsMax = FrameMsMax = FrameMsSum = 0f; Frames = 0; FrameMs.Clear(); EditRebuildMsMax = 0f; EditRebuilds = 0; }
        }
        public readonly Stats Stat = new Stats();
        public int LoadedCount => live.Count;
        public int PendingCount => jobs.Count;
        public IEnumerable<PieceView> Loaded => live.Values;

        static long Key(int px, int pz) => ((long)px << 32) | (uint)pz;
        static void Unkey(long k, out int px, out int pz) { px = (int)(k >> 32); pz = (int)(k & 0xFFFFFFFF); }
        static long PointKey(int gx, int gz) => ((long)gx << 32) | (uint)gz;

        public void Init(WorldGen gen, WorldSettings s)
        {
            Gen = gen; Settings = s;
            int cpp = gen.CellsPerPiece;
            ChunksPerSide = Mathf.Max(1, Mathf.RoundToInt(s.generation.pieceSize / Mathf.Max(s.generation.chunkSize, gen.Cell * 4f)));
            while (cpp % ChunksPerSide != 0) ChunksPerSide--;
            CellsPerChunk = cpp / ChunksPerSide;
            treeMesh = WorldMeshes.Tree(s.look);
            rockMeshes = new[] { WorldMeshes.Rock(s.look, 1), WorldMeshes.Rock(s.look, 2), WorldMeshes.Rock(s.look, 3) };
            BuildFar();
        }

        // ---- the far land: one coarse tile per piece, hidden where the real piece is loaded ----
        void BuildFar()
        {
            farRoot = new GameObject("Far land").transform; farRoot.SetParent(transform, false);
            int P = Gen.Pieces; far = new MeshRenderer[P * P];
            var arrays = new MeshArrays[P * P];
            Parallel.For(0, P * P, n => arrays[n] = WorldMeshes.FarTile(Gen, n % P, n / P, Settings.stream.farCell, Settings.stream.farDrop, Settings.look));
            for (int n = 0; n < P * P; n++)
            {
                var g = new GameObject($"Far {n % P},{n / P}"); g.transform.SetParent(farRoot, false);
                var m = new Mesh { name = "Far tile" }; arrays[n].ApplyTo(m);
                g.AddComponent<MeshFilter>().sharedMesh = m;
                far[n] = g.AddComponent<MeshRenderer>(); far[n].sharedMaterial = Settings.farMaterial ? Settings.farMaterial : Settings.groundMaterial;
                far[n].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }

        // ---- streaming ----
        float DistanceToPiece(Vector3 p, int px, int pz)
        {
            var o = Gen.PieceOrigin(px, pz); float s = Gen.PieceSize;
            float dx = Mathf.Max(Mathf.Max(o.x - p.x, 0f), p.x - (o.x + s)), dz = Mathf.Max(Mathf.Max(o.y - p.z, 0f), p.z - (o.y + s));
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        // load everything within `radius` now, on the main thread waiting for the workers (the start and after a load)
        public void LoadNow(Vector3 at, float radius)
        {
            Focus = at;
            var want = Wanted(at, radius);
            foreach (var k in want) if (!live.ContainsKey(k) && !jobs.ContainsKey(k)) StartPiece(k);
            foreach (var k in want)
            {
                if (!jobs.TryGetValue(k, out var j)) continue;
                j.Make.Wait(); Integrate(j); j.Bake.Wait(); Finish(j);
            }
        }

        List<long> Wanted(Vector3 at, float radius)
        {
            var list = new List<long>(); float s = Gen.PieceSize;
            int p0x = Mathf.FloorToInt((at.x - radius - Gen.Min) / s), p1x = Mathf.FloorToInt((at.x + radius - Gen.Min) / s);
            int p0z = Mathf.FloorToInt((at.z - radius - Gen.Min) / s), p1z = Mathf.FloorToInt((at.z + radius - Gen.Min) / s);
            for (int pz = p0z; pz <= p1z; pz++) for (int px = p0x; px <= p1x; px++)
                if (Gen.PieceInWorld(px, pz) && DistanceToPiece(at, px, pz) <= radius) list.Add(Key(px, pz));
            list.Sort((a, b) => { Unkey(a, out int ax, out int az); Unkey(b, out int bx, out int bz); return DistanceToPiece(at, ax, az).CompareTo(DistanceToPiece(at, bx, bz)); });
            return list;
        }

        // (S0-MOVE-4: was Start(long): Unity reads any method named Start on a MonoBehaviour as its message and logs a script
        // error on import because it takes a parameter)
        void StartPiece(long k)
        {
            Unkey(k, out int px, out int pz);
            var snapshot = EditsAround(px, pz); int version = editVersion;
            var gen = Gen; var look = Settings.look; int cpc = CellsPerChunk, per = ChunksPerSide;
            var job = new Job { Px = px, Pz = pz };
            job.Make = Task.Run(() =>
            {
                var d = gen.MakePiece(px, pz);
                ApplyEdits(d, snapshot, gen);
                var chunks = new MeshArrays[per * per];
                for (int c = 0; c < chunks.Length; c++) chunks[c] = GroundChunks.ChunkArrays(d.Ground, look, 1 + (c % per) * cpc, 1 + (c / per) * cpc, cpc);
                var water = d.HasWater ? WorldMeshes.Water(d.Ground, 1, 1, gen.CellsPerPiece, 0.12f) : null;
                return new Prepared { Data = d, Chunks = chunks, Water = water, EditVersion = version };
            });
            jobs[k] = job;
        }

        void Update()
        {
            var sw = Stopwatch.StartNew();
            if (Gen == null) return;
            var s = Settings.stream;
            // drop what is far behind
            scratch.Clear();
            foreach (var kv in live) { Unkey(kv.Key, out int px, out int pz); if (DistanceToPiece(Focus, px, pz) > s.unloadRadius) scratch.Add(kv.Key); }
            foreach (var k in scratch) Drop(k);
            scratch.Clear();
            foreach (var kv in jobs) { Unkey(kv.Key, out int px, out int pz); if (DistanceToPiece(Focus, px, pz) > s.unloadRadius) scratch.Add(kv.Key); }
            foreach (var k in scratch) { var j = jobs[k]; if (j.View == null) { j.Cancelled = true; jobs.Remove(k); } }
            // start the nearest wanted pieces on the workers
            int running = 0; foreach (var j in jobs.Values) if (!j.Make.IsCompleted || (j.Bake != null && !j.Bake.IsCompleted)) running++;
            if (running < s.workers)
                foreach (var k in Wanted(Focus, s.loadRadius))
                {
                    if (live.ContainsKey(k) || jobs.ContainsKey(k)) continue;
                    StartPiece(k); if (++running >= s.workers) break;
                }
            // put ready pieces into the scene, a few per frame
            int budget = s.integratePerFrame;
            scratch.Clear(); foreach (var kv in jobs) scratch.Add(kv.Key);
            foreach (var k in scratch)
            {
                var j = jobs[k];
                if (j.View == null && j.Make.IsCompleted && budget > 0) { Integrate(j); budget--; }
                else if (j.View != null && j.Bake.IsCompleted && budget > 0) { Finish(j); budget--; }
            }
            Refreeze();
            // edit rebuilds
            var t = Stopwatch.StartNew(); int rebuilt = 0;
            foreach (var v in live.Values) rebuilt += v.Flush();
            if (rebuilt > 0) { Stat.EditRebuilds += rebuilt; Stat.EditRebuildMsMax = Mathf.Max(Stat.EditRebuildMsMax, (float)t.Elapsed.TotalMilliseconds); }
            float ms = (float)sw.Elapsed.TotalMilliseconds;
            Stat.Frames++; Stat.FrameMsSum += ms; Stat.FrameMsMax = Mathf.Max(Stat.FrameMsMax, ms); if (Stat.FrameMs.Count < 200000) Stat.FrameMs.Add(ms);
        }

        void Integrate(Job j)
        {
            if (j.Make.IsFaulted) { UnityEngine.Debug.LogException(j.Make.Exception); jobs.Remove(Key(j.Px, j.Pz)); return; }
            var p = j.Make.Result;
            Stat.Made++; Stat.MakeMsSum += p.Data.GenerateMs; Stat.MakeMsMax = Mathf.Max(Stat.MakeMsMax, p.Data.GenerateMs);
            var g = new GameObject($"Piece {j.Px},{j.Pz}"); g.transform.SetParent(transform, false);
            j.View = g.AddComponent<PieceView>();
            j.View.Init(p.Data, p.Chunks, p.Water, CellsPerChunk, Settings.look, Settings.groundMaterial, Settings.waterMaterial);
            if (p.EditVersion != editVersion) ReapplyEdits(j.View); // changed while it was being made
            var ids = new EntityId[j.View.Meshes.Length]; for (int c = 0; c < ids.Length; c++) ids[c] = j.View.Meshes[c].GetEntityId();
            j.Bake = Task.Run(() => { foreach (var id in ids) Physics.BakeMesh(id, false); });
        }

        void Finish(Job j)
        {
            if (j.Bake.IsFaulted) UnityEngine.Debug.LogException(j.Bake.Exception);
            var v = j.View; v.AddColliders(); v.Live = true;
            foreach (var t in v.Data.Things) if (!removed.Contains(t.Id)) v.Things[t.Id] = SpawnThing(t, v.transform);
            long k = Key(j.Px, j.Pz); live[k] = v; jobs.Remove(k); Stat.Integrated++;
            SetFar(j.Px, j.Pz, false);
        }

        void Drop(long k)
        {
            if (!live.TryGetValue(k, out var v)) return;
            live.Remove(k); v.Drop(); Stat.Dropped++;
            Unkey(k, out int px, out int pz); SetFar(px, pz, true);
        }
        void SetFar(int px, int pz, bool on) { if (far != null && Gen.PieceInWorld(px, pz)) far[pz * Gen.Pieces + px].enabled = on; }

        // drop every piece (and wait out the workers); the next frames reload around Focus
        public void DropAll()
        {
            foreach (var j in jobs.Values)
            {
                try { j.Make.Wait(); j.Bake?.Wait(); } catch (AggregateException) { }
                if (j.View) j.View.Drop();
            }
            jobs.Clear();
            scratch.Clear(); scratch.AddRange(live.Keys); foreach (var k in scratch) Drop(k);
        }

        GameObject SpawnThing(Thing t, Transform parent)
        {
            var g = new GameObject(t.Type == ThingType.Tree ? "Tree" : "Rock");
            g.transform.SetParent(parent, false);
            g.transform.SetPositionAndRotation(t.Pos, Quaternion.Euler(0f, t.Yaw, 0f)); g.transform.localScale = Vector3.one * t.Scale;
            var mf = g.AddComponent<MeshFilter>(); var mr = g.AddComponent<MeshRenderer>(); mr.sharedMaterial = Settings.thingMaterial;
            if (t.Type == ThingType.Tree)
            {
                mf.sharedMesh = treeMesh;
                var c = g.AddComponent<CapsuleCollider>(); c.radius = 0.3f; c.height = 3f; c.center = new Vector3(0f, 1.5f, 0f);
            }
            else
            {
                mf.sharedMesh = rockMeshes[(int)(t.Id & 0x3) % rockMeshes.Length];
                var c = g.AddComponent<SphereCollider>(); c.radius = 0.75f; c.center = new Vector3(0f, 0.15f, 0f);
            }
            return g;
        }

        // ---- things ----
        // the nearest standing thing within reach in front of `from` (looking along `forward`), or false
        public bool FindThing(Vector3 from, Vector3 forward, float reach, out long id, out GameObject go)
        {
            id = 0; go = null; float best = float.MaxValue; forward.y = 0f; forward.Normalize();
            foreach (var v in live.Values)
            {
                if (DistanceToPiece(from, v.Px, v.Pz) > reach + 2f) continue;
                foreach (var kv in v.Things)
                {
                    if (!kv.Value) continue;
                    var d = kv.Value.transform.position - from; d.y = 0f; float m = d.magnitude;
                    float r = reach + 0.6f * kv.Value.transform.localScale.x;
                    if (m > r) continue;
                    if (m > 0.5f && Vector3.Dot(d / m, forward) < 0.3f) continue;
                    if (m < best) { best = m; id = kv.Key; go = kv.Value; }
                }
            }
            return go != null;
        }

        public void RemoveThing(long id)
        {
            removed.Add(id); editVersion++;
            foreach (var v in live.Values) v.Things.Remove(id);
        }

        // ---- cell edits (global points; one point can sit in up to four loaded pieces) ----
        public bool GlobalPoint(float x, float z, out int gx, out int gz)
        {
            gx = Mathf.RoundToInt((x - Gen.Min) / Gen.Cell); gz = Mathf.RoundToInt((z - Gen.Min) / Gen.Cell);
            int max = Gen.Pieces * Gen.CellsPerPiece; return gx >= 0 && gz >= 0 && gx <= max && gz <= max;
        }
        public Vector2 PointXZ(int gx, int gz) => new Vector2(Gen.X(gx), Gen.X(gz));

        long Owner(int gx, int gz) => Key(Noise.FloorDiv(gx, Gen.CellsPerPiece), Noise.FloorDiv(gz, Gen.CellsPerPiece));

        public CellEdit EditAt(int gx, int gz)
        {
            return edits.TryGetValue(Owner(gx, gz), out var b) && b.TryGetValue(PointKey(gx, gz), out var e) ? e : default;
        }

        // a loaded piece that holds this point, with the point's index in it
        public bool TryPoint(int gx, int gz, out GroundData d, out int i, out int j)
        {
            int cpp = Gen.CellsPerPiece; d = null; i = j = 0;
            for (int pz = Noise.FloorDiv(gz - 2, cpp); pz <= Noise.FloorDiv(gz + 1, cpp); pz++)
                for (int px = Noise.FloorDiv(gx - 2, cpp); px <= Noise.FloorDiv(gx + 1, cpp); px++)
                {
                    if (!live.TryGetValue(Key(px, pz), out var v)) continue;
                    int li = gx - px * cpp + 1, lj = gz - pz * cpp + 1;
                    if (v.Ground.InRange(li, lj)) { d = v.Ground; i = li; j = lj; return true; }
                }
            return false;
        }

        public void SetEdit(int gx, int gz, CellEdit e, bool push = true)
        {
            long owner = Owner(gx, gz), pk = PointKey(gx, gz);
            if (!edits.TryGetValue(owner, out var b)) edits[owner] = b = new Dictionary<long, CellEdit>();
            if (e.IsEmpty) b.Remove(pk); else b[pk] = e;
            if (e.Ice < 0f) freezing.Add(pk); else freezing.Remove(pk);
            editVersion++;
            if (push) Push(gx, gz, e);
        }
        public void ChangeEdit(int gx, int gz, Func<CellEdit, CellEdit> f) => SetEdit(gx, gz, f(EditAt(gx, gz)));

        void Push(int gx, int gz, CellEdit e)
        {
            int cpp = Gen.CellsPerPiece;
            for (int pz = Noise.FloorDiv(gz - 2, cpp); pz <= Noise.FloorDiv(gz + 1, cpp); pz++)
                for (int px = Noise.FloorDiv(gx - 2, cpp); px <= Noise.FloorDiv(gx + 1, cpp); px++)
                {
                    PieceView v = null;
                    if (!live.TryGetValue(Key(px, pz), out v)) { if (jobs.TryGetValue(Key(px, pz), out var j) && j.View) v = j.View; else continue; }
                    int li = gx - px * cpp + 1, lj = gz - pz * cpp + 1;
                    if (v.Ground.InRange(li, lj)) v.Ground.SetEdit(li, lj, e);
                }
        }

        List<KeyValuePair<long, CellEdit>> EditsAround(int px, int pz)
        {
            var list = new List<KeyValuePair<long, CellEdit>>();
            for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++)
                if (edits.TryGetValue(Key(px + dx, pz + dz), out var b)) list.AddRange(b);
            return list;
        }
        static void ApplyEdits(PieceData d, List<KeyValuePair<long, CellEdit>> list, WorldGen gen)
        {
            int cpp = gen.CellsPerPiece;
            foreach (var kv in list)
            {
                int gx = (int)(kv.Key >> 32), gz = (int)(kv.Key & 0xFFFFFFFF);
                int li = gx - d.Px * cpp + 1, lj = gz - d.Pz * cpp + 1;
                if (d.Ground.InRange(li, lj)) d.Ground.SetEdit(li, lj, kv.Value);
            }
        }
        void ReapplyEdits(PieceView v)
        {
            v.Ground.ClearEdits();
            ApplyEdits(v.Data, EditsAround(v.Px, v.Pz), Gen);
        }

        // broken ice grows back: the store always, the loaded pieces when a hole closes (ice thick enough to walk on again)
        float freezeClock;
        void Refreeze()
        {
            var lk = Settings.lake; freezeClock += Time.deltaTime;
            if (freezeClock < 0.5f || freezing.Count == 0) { if (freezing.Count == 0) freezeClock = 0f; return; }
            float grow = lk.refreezePerMinute * lk.refreezeSpeed * freezeClock / 60f; freezeClock = 0f;
            scratch.Clear(); scratch.AddRange(freezing);
            foreach (var pk in scratch)
            {
                int gx = (int)(pk >> 32), gz = (int)(pk & 0xFFFFFFFF);
                var e = EditAt(gx, gz); float before = e.Ice; e.Ice = Mathf.Min(0f, e.Ice + grow);
                bool push = false;
                if (TryPoint(gx, gz, out var d, out int i, out int j))
                {
                    float baseIce = d.BaseIceAt(i, j);
                    push = baseIce + before < GroundData.MinWalkIce && baseIce + e.Ice >= GroundData.MinWalkIce || e.Ice >= 0f;
                }
                SetEdit(gx, gz, e, push);
            }
        }

        // ---- save / load ----
        public WorldSave.Data Capture(Vector3 player, float yaw)
        {
            var s = new WorldSave.Data { Seed = Gen.Seed, Cell = Gen.Cell, PieceSize = Gen.PieceSize, Player = player, Yaw = yaw };
            foreach (var b in edits.Values) foreach (var kv in b) s.Edits.Add(new WorldSave.Edit { Gx = (int)(kv.Key >> 32), Gz = (int)(kv.Key & 0xFFFFFFFF), Value = kv.Value });
            s.Edits.Sort((a, c) => a.Gz != c.Gz ? a.Gz.CompareTo(c.Gz) : a.Gx.CompareTo(c.Gx));
            s.Removed.AddRange(removed); s.Removed.Sort();
            return s;
        }
        // replace the changes with a save's (the caller reloads the pieces)
        public void Restore(WorldSave.Data s)
        {
            ClearChanges();
            foreach (var e in s.Edits) SetEdit(e.Gx, e.Gz, e.Value, false);
            foreach (var id in s.Removed) removed.Add(id);
        }
        public void ClearChanges() { edits.Clear(); removed.Clear(); freezing.Clear(); editVersion++; }

        // ---- IGroundQuery over the loaded pieces ----
        bool Piece(float x, float z, out GroundData d)
        {
            int px = Mathf.FloorToInt((x - Gen.Min) / Gen.PieceSize), pz = Mathf.FloorToInt((z - Gen.Min) / Gen.PieceSize);
            if (live.TryGetValue(Key(px, pz), out var v)) { d = v.Ground; return true; }
            foreach (var kv in jobs) if (kv.Value.Px == px && kv.Value.Pz == pz && kv.Value.View) { d = kv.Value.View.Ground; return true; }
            d = null; return false;
        }
        public bool Contains(float x, float z) => Gen != null && Piece(x, z, out _);
        public float GroundHeight(float x, float z) => Piece(x, z, out var d) ? d.GroundHeight(x, z) : Gen.Raw(x, z);
        public float SurfaceHeight(float x, float z) => Piece(x, z, out var d) ? d.SurfaceHeight(x, z) : Gen.Raw(x, z);
        public float SnowDepth(float x, float z) => Piece(x, z, out var d) ? d.SnowDepth(x, z) : 0f;
        // S0-MOVE-3: firm support (ground + packed snow + ice) and the loose snow on it, from the loaded pieces
        public float FirmHeight(float x, float z) => Piece(x, z, out var d) ? d.FirmHeight(x, z) : Gen.Raw(x, z);
        public float LooseDepth(float x, float z) => Piece(x, z, out var d) ? d.LooseDepth(x, z) : 0f;
        // IPointGround (S0-MOVE-3): global points; a change goes into the edits (saved) and every loaded piece holding the point
        float IPointGround.PointCell => Gen.Cell;
        bool IPointGround.NearestPoint(float x, float z, out int gx, out int gz) => GlobalPoint(x, z, out gx, out gz);
        Vector2 IPointGround.PointPosition(int gx, int gz) => PointXZ(gx, gz);
        float IPointGround.PointLoose(int gx, int gz) => TryPoint(gx, gz, out var d, out int i, out int j) ? d.LooseAt(i, j) : 0f;
        float IPointGround.PointPacked(int gx, int gz) => TryPoint(gx, gz, out var d, out int i, out int j) ? d.PackedAt(i, j) : 0f;
        float IPointGround.PointPressed(int gx, int gz) => TryPoint(gx, gz, out var d, out int i, out int j) ? d.PressedAt(i, j) : 0f;
        CellEdit IPointGround.PointEdit(int gx, int gz) => EditAt(gx, gz);
        void IPointGround.SetPointEdit(int gx, int gz, CellEdit e) => SetEdit(gx, gz, e);
        public GroundKind Kind(float x, float z) => Piece(x, z, out var d) ? d.Kind(x, z) : GroundKind.FrozenSoil;
        public float IceThickness(float x, float z) => Piece(x, z, out var d) ? d.IceThickness(x, z) : 0f;
        public bool HasWater(float x, float z) { if (!Piece(x, z, out var d)) return false; d.Nearest(x, z, out int i, out int j); return d.HasWater(i, j); }

        void OnDestroy()
        {
            foreach (var j in jobs.Values) j.Cancelled = true;
            jobs.Clear();
        }
    }
}
