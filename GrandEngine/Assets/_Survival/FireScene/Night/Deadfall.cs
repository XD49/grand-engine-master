using System.Collections.Generic;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // NIGHT-1 deadfall (director 12-13): twigs, sticks and branches lying under each dead tree. Each tree has a stock (= its cap at
    // the start); the stock is made real (wood pieces in the fire model) only when the player comes within realM. A tree refills
    // perDay pieces a game day, and more in a wind over windFromMs; a refill lands downwind under the crown, only where the player
    // is over landAwayM away and not looking. A felled tree keeps what lies under it and stops refilling. Seeded by the scene seed
    // and the tree's index, so R (same seed) lays the same wood.
    // DEADFALL-1: a tree knows its wood by the pieces' own numbers, and what it knows (its stock, the wait for its next piece, the
    // numbers) goes with the page of ground it stands on into the save. A load makes every piece anew; before this each tree then
    // knew none of them, counted as bare and laid its whole cap a second time. The same while its ground is put away: the wood lies
    // frozen with the page, so the tree keeps its count, its wait runs on, and what is owed is laid when the ground is back.
    // A save made before that has no notes: a tree on such ground takes the twigs and sticks lying under it for its own, once. It then
    // lays none on top of them, and nothing that lies there is ever removed (his own pile under a tree counts too, until he uses it).
    public sealed partial class Deadfall
    {
        public sealed class Tree
        {
            public WoodAxe.Standing Stand; public Vector3 At; public float Radius; public Vector3Int Cap; public int Index; public bool Snag;
            public int Stock; public bool Real, Felled; public float Acc; public System.Random Rng;
            public readonly List<WoodPiece> Lying = new List<WoodPiece>();
            public int CapAll => Cap.x + Cap.y + Cap.z;
            internal int[] Ids; internal bool Asks; internal bool Old; internal float Late; // (Old: from a save with no notes, its wood not counted yet) after a load: the numbers of its saved wood; its ground is not back yet; what the wait came to since
        }
        public readonly List<Tree> Trees = new List<Tree>();
        public int Made, Refilled, Waiting;
        readonly DeadfallSettings s; readonly WoodFireRig rig; readonly int seed; readonly GE.Survival.Core.GroundData g;
        static readonly string[] Kinds = { "twig", "stick", "stick" }; // WOOD-4: no branches

        public Deadfall(DeadfallSettings settings, WoodFireRig rig, GE.Survival.Core.GroundData ground, int seed)
        {
            s = settings; this.rig = rig; g = ground; this.seed = seed;
            if (g != null) { g.PageExported += OnPageOut; g.PageImported += OnPageIn; g.Saving += OnSaving; g.Reloading += OnReloading; }
        }
        public void Unhook() { if (g != null) { g.PageExported -= OnPageOut; g.PageImported -= OnPageIn; g.Saving -= OnSaving; g.Reloading -= OnReloading; } away.Clear(); }

        // ---- the save: each tree's note in the page it stands on: x, z, made real, stock, wait, how many, the pieces' numbers ----
        public const string PageKey = "deadfall";
        readonly Dictionary<GE.Survival.Core.GroundData.Page, List<Tree>> away = new Dictionary<GE.Survival.Core.GroundData.Page, List<Tree>>(); // the pages put away now that hold a tree
        readonly List<float[]> notes = new List<float[]>(); // read, and no tree stands there yet
        readonly List<Rect> old = new List<Rect>(); bool everLoaded; // the ground of a save with no notes
        bool loaded; public bool TakeLoaded() { bool b = loaded; loaded = false; return b; } // a load since the last ask: the clock was SET, no time went by
        static float[] Note(List<Tree> l)
        {
            var a = new List<float>(); foreach (var t in l) { if (t.Asks && !t.Old) continue; a.Add(t.At.x); a.Add(t.At.z); a.Add(t.Old ? -1f : t.Real ? 1f : 0f); a.Add(t.Stock); a.Add(t.Acc); a.Add(t.Ids?.Length ?? t.Lying.Count); if (t.Ids != null) foreach (int id in t.Ids) a.Add(id); else foreach (var p in t.Lying) a.Add(p.Id); }
            return a.ToArray();
        }
        void OnPageOut(GE.Survival.Core.GroundData.Page page, int i0, int j0)
        {
            float x0 = g.Origin.x + i0 * g.Cell, z0 = g.Origin.y + j0 * g.Cell, x1 = x0 + page.W * g.Cell, z1 = z0 + page.H * g.Cell; List<Tree> l = null; bool any = false;
            foreach (var t in Trees) if (t.At.x >= x0 && t.At.x < x1 && t.At.z >= z0 && t.At.z < z1) { (l ??= new List<Tree>()).Add(t); any |= t.Real || t.Old || t.Stock != t.CapAll; }
            if (l == null) return; if (any && !g.SaveExport) away[page] = l;
            (page.Extra ??= new Dictionary<string, float[]>())[PageKey] = Note(l); if (any) page.Changed = true; // trees never come near are noted too, so that a page with no note is an old save's
        }
        void OnSaving() { foreach (var kv in away) kv.Key.Extra[PageKey] = Note(kv.Value); } // the wait ran on while the page was away
        void OnReloading() { loaded = everLoaded = true; away.Clear(); notes.Clear(); old.Clear(); foreach (var t in Trees) { t.Lying.Clear(); t.Ids = null; t.Real = t.Old = false; t.Stock = t.CapAll; t.Acc = t.Late = 0f; t.Asks = true; } } // as never seen, until its page says otherwise
        void OnPageIn(GE.Survival.Core.GroundData.Page page, int i0, int j0)
        {
            bool mine = away.Remove(page); float[] a = null;
            if (page.Extra == null || !page.Extra.TryGetValue(PageKey, out a))
            {
                if (mine || !everLoaded) return; var r = new Rect(g.Origin.x + i0 * g.Cell, g.Origin.y + j0 * g.Cell, page.W * g.Cell, page.H * g.Cell); old.Add(r);
                foreach (var t in Trees) if (t.Asks && r.Contains(new Vector2(t.At.x, t.At.z))) t.Old = true; return;
            }
            page.Extra.Remove(PageKey); if (mine) return; // walked back to: the trees know it themselves
            for (int k = 0; k + 6 <= a.Length; k += 6 + (int)a[k + 5]) { var n = new float[6 + (int)a[k + 5]]; System.Array.Copy(a, k, n, 0, n.Length); bool found = false; foreach (var t in Trees) if (Read(t, n)) { found = true; break; } if (!found) notes.Add(n); }
        }
        static bool Read(Tree t, float[] n)
        {
            if (new Vector2(t.At.x - n[0], t.At.z - n[1]).sqrMagnitude > 0.01f) return false;
            t.Real = n[2] > 0.5f; t.Old = n[2] < -0.5f; t.Stock = (int)n[3]; t.Acc = n[4] + t.Late; t.Late = 0f; t.Asks = false; t.Lying.Clear(); t.Ids = new int[(int)n[5]]; for (int i = 0; i < t.Ids.Length; i++) t.Ids[i] = (int)n[6 + i]; return true;
        }
        // its ground and the wood round it lie in the window (a wood piece leaves with the page IT lies on)
        bool Here(Tree t) { float m = Reach(t); return g == null || (g.Contains(t.At.x - m, t.At.z - m) && g.Contains(t.At.x + m, t.At.z + m)); }

        public Tree Add(WoodAxe.Standing stand, bool snag)
        {
            var t = new Tree { Stand = stand, At = stand.At, Snag = snag, Index = Trees.Count, Radius = snag ? s.snagRadius : s.standRadius, Cap = CapOf(snag ? s.snagPieces : s.standPieces) };
            t.Stock = t.CapAll; t.Rng = new System.Random(seed * 7919 + t.Index * 104729 + 13); Trees.Add(t);
            for (int k = 0; k < notes.Count; k++) if (Read(t, notes[k])) { notes.RemoveAt(k); break; } // a save read before the tree was planted
            foreach (var r in old) if (r.Contains(new Vector2(t.At.x, t.At.z))) t.Old = true;
            return t;
        }

        // gameDt: clock seconds; minuteS: clock seconds in a game minute; dayS: a full cycle; windMs and windToward (xz, unit) at the stand
        public void Tick(float gameDt, float dayS, float windMs, Vector2 windToward, Vector3 player, Camera cam)
        {
            windMs = GE.Survival.Core.PlaceWind.At(player, windMs); // WIND BY PLACE: the stand round him has the wind of its place (the switch off: the wind given)
            Waiting = 0; var there = rig.W.Set.quickLookup ? rig.W.PieceSet() : null; // LAG-1 C: a tree only asks after wood it laid before this tick
            Dictionary<int, WoodPiece> byId = null;
            foreach (var t in Trees)
            {
                bool here = Here(t); if (here) t.Asks = false; // its page is back, or was never changed
                if (here && t.Ids != null)
                {
                    if (byId == null) { byId = new Dictionary<int, WoodPiece>(); foreach (var p in rig.W.Pieces) byId[p.Id] = p; }
                    foreach (int id in t.Ids) if (byId.TryGetValue(id, out var p)) t.Lying.Add(p); t.Ids = null;
                }
                if (here && t.Old)
                {
                    t.Old = false; t.Ids = null; t.Lying.Clear(); foreach (var p in rig.W.Pieces) if (!p.Held && !p.Carried && !p.Fixed && System.Array.IndexOf(Kinds, p.Kind) >= 0 && Flat(p.Mid - t.At).magnitude <= t.Radius + 1f) t.Lying.Add(p);
                    if (t.Lying.Count > 0) { t.Real = true; t.Stock = 0; } // none at all: as a tree he never came near
                }
                if (here) t.Lying.RemoveAll(p => p.Held || !(there != null ? there.Contains(p) : rig.W.Pieces.Contains(p)) || Flat(p.Mid - t.At).magnitude > Reach(t));
                if (!t.Felled && t.Stand != null && t.Stand.Go == null) t.Felled = true;
                bool near = Flat(t.At - player).magnitude <= s.realM;
                if (!t.Real && near && !t.Old && SpreadOn) { if (!t.Felled && here && Survey(t)) { t.Real = true; int all = Mathf.Min(t.Stock, t.CapAll); for (int n = 0; n < all; n++) Lay(t, KindFor(t, n), false); t.Stock = 0; } } // a tree the crash took away lays none (E, home 31 Dec); no room for a piece: it is owed, and comes as a refill does
                else if (!t.Real && near && !t.Old) { t.Real = true; for (int n = 0; n < t.Stock; n++) Lay(t, KindFor(t, n), false); t.Stock = 0; }
                if (t.Felled) continue;
                // refill: perDay a cycle, and 1 a game minute x (wind - windFromMs) / windPerMs in a strong wind
                float perS = s.perDay / Mathf.Max(1f, dayS) + Mathf.Max(0f, windMs - s.windFromMs) / Mathf.Max(0.1f, s.windPerMs) / 60f;
                if (t.Asks) { t.Late += perS * gameDt; continue; } // loaded, and its ground is still away: the wait runs, how much lies there is not known yet
                int have = t.Real ? t.Ids?.Length ?? t.Lying.Count : t.Stock;
                if (have >= t.CapAll) { t.Acc = 0f; continue; }
                t.Acc += perS * gameDt;
                if (t.Acc < 1f) continue;
                if (!t.Real) { t.Stock++; t.Acc -= 1f; Refilled++; continue; }
                // made real: it lands only out of view and far enough off
                var at = t.At + new Vector3(windToward.x, 0f, windToward.y) * t.Radius * 0.5f;
                if (!here || Flat(at - player).magnitude < s.landAwayM || Seen(cam, at)) { Waiting++; continue; }
                if (SpreadOn) { if (!Survey(t) || !Lay(t, KindFor(t, t.Rng.Next(t.CapAll)), true, windToward, q => Flat(q - player).magnitude >= s.landAwayM && !Seen(cam, q))) { Waiting++; continue; } }
                else Lay(t, KindFor(t, t.Rng.Next(t.CapAll)), true, windToward);
                t.Acc -= 1f; Refilled++;
            }
        }

        string KindFor(Tree t, int n) => n < t.Cap.x ? Kinds[0] : n < t.Cap.x + t.Cap.y ? Kinds[1] : Kinds[2];

        bool Lay(Tree t, string kind, bool downwind, Vector2 windToward = default, System.Predicate<Vector3> may = null)
        {
            var r = t.Rng; float len = 0.5f; foreach (var kd in WoodFire.Kinds) if (kd.kind == kind) len = kd.len;
            if (SpreadOn) { if (!Spot(t, kind, len, downwind, windToward, out var to, out var way) || (may != null && !may(to))) return false; round.Add(Put(t, kind, len, to, way)); return true; }
            float ang = (float)r.NextDouble() * Mathf.PI * 2f, rr = t.Radius * Mathf.Sqrt((float)r.NextDouble());
            rr = Mathf.Max(rr, t.Stand != null ? t.Stand.ButtCm * 0.006f * GE.Survival.Core.SizeLook.Wood + 0.15f : 0.3f);
            var at = t.At + new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * rr;
            if (downwind) at += new Vector3(windToward.x, 0f, windToward.y) * t.Radius * 0.4f;
            float yaw = (float)r.NextDouble() * 360f; Put(t, kind, len, at, Quaternion.Euler(0f, yaw, 0f) * Vector3.forward); return true;
        }

        WoodPiece Put(Tree t, string kind, float len, Vector3 at, Vector3 dir)
        {
            if (g != null) at.y = g.SurfaceHeight(at.x, at.z);
            var p = rig.W.Make(kind, s.wet, at - dir * len * 0.5f, at + dir * len * 0.5f); rig.W.Pieces.Add(p);
            rig.PlaceAt(p, at, dir);
            // never spawned under the snow (Lead 12-13): the piece's middle sits on the snow surface at least (poke-out dropped)
            if (g != null) { var m = (p.A + p.B) * 0.5f; float top = g.SurfaceHeight(m.x, m.z) + p.R; if (m.y < top) { var lift = Vector3.up * (top - m.y); p.A += lift; p.B += lift; p.Layout(); } }
            t.Lying.Add(p); Made++; return p;
        }

        static bool Seen(Camera cam, Vector3 at)
        {
            if (!cam) return false;
            var v = cam.WorldToViewportPoint(at + Vector3.up * 0.3f);
            return v.z > 0f && v.x > -0.1f && v.x < 1.1f && v.y > -0.1f && v.y < 1.1f;
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
