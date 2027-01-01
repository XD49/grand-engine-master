using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // CUT-1 (Lead 12-12): the axe in Survival_Fire2. Tool 5 on the dig rig swings it (hold the left mouse: a swing every ~1.5 s (CUT-1b) on the
    // wood the guide line shows); each strike comes here (Dig2Rig.AxeHit). Standing dead trees round the camp: thin poles near (about 5 kg,
    // 2 swings to fell), a few snags farther, two thick 40 cm trees far out (about 180 swings in all, WoodCut). A felled tree lies as
    // one stem (a WoodFire "trunk" piece, butt at A) plus a thin top pole and the snapped-off dead branches, sticks and twigs. On a lying
    // stem the axe works the NEXT ring from the butt: a pale line shows where, and each swing leaves a wider cut there (Marks); the last
    // swing drops a round (or a 0.7 m length off a thin stem) on the player's side. On a round 20 cm or thicker it splits it into 6
    // logs. Pale chips spit onto the snow with each swing. The crosshair names the thing (tree, pole, trunk, round), no numbers.
    // Grey box: trees are tapered 8-sided cones with a collider, the axe is the pick model. The forest-fire stand (ForestStand) is
    // not in this scene; these trees do not burn standing.
    public sealed partial class WoodAxe : MonoBehaviour
    {
        public WoodCutSettings Cut = new WoodCutSettings();
        [System.NonSerialized] public float RoundMaxM; // WOOD-4: a cut this long or shorter off a thick stem is a round (0: Cut.roundM)
        [Tooltip("Thin poles near the camp (count, from, to m)")] public Vector3 poles = new Vector3(10f, 5f, 16f);
        [Tooltip("Snags, farther (count, from, to m)")] public Vector3 snags = new Vector3(3f, 18f, 26f);
        [Tooltip("Thick 40 cm trees, far out (count, from, to m)")] public Vector3 thick = new Vector3(2f, 32f, 44f);
        [Tooltip("A felled tree takes this long to fall, s")] public float fallS = 1.6f;
        public int seed = 31;
        [Tooltip("CUT-1 gate fix: no tree within this of the fire, m")] public float campClear = 6f;
        [Tooltip("CUT-1 gate fix: no tree within this of the walk from the fire to the store, the board and the start spot, m")] public float laneClear = 4f;
        [Tooltip("CUT-1b director 12-12: the axe's swing time x this (1.5 = each swing 1.5 times slower); change it live")] public float swingTimeMul = 1.5f;
        [Tooltip("CUT-1b: the axe takes the wood nearest the crosshair within this angle (in reach), deg")] public float coneDeg = 6f;
        [Tooltip("CUT-1b: another wood takes the guide line over only when it is this many deg nearer the crosshair")] public float switchDeg = 2f;
        [Tooltip("CUT-1b: reach to a standing tree / a lying piece, m (flat, from the chest)")] public float treeReach = 1.5f, pieceReach = 1.3f; // AXE-MIX-1 (Lead 12-25: a blow counts only where the head lands): was 2.6 / 2.4; the two-handed clips put the head within 10 cm of the wood up to 1.46 m from a 20 cm tree's middle and up to 1.28 m chest-to-bark on a lying log (Loop/Editor/AxeWorldGate, AXE_AT_M)
        [Tooltip("CUT-1c director 12-13: the lengths the cut ring snaps to on a lying stem, m from its nearer end, by where the crosshair is along it (no wheel)")] public float[] cutLengths = { 0.33f, 0.7f, 1.4f, 2.5f };
        [Tooltip("CUT-1c (Lead 12-13): the aim ring's colour: light, off dark bark and off the snow")] public Color aimColor = new Color(1f, 0.88f, 0.45f, 1f);
        [Tooltip("CUT-1c: the aim ring's width, m (a ring on a length a ghost near needs: x1.6), and how far it stands off the bark, m")] public float aimWidthM = 0.045f, aimOffM = 0.015f;
        [Tooltip("CUT-1c: the ring moves to another length only when the crosshair is this much nearer that one, m (no flicker between two marks)")] public float snapHysM = 0.12f;
        [Tooltip("CUT-1b: a building ghost this near (m) guides the cut: the ring starts on a length it needs and shows it (a wide band)")] public float guideReach = 10f;
        // CUT-1b: the building ghosts that guide the cut (they add themselves; see Fire.ICutGuide)
        public static readonly List<ICutGuide> Guides = new List<ICutGuide>();
        public static System.Func<WoodPiece, Vector3, bool> SplitHook; // BUILD-PLAY-1 (Lead 12-18): a game rule may take a strike on a lying piece first (Coder 2's log split); true = taken
        readonly List<NeededPiece> needs = new List<NeededPiece>();
        // by piece id: the length the crosshair snapped the ring to, the length a cut in progress goes at; + m off the butt end (A), - m off the top end (B)
        readonly Dictionary<int, float> picked = new Dictionary<int, float>(), locked = new Dictionary<int, float>();
        bool bandNeeded;

        public sealed class Standing { public int Build; /* the stand's build it belongs to (WoodAxe.Builds) */ public Vector3 At, Face; public float ButtCm, TopCm, H; public int Swings, Need; public Transform Go; public bool Falling; public float FallT; public Vector3 FallDir; public string Name;
            public float Gone; public int Full, Cuts, HarmBy; // TREE-HARM (tree.harm): the share of its health that is gone (world state); its own strokes when they are not the axe's count (the haul's big tree; 0: Need); the axe's strokes in it (the notch); who harmed it last
            public bool Stump, Kept; public Standing Left; // tree.stump: it is a stump; the forest keeps it by its cell; the stump this tree left
            public bool Burnt; // LOOP-C (12-17): a thin burnt tree: it breaks by hand (Loop). Placers set it after adding the tree to Trees
        }
        public readonly List<Standing> Trees = new List<Standing>();
        public readonly Dictionary<int, Stem> Stems = new Dictionary<int, Stem>(); // lying stems by piece id: their taper, butt at A
        public readonly Dictionary<int, int> Progress = new Dictionary<int, int>(); // swings into the next cut / split, by piece id
        public string Label { get; private set; } = "";
        public int SwingsAll, Felled, RoundsOff, Splits, SwingsFell, SwingsCut, SwingsSplit;
        // the gate: strikes go to this tree / piece instead of what the crosshair is on; the last stem a fall or a cut left, the rounds cut
        [System.NonSerialized] public Standing GateTree; [System.NonSerialized] public WoodPiece GateTarget;
        public WoodPiece LastStem { get; private set; }
        public readonly List<WoodPiece> RoundsCut = new List<WoodPiece>(), LogsMade = new List<WoodPiece>();

        // CUT-1b: the wood the guide line is on and the axe goes to (held while the swing is held)
        public Standing OnTree { get; private set; } public WoodPiece OnPiece { get; private set; }
        WoodFireRig rig; OneRig one; WoodFire builtFor; Transform root; Material bark, ringMat, chipMat, aimMat, aimXray; Mesh cube, ringMesh;
        readonly List<(Transform t, Vector3 v, float until)> chips = new List<(Transform, Vector3, float)>();
        System.Random rng;

        void Start()
        {
            rig = GetComponent<WoodFireRig>(); one = FindAnyObjectByType<OneRig>();
            var lit = Shader.Find("Universal Render Pipeline/Lit");
            bark = new Material(lit) { name = "Bark (CUT-1)" }; bark.SetColor("_BaseColor", new Color(0.24f, 0.22f, 0.2f)); bark.SetFloat("_Smoothness", 0.1f);
            ringMat = new Material(lit) { name = "Cut ring (CUT-1)" }; ringMat.SetColor("_BaseColor", new Color(0.08f, 0.07f, 0.06f)); ringMat.SetFloat("_Smoothness", 0f);
            chipMat = new Material(lit) { name = "Chips (CUT-1)" }; chipMat.SetColor("_BaseColor", new Color(0.86f, 0.8f, 0.68f)); chipMat.SetFloat("_Smoothness", 0f);
            foreach (var m in new[] { ringMat, chipMat }) m.SetFloat("_Cull", 0f);
            var cb = GameObject.CreatePrimitive(PrimitiveType.Cube); cube = cb.GetComponent<MeshFilter>().sharedMesh; Destroy(cb);
            // CUT-1c (Lead 12-13): with the wheel gone the ring is the only thing that says where the cut lands: a light band round the
            // stem (unlit, so it reads on dark bark and in shade), and a fainter copy drawn over everything so the axe and the body never
            // hide it; a faint strip along the top of the piece the cut makes
            var col = Shader.Find("Hidden/Internal-Colored");
            Material Flat(string n, Color c, bool over, int queue)
            {
                var m = new Material(col) { name = n, renderQueue = queue }; m.SetColor("_Color", c);
                m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                m.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off); m.SetInt("_ZWrite", 0);
                m.SetInt("_ZTest", (int)(over ? UnityEngine.Rendering.CompareFunction.Always : UnityEngine.Rendering.CompareFunction.LessEqual)); return m;
            }
            aimXray = Flat("Cut aim ring, seen through (CUT-1c)", new Color(aimColor.r, aimColor.g, aimColor.b, 0.45f), true, 3100);
            aimMat = Flat("Cut aim ring (CUT-1c)", aimColor, false, 3101);
            ringMesh = WhiteMesh(BandMesh(360f));
        }
        static Mesh WhiteMesh(Mesh m) { var c = new Color[m.vertexCount]; for (int i = 0; i < c.Length; i++) c[i] = Color.white; m.colors = c; return m; }
        void OnDisable() => DropStumps();
        void OnDestroy() { foreach (var o in new Object[] { aimMat, aimXray, ringMesh }) if (o) Destroy(o); if (bark) Destroy(bark); if (ringMat) Destroy(ringMat); if (chipMat) Destroy(chipMat); if (root) Destroy(root.gameObject); }

        // LOOK-AT-1: what the next strike lands on, told as Hit() has it: the held target, else the crosshair's wood in reach (that one is refused in words)
        public System.Func<bool> InHand; // set by the loop: the tool stays Axe with the axe in the pack, so the tool alone does not say it is in his hand
        void Tell(Standing tr, WoodPiece p)
        {
            if (tr != null) { GE.Survival.Core.WillAct.Say(GE.Survival.Core.WillAct.Key.Axe, this, tr, tr.Go); return; }
            if (p == null) { p = rig.Aimed; if (p == null || p.Held || p == rig.Dragged || SegDist(Chest, p.A, p.B) - p.R > pieceReach) return; }
            GE.Survival.Core.WillAct.Say(GE.Survival.Core.WillAct.Key.Axe, this, p, p.A, p.B, WoodFireRig.VisR(p));
        }
        void Update()
        {
            if (!rig || !rig.Ready || !one || !one.Ready) return;
            if (builtFor != rig.W) Build();
            if (one.Dig) { one.Dig.AxeHit = Hit; one.Dig.AxeTarget = TargetPoint; one.Dig.AxeWoodTooFar = WoodTooFar; one.Dig.AxeTimeMul = swingTimeMul; }
            foreach (var t in Trees) t.Need = WoodCut.FellSwings(Cut, t.ButtCm * 0.01f); // CUT-1b: workMul changes live
            KeepStumps(); DigStumps(); // tree.stump
            for (int i = Trees.Count - 1; i >= 0; i--) if (Trees[i].Falling) FallStep(Trees[i], i);
            Chips(Time.deltaTime);
            bool axe = one.Dig && one.Dig.Tool == Dig2Tool.Axe && !one.Dig.Stowed;
            Label = ""; if (axe) PickTarget(one.Dig.Hold); else { OnTree = null; OnPiece = null; }
            needs.Clear(); if (axe) foreach (var gd in Guides) gd?.Needed(one.Valley.Player.transform.position, guideReach, needs);
            if (axe) Snap();
            Marks(axe);
            if (!axe) return;
            Target(out var tr, out var p);
            if (tr != null && TreeHarm.On) LookHealth.Say(tr, tr.At + Vector3.up * (tr.Stump ? tr.H * GE.Survival.Core.SizeLook.Tall : 1.2f), 1f - tr.Gone, Flat(tr.At - Chest).magnitude);
            if (InHand == null || InHand()) Tell(tr, p);
            if (tr != null && tr.Stump) { Label = "stump"; return; }
            if (tr != null) { Label = tr.ButtCm < Cut.oneSwingDiaM * 100f ? "pole" : "tree"; return; }
            if (p == null) return;
            Label = p.Name;
        }

        // ---------------- the stand ----------------
        public int Builds { get; private set; } // how often the stand was built anew (a start, a restart): the camp reads a new forest from this, not from the list's first tree
        void Build()
        {
            builtFor = rig.W; Builds++; Trees.Clear(); Stems.Clear(); Progress.Clear(); SwingsAll = Felled = RoundsOff = Splits = SwingsFell = SwingsCut = SwingsSplit = 0; RoundsCut.Clear(); LogsMade.Clear(); LastStem = null;
            if (root) Destroy(root.gameObject); root = new GameObject("Axe stand (CUT-1)").transform; root.SetParent(transform, false);
            foreach (var mk in treeMarks.Values) DropMark(mk); foreach (var mk in pieceMarks.Values) DropMark(mk); treeMarks.Clear(); pieceMarks.Clear();
            foreach (var c in chips) if (c.t) Destroy(c.t.gameObject); chips.Clear();
            rng = new System.Random(seed); var g = one.Valley.Ground;
            var keep = new List<Vector3> { rig.CampAt, rig.StoreAt, rig.BoardAt, one.Valley.Player.transform.position };
            void Ring(Vector3 band, float b0, float b1, float t0, float t1, float h0, float h1, string name)
            {
                for (int n = 0, tries = 0; n < (int)band.x && tries < 400; tries++)
                {
                    float ang = (float)rng.NextDouble() * Mathf.PI * 2f, rr = Mathf.Lerp(band.y, band.z, (float)rng.NextDouble());
                    var at = rig.CampAt + new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * rr;
                    if (at.x < g.Origin.x + 6f || at.z < g.Origin.y + 6f || at.x > g.Origin.x + g.Nx * g.Cell - 6f || at.z > g.Origin.y + g.Nz * g.Cell - 6f) continue;
                    bool clear = true; foreach (var k in keep) if (Flat(k - at).magnitude < 3f) { clear = false; break; }
                    // CUT-1 gate fix (Lead 12-13): a sane camp: nothing within campClear of the fire, nothing within laneClear of the walks
                    // from the fire to the store, the board and the start spot (the gate walked and aimed through poles there)
                    if (Flat(at - rig.CampAt).magnitude < campClear) clear = false;
                    for (int li = 1; li < keep.Count && clear; li++) if (LaneDist(Flat(at - rig.CampAt), Flat(keep[li] - rig.CampAt)) < laneClear) clear = false;
                    foreach (var t in Trees) if (Flat(t.At - at).magnitude < 2.5f) { clear = false; break; }
                    if (!clear) continue;
                    at.y = g.SurfaceHeight(at.x, at.z);
                    float k01 = (float)rng.NextDouble();
                    Plant(at, Mathf.Lerp(b0, b1, k01), Mathf.Lerp(t0, t1, k01), Mathf.Lerp(h0, h1, (float)rng.NextDouble()), name); n++;
                }
            }
            Ring(poles, 6f, 8f, 5f, 6f, 2.3f, 2.9f, "pole");
            Ring(snags, 22f, 28f, 18f, 20f, 1.8f, 2.6f, "snag");
            Ring(thick, 38f, 42f, 10f, 10f, 6.5f, 7f, "thick");
            Built?.Invoke();
        }
        // NIGHT-1 (Coder 4): a scene lays its own stand after the rings (set the ring counts to 0 for none)
        [System.NonSerialized] public System.Action Built;
        public Standing PlantAt(Vector3 at, float buttCm, float topCm, float h, string name) { Plant(at, buttCm, topCm, h, name); return Trees[Trees.Count - 1]; }
        // distance from p to the segment 0..b (flat)
        static float LaneDist(Vector3 p, Vector3 b) { float L2 = b.sqrMagnitude; float t = L2 > 1e-4f ? Mathf.Clamp01(Vector3.Dot(p, b) / L2) : 0f; return (p - b * t).magnitude; }
        void Plant(Vector3 at, float buttCm, float topCm, float h, string name)
        {
            var go = new GameObject($"{name} {buttCm:0} cm x {h:0.0} m").transform; go.SetParent(root, false); go.position = at;
            float wk = GE.Survival.Core.SizeLook.Wood, hk = GE.Survival.Core.SizeLook.Tall; // SIZE-C: drawn + collided; ButtCm/TopCm/H stay the sim's (strikes, kg, the felled wood)
            var mesh = new GameObject("stem").AddComponent<MeshFilter>(); mesh.transform.SetParent(go, false); mesh.sharedMesh = Cone(buttCm * 0.005f * wk, topCm * 0.005f * wk, h * hk);
            mesh.gameObject.AddComponent<MeshRenderer>().sharedMaterial = bark; mesh.gameObject.AddComponent<StemMesh>().Take(mesh.sharedMesh);
            var col = go.gameObject.AddComponent<CapsuleCollider>(); col.radius = buttCm * 0.005f * wk * 0.85f; col.height = h * hk; col.center = Vector3.up * h * hk * 0.5f;
            var t = new Standing { At = at, ButtCm = buttCm, TopCm = topCm, H = h, Need = WoodCut.FellSwings(Cut, buttCm * 0.01f), Go = go, Name = name, Build = Builds };
            Trees.Add(t);
        }
        // TREE-CONE-1: every planted tree has a stem mesh of its own (its own sizes), and a mesh is not freed with the object that shows it. The forest makes the trees
        // near him real and takes them away again as he walks on, in eight places of five files: about 350 stem meshes a minute of walk stayed for good (10,668 after
        // half an hour). Now the stem frees its own mesh when it goes, whoever takes the tree away (the same form as the stubs' OwnMesh in DeadForestView).
        // The two fields are private, so a copy made of a stem (Instantiate) does not own the first one's mesh and cannot free it
        sealed class StemMesh : MonoBehaviour { Mesh mine; public void Take(Mesh m) { mine = m; } void OnDestroy() { if (!mine) return; if (Application.isPlaying) Destroy(mine); else DestroyImmediate(mine); } }
        static Mesh Cone(float r0, float r1, float h)
        {
            const int n = 8; var v = new Vector3[n * 2 + 2]; var tri = new List<int>();
            for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2f / n; var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); v[i] = d * r0; v[n + i] = d * r1 + Vector3.up * h; }
            v[2 * n] = Vector3.zero; v[2 * n + 1] = Vector3.up * h;
            for (int i = 0; i < n; i++) { int j = (i + 1) % n; tri.AddRange(new[] { i, n + i, j, j, n + i, n + j, 2 * n + 1, n + j, n + i }); }
            var m = new Mesh { name = "tree cone" }; m.vertices = v; m.triangles = tri.ToArray(); m.RecalculateNormals(); m.RecalculateBounds(); return m;
        }

        // ---------------- CUT-1b: the held target ----------------
        // the gate's tree / piece first, else the held one
        void Target(out Standing tr, out WoodPiece p)
        {
            tr = GateTree != null && !GateTree.Falling ? GateTree : GateTarget != null ? null : OnTree;
            p = tr != null ? null : GateTarget ?? OnPiece;
        }
        // where the axe goes on the target (null: none; the swing then needs the crosshair on wood, as before)
        Vector3? TargetPoint()
        {
            Target(out var tr, out var p);
            if (tr != null && tr.Stump) return tr.At + Vector3.up * (tr.H * SizeLook.Tall * 0.6f);
            if (tr != null) { var f = tr.Swings > 0 ? tr.Face : Flat(one.Valley.Player.transform.position - tr.At).normalized; return tr.At + Vector3.up * notchY + f * RadiusAt(tr, notchY) * GE.Survival.Core.SizeLook.Wood; } // SIZE-C: on the drawn bark
            if (p != null) { float up = p.R * GE.Survival.Core.SizeLook.Wood; if (p.Kind == "round") return p.Mid + Vector3.up * up; var st = StemOf(p); float m = CutM(p, st); return (m > 0f ? p.A + (p.B - p.A).normalized * m : p.Mid) + Vector3.up * up; }
            return null;
        }
        // ---------------- CUT-1b: the chosen cut length ----------------
        // the next cut on a lying stem as a length off one end: + m off the butt (A), - m off the top (B); 0 = nothing to cut. A cut in
        // progress keeps its place; else where the crosshair snapped the ring; else a length a ghost near needs; else today's (a 0.33
        // round off a thick stem, a 0.7 length off a thin one)
        public float CutL(WoodPiece p, in Stem st)
        {
            if (WoodCut.NextCutM(Cut, st) < 0f) return 0f;
            if (locked.TryGetValue(p.Id, out var lk)) return lk;
            if (picked.TryGetValue(p.Id, out var pk) && Fits(st, Mathf.Abs(pk))) return pk;
            foreach (var n in needs) if (Fits(st, n.LenM) && WoodCut.DiaCmAt(st, n.LenM) >= n.MinCm) return n.LenM;
            return WoodCut.NextCutM(Cut, st);
        }
        public static float PosOf(in Stem st, float l) => l >= 0f ? l : st.Len + l;
        // where the next cut goes, m from the butt (A); -1 = nothing to cut
        public float CutM(WoodPiece p, in Stem st, out bool needed)
        {
            needed = false; float l = CutL(p, st); if (l == 0f) return -1f;
            needed = Needed(st, l); return PosOf(st, l);
        }
        public float CutM(WoodPiece p, in Stem st) => CutM(p, st, out _);
        bool Fits(in Stem st, float m) => m > 0.05f && st.Len - m >= Cut.minRestM;
        // a ghost near needs this piece: its length, and its thin end thick enough
        bool Needed(in Stem st, float l)
        {
            float len = Mathf.Abs(l), thin = l >= 0f ? WoodCut.DiaCmAt(st, len) : st.TopCm;
            foreach (var n in needs) if (Mathf.Abs(n.LenM - len) < 0.02f && thin >= n.MinCm) return true; return false;
        }
        // CUT-1c: the ring on the aimed stem snaps to the useful length (cutLengths, and lengths a ghost near needs) nearest the
        // crosshair, measured from the stem's nearer end; it moves to another only when the crosshair is snapHysM nearer that one
        // (the end it counts from changes past the middle by the same margin). Not while a cut is under way. No wheel
        void Snap()
        {
            Target(out var tr, out var p); if (tr != null || p == null || p.Kind == "round" || Prog(p) > 0 || locked.ContainsKey(p.Id)) return;
            var st = StemOf(p); if (WoodCut.NextCutM(Cut, st) < 0f) return;
            var ray = one.Valley.Camera.Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            picked[p.Id] = SnapL(st, AlongM(ray, p.A, p.B), picked.TryGetValue(p.Id, out var cur) ? cur : 0f);
        }
        // the snapped length for a crosshair `s` m along the stem from the butt, `cur` the one shown now (0 = none)
        public float SnapL(in Stem st, float s, float cur)
        {
            var lens = new List<float>(); foreach (var c in cutLengths) if (Fits(st, c)) lens.Add(c);
            foreach (var n in needs) if (Fits(st, n.LenM) && !lens.Exists(x => Mathf.Abs(x - n.LenM) < 0.02f)) lens.Add(n.LenM);
            if (lens.Count == 0) return cur;
            float half = st.Len * 0.5f; bool fromTop = s > half;
            if (cur != 0f && (cur < 0f) != fromTop && Mathf.Abs(s - half) < snapHysM * 0.5f) fromTop = cur < 0f;
            float best = 0f, bd = float.MaxValue;
            foreach (var L in lens) { float l = fromTop ? -L : L, d = Mathf.Abs(PosOf(st, l) - s); if (d < bd) { bd = d; best = l; } }
            if (cur != 0f && (cur < 0f) == fromTop && Fits(st, Mathf.Abs(cur)) && lens.Exists(x => Mathf.Abs(x - Mathf.Abs(cur)) < 0.02f) && bd + snapHysM > Mathf.Abs(PosOf(st, cur) - s)) return cur;
            return best;
        }
        // m from `a` along a-b of the point nearest a ray
        public static float AlongM(Ray ray, Vector3 a, Vector3 b)
        {
            var u = ray.direction; var v = b - a; var w = ray.origin - a;
            float A = Vector3.Dot(u, u), B = Vector3.Dot(u, v), C = Vector3.Dot(v, v), D = Vector3.Dot(u, w), E = Vector3.Dot(v, w), den = A * C - B * B;
            float t = den > 1e-6f ? Mathf.Clamp01((A * E - B * D) / den) : 0f; return t * v.magnitude;
        }

        bool Cuttable(WoodPiece p)
        {
            if (p == null || p.Stone || p.Kind == "plank" || p.Held || p == rig.Dragged || p.AnyHot) return false;
            if (p.Kind == "round") return WoodCut.CanSplit(Cut, p.Cm * 0.01f);
            if (p.Kind == "twig" || p.Kind == "stick") return false; // CUT-2 (director 12-13): a long "log" (a thin felled top, a thin stem's rest) cuts by its length like any stem; a short one is not offered (NextCutM)
            var st = StemOf(p); return CutM(p, st) > 0f && st.Len > Cut.roundM;
        }
        bool TreeOk(Standing t) => t != null && !t.Falling && t.Go && Trees.Contains(t) && Flat(t.At - Chest).magnitude <= treeReach;
        bool PieceOk(WoodPiece p) => Cuttable(p) && rig.W.Pieces.Contains(p) && SegDist(Chest, p.A, p.B) - p.R <= pieceReach;
        static float SegDist(Vector3 q, Vector3 a, Vector3 b) { var ab = b - a; float t = Mathf.Clamp01(Vector3.Dot(q - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude)); return Vector3.Distance(q, a + ab * t); }
        // the angle from the crosshair ray to the nearest point of a segment, less the wood's own half-width as seen, deg
        static float RayAngle(Ray ray, Vector3 a, Vector3 b, float r)
        {
            var u = ray.direction; var v = b - a; var w = ray.origin - a;
            float A = Vector3.Dot(u, u), B = Vector3.Dot(u, v), C = Vector3.Dot(v, v), D = Vector3.Dot(u, w), E = Vector3.Dot(v, w), den = A * C - B * B;
            float t = den > 1e-6f ? Mathf.Clamp01((A * E - B * D) / den) : 0f; var q = a + v * t; var to = q - ray.origin; float dist = to.magnitude;
            if (Vector3.Dot(to, u) <= 0f) return 180f;
            return Mathf.Max(0f, Vector3.Angle(u, to) - Mathf.Atan2(r, Mathf.Max(0.05f, dist)) * Mathf.Rad2Deg);
        }
        float AngleOf(Ray ray, Standing t) => RayAngle(ray, t.At, t.At + Vector3.up * t.H, RadiusAt(t, notchY));
        float AngleOf(Ray ray, WoodPiece p) => RayAngle(ray, p.A, p.B, p.R);
        // pick what the guide line goes on. Held swing: keep it while it stays valid. Free: the wood nearest the crosshair inside
        // coneDeg wins; the one already held keeps it unless another is switchDeg nearer (no flicker between two trees side by side);
        // nothing in the cone: keep the held one while in reach, else the nearest wood in reach (as before)
        void PickTarget(bool holding)
        {
            if (OnTree != null && !TreeOk(OnTree)) OnTree = null;
            if (OnPiece != null && !PieceOk(OnPiece)) OnPiece = null;
            bool have = OnTree != null || OnPiece != null;
            if (holding && have) return;
            var ray = one.Valley.Camera.Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            float best = float.MaxValue; Standing bt = null; WoodPiece bp = null;
            foreach (var t in Trees) { if (!TreeOk(t)) continue; float a = AngleOf(ray, t); if (a < best) { best = a; bt = t; bp = null; } }
            foreach (var p in rig.W.Pieces) { if (!PieceOk(p)) continue; float a = AngleOf(ray, p); if (a < best) { best = a; bp = p; bt = null; } }
            float cur = OnTree != null ? AngleOf(ray, OnTree) : OnPiece != null ? AngleOf(ray, OnPiece) : float.MaxValue;
            if ((bt != null || bp != null) && best <= coneDeg)
            {
                if (!have || cur > coneDeg + switchDeg || best < cur - switchDeg) { OnTree = bt; OnPiece = bp; }
                return;
            }
            if (have) return;
            float bd = treeReach; foreach (var t in Trees) { if (!TreeOk(t)) continue; float d = Flat(t.At - Chest).magnitude; if (d < bd) { bd = d; OnTree = t; } }
            if (OnTree == null) { bd = pieceReach; foreach (var p in rig.W.Pieces) { if (!PieceOk(p)) continue; float d = SegDist(Chest, p.A, p.B) - p.R; if (d < bd) { bd = d; OnPiece = p; } } }
        }

        Standing AimedTree(out Vector3 at)
        {
            at = Vector3.zero; var cam = one.Valley.Camera.Cam; var ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (!Physics.Raycast(ray, out var h, 30f, ~0, QueryTriggerInteraction.Ignore)) return null;
            foreach (var t in Trees) if (!t.Falling && t.Go && h.transform == t.Go) { at = h.point; return Flat(t.At - Chest).magnitude <= treeReach ? t : null; }
            return null;
        }
        // AXE-MIX-1 (Lead 12-25): he has no wood in reach and the crosshair lies straight on wood: a standing tree, or a lying piece
        // the axe could cut. The dig rig then starts no swing at all (no air swing, no "bites only wood", no refusal sound).
        public bool WoodTooFar()
        {
            if (!rig || !rig.Ready) return false;
            Target(out var tr, out var held); if (tr != null || held != null) return false;
            var ray = one.Valley.Camera.Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(ray, out var h, 30f, ~0, QueryTriggerInteraction.Ignore)) foreach (var t in Trees) if (!t.Falling && t.Go && h.transform == t.Go) return !TreeOk(t);
            var p = rig.Aimed; return p != null && rig.AimedDirect && Cuttable(p) && !PieceOk(p);
        }
        /// <summary>A flaming piece within touchM of these feet (the rule that burns him, NightHealth)</summary>
        public bool FlameAt(Vector3 feet, float touchM) => rig && rig.W != null && NightHealth.FlameAtFeet(rig.W.Pieces, feet, touchM, touchM, out _);
        Vector3 Chest => one.Valley.Player.transform.position + Vector3.up * 1.2f;
        // SIZE-C: a standing tree's drawn + collided butt radius, m (the Loop's aim and fist reach should read this, not ButtCm)
        public static float TrunkR(Standing t) => t == null ? 0f : t.ButtCm * 0.005f * GE.Survival.Core.SizeLook.Wood;
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        // ---------------- TREE-HARM (tree.harm, OFF): one health for each tree ----------------
        /// <summary>The strokes of the axe this tree's health is made of</summary>
        public static int StrokesOf(Standing t) => t.Full > 0 ? t.Full : t.Need;
        /// <summary>A hit took this tree to `gone` (TreeHarm.Stroke, Blow or Take gives it). EVERY kind of hit ends here: the axe, the fists, the haul. player: who dealt it (Core.SaveParts.Me; -1: no player). It only counts: who fells it does so by the axe's own fall. True = nothing left</summary>
        public bool Harm(Standing t, float gone, int player)
        {
            bool near = TreeHarm.NearFall(t.Gone, StrokesOf(t)); t.HarmBy = player; Put(t, Mathf.Max(t.Gone, gone));
            if (!near && TreeHarm.NearFall(t.Gone, StrokesOf(t))) Sfx.Play("wood_crack", t.At + Vector3.up * 1.2f, 0.7f, 0.55f); // it creaks: about to fall (stand-in sound)
            if (t.Stump && TreeHarm.Down(t.Gone)) StumpOut(t);
            return TreeHarm.Down(t.Gone);
        }
        /// <summary>Sets the share as it is (a loaded save too). Swings follows it, for all who read it: 0 only on a whole tree, Need only on one that is down</summary>
        public void Put(Standing t, float gone)
        {
            if (gone > 0f && t.Swings == 0 && t.Face.sqrMagnitude < 0.5f && one && one.Valley != null) { var f = Flat(one.Valley.Player.transform.position - t.At); t.Face = f.sqrMagnitude > 1e-4f ? f.normalized : Vector3.forward; }
            t.Gone = Mathf.Clamp01(gone); t.Swings = TreeHarm.Down(t.Gone) ? t.Need : t.Gone <= 0f ? 0 : Mathf.Clamp(Mathf.FloorToInt(t.Gone * t.Need + 1e-3f), Mathf.Min(1, t.Need - 1), Mathf.Max(0, t.Need - 1));
        }

        // ---------------- a strike ----------------
        public bool Hit(Vector3 at)
        {
            if (!rig || !rig.Ready) return false;
            Target(out var tr, out var held); var th = at;
            if (tr == null && held == null) tr = AimedTree(out _);
            if (tr == null && held == null) foreach (var t in Trees) if (!t.Falling && Flat(t.At - at).magnitude <= TrunkR(t) + 0.4f && Flat(t.At - Chest).magnitude <= treeReach && at.y < t.At.y + t.H * GE.Survival.Core.SizeLook.Tall) { tr = t; th = at; break; }
            if (tr != null && tr.Falling) return true;
            if (tr != null)
            {
                GE.Survival.Core.WillAct.Did(GE.Survival.Core.WillAct.Key.Axe, this, tr); // LOOK-AT-1
                if (tr.Swings == 0) { var f = Flat(one.Valley.Player.transform.position - tr.At); tr.Face = f.sqrMagnitude > 1e-4f ? f.normalized : Vector3.forward; }
                SwingsAll++; SwingsFell++; tr.Swings++; Spit(tr.At + Vector3.up * notchY + tr.Face * RadiusAt(tr, notchY), 3);
                if (TreeHarm.On) { tr.Cuts++; Harm(tr, TreeHarm.Stroke(tr.Gone, StrokesOf(tr)), SaveParts.Me); if (tr.Stump) return true; }
                if (tr.Swings >= tr.Need) { tr.Falling = true; tr.FallT = 0f; var away = Flat(tr.At - one.Valley.Player.transform.position); tr.FallDir = away.sqrMagnitude > 1e-3f ? away.normalized : Vector3.forward; rig.Say("timber: it falls away from you"); }
                return true;
            }
            var p = held ?? rig.Aimed; if (p == null || p.Held || p == rig.Dragged) return false;
            if (held == null && SegDist(Chest, p.A, p.B) - p.R > pieceReach) return false; // the crosshair's piece, out of the axe's reach
            GE.Survival.Core.WillAct.Did(GE.Survival.Core.WillAct.Key.Axe, this, p); // LOOK-AT-1
            if (p.Stone || p.Kind == "plank") { rig.Say($"the axe does not cut the {p.Name}"); return true; }
            if (p.AnyHot) { rig.Say("too hot to cut"); return true; }
            SwingsAll++;
            if (p.Kind == "round")
            {
                int need = WoodCut.SplitSwings(Cut, p.Cm * 0.01f); if (need <= 0) { rig.Say("a small round: it burns as it is"); return true; }
                SwingsSplit++; Spit(p.Mid + Vector3.up * p.R, 2); if (Bump(p) < need) return true;
                SplitRound(p); return true;
            }
            if (SplitHook != null && SplitHook(p, at)) return true; // BUILD-PLAY-1: no hook set = as before
            var st = StemOf(p); float l = CutL(p, st), m = PosOf(st, l);
            if (l == 0f || p.Kind == "twig" || p.Kind == "stick") { rig.Say(p.Kind == "twig" || p.Kind == "stick" ? "too thin for the axe: burn it as it is" : "short enough: carry or burn it"); return true; }
            var axis = (p.B - p.A).normalized; SwingsCut++; Spit(p.A + axis * m + Vector3.up * p.R, 2); locked[p.Id] = l;
            if (Bump(p) < WoodCut.CutSwings(Cut, WoodCut.DiaCmAt(st, m) * 0.01f)) return true;
            CutOff(p, st, l); return true;
        }
        int Prog(WoodPiece p) => Progress.TryGetValue(p.Id, out var n) ? n : 0;
        int Bump(WoodPiece p) { int n = Prog(p) + 1; Progress[p.Id] = n; return n; }
        // a piece we did not fell (the store's trunk, a branch): a straight stem of its own thickness, butt at A
        Stem StemOf(WoodPiece p) => Stems.TryGetValue(p.Id, out var st) ? st : new Stem { ButtCm = p.Cm, TopCm = p.Cm, Len = p.Len };

        void FallStep(Standing t, int i)
        {
            if (t.Stump) { StumpOut(t); return; } // run down by the Charger
            t.FallT += Time.deltaTime; float k = Mathf.Clamp01(t.FallT / fallS); k *= k;
            if (t.Go) t.Go.rotation = Quaternion.AngleAxis(88f * k, Vector3.Cross(Vector3.up, t.FallDir));
            if (k < 1f) return;
            if (TreeHarm.On) { t.Gone = 1f; LeaveStump(t); } // down, whatever felled it (the Charger too)
            if (t.Go) Destroy(t.Go.gameObject); Trees.RemoveAt(i); Felled++;
            float wet = rig.startWet, stemLen = WoodCut.StemLenM(Cut, t.ButtCm, t.TopCm, t.H);
            float stemTopCm = Mathf.Lerp(t.ButtCm, t.TopCm, stemLen / t.H);
            var a = t.At + t.FallDir * 0.15f; var b = a + t.FallDir * stemLen;
            float kg = WoodCut.FrustumKg(Cut, t.ButtCm, stemTopCm, stemLen), cm = WoodCut.EqCm(Cut, kg, stemLen);
            // CUT-2 (director 12-13: the thin snag's log could not be cut): a tree no thicker than topPoleDiaM has no stem part (StemLenM 0):
            // no zero-length stem; the whole tree falls as its top pole, which keeps its taper and cuts into lengths
            if (stemLen >= 0.3f)
            {
                var stem = rig.W.MakeOf(t.ButtCm >= Cut.oneSwingDiaM * 100f ? "trunk" : WoodFire.KindOf(cm), cm, stemLen, wet, a, b); rig.W.Pieces.Add(stem); rig.PlaceAt(stem, (a + b) * 0.5f, t.FallDir);
                Stems[stem.Id] = new Stem { ButtCm = t.ButtCm, TopCm = stemTopCm, Len = stemLen }; LastStem = stem;
            }
            else { stemLen = 0f; stemTopCm = t.ButtCm; b = t.At + t.FallDir * 0.05f; }
            if (GateTree == t) GateTree = null;
            float topLen = t.H - stemLen;
            if (topLen > 0.3f)
            {
                float tk = WoodCut.FrustumKg(Cut, stemTopCm, t.TopCm, topLen), tc = WoodCut.EqCm(Cut, tk, topLen); var ta = b + t.FallDir * 0.1f;
                var top = rig.W.MakeOf(WoodFire.KindOf(tc), tc, topLen, wet, ta, ta + t.FallDir * topLen); rig.W.Pieces.Add(top); rig.PlaceAt(top, ta + t.FallDir * topLen * 0.5f, t.FallDir); Stems[top.Id] = new Stem { ButtCm = stemTopCm, TopCm = t.TopCm, Len = topLen }; if (stemLen == 0f) LastStem = top;
            }
            // the dead lower branches snap off along the upper half, either side
            var cr = WoodCut.CrownOf(Cut, t.ButtCm * 0.01f); var side = Vector3.Cross(Vector3.up, t.FallDir);
            void Drop(string kind, int n)
            {
                for (int q = 0; q < n; q++)
                {
                    float along = Mathf.Lerp(0.35f, 0.95f, (float)rng.NextDouble()) * t.H, off = ((float)rng.NextDouble() - 0.5f) * 2.2f;
                    var at = t.At + t.FallDir * along + side * off; at.y = one.Valley.Ground.SurfaceHeight(at.x, at.z);
                    var dir = Quaternion.Euler(0f, (float)rng.NextDouble() * 180f, 0f) * Vector3.forward; float len = 0.5f; foreach (var kd in WoodFire.Kinds) if (kd.kind == kind) len = kd.len;
                    var pc = rig.W.Make(kind, wet, at - dir * len * 0.5f, at + dir * len * 0.5f); rig.W.Pieces.Add(pc); rig.PlaceAt(pc, at, dir);
                }
            }
            Drop("stick", cr.x + cr.y); Drop("twig", cr.z); // WOOD-4: no branches
            Spit(t.At + Vector3.up * 0.3f, 8);
        }

        // the next ring through: a round (or a length) off the end the ring counts from (l + off the butt, - off the top), dropped on
        // the player's side; the rest stays a stem where it lay
        void CutOff(WoodPiece p, Stem st, float l)
        {
            var axis = (p.B - p.A).normalized; float m = PosOf(st, l); var cut = p.A + axis * m; float wet = p.Wet, dc = WoodCut.DiaCmAt(st, m);
            bool top = l < 0f;
            Stem ps = top ? new Stem { ButtCm = dc, TopCm = st.TopCm, Len = st.Len - m } : new Stem { ButtCm = st.ButtCm, TopCm = dc, Len = m };
            Stem rest = top ? new Stem { ButtCm = st.ButtCm, TopCm = dc, Len = m } : new Stem { ButtCm = dc, TopCm = st.TopCm, Len = st.Len - m };
            Vector3 pa = top ? cut : p.A, pb = top ? p.B : cut, ra = top ? p.A : cut, rb = top ? cut : p.B;
            float rk = WoodCut.FrustumKg(Cut, ps.ButtCm, ps.TopCm, ps.Len), rc = WoodCut.EqCm(Cut, rk, ps.Len);
            float restKg = WoodCut.FrustumKg(Cut, rest.ButtCm, rest.TopCm, rest.Len), restCm = WoodCut.EqCm(Cut, restKg, rest.Len);
            bool thick = ps.ButtCm >= Cut.oneSwingDiaM * 100f;
            // CUT-1b: a long cut off a thick stem lies as a trunk (a beam): cut it shorter before it splits
            bool round = thick && ps.Len <= Mathf.Max(Cut.roundM, RoundMaxM) + 0.05f;
            var piece = rig.W.MakeOf(round ? "round" : thick ? "trunk" : WoodFire.KindOf(rc), rc, ps.Len, wet, pa, pb);
            var stem = rig.W.MakeOf(rest.ButtCm >= Cut.oneSwingDiaM * 100f ? "trunk" : WoodFire.KindOf(restCm), restCm, rest.Len, wet, ra, rb);
            rig.W.Pieces.Remove(p); Stems.Remove(p.Id); Progress.Remove(p.Id); locked.Remove(p.Id); picked.Remove(p.Id);
            if (!round) Stems[piece.Id] = ps;
            rig.W.Pieces.Add(stem); rig.PlaceAt(stem, (ra + rb) * 0.5f, axis); Stems[stem.Id] = rest; LastStem = stem; if (GateTarget == p) GateTarget = stem;
            var me = Flat(one.Valley.Player.transform.position - (pa + pb) * 0.5f); var side = Vector3.Cross(Vector3.up, axis); if (Vector3.Dot(side, me) < 0f) side = -side;
            rig.W.Pieces.Add(piece); var at = (pa + pb) * 0.5f + side * (Mathf.Max(p.R, piece.R) + 0.3f);
            // a round stands on its end (its axis up is not a lying piece here): it lies along the stem, beside it
            rig.PlaceAt(piece, at, axis);
            RoundsOff++; if (round) RoundsCut.Add(piece); rig.Say(round ? "a round off" : "a length off");
        }

        // a round falls into logs: each a share of its wood, laid side by side where it was
        void SplitRound(WoodPiece p)
        {
            int n = Cut.logsPerSplit; float wet = p.Wet, kg = p.Kg, len = p.Len, cm = WoodCut.EqCm(Cut, kg / n, len);
            var axis = (p.B - p.A).normalized; var side = Vector3.Cross(Vector3.up, axis); var mid = p.Mid;
            rig.W.Pieces.Remove(p); Progress.Remove(p.Id); RoundsCut.Remove(p); if (GateTarget == p) GateTarget = null;
            for (int i = 0; i < n; i++)
            {
                // the logs fall apart round the block: each its own way out (0.15-0.5 m) and turned, not laid in a row
                var rnd = new System.Random(p.Id * 31 + i * 7 + 1);
                float ang = (i + (float)rnd.NextDouble() * 0.6f) * Mathf.PI * 2f / n, outM = 0.15f + 0.35f * (float)rnd.NextDouble();
                var outDir = Mathf.Cos(ang) * side + Mathf.Sin(ang) * axis; var at = mid + outDir * outM;
                var la = Quaternion.AngleAxis(((float)rnd.NextDouble() - 0.5f) * 80f, Vector3.up) * axis;
                var lg = rig.W.MakeOf("log", cm, len, wet, at - la * len * 0.5f, at + la * len * 0.5f); rig.W.Pieces.Add(lg); rig.PlaceAt(lg, at, la); LogsMade.Add(lg);
            }
            Splits++; Spit(mid + Vector3.up * 0.2f, 5); rig.Say($"it splits into {n} split logs");
        }

        // ---------------- what it looks like ----------------
        // A cut shows on the wood itself, no text needed: before the first swing a thin pale line where the cut goes (the nearest wood
        // in reach, or what the crosshair is on); each swing widens a band of fresh pale wood and deepens a dark kerf in it. On a
        // standing tree it is the felling notch on the side you chop from (knee high), opening round the trunk as it goes; on a
        // lying stem a ring at the next cut; on a round a split line along the top that runs longer and opens. Marks stay put.
        sealed class Mark { public Transform Root, Pale, Kerf, Aim, AimX; public Mesh Band; public float Arc = -1f; public bool Seen; }
        readonly Dictionary<int, Mark> pieceMarks = new Dictionary<int, Mark>();
        readonly Dictionary<Standing, Mark> treeMarks = new Dictionary<Standing, Mark>();
        readonly Dictionary<int, WoodPiece> byId = new Dictionary<int, WoodPiece>();
        [Tooltip("The felling notch, m above the ground")] public float notchY = 0.5f;
        static float RadiusAt(Standing t, float y) => Mathf.Lerp(t.ButtCm, t.TopCm, Mathf.Clamp01(y / t.H)) * 0.005f;

        Mark NewMark(Transform parent)
        {
            var mk = new Mark { Root = new GameObject("cut mark").transform }; mk.Root.SetParent(parent, false);
            Transform Part(string n, Material m) { var go = new GameObject(n); go.transform.SetParent(mk.Root, false); go.AddComponent<MeshFilter>(); go.AddComponent<MeshRenderer>().sharedMaterial = m; return go.transform; }
            mk.Pale = Part("fresh wood", chipMat); mk.Kerf = Part("kerf", ringMat);
            mk.Aim = Part("aim ring", aimMat); mk.AimX = Part("aim ring, seen through", aimXray);
            mk.Aim.GetComponent<MeshFilter>().sharedMesh = mk.AimX.GetComponent<MeshFilter>().sharedMesh = ringMesh;
            foreach (var t in new[] { mk.Aim, mk.AimX }) { t.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; t.gameObject.SetActive(false); }
            return mk;
        }
        void DropMark(Mark mk) { if (mk.Band) Destroy(mk.Band); if (mk.Root) Destroy(mk.Root.gameObject); }
        // a band round local Y (radius 1, height 1), `arc` degrees centred on local +Z
        static Mesh BandMesh(float arc)
        {
            int n = Mathf.Max(4, Mathf.CeilToInt(arc / 10f)); var v = new Vector3[(n + 1) * 2]; var nm = new Vector3[v.Length]; var tri = new List<int>();
            for (int i = 0; i <= n; i++) { float a = (-arc * 0.5f + arc * i / n) * Mathf.Deg2Rad; var d = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); v[2 * i] = d - Vector3.up * 0.5f; v[2 * i + 1] = d + Vector3.up * 0.5f; nm[2 * i] = nm[2 * i + 1] = d; }
            for (int i = 0; i < n; i++) { int a = 2 * i; tri.AddRange(new[] { a, a + 2, a + 1, a + 2, a + 3, a + 1 }); }
            var m = new Mesh { name = "cut band" }; m.vertices = v; m.normals = nm; m.triangles = tri.ToArray(); m.RecalculateBounds(); return m;
        }
        // a band (notch / ring) at `at` round `axis`, facing `face`; k = 0 is the guide line, 0..1 the cut so far
        void BandAt(Mark mk, Vector3 at, Vector3 axis, Vector3 face, float r, float arc, float k, bool guide)
        {
            mk.Seen = true; mk.Root.gameObject.SetActive(true); mk.Root.position = at; AimOff(mk);
            var f = Vector3.ProjectOnPlane(face, axis); if (f.sqrMagnitude < 1e-4f) f = Vector3.ProjectOnPlane(Vector3.forward, axis); if (f.sqrMagnitude < 1e-4f) f = Vector3.right;
            mk.Root.rotation = Quaternion.LookRotation(f.normalized, axis);
            arc = Mathf.Round(arc / 10f) * 10f;
            if (!mk.Band || Mathf.Abs(arc - mk.Arc) > 1f) { if (mk.Band) Destroy(mk.Band); mk.Band = BandMesh(arc); mk.Arc = arc; mk.Pale.GetComponent<MeshFilter>().sharedMesh = mk.Band; mk.Kerf.GetComponent<MeshFilter>().sharedMesh = mk.Band; }
            mk.Pale.localPosition = Vector3.zero; mk.Pale.localRotation = Quaternion.identity; mk.Kerf.localPosition = Vector3.zero; mk.Kerf.localRotation = Quaternion.identity;
            float rp = r + 0.005f, rk = r + 0.009f;
            mk.Pale.localScale = new Vector3(rp, guide ? (bandNeeded ? 0.04f : 0.008f) : Mathf.Lerp(0.025f, 0.11f, k), rp);
            mk.Kerf.gameObject.SetActive(!guide); mk.Kerf.localScale = new Vector3(rk, Mathf.Lerp(0.006f, 0.035f, k), rk);
        }
        static void AimOff(Mark mk) { mk.Aim.gameObject.SetActive(false); mk.AimX.gameObject.SetActive(false); }
        // CUT-1c: the aim ring on a lying stem at the cut (after BandAt: the root stands on the cut, local up = the stem's axis, local
        // forward = up), shown while aiming and between swings; r = the stem's radius at the cut. Band only (director 12-13: the strip
        // along the piece confused him)
        void AimRing(Mark mk, float r, bool needed)
        {
            float ra = r + aimOffM, w = aimWidthM * (needed ? 1.6f : 1f); LastBandR = ra;
            foreach (var t in new[] { mk.Aim, mk.AimX }) { t.gameObject.SetActive(true); t.localPosition = Vector3.zero; t.localRotation = Quaternion.identity; t.localScale = new Vector3(ra, w, ra); }
        }
        // gates: the last band drawn (its radius, m) and the stem's real radius at that cut, m
        [System.NonSerialized] public float LastBandR, LastRealR;
        // gates: the lengths the ring can snap to on this stem (only those that leave a rest of at least minRestM)
        public List<float> Offered(in Stem st) { var l = new List<float>(); foreach (var c in cutLengths) if (Fits(st, c)) l.Add(c); return l; }
        // a split line along the top of a round
        void LineOn(Mark mk, WoodPiece p, float k, bool guide)
        {
            mk.Seen = true; mk.Root.gameObject.SetActive(true); AimOff(mk); var axis = (p.B - p.A).normalized;
            mk.Root.position = p.Mid + Vector3.up * (p.R + 0.004f); mk.Root.rotation = Quaternion.LookRotation(axis, Vector3.up);
            var mf = mk.Pale.GetComponent<MeshFilter>(); if (mf.sharedMesh != cube) { mf.sharedMesh = cube; mk.Kerf.GetComponent<MeshFilter>().sharedMesh = cube; }
            float len = p.Len * (guide ? 0.9f : Mathf.Lerp(0.6f, 1.02f, k));
            mk.Pale.localPosition = Vector3.zero; mk.Pale.localScale = new Vector3(guide ? 0.01f : Mathf.Lerp(0.025f, 0.07f, k), 0.006f, len);
            mk.Kerf.gameObject.SetActive(!guide); mk.Kerf.localPosition = Vector3.up * 0.003f; mk.Kerf.localScale = new Vector3(Mathf.Lerp(0.006f, 0.03f, k), 0.006f, len);
        }

        void Marks(bool axe)
        {
            // what the guide line goes on: what the crosshair is on, else the nearest wood in reach (axe out only)
            Standing ft = null; WoodPiece fp = null; bandNeeded = false;
            if (axe)
            {
                Target(out ft, out fp); // CUT-1b: the guide line is where the axe goes
            }
            foreach (var mk in treeMarks.Values) mk.Seen = false; foreach (var mk in pieceMarks.Values) mk.Seen = false;
            foreach (var t in Trees)
            {
                if (!t.Go || (t.Swings == 0 && t != ft)) continue;
                if (TreeHarm.On && t.Cuts == 0 && t != ft && !t.Falling) continue; // the fists leave no notch
                float notchY = t.Stump ? t.H * SizeLook.Tall * 0.6f : this.notchY;
                if (!treeMarks.TryGetValue(t, out var mk)) treeMarks[t] = mk = NewMark(t.Go);
                if (t.Falling) { mk.Seen = true; continue; }
                var face = t.Swings > 0 ? t.Face : Flat(one.Valley.Player.transform.position - t.At); float k = Mathf.Clamp01((float)t.Swings / Mathf.Max(1, t.Need));
                BandAt(mk, t.At + Vector3.up * notchY, Vector3.up, face, RadiusAt(t, notchY), Mathf.Lerp(130f, 300f, k), k, t.Swings == 0);
            }
            byId.Clear(); foreach (var p in rig.W.Pieces) byId[p.Id] = p;
            void Piece(WoodPiece p)
            {
                if (p == null || p.Held || p == rig.Dragged || p.AnyHot) return; int prog = Prog(p);
                Mark Get() { if (!pieceMarks.TryGetValue(p.Id, out var m)) pieceMarks[p.Id] = m = NewMark(root); return m; }
                if (p.Kind == "round")
                {
                    if (!WoodCut.CanSplit(Cut, p.Cm * 0.01f)) return;
                    LineOn(Get(), p, prog / (float)Mathf.Max(1, WoodCut.SplitSwings(Cut, p.Cm * 0.01f)), prog == 0); return;
                }
                if (p.Kind == "twig" || p.Kind == "stick") return;
                var st = StemOf(p); float m = CutM(p, st, out bandNeeded); if (m <= 0f || st.Len <= Cut.roundM) { bandNeeded = false; return; }
                var axis = (p.B - p.A).normalized; float d = WoodCut.DiaCmAt(st, m) * 0.01f;
                var mk = Get(); bool need = bandNeeded; float rr = p.R; // the drawn radius (the lying stem is drawn as an even cylinder; Lead 12-13: the band hugs what he sees)
                BandAt(mk, p.A + axis * m, axis, Vector3.up, rr, 360f, prog / (float)Mathf.Max(1, WoodCut.CutSwings(Cut, d)), prog == 0);
                LastRealR = d * 0.5f; AimRing(mk, rr, need);
                bandNeeded = false;
            }
            foreach (var kv in Progress) if (kv.Value > 0 && byId.TryGetValue(kv.Key, out var pp) && pp != fp) Piece(pp);
            Piece(fp);
            // tidy: marks of wood gone (cut through, split, felled) go; marks not shown this frame hide
            foreach (var t in new List<Standing>(treeMarks.Keys)) { var mk = treeMarks[t]; if (!Trees.Contains(t) || !mk.Root) { DropMark(mk); treeMarks.Remove(t); } else if (!mk.Seen) mk.Root.gameObject.SetActive(false); }
            foreach (var id in new List<int>(pieceMarks.Keys)) { var mk = pieceMarks[id]; if (!byId.ContainsKey(id) || !mk.Root) { DropMark(mk); pieceMarks.Remove(id); } else if (!mk.Seen) mk.Root.gameObject.SetActive(false); }
        }
        void Spit(Vector3 at, int n)
        {
            for (int i = 0; i < n; i++)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(go.GetComponent<Collider>()); go.name = "chip";
                go.GetComponent<Renderer>().sharedMaterial = chipMat; go.transform.SetParent(root, false); go.transform.position = at;
                go.transform.localScale = new Vector3(0.035f, 0.008f, 0.025f); go.transform.rotation = Random.rotation;
                var v = new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(1f, 2.5f), Random.Range(-1.5f, 1.5f));
                chips.Add((go.transform, v, Time.time + 8f));
                if (chips.Count > 120) { if (chips[0].t) Destroy(chips[0].t.gameObject); chips.RemoveAt(0); }
            }
        }
        void Chips(float dt)
        {
            var g = one.Valley.Ground;
            for (int i = chips.Count - 1; i >= 0; i--)
            {
                var (t, v, until) = chips[i]; if (!t) { chips.RemoveAt(i); continue; }
                if (Time.time > until) { Destroy(t.gameObject); chips.RemoveAt(i); continue; }
                var p = t.position; float gy = g.SurfaceHeight(p.x, p.z);
                if (p.y > gy + 0.005f) { v += Vector3.down * 9.8f * dt; p += v * dt; if (p.y < gy) { p.y = gy + 0.004f; v = Vector3.zero; } t.position = p; chips[i] = (t, v, until); }
            }
        }
        // CUT-1c: the H help (all keys) gets the axe's line through the rig's extra-help registry (merge 12-13: one call each,
        // so the look keys' line and this one both show)
        public const string AxeHelp = "5 axe: hold the left mouse to chop what the pale line is on     on a lying trunk the ring snaps to 0.33 / 0.7 / 1.4 / 2.5 m from the nearer end: aim along it to choose";
        bool axeHelpOn;
        void LateUpdate()
        {
            if (!rig || axeHelpOn) return;
            axeHelpOn = true; rig.SetExtraHelp("axe", ToolBar.I ? AxeHelp.Replace("5 axe", "1 axe") : AxeHelp); if (ToolBar.I) rig.SetExtraHelp("tools", "1-7 the tool bar (axe shovel pick level matches kindling sticks)     V head light");
        }
        void OnGUI()
        {
            if (string.IsNullOrEmpty(Label) || GE.Survival.Core.OldHud.Off) return;
            var st = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperCenter, fontSize = 15 }; st.normal.textColor = new Color(0.92f, 0.92f, 0.9f, 0.85f);
            GUI.Label(new Rect(Screen.width * 0.5f - 100f, Screen.height * 0.5f + 44f, 200f, 24f), Label, st); // under the rig's aim text (+7..+37 px)
        }
    }
}
