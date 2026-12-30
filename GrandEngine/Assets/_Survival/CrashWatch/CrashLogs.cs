using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // CRASH-LOGS-1 (the director 12-30: every tree, also the ones the crash felled, "need to be a real log we can interact with"; crash.real_logs, OFF).
    // The trunks lying in the crash's lane and the burnt trunks near the wreck are drawn. Within realM of him one becomes the game's own lying wood, laid where the picture lay, and the picture goes;
    // untouched and past dropM it is drawn again. Moved, held, hot, cut or with a swing in it, it is his and stays real. The burnt trees that still stand stay the axe's own trees: he fells them as any other.
    // The forest's own trees do it the same way (Camp/ForestWood, Coder 4). No wood rule is made here. The broken stumps stay drawn (open).
    // The save: a trunk that is his, or real while the game is saved, is written into the ground's page it lay on (Extra "crashlogs"), and is not drawn again after a load: the wood itself is in the page already.
    // An untouched one is matched with its piece again by the piece's number, and goes back to a picture past dropM like any other.
    public sealed class CrashLogs : MonoBehaviour
    {
        public static bool On; public const string PageKey = "crashlogs"; const int Per = 4; // foot x, foot z, what (0 a lying trunk that is his, 1 a standing tree that is gone, 2 a lying trunk that was real but untouched), the number of its piece of wood (2 only)
        public float realM = 18f, dropM = 26f, settleS = 6f; public int laysAFrame = 3;

        public sealed class Log { public string Name; public Vector3 A, B; public float ButtCm, TopCm; public System.Action<bool> Show; public WoodPiece P; public bool His; internal Vector3 P0; internal float Kg0, T, WaitS; internal int Want = -1; public bool Waits => Want >= 0; /* loaded: the number of the piece it is matched with */ public float SettledM; }
        public sealed class Snag { public Vector3 At; public WoodAxe.Standing S; public System.Func<WoodAxe.Standing> Plant; public bool His; internal bool Fell; internal Vector3 Way; }
        public readonly List<Log> Logs = new List<Log>(); public readonly List<Snag> Snags = new List<Snag>();
        System.Func<WoodAsk, WoodPiece> ask; TerrainPage land; WoodFireRig fire; WoodAxe axe; Transform him; GroundData g; float next;
        /// <summary>All untouched ones back to pictures, and none made real (the frame time gate)</summary>
        public bool Paused;
        public int WaitingNow { get { int n = 0; foreach (var l in Logs) if (l.Want >= 0) n++; return n; } }
        public int RealNow { get { int n = 0; foreach (var l in Logs) if (l.P != null) n++; return n; } }
        public int HisNow { get { int n = 0; foreach (var l in Logs) if (l.His) n++; foreach (var s in Snags) if (s.His) n++; return n; } }
        /// <summary>What this frame's laying and lifting took, ms (the gates read it)</summary>
        public float WorkMs { get; private set; }
        public delegate GroundData TerrainPage();

        public void Begin(System.Func<WoodAsk, WoodPiece> ask, TerrainPage land, WoodFireRig fire, Transform him) { this.ask = ask; this.land = land; this.fire = fire; this.him = him; Hook(); }
        public void Add(string name, Vector3 a, Vector3 b, float buttCm, float topCm, System.Action<bool> show) => Logs.Add(new Log { Name = name, A = a, B = b, ButtCm = buttCm, TopCm = topCm, Show = show });
        public void AddTree(WoodAxe.Standing s, System.Func<WoodAxe.Standing> plant) => Snags.Add(new Snag { At = s.At, S = s, Plant = plant });
        public bool Has(WoodAxe.Standing t) { foreach (var s in Snags) if (s.S == t) return true; return false; }

        void Update() { long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); Work(); WorkMs = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency; }
        void Work()
        {
            Trees(); if (Time.time < next) return; next = Time.time + 0.1f;
            if (ask == null || !him || !fire || fire.W == null) return; if (!axe) axe = FindAnyObjectByType<WoodAxe>(); if (!axe) return; Hook();
            var p = new Vector2(him.position.x, him.position.z); int made = 0;
            foreach (var l in Logs)
            {
                if (l.His) continue; float d = CrashLane.Seg(p, V2(l.A), V2(l.B));
                if (l.Want >= 0) { Match(l, d); continue; }
                if (l.P == null) { if (!Paused && d <= realM && made < laysAFrame && g != null && g.Contains(l.A.x, l.A.z) && g.Contains(l.B.x, l.B.z)) { Lay(l); made++; } continue; }
                if (Time.time - l.T < settleS) { if (!Touched(l, false)) { l.P0 = l.P.Mid; l.Kg0 = l.P.Kg; l.SettledM = Vector3.Distance(l.P.Mid, (l.A + l.B) * 0.5f); continue; } }
                if (Touched(l, true)) { l.His = true; l.P = null; continue; }
                if (d > dropM || Paused) { axe.Stems.Remove(l.P.Id); ask(WoodAsk.Take(l.P)); l.P = null; l.Show(true); }
            }
        }
        // after a load: the untouched trunk's wood is found by its number. Not there although he is near and the wood has had time to come in: then it is not ours to draw again
        void Match(Log l, float d)
        {
            foreach (var p in fire.W.Pieces) if (p.Id == l.Want && Vector3.Distance(p.Mid, (l.A + l.B) * 0.5f) < 3f)
                { l.P = p; l.Want = -1; l.P0 = p.Mid; l.Kg0 = p.Kg; l.T = Time.time; axe.Progress.Remove(p.Id); axe.Stems[p.Id] = new Stem { ButtCm = l.ButtCm, TopCm = l.TopCm, Len = p.Len }; return; }
            if (d > realM) return; l.WaitS += 0.1f; if (l.WaitS > 20f) { l.Want = -1; l.His = true; }
        }
        bool Touched(Log l, bool moved) => !fire.W.Pieces.Contains(l.P) || l.P.Held || l.P.Carried || l.P == fire.Dragged || fire.Hands.Contains(l.P) || l.P.AnyHot || axe.Progress.ContainsKey(l.P.Id) || (moved && (l.P.Kg < l.Kg0 - 0.05f || (l.P.Mid - l.P0).sqrMagnitude > 0.25f));
        void Lay(Log l)
        {
            var c = axe.Cut; float len = Vector3.Distance(l.A, l.B), cm = WoodCut.EqCm(c, WoodCut.FrustumKg(c, l.ButtCm, l.TopCm, len), len); var way = (l.B - l.A).normalized;
            string kind = l.ButtCm >= c.oneSwingDiaM * 100f ? "trunk" : WoodFire.KindOf(cm); // as the axe names a felled stem
            var p = ask(WoodAsk.Lay(kind, cm, len, (l.A + l.B) * 0.5f, new Vector3(way.x, 0f, way.z), false, false)); if (p == null) return;
            // the picture lies partly in the snow; the body starts on top of it, or it would be pushed out
            float up = 0f; for (int i = 0; i <= 8; i++) { var q = Vector3.Lerp(l.A, l.B, i / 8f); up = Mathf.Max(up, g.SurfaceHeight(q.x, q.z) + WoodFireRig.VisR(p) + 0.02f - q.y); }
            ask(WoodAsk.Char(p)); ask(WoodAsk.Put(p, l.A + Vector3.up * up, l.B + Vector3.up * up, true, false));
            axe.Stems[p.Id] = new Stem { ButtCm = l.ButtCm, TopCm = l.TopCm, Len = len }; l.P = p; l.P0 = p.Mid; l.Kg0 = p.Kg; l.T = Time.time; l.Show(false);
        }
        // the burnt trees that stand are the axe's. Felled: its stem lies burnt too
        void Trees()
        {
            if (Snags.Count == 0 || !fire || fire.W == null) return; if (!axe) axe = FindAnyObjectByType<WoodAxe>(); if (!axe) return;
            foreach (var s in Snags)
            {
                if (s.His) continue; if (s.S != null && s.S.Go) { if (s.S.Falling) { s.Fell = true; s.Way = s.S.FallDir; } else if (s.S.Build != axe.Builds) { s.S.Build = axe.Builds; if (!axe.Trees.Contains(s.S)) axe.Trees.Add(s.S); } continue; } // the stand was built anew: the list was emptied, the tree still stands
                s.His = true; if (!s.Fell) continue; var a = V2(s.At); var b = a + V2(s.Way) * (s.S.H + 1f);
                foreach (var p in fire.W.Pieces) if (axe.Stems.ContainsKey(p.Id) && !p.AnyHot && CrashLane.Seg(V2(p.A), a, b) < 0.3f && CrashLane.Seg(V2(p.B), a, b) < 0.3f) ask(WoodAsk.Char(p));
            }
        }
        static Vector2 V2(Vector3 v) => new Vector2(v.x, v.z);

        // ---- the save (Items/ItemsKeep's pattern: the ground's own page events)
        void Hook()
        {
            var n = land != null ? land() : null; if (n == g) return; Unhook(); g = n; if (g != null) { g.PageExported += PageOut; g.PageImported += PageIn; g.Reloading += Reloading; }
        }
        void Unhook() { if (g != null) { g.PageExported -= PageOut; g.PageImported -= PageIn; g.Reloading -= Reloading; } g = null; }
        void OnDestroy() { Unhook(); if (axe) foreach (var s in Snags) axe.Trees.Remove(s.S); if (fire && fire.W != null && ask != null) foreach (var l in Logs) if (l.P != null) ask(WoodAsk.Take(l.P)); }
        void PageOut(GroundData.Page page, int i0, int j0)
        {
            float x0 = g.Origin.x + i0 * g.Cell, z0 = g.Origin.y + j0 * g.Cell, x1 = x0 + page.W * g.Cell, z1 = z0 + page.H * g.Cell; List<float> a = null;
            void One(Vector3 at, float kind, int id = 0) { if (at.x < x0 || at.x >= x1 || at.z < z0 || at.z >= z1) return; (a ??= new List<float>()).Add(at.x); a.Add(at.z); a.Add(kind); a.Add(id); }
            foreach (var l in Logs) { if (l.His) One(l.A, 0f); else if (l.P != null) { if (Touched(l, Time.time - l.T >= settleS)) One(l.A, 0f); else One(l.A, 2f, l.P.Id); } else if (l.Want >= 0) One(l.A, 2f, l.Want); } foreach (var s in Snags) if (s.His || (s.S != null && s.S.Falling)) One(s.At, 1f);
            if (a == null) { page.Extra?.Remove(PageKey); return; } (page.Extra ??= new Dictionary<string, float[]>())[PageKey] = a.ToArray(); page.Changed = true;
        }
        void PageIn(GroundData.Page page, int i0, int j0)
        {
            if (page.Extra == null || !page.Extra.TryGetValue(PageKey, out var a)) return;
            for (int k = 0; k + Per <= a.Length; k += Per)
            {
                var at = new Vector2(a[k], a[k + 1]);
                if (a[k + 2] != 1f) { foreach (var l in Logs) if (!l.His && l.P == null && (V2(l.A) - at).sqrMagnitude < 0.01f) { if (a[k + 2] == 2f) { l.Want = (int)a[k + 3]; l.WaitS = 0f; } else { l.His = true; l.Want = -1; } l.Show(false); break; } }
                else foreach (var s in Snags) if (!s.His && (V2(s.At) - at).sqrMagnitude < 0.01f) { s.His = true; Down(s); break; }
            }
        }
        void Down(Snag s) { if (s.S == null) return; if (axe) axe.Trees.Remove(s.S); if (s.S.Go) Destroy(s.S.Go.gameObject); s.S.Go = null; }
        // a load: all as the crash laid it; the pages that come in say what was his. The loaded wood is the wood's own to bring back
        void Reloading()
        {
            foreach (var l in Logs) { if (l.P == null && !l.His && l.Want < 0) continue; if (l.P != null) { if (axe) { axe.Stems.Remove(l.P.Id); axe.Progress.Remove(l.P.Id); } ask(WoodAsk.Take(l.P)); } l.P = null; l.His = false; l.Want = -1; l.Show(true); }
            foreach (var s in Snags) { if (!s.His && (s.S == null || (!s.S.Falling && s.S.Swings == 0))) continue; Down(s); s.His = s.Fell = false; s.S = s.Plant(); }
        }
    }
}
