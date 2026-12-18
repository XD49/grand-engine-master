using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop.GunPlay;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.Grid
{
    // GRID-1 (Lead 12-19, the week's JOB 2). The build grid, the first pieces. Sits beside the loop on the fire rig object.
    //   THE SLAB: a flat stone made of slabStones cobbles from the pack, set on the ground where the crosshair meets it, facing
    //     the way the camera looks. It sets a grid round it: radius slabR (a second test slab: bigSlabR), cells cellM square on
    //     the slab's own axes. A cell is valid when its ground is flat: the spread of 5 heights (4 corners + middle) under
    //     flatSpreadM. Dig levelling flattens: the cells are read again every reReadS, so a levelled cell turns valid. The slab
    //     has no collider: wood laid on it lies on the ground as before, so a fire burns on the slab unchanged.
    //   B: the build mode, B again cycles the piece: WALL -> AMMO BOX -> SLAB -> BIG SLAB (8 m, test) -> off (with no slab yet
    //     it starts on SLAB). While a grid piece is held the valid cells of the grid under the crosshair are drawn faintly.
    //     Left mouse sets the ghost's piece (green: it fits; red: why not, said); right mouse takes the aimed piece back (its cost
    //     returns). The gun does not fire or aim in the build mode (LoopGun.TriggerTaken).
    //   THE WALL: on a cell edge (GridWall): wallSticks sticks; blocks bodies, the wind and the swarm, breaks by damage.
    //   THE AMMO BOX: on a cell: boxSticks sticks. Left mouse on a box in the build mode (any piece) puts every carried
    //     magazine and shell into it. Walking within boxTakeM: it tops you up from its stock (the pile's rule, but finite: what
    //     you put in is all there is). Seen: the magazines on its lid, the line; heard: pickup_rustle; empty: says so.
    [DefaultExecutionOrder(9600)]
    public sealed class GridBuild : MonoBehaviour
    {
        [Header("the slab")] public float slabR = 4f, bigSlabR = 8f, cellM = 1f, flatSpreadM = 0.25f, reReadS = 0.5f; public int slabStones = 3;
        [Header("the pieces")] public int wallSticks = 3, boxSticks = 2; public float reachM = 9f, wallHp = 60f;
        [Header("the ammo box")] public float boxTakeM = 1.4f;

        public enum Piece { None, Wall, Box, Slab, BigSlab }
        public Piece Holding { get; private set; }
        public sealed class Cell { public Vector2Int K; public Vector3 At; public bool Valid; public float Spread; public AmmoBox Box; }
        public struct Edge { public Vector2Int K; public int Dir; } // the +x (Dir 0) or +z (Dir 1) side of cell K
        public sealed class Slab { public Vector3 At; public float Yaw, R; public Transform Root; public readonly Dictionary<Vector2Int, Cell> Cells = new Dictionary<Vector2Int, Cell>(); public readonly List<GridWall> Walls = new List<GridWall>(); public int ValidN; public MeshFilter View; }
        public sealed class AmmoBox { public Slab S; public Cell C; public Transform Root; public int Mags, Shells; public readonly List<GameObject> Shown = new List<GameObject>(); public bool In; public int MarkMags = -1, MarkShells = -1; public float FlyT = -9f; }
        public readonly List<Slab> Slabs = new List<Slab>();
        public readonly List<AmmoBox> Boxes = new List<AmmoBox>();
        public int Placed, Removed, Refused, BoxTakes, BoxFills, BoxEmptyVisits, WallStages; public string LastLine = "";

        WoodFireRig rig; LoopInventory inv; OneRig one; LoopGun gun;
        Material stoneMat, woodMat, darkMat, ghostOk, ghostNo, cellMat, crateMat, magMat;
        Transform root, ghost; GameObject ghostWall, ghostBox, ghostSlab; float readT;
        bool aimOk; string aimWhy = ""; Slab aimSlab; Cell aimCell; Edge aimEdge; Vector3 aimAt; bool aimHas;
        public static bool GateB, GateLeft, GateRight; // the gate's presses (real input is read too)

        void Update()
        {
            if (!rig) { rig = GetComponent<WoodFireRig>(); inv = GetComponent<LoopInventory>(); gun = GetComponent<LoopGun>(); one = FindAnyObjectByType<OneRig>(); }
            if (!rig || !rig.Ready || !inv || inv.Inv == null || one == null || one.Valley == null || !one.Valley.Player) return;
            if (!root) Make();
            if (gun) LoopGun.TriggerTaken = () => Holding != Piece.None;
            if (!stocked && (!gun || gun.Ready)) Stock();
            if (stonesDueT > 0f && Time.time >= stonesDueT) { stonesDueT = 0f; LayStones(); }
            if (LoopRig.MouseHint != hintMine) { hintPrev = LoopRig.MouseHint; hintMine = Hint; LoopRig.MouseHint = hintMine; }
            Keys();
            if ((readT += Time.deltaTime) >= reReadS) { readT = 0f; foreach (var s in Slabs) Read(s); }
            Aim(); Ghost(); Views(); BoxesTick();
        }

        // ---------------- GRID-1b: the playground never blocks on gathering (director 12-19 "no stone") ----------------
        // the pack starts with stones for 3 slabs + the big slab, sticks for 20 walls, full ammo; loose stones and sticks lie
        // beside the start (F takes them, as anywhere)
        [Header("start pack (playground)")] public int startStones = 12, startSticks = 60, looseStones = 6, looseSticks = 20;
        bool stocked; float stonesDueT; System.Func<string> hintPrev, hintMine;
        public int StockedStones, StockedSticks, LooseStonesLaid, LooseSticksLaid; public Vector3 LooseAt;
        public readonly List<GE.Survival.Items.ItemThing> Loose = new List<GE.Survival.Items.ItemThing>();
        void Stock()
        {
            stocked = true; var pl = one.Valley.Player.transform; var me = pl.position;
            for (int i = 0; i < startStones; i++) if (inv.Inv.Add("cobble", null) >= 0) StockedStones++;
            for (int i = 0; i < startSticks; i++) if (inv.Inv.Add("stick", rig.W.MakeOf("stick", 3f, 0.9f, 0f, me, me + Vector3.right)) >= 0) StockedSticks++;
            if (gun) gun.TopUp(999, 999);
            var right = Vector3.ProjectOnPlane(pl.right, Vector3.up).normalized; var fwd = Vector3.ProjectOnPlane(pl.forward, Vector3.up).normalized;
            LooseAt = me + right * 2.5f + fwd * 1f;
            if (!FindAnyObjectByType<GE.Survival.Items.ItemsRig>()) gameObject.AddComponent<GE.Survival.Items.ItemsRig>(); // the pad has no land items: one rig for the stones set by hand (F takes them, Q lays them)
            stonesDueT = Time.time + 1.5f; // after LoopCraft's first Plant (it clears the stones set by hand, then lays its stream's)
            var sp = LooseAt + right * 1.5f;
            for (int i = 0; i < looseSticks; i++)
            {
                var a = sp + new Vector3(Random.Range(-0.3f, 0.3f), 0f, Random.Range(-0.3f, 0.3f)); a.y = one.Valley.Ground.SurfaceHeight(a.x, a.z) + 0.06f + (i / 5) * 0.06f;
                var dir = Quaternion.Euler(0f, Random.Range(-20f, 20f), 0f) * fwd;
                var p = rig.W.MakeOf("stick", 3f, 0.9f, 0f, a - dir * 0.45f, a + dir * 0.45f); rig.W.Pieces.Add(p); rig.PlaceAt(p, a, dir); LooseSticksLaid++;
            }
            Say($"the playground pack: {StockedStones} stones, {StockedSticks} sticks, full ammo; more stones and sticks lie to your right. B: build");
            Debug.Log($"GRID start pack: {StockedStones}/{startStones} stones, {StockedSticks}/{startSticks} sticks in the pack; {LooseStonesLaid} loose stones, {LooseSticksLaid} loose sticks at {LooseAt}");
        }
        void LayStones()
        {
            var items = FindAnyObjectByType<GE.Survival.Items.ItemsRig>(); if (!items || items.Table == null) return;
            for (int i = 0; i < looseStones; i++)
            {
                var at = LooseAt + Quaternion.Euler(0f, i * 60f, 0f) * Vector3.forward * 0.45f; at.y = one.Valley.Ground.SurfaceHeight(at.x, at.z) + 0.05f;
                var th = items.SetByHand("cobble", at, Random.Range(0f, 360f), 300000 + i); if (th != null) { Loose.Add(th); LooseStonesLaid++; }
            }
            Debug.Log($"GRID loose stones: {LooseStonesLaid} at {LooseAt}");
        }
        string Hint()
        {
            if (Holding != Piece.None) return $"BUILD {Name(Holding)}: B next piece   left mouse: set   right mouse: take back";
            var h = hintPrev?.Invoke(); return (string.IsNullOrEmpty(h) ? "" : h + "    ") + "B: build";
        }

        // ---------------- input ----------------
        void Keys()
        {
            var kb = Keyboard.current; var ms = Mouse.current; bool locked = Cursor.lockState == CursorLockMode.Locked && !inv.PackShown;
            if (GateB || (kb != null && kb.bKey.wasPressedThisFrame && locked)) { GateB = false; Cycle(); }
            if (Holding == Piece.None) { GateLeft = GateRight = false; return; }
            if (GateLeft || (ms != null && ms.leftButton.wasPressedThisFrame && locked)) { GateLeft = false; Left(); }
            if (GateRight || (ms != null && ms.rightButton.wasPressedThisFrame && locked)) { GateRight = false; Right(); }
        }
        public void Cycle()
        {
            Holding = Holding == Piece.None ? (Slabs.Count == 0 ? Piece.Slab : Piece.Wall) : Holding == Piece.Wall ? Piece.Box : Holding == Piece.Box ? Piece.Slab : Holding == Piece.Slab ? Piece.BigSlab : Piece.None;
            Say(Holding == Piece.None ? "build mode off" : $"build: {Name(Holding)} ({Cost(Holding)})   left mouse: set   right mouse: take back   B: next piece");
            Sfx.Play("pickup_rustle", Me, 0.25f, 1.3f);
        }
        public void Hold(Piece p) { Holding = p; }
        static string Name(Piece p) => p == Piece.Wall ? "STICK WALL" : p == Piece.Box ? "AMMO BOX" : p == Piece.Slab ? "STONE SLAB" : p == Piece.BigSlab ? "BIG SLAB (8 m, test)" : "";
        string Cost(Piece p) => p == Piece.Wall ? $"{wallSticks} sticks, you have {inv.Inv.CountOf("stick")}" : p == Piece.Box ? $"{boxSticks} sticks, you have {inv.Inv.CountOf("stick")}" : $"{slabStones} stones, you have {inv.Inv.CountOf("cobble")}";
        string Need(Piece p) => p == Piece.Wall || p == Piece.Box ? "stick" : "cobble";
        int NeedN(Piece p) => p == Piece.Wall ? wallSticks : p == Piece.Box ? boxSticks : slabStones;

        void Left()
        {
            // a box under the crosshair takes your carried ammo, whatever piece is held
            var box = AimedBox(); if (box != null) { Fill(box); return; }
            if (!aimHas || !aimOk) { Refuse(aimHas ? aimWhy : "aim at the ground within reach"); return; }
            if (inv.Inv.CountOf(Need(Holding)) < NeedN(Holding)) { Refuse($"the {Name(Holding).ToLowerInvariant()} needs {Cost(Holding)}"); return; }
            var took = new List<object>(); for (int i = 0; i < NeedN(Holding); i++) took.Add(inv.TakeOne(Need(Holding)));
            Object made = null;
            switch (Holding)
            {
                case Piece.Slab: case Piece.BigSlab: made = SetSlab(aimAt, CamYaw(), Holding == Piece.BigSlab ? bigSlabR : slabR).Root; break;
                case Piece.Wall: made = SetWall(aimSlab, aimEdge); break;
                case Piece.Box: made = SetBox(aimSlab, aimCell).Root; break;
            }
            paid[made] = took;
            Placed++;
        }
        void Right()
        {
            var box = AimedBox();
            if (box != null) { Give(box.Root, Piece.Box); if (gun && box.Mags + box.Shells > 0) gun.TopUp(box.Mags, box.Shells, 999, 999); box.C.Box = null; Boxes.Remove(box); Destroy(box.Root.gameObject); Removed++; Say("the ammo box taken back (its ammo to you, what fits)"); Sfx.Play("pickup_rustle", Me, 0.5f); return; }
            var w = AimedWall();
            if (w != null) { foreach (var s in Slabs) s.Walls.Remove(w); if (w.Stage < 3) Give(w, Piece.Wall); Destroy(w.gameObject); Removed++; Say(w.Stage < 3 ? "the wall taken down: its sticks back" : "the broken wall cleared"); Sfx.Play("log_drop_snow", w.Mid, 0.5f); return; }
            var sl = AimedSlab();
            if (sl != null)
            {
                bool used = sl.Walls.Count > 0; foreach (var b in Boxes) if (b.S == sl) used = true;
                if (used) { Refuse("take its walls and boxes back first"); return; }
                Give(sl.Root, sl.R > slabR + 0.01f ? Piece.BigSlab : Piece.Slab); Slabs.Remove(sl); Destroy(sl.Root.gameObject); Removed++; Say("the slab taken up"); Sfx.Play("stone_clack", Me, 0.5f); return;
            }
            Refuse("nothing of the grid under the crosshair");
        }
        // what a piece cost goes back into the pack: the very things taken for it (a piece set by the gate: new ones)
        readonly Dictionary<Object, List<object>> paid = new Dictionary<Object, List<object>>();
        void Give(Object piece, Piece p)
        {
            if (piece && paid.TryGetValue(piece, out var l)) { foreach (var o in l) inv.Inv.Add(Need(p), o); paid.Remove(piece); return; }
            for (int i = 0; i < NeedN(p); i++) inv.Inv.Add(Need(p), Need(p) == "stick" ? (object)rig.W.MakeOf("stick", 3f, 0.9f, 0f, Me, Me + Vector3.right) : null);
        }
        void Refuse(string why) { Refused++; Say(why); Sfx.Play("cant_thud", Me, 0.35f); }
        void Say(string s) { LastLine = s; rig.Say(s, 3f); }
        Vector3 Me => one.Valley.Player.transform.position;
        float CamYaw() { var f = one.Valley.Camera ? one.Valley.Camera.AimRay.direction : one.Valley.Player.transform.forward; return Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg; }
        float G(float x, float z) => one.Dig && one.Dig.Fine != null ? one.Dig.Fine.SurfaceHeight(x, z) : one.Valley.Ground.SurfaceHeight(x, z);

        // ---------------- the grid ----------------
        public Slab SetSlab(Vector3 at, float yaw, float r)
        {
            var s = new Slab { At = at, Yaw = yaw, R = r, Root = new GameObject($"stone slab r{r:0} (GRID-1)").transform }; s.Root.SetParent(root, false);
            s.At.y = G(at.x, at.z); s.Root.SetPositionAndRotation(s.At, Quaternion.Euler(0f, yaw, 0f));
            var st = Part(s.Root, PrimitiveType.Cube, new Vector3(0f, -0.02f, 0f), new Vector3(0.8f, 0.09f, 0.8f), stoneMat); st.name = "the slab";
            int n = Mathf.CeilToInt(r / cellM);
            for (int i = -n; i <= n; i++) for (int j = -n; j <= n; j++) if (new Vector2(i, j).magnitude * cellM <= r) s.Cells[new Vector2Int(i, j)] = new Cell { K = new Vector2Int(i, j) };
            var v = new GameObject("valid cells").AddComponent<MeshFilter>(); v.transform.SetParent(root, false); v.gameObject.AddComponent<MeshRenderer>().sharedMaterial = cellMat; v.mesh = new Mesh { name = "grid cells" }; s.View = v;
            Slabs.Add(s); Read(s);
            Say($"the slab is set: a grid of {s.Cells.Count} cells ({s.ValidN} flat), radius {r:0} m"); Sfx.Play("stone_drop_snow", s.At, 0.8f); Sfx.Play("stone_clack", s.At, 0.5f, 0.8f);
            return s;
        }
        public Vector3 CellWorld(Slab s, Vector2 local) => s.At + Quaternion.Euler(0f, s.Yaw, 0f) * new Vector3(local.x * cellM, 0f, local.y * cellM);
        Vector2 ToLocal(Slab s, Vector3 w) { var d = Quaternion.Euler(0f, -s.Yaw, 0f) * (w - s.At); return new Vector2(d.x / cellM, d.z / cellM); }
        public void Read(Slab s)
        {
            int valid = 0;
            foreach (var c in s.Cells.Values)
            {
                float lo = float.MaxValue, hi = float.MinValue;
                foreach (var o in new[] { new Vector2(-0.5f, -0.5f), new Vector2(0.5f, -0.5f), new Vector2(-0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero })
                { var p = CellWorld(s, c.K + o * 0.96f); float h = G(p.x, p.z); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
                c.Spread = hi - lo; c.Valid = c.Spread < flatSpreadM; var m = CellWorld(s, c.K); c.At = new Vector3(m.x, G(m.x, m.z), m.z);
                if (c.Valid) valid++;
            }
            s.ValidN = valid;
        }
        public bool EdgeFree(Slab s, Edge e) { foreach (var w in s.Walls) if (w && w.Edge.K == e.K && w.Edge.Dir == e.Dir) return false; return true; }
        public bool EdgeOk(Slab s, Edge e, out string why)
        {
            why = "";
            var other = e.K + (e.Dir == 0 ? Vector2Int.right : Vector2Int.up);
            bool a = s.Cells.TryGetValue(e.K, out var ca) && ca.Valid, b = s.Cells.TryGetValue(other, out var cb) && cb.Valid;
            if (!s.Cells.ContainsKey(e.K) && !s.Cells.ContainsKey(other)) { why = "outside the slab's grid"; return false; }
            if (!a && !b) { why = $"not flat here (a spread of {Mathf.Max(ca != null ? ca.Spread : 0f, cb != null ? cb.Spread : 0f):0.00} m; under {flatSpreadM:0.00}): level it with the dig"; return false; }
            if (!EdgeFree(s, e)) { why = "a wall stands there"; return false; }
            return true;
        }
        void EdgeEnds(Slab s, Edge e, out Vector3 a, out Vector3 b)
        {
            var k = (Vector2)e.K; a = e.Dir == 0 ? CellWorld(s, k + new Vector2(0.5f, -0.5f)) : CellWorld(s, k + new Vector2(-0.5f, 0.5f)); b = CellWorld(s, k + new Vector2(0.5f, 0.5f));
            a.y = G(a.x, a.z); b.y = G(b.x, b.z);
        }
        public GridWall SetWall(Slab s, Edge e)
        {
            EdgeEnds(s, e, out var a, out var b); var mid = (a + b) * 0.5f; mid.y = Mathf.Min(a.y, b.y) - 0.05f;
            var w = GridWall.Make(s.Root, mid, s.Yaw + (e.Dir == 0 ? 90f : 0f), woodMat, darkMat, (wl, st) => { WallStages++; if (st >= 3) Say("a wall is broken through: a gap"); });
            w.MaxHp = wallHp; w.Damage(0f); w.Edge = e; s.Walls.Add(w);
            WindIn(w); Sfx.Play("log_drop_snow", mid, 0.6f); Sfx.Play("wood_crack", mid, 0.15f, 1.4f);
            Say($"a stick wall set ({inv.Inv.CountOf("stick")} sticks left)");
            return w;
        }
        void WindIn(GridWall w) { var sn = one.Snow; if (!sn || !w.Box) return; if (!sn.ExtraWalls.Contains(w.Box)) sn.ExtraWalls.Add(w.Box); sn.ExtraShare[w.Box] = 1f; }
        void WindTick()
        {
            var sn = one.Snow; if (!sn) return;
            foreach (var s in Slabs) foreach (var w in s.Walls) if (w && w.Box && !w.Blocking && sn.ExtraWalls.Contains(w.Box)) { sn.ExtraWalls.Remove(w.Box); sn.ExtraShare.Remove(w.Box); }
            sn.ExtraWalls.RemoveAll(c => c == null);
        }
        public AmmoBox SetBox(Slab s, Cell c)
        {
            var b = new AmmoBox { S = s, C = c, Root = new GameObject("ammo box (GRID-1)").transform }; b.Root.SetParent(s.Root, false);
            b.Root.SetPositionAndRotation(c.At, Quaternion.Euler(0f, s.Yaw, 0f));
            Part(b.Root, PrimitiveType.Cube, new Vector3(0f, 0.22f, 0f), new Vector3(0.7f, 0.44f, 0.45f), crateMat).name = "crate";
            var col = b.Root.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0f, 0.22f, 0f); col.size = new Vector3(0.7f, 0.44f, 0.45f);
            for (int i = 0; i < 12; i++) { var m = Part(b.Root, PrimitiveType.Cube, new Vector3(-0.27f + (i % 6) * 0.11f, 0.5f + (i / 6) * 0.13f, -0.1f + (i / 6) * 0.08f), new Vector3(0.07f, 0.12f, 0.04f), magMat); m.SetActive(false); b.Shown.Add(m); }
            c.Box = b; Boxes.Add(b);
            Say("the ammo box is set: empty. Left mouse on it (build mode) puts your carried ammo in"); Sfx.Play("log_drop_snow", c.At, 0.5f, 1.2f);
            return b;
        }

        // ---------------- the aim and the ghost ----------------
        void Aim()
        {
            aimHas = false; aimOk = false; aimWhy = ""; aimSlab = null; aimCell = null;
            if (Holding == Piece.None) return;
            var cam = one.Valley.Camera; var ray = cam ? cam.AimRay : new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            // the ground under the crosshair: march, then halve
            float lo = 0f, hi = -1f, step = 0.25f;
            for (float d = 0.5f; d < 40f; d += step) { var q = ray.GetPoint(d); if (q.y <= G(q.x, q.z)) { hi = d; lo = d - step; break; } }
            if (hi < 0f) { aimWhy = "aim at the ground"; return; }
            for (int k = 0; k < 6; k++) { float m = (lo + hi) * 0.5f; var q = ray.GetPoint(m); if (q.y > G(q.x, q.z)) lo = m; else hi = m; }
            aimAt = ray.GetPoint(hi); aimHas = true;
            if (Vector3.Distance(Flat(aimAt), Flat(Me)) > reachM) { aimWhy = $"too far (within {reachM:0} m)"; return; }
            if (Holding == Piece.Slab || Holding == Piece.BigSlab)
            {
                foreach (var s in Slabs) if (Vector3.Distance(Flat(s.At), Flat(aimAt)) < 1.2f) { aimWhy = "a slab is there"; return; }
                aimOk = true; return;
            }
            // the grid the point is in (the nearest slab whose radius holds it)
            float best = float.MaxValue;
            foreach (var s in Slabs) { float d = Vector3.Distance(Flat(s.At), Flat(aimAt)); if (d <= s.R + cellM && d < best) { best = d; aimSlab = s; } }
            if (aimSlab == null) { aimWhy = Slabs.Count == 0 ? "set a stone slab first (B: SLAB): it makes the grid" : "outside every slab's grid"; return; }
            var l = ToLocal(aimSlab, aimAt); var k0 = new Vector2Int(Mathf.RoundToInt(l.x), Mathf.RoundToInt(l.y));
            if (Holding == Piece.Box)
            {
                if (!aimSlab.Cells.TryGetValue(k0, out aimCell)) { aimWhy = "outside the slab's grid"; return; }
                if (!aimCell.Valid) { aimWhy = $"not flat here (a spread of {aimCell.Spread:0.00} m; under {flatSpreadM:0.00}): level it with the dig"; return; }
                if (aimCell.Box != null) { aimWhy = "a box is there"; return; }
                if (k0 == Vector2Int.zero) { aimWhy = "the slab itself: the next cell"; return; }
                aimOk = true; return;
            }
            // the wall: the nearest edge of the cell the point is in
            var f = l - (Vector2)k0; Edge e;
            if (Mathf.Abs(f.x) > Mathf.Abs(f.y)) e = new Edge { K = f.x > 0f ? k0 : k0 - Vector2Int.right, Dir = 0 };
            else e = new Edge { K = f.y > 0f ? k0 : k0 - Vector2Int.up, Dir = 1 };
            aimEdge = e; aimOk = EdgeOk(aimSlab, e, out aimWhy);
        }
        void Ghost()
        {
            ghostWall.SetActive(false); ghostBox.SetActive(false); ghostSlab.SetActive(false);
            if (Holding == Piece.None || !aimHas) return;
            var mat = aimOk ? ghostOk : ghostNo;
            if (Holding == Piece.Wall && aimSlab != null)
            {
                EdgeEnds(aimSlab, aimEdge, out var a, out var b); var mid = (a + b) * 0.5f; mid.y = Mathf.Min(a.y, b.y);
                ghost.SetPositionAndRotation(mid, Quaternion.Euler(0f, aimSlab.Yaw + (aimEdge.Dir == 0 ? 90f : 0f), 0f)); ghostWall.SetActive(true); ghostWall.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }
            else if (Holding == Piece.Box && aimSlab != null)
            {
                var c = aimCell != null ? aimCell.At : CellWorld(aimSlab, ToLocal(aimSlab, aimAt)); if (aimCell == null) c.y = G(c.x, c.z);
                ghost.SetPositionAndRotation(c, Quaternion.Euler(0f, aimSlab.Yaw, 0f)); ghostBox.SetActive(true); ghostBox.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }
            else if (Holding == Piece.Slab || Holding == Piece.BigSlab) { ghost.SetPositionAndRotation(aimAt, Quaternion.Euler(0f, CamYaw(), 0f)); ghostSlab.SetActive(true); ghostSlab.GetComponent<MeshRenderer>().sharedMaterial = mat; }
        }
        // the valid cells, faint, of the grid the crosshair is in (all slabs while a slab is held: where the grids lie)
        void Views()
        {
            foreach (var s in Slabs)
            {
                bool show = Holding == Piece.Wall || Holding == Piece.Box ? (aimSlab == s || (aimSlab == null && Vector3.Distance(Flat(s.At), Flat(Me)) < s.R + 4f)) : Holding != Piece.None;
                s.View.gameObject.SetActive(show); if (!show) continue;
                var vs = new List<Vector3>(); var ts = new List<int>(); var rot = Quaternion.Euler(0f, s.Yaw, 0f);
                foreach (var c in s.Cells.Values)
                {
                    if (!c.Valid || c.Box != null) continue;
                    // a thin square outline 0.9 m across, 3 cm over the ground
                    float h = 0.45f, t = 0.035f;
                    void Quad(Vector2 a, Vector2 b)
                    {
                        int i0 = vs.Count;
                        foreach (var o in new[] { a, new Vector2(b.x, a.y), b, new Vector2(a.x, b.y) }) { var p = CellWorld(s, c.K + o / cellM); p.y = G(p.x, p.z) + 0.03f; vs.Add(p); }
                        ts.AddRange(new[] { i0, i0 + 2, i0 + 1, i0, i0 + 3, i0 + 2 });
                    }
                    Quad(new Vector2(-h, -h), new Vector2(h, -h + t)); Quad(new Vector2(-h, h - t), new Vector2(h, h)); Quad(new Vector2(-h, -h + t), new Vector2(-h + t, h - t)); Quad(new Vector2(h - t, -h + t), new Vector2(h, h - t));
                }
                var mesh = s.View.mesh; mesh.Clear(); mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; mesh.SetVertices(vs); mesh.SetTriangles(ts, 0); mesh.RecalculateBounds();
            }
            WindTick();
        }

        // ---------------- the ammo box ----------------
        void Fill(AmmoBox b)
        {
            if (!gun) { Refuse("no gun here"); return; }
            var (m, s) = gun.HandOver();
            if (m + s == 0) { Refuse("you carry no spare ammo: fill up at the pile first"); return; }
            b.Mags += m; b.Shells += s; b.MarkMags = 0; b.MarkShells = 0; BoxFills++;
            Say($"into the box: {m} magazines, {s} shells (it holds {b.Mags} / {b.Shells})"); Sfx.Play("pickup_rustle", b.Root.position, 0.6f, 0.9f);
        }
        void BoxesTick()
        {
            foreach (var b in Boxes)
            {
                int shown = Mathf.Min(b.Shown.Count, b.Mags + b.Shells); for (int i = 0; i < b.Shown.Count; i++) b.Shown[i].SetActive(i < shown);
                if (!gun || !gun.AmmoOn) continue;
                var d = Flat(Me - b.Root.position); bool inside = d.magnitude < boxTakeM;
                if (inside && !b.In) { b.MarkMags = -1; b.MarkShells = -1; } // arrived: a top-up as far as the stock goes
                if (inside)
                {
                    int toM = b.MarkMags < 0 ? -1 : b.MarkMags, toS = b.MarkShells < 0 ? -1 : b.MarkShells;
                    // SIEGE-JOIN: dry (no spare left for the frame in hand) = a full top-up, whatever he left here when he filled it
                    if (gun.Mags == 0 && gun.Shells == 0 && gun.InMag == 0 && b.MarkMags >= 0 && b.Mags + b.Shells > 0) { b.MarkMags = -1; b.MarkShells = -1; toM = -1; toS = -1; }
                    bool want = (b.MarkMags < 0 ? gun.Mags < gun.magsMax : gun.Mags < b.MarkMags) || (b.MarkShells < 0 ? gun.Shells < gun.shellsMax : gun.Shells < b.MarkShells);
                    if (want && b.Mags + b.Shells > 0)
                    {
                        var (tm, ts) = gun.TopUp(b.Mags, b.Shells, toM, toS); b.Mags -= tm; b.Shells -= ts;
                        if (tm + ts > 0) { BoxTakes++; Say($"from the box: +{tm} magazines, +{ts} shells (it has {b.Mags} / {b.Shells} left)"); Sfx.Play("pickup_rustle", b.Root.position, 0.6f); gun.Line(LastLine); }
                    }
                    else if (want && !b.In) { BoxEmptyVisits++; Say("the ammo box is empty: fill it before the siege (build mode, left mouse on it)"); Sfx.Play("rifle_empty", b.Root.position, 0.25f, 0.8f); }
                    if (b.MarkMags < 0) { b.MarkMags = gun.Mags; b.MarkShells = gun.Shells; } // what to top back up to while you stand here
                }
                b.In = inside;
            }
        }

        // ---------------- what the crosshair is on ----------------
        Ray AimRay => one.Valley.Camera ? one.Valley.Camera.AimRay : new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        public AmmoBox AimedBox() { foreach (var b in Boxes) { var c = b.Root.GetComponent<BoxCollider>(); if (c && c.Raycast(AimRay, out var h, reachM + 4f)) return b; } return null; }
        public GridWall AimedWall()
        {
            GridWall best = null; float bd = float.MaxValue; var ray = AimRay;
            foreach (var s in Slabs) foreach (var w in s.Walls)
            {
                if (!w) continue; var bb = new Bounds(w.transform.position + Vector3.up, Vector3.zero); bb.Encapsulate(w.Bounds); bb.Expand(0.1f);
                var col = w.Box; float d;
                if (col && col.enabled) { if (col.Raycast(ray, out var h, reachM + 4f)) d = h.distance; else continue; }
                else if (bb.IntersectRay(ray, out d)) { if (d > reachM + 4f) continue; } else continue;
                if (d < bd) { bd = d; best = w; }
            }
            return best;
        }
        Slab AimedSlab() { if (!aimHas) return null; foreach (var s in Slabs) if (Vector3.Distance(Flat(s.At), Flat(aimAt)) < 0.8f) return s; return null; }

        // ---------------- the parts ----------------
        void Make()
        {
            root = new GameObject("Grid (GRID-1)").transform;
            Material Lit(string n, Color c, bool see = false)
            {
                var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = n }; m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", 0.1f);
                if (see) { m.SetFloat("_Surface", 1f); m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); m.SetInt("_ZWrite", 0); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = 3000; }
                return m;
            }
            stoneMat = Lit("slab stone (grey)", new Color(0.42f, 0.42f, 0.44f)); woodMat = Lit("wall sticks (grey)", new Color(0.36f, 0.31f, 0.26f)); darkMat = Lit("cracks", new Color(0.05f, 0.04f, 0.03f));
            crateMat = Lit("ammo box (grey)", new Color(0.3f, 0.32f, 0.27f)); magMat = Lit("magazine", new Color(0.14f, 0.16f, 0.13f));
            ghostOk = Lit("ghost fits", new Color(0.55f, 0.95f, 0.55f, 0.35f), true); ghostNo = Lit("ghost no", new Color(1f, 0.35f, 0.3f, 0.35f), true); cellMat = Lit("valid cells", new Color(0.85f, 0.95f, 1f, 0.28f), true);
            ghost = new GameObject("ghost").transform; ghost.SetParent(root, false);
            ghostWall = Part(ghost, PrimitiveType.Cube, new Vector3(0f, GridWall.H * 0.5f, 0f), new Vector3(GridWall.W, GridWall.H, GridWall.Thick), ghostOk);
            ghostBox = Part(ghost, PrimitiveType.Cube, new Vector3(0f, 0.22f, 0f), new Vector3(0.7f, 0.44f, 0.45f), ghostOk);
            ghostSlab = Part(ghost, PrimitiveType.Cube, new Vector3(0f, 0.02f, 0f), new Vector3(0.8f, 0.09f, 0.8f), ghostOk);
        }
        static GameObject Part(Transform parent, PrimitiveType t, Vector3 local, Vector3 scale, Material m)
        {
            var g = GameObject.CreatePrimitive(t); var col = g.GetComponent<Collider>(); if (col) Destroy(col);
            g.transform.SetParent(parent, false); g.transform.localPosition = local; g.transform.localScale = scale; g.GetComponent<MeshRenderer>().sharedMaterial = m; return g;
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        void OnDisable() { LoopGun.TriggerTaken = null; if (LoopRig.MouseHint == hintMine) LoopRig.MouseHint = hintPrev; }

        void OnGUI()
        {
            if (Holding == Piece.None) return;
            var st = new GUIStyle(GUI.skin.label) { fontSize = 15 }; st.normal.textColor = aimOk ? new Color(0.75f, 1f, 0.75f) : new Color(1f, 0.75f, 0.7f);
            string s = $"BUILD: {Name(Holding)}   ({Cost(Holding)})   {(aimOk ? "left mouse: set it" : aimWhy)}   right mouse: take back   B: next";
            GUI.Label(new Rect(Screen.width * 0.5f - 420f, Screen.height * 0.5f + 40f, 840f, 26f), s, st);
        }
    }
}
