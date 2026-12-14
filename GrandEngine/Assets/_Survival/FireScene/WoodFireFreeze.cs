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
    // The kept wood lives in memory with its page; writing it to the save comes with OneSave (1b step 4).
    public sealed partial class WoodFireRig
    {
        public struct FrozenFire { public Vector3 At; public float Kw, WoodKg, Wet; }
        public sealed class FrozenPage
        {
            public readonly List<WoodPiece> Pieces = new List<WoodPiece>(); // A, B relative to the page's corner
            public readonly List<FrozenFire> Fires = new List<FrozenFire>(); // At relative to the page's corner
            public double FrozenAt;  // game seconds (Time.timeAsDouble) when it left
            public float ClockT;     // the day clock then
        }
        readonly Dictionary<GroundData.Page, FrozenPage> frozen = new Dictionary<GroundData.Page, FrozenPage>();
        readonly List<(GroundData.Page p, int i0, int j0)> thawing = new List<(GroundData.Page, int, int)>();
        GroundData freezeData;
        public int FrozenPieceCount { get { int n = 0; foreach (var f in frozen.Values) n += f.Pieces.Count; return n; } }
        public int FrozenPages => frozen.Count;
        public int PiecesFrozen { get; private set; }
        public int PiecesThawed { get; private set; }
        public int TreesHidden { get; private set; }

        void HookFreeze()
        {
            var g = one && one.Valley != null ? one.Valley.Ground : null; if (g == freezeData) return;
            UnhookFreeze(); freezeData = g;
            if (g != null) { g.PageExported += OnPageOut; g.PageImported += OnPageIn; }
        }
        void UnhookFreeze()
        {
            if (freezeData != null) { freezeData.PageExported -= OnPageOut; freezeData.PageImported -= OnPageIn; }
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
            FrozenPage f = null;
            for (int k = W.Pieces.Count - 1; k >= 0; k--)
            {
                var p = W.Pieces[k]; if (Stays(p) || !In(p.Mid)) continue;
                f ??= new FrozenPage { FrozenAt = Time.timeAsDouble, ClockT = one.Clock != null ? one.Clock.T : 0f };
                W.Pieces.RemoveAt(k); p.A -= c; p.B -= c; p.Layout(); f.Pieces.Add(p); PiecesFrozen++;
            }
            if (f == null) { freezeMs += (Time.realtimeSinceStartup - t0) * 1000f; return; }
            foreach (var gr in W.Groups)
                if (gr.Kw > 0f && In(gr.At)) f.Fires.Add(new FrozenFire { At = gr.At - c, Kw = gr.Kw, WoodKg = gr.WoodKg, Wet = gr.WoodKg > 1e-4f ? gr.WaterKg / gr.WoodKg : 0f });
            frozen[page] = f; page.Changed = true; // the window keeps the page only when changed
            freezeMs += (Time.realtimeSinceStartup - t0) * 1000f; // the near-grid is filed again once, after the shift; the bodies go at the next sync
        }
        // the page is back in the window at its new indices; the wood goes back after the world shift that follows
        void OnPageIn(GroundData.Page page, int i0, int j0) { if (frozen.ContainsKey(page)) thawing.Add((page, i0, j0)); }

        void Thaw()
        {
            if (thawing.Count == 0 || W == null) return;
            var g = freezeData;
            foreach (var (page, i0, j0) in thawing)
            {
                if (!frozen.TryGetValue(page, out var f)) continue;
                frozen.Remove(page); var c = Corner(g, i0, j0);
                foreach (var p in f.Pieces) { p.A += c; p.B += c; p.Layout(); W.Moved(p); W.Pieces.Add(p); PiecesThawed++; }
                OnPageBack(f, c, f.FrozenAt, Time.timeAsDouble);
            }
            thawing.Clear();
        }

        // TERRAIN-1b catch-up hook (empty: the Lead accepted a frozen fire as the interim). It is given the page's wood (now back
        // in the world), its fires as they were, where the page's corner is, and the game time it left and came back: room to burn
        // the fuel down, let a fire go out and let the snow that fell meanwhile bury the embers. No rule yet.
        void OnPageBack(FrozenPage page, Vector3 corner, double frozenAt, double now) { PageBack?.Invoke(page, corner); }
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
