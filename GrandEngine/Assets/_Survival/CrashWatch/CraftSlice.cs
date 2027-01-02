using System.Collections.Generic;
using GE.Survival.Camp;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.GunPlay;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch
{
    // CRAFT-SLICE-1 (the Lead 12-28, the director's approved first crafting and gathering slice; picture reports/lead/craft-talk/craft_slice_v1.png):
    //   1 wreck metal: small scrap lies round the wreck, F takes one, a held F takes all near; a big plate is worked with the axe into pieces.
    //     A few loose pieces of cloth and powder tins lie there too (the searched places give cloth and powder tins as before)
    //   2 the bench is BUILT by him by hand (the pack's BY HAND, BENCH; its price is its row in Tables/pieces.csv: 4 sticks, PLAY-FIX-4) and appears on the one reserved spot at the
    //     wake hull (BenchSpot: he does not choose its place). A left click on it opens its list: name, cost, have / need. Nothing is made anywhere else
    //   3 warm clothes: the coat he wears (+3) becomes the clothes (+6) for cloth and metal; ammo: powder and metal make rounds, as magazines in the pack
    //   4 stand-ins, each one number in numbers.csv: materials lying within craft.near_bench_m of the bench count as well as the pack;
    //     craft.hand_axe_bench_only (by hand only the axe and the bench: this list opens at the bench alone)
    // It changes no rule of wood, fire, cold, climbing or machines. The clothes are FrozenDead's own (SetClothes), the magazines the patrol's own (AddMags).
    // CHEAP DATA: a thing on the ground is one entry in a list and a few triangles in ONE mesh. It has no object, no collider, no body and
    // no Update. Each frame only the entries in the grid cells beside him are looked at (a 4 m grid), so thousands lying elsewhere cost nothing.
    // Only a big plate is an object (a still collider, so the crosshair and the axe find it); there are a handful.
    [DefaultExecutionOrder(-600)] // before the Loop's inventory and axe read F and the mouse
    public sealed class CraftSlice : MonoBehaviour, IBuildExtraAt
    {
        public static CraftSlice I { get; private set; }
        /// <summary>The slice runs in this world: the old bench ghost and the F on it stand aside (ClothesTeach)</summary>
        public static bool On => I && I.enabled && I.r && I.r.S && (I.r.S.craftOn || SwitchOn);
        /// <summary>TRUNK-MERGE-1: the director's switch craft.slice (my-switches.csv, read as Play starts, before the crash world is laid): on as well as craft.on</summary>
        public static bool SwitchOn;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; }

        public const string Metal = "metal", Cloth = "scrap", Powder = "powder tin";
        static readonly string[] Ids = { Metal, Cloth, Powder };
        static readonly string[] Words = { "scrap metal", "cloth", "powder tin" };
        const float CellM = 4f, ReachM = 2.4f, AimPadM = 0.35f, BenchReachM = 3f;

        public struct Piece { public byte Kind; public Vector3 At; public float Yaw; public bool Gone; }
        public sealed class Plate { public Transform Root; public Vector3 At; public int Struck; public float JoltT = -9f; }
        public readonly List<Piece> Pieces = new List<Piece>();
        // LOOK-AT-1: a piece is a number in a list, the outline needs one lasting object for it; made only when it is first looked at with the switch on
        readonly Dictionary<int, object> tokens = new Dictionary<int, object>();
        object Token(int i) { if (!tokens.TryGetValue(i, out var t)) tokens[i] = t = new object(); return t; }
        // a rod just larger than the piece's own mesh (Rebuild): the plate, the cloth, the tin standing up
        void SayAimed()
        {
            var p = Pieces[Aimed]; var side = Quaternion.Euler(0f, p.Yaw, 0f) * Vector3.right; var mid = p.At + Vector3.up * 0.05f;
            if (p.Kind == 2) WillAct.Say(WillAct.Key.F, this, Token(Aimed), p.At, p.At + Vector3.up * 0.17f, 0.1f);
            else { float half = p.Kind == 0 ? 0.19f : 0.27f; WillAct.Say(WillAct.Key.F, this, Token(Aimed), mid - side * half, mid + side * half, p.Kind == 0 ? 0.13f : 0.17f); }
        }
        public readonly List<Plate> Plates = new List<Plate>();
        readonly Dictionary<long, List<int>> grid = new Dictionary<long, List<int>>();
        // the look: one mesh for each 16 m square that holds something; a thing taken or laid redraws its own square only
        sealed class Chunk { public readonly List<int> In = new List<int>(); public Mesh Mesh; public GameObject Go; public bool Dirty; }
        readonly Dictionary<long, Chunk> chunks = new Dictionary<long, Chunk>(); readonly List<Chunk> dirty = new List<Chunk>();
        const float ChunkM = 16f; public float LastRebuildMs { get; private set; } public int Chunks => chunks.Count;

        CrashWatchRig r; CrashWatchSettings S => r.S;
        OneRig one; WoodFireRig fire; LoopInventory inv; FrozenDead fd;
        Transform root, bench; Material[] mats; Material benchWood, benchSteel;
        bool laid; float beganAt;
        public bool Laid => laid;
        public Vector3 BenchAt { get; private set; }
        public float BenchYaw { get; private set; }
        public string BenchNote { get; private set; } = "";
        public int Aimed { get; private set; } = -1;
        public bool BenchAimed { get; private set; }
        public bool ListOpen { get; private set; }
        public int Taken { get; private set; }
        public int PlatesBroken { get; private set; }
        public int ClothesMade { get; private set; }
        public int AmmoMade { get; private set; }
        public string LastSaid { get; private set; } = "";

        System.Func<bool> fPrev, trigPrev, trigMine; bool fHooked; int tookFrame = -1; float fDownAt = -1f; bool fHeld;

        // ---------------- start and end ----------------
        public static void Lay(CrashWatchRig rig)
        {
            var s = rig.GetComponent<CraftSlice>();
            if (!rig.S || !(rig.S.craftOn || SwitchOn) || !rig.CrashLaid) { if (s) Destroy(s); return; }
            if (!s) s = rig.gameObject.AddComponent<CraftSlice>();
            s.r = rig; s.Begin();
        }
        void Begin()
        {
            Clear(); I = this; beganAt = Time.time;
            one = FindAnyObjectByType<OneRig>(); fire = FindAnyObjectByType<WoodFireRig>(); inv = FindAnyObjectByType<LoopInventory>();
            if (!fHooked) { fHooked = true; fPrev = LoopInventory.FClaimed; LoopInventory.FClaimed = () => (fPrev != null && fPrev()) || Aimed >= 0 || tookFrame == Time.frameCount; }
            if (!FKey.CrossHas.Contains(OnCross)) FKey.CrossHas.Add(OnCross);
            Dig2Rig.AxeAlso = AxeOnPlate;
            LoopCraft.ByHandBench = BuildBench; LoopCraft.ByHandBenchCan = () => CanBuildBench; LoopCraft.ByHandBenchNeeds = () => BenchNeeds;
            FrozenDead.BenchElsewhere = true;
            if (!BuildExtras.All.Contains(this)) BuildExtras.All.Add(this); // PLAY-FIX-1 (5): the hammer offers the bench (the builder reads the list only with grid.frame on)
        }
        void Clear()
        {
            CloseList(); Pieces.Clear(); tokens.Clear(); grid.Clear(); foreach (var c in chunks.Values) if (c.Mesh) Destroy(c.Mesh); chunks.Clear(); dirty.Clear(); foreach (var p in Plates) if (p.Root) Destroy(p.Root.gameObject); Plates.Clear();
            if (root) Destroy(root.gameObject); root = null; bench = null; BenchSolid = null; stoodSaid = false; ListCanvas = null; panel = null; laid = false; Aimed = -1; BenchAimed = false;
            Taken = PlatesBroken = ClothesMade = AmmoMade = BenchBuilds = 0; builtAt = -9f;
            if (!keptFromLoad) { kept = null; awayOn = null; } // a new world: no bench. One a load brought stays to be set when this world's things are laid
        }
        void OnDestroy()
        {
            Clear(); FKey.CrossHas.Remove(OnCross); BuildExtras.All.Remove(this); UnhookSave();
            if (Dig2Rig.AxeAlso == AxeOnPlate) Dig2Rig.AxeAlso = null;
            if (I == this) { FrozenDead.BenchElsewhere = false; LoopCraft.ByHandBench = null; LoopCraft.ByHandBenchCan = null; LoopCraft.ByHandBenchNeeds = null; }
            if (trigMine != null && LoopGun.TriggerTaken == trigMine) LoopGun.TriggerTaken = trigPrev;
            if (mats != null) foreach (var m in mats) if (m) Destroy(m); if (benchWood) Destroy(benchWood); if (benchSteel) Destroy(benchSteel);
            if (I == this) I = null;
        }
        bool OnCross(Ray ray, float pad) => Aimed >= 0 && FKey.Passes(ray, Pieces[Aimed].At + Vector3.up * 0.05f, AimPadM + pad);
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        float saidAt = -9f;
        void Say(string s, float sec = 3f) { LastSaid = s; saidAt = Time.time; if (fire) fire.Say(s, sec); }
        // what F or the mouse would do to the thing under the crosshair: it waits while an answer is still being read
        string hinted; float hintedAt = -9f; // a prompt is said again only twice a second (each Say is a log line)
        void Hint(string s) { if (!fire || Time.time - saidAt <= 2f || (s == hinted && Time.time - hintedAt < 0.5f)) return; hinted = s; hintedAt = Time.time; fire.Say(s, 0.7f); }
        int Pack(string id) => inv && inv.Inv != null ? inv.Inv.CountOf(id) : 0;

        // ---------------- laying: by the seed ----------------
        static uint Hash(int seed, int a, int b) { unchecked { uint h = 2166136261u; foreach (int v in new[] { seed, a, b, 4127 }) { h = (h ^ (uint)v) * 16777619u; h ^= h >> 15; } h *= 2246822519u; h ^= h >> 13; return h; } }
        static float U(uint h, int k) { unchecked { h ^= (uint)(k * 374761393); h *= 2654435761u; h ^= h >> 16; return (h & 0xFFFFFF) / 16777216f; } }
        // a free place on the open ground at the wreck: not in water, not on a roof or a wall, near level
        bool Ground(Vector3 p, float clearM, out Vector3 at)
        {
            float y = r.GroundY(p.x, p.z); at = new Vector3(p.x, y, p.z);
            var g = one.Valley.Ground; if (g != null && g.WaterDepth(p.x, p.z) > 0.05f) return false;
            if (Physics.Raycast(new Vector3(p.x, y + 6f, p.z), Vector3.down, out var h, 6.5f, ~0, QueryTriggerInteraction.Ignore)) { if (h.point.y > y + 0.5f) return false; if (h.point.y > y) at.y = h.point.y; }
            float lo = y, hi = y; for (int k = 0; k < 4; k++) { var q = p + Quaternion.Euler(0f, k * 90f, 0f) * Vector3.forward * 0.6f; float e = r.GroundY(q.x, q.z); lo = Mathf.Min(lo, e); hi = Mathf.Max(hi, e); }
            if (hi - lo > 0.5f) return false;
            return clearM <= 0f || !Physics.CheckSphere(at + Vector3.up * (clearM + 0.15f), clearM, ~0, QueryTriggerInteraction.Ignore);
        }
        void LayAll()
        {
            laid = true; int seed = r.T.Seed; var mid = r.HullMid; float field = Mathf.Max(8f, S.craftFieldM);
            root = new GameObject("Craft slice (CRAFT-SLICE-1)").transform;
            ReadSpot();
            bool rows = CrashFinds.Active(r); // WRECK-FINDS-1 (switch, off): the loose pieces and plates are rows of crash_finds, none is laid here
            int[] want = { rows ? 0 : Mathf.Max(0, S.craftMetalSmallN), rows ? 0 : Mathf.Max(0, S.craftLooseClothN), rows ? 0 : Mathf.Max(0, S.craftLoosePowderN) };
            for (int kind = 0; kind < 3; kind++)
                for (int i = 0, tries = 0; i < want[kind] && tries < want[kind] * 12; tries++)
                {
                    uint h = Hash(seed, kind * 1000 + tries, 1); float a = U(h, 1) * Mathf.PI * 2f, m = 4f + Mathf.Sqrt(U(h, 2)) * (field - 4f);
                    var p = mid + new Vector3(Mathf.Sin(a) * m, 0f, Mathf.Cos(a) * m);
                    if ((Flat(p - BenchAt)).magnitude < 1.5f || !Ground(p, 0f, out var at)) continue;
                    Add((byte)kind, at, U(h, 3) * 360f); i++;
                }
            for (int i = 0, tries = 0; !rows && i < Mathf.Max(0, S.craftMetalBigN) && tries < 80; tries++)
            {
                uint h = Hash(seed, 9000 + tries, 2); float a = U(h, 1) * Mathf.PI * 2f, m = 6f + Mathf.Sqrt(U(h, 2)) * (field - 6f);
                var p = mid + new Vector3(Mathf.Sin(a) * m, 0f, Mathf.Cos(a) * m);
                if ((Flat(p - BenchAt)).magnitude < 3f || (Flat(p - r.WakeAt)).magnitude < 3f || !Ground(p, 0.7f, out var at)) continue;
                bool near = false; foreach (var q in Plates) if ((q.At - at).sqrMagnitude < 36f) near = true; if (near) continue;
                Plates.Add(MakePlate(at, U(h, 3) * 360f)); i++;
            }
            int[] n = new int[3]; foreach (var p in Pieces) n[p.Kind]++;
            Debug.Log($"CRAFT-SLICE-1 laid: scrap metal {n[0]} of {want[0]}, cloth {n[1]} of {want[1]}, powder tins {n[2]} of {want[2]}, plates {Plates.Count} of {S.craftMetalBigN}, within {field:0} m of the hull's middle; the bench's spot {BenchNote}");
        }
        long Cell(Vector3 p) => ((long)Mathf.FloorToInt(p.x / CellM) << 32) ^ (uint)Mathf.FloorToInt(p.z / CellM);
        int Add(byte kind, Vector3 at, float yaw)
        {
            Pieces.Add(new Piece { Kind = kind, At = at, Yaw = yaw }); int i = Pieces.Count - 1; long c = Cell(at);
            if (!grid.TryGetValue(c, out var l)) grid[c] = l = new List<int>(); l.Add(i);
            long ck = ChunkOf(at); if (!chunks.TryGetValue(ck, out var ch)) chunks[ck] = ch = new Chunk(); ch.In.Add(i); Touch(ch); return i;
        }
        long ChunkOf(Vector3 p) => ((long)Mathf.FloorToInt(p.x / ChunkM) << 32) ^ (uint)Mathf.FloorToInt(p.z / ChunkM);
        void Touch(Chunk ch) { if (!ch.Dirty) { ch.Dirty = true; dirty.Add(ch); } }
        void Remove(int i) { var p = Pieces[i]; p.Gone = true; Pieces[i] = p; if (grid.TryGetValue(Cell(p.At), out var l)) l.Remove(i); if (chunks.TryGetValue(ChunkOf(p.At), out var ch)) { ch.In.Remove(i); Touch(ch); } }
        /// <summary>A thing laid on the ground (a drop, a gate): one entry, no object. kind 0 scrap metal, 1 cloth, 2 powder tin</summary>
        /// <summary>PACK-WINDOW-1 (play.one_window only): a lying piece taken by the window's make, which paid with it. False: gone already</summary>
        public bool TakePiece(int i) { if (i < 0 || i >= Pieces.Count || Pieces[i].Gone) return false; Remove(i); return true; }
        public int LayOne(int kind, Vector3 at, float yaw = 0f) => root ? Add((byte)Mathf.Clamp(kind, 0, 2), at, yaw) : -1;
        /// <summary>One big plate laid by a rule (WRECK-FINDS-1)</summary>
        public void LayPlate(Vector3 at, float yaw) { if (root) Plates.Add(MakePlate(at, yaw)); }
        public int Lying(int kind) { int n = 0; foreach (var p in Pieces) if (!p.Gone && p.Kind == kind) n++; return n; }
        readonly List<int> nearBuf = new List<int>();
        // the entries within m of a place: only the grid cells it touches are read
        List<int> Near(Vector3 at, float m)
        {
            nearBuf.Clear(); int x0 = Mathf.FloorToInt((at.x - m) / CellM), x1 = Mathf.FloorToInt((at.x + m) / CellM), z0 = Mathf.FloorToInt((at.z - m) / CellM), z1 = Mathf.FloorToInt((at.z + m) / CellM);
            for (int x = x0; x <= x1; x++) for (int z = z0; z <= z1; z++)
                    if (grid.TryGetValue(((long)x << 32) ^ (uint)z, out var l)) foreach (int i in l) if ((Flat(Pieces[i].At - at)).sqrMagnitude <= m * m && Mathf.Abs(Pieces[i].At.y - at.y) < 2.5f) nearBuf.Add(i);
            return nearBuf;
        }

        // ---------------- the look: one mesh for all that lies ----------------
        static Material Mat(string name, Color c, float smooth, float metal)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name }; m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", smooth); m.SetFloat("_Metallic", metal); return m;
        }
        static readonly Vector3[] boxN = { Vector3.up, Vector3.down, Vector3.forward, Vector3.back, Vector3.right, Vector3.left };
        static void Box(List<Vector3> v, List<Vector3> n, List<int> t, Vector3 at, Quaternion rot, Vector3 size)
        {
            foreach (var d in boxN)
            {
                var a = Mathf.Abs(d.y) > 0.5f ? Vector3.right : Vector3.up; var b = Vector3.Cross(d, a); int i0 = v.Count;
                foreach (var (sa, sb) in new[] { (-1f, -1f), (-1f, 1f), (1f, 1f), (1f, -1f) }) { v.Add(at + rot * Vector3.Scale(d + a * sa + b * sb, size * 0.5f)); n.Add(rot * d); }
                t.Add(i0); t.Add(i0 + 1); t.Add(i0 + 2); t.Add(i0); t.Add(i0 + 2); t.Add(i0 + 3);
            }
        }
        void Rebuild()
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            if (mats == null) mats = new[] { Mat("scrap metal (grey-box)", new Color(0.16f, 0.17f, 0.19f), 0.45f, 0.8f), Mat("cloth (grey-box)", new Color(0.78f, 0.52f, 0.12f), 0.05f, 0f), Mat("powder tin (grey-box)", new Color(0.33f, 0.36f, 0.22f), 0.3f, 0.4f) };
            var v = new List<Vector3>(); var n = new List<Vector3>(); var tris = new[] { new List<int>(), new List<int>(), new List<int>() };
            foreach (var ch in dirty)
            {
                ch.Dirty = false; v.Clear(); n.Clear(); foreach (var l in tris) l.Clear();
                if (!ch.Go)
                {
                    ch.Go = new GameObject("lying things (one mesh a square)"); ch.Go.transform.SetParent(root, false); ch.Mesh = new Mesh { name = "craft slice loot" }; ch.Go.AddComponent<MeshFilter>().sharedMesh = ch.Mesh;
                    var mr = ch.Go.AddComponent<MeshRenderer>(); mr.sharedMaterials = mats; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                }
                foreach (int i in ch.In)
                {
                    var p = Pieces[i]; if (p.Gone) continue; var q = Quaternion.Euler(0f, p.Yaw, 0f); var t = tris[p.Kind];
                    if (p.Kind == 0) { Box(v, n, t, p.At + Vector3.up * 0.04f, q * Quaternion.Euler(9f, 0f, 6f), new Vector3(0.34f, 0.03f, 0.22f)); Box(v, n, t, p.At + Vector3.up * 0.07f + q * new Vector3(0.08f, 0f, 0.05f), q * Quaternion.Euler(-14f, 40f, 0f), new Vector3(0.2f, 0.025f, 0.12f)); }
                    else if (p.Kind == 1) { Box(v, n, t, p.At + Vector3.up * 0.03f, q, new Vector3(0.5f, 0.04f, 0.3f)); Box(v, n, t, p.At + Vector3.up * 0.08f + q * new Vector3(0.1f, 0f, 0f), q * Quaternion.Euler(0f, 25f, 12f), new Vector3(0.3f, 0.04f, 0.24f)); }
                    else { Box(v, n, t, p.At + Vector3.up * 0.07f, q * Quaternion.Euler(0f, 0f, 4f), new Vector3(0.16f, 0.14f, 0.11f)); Box(v, n, t, p.At + Vector3.up * 0.15f, q * Quaternion.Euler(0f, 0f, 4f), new Vector3(0.07f, 0.03f, 0.07f)); }
                }
                ch.Mesh.Clear(); ch.Mesh.indexFormat = v.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
                ch.Mesh.SetVertices(v); ch.Mesh.SetNormals(n); ch.Mesh.subMeshCount = 3; for (int k = 0; k < 3; k++) ch.Mesh.SetTriangles(tris[k], k); ch.Mesh.RecalculateBounds(); ch.Go.SetActive(v.Count > 0);
            }
            dirty.Clear(); LastRebuildMs = (float)sw.Elapsed.TotalMilliseconds;
        }
        static GameObject Part(Transform parent, Vector3 local, Vector3 euler, Vector3 scale, Material m)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(g.GetComponent<Collider>()); g.transform.SetParent(parent, false);
            g.transform.localPosition = local; g.transform.localRotation = Quaternion.Euler(euler); g.transform.localScale = scale; g.GetComponent<MeshRenderer>().sharedMaterial = m; return g;
        }
        Plate MakePlate(Vector3 at, float yaw)
        {
            if (!benchSteel) benchSteel = Mat("wreck plate (grey-box)", new Color(0.15f, 0.16f, 0.18f), 0.4f, 0.8f);
            var go = new GameObject("big scrap (CRAFT-SLICE-1)"); go.transform.SetParent(root, false); go.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
            Part(go.transform, new Vector3(0f, 0.32f, 0f), new Vector3(24f, 0f, 8f), new Vector3(1.5f, 0.06f, 1.0f), benchSteel);
            Part(go.transform, new Vector3(0.35f, 0.5f, 0.2f), new Vector3(-58f, 30f, 0f), new Vector3(0.9f, 0.05f, 0.7f), benchSteel);
            Part(go.transform, new Vector3(-0.4f, 0.2f, -0.25f), new Vector3(0f, 12f, 70f), new Vector3(0.5f, 0.05f, 0.8f), benchSteel);
            var col = go.AddComponent<BoxCollider>(); col.center = new Vector3(0f, 0.4f, 0f); col.size = new Vector3(1.5f, 0.8f, 1.1f); // still: the crosshair and the axe find it, nothing moves it
            return new Plate { Root = go.transform, At = at };
        }

        // ---------------- the bench at the wake hull ----------------
        // THE RESERVED SPOT: Coder 3's crash lay reserves it (CrashWatchRig.BenchSpot: a place and a facing, the bench faces him); he does not choose it and neither does this file
        bool ReadSpot()
        {
            if (!CrashWatchRig.BenchSpot(out var at, out float yaw)) { BenchSpotKnown = false; BenchNote = "the crash has reserved NO bench spot (yet)"; return false; }
            BenchAt = at; BenchYaw = yaw; BenchSpotKnown = true; BenchNote = $"reserved by the crash lay, {Flat(at - r.WakeAt).magnitude:0.0} m from where he wakes"; return true;
        }
        public bool BenchSpotKnown { get; private set; } public Collider BenchSolid { get; private set; } bool stoodSaid;
        /// <summary>The bench's footprint and height (the Lead 12-28: little room at the spot, within about 1 m by 0.6 m)</summary>
        public const float BenchLongM = 1f, BenchDeepM = 0.6f, BenchTopM = 0.86f;
        public bool BenchBuilt => bench; float builtAt = -9f; public int BenchBuilds { get; private set; }
        float SpotFarM { get { var me = one.Valley.Player.transform.position; return Flat(BenchAt - me).magnitude; } }
        bool SpotNear => SpotFarM <= Mathf.Max(0.5f, S.craftBenchBuildM);
        public bool CanBuildBench => !BenchByHammer && laid && !bench && (BenchSpotKnown || ReadSpot()) && SpotNear && BenchCosts > 0 && Pack(BenchPays) >= BenchCosts;
        public string BenchNeeds => bench ? "built, at the hull" : $"{BenchWords(Pack(BenchPays))}, " + (!BenchSpotKnown && !ReadSpot() ? "at the hull" : SpotNear ? "it goes up here at the hull" : $"it goes up at the hull, {SpotFarM:0} m from here");
        /// <summary>BY HAND, BENCH: its price out of the pack, the bench on its reserved spot</summary>
        public bool BuildBench()
        {
            if (!laid || !inv || inv.Inv == null) return false; var me = one.Valley.Player.transform.position; int need = BenchCosts;
            if (BenchByHammer) { Sfx.Play("cant_thud", me, 0.6f); Say("the work bench is built with the hammer: its build menu has it"); return false; }
            if (bench) { Sfx.Play("cant_thud", me, 0.6f); Say("the bench is built: it stands at the hull"); return false; }
            if (need <= 0 || Pack(BenchPays) < need) { Sfx.Play("cant_thud", me, 0.6f); Say($"the bench needs {BenchWords(Pack(BenchPays))}"); return false; }
            if (!ReadSpot()) { Sfx.Play("cant_thud", me, 0.6f); Say("no place for the bench at the hull yet"); return false; }
            if (!SpotNear) { Sfx.Play("cant_thud", me, 0.6f); Say($"the bench goes up at the hull, {SpotFarM:0} m from here: go there to build it"); return false; }
            if (Flat(me - BenchAt).magnitude < 0.9f && Mathf.Abs(me.y - BenchAt.y) < 2f) { Sfx.Play("cant_thud", me, 0.6f); Say("he stands where the bench goes: step aside"); return false; }
            for (int k = 0; k < need; k++) inv.TakeOne(BenchPays);
            Raise(me, "bench built by hand"); return true;
        }
        // the bench goes up at BenchAt, BenchYaw (paid already): it grows from small, with its sounds and words
        void Raise(Vector3 me, string note)
        {
            MakeBench(); builtAt = Time.time; BenchBuilds++; stoodSaid = false; bench.localScale = Vector3.one * 0.05f;
            Sfx.Play("bullet_hit_metal", me, 0.8f, 0.7f); Sfx.Play("stone_drop_snow", BenchAt, 1f, 0.9f); Sfx.Play("bullet_hit_metal", BenchAt, 0.9f, 0.6f);
            Say("built the bench: left click on it to craft", 5f); PlayLog.Note(note);
        }

        // ---------------- PLAY-FIX-1 (5): the bench is a piece of the hammer ----------------
        // The director, 31 Dec: "I think bench need to be build using hammer" (his 30 Dec: a piece with no build range). With grid.frame
        // on, the build menu lists "Work bench" (Loop/BuildExtras.cs: the builder does the menu, the aim, the turn, the ghost and the
        // mouse; this file the rest). He sets it where HE aims: on the ground or a floor, turned by R; no reserved spot at the hull
        // and no range from it. It costs its row in Tables/pieces.csv (PLAY-FIX-4, the director: 4 sticks, no metal), counted and taken by the builder's own pay: pack, hand, lying near. One bench a world for now.
        // It stands free where he aims: it is not snapped to the build grid's squares and starts no grid (that is a piece inside the builder).
        // It cannot be taken back yet: its top is written into the wood's floor read, and that read has no way to forget.
        // SAVED with the land page under it (GroundData.Page.Extra "bench": where, its height, its turn), as the builder saves its
        // builds; a page that leaves the window takes the bench out of the scene and brings it back. On fixed ground it is not saved.
        // With grid.frame off none of this is reached: the builder never reads the list, and the bench is built by hand at the hull as before.
        public static bool BenchByHammer => GE.Survival.Loop.Grid.GridBuild.FrameOn;
        public const string BenchKey = "bench"; public const int BenchSaveVersion = 1;
        (Vector3 at, float yaw)? kept; bool keptFromLoad; GroundData saveData; GroundData.Page awayOn;
        /// <summary>A bench of this world is away with its land page (he walked far from it): none can be set meanwhile</summary>
        public bool BenchAway => !bench && kept.HasValue;
        public int BenchSets { get; private set; } public int BenchLoads { get; private set; }
        /// <summary>PLAY-FIX-4: the bench's one price, its row in Tables/pieces.csv: what pays and how many. No row, or no whole count: 0, and it cannot be built</summary>
        public static string BenchPays { get { var p = GE.Survival.Loop.Grid.GridBuild.PieceRow(BenchKey); return p != null ? p.Text("pay") : ""; } }
        public static int BenchCosts { get { var p = GE.Survival.Loop.Grid.GridBuild.PieceRow(BenchKey); return p != null ? Mathf.Max(0, p.Whole("cost")) : 0; } }
        static string BenchWords(float have) => BenchCosts > 0 ? $"{BenchCosts} {BenchPays}{(BenchCosts == 1 ? "" : "s")}, you have {have:0}" : "a price in its row of pieces.csv";
        // the hammer counts as for its own pieces: the pack, the hand, and what lies near him
        static float BenchHas { get { GE.Survival.Loop.Grid.BuildPay.Have(new GE.Survival.Loop.Grid.BuildPay.Part { Id = BenchPays, Count = BenchCosts }, out float own, out float near); return own + near; } }
        string IBuildExtra.Id => GE.Survival.Loop.Grid.GridBuild.BenchId;
        string IBuildExtra.Name => "Work bench";
        string IBuildExtra.Cost => r && r.S ? $"{BenchWords(BenchHas)}   (it cannot be moved later)" : ""; // the builder shows this in the menu and on the sign while the ghost shows
        bool IBuildExtra.Ok(out string why) { why = "aim at the ground or a floor"; return false; }
        void IBuildExtra.Set(out string why) { why = "aim at the ground or a floor"; }
        bool IBuildExtra.Back(out string why) { why = ""; return false; }
        Vector3 IBuildExtraAt.Size => new Vector3(BenchLongM, BenchTopM, BenchDeepM);
        readonly Collider[] benchHits = new Collider[16];
        public bool OkAt(Vector3 foot, float yaw, out string why)
        {
            why = "";
            if (!laid || !inv || inv.Inv == null) { why = "not in this world yet"; return false; }
            if (bench || kept.HasValue) { why = "one work bench a world: yours stands already"; return false; }
            if (BenchCosts <= 0 || BenchHas < BenchCosts) { why = BenchWords(BenchHas); return false; }
            var rot = Quaternion.Euler(0f, yaw, 0f); float lo = float.MaxValue, hi = float.MinValue; var g = one.Valley.Ground;
            foreach (float x in new[] { -BenchLongM * 0.5f, BenchLongM * 0.5f }) foreach (float z in new[] { -BenchDeepM * 0.5f, BenchDeepM * 0.5f })
            { var q = foot + rot * new Vector3(x, 0f, z); float y = g != null && g.Contains(q.x, q.z) ? g.SurfaceHeight(q.x, q.z) : foot.y; lo = Mathf.Min(lo, y); hi = Mathf.Max(hi, y); }
            if (hi - lo > 0.3f && Mathf.Abs(foot.y - hi) < 0.5f) { why = "the ground is too steep here"; return false; }
            int n = Physics.OverlapBoxNonAlloc(foot + Vector3.up * (0.3f + (BenchTopM - 0.3f) * 0.5f), new Vector3(BenchLongM * 0.5f, (BenchTopM - 0.3f) * 0.5f, BenchDeepM * 0.5f), benchHits, rot, ~0, QueryTriggerInteraction.Ignore);
            var pl = one.Valley.Player.transform;
            for (int i = 0; i < n; i++) { var c = benchHits[i]; if (!c) continue; if (c.transform.IsChildOf(pl)) { why = "step aside: you stand where it goes"; return false; } why = "something is in the way"; return false; }
            return true;
        }
        public void SetAt(Vector3 foot, float yaw, out string why)
        {
            if (!OkAt(foot, yaw, out why)) return;
            if (!GE.Survival.Loop.Grid.BuildPay.Take(BenchKey, out why)) return;
            BenchAt = foot; BenchYaw = yaw; BenchSpotKnown = true; BenchNote = "set by him with the hammer"; kept = (foot, yaw); keptFromLoad = false; BenchSets++;
            Raise(one.Valley.Player.transform.position, "bench set with the hammer"); why = "";
        }
        public bool BackAt(Collider aimed, out string why)
        {
            why = ""; if (!bench || !aimed || !aimed.transform.IsChildOf(bench)) return false;
            why = "it stays where it stands (it cannot be moved yet)"; return true;
        }

        /// <summary>GROUND-PRESS-1: a foundation moved the land under the bench: it goes with it</summary>
        public void LandRode(float dy)
        {
            if (!bench)
                return;
            BenchAt += Vector3.up * dy;
            bench.position = BenchAt;
            CrashWatchRig.BenchRode(BenchSolid, dy);
            if (kept.HasValue)
                kept = (BenchAt, BenchYaw);
        }

        // each frame: listen to the land he stands on (the seeded world's moving window); set a bench a page or a load brought
        void BenchSaveTick()
        {
            var g = BenchByHammer && one && one.Valley is IWindowSave ws && ws.Windowed ? one.Valley.Ground : null;
            if (g != saveData && (g != null || !kept.HasValue))
            {
                UnhookSave(); saveData = g;
                if (g != null) { g.PageExported += OnPageOut; g.PageImported += OnPageIn; g.Reloading += OnReloading; }
            }
            if (!kept.HasValue || bench || awayOn != null || !laid) return;
            BenchAt = kept.Value.at; BenchYaw = kept.Value.yaw; BenchSpotKnown = true; BenchNote = "set by him with the hammer (from the save or back with its land)"; keptFromLoad = false;
            MakeBench(); builtAt = -9f; stoodSaid = false; BenchLoads++; BuildExtras.SayPlaced(GE.Survival.Loop.Grid.GridBuild.BenchId, BenchAt, BenchYaw);
        }
        void UnhookSave() { if (saveData != null) { saveData.PageExported -= OnPageOut; saveData.PageImported -= OnPageIn; saveData.Reloading -= OnReloading; } saveData = null; }
        void OnPageOut(GroundData.Page page, int i0, int j0)
        {
            var g = saveData; if (g == null) return;
            var c = new Vector3(g.Origin.x + i0 * g.Cell, 0f, g.Origin.y + j0 * g.Cell); float x1 = c.x + page.W * g.Cell, z1 = c.z + page.H * g.Cell;
            bool on = bench && kept.HasValue && BenchAt.x >= c.x && BenchAt.x < x1 && BenchAt.z >= c.z && BenchAt.z < z1;
            if (g.SaveExport)
            {   // a save reads the page: a copy, nothing taken away; a bench an older save left in this page goes
                if (on) { (page.Extra ??= new Dictionary<string, float[]>())[BenchKey] = new[] { BenchSaveVersion, BenchAt.x - c.x, BenchAt.y, BenchAt.z - c.z, BenchYaw }; page.Changed = true; }
                else page.Extra?.Remove(BenchKey);
                return;
            }
            if (!on) return;
            (page.Extra ??= new Dictionary<string, float[]>())[BenchKey] = new[] { BenchSaveVersion, BenchAt.x - c.x, BenchAt.y, BenchAt.z - c.z, BenchYaw }; page.Changed = true; awayOn = page;
            BuildExtras.SayGone(GE.Survival.Loop.Grid.GridBuild.BenchId, BenchAt); CloseList(); Destroy(bench.gameObject); bench = null; BenchSolid = null; BenchAimed = false;
        }
        void OnPageIn(GroundData.Page page, int i0, int j0)
        {
            var g = saveData; if (g == null || !BenchByHammer || page.Extra == null || !page.Extra.TryGetValue(BenchKey, out var a)) return;
            page.Extra.Remove(BenchKey); if (awayOn == page) awayOn = null;
            if (a == null || a.Length < 5 || Mathf.RoundToInt(a[0]) != BenchSaveVersion) { Debug.LogWarning("CRAFT bench in the save not set: written by another version"); return; }
            if (bench) return; // one a world: the one that stands stays
            kept = (new Vector3(g.Origin.x + i0 * g.Cell + a[1], a[2], g.Origin.y + j0 * g.Cell + a[3]), a[4]); keptFromLoad = true;
        }
        // a load is about to replace the whole window: the bench that stands goes, the save's bench comes with its page
        void OnReloading() { if (bench) { CloseList(); Destroy(bench.gameObject); } bench = null; BenchSolid = null; BenchAimed = false; kept = null; keptFromLoad = false; awayOn = null; }

        void MakeBench()
        {
            var best = BenchAt; float yaw = BenchYaw;
            if (!benchWood) benchWood = Mat("bench wood (grey-box)", new Color(0.36f, 0.33f, 0.3f), 0.1f, 0f);
            if (!benchSteel) benchSteel = Mat("wreck plate (grey-box)", new Color(0.15f, 0.16f, 0.18f), 0.4f, 0.8f);
            bench = new GameObject("Bench at the wake hull (CRAFT-SLICE-1)").transform; bench.SetParent(root, false); bench.SetPositionAndRotation(best, Quaternion.Euler(0f, yaw, 0f));
            float L = BenchLongM, D = BenchDeepM, T = BenchTopM;
            Part(bench, new Vector3(0f, T - 0.04f, 0f), Vector3.zero, new Vector3(L, 0.08f, D), benchWood);
            foreach (float x in new[] { -L * 0.5f + 0.06f, L * 0.5f - 0.06f }) foreach (float z in new[] { -D * 0.5f + 0.07f, D * 0.5f - 0.07f }) Part(bench, new Vector3(x, (T - 0.08f) * 0.5f, z), Vector3.zero, new Vector3(0.09f, T - 0.08f, 0.09f), benchWood);
            Part(bench, new Vector3(0f, 0.25f, 0f), Vector3.zero, new Vector3(L - 0.15f, 0.05f, D - 0.1f), benchWood);
            Part(bench, new Vector3(L * 0.5f - 0.16f, T + 0.09f, 0.1f), Vector3.zero, new Vector3(0.2f, 0.18f, 0.16f), benchSteel); // the vice
            Part(bench, new Vector3(-0.18f, T + 0.015f, -0.05f), new Vector3(0f, 20f, 0f), new Vector3(0.4f, 0.03f, 0.26f), benchSteel); // a plate laid on it
            var box = bench.gameObject.AddComponent<BoxCollider>(); box.center = new Vector3(0f, T * 0.5f, 0f); box.size = new Vector3(L, T, D); BenchSolid = box; // one still solid: his body, machine bodies and a bite meet it
        }
        bool BenchUnderCross()
        {
            if (!bench) return false; var me = one.Valley.Player.transform.position; var mid = BenchAt + Vector3.up * 0.6f;
            if (Flat(me - mid).magnitude > BenchReachM || Mathf.Abs(me.y - BenchAt.y) > 2f) return false;
            var fc = one.Valley.Camera; var ray = fc ? fc.AimRay : new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            var lr = new Ray(bench.InverseTransformPoint(ray.origin), bench.InverseTransformVector(ray.direction));
            return new Bounds(new Vector3(0f, 0.5f, 0f), new Vector3(BenchLongM + 0.3f, 1.2f, BenchDeepM + 0.3f)).IntersectRay(lr);
        }

        // ---------------- each frame: only what is beside him ----------------
        void Update()
        {
            BenchSaveTick();
            if (!r || !r.S || !r.CrashLaid || !one || one.Valley == null || !one.Valley.Player || !inv || inv.Inv == null) return;
            if (!laid)
            {   // once the hull night stands (his place and its fire are known) and the search has laid its places, or after a wait
                var se = CrashWatchSearch.I; bool wait = S.hullNight && !r.HullNightLaid && !r.HullNightGivenUp;
                if (((se && !se.Laid) || wait) && Time.time - beganAt < 45f) return; LayAll();
            }
            if (dirty.Count > 0) Rebuild();
            if (!fd) fd = FrozenDead.I;
            if (trigMine == null) trigMine = () => ListOpen || BenchAimed || (trigPrev != null && trigPrev());
            if (LoopGun.TriggerTaken != trigMine) { trigPrev = LoopGun.TriggerTaken; LoopGun.TriggerTaken = trigMine; } // a click on the bench is not a shot
            if (CrashWatchDeath.Down) { Aimed = -1; BenchAimed = false; CloseList(); fDownAt = -1f; return; }
            foreach (var p in Plates) if (p.Root && p.JoltT > -1f) { float k = Mathf.Clamp01((Time.time - p.JoltT) / 0.25f); p.Root.localScale = Vector3.one * (1f + 0.08f * Mathf.Sin(k * Mathf.PI)); if (k >= 1f) p.JoltT = -9f; }

            var me = one.Valley.Player.transform.position; var fc = one.Valley.Camera; var ray = fc ? fc.AimRay : new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            // the lying thing under the crosshair, in reach
            int best = -1; float bd = 1e9f;
            if (!ListOpen && !inv.PackShown) foreach (int i in Near(me, ReachM)) { var at = Pieces[i].At + Vector3.up * 0.05f; if (!FKey.Passes(ray, at, AimPadM)) continue; float d = Vector3.Dot(at - ray.origin, ray.direction); if (d < bd) { bd = d; best = i; } }
            Aimed = best;
            BenchAimed = Aimed < 0 && !inv.PackShown && BenchUnderCross();
            Keys(me);
            if (ListOpen && (Flat(me - BenchAt).magnitude > BenchReachM + 1.5f)) CloseList();
            if (ListOpen) { ShowList(); if (Cursor.lockState != CursorLockMode.None) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; } }
            else if (Aimed >= 0 && !FKey.CoreOwns) Hint($"{Words[Pieces[Aimed].Kind]}: F takes it, hold F takes all near");
            else if (BenchAimed && !FKey.CoreOwns) Hint("the bench: left click to craft");
            if (bench && builtAt > 0f) { float k = Mathf.Clamp01((Time.time - builtAt) / 0.35f); bench.localScale = Vector3.one * Mathf.Lerp(0.05f, 1f, k * (2f - k)); if (k >= 1f) builtAt = -9f; }
            if (bench && builtAt < 0f && !stoodSaid) { stoodSaid = true; Physics.SyncTransforms(); CrashWatchRig.BenchStands(BenchSolid); } // once, at its full size: wood rests on its top, machines and a bite meet a wall // it rises on its spot
            Ask();
        }
        public int FPresses { get; private set; } public string FPressNote { get; private set; } = "";
        void Keys(Vector3 me)
        {
            var kb = Keyboard.current; var mouse = Mouse.current; if (kb == null) return;
            if (kb.fKey.wasPressedThisFrame) { FPresses++; FPressNote = $"aimed {Aimed}, list open {ListOpen}, core {FKey.CoreOwns}, F used this frame {FKey.ActedFrame == Time.frameCount}"; } // for the gate: what a press of F met
            if (ListOpen)
            {
                if (kb.escapeKey.wasPressedThisFrame || kb.fKey.wasPressedThisFrame || kb[GE.Survival.Loop.LoopModes.PackKey].wasPressedThisFrame /* MODES-1: the pack's key, Tab as the game stands */ || (mouse != null && mouse.rightButton.wasPressedThisFrame)) { if (kb.fKey.wasPressedThisFrame) { tookFrame = Time.frameCount; FKey.Acted(); } CloseList(); return; }
                if (mouse != null && mouse.leftButton.wasPressedThisFrame && Time.frameCount > openedFrame + 1)
                {
                    Vector2 m = mouse.position.ReadValue();
                    if (Over(make[0], m)) Make(0); else if (Over(make[1], m)) Make(1); else { int hit = -1; for (int i = 2; i < drawn; i++) if (Over(make[i], m)) hit = i; if (hit >= 0) Make(WhichOf(hit)); /* HEADLAMP-1, FOREST-ITEMS */ else if (!Over(panel, m)) CloseList(); }
                }
                return;
            }
            if (BenchAimed && mouse != null && mouse.leftButton.wasPressedThisFrame && Cursor.lockState == CursorLockMode.Locked) { OpenList(); return; }
            if (GE.Survival.Inventory.OneWindow.On && BenchAimed && Aimed < 0 && kb.fKey.wasPressedThisFrame && !FKey.CoreOwns && FKey.ActedFrame != Time.frameCount) { tookFrame = Time.frameCount; FKey.Acted(); OpenList(); return; } // WINDOW-ROWS-1 (answer 5): F on the bench opens the one window
            // F: a tap takes the one under the crosshair, a hold takes all near
            if (FKey.CoreOwns) { fDownAt = -1f; return; }
            if (WillAct.SwitchOn && Aimed >= 0) SayAimed();
            if (kb.fKey.wasPressedThisFrame && Aimed >= 0 && FKey.ActedFrame != Time.frameCount) { fDownAt = Time.time; fHeld = false; }
            float holdS = 0.35f;
            if (fDownAt >= 0f && kb.fKey.isPressed && !fHeld && Time.time - fDownAt >= holdS) { fHeld = true; if (WillAct.SwitchOn && Aimed >= 0) WillAct.Did(WillAct.Key.F, this, Token(Aimed)); TakeNear(me); }
            if (fDownAt >= 0f && kb.fKey.wasReleasedThisFrame) { if (!fHeld && Aimed >= 0) TakeOne(Aimed, true); fDownAt = -1f; }
            if (fDownAt >= 0f) { tookFrame = Time.frameCount; FKey.Acted(); } // this hold is mine: the bag and the core leave it
            if (!kb.fKey.isPressed) fDownAt = -1f;
        }
        bool Into(int i)
        {
            string id = Ids[Pieces[i].Kind];
            if (CrashWatchSearch.PackTakes != null && !CrashWatchSearch.PackTakes(inv.Inv, id)) return false;
            if (inv.Inv.Add(id, id) < 0) return false;
            Remove(i); Taken++; return true;
        }
        void Sound(int kind, Vector3 at) => Sfx.Play(kind == 0 ? "stone_clack" : "pickup_rustle", at, kind == 0 ? 0.7f : 1f, kind == 0 ? 1.5f : 0.9f);
        public bool TakeOne(int i, bool say)
        {
            if (i < 0 || i >= Pieces.Count || Pieces[i].Gone) return false; int kind = Pieces[i].Kind; var at = Pieces[i].At; tookFrame = Time.frameCount; FKey.Acted(); if (WillAct.SwitchOn) WillAct.Did(WillAct.Key.F, this, Token(i));
            if (!Into(i)) { Sfx.Play("cant_thud", at, 0.6f); if (say) Say("no room in the pack"); return false; }
            Sound(kind, at); if (say) Say($"{Words[kind]} ({Pack(Ids[kind])} in the pack)"); PlayLog.Note($"took {Words[kind]}"); return true;
        }
        public int TakeNear(Vector3 me)
        {
            var all = new List<int>(Near(me, Mathf.Max(1f, S.craftGatherM))); all.Sort((a, b) => (Pieces[a].At - me).sqrMagnitude.CompareTo((Pieces[b].At - me).sqrMagnitude));
            int[] got = new int[3]; int n = 0; bool full = false; tookFrame = Time.frameCount; FKey.Acted();
            foreach (int i in all) { int kind = Pieces[i].Kind; if (Into(i)) { got[kind]++; n++; } else full = true; }
            var said = new List<string>(); for (int k = 0; k < 3; k++) if (got[k] > 0) said.Add($"{Words[k]} x{got[k]}");
            if (n > 0) { Sound(got[0] > 0 ? 0 : 1, me); PlayLog.Note($"took all near: {string.Join(", ", said)}"); }
            else Sfx.Play("cant_thud", me, 0.6f);
            Say(n > 0 ? $"took {string.Join(", ", said)}{(full ? " (no room for the rest)" : "")}" : full ? "no room in the pack" : "nothing lies near");
            return n;
        }

        // ---------------- the axe on a plate ----------------
        bool AxeOnPlate(Vector3 at)
        {
            if (!laid || Plates.Count == 0 || !one || one.Valley == null) return false;
            var me = one.Valley.Player.transform.position; Plate hit = null; float bd = 1.3f;
            foreach (var p in Plates) { if (!p.Root || Flat(p.At - me).magnitude > 3f) continue; float d = Flat(p.At - at).magnitude; if (d < bd) { bd = d; hit = p; } }
            if (hit == null) return false;
            if (GE.Survival.Move.MoveAct.Busy) return true; // a strike that comes due while he dives or is down is swallowed, as on wood
            int need = Mathf.Max(1, S.craftMetalBigStrikes); hit.Struck++; hit.JoltT = Time.time; LoopCraft.ExtraStrikes++; // it wears the axe as any landed strike does
            Sfx.Play("bullet_hit_metal", at, 0.8f, 0.8f);
            if (hit.Struck < need) { Say($"the axe bites the plate ({hit.Struck} / {need})", 2f); return true; }
            int gives = Mathf.Max(1, S.craftMetalBigGives); uint h = Hash(r.T.Seed, Mathf.RoundToInt(hit.At.x * 10f), Mathf.RoundToInt(hit.At.z * 10f));
            for (int k = 0; k < gives; k++)
            {
                var d = Quaternion.Euler(0f, k * (360f / gives) + U(h, k) * 40f, 0f) * Vector3.forward * (0.45f + U(h, k + 7) * 0.35f); var p = hit.At + d; p.y = Mathf.Max(r.GroundY(p.x, p.z), hit.At.y - 0.3f);
                Add(0, p, U(h, k + 20) * 360f);
            }
            Sfx.Play("stone_drop_snow", hit.At, 1f, 1.2f); Destroy(hit.Root.gameObject); Plates.Remove(hit); PlatesBroken++;
            Say($"the plate breaks: {gives} pieces of scrap metal lie there", 4f); PlayLog.Note("big scrap broken with the axe"); return true;
        }

        // ---------------- the recipes ----------------
        public struct Cost { public string Id, Word; public int Have, Want; public bool Met => Have >= Want; }
        public sealed class Recipe { public string Name, Gives, Blocked = ""; public readonly List<Cost> Costs = new List<Cost>(); public bool Done; public bool Ready { get { if (Done || Blocked.Length > 0) return false; foreach (var c in Costs) if (!c.Met) return false; return true; } } }
        int LyingBy(string id) { if (S.craftNearBenchM <= 0f) return 0; int kind = System.Array.IndexOf(Ids, id), n = 0; if (kind < 0) return 0; foreach (int i in Near(BenchAt, S.craftNearBenchM)) if (Pieces[i].Kind == kind) n++; return n; }
        public int Have(string id) => Pack(id) + LyingBy(id) + BenchMakes.InStores(id, BenchAt); // FOREST-ITEMS: a storage box in reach counts (none stands: 0)
        Cost C(string id, string word, int want) => new Cost { Id = id, Word = word, Have = Have(id), Want = want };
        int MagSize { get { var pat = CrashWatchPatrol.I; return pat && pat.Gun && pat.Gun.Frames != null && pat.Gun.Frames.Length > 3 ? Mathf.Max(1, pat.Gun.Frames[3].MagSize) : 45; } }
        int AmmoMags => Mathf.Max(1, Mathf.RoundToInt(S.craftAmmoRounds / (float)MagSize));
        public Recipe Clothes()
        {
            var z = fd ? fd.settings.frozen : null; var k = new Recipe { Name = "Warm clothes", Gives = z != null ? $"the coat becomes warm clothes: +{z.clothesC:0} warmer, {(!WearRule.ByHand ? "worn at once" : FrozenDead.CoatC > 0f ? "to wear; take the coat off into the pack and it costs less" : "to wear")}" : "warm clothes" };
            k.Done = FrozenDead.HasClothes; if (!fd || z == null) { k.Blocked = "not in this world"; return k; }
            if (FrozenDead.CoatForBench) k.Costs.Add(new Cost { Id = "coat", Word = WearRule.ByHand ? "coat" : "coat, worn", Have = 1, Want = 1 });
            k.Costs.Add(C(Cloth, "cloth", fd.ClothPrice)); if (S.craftClothesMetal > 0) k.Costs.Add(C(Metal, "scrap metal", S.craftClothesMetal));
            return k;
        }
        public Recipe Ammo()
        {
            int mags = AmmoMags; var k = new Recipe { Name = "Rifle ammo", Gives = $"{mags * MagSize} rounds: {mags} magazine{(mags == 1 ? "" : "s")} into the pack" };
            var pat = CrashWatchPatrol.I; if (!pat) k.Blocked = "not in this world";
            k.Costs.Add(C(Powder, "powder tin", Mathf.Max(1, S.craftAmmoPowder))); if (S.craftAmmoMetal > 0) k.Costs.Add(C(Metal, "scrap metal", S.craftAmmoMetal));
            return k;
        }
        // HEADLAMP-1: the head light, a third row: only with gear.head_lamp, and only once he has held a lens. Made empty and worn at once; its cost is lamp.cost_* in numbers.csv
        bool LampRow => GE.Survival.Rig.HeadLamp.SwitchOn && GE.Survival.Rig.HeadLamp.I && (GE.Survival.Rig.HeadLamp.I.LensHeld || Pack("lens") > 0);
        // FOREST-ITEMS: after those, whatever the list of further recipes shows (Core.BenchMakes); a recipe's number is 3 and on, in the list's order
        readonly List<BenchMakes.Row> more = new List<BenchMakes.Row>(); List<BenchMakes.Row> More { get { BenchMakes.Shown(more); return more; } }
        public int Rows => Mathf.Min((LampRow ? 3 : 2) + More.Count, make.Length);
        int WhichOf(int row) => row < 2 || (row == 2 && LampRow) ? row : row + (LampRow ? 0 : 1);
        public Recipe Further(int n)
        {
            var m = More; if (n < 0 || n >= m.Count) return null; var r = m[n]; var k = new Recipe { Name = r.Name, Gives = r.Gives, Blocked = r.Blocked(), Done = r.Done() };
            foreach (var p in r.Parts()) if (p.N >= 1) k.Costs.Add(C(p.Id, p.Word, p.N)); return k;
        }
        public Recipe HeadLight()
        {
            var z = GE.Survival.Rig.HeadLampSettings.Live; var k = new Recipe { Name = "Head light", Gives = WearRule.ByHand ? "to wear, empty: it takes a power cell (U)" : "worn at once, empty: it takes a power cell (U)" }; var l = GE.Survival.Rig.HeadLamp.I; k.Done = WearRule.ByHand ? WearRule.Has(GE.Survival.Rig.HeadLamp.ThingId) : l && l.Worn; if (!l) k.Blocked = "not in this world";
            foreach (var (id, word, n) in new[] { ("lens", "lens", z.costLens), ("wire", "wire", z.costWire), (Cloth, "cloth", z.costCloth) }) if (n >= 1f) k.Costs.Add(C(id, word, Mathf.RoundToInt(n)));
            return k;
        }
        // what a recipe takes: what lies by the bench first (it need not be carried), then the pack
        void Spend(Recipe k)
        {
            foreach (var c in k.Costs)
            {
                if (c.Id == "coat" && !WearRule.ByHand) continue; int left = c.Want, kind = System.Array.IndexOf(Ids, c.Id);
                if (S.craftNearBenchM > 0f && kind >= 0) foreach (int i in new List<int>(Near(BenchAt, S.craftNearBenchM))) { if (left <= 0) break; if (Pieces[i].Kind == kind) { Remove(i); left--; } }
                while (left > 0 && BenchMakes.TakeFromStore(c.Id, BenchAt)) left--; // then a storage box, then the pack
                for (; left > 0; left--) inv.TakeOne(c.Id);
            }
        }
        public bool Make(int which)
        {
            var me = one.Valley.Player.transform.position;
            if (which == 0)
            {
                var k = Clothes(); if (!k.Ready) { Refuse(k); return false; }
                Spend(k); string made = WearRule.ByHand ? WearRule.Made(FrozenDead.ClothesId, "warm clothes") : null; if (made == null) fd.SetClothes(true); ClothesMade++; Sfx.Play("pickup_rustle", me, 1f, 0.7f);
                Say(made ?? $"made the warm clothes: worn (+{fd.settings.frozen.clothesC:0} warmer)", 4f); PlayLog.Note("clothes made"); return true;
            }
            if (which == 2)
            {
                if (Rows < 3) return false; var k = HeadLight(); if (!k.Ready) { Refuse(k); return false; }
                Spend(k); string made = WearRule.ByHand ? WearRule.Made(GE.Survival.Rig.HeadLamp.ThingId, "head light") : null; if (made == null) GE.Survival.Rig.HeadLamp.I.Wear(); Sfx.Play("pickup_rustle", me, 1f, 0.9f); Say(made ?? "made the head light: worn, and empty (U puts a power cell in)", 4f); PlayLog.Note("head light made"); return true;
            }
            if (which >= 3)
            {
                var k = Further(which - 3); if (k == null) return false; var row = more[which - 3]; if (!k.Ready) { Refuse(k); return false; }
                Spend(k); row.Made?.Invoke(); Sfx.Play("pickup_rustle", me, 1f, 0.8f); Say(row.Said, 4f); PlayLog.Note($"{row.Id} made"); return true;
            }
            var a = Ammo(); if (!a.Ready) { Refuse(a); return false; }
            var pat = CrashWatchPatrol.I; int mags = AmmoMags, got = pat.AddMags(mags);
            if (got <= 0) { Sfx.Play("cant_thud", me, 0.6f); Say("no room in the pack for a magazine"); return false; }
            Spend(a); AmmoMade += got; Sfx.Play("reload_end", me, 1f, 1f);
            Say($"made {got * MagSize} rounds: {got} magazine{(got == 1 ? "" : "s")} into the pack", 4f); PlayLog.Note("ammo made"); return true;
        }
        void Refuse(Recipe k)
        {
            Sfx.Play("cant_thud", one.Valley.Player.transform.position, 0.6f);
            if (k.Done) { Say(WearRule.ByHand ? "you have one already" : "already worn"); return; }
            if (k.Blocked.Length > 0) { Say(k.Blocked); return; }
            var miss = new List<string>(); foreach (var c in k.Costs) if (!c.Met) miss.Add($"{c.Word} {c.Have} / {c.Want}"); Say($"{k.Name}: still needs {string.Join(", ", miss)}");
        }

        // what the HUD's own craft row reads (Core.CraftAsk): the clothes, as before, with the metal beside the cloth
        int askSum = -1;
        void Ask()
        {
            var k = Clothes(); var N = CraftAsk.Needs; N.Clear(); CraftAsk.Makes = "clothes"; CraftAsk.Done = k.Done; int sum = k.Done ? 1 : 0;
            foreach (var c in k.Costs) { N.Add(new CraftAsk.Need { Id = c.Id, Have = c.Have, Want = c.Want }); sum = sum * 31 + c.Have; }
            CraftAsk.Open = !k.Done && (Have(Cloth) > 0 || Have(Metal) > 0);
            CraftAsk.Bench = CraftAsk.BenchBuilt = bench; CraftAsk.BenchAt = BenchAt; CraftAsk.Wood = default;
            CraftAsk.Next = CraftAsk.Open && k.Ready && bench; CraftAsk.NextAt = BenchAt;
            CraftAsk.Verb = false; CraftAsk.Hold = 0f;
            if (Aimed >= 0) { CraftAsk.Verb = true; CraftAsk.Key = "F"; CraftAsk.Word = "take"; CraftAsk.VerbAt = Pieces[Aimed].At; }
            else if (BenchAimed && !ListOpen) { CraftAsk.Verb = true; CraftAsk.Key = "LMB"; CraftAsk.Word = "craft"; CraftAsk.VerbAt = BenchAt + Vector3.up * 0.8f; CraftAsk.LookedAt = Time.time; }
            if (sum != askSum) { askSum = sum; CraftAsk.ChangedAt = Time.time; }
        }

        // ---------------- the list ----------------
        int openedFrame = -9;
        public void OpenList() { if (GE.Survival.Inventory.OneWindow.On) { if (inv) inv.PackShown = true; Cursor.lockState = CursorLockMode.None; Cursor.visible = true; return; } // PACK-WINDOW-1: the one window instead of the old list
            if (ListOpen || !bench) return; ListOpen = true; openedFrame = Time.frameCount; Cursor.lockState = CursorLockMode.None; Cursor.visible = true; ShowList(); Sfx.Play("pickup_rustle", BenchAt, 0.6f, 1.3f); PlayLog.Note("bench list opened"); }
        public void CloseList() { if (!ListOpen) return; ListOpen = false; if (ListCanvas) ListCanvas.gameObject.SetActive(false); if (!inv || !inv.PackShown) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; } }
        // the list is drawn on its own canvas over the game: a dark plate, one row a recipe (name, what it gives, each cost with have / need), a MAKE button a row
        static readonly Color Ink = new Color(0.86f, 0.88f, 0.9f), Dim = new Color(0.55f, 0.58f, 0.62f), Ok = new Color(0.62f, 0.8f, 0.62f), Miss = new Color(0.86f, 0.52f, 0.36f), Amber = new Color(0.92f, 0.7f, 0.3f);
        public Canvas ListCanvas { get; private set; }
        RectTransform panel; readonly RectTransform[] make = new RectTransform[9]; readonly UnityEngine.UI.Image[] makeBg = new UnityEngine.UI.Image[9];
        readonly UnityEngine.UI.Text[] rowName = new UnityEngine.UI.Text[9], rowGives = new UnityEngine.UI.Text[9], rowCost = new UnityEngine.UI.Text[9], rowHave = new UnityEngine.UI.Text[9], makeWord = new UnityEngine.UI.Text[9]; UnityEngine.UI.Text noteText;
        /// <summary>The two MAKE buttons as the mouse sees them (screen points, from the bottom left)</summary>
        public Vector2 MakeAt0, MakeAt1, MakeAt2; public Vector2 MakeAtRow(int i) => ScreenOf((RectTransform)makeWord[i].transform.parent) + new Vector2(77f, -26f) * ListCanvas.scaleFactor;
        bool Over(RectTransform rt, Vector2 screen) => rt && RectTransformUtility.RectangleContainsScreenPoint(rt, screen, ListCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : ListCanvas.worldCamera);
        Vector2 ScreenOf(RectTransform rt) => RectTransformUtility.WorldToScreenPoint(ListCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : ListCanvas.worldCamera, rt.position);
        static string Hex(Color c) => ColorUtility.ToHtmlStringRGB(c);
        RectTransform Tile(Transform parent, string name, Vector2 at, Vector2 size, Color c, out UnityEngine.UI.Image img)
        {   // at: from the parent's top left corner, x right and y down, to this plate's top left corner
            var go = new GameObject(name, typeof(RectTransform)); var rt = (RectTransform)go.transform; rt.SetParent(parent, false); rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f); rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(at.x, -at.y); rt.sizeDelta = size; img = go.AddComponent<UnityEngine.UI.Image>(); img.color = c; img.raycastTarget = false; return rt;
        }
        UnityEngine.UI.Text Words_(Transform parent, Vector2 at, Vector2 size, int px, bool bold, Color c, TextAnchor a = TextAnchor.UpperLeft)
        {
            var go = new GameObject("words", typeof(RectTransform)); var rt = (RectTransform)go.transform; rt.SetParent(parent, false); rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f); rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(at.x, -at.y); rt.sizeDelta = size; var t = go.AddComponent<UnityEngine.UI.Text>(); t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); t.fontSize = px; t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            t.color = c; t.alignment = a; t.supportRichText = true; t.raycastTarget = false; t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; return t;
        }
        int drawn; void BuildList()
        {
            var go = new GameObject("Bench list (CRAFT-SLICE-1)"); go.transform.SetParent(root, false); ListCanvas = go.AddComponent<Canvas>(); ListCanvas.renderMode = RenderMode.ScreenSpaceOverlay; ListCanvas.sortingOrder = 500;
            var sc = go.AddComponent<UnityEngine.UI.CanvasScaler>(); sc.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1920f, 1080f); sc.matchWidthOrHeight = 1f;
            const float W = 620f; int rows = drawn = Rows; float RowH = Mathf.Min(176f, 920f / rows), H = 76f + RowH * rows + 44f;
            var pgo = new GameObject("plate", typeof(RectTransform)); panel = (RectTransform)pgo.transform; panel.SetParent(go.transform, false); panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f); panel.sizeDelta = new Vector2(W, H);
            var bg = pgo.AddComponent<UnityEngine.UI.Image>(); bg.color = new Color(0.05f, 0.06f, 0.075f, 0.94f); bg.raycastTarget = false;
            Tile(panel, "top line", Vector2.zero, new Vector2(W, 3f), Amber, out _);
            Words_(panel, new Vector2(24f, 18f), new Vector2(300f, 34f), 24, true, Ink).text = "THE BENCH";
            noteText = Words_(panel, new Vector2(W - 424f, 24f), new Vector2(400f, 26f), 16, false, Dim, TextAnchor.UpperRight);
            for (int i = 0; i < rows; i++)
            {
                var row = Tile(panel, "row", new Vector2(16f, 70f + i * RowH), new Vector2(W - 32f, RowH - 12f), new Color(1f, 1f, 1f, 0.045f), out _);
                rowName[i] = Words_(row, new Vector2(14f, 10f), new Vector2(380f, 30f), 21, true, Ink); rowGives[i] = Words_(row, new Vector2(14f, 40f), new Vector2(400f, 24f), 15, false, Dim);
                rowCost[i] = Words_(row, new Vector2(14f, 72f), new Vector2(200f, 80f), 17, false, Ink); rowHave[i] = Words_(row, new Vector2(200f, 72f), new Vector2(120f, 80f), 17, false, Ink);
                make[i] = Tile(row, "make", new Vector2(W - 32f - 170f, (RowH - 12f) * 0.5f - 26f), new Vector2(154f, 52f), Amber, out makeBg[i]);
                makeWord[i] = Words_(make[i], Vector2.zero, new Vector2(154f, 52f), 18, true, Ink, TextAnchor.MiddleCenter);
            }
            Words_(panel, new Vector2(0f, H - 34f), new Vector2(W, 24f), 15, false, Dim, TextAnchor.UpperCenter).text = "F, Esc or right click closes";
        }
        void ShowList()
        {
            if (ListCanvas && drawn != Rows) { DestroyImmediate(ListCanvas.gameObject); ListCanvas = null; } if (!ListCanvas) BuildList(); if (!ListCanvas.gameObject.activeSelf) ListCanvas.gameObject.SetActive(true);
            noteText.text = S.craftNearBenchM > 0f ? $"uses the pack and what lies within {S.craftNearBenchM:0} m" : "uses the pack";
            Vector2 m = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
            for (int i = 0; i < drawn; i++)
            {
                int wh = WhichOf(i); var k = wh == 0 ? Clothes() : wh == 1 ? Ammo() : wh == 2 ? HeadLight() : Further(wh - 3); if (k == null) continue; rowName[i].text = k.Name; rowGives[i].text = k.Gives; string cost = "", have = "";
                foreach (var c in k.Costs) { cost += c.Word + "\n"; have += $"<color=#{Hex(k.Done ? Dim : c.Met ? Ok : Miss)}>{c.Have} / {c.Want}</color>\n"; }
                rowCost[i].text = cost; rowHave[i].text = have; bool ready = k.Ready;
                makeBg[i].color = ready ? (Over(make[i], m) ? new Color(0.98f, 0.78f, 0.36f) : Amber) : new Color(1f, 1f, 1f, 0.07f);
                makeWord[i].color = ready ? new Color(0.08f, 0.07f, 0.05f) : Dim; makeWord[i].text = k.Done ? "WORN" : k.Blocked.Length > 0 ? "-" : ready ? "MAKE" : "NOT YET";
            }
            MakeAt0 = ScreenOf((RectTransform)makeWord[0].transform.parent) + new Vector2(77f, -26f) * ListCanvas.scaleFactor; MakeAt1 = ScreenOf((RectTransform)makeWord[1].transform.parent) + new Vector2(77f, -26f) * ListCanvas.scaleFactor; if (drawn > 2) MakeAt2 = ScreenOf((RectTransform)makeWord[2].transform.parent) + new Vector2(77f, -26f) * ListCanvas.scaleFactor;
        }
    }
}
