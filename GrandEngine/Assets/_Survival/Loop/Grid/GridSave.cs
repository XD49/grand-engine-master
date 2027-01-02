using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Loop.Grid
{
    // BUILD-1 step 2 (grid.frame): the builds in the save. A build is a row of numbers: is it a frame build, where it stands
    // (its first piece, relative to the corner of the land page under it), its angle, its radius, its level 0, then its pieces,
    // each with kind, square, level, health, full health, a length and three numbers of its kind. Version first, so an older
    // game says so instead of reading it wrong.
    //   On the moving land (the seeded world): the builds go with the land page under their first piece, the way the wood does
    //   (GroundData.Page.Extra "builds"). A page that leaves the window takes its builds out of the scene and brings them back.
    //   On fixed ground (the Playground): SaveBuilds / LoadBuilds write a file of their own beside the debug save.
    // Switch off: nothing here runs. No builds are written, a load leaves the standing builds alone, as today.
    public sealed partial class GridBuild
    {
        public const string BuildsKey = "builds";
        public const int SaveVersion = 1;
        const int KWall = 0, KStair = 1, KFloor = 2, KBox = 3, KColumn = 4, KBlock = 5; /* FOUNDATION-1: a stone block of its square, its level */ /* BUILD-1 step 4: its length (m), then its sink, grounded, steps */ // these numbers are in save files: add at the end, never renumber
        const int HeadN = 3, BuildN = 8, PieceN = 10;
        public int BuildsSaved { get; private set; }
        public int BuildsLoaded { get; private set; }
        public int BuildsFrozen => frozenN;
        public string LastLoadWhy { get; private set; } = "";
        bool restoring;

        static void Put(List<float> a, int kind, Vector2Int k, int lv, float hp, float maxHp, float len, float x, float y, float z)
        { a.Add(kind); a.Add(k.x); a.Add(k.y); a.Add(lv); a.Add(hp); a.Add(maxHp); a.Add(len); a.Add(x); a.Add(y); a.Add(z); }

        // the builds (all, or those `which` picks) as numbers; where they stand is written relative to `corner`
        public float[] Capture(Vector3 corner, System.Predicate<Slab> which = null)
        {
            var a = new List<float> { SaveVersion, cellM, 0f }; int n = 0;
            foreach (var s in Slabs)
            {
                if (which != null && !which(s)) continue; n++;
                a.Add(s.Found ? (s.Press ? 3f : 2f) /* 3: its blocks press the land (GROUND-PRESS-1) */ : s.Frame ? 1f : 0f); /* 2: a build of blocks (FOUNDATION-1); an older game reads it as a frame build */ a.Add(s.At.x - corner.x); a.Add(s.At.y); a.Add(s.At.z - corner.z); a.Add(s.Yaw); a.Add(s.R); a.Add(s.Level0);
                int at = a.Count, pieces = 0; a.Add(0f);
                foreach (var c in s.Cells.Values) if (c.Block) { Put(a, KBlock, c.K, c.BlockLv, 0f, 0f, 1f, 0f, 0f, 0f); pieces++; } // first, so walls find their block at a load
                foreach (var w in s.Walls) { if (!w) continue; Put(a, w.Column ? KColumn : w.Stair ? KStair : KWall, w.K, w.Level, w.Hp, w.MaxHp, w.Column ? w.High * StepM : 1f, w.Column ? w.Sink : w.Stair ? w.Face : -1f, w.Grounded ? 1f : 0f, w.High); pieces++; }
                foreach (var f in s.Floors) { if (!f || !f.Standing) continue; Put(a, KFloor, f.K, f.Level, 0f, 0f, 1f, f.TopY, 0f, 0f); pieces++; }
                foreach (var b in Boxes) { if (b.S != s || b.C == null) continue; Put(a, KBox, b.C.K, b.On ? b.On.Level : -1, 0f, 0f, 1f, b.Mags, b.Shells, b.Rifle); pieces++; }
                a[at] = pieces;
            }
            a[2] = n; return a.ToArray();
        }

        // sets the builds of `a` into the scene, beside whatever stands. Returns how many builds, -1 (and why) when it cannot read them.
        public int Restore(float[] a, Vector3 corner, out string why)
        {
            why = "";
            if (a == null || a.Length < HeadN) { why = "no builds in it"; return 0; }
            if (Mathf.RoundToInt(a[0]) != SaveVersion) { why = $"its builds are of save version {a[0]:0}, this game reads version {SaveVersion}"; return -1; }
            if (Mathf.Abs(a[1] - cellM) > 1e-4f) { why = $"its builds are on squares of {a[1]:0.00} m, the grid here has {cellM:0.00} m"; return -1; }
            int n = Mathf.RoundToInt(a[2]), p = HeadN, made = 0;
            int stages = WallStages, stairs = StairsLaid, floors = FloorsLaid; string line = LastLine; float world = Sfx.World;
            restoring = true; Sfx.World = 0f;
            try
            {
                for (int i = 0; i < n; i++)
                {
                    if (p + BuildN > a.Length) { why = "the list of builds is cut short"; break; }
                    bool frame = a[p] > 0.5f, found = a[p] > 1.5f, press = a[p] > 2.5f, turn = !found && frame && FoundOn; /* FOUNDATION-1: with the switch on an old slab loads as a first block */ var at = new Vector3(a[p + 1] + corner.x, a[p + 2], a[p + 3] + corner.z); float yaw = a[p + 4], r = a[p + 5], l0 = a[p + 6]; int pieces = Mathf.RoundToInt(a[p + 7]); p += BuildN;
                    if (p + pieces * PieceN > a.Length) { why = "the list of pieces is cut short"; break; }
                    var s = found || turn ? FoundBegin(at, yaw) : SetSlab(at, yaw, r); s.Frame = frame; s.At.y = at.y; s.Root.position = s.At; Read(s); s.Level0 = l0; if (turn) FoundBlock(s, Vector2Int.zero, 0);
                    // the wall pieces in the order they were set, then the floors, then the boxes
                    for (int pass = 0; pass < 3; pass++)
                        for (int q = p; q < p + pieces * PieceN; q += PieceN)
                        {
                            int kind = Mathf.RoundToInt(a[q]); var k = new Vector2Int(Mathf.RoundToInt(a[q + 1]), Mathf.RoundToInt(a[q + 2])); int lv = Mathf.RoundToInt(a[q + 3]);
                            if (pass == 0 && kind == KBlock) { if (s.Found) FoundBlock(s, k, lv); }
                            else if (pass == 0 && (kind == KWall || kind == KStair || kind == KColumn))
                            {
                                var w = kind == KColumn ? SetWall(s, k, lv, -1, Mathf.Max(2, Mathf.RoundToInt(a[q + 9])), a[q + 7]) : SetWall(s, k, lv, kind == KStair ? Mathf.RoundToInt(a[q + 7]) : -1);
                                w.MaxHp = a[q + 5]; w.Grounded = a[q + 8] > 0.5f; w.High = Mathf.Max(1, Mathf.RoundToInt(a[q + 9])); w.Restore(a[q + 4]); if (s.Found) { FoundReach(s, w); Reshape(s, k, w.Level); }
                            }
                            else if (pass == 1 && kind == KFloor) SetFloor(s, k, lv, a[q + 7]);
                            else if (pass == 2 && kind == KBox && s.Cells.TryGetValue(k, out var c))
                            { var b = SetBox(s, c, lv >= 0 ? FloorAt(s, k, lv) : null); b.Mags = Mathf.RoundToInt(a[q + 7]); b.Shells = Mathf.RoundToInt(a[q + 8]); b.Rifle = Mathf.RoundToInt(a[q + 9]); }
                        }
                    if (s.Found) FoundCells(s);
                    if (press) { s.Press = true; PressLoaded(s); } // GROUND-PRESS-1
                    p += pieces * PieceN; made++;
                }
            }
            finally { restoring = false; Sfx.World = world; WallStages = stages; StairsLaid = stairs; FloorsLaid = floors; LastLine = line; }
            BuildsLoaded += made; return made;
        }

        // every build out of the scene (a load is about to set the saved ones)
        public void ClearBuilds() { PressClear(); foreach (var s in Slabs.ToArray()) Drop(s); Slabs.Clear(); Boxes.Clear(); sag.Clear(); aimFloor = null; aimSlab = null; aimCell = null; BreakCells.Changed(); }
        void Drop(Slab s)
        {
            foreach (var w in s.Walls) if (w) WindDrop(w);
            Boxes.RemoveAll(b => b.S == s); sag.Remove(s); Slabs.Remove(s);
            if (s.View) Destroy(s.View.gameObject); if (s.Root) Destroy(s.Root.gameObject);
        }

        // ---------------- fixed ground: a file of its own beside the debug save ----------------
        const int FileMagic = 0x31424547; // "GEB1"
        public static string BuildsPath(string savePath) => savePath + ".builds";
        static long StampOf(string savePath) => System.IO.File.Exists(savePath) ? System.IO.File.GetLastWriteTimeUtc(savePath).Ticks : 0L;
        // after the save at savePath is written: the builds beside it, marked with that save's own time
        // F5 and F9 on fixed ground (OneRig tells us the path). Off: nothing, the save is today's and no builds file is written or read
        public string LastFileSay { get; private set; } = "";
        void OnDebugSaved(string path) { if (!FrameOn) return; LastFileSay = SaveBuilds(path); Debug.Log("GRID " + LastFileSay); }
        void OnDebugLoaded(string path) { if (!FrameOn) return; LastFileSay = LoadBuilds(path); Debug.Log("GRID " + LastFileSay); }
        public string SaveBuilds(string savePath)
        {
            var a = Capture(Vector3.zero);
            using (var w = new System.IO.BinaryWriter(System.IO.File.Create(BuildsPath(savePath)))) { w.Write(FileMagic); w.Write(StampOf(savePath)); w.Write(a.Length); foreach (var v in a) w.Write(v); }
            BuildsSaved = Mathf.RoundToInt(a[2]); return $"{BuildsSaved} build(s) saved";
        }
        // after the save at savePath is loaded: the standing builds go, the saved ones come. A builds file of another save is left alone.
        public string LoadBuilds(string savePath)
        {
            string path = BuildsPath(savePath); LastLoadWhy = "";
            if (!System.IO.File.Exists(path)) { LastLoadWhy = "this save has no builds file: the builds stay as they stand"; return LastLoadWhy; }
            float[] a;
            using (var r = new System.IO.BinaryReader(System.IO.File.OpenRead(path)))
            {
                if (r.ReadInt32() != FileMagic) { LastLoadWhy = "not a builds file: the builds stay as they stand"; return LastLoadWhy; }
                if (r.ReadInt64() != StampOf(savePath)) { LastLoadWhy = "the builds file belongs to an older save: the builds stay as they stand"; return LastLoadWhy; }
                a = new float[r.ReadInt32()]; for (int i = 0; i < a.Length; i++) a[i] = r.ReadSingle();
            }
            if (a.Length >= 1 && Mathf.RoundToInt(a[0]) != SaveVersion) { Restore(a, Vector3.zero, out var no); LastLoadWhy = no + ": the builds stay as they stand"; return LastLoadWhy; }
            ClearBuilds(); int n = Restore(a, Vector3.zero, out var why); LastLoadWhy = why;
            return n < 0 ? "builds not loaded: " + why : $"{n} build(s) loaded" + (why.Length > 0 ? " (" + why + ")" : "");
        }

        // ---------------- the moving land: the builds go with their page ----------------
        readonly Dictionary<GroundData.Page, float[]> frozenBuilds = new Dictionary<GroundData.Page, float[]>();
        readonly List<(GroundData.Page p, int i0, int j0)> thawingBuilds = new List<(GroundData.Page, int, int)>();
        GroundData saveData; int frozenN;

        // each frame: with the switch on, listen to the land the builder stands on; bring back what came in with its page
        void SaveTick()
        {
            var g = FrameOn && one && one.Valley is IWindowSave ws && ws.Windowed ? one.Valley.Ground : null;
            if (g != saveData && (g != null || (frozenN == 0 && thawingBuilds.Count == 0))) // switched off with builds away: keep listening until they are back
            {
                UnhookSave(); saveData = g;
                if (g != null) { g.PageExported += OnPageOut; g.PageImported += OnPageIn; g.Saving += OnSaving; g.Reloading += OnReloading; }
            }
            if (thawingBuilds.Count == 0 || saveData == null) return;
            foreach (var (page, i0, j0) in thawingBuilds)
            {
                if (!frozenBuilds.TryGetValue(page, out var a)) continue;
                frozenBuilds.Remove(page); frozenN -= Mathf.RoundToInt(a[2]);
                if (Restore(a, Corner(saveData, i0, j0), out var why) < 0) { LastLoadWhy = why; Debug.LogWarning("GRID builds not set: " + why); }
            }
            thawingBuilds.Clear();
        }
        void UnhookSave() { if (saveData != null) { saveData.PageExported -= OnPageOut; saveData.PageImported -= OnPageIn; saveData.Saving -= OnSaving; saveData.Reloading -= OnReloading; } saveData = null; }
        static Vector3 Corner(GroundData g, int i0, int j0) => new Vector3(g.Origin.x + i0 * g.Cell, 0f, g.Origin.y + j0 * g.Cell);

        void OnPageOut(GroundData.Page page, int i0, int j0)
        {
            if (!FrameOn) return;
            var g = saveData; var c = Corner(g, i0, j0); float x1 = c.x + page.W * g.Cell, z1 = c.z + page.H * g.Cell;
            System.Predicate<Slab> on = s => s.At.x >= c.x && s.At.x < x1 && s.At.z >= c.z && s.At.z < z1;
            bool any = Slabs.Exists(on);
            if (g.SaveExport)
            {
                // a save reads the page: a copy of what stands on it now, nothing taken away; builds an older save left in the page go
                if (any) { var copy = Capture(c, on); (page.Extra ??= new Dictionary<string, float[]>())[BuildsKey] = copy; page.Changed = true; BuildsSaved += Mathf.RoundToInt(copy[2]); } // a save writes a page only when it is changed
                else page.Extra?.Remove(BuildsKey);
                return;
            }
            if (!any) return;
            var a = Capture(c, on);
            PressAway(page, on); // GROUND-PRESS-1: their land stays pressed
            foreach (var s in Slabs.FindAll(on)) Drop(s);
            BreakCells.Changed(); frozenBuilds[page] = a; frozenN += Mathf.RoundToInt(a[2]); page.Changed = true; // the window keeps a page only when it is changed
        }
        void OnPageIn(GroundData.Page page, int i0, int j0)
        {
            bool saved = FrameOn && page.Extra != null && page.Extra.ContainsKey(BuildsKey);
            if (saved && !frozenBuilds.ContainsKey(page)) { frozenBuilds[page] = page.Extra[BuildsKey]; frozenN += Mathf.RoundToInt(page.Extra[BuildsKey][2]); }
            if (saved) page.Extra.Remove(BuildsKey); // in memory now: a copy left in the page would come back twice
            if (frozenBuilds.ContainsKey(page)) { thawingBuilds.Add((page, i0, j0)); PressIn(page, frozenBuilds[page], i0, j0); } // GROUND-PRESS-1: the land is pressed now, before wood and player; the builds stand a frame later
        }
        // before a save reads the pages: the builds of every page that is away go into the page itself
        void OnSaving() { BuildsSaved = 0; if (!FrameOn) return; foreach (var kv in frozenBuilds) { (kv.Key.Extra ??= new Dictionary<string, float[]>())[BuildsKey] = kv.Value; BuildsSaved += Mathf.RoundToInt(kv.Value[2]); } }
        // a load is about to replace the whole window: what stands and what is kept goes, the save's builds come with its pages
        void OnReloading() { if (!FrameOn) return; ClearBuilds(); frozenBuilds.Clear(); thawingBuilds.Clear(); frozenN = 0; }
    }
}
