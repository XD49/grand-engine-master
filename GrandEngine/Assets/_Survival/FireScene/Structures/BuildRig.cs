using System.Collections.Generic;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene.Build
{
    // LEAN-TO 1 (the director 12-13). L with empty hands: the lean-to's ghost on the ground ahead, its opening toward the body; F puts it
    // there (L again: away). Holding a piece, aim at an open slot: F puts it in (trimmed, the off-cut drops) or the slot flashes red
    // (too short, too thin, hot, or not its turn). Open slots show the length they want as a shape; the one the crosshair is on glows.
    // No text anywhere. Pieces in it are held by rule; a burnt one leaves its slot, and what it held up comes down (the collapse rule).
    // Runs before the hands (WoodFireRig) so its F is the build's when it is used for the build.
    [DefaultExecutionOrder(-50)]
    public sealed class BuildRig : MonoBehaviour
    {
        [Tooltip("The ghost goes this far ahead at most, m")] public float placeReachM = 5f;
        [Tooltip("... and this far at least, m")] public float placeMinM = 2.2f;
        [Tooltip("F reaches a slot this far from the body, m")] public float slotReachM = 2.8f;
        [Tooltip("F takes the slot whose line passes within this angle of the crosshair, deg")] public float slotConeDeg = 14f;
        [Tooltip("Open slots are drawn at least this thick, m (the cover's 2 cm lines are hard to see and aim at)")] public float minRodM = 0.03f;
        [Tooltip("A refused slot flashes red this long, s")] public float refuseFlashS = 0.5f;

        public IBuildHands Hands;
        public readonly List<LeanTo> Built = new List<LeanTo>();
        public LeanTo Preview { get; private set; }
        public (LeanTo lt, Slot s) Target { get; private set; }
        public LeanTo.Why LastWhy { get; private set; } = LeanTo.Why.Fits;
        public int Fills, Refusals, Collapsed, BurntOut;
        public static readonly List<BuildRig> All = new List<BuildRig>();
        OneRig one; int world = -1; bool keysOn;
        Transform root; Mesh cyl; Material ghostMat; MaterialPropertyBlock mpb;
        readonly List<Renderer> pool = new List<Renderer>(); int used;
        static readonly int TintId = Shader.PropertyToID("_Tint");

        // Fire2 (any scene with the wood fire): the build comes with it, no scene edit
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Attach()
        {
            var r = Object.FindAnyObjectByType<WoodFireRig>(); if (!r || r.GetComponent<BuildRig>()) return;
            r.gameObject.AddComponent<BuildRig>();
        }
        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);
        void Start()
        {
            if (!GE.Survival.Core.FKey.CrossHas.Contains(OnCross)) GE.Survival.Core.FKey.CrossHas.Add(OnCross);
            one = Object.FindAnyObjectByType<OneRig>();
            root = new GameObject("Build ghosts").transform; root.SetParent(transform, false);
            var c = GameObject.CreatePrimitive(PrimitiveType.Cylinder); cyl = Instantiate(c.GetComponent<MeshFilter>().sharedMesh); Destroy(c);
            var col = new Color[cyl.vertexCount]; for (int k = 0; k < col.Length; k++) col[k] = Color.white; cyl.colors = col;
            var sh = Shader.Find("GE/Survival/Ghost"); ghostMat = new Material(sh ? sh : Shader.Find("Universal Render Pipeline/Unlit")); mpb = new MaterialPropertyBlock();
        }
        // CORE-F-1c: a frame he is placing, or the slot under the crosshair that the piece in his hand fits: F is the frame's, not the core's
        bool OnCross(Ray ray, float pad)
        {
            if (!Ok || !keysOn) return false; if (Preview != null) return true;
            var s = Target.s; if (s == null || !s.Open || !Hands.Offered(out var w) || Target.lt.Check(s, w) != LeanTo.Why.Fits) return false;
            return GE.Survival.Core.FKey.Passes(ray, Closest(ray, s.A, s.B), 0.1f + pad);
        }
        void OnDestroy() { GE.Survival.Core.FKey.CrossHas.Remove(OnCross); if (ghostMat) Destroy(ghostMat); if (cyl) Destroy(cyl); }
        bool Ok => one && one.Ready && Hands != null && Hands.Ready;

        void Update()
        {
            if (Hands == null) { var r = GetComponent<WoodFireRig>(); if (r && one) Hands = new WoodFireHands(r, one.Valley.Player.transform); }
            if (!Ok) return;
            if (Hands.World != world) { world = Hands.World; Built.Clear(); Preview = null; }
            WatchBurnt(); SnowOnFrames(); Walls();
            var kb = Keyboard.current;
            bool on = keysOn = (GetComponent<WoodFireRig>()?.InputOn ?? true);
            if (Preview != null) MovePreview();
            if (on && kb != null)
            {
                if (kb.lKey.wasPressedThisFrame) { if (Preview != null) Preview = null; else if (Hands.HandsEmpty) { Preview = new LeanTo(Vector3.zero, 0f, Ground); MovePreview(); } }
                Target = Preview == null ? FindTarget() : default;
                if (Preview == null && Target.s != null && !GE.Survival.Core.FKey.CoreOwns && Hands.Offered(out var off)) GE.Survival.Core.WillAct.Say(GE.Survival.Core.WillAct.Key.F, this, Target.s, Target.s.A, Target.s.B, off.Cm * 0.005f); // LOOK-AT-1
                if (kb.fKey.wasPressedThisFrame && !GE.Survival.Core.FKey.CoreOwns) // CORE-F-1c: the crosshair on the core: F is the core's
                {
                    if (Preview != null) { PlacePreview(); Hands.SkipKeysThisFrame(); }
                    else if (Target.s != null && Hands.Offered(out _)) { GE.Survival.Core.WillAct.Did(GE.Survival.Core.WillAct.Key.F, this, Target.s); TryFill(Target.lt, Target.s); Hands.SkipKeysThisFrame(); }
                }
            }
            else Target = default;
            Show();
        }
        // ---- the snow on the frame (the director 12-13) ----
        // Thrown snow is snow on the one grid (the Dig2 shovel piles it where the crosshair is; nothing in the shovel changed): a
        // sudden rise of the snow on the ground behind the frame, under its sloped back, is a load thrown at the frame, and the
        // frame takes it (out of the grid, into the panel columns over where it landed). Slow rises (snowfall, drift) stay on the
        // ground. Then heat melts panel snow, and a burning piece under a column drops that column's snow on the ground.
        [Tooltip("A rise of the snow under the frame's back faster than this in one frame is a load thrown at it, m")] public float catchRiseM = 0.02f;
        [Tooltip("The share of snow thrown at the frame that sticks to the lattice; the rest falls through and stays on the ground behind")] public float stickShare = 1f;
        public int LoadsCaught; public float CaughtRawM3, CaughtM3, MeltedM3, DroppedM3;
        readonly Dictionary<int, float> lastDepth = new Dictionary<int, float>();
        readonly float[] colGot = new float[LeanTo.SnowCols];
        void SnowOnFrames()
        {
            var field = one && one.Snow ? one.Snow.Field : null; if (field == null) return;
            var g = field.Data; float a = g.Cell * g.Cell, dt = Time.deltaTime;
            foreach (var lt in Built)
            {
                if (!lt.WallOn) { if (lt.SnowM3 > 0f) for (int c = 0; c < LeanTo.SnowCols; c++) Spill(lt, c); continue; }
                // the catch: grid points under the sloped back, from the wall line to past the poles' feet
                System.Array.Clear(colGot, 0, colGot.Length); bool got = false;
                float z0 = LeanTo.WallBackM - 0.3f, z1 = lt.FootBack + 0.7f, hw = LeanTo.WallLen * 0.5f;
                var lo = lt.Origin + lt.Back * ((z0 + z1) * 0.5f); float reach = Mathf.Sqrt(hw * hw + (z1 - z0) * (z1 - z0) * 0.25f);
                g.Nearest(lo.x - reach, lo.z - reach, out int i0, out int j0); g.Nearest(lo.x + reach, lo.z + reach, out int i1, out int j1);
                for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
                {
                    var p = new Vector3(g.Origin.x + i * g.Cell, 0f, g.Origin.y + j * g.Cell) - lt.Origin; float x = Vector3.Dot(p, lt.Across), z = Vector3.Dot(p, lt.Back);
                    if (Mathf.Abs(x) > hw || z < z0 || z > z1) continue;
                    int n = g.Index(i, j); float d = g.SnowAt(i, j);
                    if (lastDepth.TryGetValue(n, out float was) && d - was > catchRiseM)
                    {
                        float up = (d - was) * stickShare; CaughtRawM3 += (d - was) * a; g.AddSnow(i, j, -up); d -= up; got = true;
                        int c = Mathf.Clamp(Mathf.FloorToInt((x + hw) / (LeanTo.WallLen / LeanTo.SnowCols)), 0, LeanTo.SnowCols - 1); colGot[c] += up * a;
                    }
                    lastDepth[n] = d;
                }
                if (got)
                {
                    LoadsCaught++;
                    for (int c = 0; c < LeanTo.SnowCols; c++) if (colGot[c] > 0f)
                    {
                        float left = lt.AddSnow(c, colGot[c]); CaughtM3 += colGot[c] - left;
                        if (left > 1e-6f) { var at = lt.PanelCentre(c, 0) + lt.Back * 0.5f; field.Pile(at.x, at.z, 0.4f, left); } // no room: it slides off behind
                    }
                }
                // heat and flames
                for (int c = 0; c < LeanTo.SnowCols; c++)
                {
                    if (lt.ColFill(c) <= 0f) continue;
                    if (BurningUnder(lt, c)) { Spill(lt, c); continue; }
                    for (int r = 0; r < LeanTo.SnowRows; r++) MeltedM3 += lt.MeltBy(c, r, Hands.MeltKwM2(lt.PanelCentre(c, r)), dt);
                }
            }
        }
        // a pole or cross piece over column c burning
        bool BurningUnder(LeanTo lt, int c)
        {
            float x = LeanTo.ColX(c), w = LeanTo.WallLen / LeanTo.SnowCols;
            foreach (var s in lt.Slots)
            {
                if (s.Open || (s.Role != SlotRole.Pole && s.Role != SlotRole.Cover)) continue;
                float xa = Vector3.Dot(s.A - lt.Origin, lt.Across), xb = Vector3.Dot(s.B - lt.Origin, lt.Across);
                if (Mathf.Max(xa, xb) < x - w * 0.5f - 0.05f || Mathf.Min(xa, xb) > x + w * 0.5f + 0.05f) continue;
                if (Hands.Burning(s.Piece)) return true;
            }
            return false;
        }
        // a column's snow onto the ground under it (the frame let it go)
        void Spill(LeanTo lt, int c)
        {
            float v = lt.DropColumn(c); if (v <= 0f) return; DroppedM3 += v; var at = lt.PanelCentre(c, 0);
            one.Snow.Field.Pile(at.x, at.z, 0.45f, v);
            // the drop is not a load thrown at the frame
            var g = one.Snow.Field.Data; g.Nearest(at.x - 1f, at.z - 1f, out int i0, out int j0); g.Nearest(at.x + 1f, at.z + 1f, out int i1, out int j1);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) lastDepth[g.Index(i, j)] = g.SnowAt(i, j);
        }

        // LEAN-TO 1: the wall as the wind sees it. The felt cold: one trigger box per panel on the wall line (0.65 m behind the
        // opening), counted at the panel's share (SnowRig.ExtraShare: bare lattice LatticeShare, full snow 1). The drifting snow: a
        // column of the wall line whose mean fill is past DriftFromFill is a wall (SnowField.SetWall, top 1.2 m x the fill); below
        // it the snow blows through. Taken away when the frame falls or burns (the snow comes off first)
        public int WallsSet, WallsRemoved, WallsLeft;
        sealed class WindWall { public readonly BoxCollider[] Box = new BoxCollider[LeanTo.SnowCols * LeanTo.SnowRows]; public readonly int[] Drift = { -1, -1, -1, -1, -1 }; public readonly float[] Top = new float[LeanTo.SnowCols]; }
        readonly Dictionary<LeanTo, WindWall> winds = new Dictionary<LeanTo, WindWall>();
        void Walls()
        {
            var snow = one ? one.Snow : null; var field = snow ? snow.Field : null; if (field == null) return;
            WallsLeft = 0;
            foreach (var lt in Built)
            {
                if (!winds.TryGetValue(lt, out var ww)) winds[lt] = ww = new WindWall();
                var cw = lt.WallCentre; float colW = LeanTo.WallLen / LeanTo.SnowCols, rowH = LeanTo.WallTop / LeanTo.SnowRows;
                for (int c = 0; c < LeanTo.SnowCols; c++)
                {
                    var at = cw + lt.Across * LeanTo.ColX(c); at.y = Ground(at.x, at.z);
                    for (int r = 0; r < LeanTo.SnowRows; r++)
                    {
                        int k = r * LeanTo.SnowCols + c; float share = lt.PanelBlock(c, r); var box = ww.Box[k];
                        if (share <= 0f) { if (box) { snow.ExtraWalls.Remove(box); snow.ExtraShare.Remove(box); Destroy(box.gameObject); ww.Box[k] = null; } continue; }
                        if (!box)
                        {
                            var go = new GameObject("lean-to wind panel"); go.transform.SetParent(root, false);
                            box = go.AddComponent<BoxCollider>(); box.isTrigger = true; ww.Box[k] = box; snow.ExtraWalls.Add(box);
                            // on the sloped back where the snow lies (not a 1.2 m box on the wall line: the body's high ray at
                            // 1.3 m went over that one, so a full wall read 0.59 while its fallen bank read 0.96)
                            var up = lt.SlopeUp; var nb = Vector3.Cross(lt.Across, up).normalized; if (Vector3.Dot(nb, lt.Back) < 0f) nb = -nb;
                            float plen = (LeanTo.PoleLen - LeanTo.PoleOverM) / LeanTo.SnowRows;
                            box.transform.SetPositionAndRotation(lt.PanelCentre(c, r) + nb * (LeanTo.PoleR + LeanTo.WallThick * 0.5f), Quaternion.LookRotation(nb, up));
                            box.size = new Vector3(colW, plen, LeanTo.WallThick);
                        }
                        snow.ExtraShare[box] = share;
                    }
                    float fill = lt.ColFill(c), top = fill >= LeanTo.DriftFromFill ? LeanTo.WallTop * fill : 0f;
                    if (Mathf.Abs(top - ww.Top[c]) < 0.05f && (top > 0f) == (ww.Drift[c] >= 0)) continue;
                    if (ww.Drift[c] >= 0) { field.RemoveWall(ww.Drift[c]); ww.Drift[c] = -1; WallsRemoved++; }
                    ww.Top[c] = top; if (top > 0f) { ww.Drift[c] = field.SetWall(at, lt.YawDeg, colW, LeanTo.WallThick, at.y + top); WallsSet++; }
                }
                if (!lt.WallOn) foreach (var d in ww.Drift) if (d >= 0) WallsLeft++;
            }
        }
        // the gate: the drift columns standing and the felt panels now
        public int DriftColumns(LeanTo lt) { int n = 0; if (winds.TryGetValue(lt, out var ww)) foreach (var d in ww.Drift) if (d >= 0) n++; return n; }
        public int FeltPanels(LeanTo lt) { int n = 0; if (winds.TryGetValue(lt, out var ww)) foreach (var b in ww.Box) if (b) n++; return n; }
        void LateUpdate() { if (Hands is WoodFireHands h) h.EndFrame(); }

        float Ground(float x, float z) => one.Valley.Ground.SurfaceHeight(x, z);
        Ray Aim() { var c = one.Valley.Camera; var r = c.AimRay; return r.direction.sqrMagnitude > 0.5f ? r : new Ray(c.Cam.transform.position, c.Cam.transform.forward); }
        Vector3 Body => one.Valley.Player.transform.position;

        // ---- placing ----
        void MovePreview()
        {
            var r = Aim(); var at = r.origin + r.direction * 14f;
            for (float t = 0.3f; t < 14f; t += 0.05f) { var q = r.origin + r.direction * t; if (Ground(q.x, q.z) >= q.y) { at = q; break; } }
            var me = Body; var d = at - me; d.y = 0f; float m = Mathf.Clamp(d.magnitude, placeMinM, placeReachM);
            var fwd = d.sqrMagnitude > 1e-4f ? d.normalized : Flat(one.Valley.Player.transform.forward);
            PlaceGhost(me + fwd * m, Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg);
        }
        // the gate and the keys: the preview here, its back facing yawDeg
        public void PlaceGhost(Vector3 at, float yawDeg) { at.y = Ground(at.x, at.z); if (Preview == null) Preview = new LeanTo(at, yawDeg, Ground); else Preview.Layout(at, yawDeg, Ground); }
        public LeanTo PlacePreview() { var lt = Preview; if (lt == null) return null; Built.Add(lt); Preview = null; return lt; }

        // ---- filling ----
        (LeanTo, Slot) FindTarget()
        {
            // the Lead 12-13: forgiving, the nearest slot the held piece fits glows first (a fitting slot counts at half its angle,
            // one allowed but not fitting at 0.8)
            if (!Hands.Offered(out var w)) return default;
            var r = Aim(); var me = Body; LeanTo bl = null; Slot bs = null; float best = slotConeDeg;
            foreach (var lt in Built) foreach (var s in lt.Slots)
            {
                if (!s.Open) continue;
                var c = Closest(r, s.A, s.B); if (Flat(c - me).magnitude > slotReachM) continue;
                float deg = Vector3.Angle(r.direction, c - r.origin);
                deg *= lt.Check(s, w) == LeanTo.Why.Fits ? 0.5f : lt.Allowed(s) ? 0.8f : 1f;
                if (deg < best) { best = deg; bl = lt; bs = s; }
            }
            return (bl, bs);
        }
        // F on a slot: in (trimmed), or refused (the slot flashes red; the piece stays in the hands, still firewood)
        public bool TryFill(LeanTo lt, Slot s)
        {
            if (!Hands.Offered(out var w)) return false;
            LastWhy = lt.Check(s, w);
            if (LastWhy != LeanTo.Why.Fits) { s.RefusedAt = Time.time; Refusals++; return false; }
            s.Piece = Hands.Fill(s.A, s.B, s.LenM); Fills++; return true;
        }

        // ---- burnt out, the collapse ----
        void WatchBurnt()
        {
            foreach (var lt in Built)
            {
                bool lost = false;
                // burnt through: it leaves its slot and what is left of it is laid down (still burning); burnt away: the slot just opens
                foreach (var s in lt.Slots) if (!s.Open && !Hands.Alive(s.Piece)) { int id = s.Piece; s.Piece = -1; Loose(lt, s, id); BurntOut++; lost = true; }
                if (lost) Collapse(lt);
            }
        }
        public void Collapse(LeanTo lt)
        {
            // all that comes down is found first, then laid top first (the cover, the poles, the ridge): nothing is laid on a
            // piece that is still to come down (it would drop when that one goes)
            var down = new List<(Slot s, int id)>();
            for (int k = 0; k < 4; k++)
            {
                var o = lt.Unsupported(); if (o.Count == 0) break;
                foreach (var s in o) { down.Add((s, s.Piece)); s.Piece = -1; }
            }
            foreach (var role in new[] { SlotRole.Cover, SlotRole.Pole, SlotRole.Ridge, SlotRole.Post })
                foreach (var (s, id) in down) if (s.Role == role) { Loose(lt, s, id); Collapsed++; }
        }
        // a structure's piece taken out by other means (the gate's burn, a tool): its slot empties, the rest follows the rule
        public void Remove(LeanTo lt, Slot s) { if (s.Open) return; int id = s.Piece; s.Piece = -1; Loose(lt, s, id); Collapse(lt); }
        // LEAN-TO 1 collapse (the Lead: "at rest, no launch"): a piece that loses its hold is laid on the ground where it would
        // fall, not left in the air: posts along the depth falling forward, poles along the depth falling back (where they
        // leaned, clear of the rest); the ridge and the cover across, in front of the posts, one behind another (what lands on
        // another rests on it)
        int dropped;
        void Loose(LeanTo lt, Slot s, int id)
        {
            var mid = (s.A + s.B) * 0.5f; float x = Vector3.Dot(mid - lt.Origin, lt.Across);
            Vector3 at, dir;
            if (s.Role == SlotRole.Post) { dir = -lt.Back; at = lt.Origin + lt.Across * x - lt.Back * (s.LenM * 0.5f + 0.15f); }
            else if (s.Role == SlotRole.Pole) { dir = lt.Back; at = lt.Origin + lt.Across * x + lt.Back * (0.12f + s.LenM * 0.5f); }
            else { dir = lt.Across; at = lt.Origin + lt.Across * x - lt.Back * (0.45f + 0.12f * (dropped++ % 6)); }
            Hands.Loosen(id, at, dir);
        }

        // the cut guide (Coder 3's ICutGuide on survival/cut-1 wraps this once it merges): open slots near a point
        public void Needed(Vector3 near, float radiusM, List<(float lenM, float minCm)> into) { foreach (var lt in Built) lt.Needed(near, radiusM, into); }

        // ---- the ghost: open slots as see-through rods of the length and thickness they want ----
        static readonly Color Idle = new Color(0.75f, 0.85f, 1f, 0.22f), Later = new Color(0.75f, 0.85f, 1f, 0.07f), Glow = new Color(1f, 0.95f, 0.7f, 0.55f), Red = new Color(1f, 0.15f, 0.1f, 0.6f);
        void Show()
        {
            used = 0;
            if (Preview != null) foreach (var s in Preview.Slots) Rod(s, Preview.Allowed(s) ? Idle : Later);
            foreach (var lt in Built) foreach (var s in lt.Slots)
            {
                if (!s.Open) continue;
                var c = Time.time - s.RefusedAt < refuseFlashS ? Red : Target.s == s ? Glow : lt.Allowed(s) ? Idle : Later;
                Rod(s, c);
            }
            for (int k = used; k < pool.Count; k++) if (pool[k].enabled) pool[k].enabled = false;
            Wind(); SnowDraw();
        }
        // the snow on the frame drawn as a shovelled bank: one mesh per lean-to, from the ground at the poles' feet up the back as
        // far as the snow reaches (per column, eased between columns, a little uneven), thick at the foot, thin and rounded at the
        // top, its toe on the ground behind; its cross-section holds the snow's volume. The ground's own material and snow colour
        public int SnowBanks { get; private set; }
        sealed class Bank { public GameObject Go; public Mesh Mesh; public float[] Was = new float[LeanTo.SnowCols * LeanTo.SnowRows]; }
        readonly Dictionary<LeanTo, Bank> banks = new Dictionary<LeanTo, Bank>();
        const int BankSteps = 16;
        void SnowDraw()
        {
            SnowBanks = 0;
            foreach (var lt in Built)
            {
                banks.TryGetValue(lt, out var bk); bool any = lt.SnowM3 > 1e-4f;
                if (!any) { if (bk != null && bk.Go.activeSelf) bk.Go.SetActive(false); continue; }
                if (bk == null)
                {
                    bk = new Bank { Go = new GameObject("frame snow bank"), Mesh = new Mesh { name = "frame snow bank" } }; bk.Go.transform.SetParent(root, false);
                    bk.Go.AddComponent<MeshFilter>().sharedMesh = bk.Mesh; var mr = bk.Go.AddComponent<MeshRenderer>();
                    mr.sharedMaterial = one.Valley.GroundMaterial; banks[lt] = bk; for (int q = 0; q < bk.Was.Length; q++) bk.Was[q] = -1f;
                }
                if (!bk.Go.activeSelf) bk.Go.SetActive(true); SnowBanks++;
                bool same = true; for (int q = 0; q < bk.Was.Length; q++) if (Mathf.Abs(bk.Was[q] - lt.SnowFill[q]) > 0.002f) { same = false; break; }
                if (same) continue; System.Array.Copy(lt.SnowFill, bk.Was, bk.Was.Length);
                BuildBank(lt, bk.Mesh);
            }
        }
        readonly List<Vector3> bv = new List<Vector3>(); readonly List<int> bt = new List<int>(); readonly List<Color> bc = new List<Color>();
        void BuildBank(LeanTo lt, Mesh m)
        {
            bv.Clear(); bt.Clear(); bc.Clear();
            float S = LeanTo.PoleLen - LeanTo.PoleOverM, colW = LeanTo.WallLen / LeanTo.SnowCols, hw = LeanTo.WallLen * 0.5f;
            var su = lt.SlopeUp; float ca = Vector3.Dot(su, -lt.Back), sa = su.y;  // the slope in (back, up): (-ca, sa)
            var colr = one.Valley.Look != null ? one.Valley.Look.snow : new Color(0.9f, 0.91f, 0.94f);
            const int Arc = 6, P = 5 + Arc; var prof = new Vector2[P];
            for (int s = 0; s <= BankSteps; s++)
            {
                float x = Mathf.Lerp(-hw, hw, s / (float)BankSteps);
                // the fill here: eased between column middles; how far up it reaches and how much is in it
                float cf = (x + hw) / colW - 0.5f; int c0 = Mathf.Clamp(Mathf.FloorToInt(cf), 0, LeanTo.SnowCols - 1), c1 = Mathf.Min(c0 + 1, LeanTo.SnowCols - 1);
                float w = Mathf.Clamp01(cf - c0), fill = Mathf.Lerp(lt.ColFill(c0), lt.ColFill(c1), Mathf.SmoothStep(0f, 1f, w));
                if (s == 0 || s == BankSteps) fill *= 0.55f;
                float jag = 1f + 0.035f * Mathf.Sin(s * 1.7f + lt.Origin.x) + 0.02f * Mathf.Sin(s * 4.3f);
                float L = Mathf.Min(S, S * Mathf.Sqrt(fill) * jag), area = fill * LeanTo.SnowRows * lt.PanelCapM3 / colW;
                var B = new Vector2(-ca * L, sa * L); var nrm = new Vector2(sa, ca);
                float top = Mathf.Min(0.18f, 0.06f + L * 0.08f);
                var Bm = B + nrm * (top * 0.7f) + new Vector2(ca, -sa) * (top * 0.2f); var C = B + nrm * top + new Vector2(ca, -sa) * (top * 0.9f);
                // the outer face: a full round shoulder from C down to the toe on the ground (y = C.y (1 - t^2)); the toe set so the
                // cross-section holds the volume (the area is linear in the toe's distance: two tries and a line)
                float At(float d) { Fill(d); float a = 0f; for (int q = 0; q < P; q++) a += Cross2(prof[q], prof[(q + 1) % P]); return Mathf.Abs(a) * 0.5f; }
                void Fill(float d)
                {
                    prof[0] = Vector2.zero; prof[1] = B; prof[2] = Bm; prof[3] = C;
                    for (int q = 1; q <= Arc; q++) { float t = q / (float)Arc; prof[3 + q] = new Vector2(Mathf.Lerp(C.x, d, t), C.y * (1f - t * t)); }
                    prof[P - 1] = new Vector2(d * 0.5f, 0f);
                }
                // the toe behind the foot (never under the frame: a toe in front of the foot crossed the slope and the area went
                // wrong, a 10 m sheet); halved in on the area, at most 2.5 m out
                float lo = Mathf.Max(0f, C.x) + 0.05f, hi = lo + 2.5f;
                if (At(hi) <= area) lo = hi; else for (int it = 0; it < 18; it++) { float mid = (lo + hi) * 0.5f; if (At(mid) < area) lo = mid; else hi = mid; }
                Fill(lo);
                var foot = lt.Origin + lt.Back * lt.FootBack + lt.Across * x;
                for (int q = 0; q < P; q++)
                {
                    var wp = foot + lt.Back * prof[q].x; float gy = Ground(wp.x, wp.z);
                    wp.y = (q == 0 || q >= P - 2) ? gy - 0.06f : Mathf.Max(gy + 0.02f, Ground(foot.x, foot.z) + prof[q].y);
                    bv.Add(wp); bc.Add(colr);
                }
                if (s > 0) for (int q = 0; q < P; q++)
                {
                    int a = (s - 1) * P + q, b2 = (s - 1) * P + (q + 1) % P, a1 = a + P, b1 = b2 + P;
                    bt.Add(a); bt.Add(a1); bt.Add(b2); bt.Add(b2); bt.Add(a1); bt.Add(b1);
                }
            }
            // the end caps
            for (int e = 0; e < 2; e++)
            {
                int o = e == 0 ? 0 : BankSteps * P, baseV = bv.Count; for (int q = 0; q < P; q++) { bv.Add(bv[o + q]); bc.Add(colr); }
                for (int q = 1; q < P - 1; q++) { if (e == 0) { bt.Add(baseV); bt.Add(baseV + q + 1); bt.Add(baseV + q); } else { bt.Add(baseV); bt.Add(baseV + q); bt.Add(baseV + q + 1); } }
            }
            m.Clear(); m.SetVertices(bv); m.SetColors(bc); m.SetTriangles(bt, 0); m.RecalculateNormals(); m.RecalculateBounds();
            // the winding: the outside must face out (the slope side faces the poles); check one face and flip all if not
            var nn = m.normals; if (nn.Length > P + 3 && Vector3.Dot(nn[P + 3], lt.Back + Vector3.up) < 0f) { for (int t = 0; t < bt.Count; t += 3) { int tmp = bt[t + 1]; bt[t + 1] = bt[t + 2]; bt[t + 2] = tmp; } m.SetTriangles(bt, 0); m.RecalculateNormals(); }
        }
        static float Cross2(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;
        // the Lead 12-13: while placing, the wind on the ground under the ghost (no text): three streaks across the ghost itself, each
        // with an arrow head pointing downwind, so the player can turn the back to the wind
        readonly List<MeshRenderer> windPool = new List<MeshRenderer>(); int windUsed;
        public int WindShown => windUsed;
        void Wind()
        {
            windUsed = 0;
            var snow = one ? one.Snow : null;
            if (Preview != null && snow != null && snow.WindToward.sqrMagnitude > 1e-4f)
            {
                var down = new Vector3(snow.WindToward.x, 0f, snow.WindToward.y).normalized; var across = new Vector3(down.z, 0f, -down.x);
                foreach (float x in new[] { -0.8f, 0f, 0.8f })
                {
                    var a = Preview.Origin + across * x - down * 1.2f; var b = Preview.Origin + across * x + down * 0.3f;
                    WindRod(a, b); WindRod(b, b - down * 0.3f + across * 0.17f); WindRod(b, b - down * 0.3f - across * 0.17f);
                }
            }
            for (int k = windUsed; k < windPool.Count; k++) if (windPool[k].enabled) windPool[k].enabled = false;
        }
        void WindRod(Vector3 a, Vector3 b)
        {
            a.y = Ground(a.x, a.z) + 0.03f; b.y = Ground(b.x, b.z) + 0.03f;
            if (windUsed == windPool.Count)
            {
                var go = new GameObject("wind"); go.transform.SetParent(root, false);
                go.AddComponent<MeshFilter>().sharedMesh = cyl; var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = ghostMat;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false; windPool.Add(mr);
            }
            var r = windPool[windUsed++]; r.enabled = true; var t = r.transform; var ax = b - a;
            t.SetPositionAndRotation((a + b) * 0.5f, Quaternion.FromToRotation(Vector3.up, ax)); t.localScale = new Vector3(minRodM, ax.magnitude * 0.5f, minRodM);
            mpb.SetColor(TintId, Idle); r.SetPropertyBlock(mpb);
        }
        public int RodsShown => used;
        void Rod(Slot s, Color c)
        {
            if (used == pool.Count)
            {
                var go = new GameObject("slot"); go.transform.SetParent(root, false);
                go.AddComponent<MeshFilter>().sharedMesh = cyl; var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = ghostMat;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false; pool.Add(mr);
            }
            var r = pool[used++]; r.enabled = true; var t = r.transform; var ax = s.B - s.A; float d = Mathf.Max(minRodM, s.MinCm / 100f);
            t.SetPositionAndRotation((s.A + s.B) * 0.5f, Quaternion.FromToRotation(Vector3.up, ax)); t.localScale = new Vector3(d, ax.magnitude * 0.5f, d);
            mpb.SetColor(TintId, c); r.SetPropertyBlock(mpb);
        }

        static Vector3 Flat(Vector3 v) { v.y = 0f; return v.sqrMagnitude > 1e-8f ? v : Vector3.forward; }
        // the point on a..b nearest the ray
        static Vector3 Closest(Ray r, Vector3 a, Vector3 b)
        {
            var u = r.direction; var v = b - a; var w0 = r.origin - a; float A = Vector3.Dot(u, u), B = Vector3.Dot(u, v), C = Vector3.Dot(v, v), D = Vector3.Dot(u, w0), E = Vector3.Dot(v, w0);
            float den = A * C - B * B; float t = den > 1e-8f ? Mathf.Clamp01((A * E - B * D) / den) : 0f; return a + v * t;
        }
    }
}
