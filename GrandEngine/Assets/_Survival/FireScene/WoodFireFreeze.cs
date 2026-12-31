using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // TERRAIN-1b step 3 (Lead 12-14): the page freeze. When a page of the ground window leaves (GroundData.PageExported), the wood
    // lying on it leaves the fire model: no heat, no burning, no snow, no bodies. It is kept with that page (the page is marked
    // changed so the window keeps it), its ends relative to the page's corner, every segment as it was (wood, water, heat, char,
    // snow, quench). A fire on it becomes numbers (where, kW, wood kg, wetness) with the game time it froze at. When the page comes
    // back (PageImported, then the world shift), the wood goes back where it lay and OnPageBack runs: the catch-up hook, empty
    // for now (the Lead accepted a frozen fire as the interim). Wood in the hands, carried or dragged never freezes; nor do pieces
    // held in a structure (Fixed). Standing trees on pages outside the window are hidden and shown again when back.
    // The kept wood lives in memory with its page. TERRAIN-1b step 4, the save: before a save reads the pages, every kept page's
    // wood is written into the page itself (Extra "wood", floats), and the window's own pages are read with their wood copied (not
    // taken away). A page that comes back with Extra "wood" and nothing in memory (a load) is read back from it. A load drops the
    // live wood on the window first (GroundData.Reloading). Frozen-at is the ground's play time (saved with the window).
    public sealed partial class WoodFireRig
    {
        public struct FrozenFire { public Vector3 At; public float Kw, WoodKg, Wet; public double DiesAt; public float FrozeKw, FrozeKg; } // FIRE-AWAY-1: DiesAt (game s); Kw, WoodKg are made what they are now at the thaw
        public sealed class FrozenPage
        {
            public readonly List<WoodPiece> Pieces = new List<WoodPiece>(); // A, B relative to the page's corner
            public readonly List<FrozenFire> Fires = new List<FrozenFire>(); // At relative to the page's corner
            public double FrozenAt;  // the ground's play time (GroundData.PlayTime, game seconds) when it left
            public float ClockT;     // the day clock then
            public double DiesAt;    // FIRE-AWAY-1: the game time its last fire dies (FrozenAt when nothing burns)
            public List<float> WindMs;  // fire.away_wind: each piece's wind after its shelter at the freeze, m/s (null: switch off then, or an older save)
        }
        readonly Dictionary<GroundData.Page, FrozenPage> frozen = new Dictionary<GroundData.Page, FrozenPage>();
        readonly List<(GroundData.Page p, int i0, int j0)> thawing = new List<(GroundData.Page, int, int)>();
        GroundData freezeData;
        public int FrozenPieceCount { get { int n = 0; foreach (var f in frozen.Values) n += f.Pieces.Count; return n; } }
        public int FrozenPages => frozen.Count;
        public IEnumerable<FrozenPage> FrozenPagesNow => frozen.Values; // gates
        public int PiecesFrozen { get; private set; }
        public int PiecesThawed { get; private set; }
        public int TreesHidden { get; private set; }

        void HookFreeze()
        {
            var g = one && one.Valley != null ? one.Valley.Ground : null; if (g == freezeData) return;
            UnhookFreeze(); freezeData = g;
            if (g != null) { g.PageExported += OnPageOut; g.PageImported += OnPageIn; g.Saving += OnSaving; g.Reloading += OnReloading; }
        }
        void UnhookFreeze()
        {
            if (freezeData != null) { freezeData.PageExported -= OnPageOut; freezeData.PageImported -= OnPageIn; freezeData.Saving -= OnSaving; freezeData.Reloading -= OnReloading; }
            freezeData = null; frozen.Clear(); thawing.Clear();
        }

        Vector3 Corner(GroundData g, int i0, int j0) => new Vector3(g.Origin.x + i0 * g.Cell, 0f, g.Origin.y + j0 * g.Cell);
        bool Stays(WoodPiece p) => p.Held || p.Carried || p.Fixed || p == Dragged || Hands.Contains(p);

        void OnPageOut(GroundData.Page page, int i0, int j0)
        {
            if (W == null) return;
            float t0 = Time.realtimeSinceStartup;
            var g = freezeData; var c = Corner(g, i0, j0); float x1 = c.x + page.W * g.Cell, z1 = c.z + page.H * g.Cell;
            bool In(Vector3 v) => v.x >= c.x && v.x < x1 && v.z >= c.z && v.z < z1;
            if (g.SaveExport) { SaveCopy(page, c, In); freezeMs += (Time.realtimeSinceStartup - t0) * 1000f; return; }
            FrozenPage f = null;
            for (int k = W.Pieces.Count - 1; k >= 0; k--)
            {
                var p = W.Pieces[k]; if (Stays(p) || !In(p.Mid)) continue;
                f ??= new FrozenPage { FrozenAt = g.PlayTime, ClockT = one.Clock != null ? one.Clock.T : 0f };
                if (AwayWind) (f.WindMs ??= new List<float>()).Add(W.ShelteredWind(p, FireWind.At(p.Mid, home: true).ms)); // while the page is still in the window: its shelter can be read; the HOME wind there (WIND-1: not a lull or a turn)
                bodies?.Drop(p); W.Pieces.RemoveAt(k); p.A -= c; p.B -= c; p.Layout(); f.Pieces.Add(p); PiecesFrozen++;
            }
            if (f == null) { freezeMs += (Time.realtimeSinceStartup - t0) * 1000f; return; }
            foreach (var gr in W.Groups)
                if (gr.Kw > 0f && In(gr.At)) f.Fires.Add(new FrozenFire { At = gr.At - c, Kw = gr.Kw, WoodKg = gr.WoodKg, Wet = gr.WoodKg > 1e-4f ? gr.WaterKg / gr.WoodKg : 0f });
            SetDeath(f); if (HotStones.On) foreach (var fr in f.Fires) HotStones.FireLeft(fr.At + c, fr.DiesAt); // HEAT-1 step 3: its cobbles charge until it dies
            frozen[page] = f; page.Changed = true; // the window keeps the page only when changed
            freezeMs += (Time.realtimeSinceStartup - t0) * 1000f; // the near-grid is filed again once, after the shift; the bodies go at the next sync
        }
        // the page is back in the window at its new indices; the wood goes back after the world shift that follows
        // (a load: the page has its wood in Extra and none in memory)
        void OnPageIn(GroundData.Page page, int i0, int j0)
        {
            bool saved = page.Extra != null && page.Extra.TryGetValue(WoodKey, out var a);
            if (!frozen.ContainsKey(page) && saved) { frozen[page] = Decode(page.Extra[WoodKey]); PiecesLoaded += frozen[page].Pieces.Count; }
            if (saved) page.Extra.Remove(WoodKey); // in memory now: a copy left in the page would come back twice
            if (frozen.ContainsKey(page)) thawing.Add((page, i0, j0));
        }

        void Thaw()
        {
            if (thawing.Count == 0 || W == null) return;
            var g = freezeData;
            foreach (var (page, i0, j0) in thawing)
            {
                if (!frozen.TryGetValue(page, out var f)) continue;
                frozen.Remove(page); var c = Corner(g, i0, j0);
                foreach (var p in f.Pieces) { p.A += c; p.B += c; p.Layout(); W.Moved(p); W.Pieces.Add(p); PiecesThawed++; }
                OnPageBack(f, c, f.FrozenAt, g.PlayTime);
            }
            thawing.Clear();
        }

        // ---- TERRAIN-1b step 4: the wood in the save ----
        public const string WoodKey = "wood";
        public int PiecesSaved { get; private set; }
        public int PiecesLoaded { get; private set; }
        // before a save: every kept page's wood into the page itself
        void OnSaving() { PiecesSaved = 0; foreach (var kv in frozen) { (kv.Key.Extra ??= new Dictionary<string, float[]>())[WoodKey] = Encode(kv.Value); PiecesSaved += kv.Value.Pieces.Count; } }
        // a save reads a page of the window: its wood copied into the page (relative to the corner), nothing taken away
        void SaveCopy(GroundData.Page page, Vector3 c, System.Func<Vector3, bool> inPage)
        {
            var f = new FrozenPage { FrozenAt = freezeData.PlayTime, ClockT = one.Clock != null ? one.Clock.T : 0f };
            foreach (var p in W.Pieces)
            {
                if (Stays(p) || !inPage(p.Mid)) continue;
                var q = new WoodPiece { Kind = p.Kind, Cm = p.Cm, Len = p.Len, A = p.A - c, B = p.B - c, S = (WoodSeg[])p.S.Clone(), Id = p.Id, Side = p.Side };
                f.Pieces.Add(q); if (AwayWind) (f.WindMs ??= new List<float>()).Add(W.ShelteredWind(p, FireWind.At(p.Mid, home: true).ms));
            }
            if (f.Pieces.Count == 0) return;
            foreach (var gr in W.Groups)
                if (gr.Kw > 0f && inPage(gr.At)) f.Fires.Add(new FrozenFire { At = gr.At - c, Kw = gr.Kw, WoodKg = gr.WoodKg, Wet = gr.WoodKg > 1e-4f ? gr.WaterKg / gr.WoodKg : 0f });
            (page.Extra ??= new Dictionary<string, float[]>())[WoodKey] = Encode(f); page.Changed = true; PiecesSaved += f.Pieces.Count;
        }
        // a load replaces the window: the live wood on it goes (what is in the hands, carried, dragged or in a structure stays)
        void OnReloading()
        {
            if (W != null) W.Pieces.RemoveAll(p => !Stays(p));
            frozen.Clear(); thawing.Clear();
        }

        // a frozen page as floats: version, frozen-at (two floats), clock, counts; each piece: kind (length + chars), cm, length,
        // A, B, id, segments (19 numbers each); each fire: where, kW, wood kg, wetness.
        // LOG-SIDE-1: behind all that, one number a piece: the side it lies on. At the end and with the format number unchanged on purpose: a
        // reader leaves out ALL wood of another number, so this way old saves are read here and new saves by older builds (they stop before it)
        const int WoodFormat = 1, SegFloats = 19;
        internal static float[] Encode(FrozenPage f)
        {
            var a = new List<float> { WoodFormat, (float)f.FrozenAt, (float)(f.FrozenAt - (float)f.FrozenAt), f.ClockT, f.Pieces.Count, f.Fires.Count };
            foreach (var p in f.Pieces)
            {
                string k = p.Kind ?? ""; a.Add(k.Length); foreach (char ch in k) a.Add(ch);
                a.Add(p.Cm); a.Add(p.Len); a.Add(p.A.x); a.Add(p.A.y); a.Add(p.A.z); a.Add(p.B.x); a.Add(p.B.y); a.Add(p.B.z); a.Add(p.Id); a.Add(p.S.Length);
                foreach (var s in p.S)
                {
                    a.Add(s.Kg); a.Add(s.Kg0); a.Add(s.Water); a.Add(s.Heat); a.Add(s.Kw); a.Add(s.Q); a.Add(s.QOther); a.Add(s.DryKgS); a.Add(s.Rate);
                    a.Add((float)s.S); a.Add(s.Charred ? 1f : 0f); a.Add(s.Cover); a.Add(s.Buried ? 1f : 0f); a.Add(s.MeltKg); a.Add(s.P);
                    a.Add(s.CanCatch ? 1f : 0f); a.Add(s.SnowKg); a.Add(s.Roofed ? 1f : 0f); a.Add(s.Quench);
                }
            }
            foreach (var r in f.Fires) { a.Add(r.At.x); a.Add(r.At.y); a.Add(r.At.z); a.Add(r.Kw); a.Add(r.WoodKg); a.Add(r.Wet); }
            foreach (var p in f.Pieces) a.Add(p.Side);
            if (f.WindMs != null && f.WindMs.Count == f.Pieces.Count) a.AddRange(f.WindMs); // fire.away_wind: written only when kept, so a save with the switch off is as before
            return a.ToArray();
        }
        internal FrozenPage Decode(float[] a)
        {
            int i = 0; float N() => a[i++];
            if ((int)N() != WoodFormat) { Debug.LogWarning("WOOD a saved page's wood is of another format: left out"); return new FrozenPage(); }
            var f = new FrozenPage(); float hi = N(), lo = N(); f.FrozenAt = (double)hi + lo; f.ClockT = N();
            int np = (int)N(), nf = (int)N();
            for (int k = 0; k < np; k++)
            {
                int kl = (int)N(); var ch = new char[kl]; for (int c = 0; c < kl; c++) ch[c] = (char)(int)N();
                var p = new WoodPiece { Kind = new string(ch), Cm = N(), Len = N() };
                p.A = new Vector3(N(), N(), N()); p.B = new Vector3(N(), N(), N()); p.Id = (int)N(); p.S = new WoodSeg[(int)N()];
                for (int s = 0; s < p.S.Length; s++)
                    p.S[s] = new WoodSeg { Kg = N(), Kg0 = N(), Water = N(), Heat = N(), Kw = N(), Q = N(), QOther = N(), DryKgS = N(), Rate = N(),
                        S = (SegState)(int)N(), Charred = N() > 0.5f, Cover = N(), Buried = N() > 0.5f, MeltKg = N(), P = N(),
                        CanCatch = N() > 0.5f, SnowKg = N(), Roofed = N() > 0.5f, Quench = N() };
                p.Layout(); W?.SeenId(p.Id); f.Pieces.Add(p);
            }
            for (int k = 0; k < nf; k++) f.Fires.Add(new FrozenFire { At = new Vector3(N(), N(), N()), Kw = N(), WoodKg = N(), Wet = N() });
            if (a.Length - i >= np) foreach (var p in f.Pieces) p.Side = N(); // an old save ends here: the side stays not known
            if (np > 0 && a.Length - i >= np) { f.WindMs = new List<float>(np); for (int k = 0; k < np; k++) f.WindMs.Add(N()); } // fire.away_wind: each piece's wind, when kept
            SetDeath(f); return f;
        }

        // TERRAIN-1b catch-up hook (empty: the Lead accepted a frozen fire as the interim). It is given the page's wood (now back
        // in the world), its fires as they were, where the page's corner is, and the game time it left and came back: room to burn
        // the fuel down, let a fire go out and let the snow that fell meanwhile bury the embers. No rule yet.
        void OnPageBack(FrozenPage page, Vector3 corner, double frozenAt, double now) { CatchUp(page, corner, frozenAt, now); HollowsBack(page, corner, frozenAt, now); PageBack?.Invoke(page, corner); }
        public event System.Action<FrozenPage, Vector3> PageBack; // gates: a page's wood is back (its fires as they froze)

        // standing trees on ground outside the window: hidden (a falling one stays)
        void TreesInWindow()
        {
            var axe = GetComponent<WoodAxe>(); var g = freezeData; if (!axe || g == null) return; int hid = 0;
            foreach (var t in axe.Trees)
            {
                if (!t.Go || t.Falling) continue; bool inside = g.Contains(t.At.x, t.At.z);
                if (t.Go.gameObject.activeSelf != inside) t.Go.gameObject.SetActive(inside); if (!inside) hid++;
            }
            TreesHidden = hid;
        }
    }
}
